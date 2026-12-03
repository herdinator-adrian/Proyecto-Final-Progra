using ProyectoFinal.Database.Files;
using ProyectoFinal.Database.Data;
using ProyectoFinal.Extensions;
using ProyectoFinal.Formatting;
using System.Data;


namespace ProyectoFinal.Database;

public partial class Inventory
{
	const int maxColumns = 10;
	private const string dataPath = "data";
	private static string GetPath(string path) => Path.Combine(dataPath, path);
	public static string[] GetTables() => FileManager.GetFiles(dataPath);
	public static bool TableExists(string name) => FileManager.GetFiles(dataPath).Contains(FileManager.AsTxt(name));

	/// <summary>
	/// Creates a new file that will be used as a table.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="types"></param>
	public static void NewTable(string name, ColumnConfig[] columnConfigs)
	{
		if (columnConfigs.Length > maxColumns)
			throw new ArgumentException("No debería de haber más de " + maxColumns + " columnas en la tabla!");
		if (columnConfigs.Length == 0)
			throw new ArgumentException("Los tipos de datos no pueden estar vacíos!");

		string path = GetPath(FileManager.AsTxt(name));
		FileManager.CreateFile(path, "[" + columnConfigs.ColumnsToString() + "]");
	}

	/// <summary>
	/// Parses Column configs by the column data types and their names and adds special obligatory configs. 
	/// In this format: Type:name,Type:name
	/// Example:
	/// Int:Id,String:Name,Decimal:Price
	/// </summary>
	/// <param name="columns"></param>
	public static ColumnConfig[] ParseColumnDataTypes(string[] columns)
	{
		Dictionary<int, ColumnConfig> specialConfigs = new Dictionary<int, ColumnConfig>
		{
			{
				0,
				new ColumnConfig(DataType.ID, "Id", false, true)
			},
			{
				-3,
				new ColumnConfig(DataType.CURRENCY, "Precio", true, false)
			},
			{
				-2,
				new ColumnConfig(DataType.STOCK, "Stock", false, true)
			},
			{
				-1,
				new ColumnConfig(DataType.DATETIME, "Fecha_de_Ingreso", false, false)
			},
		};

		int splitIndex = 0;
		ColumnConfig[] columnConfigs = new ColumnConfig[columns.Length + specialConfigs.Count];
		// Firstly assign special configs to avoid having duplicated names or uniques.
		for (int i = 0; i < columnConfigs.Length; i++)
		{
			if (specialConfigs.TryGetValue(i, out ColumnConfig value) || specialConfigs.TryGetValue(i - columnConfigs.Length, out value))
			{
				columnConfigs[i] = value;
				continue;
			}
		}

		for (int i = 0; i < columnConfigs.Length; i++)
		{
			if (specialConfigs.TryGetValue(i, out ColumnConfig value) || specialConfigs.TryGetValue(i - columnConfigs.Length, out value))
				continue;

			string[] s = columns[splitIndex].Split(":");

			// Prevents having a column with duplicated names.
			if (s.Length > 1 && specialConfigs.Values.Select(x => x.Name.ToLower().Trim()).Contains(s[1].ToLower().Trim()))
				continue;

			if (!Enum.TryParse(s[0], true, out DataType dataType))
				throw new ArgumentException($"El tipo de dato {s[0]} no existe. Para más información, escribe el commando \"help\".");

			if (columnConfigs.ContainsUniqueOfDataType(dataType))
				throw new ArgumentException($"La tabla ya contiene un tipo de dato único {dataType.ToString()}. No puedes crear la tabla con otro tipo {dataType.ToString()}");

			columnConfigs[i] = new ColumnConfig(dataType, s.Length == 1 ? "" : s[1]);
			splitIndex++;
		}

		return columnConfigs;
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

		ColumnConfig[] dataTypes = GetDataType(name);

		if (!TableExists(name))
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		// Adds the data firstly to the current file to check if any exceptions may happen.
		AddData(name, newData);

		FileManager.CreateFile(path, "[" + dataTypes.ColumnsToString() + "]");

		AddData(name, newData);
	}

