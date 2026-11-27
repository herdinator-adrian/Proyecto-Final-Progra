using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

public enum DataType
{
	INT,
	STRING,
	DECIMAL,
	DATETIME,
}

public class Inventory
{
	private const string dataPath = "data";
	private static string GetPath(string path) => Path.Combine(dataPath, path);
	public static string[] GetTables() => FileManager.GetFiles(dataPath);

	/// <summary>
	/// Creates a new file that will be used as a table.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="types"></param>
	public static void NewTable(string name, DataType[] types)
	{
		if (types.Length >= 15)
		{
			throw new ArgumentException("No debería de haber más de 15 columnas en la tabla!");
		}

		string path = GetPath(FileManager.AsTxt(name));

		if (File.Exists(path))
		{
			Console.WriteLine($"Ya hay una tabla con el nombre de {name}.");

			if (!Formatter.WriteYesNoQuestion("¿Desea reescribirlo?")) return;
		}

		FileManager.CreateFile(path, "[" + types.ToString<DataType>() + "]");
	}

	/// <summary>
	/// Adds multiple instances of data to a table. Returns false if the process could not be made.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="table"></param>
	public static void AddData(string name, object[,] table)
	{
		string path = GetPath(FileManager.AsTxt(name));
		
		if (!File.Exists(path))
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		DataType[] dataTypes = GetDataType(name);
		if (!IsMatrixDataType(dataTypes, table))
		{
			throw new ArgumentException($"Los datos para añadir no coinciden con los tipos de dato de la tabla {name}.\n" +
				$"{Helper.ToString(dataTypes)}");
		}

		string data = Helper.ToString(table);

		FileManager.AddToFile(path, data.Trim());
	}

	/// <summary>
	/// Adds a row of data to a table. Returns false if the process could not be made.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="row"></param>
	/// <returns></returns>
	public static void AddData(string name, object[] row)
	{
		string path = GetPath(FileManager.AsTxt(name));

		if (!File.Exists(path))
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		DataType[] dataTypes = GetDataType(name);

		if (!IsRowDataType(dataTypes, row))
		{
			throw new ArgumentException($"Los datos para añadir no coinciden con los tipos de dato de la tabla {name}.");
		}

		FileManager.AddToFile(path, row.ToString<object>().Trim());
	}

	/// <summary>
	/// Gets the data from a table in a list of rows in string form.
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	private static string[] GetRawDataInRows(string name)
	{
		string path = GetPath(FileManager.AsTxt(name));
		string content = FileManager.ReadFile(path).Trim();

		string[] rows = content.Split("\n", StringSplitOptions.RemoveEmptyEntries);

		if (content.IsWhiteSpace())
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		// One row means only the data types exist. There is no data to handle.
		if (rows.Length <= 1)
			return new string[] { };

		// Exclude data type row.
		return rows[1..];
	}

	/// <summary>
	/// Gets all the data from a table file.
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	public static object[,] GetData(string name)
	{
		string[] rows = GetRawDataInRows(name);

		DataType[] dataTypes = GetDataType(name);
		object[,] data = ParseMatrix(dataTypes, rows);

		return data;
	}

	/// <summary>
	/// Gets a row by index from a table file.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="index"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static object[] GetRow(string name, int index)
	{
		string[] rows = GetRawDataInRows(name);

		if (0 > index || index > rows.Length)
			throw new ArgumentException($"El índice {index} en filas está fuera de rango en la tabla {name}.");

		DataType[] dataTypes = GetDataType(name);

		return ParseArray(dataTypes, rows[index]);
	}

	/// <summary>
	/// Gets a column by index from a table file.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="name"></param>
	/// <param name="index"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	/// <exception cref="Exception"></exception>
	public static T[] GetColumn<T>(string name, int index)
	{
		object[,] table = GetData(name);

		if (0 > index || index > table.GetLength(1))
			throw new ArgumentException($"El índice {index} en columnas está fuera de rango en la tabla {name}.");

		Type dataType = GetTypeByDataType(GetDataType(name)[index]);

		if (dataType != typeof(T))
			throw new Exception($"El tipo dado {typeof(T).ToString()} no coincide con la del índice dado, {index}, de la tabla seleccionada {name}: {dataType.ToString()}");

		T[] values = new T[table.GetLength(1)];
		for (int c = 0;  c < table.GetLength(1); c++)
		{
			values[c] = (T) table[index, c];
		}

		return values;
	}

