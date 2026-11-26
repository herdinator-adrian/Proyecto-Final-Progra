using System;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

public static class Formatter
{
	const int textWriteAnimationPause = 10;

	const int charsToWritePerWait = 5;
	/// <summary>
	/// Writes a new line animated.
	/// </summary>
	/// <param name="text"></param>
	public static void WriteLine(string text, bool animated = true, int animationSpeed = charsToWritePerWait)
	{
		Console.WriteLine();

		if (!animated)
		{
			Console.WriteLine(text);
			return;
		}
		string[] words = text.Split(' ');

		foreach (string word in words)
		{
			if (Console.CursorLeft + word.Length >= Console.WindowWidth)
			{
				Console.WriteLine();
			}
				
			string newWord = word + " ";
			int i = 0;
			while (i < newWord.Length)
			{
				Thread.Sleep(textWriteAnimationPause);
				for (int j = 0; j < animationSpeed; j++)
				{
					if (i >= newWord.Length) break;

					Console.Write(newWord[i]);
					i++;
				}
			}
			
		}

		Console.WriteLine();
	}

	/// <summary>
	/// Pausa el hilo durante el tiempo especificado en milisegundos.
	/// </summary>
	/// <param name="time">time: Tiempo en milisegundos durante el cual el hilo debe esperar.</param>
	public static void Wait(float time)
	{
		Console.WriteLine();
		int reps = 3;
		int j = 0;
		for (int i = 0; i < (int) time * 1000; i += 300)
		{
			Thread.Sleep(300);

			if (j >= reps)
			{
				Console.WriteLine();
				DeleteLine();
				j = 0;
				continue;
			}

			Console.Write(".");
			j++;
		}
		Console.WriteLine();
		DeleteLine();
	}

	/// <summary>
	/// Deletes the last written line in the console.
	/// </summary>
	public static void DeleteLine()
	{
		Console.SetCursorPosition(0, Console.CursorTop - 1);
		Console.Write(new string(' ', Console.WindowWidth));
		Console.SetCursorPosition(0, Console.CursorTop);
	}

	/// <summary>
	/// Formats text to a header.
	/// </summary>
	/// <param name="text"></param>
	public static void WriteHeader(string text) => WriteLine($"""
			
			==================================================
			{text}
			==================================================
			""");

	/// <summary>
	/// Formats text to a subtitle
	/// </summary>
	/// <param name="text"></param>
	public static void WriteSubtitle(string text)
	{
		Console.WriteLine();
		string subTitle = $"--- {text} "; 
		string spaces = new string('-', Math.Max(3, 45 - text.Length));
		WriteLine(subTitle + spaces);
		Console.WriteLine();
	}

	/// <summary>
	/// Asks a question and returns true if yes, false if no.
	/// </summary>
	/// <param name="text">The question to ask. This function will append '(Y/n)' at the end.</param>
	/// <param name="defaultToNo">If true, if the player doesn't answer with a 'y' the answer will be no. Viseversa if false.</param>
	/// <returns></returns>
	public static bool WriteYesNoQuestion(string text, bool defaultToNo = true)
	{
		Console.WriteLine();
		WriteLine(text + " (Y/n)");
		Console.WriteLine();

		Console.Write("> ");
		string answer = Console.ReadLine().Trim().ToLower();
		if (defaultToNo && answer == "y")
			return true;
		else if (!defaultToNo && answer != "n")
			return true;
		return false;
	}

	/// <summary>
	/// Draws a line of - in the console
	/// </summary>
	/// <param name="animated"></param>
	public static void DrawLine(bool animated = true)
	{
		Console.WriteLine();
		for (int i = 0; i < 50; i++)
		{
			if (animated)
				Thread.Sleep(textWriteAnimationPause);
			Console.Write("-");
		}
	}

	#region HELPER
	private static string? FindInBetween(string text, char start, char end, bool includeStartAndEndChars = false)
	{
		text = text.Trim();
		int startIdx = text.IndexOf(start, 0);
		int endIdx = text.IndexOf(end, text.Length - startIdx - 1);

		if (startIdx == -1) return null;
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
	#endregion
}
