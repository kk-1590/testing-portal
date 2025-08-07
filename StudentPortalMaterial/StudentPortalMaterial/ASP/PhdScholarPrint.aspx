<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PhdScholarPrint.aspx.cs" Inherits="StudentPortalMaterial.ASP.PhdScholarPrint" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1"><title>
	GLA University - Extension Renewal Print
</title>
    <meta http-equiv="x-ua-compatible" content="IE=8" /><link rel="shortcut icon" type="image/x-icon" href="../img/logo.ico" />  
    
        <style type="text/css" media="all">
        @page {
    margin: 20px 20px 50px 20px;
}

    .myaccept
    {
        background-image: url('../img/appstmp.png')  !important;

    background-repeat: no-repeat  !important;
    /*background-attachment: fixed;*/
    background-position: center  !important;
    }
    
    
    @media print
    {
        .myreject
        {
            background-image: url('../img/rejstamp.png')  !important;
        background-repeat: no-repeat  !important;
        /*background-attachment: fixed;*/
        background-position: center  !important;
        }
    
        .myaccept
        {
            background-image: url('../img/appstmp.png')  !important;
        background-repeat: no-repeat !important;
        background-position: center  !important;
        }
    
    }
    
    
    
    .myreject
    {
        background-image: url('../img/rejstamp.png')  !important;
    background-repeat: no-repeat  !important;
    /*background-attachment: fixed;*/
    background-position: center  !important;
    }
    

    fieldset
    {
        border:1px solid #0F3714;
        padding:1px;
    }
    legend
    {
         text-align:left;
          z-index:100;
          padding:0px 2px;
    }
          .show
        {
            /*display:block;*/
            position:fixed;
            z-index:99999;
            top:5%; 
            left:5%;
            background-color:lightgray;
            border-radius:60px;           
            -moz-border-radius:60px;
            width:105px;
            height:75px;
            padding-top:25px;
            opacity:.75;
            
        }
        
               .show:hover
        {
            opacity:1;
            
        }
        
        
        .hide
        {
            display:none;
        }
        
        .style1
        {
            width: 100%;
            font-weight:normal;
            font-family:Trebuchet MS;
            font-size: 11px;
        }
            
        .style3
        {
            font-family:Trebuchet MS;
        }
        .style4
        {
            font-size: 11px;
        }
        p.MsoNormal
	{margin-top:0in;
	margin-right:0in;
	margin-bottom:10.0pt;
	margin-left:0in;
	line-height:115%;
	font-size:11.0pt;
	font-family:Trebuchet MS;
	}

            .basetab {
                margin-bottom:10px;
            }
            .basetab > tbody > tr > th {
                padding:5px 3px;
            }
            .basetab > tbody > tr > td {
                padding:5px 3px;
            }


.mytab { 

    width: 100%; 
font-family:Trebuchet MS;
    background-color: #ffffff; 

    margin: 5px 0 10px 0; 
    
    border-collapse: collapse;
 margin-bottom:10px;
    border-collapse:collapse; 

}

.mytab > tbody > tr > th,.mytab > thead > tr > th

{ 

    background: #CCCCCC repeat-x 50% top;
 padding:2px;
    border: solid 1px black; 
	text-align:center !important;
    font-size: 10px; 

}

            .mytab > caption {
                text-decoration: underline ;
                font-weight:bold;
                padding-bottom:5px;
            }

.mytab > tbody > tr > td

{
    padding:2px; 
    border: solid 1px black; 
    border-width:1px 1px 1px 1px;	
    font-size: 10px;     
    text-align:center ;
    border: solid 1px black;  border-collapse:separate;    
}

.mytab > tbody > tr

{
    border: solid 1px black;  border-collapse:separate;    

}

        .mytab th

{ 

    padding: 4px 2px 0px 5px; 

    color: #000000; 

    background: #E6EEEE repeat-x 50% top;

    border: solid 1px #c1c1c1; 
	text-align:center !important;
    font-size: 11px; 

}

  td.LeftMe
    {
        text-align:left !important;
    }

        .style7
        {
            text-align: center;
        }

        .auto-style1 {
            width: 102px;
        }
        .auto-style2 {
            width: 82px;
        }
