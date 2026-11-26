using System;
using System.Collections.Generic;

public enum DataType
{
	INT,
	STRING,
	FLOAT,
	DATETIME,
}

public class Inventory
{
	private const string dataPath = "data";
	private static string GetPath(string path) => Path.Combine(dataPath, path);
	

	public static void NewDatabase(string name, DataType[] types)
	{
		FileManager.AsTxt(ref name);
		string path = GetPath(name);

		if (File.Exists(path))
		{
			Console.WriteLine($"Ya hay una base de datos con el nombre de {name}.");

			if (!Formatter.WriteYesNoQuestion("¿Desea reescribirlo?")) return;
		}


		FileManager.CreateFile(path);
	}

	public static void Add()
	{

	}
}
