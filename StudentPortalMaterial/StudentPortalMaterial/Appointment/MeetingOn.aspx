<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MeetingOn.aspx.cs" Inherits="WebApplication2.Appointment.MeetingOn" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="UTF-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
        <meta http-equiv="X-UA-Compatible" content="IE=edge, Chrome=1" />
        <meta http-equiv="Content-Type" content="text/html; charset=UTF-8">
        <meta name="keywords" content="" />
        <meta name="description" content="" />
        <title>GLAMS - Appointment Manager</title>

        <link rel="shortcut icon" href="../assets/images/logo.ico" type="image/x-icon" >


        <!--Fonts-->
        <link href="css/fonts/stylesheet.css" rel="stylesheet" type="text/css" media="all" />
        <link href="css/font-awesome.min.css" rel="stylesheet" type="text/css" media="all" />
        <link href="css/menu.css" rel="stylesheet" type="text/css" media="all" />
        <link href="css/fonts/stylesheet.css" rel="stylesheet" type="text/css" media="all" />


        <link href="css/calendar/timetablestyle.css" rel="stylesheet" type="text/css" media="all" />


        <!--SKEl-->
        <link rel="stylesheet" href="css/skel.css" />
        <link rel="stylesheet" href="css/style.css" />        

        <script>
            function backButtonOverride() {
                setTimeout("backButtonOverrideBody()", 1);
            }

            function backButtonOverrideBody() {
                try {
                    history.forward();
                }
                catch (e) { }
                setTimeout("backButtonOverrideBody()", 500);
            }

            history.forward(0);

            function changeHashOnLoad() {
                window.location.href += "#";
                setTimeout("changeHashAgain()", "50");
            }

            function changeHashAgain() {
                window.location.href += "1";
            }

            var storedHash = window.location.hash;
            window.setInterval(function () {
                if (window.location.hash != storedHash) {
                    window.location.hash = storedHash;
                }
            }, 50);
            changeHashOnLoad();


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

            var fn = function (e) {

                if (!e)
                    var e = window.event;

                var keycode = e.keyCode;
                if (e.which)
                    keycode = e.which;

                var src = e.srcElement;
                if (e.target)
                    src = e.target;
                if (!((parseInt(keycode) >= 65 && parseInt(keycode) <= 90) || (parseInt(keycode) >= 97 && parseInt(keycode) <= 122) || (parseInt(keycode) >= 40 && parseInt(keycode) <= 57) || (parseInt(keycode) == 32))) 
                {
                    // Firefox and other non IE browsers
                    if (e.preventDefault) {
                        e.preventDefault();
                        e.stopPropagation();
                    }
                    // Internet Explorer
                    else if (e.keyCode) {
                        e.keyCode = 0;
                        e.returnValue = false;
                        e.cancelBubble = true;
                    }

                    return false;
                }
            }
            document.onkeypress = document.onkeydown = document.onkeyup = fn
        </script>
    </head>
<body class="appt">
       
        




<section id="header-wrapper">
    <div id="header_top">
        <div class="container">
            <div class="row">
                <div class="12u 12u(small)">
                    <div class="medicare">
                        <i class="fa fa-plus"></i>
                        <span>Meeting Manager</span>
                    </div>
                    <h6 class="logo">GLA University Management System</h6>
                </div>                
            </div>
        </div>
    </div>      
        <div class="clearfix"></div>        
</section>