.approved{
    background-color:forestgreen;
    color:white;
}
.rejected{
    background-color:red;
    color:white;
}
        .success{
            font-weight:bold;
            color:forestgreen;
        }
        .danger{
            font-weight:bold;
            color:orangered;
        }
            .auto-style3 {
                width: 87px;
            }
            .auto-style4 {
                width: 255px;
            }
        </style>
        <script type="text/javascript">
            function printnow() {
                //var obj = document.createElement('print');
                prn.className = "hide";
                //print.style["display"] = "none";
                window.print();
                prn.className = "show";
                //print.style["display"] = "block";
            }
        </script>  
        <script>
            document.addEventListener("contextmenu", function (e) {
                e.preventDefault();
            }, false);


            if (typeof document.onselectstart != "undefined") {
                document.onselectstart = new Function("return false");
            }
            else {
                document.onmousedown = new Function("return false");
                document.onmouseup = new Function("return true");
            }
        </script>  
    <link href="../assets/css/font-awesome.min.css" rel="stylesheet" />

    <script src="../Scripts/angular.min.js"></script>
    <script src="../Scripts/jqueryLive.min.js" type="text/javascript"></script>              
</head>
<body id="bdi"  style="font-size: 11px; font-family:Trebuchet MS; font-weight: 700;background-repeat:no-repeat;">
    
    <form id="form1" runat="server">
   
    <div id="prn" class="show">
            <center>
                <input type="image" name="ImageButton1" id="ImageButton1" 
                    title="Click Here To Print" src="../assets/images/Printer-Icon.png" 
                    onclick="printnow(); return false; ;" style="width:40px;" />
                <input type="image" name="ImageButton2" id="ImageButton2"
                    title="Click Here To Close" src="../assets/images/cancel.png"
                    onclick="javascript:window.close(); ;" style="width: 35px;" /></center>
        </div>
        <center>
    <div  style="padding: 0px; width:700px; " ng-app="myApp" ng-controller="myCtrl" ng-cloak>
        <table class="style1" cellpadding="0" cellspacing"0" width="100%" >
            <tr>
                <td>
                    <table class="style1" width="100%" cellpadding="1">
                        <tr>
                            <td style="text-align: left" colspan="2">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td width="120">
                        <img id="Image1" src="../assets/images/glaNaacLogo.jpg" style="height:45px;width:120px;" />
                                        </td>
                                        <td style="padding-left: 5px">
                                <span class="style3" >17km Stone, NH-2, Mathura-Delhi Road
                                <br />
                                P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA<span class="style4"><br />
                                            Tel.:<strong> </strong>
                                </span>
                                +91-5662-250900, 250909</span></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                <hr size="1" style="border-style: solid; border-color: black; border-width: 0px 0px 1px 0px; color: #000000; margin: 0px" />
                            </td>
                        </tr>
                        
                        <tr>
                            <td style="padding: 0px; text-align: left" align="left" valign="top" 
                                width="50%">
                                &nbsp;</td>
                            <td style="padding: 0px; text-align: left" valign="top">
                                &nbsp;</td>
                        </tr>
                        
                        <tr>
                            <td style="padding: 0px; text-align: center" align="center" valign="top" 
                                width="50%" colspan="2">
                                <strong style="font-size:15px; text-decoration:underline;">Monthly&nbsp;Report&nbsp;for&nbsp;the&nbsp;release&nbsp;of&nbsp;Stipend to Scholar</strong></td>
                        </tr>
                        
                        <tr>
                            <td style="padding: 0px; text-align: left" align="left" valign="top" 
                                width="50%">
                                &nbsp;</td>
                            <td style="padding: 0px; text-align: left" valign="top">
                                &nbsp;</td>
                        </tr>
                        </table>
                    <table class="style1" width="100%" cellpadding="1">
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                <table cellpadding="3" cellspacing="0" 
                                    style="border: 1px solid black; float: right; border-collapse: collapse;" 
                                    width="100%" class="basetab">
                                    <tr>
                                        <td align="center" bgcolor="#CCCCCC" colspan="6">
                                            <strong>Month of {{Basic[0].ForMonthName}} - {{Basic[0].ForYear}}, Uploaded On : {{Basic[0].UOn}}</strong></td>
                                    </tr>
                                    <tr  >
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>University Roll</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" width="260">
                                <strong> 
                                <span id="Code" style="font-weight:normal;">{{Basic[0].RNo}}</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style2">
                                            <strong>Name</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                <strong> 
                                <span id="Code8" style="font-weight:normal;">{{Basic[0].Name}}</span></strong></td>
                                    </tr>
                                    <tr  >
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Designation</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" width="260">
                                <strong> 
                                <span id="Code9" style="font-weight:normal;">{{Basic[0].Designation}}</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style2">
                                            <strong>Department</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                
                                <strong> 
                                <span id="Code10" style="font-weight:normal;">{{Basic[0].Department}}</span></strong></td>
                                    </tr>
                                   <%-- <tr  ng-show="x.RelatedPerson!='0'">
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Date of Joining</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" width="260">
                                <strong> 
                                <span id="Code30" style="font-weight:normal;">{{Record.DOJ}}</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style2">
                                            <strong>Adhoc Date</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                            {{Record.ValidTillShow}}</td>
                                    </tr>--%>
                                                                        
                                    <tr  ng-show="x.RelatedPerson!='0'">
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Contact No</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" width="260">
                                <strong> 
                                <span  style="font-weight:normal;">{{Basic[0].MobS}}</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style2">
                                            <strong>Email ID</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                <strong> 
                                <span style="font-weight:normal;">{{Basic[0].MEmail}}</span></strong></td>
                                    </tr>
                                                                        
                                    </table>
                                </td>
                            
                        </tr>

                        <tr>
                            <td style="padding: 0px; text-align: right">
                                <table cellpadding="3" cellspacing="0" 
                                    style="border: 1px solid black; float: right; border-collapse: collapse;" 
                                    width="100%" class="basetab">
                                    <tr>
                                        <td align="center" bgcolor="#CCCCCC" colspan="6">
                                            <strong>Stipend & Working Days Summery</strong></td>
                                    </tr>
                                    <tr  >
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Total Days</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style4">
                                <strong> 
                                <span id="Code9" style="font-weight:normal;">{{Basic[0].TotalDays}} {{Basic[0].TotalDays>=1?' Days':' Day'}}</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style3">
                                            <strong>Payable Days</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                
                                <strong> 
                                <span id="Code10" style="font-weight:normal;">{{Basic[0].Days}} {{Basic[0].Days>=1?' Days':' Day'}}</span></strong></td>
                                    </tr>                                    
                                    <tr  >
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Total Stipend</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style4">
                                <strong> 
                                <span id="Code9" style="font-weight:normal;">{{Basic[0].Salary}} ₹</span></strong></td>
                                        <td align="left" style="border: 1px solid black" valign="top" class="auto-style3">
                                            <strong>Payable Stipend</strong></td>
                                        <td style="border: 1px solid black" valign="top" width="10" class="style7">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                <strong> <span id="Code10" style="font-weight:normal;">{{Basic[0].TotalPayable}} ₹</span></strong></td>
                                    </tr>                                    
                                    </table>
                            </td>
                        </tr>
                        
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                <table cellpadding="3" cellspacing="0" 
                                    style="border: 1px solid black; float: right; border-collapse: collapse;" 
                                    width="100%" class="basetab">
                                    <tr>
                                        <td align="center" bgcolor="#CCCCCC" colspan="3">
                                            <strong>Basic Summary</strong></td>
                                    </tr>
                                    <tr  ng-show="x.RelatedPerson!='0'">
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Progress</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                <strong> 
                                <span id="Code15" style="font-weight:normal;">{{Basic[0].Progress}} </span> 
                                </strong></td>
                                    </tr>
                                    <tr>
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Experiments</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                
                                <strong> 
                                <span id="Code19" style="font-weight:normal;">{{Basic[0].ExperimentPerformed}}</span></strong></td>
                                    </tr>
                                    
                                   <%-- <tr>
                                        <td style="border: 1px solid black; text-align: left;" 
                                            valign="top" class="auto-style1">
                                            <strong>Admin Roles</strong></td>
                                        <td align="center" style="border: 1px solid black" width="10" valign="top">
                                            :</td>
                                        <td align="left" style="border: 1px solid black" valign="top">
                                
                                <strong> 
                                <span id="Code20" style="font-weight:normal;">{{Record.AdminLoadRemark}}</span></strong></td>
                                    </tr>--%>
                                    
                                    
                                    
                                    </table>
                                <table class="mytab" cellspacing="0"  width="100%">
                        <caption>
                            Details&nbsp;of&nbsp;teaching&nbsp;work&nbsp;performed&nbsp;/&nbsp;classes&nbsp;engaged&nbsp;in&nbsp;Month&nbsp;of {{Basic[0].ForMonthName}} - {{Basic[0].ForYear}}
                                    </caption>
                       <thead>
                            <tr>
                                <th style="width: 30px; text-align: center;">#</th>
                                <th style="width: 80px; text-align: center;">Session</th>
                                <th>Course</th>
                                <th style="width: 30px; text-align: center;">Sem</th>
                                <th style="width: 50px; text-align: center;">Sem(T)</th>
                                <th style="width: 30px; text-align: center;">Sec</th>
                                <th style="width: 80px; text-align: center;">Subject</th>
                                <th style="width: 70px; text-align: center;">Class</th>
                                <th style="width: 55px; text-align: center;">Taken</th>
                            </tr>
                        </thead>
                        <tbody>
                           
                            <tr ng-repeat="x in Research|filter:{EntryType:'Lecture'}">
                                <td style="text-align: center;">{{$index+1}}</td>
                                <td style="text-align:center;">{{x.Session}}</td>
                                <td>{{x.Module}}</td>
                                <td style="text-align:center;">{{x.Description}}</td>                                
                                <td style="text-align:center;">{{x.Title}}</td>                                
                                <td style="text-align:center;">{{x.ModuleSt}}</td>                                
                                <td style="text-align:center;">{{x.Subject}}</td>                                
                                <td style="text-align:center;">{{x.LecType}}</td>                                
                                <td style="text-align:center;" ng-init="Research.Total=Research.Total+x.Taken">{{x.Taken}}</td>                                
                            </tr>
                            <tr ng-show="(Research|filter:{EntryType:'Lecture'}).length>0">
                            <td colspan="8" align="right"><b>Total</b></td>
                            <td align="center"><b>{{Research.Total}}</b></td>
                        </tr>
                            <tr ng-show="(Research|filter:{EntryType:'Lecture'}).length==0">
                                <td colspan="10" style="text-align:center">
                                    Sorry! No Record Found
                                </td>
                            </tr>
                        </tbody>

                    </table>
                                
                                </td>                            
                        </tr>
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                
                                <table class="mytab" cellspacing="0"  width="100%" ng-show="(Research|filter:{Module:'Research Publication'}).length>0">
                        <caption>Research & Publication Details</caption>
                       <thead>
                            <tr>
                                <th style="width: 15px; text-align: center;">#</th>                                
                                <th style="width:20%">Title</th>
                                <th>Description</th>
                                <th style="width: 50px; text-align: center;">Status</th>                                
                            </tr>
                        </thead>
                        <tbody>
                           
                            <tr ng-repeat="x in Research|filter:{Module:'Research Publication'}">
                                <td style="text-align: center;">{{$index+1}}</td>
                                <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                <td style="text-align:left;text-transform:capitalize"> {{x.Description}}</td>                                
                                <td>{{x.ModuleSt}}</td> 
                            </tr>
                        </tbody>
                    </table>
                                <table class="mytab" cellspacing="0" width="100%" ng-show="(Research|filter:{Module:'Project'}).length>0">
                        <caption>Project</caption>
                       <thead>
                            <tr>
                                <th style="width: 15px; text-align: center;">#</th>
                                <th style="width:20%">Title</th>
                                <th>Description</th>
                                <th style="width: 50px; text-align: center;">Status</th>                               
                            </tr>
                        </thead>
                        <tbody>
                           
                            <tr ng-repeat="x in Research|filter:{Module:'Project'}">
                                <td style="text-align: center;">{{$index+1}}</td>
                                <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                <td style="text-align:left;text-transform:capitalize">{{x.Description}}</td>                                
                                <td>{{x.ModuleSt}}</td> 
                            </tr>
                        </tbody>
                    </table>
                                <table class="mytab"  width="100%" ng-show="(Research|filter:{Module:'Workshop'}).length>0">
                                    <caption>Workshop</caption>
                                <thead>
                                    <tr>
                                        <th style="width: 15px; text-align: center;">#</th>                                        
                                        <th style="width:20%">Title</th>
                                        <th>Description</th>
                                        <th style="width: 50px; text-align: center;">Status</th>                                      
                                    </tr>
                                </thead>
                                <tbody>
                                     <tr ng-repeat="x in Research|filter:{Module:'Workshop'}">
                                        <td style="text-align: center;">{{$index+1}}</td>
                                         <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                        <td style="text-align:left;text-transform:capitalize">{{x.Description}}</td>                                
                                        <td>{{x.ModuleSt}}</td> 
                                    </tr>
                                </tbody>
                            </table>
                                <table id="alist" class="mytab" width="100%" ng-show="(Research|filter:{Module:'Presented Paper in Conference'}).length>0">
                                    <caption>Presented Paper in Conference</caption>
                                <thead>
                                    <tr>
                                       <th style="width: 15px; text-align: center;">#</th>
                                        <th style="width:20%">Title</th>
                                        <th>Description</th>
                                        <th style="width: 50px; text-align: center;">Status</th>        
                                    </tr>
                                </thead>
                                <tbody>
                                     <tr ng-repeat="x in Research|filter:{Module:'Presented Paper in Conference'}">
                                        <td style="text-align: center;">{{$index+1}}</td>
                                         <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                        <td style="text-align:left;text-transform:capitalize">{{x.Description}}</td>                                
                                        <td>{{x.ModuleSt}}</td> 
                                    </tr>
                                </tbody>
                            </table>
                                <table id="blist"  class="mytab" width="100%" ng-show="(Research|filter:{Module:'Webinars'}).length>0">
                                    <caption>Webinars</caption>
                                <thead>
                                    <tr>
                                        <th style="width: 15px; text-align: center;">#</th>
                                        <th style="width:20%">Title</th>
                                        <th>Description</th>
                                        <th style="width: 50px; text-align: center;">Status</th>       
                                    </tr>
                                </thead>
                                <tbody>
                                     <tr ng-repeat="x in Research|filter:{Module:'Webinars'}">
                                        <td style="text-align: center;">{{$index+1}}</td>
                                         <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                        <td style="text-align:left;text-transform:capitalize">{{x.Description}}</td>                                
                                        <td>{{x.ModuleSt}}</td> 
                                    </tr>
                                </tbody>
                            </table>
                                <table id="plist" class="mytab" width="100%" ng-show="(Research|filter:{Module:'Short Term Course'}).length>0">
                                    <caption>Short Term Course</caption>
                                <thead>
                                    <tr>
                                        <th style="width: 15px; text-align: center;">#</th>
                                        <th style="width:20%">Title</th>
                                        <th>Description</th>
                                        <th style="width: 50px; text-align: center;">Status</th>                                          
                                    </tr>
                                </thead>
                                <tbody>
                                     <tr ng-repeat="x in Research|filter:{Module:'Short Term Course'}">
                                        <td style="text-align: center;">{{$index+1}}</td>
                                         <td style="text-align:left;text-transform:capitalize">{{x.Title}}</td>
                                        <td style="text-align:left;text-transform:capitalize">{{x.Description}}</td>                                
                                        <td>{{x.ModuleSt}}</td> 
                                    </tr>
                                </tbody>
                            </table>
                               
                            </td>
                            
                        </tr>
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                <hr style="margin: 5px 0px 5px 0px; border-style: solid; border-width: 1px 0px 0px 0px; border-color: #000000" />
                            </td>                            
                        </tr>
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                <table cellpadding="5" cellspacing="0"  width="100%" rules="all">                                    
                                <tbody>
                                    <%--<tr ng-repeat="x in Record.Authors" ng-show="$index<(Record.Authors.length-(Record.StaffType=='Teaching'?2:1))">--%>
                                    <tr ng-repeat="x in Basic[0].Authority" ng-hide={{$index==Basic[0].Authority.length-1}}>
                                        <td style="text-align:left; font-size:12px; font-family:'Trebuchet MS'; border:none; line-height:17px;">
                                            <div style="border-style: dashed; border-width: 0px 0px 1px 0px; border-top-color: #000000; padding-top: 5px; padding-bottom: 5px;">                                            
                                            <div style="display:inline-block; text-align:left; width:50%;">{{x.Name}} <b>({{x.AppRole}})</b></div>                                             
                                            <div style="display:inline-block; text-align:right; float:right; width:50%;"><br style="display:none;"/><img src="../assets/images/rejstamp.png" ng-show="x.Status=='Rejected'" style="height:30px;" /><img src="../assets/images/appstmp.png" ng-show="x.Status=='Approved'" style="height:30px;" /></div>                                             
                                            <div style="display:block" ><b>Feedback ({{x.On=='Not Yet'?'Not Yet':x.On}}) : </b>{{x.CancelledReason}}</div>                                                                                                                                        
                                            <div style="display:inline-block; text-align:left; width:50%; display:none;">Date : {{x.On=='Not Yet'?'':x.On}}</div>
                                            </div>
                                        </td>                                        
                                    </tr>                                    
                                </tbody>
                            </table>
                            </td>
                            
                        </tr>
                        <tr>
                            <td style="padding: 0px; text-align: right">
                                &nbsp;</td>
                            
                        </tr>
                        <tr>
                            <td style="padding: 0px; text-align: center">
                                
                                <div style="display:inline-block;  text-align:center; width:40.00%; font-weight:bold;">
                                    <br/>
                                    <br/>                                    
                                    <img src="../assets/images/rejstamp.png" ng-show="Basic[0].Authority[Basic[0].Authority.length-1].Status=='Rejected'" style="    height: 30px;    display: inline-block;"/><img src="../assets/images/appstmp.png" ng-show="Basic[0].Authority[Basic[0].Authority.length-1].Status=='Approved'" style="    height: 30px;    display: inline-block;" /><br />
