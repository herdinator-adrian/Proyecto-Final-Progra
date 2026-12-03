using ProyectoFinal.Database.Files;
using System;

namespace ProyectoFinal.Handling.Logs;

public class LogManager
{
	private const int maxLogsToSave = 100;
	private const int maxLogsToShow = 20;
	private static readonly string logsPath = Path.Combine("system", "logs.txt");

	public static void AddLog(Command command, string message)
	{
		string time = DateTime.Now.ToString("HH:mm, dd/MM/yyyy");

		string notification =
			$"[{time}] : ({command.name}) {message}";

		string? directory = Path.GetDirectoryName(logsPath);
		if (directory != null)
			Directory.CreateDirectory(directory);
		if (!File.Exists(logsPath))
			FileManager.CreateFile(logsPath);

		FileManager.AddToFile(logsPath, notification);

		CleanLogs();

		Console.WriteLine();
		Console.WriteLine(notification);
	}

	private static void CleanLogs()
	{
		string[] logs = FileManager.ReadFile(logsPath).Split("\n", StringSplitOptions.RemoveEmptyEntries);
		if (logs.Length < maxLogsToSave)
			return;

		logs = logs[^maxLogsToSave..];
		FileManager.OverwriteFile(logsPath, string.Join("\n", logs));
	}

	public static void ShowLogs(int logsToShow = maxLogsToShow)
	{
		if (!File.Exists(logsPath))
		{
			Console.WriteLine("There are currently no logs.");
			return;
		}

		if (logsToShow <= 0)
			return;

		string[] logs = FileManager.ReadFile(logsPath).Split("\n", StringSplitOptions.RemoveEmptyEntries);

		logsToShow = Math.Min(Math.Min(logsToShow, logs.Length), maxLogsToShow);
		if (logsToShow > logs.Length) logsToShow = logs.Length;

		string result = string.Join("\n", logs[^(logsToShow)..]);

		Console.WriteLine();
		Console.WriteLine(result);
	}

	public static void ClearLogs()
	{
		FileManager.OverwriteFile(logsPath, "");
	}
}
