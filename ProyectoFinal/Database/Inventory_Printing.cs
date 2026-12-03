using ProyectoFinal.Database.Data;
using ProyectoFinal.Extensions;
using ProyectoFinal.Formatting;

namespace ProyectoFinal.Database;

public partial class Inventory
{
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

		ColumnConfig[] dataTypes = GetDataType(name);

		PrintData(data, dataTypes, rowsIndexes, rowsToShow, columnsToPass);
	}

	/// <summary>
	/// Prints a matrixes data.
	/// </summary>
	/// <param name="data"></param>
	public static void PrintData(object[,] data, ColumnConfig[]? dataTypes = null, int[]? rows = null, int rowsToShow = 100, int[]? columnsToPass = null)
	{
		if (data.GetLength(0) == 0 && dataTypes == null)
		{
			Console.WriteLine("No data.");
			return;
		}

		// Set default column configs if none given.
		if (dataTypes == null)
		{
			dataTypes = new ColumnConfig[data.GetLength(1)];
			for (int i = 0; i < dataTypes.Length; i++) dataTypes[i] = new ColumnConfig(data[0, i].GetType().GetDataType(), "");
		}

		if (columnsToPass == null) columnsToPass = new int[0];

		// Join the hidden data types and the columns to pass given.
		columnsToPass = columnsToPass.Union(
			Enumerable.Range(0, data.GetLength(1))
		   .Where(i => dataTypes[i].IsHidden))
		   .ToArray();

		// Set the number of columns and rows for display.
		int[] columns = Enumerable.Range(0, data.GetLength(1)).ToArray();
		if (rows == null)
			rows = Enumerable.Range(0, data.GetLength(0)).ToArray();

		// Show the row indexes as another column
		if (data.Length > 0)
			data = data.AppendColumn(rows);

		// Get the lengths of each largest row (in character spaces) to mantain the same number of spaces between columns.
		int[] columnLengths = new int[dataTypes.Length];
		for (int c = 0; c < dataTypes.Length; c++)
		{
			if (columnsToPass != null && columnsToPass.Contains(c)) continue;

			if (dataTypes.InRange(c))
			{
				columnLengths[c] = dataTypes[c].DataToTableHeader()!.Length;
				if (columnLengths[c] < dataTypes[c].Name.Length) columnLengths[c] = dataTypes[c].Name.Length;
			}

			for (int r = 0; r < data.GetLength(0); r++)
			{
				int size = dataTypes[c].DataType.DataToString(data[r, c], true)!.Length;

				if (columnLengths[c] < size)
					columnLengths[c] = size;
			}
		}

		WriteRowData(null, columns);

		Console.WriteLine();
		Console.WriteLine();

		string[] names = dataTypes.Select(x => x.Name.Capitalize()).ToArray();
		if (string.Join("", names).Trim() != string.Empty)
			WriteRowData(null, names);
		Console.WriteLine();
		WriteRowData(null, dataTypes.Select(x => x.DataToTableHeader()).ToArray());

		Console.WriteLine();

		if (data.Length == 0)
		{
			Console.WriteLine();
			Console.WriteLine("No data.");
			return;
		}

		object[][] arrOfArrs = data.ToArrayOfArrays();
		rowsToShow = Math.Clamp(rowsToShow, -arrOfArrs.Length, arrOfArrs.Length);

		if (rowsToShow == 0)
			return;
		else if (rowsToShow < 0)
			arrOfArrs = arrOfArrs[..Math.Abs(rowsToShow)];
		else
			arrOfArrs = arrOfArrs[^rowsToShow..];

		for (int r = 0; r < arrOfArrs.Length; r++)
		{
			Console.WriteLine();
			WriteRowData(dataTypes, arrOfArrs[r]);
		}

		Console.WriteLine();

		void WriteRowData<T>(ColumnConfig[]? dataTypes, T[] row, string line = "|") where T : notnull
		{
			for (int c = 0; c < row.Length; c++)
			{
				if (columnsToPass != null && columnsToPass.Contains(c)) continue;

				string value = row[c].ToString()!;
				if (dataTypes != null && dataTypes.InRange(c))
					value = dataTypes[c].DataType.DataToString(row[c], true);

				string spaces = new string(' ', Math.Max(columnLengths.InRange(c) ? (columnLengths[c] - value.Length) : 1, 0));

				Console.Write($"{line} {value} {spaces}");
			}
		}
	}
}