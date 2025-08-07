<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistrationReceipt.aspx.cs" Inherits="StudentPortalMaterial.ASP.RegistrationReceipt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Student Registration Print</title>
    <link rel="shortcut icon" href="../assets/images/logo.ico" type="image/x-icon" >
    
    <script src="../assets/scripts/DemoSec.js"></script>
     <style type="text/css" media="print">
        
        
        @page {
        size: A4;
        margin: 5px;
    }
    
    </style>
    <style type="text/css" media="all">
    hr{color:#0F3714;background-color:#0F3714;border:0;height:1px}
        .style1
        {
            width: 100%;
        }
        .cmb_style
        {
            border-width:1px;
            border-style:solid;
        }
        .style97
        {
            font-size: 9pt;
             background-color: #CCCCCC;
            text-align: center;
            border:solid 1px black;
        }
        .style84
        {
            height: 3px;
            text-align: center;
            font-weight: bold;
             background-color: #CCCCCC;
        }
        .style82
        {
            text-align: left;
            font-size: 9pt;
        }
        .style130
        {
            font-family: "Trebuchet MS";
            font-size: 9pt;
        }
        .style136
        {
            text-align: left;
            font-size:9pt;
        }
        .style139
        {
            font-size: 9pt;
            width:100px;
        }
        .style142
        {
            font-family: "Trebuchet MS";
            text-align: left;
            font-size: 9pt;
        }
        .style5
        {
            font-family: "Trebuchet MS";
            font-size: 9pt;
        }
        .style148
        {
            font-size: 9pt;
        }
              
        .style149
        {
            text-align: center;
            font-size: 9pt;
        }
              
        .style150
        {
            font-size: 15pt;
        }
              
        .style151
        {
            text-align: center;
            font-size: 9pt;
        }
              
        .style154
        {
            font-size: 9pt;
            font-weight: bold;
            text-decoration: underline;
        }
        .style155
        {
            font-size: 9pt;
            width: 100px;
            font-weight: bold;
            text-decoration: underline;
        }
        .style156
        {
            text-align: left;
            font-size: 9pt;
            font-weight: bold;
            text-decoration: underline;
        }
              
              .show
        {
            display:block;
        }
        
        .hide
        {
            display:none;
        }
        
        .style157
        {
            text-decoration: underline;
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
</head>
<body style="font-family: 'Trebuchet MS'; font-size:9pt;">

    <form id="form1" runat="server">
    <div>
    <center>
    <asp:Panel id="Panel1" runat="server" Width="690px" BorderStyle="Solid" 
            BorderWidth="1px" >
            <div id="prn"><asp:ImageButton ID="ImageButton1" 
                    ImageUrl="../assets/images/Printer-Icon.png" Width="40" OnClientClick="printnow(); window.close();" 
                                        runat="server" 
                    ToolTip="Click Here To Print Registration Acknowledgement" /></div>
        <table class="style1">
            <tr>
                <td>
                    <table class="style1" cellspacing="0">
                        <tr>
                            <td class="style136" height="57" width="57" 
                                style="border-bottom-style: solid; border-bottom-color: #000000; border-bottom-width: 1px;">
                                <img alt="" height="70"
                                    src="../assets/images/glalogo.png" width="70" />
                            </td>
                            <td class="style136" height="57" 
                                style="border-bottom-style: solid; border-bottom-color: #000000; border-bottom-width: 1px;">
                                <span class="style150">GLA University, Mathura</span><span class="style148"><br /> <span class="style139">17km 
                                Stone, NH-2, Mathura-Delhi Road
                                <br />
                                P.O. Chaumuhan, Mathura-281 406 (U.P.) INDIA</span><br class="style5" /> <strong>
                                <span class="style139">Tel.: </span></strong><span class="style139">
                                +91-5662-250900, 250909</span><strong><span class="style139"> Fax: </span>
                                </strong><span class="style139">+91-5662-241687</span></span></td>
                            <td valign="top" align="right" 
                                style="border-bottom-style: solid; border-bottom-color: #000000; border-bottom-width: 1px;">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                                    ShowHeader="False">
                                    <Columns>
                                        <asp:ImageField AlternateText="No Photo" DataImageUrlField="Photo">
                                            <ControlStyle Height="80px" Width="75px" />
                                        </asp:ImageField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td class="style149" colspan="3" style="padding-top: 5px"><center>
                                <asp:Label ID="Label2" runat="server" Text="Student Registration Details" 
                                    style="font-weight: 700; text-decoration: underline"></asp:Label>
                                </center></td>
                        </tr>
                        <tr>
                            <td class="style151" colspan="3">
                                <strong>Registration Status :
                                <asp:Label ID="Label7" runat="server" Text="Not Completed Yet"></asp:Label>
                                &nbsp;</strong></td>
                        </tr>
                        <tr>
                            <td class="style151" colspan="3">
                                <strong>Approved Status : </strong>
                                <asp:Label ID="Label8" runat="server" style="font-weight: 700" 
                                    Text="Not Approved Yet"></asp:Label>
                            </td>
                        </tr>
                    </table>
                   
                    </td>
            </tr>
            <tr>
                <td style="padding-right: 5px">
                    <table class="style1" 
                        style="margin-top: 10px; padding-left: 5px;" 
                        cellpadding="0" cellspacing="0">
                        <tr>
                            <td class="style97" colspan="6">
                                <strong style="text-align: center; font-size: 9pt;">Course / Programme Details</strong></td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;" width="100">
                                Session</td>
                            <td class="style82" valign="middle" width="10" 
                                style="padding-bottom: 2px; padding-top: 2px;">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;" width="600">
                                <asp:TextBox ID="cmb_session" runat="server" 
                                    BorderStyle="None" CssClass="style130" Height="19px" ReadOnly="True" 
                                    Width="100px" ontextchanged="cmb_session_TextChanged"></asp:TextBox>
                            </td>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;">
                                <asp:Label ID="Label1" runat="server" Text="Student ID"></asp:Label>
                            </td>
                            <td style="padding-bottom: 2px; padding-top: 2px; font-size: 9pt;" width="10">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;" width="200">
                                <asp:TextBox ID="cmb_reg" runat="server" BorderStyle="None" 
                                    CssClass="style130" ReadOnly="True" Width="100px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;" width="100">
                                Programme</td>
                            <td class="style82" valign="middle" width="10" 
                                style="padding-bottom: 2px; padding-top: 2px;">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;" width="600">
                                <asp:TextBox ID="lst_nature_prg" runat="server" 
                                    BorderStyle="None" CssClass="style130" ReadOnly="True" Width="100px"></asp:TextBox>
                            </td>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;">
                                Semester</td>
                            <td style="padding-bottom: 2px; padding-top: 2px; font-size: 9pt;" width="10">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;">
                                <asp:TextBox ID="cmb_sem" runat="server" BorderStyle="None" 
                                    CssClass="style130" ReadOnly="True" Width="50px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;" width="100">
                                Course</td>
                            <td class="style82" valign="middle" width="10" 
                                style="padding-bottom: 2px; padding-top: 2px;">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;" width="600">
                                <asp:TextBox ID="cmb_course" runat="server" BorderStyle="None" 
                                    CssClass="style130" ReadOnly="True" Width="100%"></asp:TextBox>
                            </td>
                            <td class="style139" style="padding-bottom: 2px; padding-top: 2px;">
                                Section</td>
                            <td style="padding-bottom: 2px; padding-top: 2px; font-size: 9pt;" width="10">
                                :</td>
                            <td style="padding-bottom: 2px; padding-top: 2px;">
                                <asp:Label ID="section" runat="server" style="font-size: 9pt"></asp:Label>
                            </td>
                        </tr>
                    </table>
  
                    <table cellpadding="0" cellspacing="0" class="style1" 
                        style="margin-top: 10px; padding-left: 5px;">
                        
                        <tr>
                            <td class="style97" colspan="6" style="text-align: center">
                                <strong style="text-align: center; font-size: 9pt;">Personal Details</strong></td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Student&#39;s Name</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                <asp:Label ID="txt_fname" runat="server" style="font-size: 9pt"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Name in Hindi</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style82">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="txt_fname_in_hindi" runat="server" style="font-size: 9pt"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                DOB
                            </td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                <asp:TextBox ID="txt_dob" runat="server" BorderStyle="None" 
                                    CssClass="style142" height="18px" ReadOnly="True" width="100px"></asp:TextBox>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Gender</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style82">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:TextBox ID="gender" runat="server" BorderStyle="None" 
                                    CssClass="style130" ReadOnly="True" Width="70px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Email-ID</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                <asp:Label ID="email" runat="server" style="font-size: 9pt"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Mob.(Student)</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style82">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:TextBox ID="txt_mob_student0" runat="server" BorderStyle="None" 
                                    CssClass="style130" MaxLength="10" ReadOnly="True" Width="100px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Father&#39;s Name</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                <asp:TextBox ID="txt_fathersname" runat="server" BorderStyle="None" 
                                    CssClass="style130" height="18px" ReadOnly="True" width="300px"></asp:TextBox>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Mob.(Father)</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style82">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:TextBox ID="txt_mob_father" runat="server" BorderStyle="None" 
                                    CssClass="style130" ReadOnly="True" Width="100px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Mother&#39;s Name</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                <asp:TextBox ID="txt_mother_name" runat="server" 
                                    BorderStyle="None" CssClass="style130" height="18px" ReadOnly="True" 
                                    width="300px"></asp:TextBox>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style139">
                                Category</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" class="style82">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:TextBox ID="lst_category1" runat="server" 
                                    BorderStyle="None" CssClass="style130" Height="18px" ReadOnly="True" 
                                    Width="100px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Corr. Add.</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td colspan="4" style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="txt_corr_add0" runat="server" Visible="False"></asp:Label>
                                <asp:TextBox ID="txt_corr_add" runat="server" 
                                    BorderStyle="None" CssClass="style130" ReadOnly="True" style="height:auto" 
                                    Width="100%"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                    <table cellpadding="0" cellspacing="0" class="style1" 
                        style="margin-top: 10px; padding-left: 5px;">
                        <tr>
                            <td class="style97" colspan="5" style="text-align: center">
                                <strong style="text-align: center; font-size: 9pt;">Qualification Details</strong></td>
                        </tr>
                        <tr>
                            <td class="style155" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: center;">
                                <strong>Qualification</strong></td>
                            <td class="style156" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                            </td>
                            <td class="style154" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: center;">
                                Board/University</td>
                            <td class="style157" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: center;" width="60">
                                <strong>Year</strong></td>
                            <td class="style154" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: center;" width="50">
                                %Age</td>
                        </tr>
                        <tr>
                            <td class="style139" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                High School</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                <asp:Label ID="high_board" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="60">
                                <asp:Label ID="high_year" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="50">
                                <asp:Label ID="high_per" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                Intermediate</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                <asp:Label ID="inter_board" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="60">
                                <asp:Label ID="inter_year" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="50">
                                <asp:Label ID="inter_per" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" 
                                style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                Graduation</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: left;">
                                <asp:Label ID="grad_board" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="60">
                                <asp:Label ID="grad_year" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td style="padding-top: 2px; padding-bottom: 2px; text-align: center;" 
                                width="50">
                                <asp:Label ID="grad_per" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table cellpadding="0" cellspacing="0" class="style1" style=" display:none; visibility:hidden;" 
                        style="margin-top: 10px; padding-left: 5px;">
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Deposit Mode</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="dep_mode" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                &nbsp;</td>
                            <td style="padding-top: 2px; padding-bottom: 2px" width="10">
                                &nbsp;</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Bank Name</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="bank" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                UTR/ReferNo.</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="refno" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Payment Mode</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="paymode" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Total Amount</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="amttobepaid" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Amount To Paid</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="totamount" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                &nbsp;</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Permitted By</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" 
                                valign="middle" width="10">
                                &nbsp;</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="permission" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                            <td class="style139" style="padding-top: 2px; padding-bottom: 2px">
                                Permitted Upto</td>
                            <td class="style82" style="padding-top: 2px; padding-bottom: 2px" width="10">
                                :</td>
                            <td style="padding-top: 2px; padding-bottom: 2px">
                                <asp:Label ID="upto" runat="server" style="font-size: 9pt" Text="N/A"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table cellpadding="0" cellspacing="0" class="style1" 
                        style="margin-top: 10px; padding-left: 5px;">
                        <tr>
                            <td colspan="2" style="font-size: 9pt; ">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td class="style84" 
                                            style="border-style: solid solid none solid; border-width: 1px; font-size: 9pt;">
                                            Dues Details</td>
                                    </tr>
                                    <tr>
                                        <td style="border-style: solid; border-width: 1px">
                                            <asp:GridView ID="GridView3" runat="server" style="font-size: 9pt" Width="100%">
                                                <HeaderStyle BackColor="#CCCCCC" Font-Size="9pt" ForeColor="Black" />
                                                <RowStyle Font-Size="9pt" HorizontalAlign="Center" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" class="style139">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td class="style139" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align="left" width="50%">
                                <strong>Student&#39;s Signature</strong></td>
                            <td align="right">
                                <asp:Label ID="ApprovedBy" runat="server" style="font-weight: 700"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        </asp:Panel></center>
    </div>
    </form>
    
</body>
</html>
