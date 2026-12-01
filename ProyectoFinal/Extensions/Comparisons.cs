using ProyectoFinal.Database.Data;
using ProyectoFinal.Formatting;

namespace ProyectoFinal.Extensions;

public enum ComparisonOperators
{
	EQUAL,
	UNEQUAL,
	LESS,
	GREATER,
	LESS_OR_EQUAL,
	GREATER_OR_EQUAL,
}

public static class Comparisons
{
	/// <summary>
	/// Compare two Comparable values with a the chosen comparison operator and returns whether the condicion is met.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="value1"></param>
	/// <param name="value2"></param>
	/// <param name="comparison"></param>
	/// <returns></returns>
	public static bool CompareObjects(this object value1, object value2, ComparisonOperators comparison)
	{
		if (value1 == null || value2 == null)
			throw new ArgumentNullException("Los valores no pueden ser null.");

		// If they are not the same type, try to convert the values to match.
		if (value1.GetType() != value2.GetType())
		{
			try
			{
				value2 = value1 switch
				{
					Guid => Guid.Parse(value2.ToString()!),
					DateTime => DateTimeFormatter.ParseDate(value2.ToString()!),
					_ => Convert.ChangeType(value2, value1.GetType())
				};
			}
			catch
			{
				return comparison == ComparisonOperators.UNEQUAL;
			}
		}

		return Compare(value1, value2, comparison);
	}

	public static bool Compare<T>(this T value1, T value2, ComparisonOperators comparison)
	{

		if ((value1 is bool || value1 is Guid) &&
			comparison != ComparisonOperators.EQUAL &&
			comparison != ComparisonOperators.UNEQUAL)
			throw new InvalidOperationException("Este tipo de dato solo admite comparaciones == y !=");

		if (value1 is not IComparable comparable)
			throw new ArgumentException("El valor no implementa IComparable.");
	
		int result = comparable.CompareTo(value2);

		return comparison switch
		{
			ComparisonOperators.LESS => result < 0,
			ComparisonOperators.LESS_OR_EQUAL => result <= 0,
			ComparisonOperators.GREATER => result > 0,
			ComparisonOperators.GREATER_OR_EQUAL => result >= 0,
			ComparisonOperators.EQUAL => result == 0,
			ComparisonOperators.UNEQUAL => result != 0,

			_ => throw new ArgumentOutOfRangeException(nameof(comparison))
		};
	}

	public static ComparisonOperators ParseComparison(string text)
	{
		text = text.Trim();

		if (Enum.TryParse(text, true, out ComparisonOperators parsed)) return parsed;

		switch (text)
		{
			case "<":
				return ComparisonOperators.LESS;
			case "<=":
				return ComparisonOperators.LESS_OR_EQUAL;
			case ">":
				return ComparisonOperators.GREATER;
			case ">=":
				return ComparisonOperators.GREATER_OR_EQUAL;
			case "=":
			case "==":
				return ComparisonOperators.EQUAL;
			case "!=":
				return ComparisonOperators.UNEQUAL;
		}

		throw new InvalidOperationException($"\"{text}\" no es un operador de comparación disponible.");
	}
}
