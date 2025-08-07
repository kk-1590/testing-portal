<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Confirmation.aspx.cs" Inherits="WebApplication2.Appointment.Confirmation" %>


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
                            <a class="grn">
                                <i class="fa fa-mobile-phone grn"></i>
                                <h4 class="grn">Verify<br>Yourself</h4>
                            </a>
                            <img class="arr"  src="images/green_arw.png" alt="">
                        </li>                     

                        <li>
                            <a class="grn">
                                <i class="fa fa-hospital-o grn"></i>
                                <h4 class="grn">Choose<br>Meeting Person</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a class="grn">
                                <i class="fa fa-calendar grn"></i>
                                <h4 class="grn">Select<br>Date</h4>
                            </a>
                            <img class="arr"  src="images/arrow.png" alt="">
                        </li>

                        <li>
                            <a class="rd">
                                <i class="fa fa-user rd"></i>
                                <h4 class="rd">Confirm<br>Appointment</h4>
                            </a>
                        </li>
                    </ul>
                    </center>
                </div> </center>
        </div></center>
        <section class="page">
        <form id="form1" runat="server"  autocomplete="off">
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
                                <h5 ><span><i class="fa fa-user " ></i> Acknowledgement </span></h5>
                            </div>
                            
                            <div style=" padding:10px; line-height:25px; margin:0px;">
                                <span>Dear <asp:Label ID="ReqType" runat="server" Text=""></asp:Label>, <br/>Your meeting request for 
                                <asp:Label ID="MeetingDetail" runat="server" Font-Bold="True" 
                                    ForeColor="#009933"></asp:Label> has been submitted successfully. You can use your meeting reference no. 
                                <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="#009933"></asp:Label> for future reference. 
                                <asp:Label ID="Label2" runat="server" 
                                    Text="Your request confirmation would be informed to you very soon on your specified contact details or you can also check status from your account"></asp:Label>
                                .</span>
                            </div>
                            <div class="txt_right">
                                        <input type="button" class="button button-small resetbtn" value="Close" id="Close" name="Close" style=" margin:10px;"  onclick="window.close()"/>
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

    <script type="text/javascript">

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

        window.onkeydown = function (e) {
            return false;
        }

    </script>    
    <script type="text/javascript">
//        function OnClose() {


//            if (window.opener != null && !window.opener.closed) {
//                window.opener.HideModalDiv();
//            }
//            this.close();
//        }

//        window.onunload = OnClose;

        function RefreshParent() {
            if (window.opener != null && !window.opener.closed) {
                window.opener.location.HideModalDiv();
            }
        }
        window.onbeforeunload = RefreshParent;


        </script>
  
</body>
</html>

