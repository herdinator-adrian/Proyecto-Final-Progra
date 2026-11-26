using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public static class Commands
{
	public static void HandleCommand(string command, string[] args)
	{
		switch (command)
		{
			// Temporary commands

			case "exit":
				Exit();
				break;

			default:
				Console.WriteLine($"\"{command}\" is not a command.");
				break;
		}
	}

	public static void Help()
	{
		Formatter.WriteLine("\n--- Help ---");
		Console.WriteLine();
		Console.WriteLine("open - Opens a file. Args: fileName");
		Console.WriteLine("list - Lists the files saved.");
		Console.WriteLine("search - Searches for a word in all the files and shows number of matches and coincidences.");
		Console.WriteLine("log - Shows the log of your previous actions and the documents you've unlocked.");
		Console.WriteLine("status - Shows the current status of the case.");
		Formatter.DrawLine();
		Console.WriteLine();
		Console.WriteLine("add_note - Creates a file/adds content to an existing file. Args: noteName, content");
		Console.WriteLine("read_note - Reads an existing note. Args: noteName");
		Console.WriteLine("undo_note - Erases the last line written of an existing note. Args: noteName");
		Console.WriteLine("delete_note - Deletes an existing note. Args: noteName");
		Formatter.DrawLine();
		Console.WriteLine();
		Console.WriteLine("help - Shows this help menu.");
		Console.WriteLine("exit - Exit the program.");
	}

	public static void Exit() => Environment.Exit(0);
}
