using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KTHP_LTTQ.Classes
{
    internal class DataProcessing
    {
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQQTNhanVien; Integrated Security=true"; 
        SqlConnection sqlConnection = null;

        void openConnect()
        {
            sqlConnection = new SqlConnection(strConnect);
            if (sqlConnection.State != ConnectionState.Open)
            {
                sqlConnection.Open();
            }
        }


        void closeConnect()
        {
            if (sqlConnection.State != ConnectionState.Closed)
            {
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
        }

        public DataTable ReadData(string sqlSelect)
        {
            openConnect();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlSelect, sqlConnection); 
            DataTable tblMatHang = new DataTable();
            dataAdapter.Fill(tblMatHang);                                            

            closeConnect();

            return tblMatHang;
        }

        public void ChangeData(string sql)
        {
            openConnect();

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.Connection = sqlConnection;
            sqlcomm.CommandText = sql;
            sqlcomm.ExecuteNonQuery();

            closeConnect();
        }


    }
}
