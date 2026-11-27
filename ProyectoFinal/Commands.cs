using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;


public struct Command
{
	public required string name;
	public required string description;
	public required int minArgs, maxArgs;
	public required string argsDescription;
	public required Action<string[]> Action;

	public bool AllowedArgsCount(string[] args) => AllowedArgsCount(args.Length);
	public bool AllowedArgsCount(int args) => (minArgs == 0 && maxArgs == 0) || (minArgs <= args && args <= maxArgs);
}


public static class Commands
{
	private static readonly Dictionary<string, Command> _commands = new Dictionary<string, Command>
	{
		{
			"create", new Command
			{
				name = "create",
				description = "Crea una nueva tabla con los tipos de datos dados.",
				minArgs = 2,
				maxArgs = 2,
				argsDescription = """
				nombre [texto] (e.g. productos)
				tiposDeDato [tipos de dato] (e.g. int,string,bool,decimal,datetime...)
				""",
				Action = Create,
			}
		},
		{
			"add", new Command
			{
				name = "add",
				description = "Añade una fila o varias en una tabla seleccionada con los datos dados. Los datos tienen que ser del mismo tipo de la tabla.",
				minArgs = 2,
				maxArgs = 100,
				argsDescription = """
				nombre [texto] (e.g. productos)
				datos [listas] (e.g. 0,1.0,Ramírez 1,1.5,González...)
				Las filas son separadas por espacios, mientras que cada dato en una fila es separado por comas (,).
				""",
				Action = AddData,
			}
		},
		{
			"search", new Command
			{
				name = "search",
				description = "Busca de forma específica una fila en una tabla.",
				minArgs = 1,
				maxArgs = 3,
				argsDescription = """
				nombre [texto] (e.g. productos)
				índiceDeColumna [entero] (e.g. 5) {Él índice de los valores de la columna con la que se comparará el valor dado.}
				comparación [comparación] (e.g. > (mayor), < (menor a), =...) {Determinará cómo se comparará el valor para comparar con los datos de la columna elegida.}
				valorParaComparar [valor] (e.g. texto...) {Comparará este valor con todos los valores de la columna elegida con el índice para devolver las filas que coinciden.}
				""",
				Action = Show,
			}
		},
		{
			"show", new Command
			{
				name = "show",
				description = "Muestra de una forma organizada los datos de una tabla.",
				minArgs = 1,
				maxArgs = 3,
				argsDescription = """
				nombre [texto] (e.g. productos)
				ultimasFilasAMostrar [entero] (e.g. 5) {Mostrará las últimas n filas.}
				columnasAMostrar [lista] (e.g. 0,2,3...)
				
				""",
				Action = Show,
			}
		},
		{
			"tables", new Command
			{
				name = "tables",
				description = "Muestra una vista que enseña todas las tablas que se han creado.",
				minArgs = 0,
				maxArgs = 0,
				argsDescription = """
				No necesita argumentos.
				""",
				Action = Tables,
			}
		},
		{
			"help", new Command
			{
				name = "help",
				description = "Despliega un menú de información sobre las acciones.",
				minArgs = 0,
				maxArgs = 1,
				argsDescription = """
				comando [texto] (e.g. create)
				""",
				Action = Help,
			}
		},
	};


	public static void HandleCommand(string commandKey, string[] args)
	{
		if (_commands.TryGetValue(commandKey, out Command command))
		{
			CommandMiddleware(command, args);
			return;
		}

		Console.WriteLine($"\"{command}\" is not a command.");
	}

	private static void CommandMiddleware(Command command, string[] args)
	{
		// Make sure the args are between the min and max.
		if (!command.AllowedArgsCount(args))
		{
			Console.WriteLine("Error al tratar de llamar el comando.\n");
			if (command.minArgs == command.maxArgs)
				Console.WriteLine($"Comando \"{command.name}\" necesita {command.minArgs} argumentos");
			else
				Console.WriteLine($"Comando \"{command.name}\" necesita mínimo {command.minArgs} argumentos, máximo {command.maxArgs}.");

			Console.WriteLine(command.argsDescription);
			return;
		}


		command.Action?.Invoke(args);
		try
		{
			//command.Action?.Invoke(args);
		}
		catch (Exception e)
		{
			Console.WriteLine($"El commando \"{command.name}\" no pudo realizarse: " + e.Message);
			return;
		}
	}

