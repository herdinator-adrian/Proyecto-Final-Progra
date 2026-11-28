public enum DataType
{
	INT,
	STRING,
	DECIMAL,
	BOOL,
	DATETIME,
}

public static class DataTypes
{
	public static readonly IReadOnlyDictionary<DataType, Type> Types =
		new Dictionary<DataType, Type>
		{
			[DataType.INT] = typeof(int),
			[DataType.DECIMAL] = typeof(float),
			[DataType.STRING] = typeof(string),
			[DataType.BOOL] = typeof(bool),
			[DataType.DATETIME] = typeof(DateTime)
		};
}