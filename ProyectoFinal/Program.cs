using System;
using System.Data;

public class Program
{

	public static void Main()
	{
		int[,] a =
		{
			{1, 2, 3 },
			{4, 5, 6 },
			{7, 8, 9 },
		};

		Console.WriteLine(a.ToString<int>());

		Console.WriteLine("=== Bienvenido a File Manager ===");
		//Commands.Help();
		Console.WriteLine("You can leave anytime using the command \"exit\" or Ctrl+C.\n");

		while (true)
		{
			Console.Write("> ");
			string? input = Console.ReadLine();
			if (input == null) continue;
			input = input.Trim();

			string[] splittedInput = input.Split(' ', 2);
			string command = splittedInput[0].ToLower();
			string[] args = { };
			if (splittedInput.Length > 1) args = splittedInput[1].Split(' ');

			Commands.HandleCommand(command, args);
			Console.WriteLine();
		}
	}
}