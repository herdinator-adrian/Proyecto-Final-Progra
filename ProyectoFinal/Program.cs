using System;
using System.Data;

public class Program
{

	public static void Main()
	{
		Directory.CreateDirectory("data");
		/*
		Inventory.NewDatabase("productos", new DataType[]{ DataType.INT, DataType.STRING, DataType.INT, DataType.INT, DataType.FLOAT });
		Inventory.AddData("productos", new object[,]
		{
			{0, "Computadoras", 1, 10, 32000f },
			{1, "Laptops", 1, 15, 18000f }
		});
		Inventory.AddData("productos", new object[] { 0, "Computadoras", 1, 10, 32000f });
		Inventory.AddData("productos", new object[] { 0, "Computadoras", 10, 32000f });
		Inventory.AddData("productos", new object[] { 0, "Computadoras", "Hola", 10, 32000f });
		Inventory.AddData("productos", new object[] { 0, "Computadoras", true, 10, 32000f });
		Inventory.AddData("productos", new object[] { 0, "Computadoras", 1, 10, 32000f, 10 });
		Inventory.AddData("productos", new object[] { });
		Helper.Print(Inventory.GetDataType("productos")!);
		object[,] data = Inventory.GetData("productos");
		if (data != null)
			data?.Print<object>();*/

		/*Inventory.AddData("productos", new object[,]
		{
			{ 0, "Adrian", 87.1 },
			{ 2, "Felix", 32.4 },
			{ 3, "Joaquin", 12.3 }
		});*/
		//3,Alexa,10.1\n4,Katia,342.2\n5,tonto,384.2

		DataType[] types = { DataType.INT, DataType.STRING, DataType.INT, DataType.INT, DataType.DECIMAL };
		Inventory.ParseArray(types, "0, Computadoras, 1, 10, 32000");
		Inventory.ParseMatrix(types, new string[]
		{
			"0, Computadoras, 1, 10, 32000",
			"1, laptops, 1, 15, 18000",
			"2, telefonos, 2, 24, 5000"
		});
		string text = new object[,]
		{
			{ 0, "Computadoras", 1, 10, 32000 },
			{ 1, "laptops", 1, 15, 18000 },
			{ 2, "telefonos", 2, 24, 5000 }
		}.ToString<object>();
		Console.WriteLine(text);
		object[,] matrix = Inventory.ParseMatrix(types, text);
		matrix.Print<object>();
		

		Console.WriteLine("=== Bienvenido a File Manager ===");
		//Commands.Help();
		Console.WriteLine("You can leave anytime using the command \"exit\" or Ctrl+C.\n");

		while (true)
		{
			Console.Write("> ");
			string? input = Console.ReadLine();
			if (input == null) continue;
			input = input.Trim();

			string[] splittedInput = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			string command = splittedInput[0].ToLower();

			string[] args = { };
			if (splittedInput.Length > 1) args = splittedInput[1..];

			Commands.HandleCommand(command, args);
			Console.WriteLine();
		}
	}
}