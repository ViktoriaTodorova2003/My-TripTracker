using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace MyTripTrackerLibrary.Storage
{
	public class DBconnection
	{
		private static SqlConnection sqlConnection;
		const string DatabaseConnectionString = "server=mssqlstud.fhict.local;database=dbi500564_i500564vt;uid=dbi500564_i500564vt;password=Jck8skU3Xw;";

		private DBconnection() { }

		public static SqlConnection GetConnection()
		{
			if (sqlConnection == null)
			{
				sqlConnection = new SqlConnection(DatabaseConnectionString);
			}
			return sqlConnection;
		}
	}
}
