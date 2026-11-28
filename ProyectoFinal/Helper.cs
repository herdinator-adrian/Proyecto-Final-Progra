using System.Text.RegularExpressions;

namespace ProyectoFinal.Extensions;

public static class Helper
{
	public static int ParseToInt(this string text)
	{
		try { return int.Parse(text); }
		catch { throw new FormatException("No se pudo convertir el texto a int."); }
	}
	public static double ParseToDouble(this string text)
	{
		try { return double.Parse(text); }
		catch { throw new FormatException("No se pudo convertir el texto a double."); }
	}
	public static bool ParseToBool(this string text)
	{
		try { return bool.Parse(text); }
		catch { throw new FormatException("No se pudo convertir el texto a bool."); }
	}
	public static int[] ParseArrayToInt(this string text, string separator = ",") => text.Split(separator, StringSplitOptions.TrimEntries).Select(x => Convert.ToInt32(x)).ToArray();
	public static double[] ParseArrayToDouble(this string text, string separator = ",") => text.Split(separator, StringSplitOptions.TrimEntries).Select(x => Convert.ToDouble(x)).ToArray();

	public static T[] ParseToEnum<T>(this string text, string separator = ",") where T : struct, Enum
	{
		string[] splits = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		T[] e = new T[splits.Length];

		for (int i = 0; i < splits.Length; i++)
		{
			if (!Enum.TryParse(splits[i].Trim(), true, out T parsed) || !Enum.IsDefined(parsed))
			{
				throw new ArgumentException($"El formato de {typeof(T).ToString()}, en \"{splits[i].ToUpper()}\" está incorrecto.");
			}
			e[i] = parsed;
		}

		return e;
	}

	public static string ToString<T>(this T[] arr, string separator = ",") where T : notnull
	{
		string text = "";
		for (int i = 0; i < arr.Length; i++)
		{
			text += arr[i].ToString();
			if (i < arr.Length - 1) text += separator;
		}
		return text;
	}

	public static void Print<T>(this T[] arr, string separator = ",") where T : notnull
	{
		Console.WriteLine(ToString(arr, separator));
	}

	public static string ToString<T>(this T[,] mat, string separator = ",") where T : notnull
	{
		string text = "";
		for (int f = 0; f < mat.GetLength(0); f++)
		{
			for (int c = 0; c < mat.GetLength(1); c++)
			{
				text += mat[f, c].ToString();
				if (c < mat.GetLength(1) - 1) text += separator;
			}
			if (f < mat.GetLength(0) - 1) text += "\n";
		}

		return text;
	}

	public static void Print<T>(this T[,] mat, string separator = ",") where T : notnull
	{
		Console.WriteLine(ToString(mat, separator));
	}

	public static T[][] ToArrayOfArrays<T>(this T[,] mat)
	{
		T[][] arr = new T[mat.GetLength(0)][];
		for (int f = 0; f < mat.GetLength(0); f++)
		{
			T[] insideArr = new T[mat.GetLength(1)];
			for (int c = 0; c < mat.GetLength(1); c++)
			{
				insideArr[c] = mat[f, c];
			}
			arr[f] = insideArr;
		}
		return arr;
	}
	
	public static T[,] ToMatrix<T>(this T[][] arr)
	{
		if (arr.Length == 0) return new T[,] { };

		T[,] data = new T[arr.Length, arr[0].Length];

		for (int r = 0; r < data.GetLength(0); r++)
		{
			for (int c = 0; c < data.GetLength(1); c++)
			{
				data[r, c] = arr[r][c];
			}
		}
		return data;
	}

	public static bool InRange<T>(this T[,] mat, int row, int column) => 0 <= row && row < mat.GetLength(0) && 0 <= column && column < mat.GetLength(1);
	public static string FindInBetween(this string text, char start, char end, bool includeStartAndEndChars = false)
	{
		text = text.Trim();
		int startIdx = text.IndexOf(start, 0);
		int endIdx = text.IndexOf(end, text.Length - startIdx - 1);

		if (startIdx == -1) return "";
		if (startIdx > endIdx)
			throw new Exception("The start index is larger than the end index.");

		string sub = text.Substring(
			includeStartAndEndChars ? startIdx : startIdx + 1,
			includeStartAndEndChars ? endIdx - startIdx : endIdx - startIdx - 1
			);

		return sub;
	}

	public static string[] SplitDoubleLines(this string text) => Regex.Split(text, @"\r?\n\s*\r?\n")
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.Trim())
			.ToArray();

	public static string[] SplitLines(this string text) => Regex.Split(text, @"\r?\n")
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.Trim())
			.ToArray();

	public static string Capitalize(this string text)
	{
		if (string.IsNullOrEmpty(text)) return text;

		return char.ToUpper(text[0]) + text.Substring(1);
	}
}
