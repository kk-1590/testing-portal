<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MeetingWith.aspx.cs" Inherits="WebApplication2.Appointment.MeetingWith" %>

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
                            <a class="rd">
                                <i class="fa fa-hospital-o rd"></i>
                                <h4 class="rd">Choose<br>Meeting Person</h4>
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
        <form id="form1" runat="server" autocomplete="off">
            <div class="container">        
                <div class="row">
                    <div class="12u 12u(small)" style=" margin-bottom:10px;" >
                        <div class="steps appoint_box">
                            <div class="adhar_hd">
                                <h5>
                                    <span>Your Contact Details</span>
                                </h5>
                            </div>
                            <ul id="mydetail" runat="server" class="details">                                
                            </ul>
                        </div>    
                    </div>

                    <div class="12u 12u(small)"  style=" margin-bottom:10px;"  >
                        <div class="appoint_box">
                            <div class="adhar_hd">
                                <h5 ><span><i class="fa fa-user" ></i>  Want Appointment With ?</span></h5>
                            </div>

                            
                                <div class="wide90">

                                    <div class="form_row" id="card-4"  style="perspective: 1110px; position: relative;">
                                        <div class="margin15"></div>

                                        <div class="front" style="backface-visibility: hidden; transform-style: preserve-3d; z-index: 1; height: 100%; width: 100%; transition: all 0.5s ease-out 0s; transform: rotateY(0deg);"> 
                                            <label>Select Appointment Person</label>   
                                            <asp:DropDownList ID="state"  onchange="return  Changeme();" runat="server"></asp:DropDownList>
                                            <script>
                                                function Changeme() {
                                                    document.getElementById("proceed").style.display = "none";
                                                    if (document.getElementById("state").value != "") 
                                                    {
                                                        alert('You need to come in the meeting with all the necessary details & supported documents ( if required )');
                                                        document.getElementById("proceed").style.display = null;
                                                    }
                                                    return false;
                                                }
                                            </script>
                                        </div> 
                                    </div>
                                    <hr class="line" />

                                    <div class="txt_right">
                                        <input type="button" class="button button-small resetbtn" value="Cancel" id="Cancel" name="Cancel"  onclick="window.close()"/>
                                        <input type="button" class="button button-small" onclick="return validate();" style=" display:none;margin-left:10px;"  value="Proceed" id="proceed" name="proceed"/>                                        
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

        function validate() {
            var data = "";
            $.ajax({
                type: 'POST',
                url: "MeetingWith.aspx/ProcessWith?CT=" + document.getElementById("state").value.toString().trim(),
                dataType: 'json',
                async: false,
                timeout: 60000,
                contentType: "application/json; charset=utf-8",
                data: {},
                success: function (result) {
                    data = result.d;
                    var mydata = $.map($.parseJSON(data), function (o) { return o.qsno; });
                    if (mydata == "-1") {
                        alert('Sorry! Error During Meeting Schedule... Please Try Again After Some Time...');
                    }
                    else {
                        var giveres = $.map($.parseJSON(data), function (o) { return o.result; });
                        if (giveres.toString().indexOf("Ok:") != "-1") {
                            //alert(giveres);
                            window.location.href = giveres.toString().replace("Ok:", "");
                            return false;
                        }
                        else {
                            alert(giveres);
                            return false;
                        }
                    }
                    return false;
                },
                error: function (xhr, status, error) {
                    alert('Sorry! Error During Meeting Schedule... Please Try Again After Some Time...');
                }
            });

            return data;
        }



        
    </script> 
</body>
</html>
