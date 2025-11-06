using Microsoft.VisualStudio.TestPlatform.PlatformAbstractions.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.Backend
{
    public class DBConnectionStrings
    {
        public static string DBConnectionStr = "";

        /// <summary>
        /// Sets the database connection to the chosen environment
        /// </summary>
        /// <param name="testEnvironment"></param>
        internal static void SetDBConnectionString(Envirnoment testEnvironment = Envirnoment.SysTest)
        {
            var config = new ConfigurationBuilder()
            .AddJsonFile("AppConfig.json")
            .Build();

            if (testEnvironment == Envirnoment.SysTest) DBConnectionStr = config["SysTestDB"];
            else if (testEnvironment == Envirnoment.Dev) DBConnectionStr = config["DevDB"];
            else if (testEnvironment == Envirnoment.UAT) DBConnectionStr = config["UATDB"];
            else if (testEnvironment == Envirnoment.Staging) DBConnectionStr = config["PreStagingDB"];
            //else if (testEnvironment == Envirnoment.Live) DBConnectionStr = config[""];
        }
    }
}
