using ProyectoFinal.Handling;

namespace ProyectoFinal;

public class Program
{

	public static void Main()
	{
		Directory.CreateDirectory("data");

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