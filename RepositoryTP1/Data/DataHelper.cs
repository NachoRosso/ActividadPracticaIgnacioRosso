using Microsoft.Data.SqlClient;

using System.Data;

namespace RepositoryTP1.Data
{
    public class DataHelper
    {
        private SqlConnection _connection;
        private static DataHelper _instance;

        public DataHelper()
        {
            _connection = new SqlConnection(Properties.Resources.connectionString);
        }

        public static DataHelper GetInstance()
        {
            if (_instance is null)
            {
                _instance = new DataHelper();
            }

            return _instance;
        }

        public DataTable ExecuteSPQuery(string sp)
        {
            var dt = new DataTable();

            try
            {
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (_connection.State != ConnectionState.Open)
                        _connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al ejecutar el SP '{sp}': {ex.Message}", ex);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return dt;
        }

        public DataTable ExecuteSPQuery(string sp, List<SqlParameter> parameters)
        {
            var dt = new DataTable();

            try
            {
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters is not null && parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    if (_connection.State != ConnectionState.Open)
                        _connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al ejecutar el SP '{sp}': {ex.Message}", ex);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return dt;
        }

        public int ExecuteSPNonQueryInt(string sp, List<SqlParameter> parameters)
        {
            try
            {
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null && parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    if (_connection.State != ConnectionState.Open)
                        _connection.Open();

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al ejecutar el SP '{sp}': {ex.Message}", ex);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }
        }

        public bool ExecuteSPNonQueryBool(string sp, List<SqlParameter> parameters)
        {
            try
            {
                using (var cmd = new SqlCommand(sp, _connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null && parameters.Count > 0)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    if (_connection.State != ConnectionState.Open)
                        _connection.Open();

                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al ejecutar el SP '{sp}': {ex.Message}", ex);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }
        }

        public int ExecuteSPNonQueryTransac(string sp, List<SqlParameter> parameters)
        {
            return 0;
        }

        public SqlConnection GetConnection()
        {
            return _connection;
        }
    }
}
