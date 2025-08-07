<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdmissionWithdraw.aspx.cs" Inherits="StudentPortalMaterial.ASP.AdmissionWithdraw" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>GLA University - Student's Withdraw Form</title>
    <meta name="viewport" content="width=device-width" />
    <meta http-equiv="x-ua-compatible" content="IE=8"/>
    <link rel="shortcut icon" type="image/x-icon" href= "../img/logo.ico"/>   
 <link rel="stylesheet" href="/Static/css/font.css"/>
 <!-- FONTAWESOME ICONS -->
 <link rel="stylesheet" href="/Static/css/font-awesome.min.css"/>
 <!-- ALL CSS FILES -->

    <link href="../Content/mycss.css" rel="stylesheet" />
    <link href="../main.cba69814a806ecc7945a.css" rel="stylesheet" />
    <script src="../Scripts/angular.js"></script>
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
    <script type="text/javascript">
        //document.addEventListener("contextmenu", function (e) {
        //    e.preventDefault();
        //}, false);

        //if (typeof document.onselectstart != "undefined") {
        //    document.onselectstart = new Function("return false");
        //}
        //else {
        //    document.onmousedown = new Function("return false");
        //    document.onmouseup = new Function("return true");
        //}

        //window.onkeydown = function (e) {
        //    return false;
        //}
    </script>
    <style>
        body {
            margin: 0 auto;
            width: 100%;
        }
        .MainSec {
            width: 100%;
            margin: 0 auto;
            padding: 10px;
        }
        .formHeader{
            padding: 10px;
        }
        .wrapper {
            width: 100%;
            margin: 0 auto;
            background:#fff;
        }
        #StuID{
                display: block;
                width: 100%;
                padding: 0.375rem 0.75rem;
                font-size: 1rem;
                font-weight: 400;
                line-height: 1.5;
                color: #212529;
                background-color: #fff;
                background-clip: padding-box;
                border: 1px solid #ced4da;
                -webkit-appearance: none;
                -moz-appearance: none;
                appearance: none;
                border-radius: 0.25rem;
                transition: border-color .15s ease-in-out,box-shadow .15s ease-in-out;
        }
        hr{
            height: 0px !important;
        }
        .formHeader{
            text-align: center !important;
            position: sticky;
            top: 0;
            z-index: 9999;
            color:#fff;
        }
        .formHeader h5{
            margin: 0 auto;            
        }       
        .noBoxShadow{
            box-shadow:unset !important;
            border-width:0.5px !important;
            padding-bottom:0;
            border-bottom:unset;
            border-radius: unset;
        }
         .noBoxShadow:last-child{
          border-bottom:1px solid rgba(26, 54, 126, 0.125)
         }
     
        .cardBodyWrapper{
            margin-left:-20px;
            margin-right:-20px;
            /*border:1px solid #e2e6ef*/
        }
        .cardBodyWrapper1:first-child{
            padding-bottom:0;
        }
        .cardBodyWrapper1{
            padding-bottom:0;
            padding-top:0;
        }
        .feeTable thead tr{
            line-height:10px;
        }
        .feeTable tbody tr{
            line-height:5px;
        }
        .widget-content{
            padding-bottom:0
        }
        .reasonStatusFlag1{
            font-size:12px;
        }
        .link {
            text-transform: lowercase;
        }
        .link::first-letter,
        .link::first-line {
            text-transform: capitalize;
        }
    </style>
