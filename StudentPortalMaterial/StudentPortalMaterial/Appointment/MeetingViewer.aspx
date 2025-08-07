<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MeetingViewer.aspx.cs" Inherits="WebApplication2.Appointment.MeetingViewer" %>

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
                if (!((parseInt(keycode) >= 65 && parseInt(keycode) <= 90) || (parseInt(keycode) >= 97 && parseInt(keycode) <= 122) || (parseInt(keycode) >= 40 && parseInt(keycode) <= 57) || (parseInt(keycode) == 32))) {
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
        <style>
        #mymeetdetail li
        {
            line-height:15px;
            padding:0px 10px 5px; 
        }
        </style>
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
        <section class="page">
        <form id="form1" runat="server" style=" " autocomplete="off">
            <div class="container">        
                <div class="row">                    
                    <div class="6u 12u(small)" style=" margin-bottom:10px; margin-top:10px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd">
                                <h5>
                                    <span>Meeting Owner</span>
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
                            <center>                            
                            <div class="day monday"><div class="class green" data-tooltip="Available For Booking">Avail.</div></div>                                                                                    
                            <div class="day monday"><div class="class blue" data-tooltip="Already Booked">Book</div></div>
                            <div class="day monday"><div class="class yellow" data-tooltip="Booked But Not Passed By P.A.">Approval?</div></div>
                            <div class="day monday"><div class="class orange" data-tooltip="Holiday">Holi.</div></div>                            
                            <div class="day monday"><div class="class turquoise" data-tooltip="Booked & Performed">Done!</div></div>                            
                            <div class="day monday"><div class="class red" data-tooltip="Not Approved & Expired">Expire</div></div></center>
                            <%--<div id="timetable" runat="server">--%>
                            <div id="timetable" ></div>
                                 <div id = "divBackground" style="position: fixed; z-index: 1050; height: 100%; width: 100%; top: 0; left:0; background-color :lightgray !important; filter: alpha(opacity=60); opacity: 0.6;display:none">        
</div>                                           
<div id="mydiv" class=" filtering" style="position:fixed; display:none;  border-radius: 4px; border:lightgray 1px solid;    -webkit-border-radius: 4px; background-color:White; font-size:12px; z-index:0;z-index:1053; width: 90%; top: 0; left:0; margin-left:5%; margin-top:2%; ">                                                                                                                                           
<div class="12u 12u(small)" style=" margin-top:0px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd"><img src="../Content/Image/cancel_ic.png" onclick="return MyHideModalDiv();" width="20px" style=" cursor:pointer; float:right; margin-right:-17px; margin-top:-17px;" />
                                <h5>
                                    <span>Meeting Details</span><div id="slotid" style=" display:none;"></div><div id="slotdate" style=" display:none;"></div>
                                </h5>
                            </div>                            
                            <ul class="details" id="mymeetdetail">                                                              
                            </ul>                            
                        </div>    
</div>
</div>
<div id="mydiv2" class=" filtering" style="position:fixed; display:none;  border-radius: 4px; border:lightgray 1px solid;    -webkit-border-radius: 4px; background-color:White; font-size:12px; z-index:0;z-index:1053; width: 90%; top: 0; left:0; margin-left:5%; margin-top:2%; ">                                                                                                                                           
<div class="12u 12u(small)" style=" margin-top:0px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd"><img src="../Content/Image/cancel_ic.png" onclick="return MyHideModalDiv2();" width="20px" style=" cursor:pointer; float:right; margin-right:-17px; margin-top:-17px;" />
                                <h5>
                                    <span>Meeting Details - Slot Open</span><div id="slotid2" style=" display:none;"></div><div id="slotdate2" style=" display:none;"></div>
                                </h5>
                            </div>                            
                            <ul class="details" id="mymeetdetail2">                                                                                              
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
                url: "MeetingViewer.aspx/GetStatistics?Step=" + stp + "&MyCurrent=" + cno,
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

        function MyLoadModalDiv2(mslotid, bookdate, bookdateshow, bookslotshow, rsn) {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv2");

            var vv = "<li><span>Date</span><span class=\"sepra\">:</span>" + bookdateshow + "</li>";
            vv = vv + "<li><span>Slot</span><span class=\"sepra\">:</span>" + bookslotshow + "</li>";
            vv = vv + "<li><span>Type</span><span class=\"sepra\">:</span>" + rsn + "</li>";
            vv = vv + "<li><span>Reason</span><span class=\"sepra\">:</span>" + bookdate + "</li>";
            vv = vv + "<li style='text-align:right;'><input type=\"button\" class=\"button button-small\" style=\" margin:0px; \" value=\"Open Slot\" id=\"o_btn\" name=\"o_btn\"  onclick=\"javascript:OpenBooking(); return false;\"/></li>";
            mymeetdetail2.innerHTML = vv;
            
            slotdate.innerHTML = bookdate;
            slotid.innerHTML = mslotid;


            bcgDiv.style.display = "block";
            mydiv.style.display = "block";
            return false;
        }
        


        function MyLoadModalDiv(mslotid, bookdate, bookdateshow, bookslotshow, approvedornot, cancelornot) {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv");

            /*myspanslot.innerHTML = bookslotshow;
            myspandate.innerHTML = bookdateshow;
            document.getElementById("meetinarea").value = "";*/

            slotdate.innerHTML = bookdate;
            slotid.innerHTML = mslotid;

            GetReq(mslotid, approvedornot, cancelornot);

            bcgDiv.style.display = "block";
            mydiv.style.display = "block";
            return false;
        }

        function GetReq(stp, approvedornot, cancelornot) {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingViewer.aspx/GetBookDetails?Step=" + stp + "&MyCurrent=" + approvedornot + "_" + cancelornot + "",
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
                        mymeetdetail.innerHTML = myre;
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Error! During Processing Your Request...');
                }
            });

            return data;
        }

        function MyHideModalDiv() {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv");

            bcgDiv.style.display = "none";
            mydiv.style.display = "none";
            return false;
        }

        function MyHideModalDiv2() {

            var bcgDiv = document.getElementById("divBackground");
            var mydiv = document.getElementById("mydiv2");

            bcgDiv.style.display = "none";
            mydiv.style.display = "none";
            return false;
        }

        function ApproveBooking() {
            if (confirm('Would You Like To Approved This Meeting?')) {                
                PassReq(slotid.innerHTML, '');
            }
            return false;
        }

        function OpenBooking() {
            if (confirm('Would You Like To Open This Slot For Meeting Booking?')) {
                OpenReq(slotid.innerHTML, '');
            }
            return false;
        }

        function CancelBooking(typ) {
            var addms = '';
            if (typ == "1") {
                addms = " & Book Next Slot Available";
            }

            if (confirm('Would You Like To Cancel This Meeting' + addms + ' ?')) {
                var v = prompt('Please Specify Reason of Cancellation?');
                if (v != null) {
                    if (v.length > 0) {
                        FailReq(slotid.innerHTML, encodeURIComponent(v.toString()),typ);
                    }
                    else {
                        alert('Please Type Reason of Cancellation Before Cancellation?');
                    }
                }
            }
            return false;
        }

        function OpenReq(stp, cno) {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingViewer.aspx/OpenSlotReq?Step=" + stp + "&MyCurrent=" + cno,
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
                        GetStatistics('C');
                        MyHideModalDiv2();
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Error! During Processing Your Request...');
                }
            });

            return data;
        }

        function PassReq(stp, cno) {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingViewer.aspx/AppReq?Step=" + stp + "&MyCurrent=" + cno,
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
                        GetStatistics('C');
                        MyHideModalDiv();
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Error! During Processing Your Request...');
                }
            });

            return data;
        }

        function FailReq(stp, cno,typ) {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingViewer.aspx/CanReq?Step=" + stp + "&MyCurrent=" + cno + "&MyType=" + typ,
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        alert('Error! During Processing Your Request - 1...');
                    }
                    else {
                        GetStatistics('C');
                        MyHideModalDiv();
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