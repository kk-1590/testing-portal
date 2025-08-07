using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial
{
    public class MyErrorLogger
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString;

        public void LogError(Exception ex,string controllerName,string actionName)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "INSERT INTO glams_logs.system_error_log (Project, ErrorMessage,StackTrace,LogDate,ControllerName,ActionName) VALUES ('Student Corner New - 8085',@ErrorMessage, @StackTrace,now(),@ControllerName,@ActionName)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ErrorMessage", ex.Message.ToString().Replace("'", "`"));
                cmd.Parameters.AddWithValue("@StackTrace", ex.StackTrace.ToString().Replace("'", "`"));
                cmd.Parameters.AddWithValue("@ControllerName", controllerName);
                cmd.Parameters.AddWithValue("@ActionName", actionName);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                catch (Exception e)
                {
                    // Handle logging failure (optional)
                    //Console.WriteLine("Logging failed: " + e.Message);
                }
            }
            ExecuteMe.DeleteInsertUpdate("DELETE FROM  glams_logs.`system_error_log` WHERE ActionName LIKE '%{{%'", "Student");
        }
    }
}