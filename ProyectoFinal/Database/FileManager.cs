using System;

namespace ProyectoFinal.Database.Files;

public class FileManager
{

	public static void CreateFile(string path, string content = "")
	{
		// Crear el archivo.
		StreamWriter file = File.CreateText(path);
		if (content.Length > 0)
			file.WriteLine(content);
		file.Close();
	}

	public static void OverwriteFile(string path, string content)
	{
		if (!File.Exists(path)) return;
		CreateFile(path, content);
	}

	public static void AddToFile(string path, string content)
	{
		if (!File.Exists(path)) throw new FileNotFoundException("El archivo no se encontró.");
		StreamWriter add = File.AppendText(path);
		add.WriteLine(content);
		add.Close();
	}

	public static string ReadFile(string path)
	{
		if (!File.Exists(path)) throw new FileNotFoundException("El archivo no se encontró.");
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
			throw new FileNotFoundException("El archivo no se encontró.");
		}

		File.Delete(pathToDelete);
	}

	public static string[] GetFiles(string path)
	{
		return Directory.GetFiles(path, "*.txt", SearchOption.TopDirectoryOnly).Select(x => Path.GetFileName(x)).ToArray();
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
