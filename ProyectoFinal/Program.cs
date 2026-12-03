using ProyectoFinal.Handling;

namespace ProyectoFinal;

public class Program
{

	public static void Main()
	{
		Directory.CreateDirectory("data");

		Console.WriteLine("=== Bienvenido a Sistema de Gestión de Inventario ===");
		Console.WriteLine();
		Console.WriteLine("Para ver los comandos y más información, escriba el comando \"help\".");
		Console.WriteLine("Puedes abandonar cuando necesites usando el comando \"exit\" o Ctrl+C.");
		Console.WriteLine();

		while (true)
		{
			Console.Write("> ");
			string? input = Console.ReadLine();

			if (input == null) continue;

			input = input.Trim();

			if (input.Length == 0) continue;

			string[] splittedInput = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			string command = splittedInput[0].ToLower();

			string[] args = { };
			if (splittedInput.Length > 1) args = splittedInput[1..];

			Commands.HandleCommand(command, args);
			Console.WriteLine();
		}
	}
}