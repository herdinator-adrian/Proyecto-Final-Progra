using System;

public class FileManager
{

	public static void CreateFile(string path, string content = "")
	{
		// Crear el archivo.
		StreamWriter file = File.CreateText(path);
		file.WriteLine(content);
		file.Close();
	}

	public static void AddToFile(string path, string content)
	{
		if (!File.Exists(path)) return;
		StreamWriter add = File.AppendText(path);
		add.WriteLine(content);
		add.Close();
	}

	public static string ReadFile(string path)
	{
		if (!File.Exists(path)) return "";
		// Leer el archivo.
		StreamReader reader = File.OpenText(path);
		string text = reader.ReadToEnd();
		reader.Close();
		return text;
	}

	public static void DeleteFile(string pathToDelete)
	{
		if (!File.Exists(pathToDelete))
		{
			Console.WriteLine($"File in {pathToDelete} doesn't exists.");
			return;
		}

		File.Delete(pathToDelete);
	}

	public static string[] GetFiles(string path)
	{
		return Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly);
	}

	#region HELPER
	public static void AsTxt(ref string path)
	{
		if (!path.EndsWith(".txt")) path += ".txt";
	}

	public static string AsTxt(string path)
	{
		AsTxt(ref path);
		return path;
	}

	#endregion
}
