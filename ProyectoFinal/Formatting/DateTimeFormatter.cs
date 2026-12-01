using System.Globalization;

namespace ProyectoFinal.Formatting;

public static class DateTimeFormatter
{
	private static readonly string[] formats =
	{
		"yyyyMMddHHmm",
		"dd/MM/yyyy-HH:mm",
		"dd/MM/yyyy"
	};

	public static string FormatUserDate(this string date) => ParseDate(date).FormatUserDate();
	public static string FormatUserDate(this DateTime date)
	{
		if (date.TimeOfDay == TimeSpan.Zero)
			return date.ToString("dd/MM/yyyy");

		return date.ToString("dd/MM/yyyy-HH:mm");
	}
	public static string FormatDatabaseDate(this string date) => ParseDate(date).FormatDatabaseDate();
	public static string FormatDatabaseDate(this DateTime date) => date.ToString("yyyyMMddHHmm");

	public static DateTime ParseDate(this string date)
	{
		if (!DateTime.TryParseExact(
			date,
			formats,
			CultureInfo.InvariantCulture,
			DateTimeStyles.None,
			out DateTime parsedDate))
			throw new FormatException($"El formato en la fecha {date} es inválida. Si intentaste escribir una fecha, intenta este formato: dd/MM/yyyy-HH:mm");
		return parsedDate;
	}
}
