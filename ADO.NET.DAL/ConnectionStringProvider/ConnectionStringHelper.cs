using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using DotNetEnv;

namespace ADO.NET.DAL.ConnectionStringProvider
{
    internal class ConnectionStringHelper
    {
        public static string FromJson(string jsonPath = "appsettings.json")
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile(jsonPath)
                .Build();
            return config.GetConnectionString("Test");
        }

        public static string FromEnv(string envPath = ".env")
        {
            Env.Load(envPath);
            return Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
        }

        public static string GetTestConnectionString()
        {
            var fromJson = FromJson();
            if (!string.IsNullOrEmpty(fromJson))
                return fromJson;

            var fromEnv = FromEnv();
            if (!string.IsNullOrEmpty(fromEnv))
                return fromEnv;

            throw new InvalidOperationException("Строка подключения не найдена ни в JSON, ни в .env");
        }
    }
}
