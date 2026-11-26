using System;

public static class Helper
{
	public static void ToString<T>(this T[] arr) where T : notnull
	{
		string text = "";
		foreach (T item in arr)
		{
			text += item.ToString() + ",";
		}
	}

	public static void Print<T>(this T[] arr) where T : notnull
	{
		Console.WriteLine(arr.ToString());
	}

	public static string ToString<T>(this T[,] mat) where T : notnull
	{
		string text = "";
		for (int f = 0; f < mat.GetLength(0); f++)
		{
			for (int c = 0; c < mat.GetLength(1); c++)
			{
				text += mat[f, c].ToString();
				if (c < mat.GetLength(1) - 1) text += ",";
			}
			if (f < mat.GetLength(0) - 1) text += "\n";
		}

		return text;
	}

	public static void Print<T>(this T[,] mat) where T : notnull
	{
		Console.WriteLine(mat.ToString());
	}
}