</head>
<body>
    <div ng-app="myApp" ng-controller="withdrawForm">
       
        <div class="wrapper">
            <div class="card-header bg-info formHeader text-center" style="margin:0 auto;">
                <h5 style="text-transform:uppercase">Admission Withdraw Form </h5>
            </div> 
            <div class="card-body cardBodyWrapper1" ng-show="withdrawRequests.length>0">
              <div class="mb-2 card card-body">
                  <div class="widget-content">
                      <div class="widget-content-left">
                          <div class="ribbon ribbon-bookmark  ribbon-success">Withdrawl Details</div>
                          <div class="row col-lg-12 reasonStatusFlag1" style="margin-top:10px;margin-bottom:10px;"> 
                                          <table class="table feeTable" style="border:1px solid #dee2e6">
                                               <thead>
                                                   <tr class="bg-info text-center text-white">
                                                       <th>#</th>
                                                       <th>Request Details</th>                                                    
                                                       <th>Status</th>
                                                       <th>Details</th>
                                                       <th>Action</th>
                                                   </tr>                                                                
                                               </thead>
                                               <tbody>                                                                
                                                   <tr ng-repeat ="withdrawRequest in withdrawRequests">
                                                       <td style="width:50px;">{{$index+1}}</td>
                                                       <td class="row" style="border-right:1px solid #dee2e6;/*width: 400px;*/">                                                                                                                                                                  
                                                           <div class="col-lg-6">
                                                                <p class="row">
                                                                    <span><b>Reg. No:</b>&nbsp;{{withdrawRequest.GLARegNo}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                    <span><b>Name:</b>&nbsp;{{sname}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                    <span><b>Course:</b>&nbsp;{{course}}</span>
                                                                </p>      <br />                                                                          
                                                                <p class="row">
                                                                   <span><b>Initiated On:</b>&nbsp;{{withdrawRequest.requestDate}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                   <span><b>Initiated By:</b>&nbsp;{{withdrawRequest.requestBy}}</span>
                                                                </p> <br />
                                                              
                                                           </div>
                                                           <div class="col-lg-6">
                                                               <p class="row">
                                                                    <span><b>Bank Name:</b>&nbsp;{{withdrawRequest.BankName}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                    <span><b>Branch:</b>&nbsp;{{withdrawRequest.BranchName}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                    <span><b>IFSC Code:</b>&nbsp;{{withdrawRequest.IFSCCode}}</span>
                                                                </p>      <br />                                                                          
                                                               
                                                               <p class="row">
                                                                    <span><b>A/C Holder Name:</b>&nbsp;{{withdrawRequest.AcHolderName}}</span>
                                                                </p><br />
                                                                <p class="row">
                                                                    <span><b>A/C Number:</b>&nbsp;{{withdrawRequest.AcNumber}}</span>
                                                                </p>                                                                 
                                                           </div>                                                           
                                                       </td>                                                      
                                                       <td style="border-right:1px solid #dee2e6;text-align:center;width: 200px;">
                                                            <p class="">
                                                              <b><span style="text-transform:capitalize;" ng-class="{'text-info':withdrawRequest.status=='Requested', 'text-success':withdrawRequest.status == 'Approved', 'text-danger':withdrawRequest.status == 'Rejected'}">{{withdrawRequest.status}}</span></b>
                                                            </p>
                                                       </td>
                                                       <td style="margin:0 auto;border-right:1px solid #dee2e6;" class="text-center"> 
                                                            <div class="">
                                                                <p class="text-info link"><span>Requested By : {{withdrawRequest.requestBy}} </span></p>
                                                            </div>
                                                            <hr style="color: #6c757d6e;"/>
                                                            <span><b>Approval Authority</b></span>
                                                            <hr style="color: #6c757d6e;" />
                                                            <div ng-repeat="list in withdrawRequest.authorityList">
                                                                <p class="link" ng-class="{'text-success': list.Status == 'Approved', 'text-danger': list.Status == 'Rejected', 'text-info': list.Status == 'Pending'}">
                                                                    <span ><b>{{$index+1}}&nbsp;-&nbsp;</b></span><span>{{list.EmpName}} ({{list.Status}}</span><span ng-show="list.ApprovedOn !=''"> - {{list.ApprovedOn}}</span>)
                                                                </p>                                                              
                                                            </div>                                                       
                                                         </td>
                                                       <td style="width:20px;">
                                                           <button class="btn btn-flat text-center text-danger" title="Click here to remove the request" ng-show="(withdrawRequest.authorityList|filter:{Status:'Approved'}).length==0 && withdrawRequest.status=='Requested'" ng-click="RemoveRequest(withdrawRequest.ReferenceNo)">x</button>
                                                           <br /><a title="Click here to view attachment" href="https://glauniversity.in/Students/AdmissionWithdrawn/{{withdrawRequest.MyFile}}.pdf" target="_blank" style="margin-left:13px"><i class="fa fa-file text-danger"></i></a>
                                                       </td>                                                      
                                                   </tr>                                                                        
                                               </tbody>     
                                           </table>   
                          </div>
                      </div>
                  </div>
              </div>
          </div>

            
            <div class="card border border-info mb-2 ml-3 mr-3 mt-1" ng-show="reasonListFlag">
                <div class="card-header">
                    <i class="header-icon lnr-user icon-gradient bg-malibu-beach"></i>Withdrawl Form
                </div>
                <div class="card-body container">
                    <form id="form1" name="PersonalFrm">
                        <div id="withdraw_status" runat="server">
                            <div id="prn" class="show">
                                <center>
                                    <%-- <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/assets/images/Printer-Icon.png" OnClientClick="printnow();" ToolTip="Click Here To Print" Width="40" />
                 <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/assets/images/cancel.png" OnClientClick="javascript:window.close();" ToolTip="Click Here To Close" Width="35px" />--%>
                                </center>
                            </div>
                        </div>
                        <div class="MainSec" style="margin: 0 auto;">
                            <div class="row" style="margin-bottom: 10px;" >
                                <div class="col-lg-2">
                                    <label><span class="text-danger" style="line-height: 3;">* </span><b>Withdrawl Reason</b></label>
                                </div>
                                <div class="col-lg-10">
                                    <div class="position-relative form-group">
                                        <select class="form-control" ng-model="reason" id="reason" name="reason" required>
                                            <option value="">Select Reason</option>
                                            <option ng-repeat="x in reasonList" value="{{x.reason_name}}">{{x.reason_name}}</option>
                                        </select>
                                        <span class="text-danger" ng-show="PersonalFrm.reason.$dirty && PersonalFrm.reason.$error.pattern">Select Valid Reason</span>
                                    </div>
                                </div>
                            </div>

                            <div class="cardBodyWrapper">



                                <div class="card-body cardBodyWrapper1" ng-show="reason !=''">
                                    <div class="card card-body noBoxShadow" style="border-bottom: unset;">
                                        <div class="widget-content">
                                            <div class="widget-content-left">
                                                <div class="ribbon ribbon-bookmark  ribbon-success">Student Details</div>
                                                <div class="row col-lg-12" style="margin-top: 10px; margin-bottom: 10px;">
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Registration Number</label>
                                                            <input type="text" class="form-control" id="sregno" name="sregno" ng-model="sregno" ng-disabled="true" required />
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Name</label>
                                                            <input type="text" class="form-control" id="sname" name="sname" ng-model="sname" ng-disabled="true" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.sname.$dirty && PersonalFrm.sname.$error.required">Enter Valid Name</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> Course</label>
                                                            <input type="text" class="form-control" id="course" name="course" ng-model="course" ng-disabled="true" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.course.$dirty && PersonalFrm.course.$error.required">Enter Valid Course</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Mobile</label>
                                                            <input type="text" class="form-control" id="smobile" name="smobile" ng-model="smobile" ng-pattern="/^[0-9]{10,10}$/" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.smobile.$dirty && PersonalFrm.smobile.$error.pattern">Enter Valid Mobile Number</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> DOB</label>
                                                            <input type="date" class="form-control" id="dob" name="dob" ng-model="dob" max="{{DateToday | date : 'yyyy-MM-dd'}}" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.dob.$dirty && PersonalFrm.dob.$error.required">Enter DOB</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> File No</label>
                                                            <div class="form-control" style="background-color: #e9ecef;">{{fileNo}}</div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                    </div>
                                </div>
                                <div class="card-body cardBodyWrapper1" ng-show="reason !=''">
                                    <div class="card card-body noBoxShadow" style="border-bottom: unset;">
                                        <div class="widget-content">
                                            <div class="widget-content-left">
                                                <div class="ribbon ribbon-bookmark  ribbon-success">Family Details</div>
                                                <div class="row col-lg-12" style="margin-top: 10px; margin-bottom: 10px;">
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> Father Name</label>
                                                            <input type="text" class="form-control" id="fathername" name="fathername" ng-model="fathername" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.fathername.$dirty && PersonalFrm.fathername.$error.required">Enter Father Name </span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> Mother Name</label>
                                                            <input type="text" class="form-control" id="mothername" name="mothername" ng-model="mothername" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.mothername.$dirty && PersonalFrm.mothername.$error.required">Enter Mother Name</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span> Father Mobile</label>
                                                            <input type="text" class="form-control" id="fathermobile" name="fathermobile" ng-model="fathermobile" ng-pattern="/^[0-9]{10,10}$/" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.fathermobile.$dirty && PersonalFrm.fathermobile.$error.pattern">Enter Valid Mobile Number</span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="card-body cardBodyWrapper1" ng-show="reason !=''">
                                    <div class="card card-body noBoxShadow" style="border-bottom: unset;">
                                        <div class="widget-content">
                                            <div class="widget-content-left">
                                                <div class="ribbon ribbon-bookmark  ribbon-success">Fee Details</div>
                                                <div class="row col-lg-12" style="margin-top: 10px; margin-bottom: 10px;">
                                                    <table class="table feeTable" style="border: 1px solid #dee2e6">
                                                        <thead>
                                                            <tr class="bg-info text-center text-white">
                                                                <th>Fee Type</th>
                                                                <th>Amount</th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <tr ng-show="academic_fee > 0">
                                                                <td class="col-lg-6" style="border-right: 1px solid #dee2e6;">Academic</td>
                                                                <td class="col-lg-6 text-center">{{academic_fee}}</td>
                                                            </tr>
                                                            <tr ng-show="hostel_fee > 0">
                                                                <td class="col-lg-6" style="border-right: 1px solid #dee2e6;">Hostel</td>
                                                                <td class="col-lg-6 text-center">{{hostel_fee}}</td>
                                                            </tr>
                                                            <tr ng-show="mess_fee > 0">
                                                                <td class="col-lg-6" style="border-right: 1px solid #dee2e6;">Mess</td>
                                                                <td class="col-lg-6 text-center">{{mess_fee}}</td>
                                                            </tr>
                                                            <tr ng-show="bus_fee > 0">
                                                                <td class="col-lg-6" style="border-right: 1px solid #dee2e6;">Bus</td>
                                                                <td class="col-lg-6 text-center">{{bus_fee}}</td>
                                                            </tr>
                                                        </tbody>

                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="card-body cardBodyWrapper1" ng-show="reason !=''">
                                    <div class="card card-body noBoxShadow">
                                        <div class="widget-content">
                                            <div class="widget-content-left">
                                                <div class="ribbon ribbon-bookmark  ribbon-success">Details of RTGS for refund</div>
                                                <div class="row col-lg-12" style="margin-top: 10px; margin-bottom: 10px;">
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Account Holder Type</label>
                                                            <select class="form-control" ng-model="accountHolderType" id="accountHolderType" name="accountHolderType" ng-change="setAccountHolderName(this,accountHolderType)" required>
                                                                <option value="">Select Account Holder Type</option>
                                                                <option value="Selft">Self</option>
                                                                <option value="Father">Father</option>
                                                                <option value="Mother">Mother</option>
                                                            </select>
                                                            <span class="text-danger" ng-show="PersonalFrm.accountHolderType.$dirty && PersonalFrm.accountHolderType.$error.required">Select A/C Holder Type</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group" <%--ng-show="accountHolderType !=''"--%>>
                                                            <label><span class="text-danger">*</span>Acount Holder Name</label>
                                                            <input type="text" class="form-control" id="accountHolderName" name="accountHolderName" ng-model="accountHolderName" required disabled />
                                                            <span class="text-danger" ng-show="PersonalFrm.accountHolderName.$dirty && PersonalFrm.accountHolderName.$error.required">Enter A/C Holder Name</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Acount Number</label>
                                                            <input type="text" class="form-control" id="accountNumber" name="accountNumber" ng-model="accountNumber" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.accountNumber.$dirty && PersonalFrm.accountNumber.$error.required">Enter Account Number</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Bank Name</label>
                                                            <input type="text" class="form-control" id="bankName" name="bankName" ng-model="bankName" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.bankName.$dirty && PersonalFrm.bankName.$error.required">Enter Bank Name</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Branch Name</label>
                                                            <input type="text" class="form-control" id="branchName" name="branchName" ng-model="branchName" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.branchName.$dirty && PersonalFrm.branchName.$error.required">Enter Branch Name</span>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>IFSC Code</label>
                                                            <input type="text" class="form-control" id="ifscCode" name="ifscCode" ng-model="ifscCode" required />
                                                            <span class="text-danger" ng-show="PersonalFrm.ifscCode.$dirty && PersonalFrm.ifscCode.$error.required">Enter IFSC Code</span>
                                                        </div>
                                                    </div>
                                                     <div class="col-lg-6">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Cancelled Cheque Or Bank Passbook <small class="text-bold text-danger">(.pdf)</small></label>
                                                            <input type="file" class="form-control" id="passbook" name="passbook" ng-model="passbook" accept="application/pdf" onchange="ValidateSize(this)"  required />
                                                        </div>
                                                    </div>
                                                      <div class="col-lg-12">
                                                        <div class="position-relative form-group">
                                                            <label><span class="text-danger">*</span>Mention remark of <b class="text-primary">{{reason}}</b></label>
                                                            <textarea  class="form-control" id="remark" name="remark" ng-model="remark" required></textarea>
                                                            <span class="text-danger" ng-show="PersonalFrm.remark.$dirty && PersonalFrm.remark.$error.required">Enter Remark</span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <hr class="padding:10px;" ng-show="reason !=''" />
                            <div ng-show="reason !=''" class=" card-body cardBodyWrapper1">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <input type="checkbox" ng-model="disclaimer" name="disclaimer" id="disclaimer" />&nbsp;<span class="text-bold text-info">I hereby declare that all the above information is correct as per my consent, so I am requesting withdrawal with the same.</span>
                                        
                                    </div>
                                </div>
                                <div class="row col-lg-12">
                                    <div class="col-lg-10"></div>
                                    <div class="col-lg-2">
                                        <button type="submit" class="btn btn-info" <%--ng-disabled="!PersonalFrm.$valid"--%> ng-click="submitForm()">Submit Request</button>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </form>
                </div>
            </div>
            
        </div> 
    </div>
    <script src="/Static/js/main.min.js"></script>
    <script src="/Static/js/bootstrap.min.js"></script>
    <script src="/Static/js/materialize.min.js"></script>
    <script src="/Static/js/custom.js"></script>
    <script src="/Scripts/swalalert.js"></script>
    <script>
        var myApp = angular.module('myApp', []);
        myApp.service('withdrawService', function ($http) {
            this.withdraw = function (data, url) {
                var request = $http({
                    method: 'POST',
                    url: url,
                    headers: { 'Content-Type': 'application/json' },                    
                    data: JSON.stringify(data)
                });
                return request;
            }
        });     
        myApp.controller("withdrawForm", function ($scope, withdrawService, $http) { 
            $scope.withdrawRequests = [];
            $scope.DateToday = new Date();
            $scope.reason = '';
            $scope.CheckRequest = function () {
                var httpreq = {
                    method: 'POST',
                    url: '../../ASP/AdmissionWithdraw.aspx/CheckRequest',
                    headers: {
                        'Content-Type': 'application/json; charset=utf-8',
                        'dataType': 'json'
                    },
                    data: {},
                }
                $http(httpreq).then(function (response) {
                    console.log(response);
                    if (response.data.d.Status == "Success") {                      
                        $scope.withdrawRequests = response.data.d.Request;

                        if ($scope.withdrawRequests.filter(x => (x.status == 'Requested')).length>0)
                        {
                            $scope.reasonListFlag = false;
                            
                            $scope.getStudent();

                        } else {
                            $scope.getPage();
                            $scope.reasonListFlag = true;
                        }                        
                    }
                    else if (response.data.d.Status == 'NoRequest') {
                        $scope.getPage();
                        $scope.reasonListFlag = true;
                    }
                });
            };
            $scope.CheckRequest();
            $scope.getPage = function () {                
                var httpreq = {
                    method: 'POST',
                    url: '../../ASP/AdmissionWithdraw.aspx/GetReasonList',
                    headers: {
                        'Content-Type': 'application/json; charset=utf-8',
                        'dataType': 'json'
                    },
                    data: {},
                }
                $http(httpreq).then(function (response) {
                    console.log(response);
                    if (response.data.d.Message == "Success") {
                        $scope.reasonList = response.data.d.list;
                        $scope.getStudent();
                    }
                });
                console.log($scope.reason);
            }

            
            $scope.getStudent = function () {
                var httpreq = {
                    method: 'POST',
                    url: '../../ASP/AdmissionWithdraw.aspx/getStudent',
                    headers: {
                        'Content-Type': 'application/json; charset=utf-8',
                        'dataType': 'json'
                    },
                    data: {},
                }
                $http(httpreq).then(function (response) {
                    
                    if (response.data.d.Message == "Success") {
                        $scope.student = response.data.d.list;
                        $scope.sregno = $scope.student.sregno;
                        $scope.sname = $scope.student.student_name;
                        $scope.course = $scope.student.student_course + '-' + $scope.student.student_branch;                      
                        $scope.smobile = $scope.student.student_phone;
                        $scope.fathername = $scope.student.student_father;
                        $scope.mothername = $scope.student.student_mother;
                        $scope.fathermobile = $scope.student.father_mobile;                        
                        $scope.dob = new Date($scope.student.student_dob);         
                        
                        $scope.academic_fee = $scope.student.academic_fee;
                        $scope.bus_fee = $scope.student.bus_fee;
                        $scope.hostel_fee = $scope.student.hostel_fee;
                        $scope.mess_fee = $scope.student.mess_fee;
                        $scope.fileNo = $scope.student.student_File;
                        $scope.studentID = $scope.student.student_id;

                        //$scope.accountHolderType = $scope.withdrawRequest.AcHolderType;
                        //$scope.accountHolderName = $scope.withdrawRequest.AcHolderName;
                        //$scope.accountNumber = $scope.withdrawRequest.AcNumber;
                        //$scope.bankName = $scope.withdrawRequest.BankName;
                        //$scope.branchName = $scope.withdrawRequest.BranchName;
                        //$scope.ifscCode = $scope.withdrawRequest.IFSCCode;
                        
                    }
                });
            
            };

            $scope.setAccountHolderName = function (v,x) {
                console.log(x);
                if (x == 'Selft') {
                    console.log($scope.accountHolderType, $scope.sname);
                    $scope.accountHolderName = $scope.sname;
                }
                else if (x == 'Father') {
                    $scope.accountHolderName = $scope.fathername;
                }
                else if (x == 'Mother') {
                    $scope.accountHolderName = $scope.mothername;
                }
            }  
            
            
            $scope.submitForm = function () {

                if ($("#sname").val() == "") {
                    alert("Please Enter Name");
                    $("#sname").focus();
                    return false;
                }
                if ($("#smobile").val() == "") {
                    alert("Please Mention Your Contact Number");
                    $("#smobile").focus();
                    return false;
                }
                if ($("#dob").val() == "") {
                    alert("Please Mention Your Date of Birth");
                    $("#dob").focus();
                    return false;
                }
                if ($("#fathername").val() == "") {
                    alert("Please Mention Your Father Name");
                    $("#fathername").focus();
                    return false;
                }
                if ($("#mothername").val() == "") {
                    alert("Please Mention Your Mother Name");
                    $("#mothername").focus();
                    return false;
                }
                if ($("#fathermobile").val() == "") {
                    alert("Please Mention Father Contact Number");
                    $("#fathermobile").focus();
                    return false;
                }
                if ($("#accountHolderType").val() == "") {
                    alert("Please Select A/C Holder Type");
                    $("#accountHolderType").focus();
                    return false;
                }
                if ($("#accountHolderName").val() == "") {
                    alert("Please Mention A/C Holder Name");
                    $("#accountHolderName").focus();
                    return false;
                }
                if ($("#accountNumber").val() == "") {
                    alert("Please Mention A/C Number");
                    $("#accountNumber").focus();
                    return false;
                }
                if ($("#bankName").val() == "") {
                    alert("Please Enter Bank Name");
                    $("#bankName").focus();
                    return false;
                }
                if ($("#branchName").val() == "") {
                    alert("Please Mention Bank Branch Name");
                    $("#branchName").focus();
                    return false;
                }
                if ($("#ifscCode").val() == "") {
                    alert("Please Mention IFSC Code of Related Bank Branch");
                    $("#ifscCode").focus();
                    return false;
                }
                if ($("#passbook").val() == "") {
                    alert("Please Upload Cancelled Cheque Or Bank Passbook (.pdf)");
                    $("#passbook").focus();
                    return false;
                }
                if ($("#remark").val() == "") {
                    alert("Please Mention Remark ...");
                    $("#remark").focus();
                    return false;
                }
                if ($("#disclaimer:checked").length == "") {
                    alert("Please Accept The Disclaimer");
                    $("#disclaimer").focus();
                    return false;
                }

                if (confirm('Are you sure to submit admission withdraw request ?')) {
                    var tempData = {
                        'AcHolderType': document.getElementById('accountHolderType').value,
                        'AcHolderName': document.getElementById('accountHolderName').value,
                        'AcNumber': document.getElementById('accountNumber').value,
                        'BranchName': document.getElementById('branchName').value,
                        'IFSCCode': document.getElementById('ifscCode').value,
                        'BankName': document.getElementById('bankName').value,
                        'Reason': document.getElementById('reason').value,
                        'RequestBy': document.getElementById('sname').value,
                        'MotherName': document.getElementById('mothername').value,
                        'Remark': document.getElementById('remark').value,
                    }

                    var httpreq = {
                        method: 'POST',
                        url: '../../ASP/AdmissionWithdraw.aspx/submitRequest',
                        headers: {
                            'Content-Type': 'application/json; charset=utf-8',
                            'dataType': 'json'
                        },
                        data: tempData
                    }
                    $http(httpreq).then(function (response) {
                        
                        if (response.data.d.indexOf("Success")>=0) {

                            var fileUpload = $("#passbook").get(0);
                            var files = fileUpload.files;
                            var test = new FormData();
                            for (var i = 0; i < files.length; i++) {
                                test.append(files[i].name, files[i]);
                            }
                            $.ajax({
                                url: '/ImageUpload.ashx?type=AdmissionWithdrawn_' + response.data.d.split(':')[1],
                                type: 'POST',
                                data: test,
                                cache: false,
                                contentType: false,
                                processData: false,
                                success: function (file) {
                                    console.log(file);
                                    alert("Your admission withdraw request as been submitted successfully");
                                    window.close();
                                }
                            });
                           
                        }
                        else {
                            alert(response.data.d);
                        }
                    });
                }
            }

            $scope.RemoveRequest = function (refNo) {
               
                if (confirm("Are you sure you want to remove this request?")) {
                    var httpreq = {
                        method: 'POST',
                        url: '../../ASP/AdmissionWithdraw.aspx/RemoveRequest',
                        headers: {
                            'Content-Type': 'application/json; charset=utf-8',
                            'dataType': 'json'
                        },
                        data: { 'refno': refNo }
                    }
                    $http(httpreq).then(function (response) {
                        console.log(response);
                        if (response.data.d.Message == "Success") {
                            alert("Your Request has been removed successfully");
                            $scope.CheckRequest();
                        }
                    });
                }
               
            }
        });
        function ValidateSize(file) {
            var fileName = document.getElementById('passbook').value.toLowerCase();
            if (!fileName.endsWith('.pdf')) {
                alert('Please upload pdf file only.');
                $(file).val('');
                return false;
            }

            var FileSize = file.files[0].size / 1024 / 1024; // in MB
            if (FileSize > 4) {
                alert('File size exceeds 4 MB');
                $(file).val(''); //for clearing with Jquery
            } else {

            }
        }
    </script>

    
</body>
</html>
