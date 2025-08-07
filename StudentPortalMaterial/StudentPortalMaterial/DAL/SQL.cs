using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentPortalMaterial
{
    public class SQL
    {
        public const string SQL_PROCEDURE_GetStudentFeeStructure = "GetStudentFeeStructure";
        public const string SQL_APPLICATION_SESSION = "SELECT ApplicationCode,CampusCode,FromDate,ToDate,CurrentSession,IsActive,AdmissionSubSession FROM gla_student_management.`campus_session_mapping` WHERE IsActive=1 ";
        public const string SQL_GET_SECTION_CAMPUS = "Select B.CampusCode,B.CampusName from classadvisor_section A, campus_master B where A.CampusCode=B.CampusCode";
        public const string SQL_GET_BANK_LIST = "SELECT * from fee_management.client_codes";
        public const string SQL_GET_CAMPUS_MASTER = "Select CampusName,CampusCode from campus_master ";
        public const string SQL_PROCEDURE_SetStudentFeeStructure = "SetStudentFeeStructure";
    }
}