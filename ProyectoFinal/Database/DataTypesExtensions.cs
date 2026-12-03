

using ProyectoFinal.Formatting;
using System.ComponentModel;

namespace ProyectoFinal.Database.Data;

public enum DataType
{
	ID,
	INT,
	STOCK,
	STRING,
	DECIMAL,
	CURRENCY,
	BOOL,
	DATETIME,
}

public static class DataTypesExtensions
{
	private static readonly IReadOnlyDictionary<DataType, Type[]> Types =
		new Dictionary<DataType, Type[]>
		{
			[DataType.ID] = new[] { typeof(Guid) },
			[DataType.INT] = new[] { typeof(int), typeof(short), typeof(long) },
			[DataType.STOCK] = new[] { typeof(uint), typeof(ushort), typeof(ulong) },
			[DataType.DECIMAL] = new[] { typeof(double), typeof(float) },
			[DataType.CURRENCY] = new[] { typeof(decimal) },
			[DataType.STRING] = new[] { typeof(string) },
			[DataType.BOOL] = new[] { typeof(bool) },
			[DataType.DATETIME] = new[] { typeof(DateTime) }
		};


	public static Type GetTypeByDataType(this DataType type) => Types[type][0];
	public static DataType GetDataType(this Type type) => Types.First(x => x.Value.Contains(type)).Key;

	public static bool IsDataType(this Type type) => Types.Values.Any(x => x.Contains(type));

	public static bool AreEqual(this Type type, DataType dataType) => type.GetDataType() == dataType;
	public static bool AreEqual(this DataType dataType, Type type) => type.AreEqual(dataType);

	public static string DataToString(this DataType dataType, object data, bool userToSee = false)
	{
		if (data == null)
			throw new NullReferenceException("El dato dado es nulo.");
		if (data.GetType().GetDataType() != dataType)
			throw new ArgumentException($"El tipo del dato {data}, {data.GetType()}, no es el mismo que {dataType.ToString()}.");

		switch (dataType)
		{
			case DataType.STRING:
				if (data.ToString()!.Length > 23)
					throw new ArgumentException("La cadena de texto es demasiado larga para guardar. Asegura que sea menor de 24 caracteres.");
				return data.ToString()!;
			case DataType.ID:
			case DataType.STOCK:
			case DataType.INT:
			case DataType.BOOL:
				return data.ToString()!;
			case DataType.DECIMAL:
				return userToSee ? Math.Round(Convert.ToDouble(data), 2).ToString() : data.ToString();
			case DataType.CURRENCY:
				return data.ToString();
			case DataType.DATETIME:
				if (userToSee)
					return DateTimeFormatter.FormatUserDate((DateTime) data);
				return DateTimeFormatter.FormatDatabaseDate((DateTime) data);
		}

		throw new NotImplementedException("No se ha implementado la conversión a string para este tipo de dato.");
	}

	public static object ConvertDataByDataType(this DataType dataType, string data)
	{
		switch (dataType)
		{
			case DataType.ID:
				if (Guid.TryParse(data, out Guid id)) return id;
				break;
			case DataType.STOCK:
				if (uint.TryParse(data, out uint uintN)) return uintN;
				break;
			case DataType.INT:
				if (int.TryParse(data, out int intN)) return intN;
				break;
			case DataType.STRING:
				return data;
			case DataType.BOOL:
				if (bool.TryParse(data, out bool boolN)) return boolN;
				break;
			case DataType.DECIMAL:
				if (double.TryParse(data, out double doubleN)) return doubleN;
				break;
			case DataType.CURRENCY:
				if (decimal.TryParse(data, out decimal decimalN))
				{
					if (decimalN < 0)
						decimalN = 0.0m;
					return decimalN;
				}
				break;
			case DataType.DATETIME:
				try
				{
					return DateTimeFormatter.ParseDate(data);
				}
				catch { }
				break;
		}

		throw new ArgumentException($"Los datos en la cadena de tipo \"{data.GetType()}\" \"{data}\" no coincide con el tipo de dato dado {dataType.ToString()}.");
	}

	public static object GetDefaultValue(this DataType dataType)
	{
		return dataType switch
		{
			DataType.ID => Guid.NewGuid(),
			DataType.STOCK => (uint) 1,
			DataType.INT => 0,
			DataType.STRING => "",
			DataType.BOOL => false,
			DataType.DECIMAL => 0.0,
			DataType.CURRENCY => 0.0m,
			DataType.DATETIME => DateTime.Now,
			_ => ""
		};
	}
}