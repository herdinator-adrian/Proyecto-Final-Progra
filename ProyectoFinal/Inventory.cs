using ProyectoFinal.Database.Files;
using ProyectoFinal.Database.Data;
using ProyectoFinal.Extensions;
using ProyectoFinal.Formatting;
using System.Data;


namespace ProyectoFinal.Database;

public partial class Inventory
{
	private const string dataPath = "data";
	private static string GetPath(string path) => Path.Combine(dataPath, path);
	public static string[] GetTables() => FileManager.GetFiles(dataPath);
	public static bool TableExists(string name) => FileManager.GetFiles(dataPath).Contains(FileManager.AsTxt(name));

	/// <summary>
	/// Creates a new file that will be used as a table.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="types"></param>
	public static void NewTable(string name, DataType[] types, bool makeUniqueIdColumn = true)
	{
		if (types.Length > 15)
			throw new ArgumentException("No debería de haber más de 15 columnas en la tabla!");
		if (types.Length == 0)
			throw new ArgumentException("Los tipos de datos no pueden estar vacíos!");

		string path = GetPath(FileManager.AsTxt(name));

		if (makeUniqueIdColumn)
		{
			if (types[0] == DataType.ID)
				throw new ArgumentException($"No debería de haber una columna de {DataType.ID.ToString()} al comienzo de los tipos de datos dados: {types.ToString<DataType>()}");

			types = types.InsertValue(DataType.ID, 0);
		}

		if (types[types.Length - 1] == DataType.STOCK)
			throw new ArgumentException($"No debería de haber una columna de {DataType.STOCK.ToString()} al final de los tipos de datos dados: {types.ToString<DataType>()}");

		types = types.AppendValue(DataType.STOCK);

		FileManager.CreateFile(path, "[" + types.ToString<DataType>() + "]");
	}

	/// <summary>
	/// Overrides the current data of a table, keeping the data types.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="newData"></param>
	/// <exception cref="Exception"></exception>
	public static void OverrideData(string name, object[,] newData)
	{
		string path = GetPath(FileManager.AsTxt(name));

		DataType[] dataTypes = GetDataType(name);

		if (!TableExists(name))
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		// Adds the data firstly to the current file to check if any exceptions may happen.
		AddData(name, newData);

		FileManager.CreateFile(path, "[" + dataTypes.ToString<DataType>() + "]");

		AddData(name, newData);
	}

	/// <summary>
	/// Adds multiple instances of data to a table.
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
	/// Adds a row of data to a table.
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
	/// Updates the value in table, by the given row and column. Returns the past and new value.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="value"></param>
	/// <param name="row"></param>
	/// <param name="column"></param>
	/// <exception cref="ArgumentException"></exception>
	public static (object pastVal, object newVal) UpdateData(string name, object value, int row, int column)
	{
		string path = GetPath(FileManager.AsTxt(name));
		
		DataType[] dataTypes = GetDataType(name);

		(object[,] data, _) = GetData(name);

		if (dataTypes[column] == DataType.STOCK)
			throw new ArgumentException($"No se puede cambiar el valor de una columna de tipo {DataType.STOCK} de esta forma. Para información, usa el comando \"help\".");

		if (!data.InRange(row, column))
			throw new ArgumentException($"Los valores dados de fila {row} y columna {column} están fuera de rango en la tabla.");

		if (!dataTypes[column].AreEqual(value.GetType()))
			throw new ArgumentException($"El valor dado es tipo {value.GetType()}, cuando la columna solo acepta valores {dataTypes[column].GetTypeByDataType()}");

		object past = data[row, column];

		data[row, column] = value;

		OverrideData(name, data);

		return (past, data[row, column]);
	}