<div class="clearfix"></div>
        <center><div >
        <center>    <div class="pg_step" style=" width:100%; margin:10px 0px;">                   
                    <center>
                        <ul>
                        <li>
                            <a class="grn">
                                <i class="fa fa-mobile-phone grn"></i>
                                <h4 class="grn">Verify<br/>Yourself</h4>
                            </a>
                            <img class="arr"  src="images/green_arw.png" alt="">
                        </li>                     

                        <li>
                            <a class="rd">
                                <i class="fa fa-hospital-o grn"></i>
                                <h4 class="grn">Choose<br/>Meeting Person</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a class="rd">
                                <i class="fa fa-calendar rd"></i>
                                <h4 class="rd">Select<br/>Date</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a>
                                <i class="fa fa-user"></i>
                                <h4>Confirm<br/>Appointment</h4>
                            </a>
                        </li>
                    </ul>
                    </center>
                </div> </center>
        </div></center>
        <section class="page">
        <form id="form1" runat="server" style=" margin:0px;" autocomplete="off">
            <div class="container">        
                <div class="row">
                    <div class="6u 12u(small)" style=" margin-bottom:10px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd">
                                <h5>
                                    <span>Meeting Person</span>
                                </h5>
                            </div>
                            <ul id="mydetail" runat="server"  class="details">                                
                            </ul>
                        </div>    
                    </div>
                    <div class="6u 12u(small)" style=" margin-bottom:10px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd">
                                <h5>
                                    <span>Meeting With</span>
                                </h5>
                            </div>
                            <ul id="withdetail" runat="server"  class="details">
                            </ul>
                        </div>    
                    </div>

                    <div class="12u 12u(small)"   >
                        <div class="appoint_box" style=" margin-bottom:30px;">
                            <div class="adhar_hd">
                                <h5 ><span><i class="fa fa-calendar " ></i> Calender </span><span style="float:right; "><span></span><span id="previousbutton" style="display:none;"  data-tooltip="Previous Week"><i class="fa fa-chevron-left " style="margin-top:5px; cursor:pointer;" onclick="return GetStatistics('B');"  ></i></span><span style="font-weight: bold;cursor:pointer; display:none;" data-tooltip="Today"  id="todaybutton" onclick="return GetStatistics('T');"   >&nbsp;T&nbsp;</span><span id="nextbutton" style="display:none;" data-tooltip="Next Week"><i class="fa fa-chevron-right "  style="margin-top:5px; cursor:pointer;"  onclick="return GetStatistics('F');"   ></i></span></span></h5>
                            </div>
                            
                            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                            <asp:Label ID="MyStartHide" runat="server" style=" display:none" ></asp:Label><asp:Label ID="MyEndHide" runat="server" style=" display:none" ></asp:Label><asp:Label ID="MyTodayHide" runat="server" style=" display:none" ></asp:Label><asp:Label ID="MyCurrent" style=" display:none"  runat="server" ></asp:Label><asp:Label ID="MyCode" style=" display:none"  runat="server" ></asp:Label> <asp:Label ID="MyType" style=" display:none"  runat="server" ></asp:Label>  
                            <center><div class="day monday"><div class="class gray" data-tooltip="Date Passed">Exp.</div></div>
                            <div class="day monday"><div class="class grey" data-tooltip="Not Available">N.A.</div></div>
                            <div class="day monday"><div class="class green" data-tooltip="Available For Booking">Avail.</div></div>
                            <div class="day monday"><div class="class blue" data-tooltip="Already Booked">Book</div></div>
                            <div class="day monday"><div class="class orange" data-tooltip="Holiday">Holi.</div></div>
                            <div class="day monday"><div class="class purple" data-tooltip="Blocked">Block</div></div></center>
                            <%--<div id="timetable" runat="server">--%>
                            <div id="timetable" ></div><input type="button" class="button button-small resetbtn" style=" float:right; margin:10px; " value="Change Person" id="Cancel" name="Cancel"  onclick="javascript:if(confirm('Would You Like To Change Meeting Person?')){window.location='MeetingWith.aspx';} return false;"/>                            
                                 <div id = "divBackground" style="position: fixed; z-index: 1050; height: 100%; width: 100%; top: 0; left:0; background-color :lightgray !important; filter: alpha(opacity=60); opacity: 0.6;display:none">        
</div>                                           <div id="mydiv" class=" filtering" style="position:fixed; display:none;  border-radius: 4px; border:lightgray 1px solid;    -webkit-border-radius: 4px; background-color:White; font-size:12px; z-index:0;z-index:1053; width: 90%; top: 0; left:0; margin-left:5%; margin-top:10%; ">                                                                                                                                           
<div class="12u 12u(small)" style=" margin-top:0px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd"><img src="../Content/Image/cancel_ic.png" onclick="return MyHideModalDiv();" width="20px" style=" cursor:pointer; float:right; margin-right:-17px; margin-top:-17px;" />
                                <h5>
                                    <span>Meeting Details</span><div id="slotid" style=" display:none;"></div><div id="slotdate" style=" display:none;"></div>
                                </h5>
                            </div>
                            <script>
                                function CopyMe() {
                                    document.getElementById("meetinpurpose").value = document.getElementById("meetinarea").value;
                                    return false;
                                }
                            </script>
                            <ul class="details">
                                <li><span>Date</span><span class="sepra">:</span><div id="myspandate"></div></li>
                                <li><span>Time</span><span class="sepra">:</span><div id="myspanslot"></div></li>
                                <li><span>Area</span><span class="sepra">:</span><asp:DropDownList ID="meetinarea" onchange="return CopyMe();"   runat="server"></asp:DropDownList></li>
                                <li><span>Purpose</span><span class="sepra">:</span><asp:TextBox ID="meetinpurpose" MaxLength="50" placeholder="Agenda of Meeting" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="meetinpurpose_FilteredTextBoxExtender" 
                                        runat="server" Enabled="True" FilterMode="InvalidChars" FilterType="Custom" 
                                        TargetControlID="meetinpurpose" InvalidChars="'&quot;/\#"></asp:FilteredTextBoxExtender>
                                </li>
                                <li style=" text-align:right;"><input type="button" class="button button-small" style="" value="Book Meeting" id="bookmeeting" name="bookmeeting"  onclick="return ValidateBooking();"/>
                                </li>                                
                            </ul>
                        </div>    
</div>
</div>
                           
                        </div>
                    </div>
                </div>

            </div>
             </form>
        </section>
