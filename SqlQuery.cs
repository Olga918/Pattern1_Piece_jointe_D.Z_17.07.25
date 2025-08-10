using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern1_Piece_jointe_D.Z_17._07._25
{
    public class SqlQuery
    {
        public string Table { get; set; }
        public List<string> Columns { get; set; } = new List<string>();
        public List<string> WhereConditions { get; set; } = new List<string>();
        public string OrderBy { get; set; }
    }
}
