using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace FinalProject.Infra.Common
{
    public class OracleParameters : SqlMapper.IDynamicParameters
    {
        private readonly List<OracleParameter> parameters = new();

        public void Add(string name, object? value, OracleDbType type)
        {
            parameters.Add(new OracleParameter(name, type)
            {
                Direction = ParameterDirection.Input,
                Value = value ?? DBNull.Value
            });
        }

        public void AddOutput(string name, OracleDbType type)
        {
            parameters.Add(new OracleParameter(name, type)
            {
                Direction = ParameterDirection.Output
            });
        }

        public void AddCursor(string name = "P_RESULT")
        {
            parameters.Add(new OracleParameter(name, OracleDbType.RefCursor)
            {
                Direction = ParameterDirection.Output
            });
        }

        public object? Get(string name)
        {
            var parameter = parameters.FirstOrDefault(item =>
                item.ParameterName.Equals(name, StringComparison.OrdinalIgnoreCase));

            return parameter?.Value;
        }

        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            var oracleCommand = (OracleCommand)command;
            oracleCommand.BindByName = true;

            foreach (var parameter in parameters)
            {
                oracleCommand.Parameters.Add(parameter);
            }
        }

        public static List<T> Query<T>(
            IDbConnection connection,
            string procedureName,
            Action<OracleParameters>? bind = null,
            IDbTransaction? transaction = null)
        {
            var oracleParameters = new OracleParameters();
            bind?.Invoke(oracleParameters);
            oracleParameters.AddCursor();

            return connection.Query<T>(
                procedureName,
                oracleParameters,
                transaction,
                commandType: CommandType.StoredProcedure).ToList();
        }

        public static int Execute(
            IDbConnection connection,
            string procedureName,
            Action<OracleParameters>? bind = null,
            IDbTransaction? transaction = null)
        {
            var oracleParameters = new OracleParameters();
            bind?.Invoke(oracleParameters);

            return connection.Execute(
                procedureName,
                oracleParameters,
                transaction,
                commandType: CommandType.StoredProcedure);
        }
    }
}