&nbsp;<span ng-show="Basic[0].Authority[Basic[0].Authority.length-1].Status!='Pending'" >{{Basic[0].Authority[Basic[0].Authority.length-1].On}}</span>
                                    <hr style="margin: 5px 0px; border-style: solid; border-width: 1px 0px 0px 0px; border-color: #000000" />                                    
                                    <span>(Vice Chancellor)</span>
                                   
                                </div>
                                

                            </td>
                            
                        </tr>
                    </table>
                </td>
            </tr>
            </table>        
        
    
    </div>
    </center>
        
                  

            <script>
                var app = angular.module('myApp', []);

                app.filter('unique', function () {
                    return function (items, filterOn) {
                        if (filterOn === false) {
                            return items;
                        }
                        if ((filterOn || angular.isUndefined(filterOn)) && angular.isArray(items)) {
                            var hashCheck = {}, newItems = [];
                            var extractValueToCompare = function (item) {
                                if (angular.isObject(item) && angular.isString(filterOn)) {
                                    return item[filterOn];
                                } else {
                                    return item;
                                }
                            };
                            angular.forEach(items, function (item) {
                                var valueToCheck, isDuplicate = false;

                                for (var i = 0; i < newItems.length; i++) {
                                    if (angular.equals(extractValueToCompare(newItems[i]), extractValueToCompare(item))) {
                                        isDuplicate = true;
                                        break;
                                    }
                                }
                                if (!isDuplicate) {
                                    newItems.push(item);
                                }
                            });
                            items = newItems;
                        }
                        return items;
                    };
                });
                
                app.filter('to_trusted', ['$sce', function ($sce) {
                    return function (text) {
                        return $sce.trustAsHtml(text);
                    };
                }]);

                app.controller('myCtrl', function ($scope, $http) {
                    
                    $scope.StartUp = function () {
                        var httpreq = {
                            method: 'POST',
                            url: 'PhdScholarPrint.aspx/GetRecord',
                            headers: {
                                'Content-Type': 'application/json; charset=utf-8',
                                'dataType': 'json'
                            },
                            data: {}
                        }
                        $http(httpreq).then(function (response)
                        {
                            if (response.data.d.RStatus == "Success")
                            {
                                $scope.Basic = response.data.d.Basic;
                                $scope.Research = response.data.d.Research;
                                console.log($scope.Basic);
                                console.log($scope.Research);
                            }
                            else
                            {
                                alert(response.data.d.RMsg);
                            }
                            
                        });


                            //var httpreq = {
                            //    method: 'POST',
                            //    url: 'PhdScholarPrint.aspx/GetRecord',
                            //    headers: {
                            //        'Content-Type': 'application/json; charset=utf-8',
                            //        'dataType': 'json'
                            //    },
                            //    data: {}
                            //}
                            //$http(httpreq).success(function (response) {
                            //    if (response.d.RStatus == "Success") {
                            //        $scope.Basic = response.d.Basic;
                            //        $scope.Research = response.d.Research;
                            //        console.log($scope.Basic);
                            //        console.log($scope.Research);
                            //    }
                            //    else {
                            //        alert(response.d.RMsg);
                            //    }
                            //}).error(function (response) {
                            //    console.log(response);
                            //});
                        }
                    

                    $scope.StartUp();

                });

            </script>


    </form>
</body>
</html>
