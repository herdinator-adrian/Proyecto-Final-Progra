using ProyectoFinal.Extensions;
using static System.Net.Mime.MediaTypeNames;

namespace ProyectoFinal.Database.Data;

public struct ColumnConfig 
{
	public string Name { get; private set; } = "";
	public DataType DataType { get; private set; } = DataType.INT;

	public bool IsModifiable { get; private set; } = true;
	public bool IsUnique { get; private set; } = false;
	public bool IsHidden { get; private set; } = false;
	
	public ColumnConfig(DataType dataType, string name)
	{
		this.DataType = dataType;
		Name = name;
	}
	public ColumnConfig(DataType dataType, string name, params bool[] modifiers)
	{
		this.DataType = dataType;
		Name = name;
		if (modifiers.Length >= 1) this.IsModifiable = modifiers[0];
		if (modifiers.Length >= 2) this.IsUnique = modifiers[1];
		if (modifiers.Length >= 3) this.IsHidden = modifiers[2];
	}

	public override string ToString() => $"{DataType.ToString()}:{Name}:{ColumnConfigExtensions.BoolToBinary(IsModifiable)}-{ColumnConfigExtensions.BoolToBinary(IsUnique)}";
	public string DataToTableHeader() => (
		DataType.ToString() + " " + 
		(!IsModifiable ? "(!M) " : "") + 
		(IsUnique ? "(U) " : "")
		).Trim();
}

public static class ColumnConfigExtensions
{
	public static string ColumnsToString(this ColumnConfig[] columnConfigs) => string.Join(",", columnConfigs.Select(x => x.ToString()).ToArray());

	public static DataType[] ConfigToDataTypes(this ColumnConfig[] columnConfigs) => columnConfigs.Select(x => x.DataType).ToArray();
	public static ColumnConfig[] DataTypesToConfig(this DataType[] dataTypes) => dataTypes.Select(x => new ColumnConfig(x, "")).ToArray();

	public static int GetColumnIndexByName(this ColumnConfig[] configs, string columnName)
	{
		if (columnName.Length == 0)
			throw new ArgumentException("El nombre dado está vacío.");
		if (configs.Length == 0)
			throw new ArgumentException($"Los tipos de dato dados están vacíos.");
		try
		{
			return Enumerable.Range(0, configs.Length).First(c => configs[c].Name.ToLower().Trim() == columnName.ToLower().Trim());
		}
		catch (Exception e) { throw new ArgumentException($"No parece haber una columna llamada {columnName} en los tipos de dato {configs.ColumnsToString()}"); }
	}

	public static bool ContainsDataType(this ColumnConfig[] columnConfigs, DataType dataType) =>
		columnConfigs.Any(x => x.DataType == dataType);
	public static bool ContainsUniqueOfDataType(this ColumnConfig[] columnConfigs, DataType dataType) =>
		columnConfigs.Any(x => x.IsUnique && x.DataType == dataType);

	public static int GetUniqueRowIndex(this ColumnConfig[] columnConfigs, DataType dataType)
	{
		if (!columnConfigs.ContainsUniqueOfDataType(dataType))
			throw new ArgumentException($"Los tipos de dato en {columnConfigs.ToString()} no contienen el tipo de dato {dataType.ToString()}.");
		
		return Array.IndexOf(columnConfigs.ConfigToDataTypes(), dataType);
	}

	public static ColumnConfig[] AddColumn(this ColumnConfig[] columnConfigs, ColumnConfig newColumn, int index)
	{
		if (columnConfigs.Any(x => (x.IsUnique || newColumn.IsUnique) && x.DataType == newColumn.DataType))
			throw new ArgumentException("Ya hay una columna única de este tipo en los tipos de datos.");

		return columnConfigs.InsertValue(newColumn, index);
	}

	public static ColumnConfig[] ParseToArray(this string text)
	{
		string[] splits = text.Split(",", StringSplitOptions.TrimEntries);
		ColumnConfig[] e = new ColumnConfig[splits.Length];

		for (int i = 0; i < splits.Length; i++)
		{
			e[i] = Parse(splits[i]);
		}

		return e;
	}

	public static ColumnConfig Parse(this string text)
	{
		string[] splits = text.Split(":", StringSplitOptions.TrimEntries);

		if (splits.Length != 3 || !Enum.TryParse(splits[0], true, out DataType dataType))
			throw new ArgumentException($"El formato de {typeof(DataType).ToString()}, en \"{splits[0].ToUpper()}\" está incorrecto.");

		bool[] modifiers = splits[2].Split("-", StringSplitOptions.TrimEntries).Select(x => BinaryToBool(x)).ToArray();

		return new ColumnConfig(dataType, splits[1], modifiers);
	}

	public static bool BinaryToBool(string value)
	{
		return value switch
		{
			"1" => true,
			"0" => false,
			_ => bool.Parse(value)
		};
	}

	public static string BoolToBinary(bool value)
	{
		return value switch
		{
			true => "1",
			false => "0",
		};
	}
}