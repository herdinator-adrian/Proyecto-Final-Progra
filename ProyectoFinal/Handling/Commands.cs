using ProyectoFinal.Database;
using ProyectoFinal.Database.Data;
using ProyectoFinal.Extensions;
using ProyectoFinal.Formatting;
using ProyectoFinal.Handling.Logs;

namespace ProyectoFinal.Handling;

public struct Command
{
	public required string name;
	public required string nomenclature;
	public required string description;
	public string example;
	public required int minArgs, maxArgs;
	public required string argsDescription;
	public required Action<Command, string[]> Action;

	public Command()
	{
	}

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
				nomenclature = "create <nombre> <tiposDeDatos>",
				description = "Crea una nueva tabla con los tipos de datos dados y permite dar un nombre a cada columna.",
				minArgs = 2,
				maxArgs = 2,
				argsDescription = """
				nombre - [texto] (e.g. productos)

				tiposDeDato - [combinación tipo de dato con nombre] (e.g. int:contador,string:nombre,bool:enVenta,decimal:precio,datetime:cumpleaños...)
				""",
				example = "create users int:índice,string:nombre,decimal:salario",
				Action = Create,
			}
		},
		{
			"override", new Command
			{
				name = "override",
				nomenclature = "override <nombre> <datos>",
				description = "Reemplaza completamente los datos de una tabla con otros.",
				minArgs = 2,
				maxArgs = 100,
				argsDescription = """
				nombre - [texto] (e.g. productos)

				datos - [listas] (e.g. 0,1.0,Ramírez 1,1.5,González...) {Las filas son separadas por espacios, mientras que cada dato en una fila es separado por comas (,).}
				""",
				example = "override users 0,1.0,Ramírez 1,1.5,González",
				Action = Override,
			}
		},
		{
			"add", new Command
			{
				name = "add",
				nomenclature = "add <nombre> <datos>",
				description = "Añade una fila o varias en una tabla seleccionada con los datos dados. Los datos tienen que ser del mismo tipo de la tabla.",
				minArgs = 2,
				maxArgs = 100,
				argsDescription = """
				nombre - [texto] (e.g. productos)

				datos - [listas] (e.g. 0,1.0,Ramírez 1,1.5,González...) {Las filas son separadas por espacios, mientras que cada dato en una fila es separado por comas (,).}
				""",
				example = "add users 0,1.0,Ramírez 1,1.5,González",
				Action = AddData,
			}
		},
		{
			"update", new Command
			{
				name = "update",
				nomenclature = "update <nombre> <datos> <fila> <columna>",
				description = "Reemplaza el valor de un dato, determinado con el índice de fila y columna, por uno dado. El valor dado tiene que ser del mismo tipo que el de la columna.",
				minArgs = 4,
				maxArgs = 4,
				argsDescription = """
				nombre - [texto] (e.g. productos)

				datos - [listas] (e.g. 0,1.0,Ramírez 1,1.5,González...) {Las filas son separadas por espacios, mientras que cada dato en una fila es separado por comas (,).}

				fila - [entero] (e.g. 0 a rango de filas)

				columna - [entero o texto] (e.g. 0 a rango de columnas o nombre de la columna si aplica)
				""",
				example = "update users Ramírez 1 2",
				Action = Update,
			}
		},
		{
			"delete", new Command
			{
				name = "delete",
				nomenclature = "delete <nombre> (<fila>) (<comparación> <valorParaComparar> <columna>)",
				description = "Borra filas determinadas de una tabla.",
				minArgs = 2,
				maxArgs = 4,
				argsDescription = """
				(2 sobrecargas)

				1. 
					nombre - [texto] (e.g. productos)

					fila - [lista de enteros] (e.g. 0 a rango de filas: 0,1,3,4...)

				2.
					nombre - [texto] (e.g. productos)

					comparación - [comparación] (e.g. > (mayor), < (menor a), = (igual), != (diferente de)...) {Determinará cómo se comparará el valor para comparar con los datos de la columna elegida.}
				
					valorParaComparar - [valor] (e.g. texto...) {Comparará este valor con todos los valores de la columna elegida con el índice para devolver las filas que coinciden.}
				
					columna - [entero o texto] (e.g. 0 a rango de columnas o nombre de la columna si aplica)
				""",
				example = "delete users 1,2; delete users == Ramírez 2",
				Action = Delete,
			}
		},
		{
			"stock", new Command
			{
				name = "stock",
				nomenclature = "stock <nombre> <valorDeStock> <añadirValor> (<fila>) (<comparación> <valorParaComparar> <columna>)",
				description = "Modifica el valor de stock de una o varias filas en una tabla.",
				minArgs = 4,
				maxArgs = 6,
				argsDescription = """
				(2 sobrecargas)

				1. 
					nombre - [texto] (e.g. productos)

					valorDeStock - [entero] (e.g. 10)

					añadirValor - [booleano] (e.g. true o false) {Determinará si el valorDeStock será añadido/restado (true) o será directamente establecido (false).}

					fila - [lista de enteros] (e.g. 0 a rango de filas: 0,1,3,4...)

				2.
					nombre - [texto] (e.g. productos)

					valorDeStock - [entero] (e.g. 10)

					añadirValor - [booleano] (e.g. true o false) {Determinará si el valorDeStock será añadido/restado (true) o será directamente establecido (false).}

					comparación - [comparación] (e.g. > (mayor), < (menor a), = (igual), != (diferente de)...) {Determinará cómo se comparará el valor para comparar con los datos de la columna elegida.}
				
					valorParaComparar - [valor] (e.g. texto...) {Comparará este valor con todos los valores de la columna elegida con el índice para devolver las filas que coinciden.}
				
					columna - [entero o texto] (e.g. 0 a rango de columnas o nombre de la columna si aplica)
				""",
				example = "stock productos 10 true 2; stock productos 10 false == Computadoras 2",
				Action = SetStock,
			}
		},
		{
			"total_value", new Command
			{
				name = "total_value",
				nomenclature = "total_value <nombre>",
				description = "Muestra el valor total del inventario de cada producto en una tabla (precio * stock).",
				minArgs = 1,
				maxArgs = 1,
				argsDescription = """
				nombre - [texto] (e.g. productos)
				""",
				example = "total_value productos",
				Action = TotalValue,
			}
		},
		{
			"purge", new Command
			{
				name = "purge",
				nomenclature = "purge <nombre>",
				description = "Borra todas las filas que tienen el valor de stock en 0.",
				minArgs = 1,
				maxArgs = 1,
				argsDescription = """
				nombre - [texto] (e.g. productos)
				""",
				example = "purge",
				Action = Purge,
			}
		},
		{
			"search", new Command
			{
				name = "search",
				nomenclature = "search <nombre> <comparación> <valorParaComparar> <columna>",
				description = "Busca comparando un valor con los valores de una determinada columna en una tabla, mostrando todas las filas que coinciden.",
				minArgs = 4,
				maxArgs = 4,
				argsDescription = """
				nombre [texto] (e.g. productos)

				comparación - [comparación] (e.g. > (mayor), < (menor a), = (igual), != (diferente de)...) {Determinará cómo se comparará el valor para comparar con los datos de la columna elegida.}

				valorParaComparar - [valor] (e.g. texto...) {Comparará este valor con todos los valores de la columna elegida con el índice para devolver las filas que coinciden.}

				columna - [entero o texto] (e.g. 0 a rango de columnas o nombre de la columna si aplica)
				""",
				example = "search products == computadoras 1",
				Action = Search,
			}
		},
		{
			"search_all", new Command
			{
				name = "search_all",
				nomenclature = "search_all <nombre> <valorParaComparar>",
				description = "Busca comparando un valor con los valores de todas las columnas de una tabla, mostrando todas las filas que coinciden. Solo escoge los valores exactamente iguales.",
				minArgs = 2,
				maxArgs = 2,
				argsDescription = """
				nombre [texto] (e.g. productos)

				valorParaComparar - [valor] (e.g. texto...) {Comparará este valor con todos los valores de la columna elegida con el índice para devolver las filas que coinciden.}
				""",
				example = "search_all products computadoras",
				Action = SearchAll,
			}
		},
		{
			"show", new Command
			{
				name = "show",
				nomenclature = "show <nombre> <últimasFilasAMostrar> <columnasAExcluir>",
				description = "Muestra de una forma organizada los datos de una tabla.",
				minArgs = 1,
				maxArgs = 3,
				argsDescription = """
				nombre - [texto] (e.g. productos)

				ultimasFilasAMostrar - (opcional) [entero] (e.g. 5) {Mostrará las últimas n filas.}

				columnasAExcluir - (opcional) [lista de enteros] (e.g. 0,2,3...)
				
				""",
				example = "show products 2,3",
				Action = Show,
			}
		},
		{
			"tables", new Command
			{
				name = "tables",
				nomenclature = "tables",
				description = "Muestra una vista de todas las tablas que se han creado.",
				minArgs = 0,
				maxArgs = 0,
				argsDescription = """
				No necesita argumentos.
				""",
				example = "tables",
				Action = Tables,
			}
		},
		{
			"logs", new Command
			{
				name = "logs",
				nomenclature = "logs <últimoCambiosAMostrar>",
				description = "Muestra los últimos cambios que se han hecho a la base de datos con fecha y hora.",
				minArgs = 0,
				maxArgs = 1,
				argsDescription = """
				últimosCambiosAMostrar - (opcional) [entero] (e.g. 5) {Mostrará los últimas n cambios.}
				""",
				example = "logs 5",
				Action = Logs,
			}
		},
		{
			"help", new Command
			{
				name = "help",
				nomenclature = "help <comando>",
				description = "Despliega un menú de información sobre los comandos.",
				minArgs = 0,
				maxArgs = 1,
				argsDescription = """
				comando - (opcional) [texto] (e.g. create)
				""",
				example = "help create",
				Action = Help,
			}
		},
		{
			"exit", new Command
			{
				name = "exit",
				nomenclature = "exit",
				description = "Cierra el programa.",
				minArgs = 0,
				maxArgs = 0,
				argsDescription = """
				No necesita argumentos
				""",
				example = "exit",
				Action = Exit,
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

		Console.WriteLine($"\"{commandKey}\" no es un comando.");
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

		//command.Action?.Invoke(command, args);
		try
		{
			command.Action?.Invoke(command, args);
		}
		catch (Exception e)
		{
			Console.WriteLine($"<Error> El commando \"{command.name}\" no pudo realizarse: " + e.Message);
			return;
		}
	}

	private static void Create(Command command, string[] args)
	{
		string[] splits = args[1].Split(",", StringSplitOptions.TrimEntries);

		if (Inventory.TableExists(args[0]))
		{
			Console.WriteLine($"Ya hay una tabla con el nombre de {args[0]}.");

			if (!Formatter.WriteYesNoQuestion("¿Desea reescribirlo?")) return;
		}

		ColumnConfig[] columnConfigs = Inventory.ParseColumnDataTypes(splits);

		Inventory.NewTable(args[0], columnConfigs);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Nueva tabla con nombre de \"{args[0]}\" creada.");
	}

	private static void Override(Command command, string[] args)
	{
		if (!Formatter.WriteYesNoQuestion("Esta acción borrará los datos de la tabla y los reemplazará por completo con los datos dados. ¿Desea continuar?")) 
			return;

		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);

		object[,] data = Inventory.ReadInputData(dataTypes, args[1..]);

		Inventory.OverrideData(args[0], data);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Datos reemplazados a \"{args[0]}\" de forma exitosa.");
	}

	private static void AddData(Command command, string[] args)
	{
		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);

		object[,] data = Inventory.ReadInputData(dataTypes, args[1..]);

		Inventory.AddData(args[0], data);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Datos ({string.Join(" ", args[1..])}) añadidos a \"{args[0]}\" de forma exitosa.");
	}

	private static void Update(Command command, string[] args)
	{
		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);
		int row = args[2].ParseToInt();
		int col = TryGetColumn(args[0], args[3]);

		(object pastVal, object newVal) = Inventory.UpdateData(args[0], dataTypes[col].DataType.ConvertDataByDataType(args[1]), row, col);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Dato \"{pastVal.ToString()}\" cambiado a \"{newVal.ToString()}\" en la posición ({col},{row}) en la tabla \"{args[0]}\" de forma exitosa.");
	}
	
	private static void Delete(Command command, string[] args)
	{
		if (args.Length != 2 && args.Length != 4)
			throw new ArgumentException("Elige una sobrecarga en este comando.");

		int[] rows = new int[0]; object[,] data = new object[,] {};
		if (args.Length == 2)
		{
			rows = args[1].ParseArrayToInt();

			data = Inventory.GetRows(args[0], rows).ToMatrix();
		}
		else if (args.Length == 4)
		{
			ComparisonOperators comparison = Comparisons.ParseComparison(args[1]);
			int col = TryGetColumn(args[0], args[3]);

			(rows, data) = Inventory.Search(args[0], args[2], col, comparison);
		}

		Console.WriteLine("Los siguientes datos serán eliminados:");
		Inventory.PrintData(data);

		if (!Formatter.WriteYesNoQuestion("¿Estás seguro de que quieres continuar?"))
			return;

		Inventory.DeleteData(args[0], rows);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Datos borrados en las filas {rows.ToString(", ")} en la tabla \"{args[0]}\" de forma exitosa.");
	}
	
	private static void SetStock(Command command, string[] args)
	{
		if (args.Length != 4 && args.Length != 6)
			throw new ArgumentException("Elige una sobrecarga en este comando.");

		int[] rows = new int[] {}; object[,] data = new object[,] {};
		if (args.Length == 4)
		{
			rows = args[3].ParseArrayToInt();

			data = Inventory.GetRows(args[0], rows).ToMatrix();
		}
		else if (args.Length == 6)
		{
			ComparisonOperators comparison = Comparisons.ParseComparison(args[3]);
			int col = TryGetColumn(args[0], args[5]);

			(rows, data) = Inventory.Search(args[0], args[4], col, comparison);
		}

		Console.WriteLine("Los siguientes datos se modificarán de:");
		Inventory.PrintData(data);

		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);
		int value = args[1].ParseToInt();
		bool add = args[2].ParseToBool();

		data = Inventory.SetStocksInData(value, add, dataTypes, data);

		Console.WriteLine("a");
		Inventory.PrintData(data);

		if (!Formatter.WriteYesNoQuestion("¿Estás seguro de que quieres continuar?"))
			return;

		Inventory.SetStocks(args[0], value, add, rows);
		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Valores de stock modificados en las filas {rows.ToString(", ")} en la tabla \"{args[0]}\" de forma exitosa.");
	}

	private static void TotalValue(Command command, string[] args)
	{
		ColumnConfig[] configs = Inventory.GetDataType(args[0]);
		(object[,] data, int[] rowIndexes) = Inventory.GetData(args[0]);

		string[] columnNames = { "Precio", "Stock", "Id" };

		int[] columnIndexes = columnNames.Select(x => configs.GetColumnIndexByName(x)).ToArray();
		int priceCol = columnIndexes[0];
		int stockCol = columnIndexes[1];

		decimal[] valuesRow = new decimal[data.GetLength(0)];
		for (int r = 0; r < data.GetLength(0); r++)
			valuesRow[r] = (decimal) data[r, priceCol] * Convert.ToInt32(data[r, stockCol]);

		configs = configs.AppendValue(new ColumnConfig(DataType.CURRENCY, "Valor_Total"));
		data = data.AppendColumn(valuesRow);

		Inventory.PrintData(
			data,
			configs,
			null,
			100,
			null //Enumerable.Range(0, configs.Length).Where(c => !columnIndexes.Contains(c)).ToArray()
			);

		Console.WriteLine();
		Console.WriteLine("El valor final y total del conjunto de productos es:");
		Console.WriteLine();
		Console.WriteLine(valuesRow.Sum() + "$");
		Console.WriteLine();
	}

	private static void Purge(Command command, string[] args)
	{
		Console.WriteLine("Las entradas que contengan un stock de 0 serán eliminadas.");
		if (!Formatter.WriteYesNoQuestion("¿Estás seguro de que quieres continuar?"))
			return;
		Inventory.GetOutOfStock(args[0]);

		Inventory.PrintTable(args[0]);

		LogManager.AddLog(command, $"Valores de stock en 0 eliminados en la tabla \"{args[0]}\" de forma exitosa.");
	}

	private static void Show(Command command, string[] args)
	{
		int[]? columnsToPass = null;
		if (args.Length >= 3)
			columnsToPass = args[2].ParseArrayToInt();
		
		int rowsToShow = 100; 
		if (args.Length >= 2) 
			rowsToShow = args[1].ParseToInt();

		Inventory.PrintTable(args[0], rowsToShow, columnsToPass);
	}

	private static void Search(Command command, string[] args)
	{
		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);

		ComparisonOperators comparison = Comparisons.ParseComparison(args[1]);
		int col = TryGetColumn(args[0], args[3]);

		(int[] rowsIndexCol, object[,] data) = Inventory.Search(args[0], args[2], col, comparison);

		Inventory.PrintData(data, dataTypes, rowsIndexCol);
	}
	
	private static void SearchAll(Command command, string[] args)
	{
		ColumnConfig[] dataTypes = Inventory.GetDataType(args[0]);

		(int[] rowsIndexCol, object[,] data) = Inventory.SearchAll(args[0], args[1]);

		Inventory.PrintData(data, dataTypes, rowsIndexCol);
	}

	private static void Tables(Command command, string[] args)
	{
		Console.WriteLine();

		string[] files = Inventory.GetTables();

		if (files.Length == 0)
		{
			Console.WriteLine("No hay tablas a mostrar. Para crear una tabla, usa el comando \"create\".");
			return;
		}

		for (int i = 0; i < files.Length; i++)
		{
			string file = Path.GetFileName(files[i]);
			DataType[] dataTypes = Inventory.GetDataType(file).ConfigToDataTypes();

			Console.WriteLine($"  |- {file}  {dataTypes.ToString<DataType>()}");
			if (i < files.Length - 1) Console.WriteLine("  |");
		}

		Console.WriteLine();
	}

	private static void Logs(Command command, string[] args)
	{
		if (args.Length == 1)
		{
			LogManager.ShowLogs(args[0].ParseToInt());
			return;
		}
			
		LogManager.ShowLogs();
	}

	public static void Help(Command command, string[] args)
	{
		if (args.Length == 1)
		{
			if (_commands.TryGetValue(args[0], out Command c))
			{
				Formatter.WriteSubtitle(c.name);
				Console.WriteLine(c.description);
				Console.WriteLine();
				Console.WriteLine(c.nomenclature);
				Formatter.DrawLine();
				Formatter.WriteLine("Argumentos:", false);
				Formatter.WriteLine(c.argsDescription, false);
				Formatter.DrawLine();
				Console.WriteLine();
				Console.WriteLine($"[Ejemplo]: {c.example}");
			}
			else
			{
				Console.WriteLine($"El commando \"{args[0]}\" no existe.");
			}
			return;
		}

		Formatter.WriteSubtitle("Tipos de datos");
		Console.WriteLine("""
		- id: guid único

			Ejemplo: 6c8406d5-b9b8-4eab-92e9-53612a4f9dd6
		
		- int: números enteros positivos y negativos 

			Ejemplo: -12
		
		- stock: números enteros positivos (el mínimo es 0)

			Ejemplo: 12

		- string: cadena de texto. 

			Ejemplo: Hola

		- decimal: números decimales positivos y negativos

			Ejemplo: -4.5
		
		- currency: números decimales positivos (el mínimo es 0)

			Ejemplo: 4.5

		- bool: valores booleanos. 

			Ejemplo: true o false

		- datetime: fecha y hora. En formato de dd/MM/yyyy-HH:mm

			Ejemplo: 01/12/2026-08:38
		""");

		Formatter.WriteSubtitle("Comandos");
		Console.WriteLine("Para ver más detalles de un comando en específico, escribe help {comando}");
		Formatter.DrawLine();
		foreach (Command c in _commands.Values)
		{
			Formatter.WriteLine($"[{c.name}] - {c.description}", false);
			Formatter.WriteLine($"	Ejemplo: {c.example}", false);
		}
	}

	public static void Exit(Command command, string[] args) => Environment.Exit(0);

	#region Helper

	private static int TryGetColumn(string name, string arg)
	{
		if (int.TryParse(arg, out int col))
			return col;

		ColumnConfig[] dataTypes = Inventory.GetDataType(name);
		try
		{
			return dataTypes.GetColumnIndexByName(arg);
		}
		catch
		{
			throw new ArgumentException($"La columna con el índice o nombre {arg} no existe en la tabla {name}.");
		}
	}

	#endregion
}
