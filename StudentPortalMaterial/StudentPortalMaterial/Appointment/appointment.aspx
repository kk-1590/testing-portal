<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="appointment.aspx.cs" Inherits="WebApplication2.Appointment.appointment" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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

        <!--SKEl-->
        <link rel="stylesheet" href="css/skel.css" />
        <link rel="stylesheet" href="css/style.css" />        

        <script type="text/javascript" src="js/Verhoeff.js"></script>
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
                if (parseInt(keycode) >= 112 && parseInt(keycode) <= 123) {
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
                            <a class="rd">
                                <i class="fa fa-mobile-phone rd"></i>
                                <h4 class="rd">Verify<br>Yourself</h4>
                            </a>
                            <img class="arr" src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a>
                                <i class="fa fa-hospital-o"></i>
                                <h4 >Choose<br>Meeting Person</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a>
                                <i class="fa fa-calendar"></i>
                                <h4>Select<br>Date</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a>
                                <i class="fa fa-user"></i>
                                <h4>Confirm<br>Appointment</h4>
                            </a>
                        </li>
                    </ul>
                    </center>
                </div> </center>
        </div></center>
        <section class="page">
        
            <div class="container">        
                <div class="row">
                    <div class="6u 12u(small)">
                        <div class="steps">
                            <div class="step_head">
                                <h2> Need an appointment?</h2>
                                <h3>Follow the simple steps below and get your appointment fixed online!</h3>
                            </div>

                            <div class="book_pts" style="width:100%; padding:10px;">
                                <p class="txtgreen">
                                    <span>1.</span>
                                    <i class="fa fa-mobile-phone"></i>
                                    Verify yourself using User-ID & Contact Details
                                </p>

                                <div class="connector">
                                    <span class="lngline"></span>
                                    <span class="circle"></span>
                                    <span class="lngline"></span>
                                </div> 

                                <p class="txtred">
                                    <span>2.</span>
                                    <i class="fa fa-hospital-o"></i>
                                    Choose Meeting Person
                                </p>

                                <div class="connector">
                                    <span class="lngline"></span>
                                    <span class="circle"></span>
                                    <span class="lngline"></span>
                                </div> 

                                <p>
                                    <span>3.</span>
                                    <i class="fa fa-calendar"></i>
                                    Select date of appointment
                                </p>

                                <div class="connector">
                                    <span class="lngline"></span>
                                    <span class="circle"></span>
                                    <span class="lngline"></span>
                                </div> 

                                <p>
                                    <span>4.</span>
                                    <i class="fa fa-comments-o"></i>
                                    Get confirmation sms
                                </p>
                            </div>


                            <div class="step_head contactdiv">
                                <h3>Have queries?</h3>
                                <h4>e-mail us  helpdesk-glausoftwaresupport@gla.ac.in</h4>
                            </div>

                        </div>    

                    </div>

                    <div class="6u 12u(small)">
                        <div class="appoint_box">
                            <div class="appoint_head">
                                <h2>Book Your <span>Appointment Here</span></h2>
                            </div>
                            <h5 class="title">Request : <asp:Label ID="UName" runat="server" Text="Student"></asp:Label> ( <asp:Label ID="UType" runat="server" Text="Student"></asp:Label> )</h5>
                            <form id="form1" runat="server" autocomplete="off">

                                <div class="wide90">
                                    <div class="row" >
                                        <div class="12u">
                                            <b><span style="font-size: 12px; color:Red;">* Do not use this utility in any unauthorized / unneccsary purpose. This may leads to block your account.<br/>* This utlity can generate OTP for any account only twice in a day.<br/>* In case your contact no. is not available here then update it first through your GLAMS account.
                                            </span></b>
                                        </div>
                                        <div class="margin10" style="margin-top:10px;color:red;">
                                            
                                        </div> 
                                    </div>
                                    <div class="row" >                                        
                                        <div class="6u">
                                            <label><asp:Label ID="UType2" runat="server" Text="Student"></asp:Label> Unique Code</label>
                                            <asp:TextBox ID="uid" placeholder="Unique User ID" MaxLength="15" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="6u">
                                            <label><asp:Label ID="Label1" runat="server" Text="Student"></asp:Label> Mob. No.</label>
                                            <asp:TextBox ID="ucno" placeholder="Mobile No." MaxLength="12" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="margin10" style="margin-top:10px;color:red;">
                                            
                                        </div> 
                                    </div>  
                                    <asp:Panel ID="Panel2" Visible="false" runat="server">
                                    <div  class="row" >
                                    <div class="12u" style="color:Red; font-weight:bold; "><asp:Label ID="Error" runat="server" Text="Label"></asp:Label></div>
                                    </div>
                                    </asp:Panel>
                                       <asp:Panel ID="Panel1" Visible="false" runat="server">
                                    <div class="row" id="boolpanel" style=" display:none;" >
                                          <div class="otpee 12u">
                                                <h4 class="sub_head" style="margin: 0px;margin-bottom: 10px;">OTP (6 Digit One Time Password)</h4>
                                            </div>
                                      
                                        <div class="5u">
                                            <input type="text" id="uotp" placeholder="Type OTP" name="uid" maxlength="15" value=""   />
                                        </div>
                                        <div class="2u">                                                                                        &nbsp;
                                        </div>                                        
                                        <div class="5u">                                            
                                            <input type="button" name="startbooking" id="startbooking" value="Proceed" class="button button-small" style="width:100%; padding:8px 1.4em 7px;display:block; margin-top:5px;" onclick="return validateForm();" />
                                        </div>
                                        <div class="12u">                                            
                                            <a id="resendplease" style=" float:right; margin-top:10px; cursor:pointer;" onclick="return ShowOTPEnter('0');"  ><u>Click Here if OTP not received?</u></a>
                                        </div>
                                        <div class="margin10" style="margin-top:10px;color:red;">
                                            
                                        </div> 
                                    </div>                             
                                    <div  class="row" id="otppanel">        
                                        <div class="12u" style="color:Red; display:none; font-weight:bold; ">Sorry! You have used this utility twice today... Your account will be unlocked after 24 hours.                 </div>
                                        <div class="4u">
                                            <div id="mycap" class="capimg"></div>
                                        </div> 
                                        <div class="4u">
                                            <input type="text" id="txtkey"  style="    height: 2.7em;    margin-top: 0px;" autocomplete="off" name="txtkey"   value=""  placeholder="Type Answer"  onkeypress="return isNumberKey(event);" maxlength="5" /> 
                                            <input type="text" id="matchkey"  style=" display:none;" /> 
                                        </div>
                                        <div class="4u">
                                            <input type="button" name="getotp" onclick="return validateandsendOTP();" id="getotp" value="Proceed" class="button button-small" style="width:100%; line-height: 26px; padding:8px 1.4em 7px;display:block;" onclick="return validateForm();" />
                                        </div>
                                    </div>    
                                    </asp:Panel>                                
                                    <div style="display:block;" class="row">                                        
                                        
                                    </div>
                                    <script type="text/javascript">

                                        function DrawBotBoot() {
                                            var a = Math.ceil(Math.random() * 10);
                                            var b = Math.ceil(Math.random() * 10);
                                            var c = a + b
                                            document.getElementById("mycap").innerHTML = "" + a + " + " + b + " = &nbsp;<i style=\"font-size:18px; cursor:pointer;\" onclick=\"return DrawBotBoot();\"  class=\"fa\">&#xf021;</i>";
                                            document.getElementById("matchkey").value = c;
                                            return false;
                                        }

                                        function ShowOTPEnter(type) {
                                            if (type == "1") {
                                                document.getElementById("uotp").value = "";
                                                document.getElementById("uotp").focus();
                                                boolpanel.style.display = null;
                                                otppanel.style.display = "none";
                                            }
                                            else {
                                                DrawBotBoot();
                                                document.getElementById("txtkey").value = "";
                                                document.getElementById("uotp").value = "";                                                
                                                otppanel.style.display = null;
                                                boolpanel.style.display = "none";
                                                document.getElementById("txtkey").focus();
                                            }
                                            return false;
                                        }

                                        function validateandsendOTP() {
                                            if (document.getElementById("uid").value.trim().length <= 0) {
                                                alert(document.getElementById("UType2").textContent.trim() + ' Unique Code');
                                                document.getElementById("uid").focus();
                                                return false;
                                            }
                                            if (document.getElementById("ucno").value.trim().length <= 0) {
                                                alert('Sorry! Your Contact No. Is Not Available In The System... Please Update First To Proceed...');
                                                document.getElementById("ucno").focus();
                                                return false;
                                            }
                                            else {
                                                if (document.getElementById("ucno").value.trim().length < 10) {
                                                    alert('Sorry! Your Contact No. Is Invalid.... Please Update First To Proceed...');
                                                    document.getElementById("ucno").focus();
                                                    return false;
                                                }
                                            }
                                            if (document.getElementById("txtkey").value.trim().length <= 0) {
                                                alert('Please Enter Captcha...');
                                                document.getElementById("txtkey").focus();
                                                return false;
                                            }
                                            else {
                                                if (parseInt(document.getElementById("txtkey").value.trim()) != parseInt(document.getElementById("matchkey").value.toString().trim())) {
                                                    DrawBotBoot();
                                                    alert("Invalid Captcha");
                                                    document.getElementById("txtkey").value = "";
                                                    document.getElementById("txtkey").focus();                                                    
                                                    return false;
                                                }
                                            }
                                            GetOTP();                                            
                                            return false;
                                        }
    </script>                                    
                                </div>
                            </form>
                        </div>

                    </div>
                </div>

            </div>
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

    <script type="text/javascript">
        $(document).ready(function () {
            /**********MOBILE_NAVIGATION**********/
            $('.appoint_box').each(function () {

                var $this = $(this),
                toggle = $this.find('.submit'),
                inner = $this.find('.otp');

                toggle.click(function () {
                    inner.slideDown('slow');
                });

            });
        });
    </script>
    <script type="text/javascript">
     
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

        DrawBotBoot();
        function validateForm() {            
            var strVal = document.getElementById("uid").value;
            if (strVal.length <= 0) // Minimum length.
            {
                alert("Invalid User Account!");
                return false;
            }

            strVal = document.getElementById("ucno").value;
            if (strVal.length < 10) // Minimum length.
            {
                alert("Invalid Mobile No!");
                return false;
            }
                       

            var strVal = document.getElementById("txtkey").value.toString().trim();
            if (strVal.length <= 0) // Minimum length.
            {
                alert("Enter Captcha");
                return false;
            }
            else {
                if (parseInt(strVal) != parseInt(document.getElementById("matchkey").value.toString().trim())) {
                    alert("Invalid Captcha");
                    document.getElementById("txtkey").value = "";
                    document.getElementById("txtkey").focus();
                    DrawBotBoot();
                    return false;
                }
            }

            strVal = document.getElementById("uotp").value.toString().trim();
            if (strVal.length <= 5) // Minimum length.
            {
                alert("Enter 6-Digit Valid OTP");
                document.getElementById("uotp").value = "";
                document.getElementById("uotp").focus();
                return false;
            }

            else {
                ValidateOTP();   
            }

            return false;            
        }
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode != 46 && charCode > 31
                    && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

        function GetOTP() {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "appointment.aspx/GetMyOTP",
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        alert('Sorry! Error During OTP Generation... Please Try Again After Some Time...');
                    }
                    else {
                        var giveres = $.map($.parseJSON(data), function (o) { return o.result; });
                        if (giveres.toString().indexOf("Ok:") != "-1") {
                            ShowOTPEnter('1');
                            var myotpcnts = $.map($.parseJSON(data), function (o) { return o.extra; });
                            if (parseInt(myotpcnts) >= 2) {
                                resendplease.innerHTML = "";
                            }
                            document.getElementById("uotp").focus();
                            return false;
                        }
                        else {
                            if (giveres.toString().indexOf("Send:") != "-1") {
                                window.location = giveres.toString().replace("Send:", "");
                                return false;
                            }
                            else {
                                alert(giveres);
                                return false;
                            }
                        }
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Sorry! Error During OTP Generation... Please Try Again After Some Time...');
                }
            });

            return data;
        }

        function ValidateOTP() {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "appointment.aspx/ValidateMyOTP?CT=" + document.getElementById("uotp").value.toString().trim(),
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        alert('Sorry! Error During OTP Validation... Please Try Again After Some Time...');
                    }
                    else {
                        var giveres = $.map($.parseJSON(data), function (o) { return o.result; });
                        if (giveres.toString().indexOf("Ok:") != "-1") {
                            window.location = giveres.toString().replace("Ok:", "");
                            return false;
                        }
                        else {
                            if (giveres.toString().indexOf("Sorry!") != "-1") {
                                alert(giveres);
                                var myotpcnts = $.map($.parseJSON(data), function (o) { return o.extra; });
                                if (parseInt(myotpcnts) >= 3) {
                                    boolpanel.innerHTML = "<div class=\"12u\" style=\"color:Red;  font-weight:bold; \">Sorry! You Have Entered Wrong OTP More Than Required Attempts....<br/>You Need To Start Your Process Again.                 </div>";
                                }
                                else {
                                    document.getElementById("uotp").value = "";
                                    document.getElementById("uotp").focus();
                                }
                                return false;
                            }
                            else {
                                alert(giveres);
                                return false;
                            }
                        }
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Sorry! Error During OTP Generation... Please Try Again After Some Time...');
                }
            });

            return data;
        }

    </script>
</body>
</html>