	/// <summary>
	/// Adds multiple instances of data to a table.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="table"></param>
	public static void AddData(string name, object[,] table)
	{
		if (table.GetLength(0) == 0)
			return;

		string path = GetPath(FileManager.AsTxt(name));
		
		if (!File.Exists(path))
		{
			throw new Exception($"La tabla en {name} no existe.");
		}

		ColumnConfig[] dataTypes = GetDataType(name);

		if (!IsMatrixDataType(dataTypes.ConfigToDataTypes(), table))
		{
			throw new ArgumentException($"Los datos para añadir no coinciden con los tipos de dato de la tabla {name}.\n" +
				$"{Helper.ToString(dataTypes)}");
		}

		string data = FormatDataToTxt(dataTypes.ConfigToDataTypes(), table);

		FileManager.AddToFile(path, data.Trim());
	}

	/// <summary>
	/// Formats a data matrix to a string that can be read afterwards as a data table.
	/// Does not include the data types row format.
	/// </summary>
	/// <param name="mat"></param>
	/// <param name="separator"></param>
	/// <returns></returns>
	public static string FormatDataToTxt(DataType[] dataTypes, object[,] mat, string separator = ",")
	{
		string text = "";
		for (int f = 0; f < mat.GetLength(0); f++)
		{
			for (int c = 0; c < mat.GetLength(1); c++)
			{
				text += dataTypes[c].DataToString(mat[f, c]);
				if (c < mat.GetLength(1) - 1) text += separator;
			}
			if (f < mat.GetLength(0) - 1) text += "\n";
		}

		return text;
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
		
		ColumnConfig[] dataTypes = GetDataType(name);

		(object[,] data, _) = GetData(name);

		if (!dataTypes[column].IsModifiable)
			throw new ArgumentException($"No se puede cambiar el valor de la columna, porque no es modificable (!M).");

		if (!data.InRange(row, column))
			throw new ArgumentException($"Los valores dados de fila {row} y columna {column} están fuera de rango en la tabla.");

		if (!dataTypes[column].DataType.AreEqual(value.GetType()))
			throw new ArgumentException($"El valor dado es tipo {value.GetType()}, cuando la columna solo acepta valores {dataTypes[column].DataType.GetTypeByDataType()}");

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

		for (int i = 0; i < rows.Length; i++)
		{
			if (!allData.InRange(rows[i]))
				throw new ArgumentException($"Una de las filas elegidas para eliminar {rows[i]} está fuera de rango de los datos de {name}");
		}

		object[][] keep = new object[allData.Length - rows.Length][];

		int j = 0;
		for (int i = 0; i < allData.Length; i++)
		{
			if (rows.Contains(i))
				continue;

			keep[j] = allData[i];
			j++;
		}

		object[,] result = keep.ToMatrix();

		OverrideData(name, result);

		return result;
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

		ColumnConfig[] dataTypes = GetDataType(name);
		object[,] data = ReadData(dataTypes, rows);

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

		ColumnConfig[] dataTypes = GetDataType(name);

		return ReadRow(dataTypes, rows[index]);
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
	public static (ColumnConfig, object[]) GetColumn(string name, int colIndex)
	{
		ColumnConfig[] dataTypes = GetDataType(name);
		(object[,] table, _) = GetData(name);

		if (!dataTypes.InRange(colIndex))
			throw new ArgumentException($"El índice {colIndex} en columnas está fuera de rango en la tabla {name}.");
		if (0 > colIndex && colIndex >= table.GetLength(1))
			throw new ArgumentException($"El índice {colIndex} en columnas está fuera de rango en la tabla {name}.");

		object[] values = new object[table.GetLength(0)];
		for (int r = 0;  r < table.GetLength(0); r++)
		{
			values[r] = table[r, colIndex];
		}

		return (dataTypes[colIndex], values);
	}

	/// <summary>
	/// Parse each object in a text separated by commas (,), creating a new row with preestablished values.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// text = "0,1.5f,Hello
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="text"></param>
	/// <returns></returns>
	public static object[] ReadInputRow(ColumnConfig[] dataTypes, string text, string splitter = ",")
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("El texto que está tratando de convertir está vacío.");
		}

		string[] elementsInRow = text.Trim().Split(splitter, StringSplitOptions.TrimEntries);

		object[] data = new object[dataTypes.Length];

		// Not modifiable values will be ignored.
		int modifiableLength = dataTypes.Where(x => !x.IsModifiable).ToArray().Length;
		if (elementsInRow.Length != dataTypes.Length - modifiableLength)
			throw new ArgumentException($"La cantidad de valores {elementsInRow.Length} no coincide con la cantidad de columnas {dataTypes.Length - modifiableLength}." +
				$" Puede ser que se esté intentando modificar columnas no modificables (!M)?");

