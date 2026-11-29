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
	/// Compare two IComparable values with a the chosen comparison operator and returns whether the condicion is met.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="value1"></param>
	/// <param name="value2"></param>
	/// <param name="comparison"></param>
	/// <returns></returns>
	/// <exception cref="InvalidOperationException"></exception>
	/// <exception cref="ArgumentOutOfRangeException"></exception>
	public static bool Compare<T>(this T value1, T value2, ComparisonOperators comparison)
	{
		if ((typeof(T) == typeof(bool) || typeof(T) == typeof(Guid)) && comparison != ComparisonOperators.EQUAL && comparison != ComparisonOperators.UNEQUAL)
			throw new InvalidOperationException("Los valores booleanos solo admiten comparaciones == y !=");

		int result = ((IComparable<T>)value1!).CompareTo(value2);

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
