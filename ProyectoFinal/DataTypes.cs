namespace ProyectoFinal.Database.Data;

public enum DataType
{
	INT,
	STRING,
	DECIMAL,
	BOOL,
	DATETIME,
}

public static class DataTypes
{
	private static readonly IReadOnlyDictionary<DataType, Type> Types =
		new Dictionary<DataType, Type>
		{
			[DataType.INT] = typeof(int),
			[DataType.DECIMAL] = typeof(float),
			[DataType.STRING] = typeof(string),
			[DataType.BOOL] = typeof(bool),
			[DataType.DATETIME] = typeof(DateTime)
		};


	public static Type GetTypeByDataType(this DataType type) => Types[type];
	public static DataType GetDataType(this Type type) => Types.First(x => x.Value == type).Key;

	public static bool IsDataType(this Type type) => Types.Values.Contains(type);

	public static object ConvertDataByDataType(this DataType dataType, string data)
	{
		switch (dataType)
		{
			case DataType.INT:
				if (int.TryParse(data, out int intN)) return intN;
				break;
			case DataType.STRING:
				return data;
			case DataType.BOOL:
				if (bool.TryParse(data, out bool boolN)) return boolN;
				break;
			case DataType.DECIMAL:
				if (float.TryParse(data, out float floatN)) return (double)floatN;
				if (double.TryParse(data, out double doubleN)) return doubleN;
				break;
			case DataType.DATETIME:
				break;
		}

		throw new ArgumentException($"Los datos en la cadena de tipo \"{data.GetType()}\" \"{data}\" no coincide con el tipo de dato dado {dataType.ToString()}.");
	}
}