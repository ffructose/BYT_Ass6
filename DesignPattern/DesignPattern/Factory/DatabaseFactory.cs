namespace DesignPattern.Factory
{
    public static class DatabaseFactory
    {
        public static IDatabase CreateDatabase(DatabaseType dt)
        {
            if (dt == DatabaseType.SqlServer)
            {
                return new SqlServerDatabase();
            }

            return new OracleDatabase();
        }

    }
}
