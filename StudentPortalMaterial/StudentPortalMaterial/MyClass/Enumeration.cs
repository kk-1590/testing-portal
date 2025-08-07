using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial
{
    public class Enumeration
    {
    }
    public enum FeeStructureMode
    {
        Both = 0,
        New = 1,
        Existing = 2,
        CourseBased = 3
    }
    public enum HostelSessionType
    {
        CurSession,
        DataTransferSession
    }
    public enum FeeHead
    {
        All,
        Academic,
        Hostel,
        Mess,
        Exam,
        Bus
    }
    public enum Connection
    {
        NewAdmission,
        Exam,
        Attendance,
        Fee,
        EmployeeSalary,
        Salary,
        Library,
        Summer,
        Placement,
        Diary,
        Hostel,
        HostelR,
        OnlineExam,
        Emersion,
        Research,
        SQLServer,
        LMS,
        Advance,
        Bus,
    }

    public enum Application
    {
        AMS = 0,
        EMS = 1,
        LMS = 2,
        SUMMER = 3,
        PLACEMENT = 4,
        EMERSION = 5
    }

    public enum Status
    {
        Success,
        Error
    }
    public enum AppRole
    {
        Student,
        Employee
    }

    public enum color
    {
        red,
        green,
        blue,
        yellow,
        pink,
        black,
        aqua
    }
    public enum PaymentMode
    {
        All,
        Cash,
        DD,
        Cheque,
        DC,
        CC,
        NB,
        UPI
    }
    public enum PaymentBank
    {
        EPAY,
        HDFC,
        HDFCO,
        HDFCOO,
        ICICI,
        IOB,
        IOBO,
        SBI,
        HDFCRO
    }
    public enum FeeStructureOperation
    {
        Create = 0,
        Update = 1,
        Upsert = 2
    }

    public enum StudentInputType
    {
        RegistrationNo,
        RollNo,
        StudentID
    }

    public enum FeeType
    {
        Academic, Hostel, Mess, Bus, Exam, Extra, MessExtra, Other, BusExtra
    }
}