		int i = 0;
		for (int c = 0; c < dataTypes.Length; c++)
		{
			// Will give a default value if not modifiable.
			if (!dataTypes[c].IsModifiable)
			{
				data[c] = dataTypes[c].DataType.GetDefaultValue();
				continue;
			}

			// The rest of the data will be directly converted by the data type.
			data[c] = dataTypes[c].DataType.ConvertDataByDataType(elementsInRow[i].Trim());
			i++;
		}

		return data;
	}

	/// <summary>
	/// Parses each object in list of strings to parse and returns a matrix, handling column modifiers.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// rows = { "0,1.5f,Hello", "1,9.4f,Goodbye" }
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="rows"></param>
	/// <returns></returns>
	public static object[,] ReadInputData(ColumnConfig[] dataTypes, string[] rows, string splitter = ",")
	{
		if (rows.Length == 0)
		{
			return new object[,] { };
		}

		object[][] data = new object[rows.Length][];
		for (int r = 0; r < rows.Length; r++)
		{
			data[r] = ReadInputRow(dataTypes, rows[r]);
		}

		return data.ToMatrix();
	}

	/// <summary>
	/// Parse each object in a text separated by commas (,), does not handle column modifiers.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// text = "0,1.5f,Hello
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="text"></param>
	/// <param name="splitter"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public static object[] ReadRow(ColumnConfig[] dataTypes, string text, string splitter = ",")
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("El texto que está tratando de convertir está vacío.");
		}

		string[] elementsInRow = text.Trim().Split(splitter, StringSplitOptions.TrimEntries);

		object[] data = new object[dataTypes.Length];

		// Not modifiable values will be ignored.
		if (elementsInRow.Length != dataTypes.Length)
			throw new ArgumentException($"La cantidad de valores {elementsInRow.Length} no coincide con la cantidad de columnas {dataTypes.Length}.");

		for (int c = 0; c < dataTypes.Length; c++)
		{
			// The rest of the data will be directly converted by the data type.
			data[c] = dataTypes[c].DataType.ConvertDataByDataType(elementsInRow[c].Trim());
		}

		return data;
	}

	/// <summary>
	/// Parses each object in list of strings to parse and returns a matrix. Does not handle column modifiers.
	/// It must follow the order of the data types array and be the same type.
	/// Example:
	/// dataTypes = { INT, FLOAT, STRING }
	/// rows = { "0,1.5f,Hello", "1,9.4f,Goodbye" }
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <param name="rows"></param>
	/// <returns></returns>
	public static object[,] ReadData(ColumnConfig[] dataTypes, string[] rows, string splitter = ",")
	{ 
		if (rows.Length == 0)
		{
			return new object[,] { };
		}

		object[][] data = new object[rows.Length][];
		for (int r = 0; r < rows.Length; r++)
		{
			data[r] = ReadRow(dataTypes, rows[r]);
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
	public static object[,] ParseMatrix(ColumnConfig[] dataTypes, string content, string rowSplitter = "\n", string columnSplitter = ",")
	{
		if (string.IsNullOrEmpty(content))
		{
			return new object[,] { };
		}

		string[] rows = content.Trim().Split(rowSplitter, StringSplitOptions.RemoveEmptyEntries);

		return ReadData(dataTypes, rows, columnSplitter);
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
	public static ColumnConfig[] GetDataType(string name)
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
		ColumnConfig[] columnConfigs = dataTypeRow.ParseToArray();
		return columnConfigs;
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
	public static (int[] rows, object[,] filteredData) Search(string name, string valueToSearch, int columnIndex, ComparisonOperators comparison = ComparisonOperators.EQUAL)
	{
		List<int> rows = new List<int>();
		List<object[]> findings = new List<object[]>();

		(ColumnConfig config, object[] column) = GetColumn(name, columnIndex);

		object value = config.DataType.ConvertDataByDataType(valueToSearch);

		for (int r = 0; r < column.Length; r++)
		{
			if (column[r]!.CompareObjects(value, comparison))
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
			throw new ArgumentException($"El rango de los tipos de datos {dataType.Length} no coincide con el rango de datos dados {table.GetLength(0)}.");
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