	private static void Create(string[] args)
	{
		string[] splits = args[1].Split(",");

		DataType[] dataTypes = Inventory.ParseDataTypes(args[1]);

		Inventory.NewTable(args[0], dataTypes);

		Console.WriteLine($"Nueva tabla con nombre de \"{args[0]}\" creada.");
	}

	private static void AddData(string[] args)
	{
		DataType[] dataTypes = Inventory.GetDataType(args[0]);

		object[,] matrix = Inventory.ParseMatrix(dataTypes, args[1..]);

		Inventory.AddData(args[0], matrix);

		Console.WriteLine($"Datos añadidos a \"{args[0]}\" de forma exitosa.");
	}

	public static void Show(string[] args)
	{
		Console.WriteLine();

		Formatter.WriteSubtitle(args[0].Capitalize());

		object[,] data = Inventory.GetData(args[0]);

		int[] columnsToPass = { };
		if (args.Length >= 3)
			columnsToPass = args[2].ParseToInt();

		int rowsToShow = data.GetLength(0); 
		if (args.Length >= 2) 
			rowsToShow = Convert.ToInt32(args[1]);

		DataType[] dataTypes = Inventory.GetDataType(args[0]);

		int[] columnLengths = new int[data.GetLength(1)];

		for (int c = 0; c < data.GetLength(1); c++)
		{
			if (columnsToPass.Contains(c)) continue;

			columnLengths[c] = dataTypes[c].ToString()!.Length;

			for (int r = 0; r < data.GetLength(0); r++)
			{
				int size = data[r, c].ToString()!.Length;

				if (columnLengths[c] < size)
					columnLengths[c] = size;
			}
		}
		
		WriteColumnData(dataTypes);

		Console.WriteLine();
		//Console.WriteLine(new string('-', columnLengths.Sum() + 3 * (columnLengths.Length - columnsToPass.Length)));

		object[][] arrOfArrs = data.MatrixToArrayOfArrays();
		for (int r = Math.Clamp(data.GetLength(0) - rowsToShow, 0, data.GetLength(0) - 1); r < arrOfArrs.Length; r++)
		{
			Console.WriteLine();
			WriteColumnData(arrOfArrs[r]);
		}

		void WriteColumnData<T>(T[] d) where T : notnull
		{
			for (int c = 0; c < d.Length; c++)
			{
				if (columnsToPass.Contains(c)) continue;

				if (columnLengths[c] < d[c].ToString()!.Length)
				{
					Console.WriteLine($"Error en columna {c}: {columnLengths[c]} < {d[c].ToString()!.Length}");
					break;
				}

				string spaces = new string(' ', columnLengths[c] - d[c].ToString()!.Length);

				Console.Write($"| {d[c].ToString()!} {spaces}");
			}
		}

		Console.WriteLine();
	}

	public static void Tables(string[] args)
	{
		Console.WriteLine();

		string[] files = Inventory.GetTables();
		for (int i = 0; i < files.Length; i++)
		{
			string file = Path.GetFileName(files[i]);
			try
			{
				DataType[] dataTypes = Inventory.GetDataType(file);

				Console.WriteLine($"  |- {file}  {dataTypes.ToString<DataType>()}");
				if (i < files.Length - 1) Console.WriteLine("  |");
			}
			catch
			{
				continue;
			}

			
		}

		Console.WriteLine();
	}

	public static void Help(string[] args)
	{
		if (args.Length == 1)
		{
			if (_commands.TryGetValue(args[0], out Command command))
			{
				Formatter.WriteSubtitle(command.name);
				Formatter.WriteLine(command.description);
				Formatter.DrawLine();
				Formatter.WriteLine("Argumentos:");
				Formatter.WriteLine(command.argsDescription);
			}
			else
			{
				Console.WriteLine($"El commando \"{args[0]}\" no existe.");
			}
			return;
		}

		Formatter.WriteSubtitle("Tipos de datos");
		Formatter.WriteLine("""
		- int: números enteros. 
			Ejemplo: 12
		- string: cadena de texto. 
			Ejemplo: Hola
		- decimal: números decimales 
			Ejemplo: 4.5
		- bool: valores booleanos. 
			Ejemplo: true o false
		- datetime: fecha y hora. 
			Ejemplo: 
		""");

		Formatter.WriteSubtitle("Comandos");
		Formatter.WriteLine("Para ver más detalles de un comando en específico, escribe help {comando}");
		Formatter.DrawLine();
		foreach (Command command in _commands.Values)
		{
			Formatter.WriteLine($"{command.name} - {command.description}");
		}
	}

	public static void Exit() => Environment.Exit(0);
}
