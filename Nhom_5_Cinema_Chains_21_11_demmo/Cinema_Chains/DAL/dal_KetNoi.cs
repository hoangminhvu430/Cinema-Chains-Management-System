using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class dal_KetNoi
    {
        private static readonly string _connStr =
            @"Data Source=LAPTOP-V5TSOUU2\SQLEXPRESS;Initial Catalog=Cinema_Chains;Integrated Security=True";
        
        private static readonly string _connStr1 =
            @"Data Source=Admin-PC;Initial Catalog=Cinema_Chains;Integrated Security=True";

        private static readonly string _connStr2 =
            @"Data Source=DESKTOP-LPTI80N\MINHVU;Initial Catalog=Cinema_Chains;Integrated Security=True";


        
        public static Cinema_ChainsDataContext GetDataContext()
        {
            return new Cinema_ChainsDataContext(_connStr2);
        }

        public static string GetConnStr()
        {
            return _connStr2;
        }
    }
}
