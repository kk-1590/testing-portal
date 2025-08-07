using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using StudentPortalMaterial.MyClass;

namespace StudentPortalMaterial
{
    public class MvcApplication : System.Web.HttpApplication
    {
        
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);//for web api
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Application["NOF_USER"] = 0;
        }
        protected void Session_Start(object sender, EventArgs e)
        {

        }
        protected void Session_End(object sender, EventArgs e)
        {

        }
        protected void Application_BeginRequest(Object sender, EventArgs e)
        {

            var referrer = HttpContext.Current.Request.UrlReferrer;
            var host = HttpContext.Current.Request.Url.Host;
            var origin = HttpContext.Current.Request.Headers["Origin"];

            if (host != null && (host.ToString().Contains("glauniversity.in") || host.ToString().Contains("glatrnp.in") || host.ToString().Contains("localhost")))
            {

            }
            else
            {
                HttpContext.Current.Response.StatusCode = (int)System.Net.HttpStatusCode.Forbidden;
                HttpContext.Current.Response.End();
            }
            if (origin != null)
            {
                if ((origin.ToString().Contains("glauniversity.in") || origin.ToString().Contains("localhost") || origin.ToString().Contains("glatrnp.in") || origin.ToString().Contains("myglaonline")))
                {

                }
                else
                {
                    HttpContext.Current.Response.StatusCode = (int)System.Net.HttpStatusCode.Forbidden;
                    HttpContext.Current.Response.End();
                }
            }
            if (referrer != null)
            {

                if ((referrer.ToString().Contains("glauniversity.in") || referrer.ToString().Contains("localhost") || referrer.ToString().Contains("glatrnp.in") || referrer.ToString().Contains("myglaonline") || referrer.ToString().Contains("gla.ac.in") || referrer.ToString().Contains("google.com")))
                {

                }
                else
                {
                    HttpContext.Current.Response.StatusCode = (int)System.Net.HttpStatusCode.Forbidden;
                    HttpContext.Current.Response.End();
                }
            }


            if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
            {
                HttpContext.Current.Response.StatusCode = 200;
                HttpContext.Current.Response.End();
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            //Exception exception = Server.GetLastError();

            //var httpContext = ((MvcApplication)sender).Context;
            //string currentController = "Unknown";
            //string currentAction = "Unknown";

            //try
            //{
            //    var routeData = RouteTable.Routes.GetRouteData(new HttpContextWrapper(httpContext));
            //    if (routeData != null)
            //    {
            //        if (routeData.Values["controller"] != null)
            //            currentController = routeData.Values["controller"].ToString();

            //        if (routeData.Values["action"] != null)
            //            currentAction = routeData.Values["action"].ToString();
            //    }
            //}
            //catch
            //{
            //    // Unable to retrieve the route data
            //}

            //if (exception != null)
            //{
            //    MyErrorLogger logger = new MyErrorLogger();
            //    logger.LogError(exception, currentController, currentAction);
            //}
        }
    }
}
