using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Shipment_Management_System
{
    class DatabaseHelper
    {
            // استبدل اسم السيرفر باسم سيرفر SQL لديك
        public static SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=Shipment_Management_System;Integrated Security=True");

    public static void ExecuteCommand(string query)
    {
        if (con.State == ConnectionState.Closed) con.Open();
        SqlCommand cmd = new SqlCommand(query, con);
        cmd.ExecuteNonQuery();
        con.Close();
    }
    }
}

