using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace StudentPortalMaterial
{
    public class MyConnections : ExecuteMe { }

    public class ExecuteMe
    {
        public const int DefaultTimeOut = 1200;
        public const int DefaultTimeOutProcedure = 120000;
        public static MySqlConnection MyConnectionString(string type)
        {
            using (MySqlConnection m = new MySqlConnection())
            {
                if (type == "Student")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString;
                }
                else if (type == "Attendance")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString;
                }
                else if (type == "Exam")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["ExamServer"].ConnectionString;
                }
                else if (type == "Diary")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Diary"].ConnectionString;
                }
                else if (type == "Hostel")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Hostel"].ConnectionString;
                }
                else if (type == "HostelR")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["HostelR"].ConnectionString;
                }
                else if (type == "Fee")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Fee"].ConnectionString;
                }
                else if (type == "Library")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Library"].ConnectionString;
                }
                else if (type == "Salary")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Salary"].ConnectionString;
                }
                else if (type.ToUpper() == "Lms".ToUpper())
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["AdmissionStudentDataBaseServer"].ConnectionString;
                }
                else if (type == "Placement")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Placement"].ConnectionString;
                }
                else if (type == "OnlineExam")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["OnlineExam"].ConnectionString;
                }
                else if (type == "Emersion")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["EMERSIONServer"].ConnectionString;
                }
                else if (type == "Research")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Research"].ConnectionString;
                }
                else if (type == "SQLServer")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["SQLServer"].ConnectionString;
                }
                else if (type == "Advance")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Advance"].ConnectionString;
                }
                else if (type == "Bus")
                {
                    m.ConnectionString = ConfigurationManager.ConnectionStrings["Bus"].ConnectionString;
                }
                return m;
            }
        }
        public static SqlConnection SQLConnectionString(string type)
        {
            var m = new SqlConnection();

            if (type == "EmployeeAttendance")
            {
                m.ConnectionString = ConfigurationManager.ConnectionStrings["EmployeeAttendanceServer"].ConnectionString;
            }

            return m;
        }
        public static DataTable Select(string query, string connectionName)
        {
            MySqlDataAdapter da2 = new MySqlDataAdapter(query, MyConnectionString(connectionName));
            DataTable dt2 = new DataTable();
            da2.SelectCommand.CommandTimeout = DefaultTimeOut;
            da2.Fill(dt2);
            return dt2;
        }
        public static int DeleteInsertUpdate(string query, string connectionName)
        {
            MySqlDataAdapter da2 = new MySqlDataAdapter(query, MyConnectionString(connectionName));
            DataTable dt2 = new DataTable();

            da2.SelectCommand.CommandTimeout = DefaultTimeOut;

            int res = da2.Fill(dt2);
            return res;
        }
       
        public static DataSet Select(string query, string connectionName, List<string> Param)
        {
            MySqlCommand mc = new MySqlCommand(query, MyConnectionString(connectionName));
            mc.CommandTimeout = 120000;
            mc.CommandType = CommandType.StoredProcedure;
            if (Param != null && Param.Count > 0)
            {
                foreach (string P in Param)
                {
                    mc.Parameters.AddWithValue(P.Split('#')[0], P.Split('#')[1]);
                }
            }
            MySqlDataAdapter dauu1 = new MySqlDataAdapter(mc);
            DataSet dtuu1 = new DataSet();
            dauu1.Fill(dtuu1);

            return dtuu1;
        }
       

        public static DataSet Select(string storedProcedureName, List<string> Param, Connection connectionName = Connection.Attendance)
        {
            var mc = new MySqlCommand(storedProcedureName, MyConnectionString(connectionName.ToString()));
            mc.CommandTimeout = DefaultTimeOutProcedure;
            mc.CommandType = CommandType.StoredProcedure;

            if (Param != null && Param.Count > 0)
            {
                foreach (string P in Param)
                {
                    mc.Parameters.AddWithValue(P.Split('#')[0], P.Split('#')[1]);
                }
            }

            var dauu1 = new MySqlDataAdapter(mc);
            var dtuu1 = new DataSet();
            dauu1.Fill(dtuu1);

            return dtuu1;
        }

        public static DataTable Select(string query, string condition = "", string orderBy = "", bool appendConditionalDirectly = false, Connection connectionName = Connection.Attendance, string groupBy = "")
        {
            FormatQuery(ref query, condition, appendConditionalDirectly, orderBy, groupBy);

            return Select(query, connectionName.ToString());
        }

        public static int DeleteInsertUpdate(string query, string condition = "", bool appendConditionalDirectly = false, Connection connectionName = Connection.Attendance)
        {
            FormatQuery(ref query, condition, appendConditionalDirectly);

            return DeleteInsertUpdate(query, connectionName.ToString());
        }

        private static void FormatQuery(ref string query, string condition, bool appendConditionalDirectly, string orderBy = "", string groupBy = "")
        {
            if (!string.IsNullOrWhiteSpace(condition))
            {
                condition = condition.Trim();

                if (appendConditionalDirectly)
                {
                    query = string.Format("{0} {1}", query, condition);
                }
                else
                {
                    if (condition.StartsWith("and", StringComparison.OrdinalIgnoreCase))
                    {
                        condition = string.Format(" true {0}", condition);
                    }

                    query = string.Format("{0} where {1}", query, condition);
                }
            }

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                orderBy = orderBy.Trim();

                if (!condition.StartsWith("order by", StringComparison.OrdinalIgnoreCase))
                {
                    orderBy = string.Format(" order by {0}", orderBy);
                }

                query = string.Format("{0} {1}", query, orderBy);
            }

            if (!string.IsNullOrWhiteSpace(groupBy))
            {
                groupBy = groupBy.Trim();

                if (!condition.StartsWith("group by", StringComparison.OrdinalIgnoreCase))
                {
                    groupBy = string.Format(" group by {0}", groupBy);
                }

                query = string.Format("{0} {1}", query, groupBy);
            }
        }
    }
    
}