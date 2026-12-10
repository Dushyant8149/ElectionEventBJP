using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ElectionCampaign
{
    public class Database
    {
        private SqlConnection cn;
        private string connectionName;

        public Database()
        {
            connectionName = "ElectionDB";
        }

        public Database(string name)
        {
            connectionName = name;
        }

        private void openConnection()
        {
            if (cn == null)
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[connectionName];
                if (settings == null)
                {
                    throw new Exception("Connection string not found: " + connectionName);
                }
                cn = new SqlConnection(settings.ConnectionString);
            }

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();
            }
        }

        private void closeConnection()
        {
            if (cn != null && cn.State == ConnectionState.Open)
            {
                cn.Close();
            }
        }

        public DataSet getData(string procedureName, SqlParameter[] sparam)
        {
            try
            {
                DataSet ds = new DataSet();
                openConnection();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = procedureName;
                    cmd.Connection = cn;

                    if (sparam != null)
                    {
                        cmd.Parameters.AddRange(sparam);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(ds);
                    }
                }
                return ds;
            }
            finally
            {
                closeConnection();
            }
        }

        public void performOperation(string procedureName, SqlParameter[] sp)
        {
            try
            {
                openConnection();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = procedureName;
                    cmd.Connection = cn;

                    if (sp != null)
                    {
                        cmd.Parameters.AddRange(sp);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                closeConnection();
            }
        }
    }
}