<div class="clearfix"></div>

   


    <script type="text/javascript" src="js/jquery-1.10.1.min.js"></script>
    <script type="text/javascript" src="js/jquery.easing-sooper.js"></script>
    <script type='text/javascript' src='js/superfish.js'></script> 
    <script type='text/javascript' src='js/mobile-menu.js'></script>

    <script type="text/javascript">
        //superfish menu
        $(function () {
            $('ul.sf-menu').superfish({
                delay: 50,
                animation: {
                    opacity: 'show',
                    height: 'show'
                },
                disableHI: false
            });
        });
    </script>
    <script type="text/javascript" src="js/jquery.cookie.js"></script>
    <script type="text/javascript" src="js/skel.min.js"></script>
    <script type="text/javascript" src="js/skel-layers.min.js"></script>
    <script type="text/javascript" src="js/init.js"></script>        

    <script>
        $(document).ready(function () {
            GetStatistics('T');
        });
        

        function GetStatistics(stp) {
            var data = "";
            cno = document.getElementById("MyCurrent").textContent;
            $.ajax({
                type: 'POST',
                url: "MeetingOn.aspx/GetStatistics?Step=" + stp + "&MyCurrent=" + cno,
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        document.getElementById("timetable").innerHTML = "";
                        todaybutton.style.display = "none";
                        nextbutton.style.display = "none";
                        previousbutton.style.display = "none";

                    }
                    else {
                        document.getElementById("timetable").innerHTML = $.map($.parseJSON(data), function (o) { return o.result; });
                        var myvt = $.map($.parseJSON(data), function (o) { return o.extra; });

                        var myarr = myvt.toString().split('#');
                        if (myarr[0] == "No") {
                            previousbutton.style.display = "none";
                        }
                        else {
                            previousbutton.style.display = null;
                        }
                        if (myarr[1] == "No") {
                            todaybutton.style.display = "none";

                        }
                        else {
                            todaybutton.style.display = null;
                        }
                        if (myarr[2] == "No") {
                            nextbutton.style.display = "none";

                        }
                        else {
                            nextbutton.style.display = null;
                        }
                        document.getElementById("MyCurrent").textContent = myarr[3];
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    document.getElementById("timetable").innerHTML = "";
                    todaybutton.style.display = "none";
                    nextbutton.style.display = "none";
                    previousbutton.style.display = "none";
                    alert('Error! Please Re-Generate Your Request...');
                }
            });

            return data;
        }


        function MyLoadModalDiv(mslotid,bookdate,bookdateshow,bookslotshow ) {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv");

            myspanslot.innerHTML = bookslotshow;
            myspandate.innerHTML = bookdateshow;
            document.getElementById("meetinarea").value = "";

            slotdate.innerHTML = bookdate;
            slotid.innerHTML = mslotid;

            bcgDiv.style.display = "block";
            mydiv.style.display = "block";
            return false;
        }

        function MyHideModalDiv() {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv");

            bcgDiv.style.display = "none";
            mydiv.style.display = "none";
            return false;
        }

        function ValidateBooking() {
            {
                var marea = document.getElementById("meetinarea").value.toString().trim();
                var mpur = document.getElementById("meetinpurpose").value.toString().trim();
                if (marea.length <= 0) {
                    alert('Please Select Area/Zone of Meeting');
                    document.getElementById("meetinarea").focus();
                    return false;
                }
                if (mpur.length <= 0) {
                    alert('Please Specify Purpose of Meeting');
                    document.getElementById("meetinpurpose").focus();
                    return false;
                }
                if (confirm('Are You Sure To Submit Your Booking Details'))
                    ValidateReq(slotid.innerHTML, slotdate.innerHTML, marea, mpur);
            }
            return false;
        }


        function ValidateReq(stp, cno, marea, mpur) {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingOn.aspx/ValidateMyReq?Step=" + stp + "&MyCurrent=" + cno + "&Det=" + encodeURIComponent(marea + "#" + mpur),
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        alert('Error! During Processing Your Request...');
                    }
                    else {
                        var myre = $.map($.parseJSON(data), function (o) { return o.result; });
                        var myvt = $.map($.parseJSON(data), function (o) { return o.extra; });

                        if (myre.toString().indexOf("Ok:") != "-1") {
                            window.location.href = myre.toString().replace("Ok:", "");
                            return false;
                        }
                        else {
                            if (myre.toString().indexOf("Booked:") != "-1") {
                                MyHideModalDiv();
                                GetStatistics('T');
                                alert(myre);
                                return false;
                            }
                            else {
                                alert(myre);
                                return false;
                            }
                        }
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Error! During Processing Your Request...');
                }
            });

            return data;
        }

        document.onkeydown = KeyCheck;


        function KeyCheck() {
            {
                if (event.keyCode >= 112 && event.keyCode <= 123) //This is for F5
                {
                    event.keyCode = 0;
                    return false;
                }
            }
        }

    </script>  

</body>
</html>
