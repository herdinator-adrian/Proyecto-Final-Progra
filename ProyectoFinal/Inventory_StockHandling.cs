using ProyectoFinal.Database.Data;
using ProyectoFinal.Database.Files;
using ProyectoFinal.Extensions;
using ProyectoFinal.Formatting;
using System.Runtime.InteropServices.ObjectiveC;
using System.Xml.Linq;

namespace ProyectoFinal.Database;

public partial class Inventory
{
	/// <summary>
	/// Sets the stock of the multiple given row indexes to a specific value.
	/// </summary>
	/// <param name="name">The name of the table</param>
	/// <param name="value">The value to set to the stock.</param>
	/// <param name="rows">The multiple row indexes to change.</param>
	/// <param name="sumValue">Should the value given be added to the current value?</param>
	public static object[,] SetStocks(string name, int value, bool sumValue, params int[] rows)
	{
		if (!sumValue && value < 0)
			throw new ArgumentException("No es posible establecer un valor de stock como negativo.");

		int stockCol = GetStockColumn(name);

		(object[,] data, _) = GetData(name);

		foreach (int row in rows)
		{
			if (!data.InRange(row, stockCol))
				throw new ArgumentException($"Los valores dados de fila {row} y columna {stockCol} están fuera de rango en la tabla.");

			if (sumValue)
			{
				int newValue = Convert.ToInt32(data[row, stockCol]) + value;

				if (newValue < 0)
					throw new ArgumentException($"No tienes suficiente stock en la fila {row} como para sacar la cantidad de {value}. Tienes {data[row, stockCol]}.");

				data[row, stockCol] = (uint) newValue;
			}
			else
				data[row, stockCol] = (uint)Math.Max(0, value);
		}

		OverrideData(name, data);

		return data;
	}

	/// <summary>
	/// Sets the stock of given data.
	/// </summary>
	/// <param name="value"></param>
	/// <param name="sumValue"></param>
	/// <param name="dataTypes"></param>
	/// <param name="data"></param>
	/// <returns></returns>
	public static object[,] SetStocksInData(int value, bool sumValue, DataType[] dataTypes, object[,] data)
	{
		int stockCol = GetStockColumn(dataTypes);

		for (int r = 0; r < data.GetLength(0); r++)
		{
			if (sumValue)
				data[r, stockCol] = (uint)Math.Max(0, Convert.ToInt32(data[r, stockCol]) + value);
			else
				data[r, stockCol] = (uint)Math.Max(0, value);
		}

		return data;
	}

	/// <summary>
	/// Removes all the data that has a stock of 0.
	/// </summary>
	/// <param name="name"></param>
	public static void GetOutOfStock(string name)
	{
		List<int> rowsToRemove = new List<int>();

		int stockCol = GetStockColumn(name);

		(object[,] data, _) = GetData(name);

		for (int r = 0; r < data.GetLength(0); r++)
		{
			if (Convert.ToInt32(data[r, stockCol]) == 0)
			{
				rowsToRemove.Add(r);
			}
		}

		DeleteData(name, rowsToRemove.ToArray());
	}

	/// <summary>
	/// Gets the unique STOCK column index in a table.
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	private static int GetStockColumn(string name)
	{
		string path = GetPath(FileManager.AsTxt(name));

		DataType[] dataTypes = GetDataType(name);

		return GetStockColumn(dataTypes);
	}
	
	/// <summary>
	/// Gets the unique STOCK column index in a row of data types.
	/// </summary>
	/// <param name="dataTypes"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	private static int GetStockColumn(DataType[] dataTypes)
	{
		int[] indexes = dataTypes
			.Select((value, index) => new { value, index })
			.Where(x => Equals(x.value, DataType.STOCK))
			.Select(x => x.index)
			.ToArray();

		if (indexes.Length != 1)
			throw new ArgumentException($"Hay ninguna o más de una columna {DataType.STOCK} en la datos dados. Tiene que haber solo una.");

		return indexes[0];
	}
}