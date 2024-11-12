namespace DesignPattern.Factory
{
    /**
     * <summary>This is the Creator class, that declares factory method</summary>
     */
    public static class DatabaseFactory
    {
        public static IDatabase CreateDatabase(DatabaseType databaseType)
        {
            switch (databaseType)
            {
                case DatabaseType.SqlServer:
                    return new SqlServerDatabase();
                case DatabaseType.Oracle:
                    return new OracleDatabase();
                default:
                    throw new ArgumentException(
                        "Provided Database doesn't have respective concrete database implementation!");
            }
        }
    }
}
