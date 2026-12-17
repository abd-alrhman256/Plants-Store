using Dapper;
using System.Data;

namespace FinalProject.Infra.Common
{
    public class OracleBoolHandler : SqlMapper.TypeHandler<bool>
    {
        public override void SetValue(IDbDataParameter parameter, bool value)
        {
            parameter.Value = value ? 1 : 0;
        }

        public override bool Parse(object value)
        {
            return Convert.ToDecimal(value) != 0;
        }
    }

    public class OracleNullableBoolHandler : SqlMapper.TypeHandler<bool?>
    {
        public override void SetValue(IDbDataParameter parameter, bool? value)
        {
            parameter.Value = value.HasValue ? (value.Value ? 1 : 0) : DBNull.Value;
        }

        public override bool? Parse(object value)
        {
            if (value == null || value is DBNull)
            {
                return null;
            }

            return Convert.ToDecimal(value) != 0;
        }
    }
}
