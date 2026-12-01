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
		if (data.Length == 0)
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
		columnsToPass.Union(
			Enumerable.Range(0, data.GetLength(1))
		   .Where(i => dataTypes[i].IsHidden))
		   .ToArray();

		// Set the number of columns and rows for display.
		int[] columns = Enumerable.Range(0, data.GetLength(1)).Where(x => !columnsToPass.Contains(x)).ToArray();
		if (rows == null)
			rows = Enumerable.Range(0, data.GetLength(0)).ToArray();

		// Show the row indexes as another column
		data = data.AppendColumn(rows);

		// Get the lengths of each largest row (in character spaces) to mantain the same number of spaces between columns.
		int[] columnLengths = new int[data.GetLength(1)];
		for (int c = 0; c < data.GetLength(1); c++)
		{
			if (columnsToPass != null && columnsToPass.Contains(c)) continue;

			if (dataTypes.InRange(c)) columnLengths[c] = dataTypes[c].DataToTableHeader()!.Length;

			for (int r = 0; r < data.GetLength(0); r++)
			{
				int size = data[r, c].ToString()!.Length;

				if (columnLengths[c] < size)
					columnLengths[c] = size;
			}
		}

		Console.WriteLine();

		WriteRowData(null, columns);

		Console.WriteLine();
		Console.WriteLine();

		string[] names = dataTypes.Select(x => x.Name).ToArray();
		if (string.Join("", names).Trim() != string.Empty)
			WriteRowData(null, names);
		WriteRowData(null, dataTypes.Select(x => x.DataToTableHeader()).ToArray());

		Console.WriteLine();

		object[][] arrOfArrs = data.ToArrayOfArrays();
		for (int r = Math.Clamp(data.GetLength(0) - rowsToShow, 0, data.GetLength(0) - 1); r < arrOfArrs.Length; r++)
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

				string spaces = new string(' ', Math.Max(columnLengths[c] - row[c].ToString()!.Length, 0));

				string value = row[c].ToString()!;
				if (dataTypes != null && dataTypes.InRange(c))
					value = dataTypes[c].DataType.DataToString(row[c], true);

				Console.Write($"{line} {value} {spaces}");
			}
		}
	}
}