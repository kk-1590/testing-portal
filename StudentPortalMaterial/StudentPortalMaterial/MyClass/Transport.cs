using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace StudentPortalMaterial.MyClass
{
    public class Transport
    {
        public static List<Routemaster> GetRoutemaster()
        {
            List<Routemaster> routemaster = new List<Routemaster>();
            DataTable dataTable = ExecuteMe.Select("SELECT RouteId,RouteName,Routes FROM routes WHERE Col3='Active' AND (LENGTH(Routes) - LENGTH(REPLACE(Routes, '-', '')))>1  ORDER BY RouteName",Connection.Bus.ToString());
            foreach (DataRow row in dataTable.Rows)
            {
                Routemaster route = new Routemaster
                {
                    RouteId = row["RouteId"].ToString(),
                    RouteName = row["RouteName"].ToString(),
                    RoutePath = row["Routes"].ToString()
                };
                routemaster.Add(route);
            }
            return routemaster;
        }
        public static List<Vehicle> GetVehicle(string campusCode,string stopage)
        {
            List<Vehicle> vehicle = new List<Vehicle>();
            DataTable dataTable = ExecuteMe.Select($"SELECT VehicleNo,VehicleCapacity,RouteName,B.Routes,B.RouteId FROM vehiclemaster A,routes B WHERE A.RouteId=B.RouteId AND B.Routes LIKE '%{stopage}%' and CampusCode={campusCode} AND B.Col3='Active' AND (LENGTH(B.Routes) - LENGTH(REPLACE(B.Routes, '-', '')))>1 AND `Status`='Active' AND AllowForBooking=1 AND FIND_IN_SET('Student',BookingAllowed);", Connection.Bus.ToString());
            foreach (DataRow row in dataTable.Rows)
            {
                Vehicle veh = new Vehicle
                {
                    VehicleNo = row["VehicleNo"].ToString(),
                    VehicleCapacity = row["VehicleCapacity"].ToString(),
                    RouteName = row["RouteName"].ToString(),
                    RouteId = row["RouteId"].ToString(),
                    RoutePath = row["Routes"].ToString().Substring(0, row["Routes"].ToString().Length-1)
                };
                vehicle.Add(veh);
            }
            return vehicle;
        }

        public static List<VehicleBooking> GetVehicleBooking(string vehicleNo, string campusCode)
        {
            List<VehicleBooking> vehicleBooking = new List<VehicleBooking>();
            DataTable dataTable = ExecuteMe.Select("SELECT Id,`Session`,VehicleId,VehicleNo,SeatNo,`Status`,DATE_FORMAT(BookedOn,'%d.%m.%Y') 'BookedOn',PassengerType,CampusCode FROM booking_master WHERE `Session`=(SELECT active_booking_session FROM mybarriers) AND VehicleNo='" + vehicleNo+ "' AND `Status` IN ('Vacant','Booked') AND FIND_IN_SET('Student',PassengerType) AND CampusCode=" + campusCode, Connection.Bus.ToString());

            foreach (DataRow row in dataTable.Rows)
            {
                VehicleBooking booking = new VehicleBooking
                {
                    VehicleNo = row["VehicleNo"].ToString(),
                    VehicleId = row["VehicleId"].ToString(),
                    SeatNo = row["SeatNo"].ToString(),
                    BookingDate = row["BookedOn"].ToString(),
                    BookingStatus = row["Status"].ToString(),
                    Bid= row["Id"].ToString(),
                    Session= row["Session"].ToString(),
                    PassengerType = row["PassengerType"].ToString(),
                    CampusCode = row["CampusCode"].ToString(),
                };
                vehicleBooking.Add(booking);
            }
            return vehicleBooking;
        }

        public static List<Stopage> GetStopage()
        {
            List<Stopage> stopage = new List<Stopage>();
            DataTable dtFeeCheck = ExecuteMe.Select("SELECT DISTINCT B.Stopages  FROM fee_management.fee_stored A,bus_management.stopages B WHERE A.Remarks=B.Stopages AND FeeOf='Bus' AND `Session`=(SELECT active_booking_session FROM bus_management.mybarriers) AND Student_ID=" + HttpContext.Current.Session["Student_ID"], Connection.Fee.ToString());
            if (dtFeeCheck.Rows.Count > 0)
            {
                stopage.Add(new Stopage { StopageName = dtFeeCheck.Rows[0][0].ToString() });
            }
            else
            {
                DataTable dataTable = ExecuteMe.Select("SELECT Stopages FROM stopages ORDER BY Stopages", Connection.Bus.ToString());
                foreach (DataRow row in dataTable.Rows)
                {
                    Stopage stop = new Stopage
                    {
                        StopageName = row["Stopages"].ToString()
                    };
                    stopage.Add(stop);
                }
            }
            return stopage;
        }
    }

    public class Routemaster
    {
        public string RouteId { get; set; }
        public string RouteName { get; set; }
        public string RoutePath { get; set; }
    }
    public class Vehicle
    {
        public string VehicleNo { get; set; }
        public string VehicleCapacity { get; set; }
        public string RouteName { get; set; }
        public string RouteId { get; set; }
        public string RoutePath { get; set; }
    }
    public class VehicleBooking
    {
        public string VehicleNo { get; set; }
        public string VehicleId { get; set; }
        public string SeatNo { get; set; }
        public string BookingDate { get; set; }
        public string BookingStatus { get; set; }
        public string Stopage { get; set; }
        public string Bid { get; set; } = "0";
        public string Session { get; set; } = string.Empty;
        public string PassengerType { get; set; } = string.Empty;
        public string CampusCode { get; set; } = string.Empty;
    }

    public class Stopage
    {
        public string StopageName { get; set; }
       
    }
}