using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace StudentPortalMaterial
{
    public class SessionCheckAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var userId = session["Student_RNO"]?.ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                string currentSessionId = session.SessionID;

                using (var connection = new MySqlConnection(ConfigurationManager.ConnectionStrings["StudentDataBaseServer"].ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT SessionId FROM usersessions WHERE UserId = @UserId";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        var storedSessionId = command.ExecuteScalar()?.ToString();

                        if (string.IsNullOrEmpty(storedSessionId) || storedSessionId != currentSessionId)
                        {
                            // Session is invalid; log out the user
                            session.Abandon();
                            filterContext.Result = new RedirectToRouteResult(
                                new RouteValueDictionary
                                {
                                { "controller", "Main" },
                                { "action", "Index" },
                                { "message", "You have been logged out due to a login from another device." }
                                });
                        }
                    }

                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}