	/// <summary>
	/// Parse each object in a text separated by commas (,). 
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// text = "0,1.5f,Hello
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="text"></param>
	/// <returns></returns>
	public static object[] ParseArray(DataType[] dataTypes, string text, string splitter = ",")
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("El texto que está tratando de convertir está vacío.");
		}

		string[] elementsInRow = text.Split(splitter, StringSplitOptions.RemoveEmptyEntries);
		object[] data = new object[elementsInRow.Length];

		for (int c = 0; c < data.Length; c++)
		{
			data[c] = ConvertDataByDataType(dataTypes[c], elementsInRow[c].Trim());
		}

		return data;
	}

	/// <summary>
	/// Parses each object in list of strings to parse and returns a matrix.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// rows = { "0,1.5f,Hello", "1,9.4f,Goodbye" }
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="rows"></param>
	/// <returns></returns>
	public static object[,] ParseMatrix(DataType[] dataTypes, string[] rows, string splitter = ",")
	{ 
		if (rows.Length == 0)
		{
			throw new ArgumentException("El contenido de las filas está vacío o nulo.");
		}

		object[,] data = new object[rows.Length, dataTypes.Length];

		//dataTypes.Print<DataType>();
		//rows.Print<string>("\n");

		for (int r = 0; r < data.GetLength(0); r++)
		{
			string[] elementsInRow = rows[r].Trim().Split(splitter, StringSplitOptions.RemoveEmptyEntries);

			if (elementsInRow.Length == 0)
			{
				throw new ArgumentException("Elemento de fila está vacío o nulo.");
			}

			for (int c = 0; c < data.GetLength(1); c++)
			{
				data[r, c] = ConvertDataByDataType(dataTypes[c], elementsInRow[c].Trim());
			}
		}

		return data;
	}

	 /// <summary>
	/// Parses each object in a string, separated by commas (,) and new lines (\n) to return a matrix.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// "0,1.5f,Hello\n1,9.4f,Goodbye"
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="content"></param>
	/// <returns></returns>
	public static object[,] ParseMatrix(DataType[] dataTypes, string content, string rowSplitter = "\n", string columnSplitter = ",")
	{
		if (string.IsNullOrEmpty(content))
		{
			throw new ArgumentException("El contenido que está tratando de convertir está vacío.");
		}

		string[] rows = content.Split(rowSplitter, StringSplitOptions.RemoveEmptyEntries);

		if (rows.Length == 0)
		{
			throw new ArgumentException("El contenido de las filas está vacío o nulo.");
		}

		return ParseMatrix(dataTypes, rows, columnSplitter);
	}

	/// <summary>
	/// Parses the data types in a string, separated by commas (,).
	/// Example: INT,STRING,FLOAT
	/// </summary>
	/// <param name="text"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static DataType[] ParseDataTypes(string text)
	{
		string[] splits = text.Split(",", StringSplitOptions.RemoveEmptyEntries);
		DataType[] dataTypes = new DataType[splits.Length];

		for (int i = 0; i < splits.Length; i++)
		{
			if (!Enum.TryParse(splits[i].Trim().ToUpper(), out DataType dataType))
			{
				throw new ArgumentException($"El formato de los tipos de dato \"{splits[i].ToUpper()}\" está incorrecto. Trata de separarlos por comas como: int,string,bool,float,datetime");
			}
			dataTypes[i] = dataType;
		}

		return dataTypes;
	}

	/// <summary>
	/// Gets the data types of the columns of a file.
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	public static DataType[] GetDataType(string name)
	{
		string path = GetPath(FileManager.AsTxt(name));
		string content = FileManager.ReadFile(path).Trim();

		if (content.IsWhiteSpace())
		{
			throw new ArgumentException("Este archivo parece estar vacío... Es una tabla?");
		}

		string[] rows = content.Split("\n");

		string dataTypeRow = rows[0].FindInBetween('[', ']');

		// A table must have a data type row.
		if (dataTypeRow.IsWhiteSpace())
		{
			throw new ArgumentException("No se pudo encontrar los tipos de datos. Es una tabla?");
		}

		// Get data types from a table.
		DataType[] dataTypes = ParseDataTypes(dataTypeRow);
		return dataTypes;
	}

	#region HELPER

	/// <summary>
	/// Compares if the types of a data row is equal as the data type row.
	/// </summary>
	/// <param name="dataType"></param>
	/// <param name="row"></param>
	/// <returns></returns>
	private static bool IsRowDataType(DataType[] dataType, object[] row)
	{
		if (dataType.Length != row.Length)
		{
			throw new ArgumentException("El rango de los tipos de datos no coincide con el rango de datos dados.");
		}

		for (int c = 0; c < row.Length; c++)
		{
			//Console.WriteLine($"Se comparará \"{GetTypeByDataType(dataType[c])}\" con \"{row[c].GetType()}\"");
			if (GetTypeByDataType(dataType[c]) != row[c].GetType()) return false;
		}

		return true;
	}
	
	private static bool IsMatrixDataType(DataType[] dataType, object[,] table)
	{
		if (dataType.Length != table.GetLength(1))
		{
			throw new ArgumentException("El rango de los tipos de datos no coincide con el rango de datos dados.");
		}

		for (int r = 0; r < table.GetLength(0); r++)
		{
			for (int c = 0; c < table.GetLength(1); c++)
			{
				Type type = table[r, c].GetType();

				//Convert float to double to prevent type missmatch
				if (type == typeof(float)) type = typeof(double);

				if (GetTypeByDataType(dataType[c]) != type)
				{
					Console.WriteLine($"\"{GetTypeByDataType(dataType[c])}\" no coincide con \"{table[r, c].GetType()}\"");
					return false;
				}
			}
		}

		return true;
	}

	private static Type GetTypeByDataType(DataType dataType)
	{
		Type expectedType = dataType switch
		{
			DataType.INT => typeof(int),
			DataType.STRING => typeof(string),
			DataType.DECIMAL => typeof(double),
			DataType.DATETIME => typeof(DateTime),
			_ => throw new ArgumentException("Tipo de dato desconocido." +
			" El tipo de dato no está registrado como posible dato a guardar en una tabla.")
		};
		return expectedType;
	}

	private static object ConvertDataByDataType(DataType dataType, string data)
	{
		switch (dataType)
		{
			case DataType.INT:
				if (int.TryParse(data, out int intN)) return intN;
				break;
			case DataType.STRING:
				return data;
			case DataType.DECIMAL:
				if (float.TryParse(data, out float floatN)) return (double)floatN;
				if (double.TryParse(data, out double doubleN)) return doubleN;
				break;
			case DataType.DATETIME:
				break;
		}

		throw new ArgumentException($"Los datos en la cadena de tipo \"{data.GetType()}\" \"{data}\" no coincide con el tipo de dato dado {dataType.ToString()}.");
	}

	#endregion
}