using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace SportsAPI.EntityFrameworkCore
{
    public static class SportsAPIDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<SportsAPIDbContext> builder, string connectionString)
        {
            builder.UseMySql(connectionString, MySqlServerVersion.AutoDetect(connectionString));
        }

        public static void Configure(DbContextOptionsBuilder<SportsAPIDbContext> builder, DbConnection connection)
        {
            builder.UseMySql(connection, MySqlServerVersion.AutoDetect(connection.ConnectionString));
        }
    }
}
