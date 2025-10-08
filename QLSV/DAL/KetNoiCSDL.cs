using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace QLSV.DAL
{
    internal class KetNoiCSDL
    {
        // Chuỗi kết nối trực tiếp đến database
        private string connectionString = @"Data Source=.;Initial Catalog=QLSinhVien;Integrated Security=True";
        private SqlConnection sqlconn;  // Đối tượng kết nối database

        public KetNoiCSDL()
        {
            sqlconn = new SqlConnection(connectionString);
        }

        public DataTable Excute(string sqlStr)
        {
            try
            {
                sqlconn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlStr, sqlconn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
            finally
            {
                sqlconn.Close();
            }
        }

        public int ExecuteNonQuery(string sqlStr)
        {
            try
            {
                sqlconn.Open();
                SqlCommand command = new SqlCommand(sqlStr, sqlconn);
                return command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
            finally
            {
                sqlconn.Close();
            }
        }

        public object ExecuteScalar(string sqlStr)
        {
            try
            {
                sqlconn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlStr, sqlconn))
                {
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
            finally
            {
                if (sqlconn.State == ConnectionState.Open)
                    sqlconn.Close();
            }
        }
    }
}
