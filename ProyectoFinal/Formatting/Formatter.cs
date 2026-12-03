namespace ProyectoFinal.Formatting;

public static class Formatter
{
	const int textWriteAnimationPause = 10;

	const int charsToWritePerWait = 5;

	public static void Write(string text, bool animated = true, int animationSpeed = charsToWritePerWait)
	{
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
	}

	/// <summary>
	/// Writes a new line animated.
	/// </summary>
	/// <param name="text"></param>
	public static void WriteLine(string text, bool animated = true, int animationSpeed = charsToWritePerWait)
	{
		Console.WriteLine();

		Write(text, animated, animationSpeed);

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
		string? answer = Console.ReadLine();
		if (answer == null)
			answer = "n";

		answer = answer.Trim().ToLower();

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
		Console.WriteLine();
	}

	#region HELPER

	#endregion
}