	/// <summary>
	/// Deletes the given rows.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="rows"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static object[,] DeleteData(string name, params int[] rows)
	{
		// Evitar repetidos
		rows = rows.Distinct().ToArray();

		(object[,] data, _) = GetData(name);

		object[][] allData = data.ToArrayOfArrays();
		object[][] keep = new object[allData.Length - rows.Length][];

		for (int i = 0; i < rows.Length; i++)
		{
			if (!allData.InRange(rows[i]))
				throw new ArgumentException($"Una de las filas elegidas para eliminar {rows[i]} está fuera de rango de los datos de {name}");
		}

		int j = 0;
		for (int i = 0; i < allData.Length; i++)
		{
			if (rows.Contains(i))
				continue;

			keep[j] = allData[i];
			j++;
		}

		object[,] result = keep.ToMatrix();

		OverrideData(name, keep.ToMatrix());

		return keep.ToMatrix();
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
	public static (object[,] data, int[] rowsIndexes) GetData(string name)
	{
		string[] rows = GetRawDataInRows(name);

		DataType[] dataTypes = GetDataType(name);
		object[,] data = ParseMatrix(dataTypes, rows);

		return (data, Enumerable.Range(0, data.GetLength(0)).ToArray());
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
	/// Gets multiple rows by indexes from a table file.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="indexes"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static object[][] GetRows(string name, int[] indexes)
	{
		if (indexes.Length == 0)
			throw new ArgumentException("No se pudieron conseguir las filas porque la lista de índices dada está vacía.");

		object[][] rows = new object[indexes.Length][];
		for (int i = 0;  i < indexes.Length; i++)
		{
			rows[i] = GetRow(name, indexes[i]);
		}
		return rows;
	}

	/// <summary>
	/// Gets a column by index from a table file.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="name"></param>
	/// <param name="colIndex"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	/// <exception cref="Exception"></exception>
	public static object[] GetColumn(string name, int colIndex)
	{
		(object[,] table, _) = GetData(name);

		if (0 > colIndex || colIndex > table.GetLength(1))
			throw new ArgumentException($"El índice {colIndex} en columnas está fuera de rango en la tabla {name}.");

		object[] values = new object[table.GetLength(0)];
		for (int r = 0;  r < table.GetLength(0); r++)
		{
			values[r] = table[r, colIndex];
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

		string[] elementsInRow = text.Trim().Split(splitter, StringSplitOptions.TrimEntries);

		int offset = dataTypes[0] == DataType.ID && !Guid.TryParse(elementsInRow[0], out Guid result) ? 1 : 0;

		object[] data = new object[elementsInRow.Length + offset];

		// Adds a newly generated unique guid value to a row that does not have an id type in position 0, and the data types does.
		if (offset == 1)
			data[0] = Guid.NewGuid();

		if (elementsInRow.Length != dataTypes.Length - offset)
			throw new ArgumentException("La cantidad de valores no coincide con la cantidad de columnas.");

		for (int c = 0; c < elementsInRow.Length; c++)
		{
			data[c + offset] = dataTypes[c + offset].ConvertDataByDataType(elementsInRow[c].Trim());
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
			return new object[,] { };
		}

		object[][] data = new object[rows.Length][];
		for (int r = 0; r < rows.Length; r++)
		{
			data[r] = ParseArray(dataTypes, rows[r]);
		}

		return data.ToMatrix();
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
			return new object[,] { };
		}

		string[] rows = content.Trim().Split(rowSplitter, StringSplitOptions.RemoveEmptyEntries);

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
		DataType[] e = new DataType[splits.Length];

		for (int i = 0; i < splits.Length; i++)
		{
			// Make sure to filter stock and id, as they are data types which aren't supposed to be handled by the user.
			if (!Enum.TryParse(splits[i].Trim(), true, out DataType parsed) || parsed == DataType.ID || parsed == DataType.STOCK)
			{
				throw new ArgumentException($"No existe el valor \"{splits[i].ToUpper()}\" en los tipos de dato. Para más información usa el comando \"help\".");
			}
			e[i] = parsed;
		}

		return e;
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
		DataType[] dataTypes = dataTypeRow.ParseToEnum<DataType>();
		return dataTypes;
	}

	/// <summary>
	/// Compares the data of a column in a table with a comparison operator a value and returns the data along with the row numbers.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="name"></param>
	/// <param name="value"></param>
	/// <param name="columnIndex"></param>
	/// <param name="comparison"></param>
	/// <returns></returns>
	/// <exception cref="Exception"></exception>
	public static (int[] rows, object[,] filteredData) Search(string name, object value, int columnIndex, ComparisonOperators comparison = ComparisonOperators.EQUAL)
	{
		List<int> rows = new List<int>();
		List<object[]> findings = new List<object[]>();
		object[] column = GetColumn(name, columnIndex);

		for (int r = 0; r < column.Length; r++)
		{
			if (column[r]!.CompareObjects(value!, comparison))
			{
				rows.Add(r);
				findings.Add(GetRow(name, r));
			}
		}

		if (findings.Count == 0) throw new Exception($"No se encontraron valores del valor {value} en la columna {columnIndex} de la tabla {name}.");

		return (rows.ToArray(), findings.ToArray().ToMatrix());
	}

	/// <summary>
	/// Compares the data of all the columns in a table with a comparison operator a value and returns the data along with the row numbers.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="name"></param>
	/// <param name="value"></param>
	/// <param name="comparison"></param>
	/// <returns></returns>
	/// <exception cref="Exception"></exception>
	public static (int[] rows, object[,] filteredData) SearchAll(string name, object value)
	{
		List<int> rows = new List<int>();
		List<object[]> findings = new List<object[]>();

		(object[,] data, _) = GetData(name);

		for (int r = 0; r < data.GetLength(0); r++)
		{
			for (int c = 0; c < data.GetLength(1); c++)
			{
				if (data[r, c]!.CompareObjects(value!, ComparisonOperators.EQUAL))
				{
					rows.Add(r);
					findings.Add(GetRow(name, r));
					break;
				}
			}
		}
		

		if (findings.Count == 0) throw new Exception($"No se encontraron valores del valor {value} en de la tabla {name}.");

		return (rows.ToArray(), findings.ToArray().ToMatrix());
	}

	/// <summary>
	/// Prints a data table.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="rowsToShow"></param>
	/// <param name="columnsToPass"></param>
	public static void PrintTable(string name, int rowsToShow = 1000, int[]? columnsToPass = null)
	{
		Console.WriteLine();
		Formatter.WriteSubtitle(name.Capitalize());

		(object[,] data, int[] rowsIndexes) = GetData(name);

		DataType[] dataTypes = GetDataType(name);

		PrintData(data, dataTypes, rowsIndexes, rowsToShow, columnsToPass);
	}

	/// <summary>
	/// Prints a matrixes data.
	/// </summary>
	/// <param name="data"></param>
	public static void PrintData(object[,] data, DataType[]? dataTypes = null, int[]? rows = null, int rowsToShow = 100, int[]? columnsToPass = null)
	{
		if (data.Length == 0)
		{
			Console.WriteLine("No data.");
			return;
		}

		if (rows == null)
			rows = Enumerable.Range(0, data.GetLength(0)).ToArray();

		if (dataTypes == null)
		{
			dataTypes = new DataType[data.GetLength(1)];
			for (int i = 0; i < dataTypes.Length; i++) dataTypes[i] = data[0, i].GetType().GetDataType();
		}

		data = data.AppendColumn(rows);
		int[] columnLengths = new int[data.GetLength(1)];

		for (int c = 0; c < data.GetLength(1); c++)
		{
			if (columnsToPass != null && columnsToPass.Contains(c)) continue;

			if (dataTypes.InRange(c)) columnLengths[c] = dataTypes[c].ToString()!.Length;

			for (int r = 0; r < data.GetLength(0); r++)
			{
				int size = data[r, c].ToString()!.Length;

				if (columnLengths[c] < size)
					columnLengths[c] = size;
			}
		}

		Console.WriteLine();

		WriteRowData(dataTypes);

		Console.WriteLine();

		object[][] arrOfArrs = data.ToArrayOfArrays();
		for (int r = Math.Clamp(data.GetLength(0) - rowsToShow, 0, data.GetLength(0) - 1); r < arrOfArrs.Length; r++)
		{
			Console.WriteLine();
			WriteRowData(arrOfArrs[r]);
		}

		Console.WriteLine();

		void WriteRowData<T>(T[] row) where T : notnull
		{
			for (int c = 0; c < row.Length; c++)
			{
				if (columnsToPass != null && columnsToPass.Contains(c)) continue;

				/*if (columnLengths[c] < d[c].ToString()!.Length)
				{
					Console.WriteLine($"Error en columna {c}: {columnLengths[c]} < {d[c].ToString()!.Length}");
					break;
				}*/

				string spaces = new string(' ', Math.Max(columnLengths[c] - row[c].ToString()!.Length, 0));

				Console.Write($"| {row[c].ToString()!} {spaces}");
			}
		}
	}

	#region HELPER

	/// <summary>
	/// Compares if the types of a data row is equal to the data type row.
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
			//Console.WriteLine($"Se comparará \"{GetTypeByDataType(dataType[c])}\" con \"{row[c].GetType}\"");
			if (!dataType[c].AreEqual(row[c].GetType())) return false;
		}

		return true;
	}
	
	/// <summary>
	/// Compares if the types of a data table are equal to the data type row.
	/// </summary>
	/// <param name="dataType"></param>
	/// <param name="table"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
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
				if (!dataType[c].AreEqual(table[r, c].GetType()))
				{
					Console.WriteLine($"\"{dataType[c].GetTypeByDataType()}\" no coincide con \"{table[r, c].GetType()}\"");
					return false;
				}
			}
		}

		return true;
	}

	#endregion
}