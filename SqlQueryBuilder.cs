using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern1_Piece_jointe_D.Z_17._07._25
{
    public class SqlQueryBuilder
    {
        private SqlQuery _query = new SqlQuery();
        public SqlQueryBuilder SetTable(string table)
        {
            _query.Table = table;
            return this;
        }
        
           
        public SqlQueryBuilder AddColumn(string column)
        {
            _query.Columns.Add(column);
            return this;
        }

        public SqlQueryBuilder AddWhereCondition(string condition)
        {
            _query.WhereConditions.Add(condition);
            return this;
        }

        public SqlQueryBuilder SetOrderBy(string orderBy)
        {
            _query.OrderBy = orderBy;
            return this;
        }

        public string Build()
        {
            if (string.IsNullOrWhiteSpace(_query.Table))
                throw new InvalidOperationException("Table name is required.");

            var sql = new StringBuilder();

            // SELECT
            string columnsPart = _query.Columns.Count > 0
                ? string.Join(", ", _query.Columns)
                : "*";
            sql.Append($"SELECT {columnsPart} FROM {_query.Table}");

            // WHERE
            if (_query.WhereConditions.Count > 0)
            {
                sql.Append(" WHERE ");
                sql.Append(string.Join(" AND ", _query.WhereConditions));
            }

            // ORDER BY
            if (!string.IsNullOrWhiteSpace(_query.OrderBy))
            {
                sql.Append(" ORDER BY ");
                sql.Append(_query.OrderBy);
            }

            sql.Append(";");
            return sql.ToString();
        }

    }
}
