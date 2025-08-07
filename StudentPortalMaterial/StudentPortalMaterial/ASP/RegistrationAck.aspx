<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistrationAck.aspx.cs" Inherits="StudentPortalMaterial.ASP.RegistrationAck" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>GLA University - Student's No Dues Details</title>
    <meta http-equiv="x-ua-compatible" content="IE=8">
    <link rel="shortcut icon" type="image/x-icon" href= "../img/logo.ico"/>     
    <style type="text/css">
        @page {
    margin: 20px 20px 50px 20px;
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
            background-color: lightgray;
    border-radius: 50%;
    height: 103px;
    left: 45%;
    opacity: 0.75;
    padding-top: 30px;
    position: fixed;
    top: 45%;
    width: 103px;
    z-index: 99999;
            
        }
        
               .show:hover
        {
            opacity:1;
            
        }
        
        
        .hide
        {
            display:none;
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
        
.mytab { 

    width: 100%; 
font-family:Trebuchet MS;
    background-color: #ffffff; 

    margin: 5px 0 10px 0; 

    border: solid 1px #525252; 
    border-collapse:separate;

    /*border-collapse:collapse; */

}

.mytab > tbody > tr > th

{ 

    background: #EFEFEF repeat-x 50% top;
 padding:3px 2px;
    border: solid 1px #CCCCCC; 
	text-align:center !important;
    font-size: 10px; 

}
.edutab > tbody > tr > td

{
    padding:3px 2px; 
    border: solid 1px #CCCCCC; 
    border-width:1px 1px 1px 1px;	     
    border: solid 1px #CCCCCC;  border-collapse:separate;    
}

.mytab > tbody > tr

{
    border: solid 1px #CCCCCC;  border-collapse:separate;    

}

        .style9
        {
            text-decoration: underline;
        }
        .style10
        {
            width: 100%;
        }
        .table {
    /*width: 90%;
    */margin-bottom: 10px;
}
* {
    box-sizing: border-box;
}
th {
    text-align: center;
}

        .style11
        {
            font-weight: normal;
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
<script src="../js/DemoSec.js" type="text/javascript"></script>
</head>
<body style="font-size: 11px; font-family:Trebuchet MS; font-weight: 700">
    <form id="form2" runat="server">
    <div id="prn" class="show">
            <center>
                <asp:ImageButton ID="ImageButton1" runat="server" 
                                                            
                ImageUrl="~/assets/images/Printer-Icon.png" OnClientClick="printnow(); " 
                                                            
                ToolTip="Click Here To Print" Width="40" />
                <asp:ImageButton ID="ImageButton2" runat="server" 
                                                            
                ImageUrl="~/assets/images/cancel.png" OnClientClick="javascript:window.close(); " 
                                                            
                ToolTip="Click Here To Close" Width="35px" /></center>
        </div>
        <center>
    <div id="my" runat="server" 
                style="padding: 0px; width:680px; min-height: 1000px;">
    
       
                    <table width="100%" cellpadding="2" cellspacing="1">
                        <tr>
                            <td style="text-align: left" colspan="2">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td width="120">
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/Static/images/gla.JPG" Height="45px" 
                                    Width="120px" />
                                        </td>
                                        <td style="padding-left: 5px; font-size: 25px; font-family: 'Bookman Old Style'; font-weight: bold; text-align: center;">
                                            Registration Acknowledgement 
                                            <asp:Label ID="Label39" runat="server" Text="---"></asp:Label>
                                            </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                <hr style="color: #000000; background-color: #000000; margin: 0px; padding: 0px; height: 1px;" />
                            </td>
                        </tr>
                        <tr>
                            <td align="left" width="50%">
                                Printed By : 
                                            <asp:Label ID="PrintBy" runat="server" Text="---"></asp:Label>
                                        </td>
                            <td align="right" style="padding-right: 5px">
                               Printed On :
                                            <asp:Label ID="PrintOn" runat="server" Text="---"></asp:Label>
                                        </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left">
                                Form Submission Status :
                                <asp:Label ID="Label41" runat="server" BackColor="Red" Font-Bold="False" 
                                    ForeColor="White" Text="Not Submitted Yet"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left">
                                Registration Status :
                                <asp:Label ID="Label42" runat="server" BackColor="Red" Font-Bold="False" 
                                    ForeColor="White" Text="Not Registered Yet"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left">
                                <asp:Label ID="mycat" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="Label40" runat="server" Text="" style="display:none;"></asp:Label>
                                
                                <asp:Label ID="myfileno" runat="server" Text="" style="display:none;"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left">
                                <table class="style10">
                                    <tr>
                            <td colspan="6" align="left">
                                1.   <span class="style9">Course (<asp:Label ID="Label35" runat="server" Text="Label"></asp:Label>
                                            &nbsp;in
                                <asp:Label ID="mysem" runat="server"></asp:Label>
                                &nbsp;Semester)</span></td>
                                        <td align="center" rowspan="5" 
                                            style="border: 1px solid #DADADA; font-weight: bold; font-size: 13px" 
                                            valign="middle" width="70">
                                            <asp:Image AlternateText="Paste Your Photograph" style=" font-size:11px;" runat="server" ImageUrl="" 
                                                ID="MyPhoto" Height="70px" Width="60px" /></td>
                                    </tr>
                                    <tr>
                            <td align="left">
                                Admission No.</td>
                            <td align="center">
                               :</td>
                                        <td width="150">
                                <asp:Label ID="Label37" runat="server" Text="---"></asp:Label>
                                        </td>
                            <td align="left">
                                Admission Office</td>
                            <td align="center">
                               :</td>
                                        <td>
                                <asp:Label ID="Label36" runat="server" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left">
                                Admission Type</td>
                            <td align="center">
                                :</td>
                                        <td width="150">
                                <asp:Label ID="Label38" runat="server" Text="Label" ></asp:Label>
                                        </td>
                            <td align="left">
                                File No.</td>
                            <td align="center">
                                :</td>
                                        <td>
                                            <asp:Label ID="FileNo" runat="server" Text="---"></asp:Label>
                                            <asp:Label ID="StuID" runat="server" Text="---" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Residential Status</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="4">
                                            <asp:Label ID="resident" runat="server" 
                                                Text="Day Scholar (No Transport Service)"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" class="style9" colspan="6">
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                &nbsp;</td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td width="120">
                                            &nbsp;</td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td colspan="2" align="right" style="padding-right: 35px">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                2. <span class="style9">Student Details</span></td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td width="120">
                                            &nbsp;</td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td colspan="2" align="right" style="padding-right: 35px">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Student&#39;s Name</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td>
                                            <asp:Label ID="Name" runat="server" Text="---"></asp:Label>
                                        </td>
                                        <td width="120">
                                Date of Birth</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="2">
                                            <asp:Label ID="DOB" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Father&#39;s Name</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td>
                                            <asp:Label ID="FatherName" runat="server" Text="---"></asp:Label>
                                        </td>
                                        <td width="120">
                                Father&#39;s Occupation</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="2">
                                            <asp:Label ID="FatherOccupation" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Mother&#39;s Name</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td>
                                            <asp:Label ID="MotherName" runat="server" Text="---"></asp:Label>
                                        </td>
                                        <td width="120">
                                Mother&#39;s Occupation</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="2">
                                            <asp:Label ID="MotherOccupation" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Student&#39;s Mobile No.</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td>
                                            <asp:Label ID="StuMob" runat="server" Text="---"></asp:Label>
                                        </td>
                                        <td width="120">
                                            Father&#39;s Mobile No.</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="2">
                                            <asp:Label ID="FathMob" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Email-ID</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td>
                                            <asp:Label ID="StuEmail" runat="server" Text="---"></asp:Label>
                                        </td>
                                        <td width="120">
                                            Gender</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="2">
                                            <asp:Label ID="StuGender" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Corr. Address</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="5">
                                            <asp:Label ID="CorrAddress" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                            <td align="left" width="120">
                                Permanent Address</td>
                                        <td align="center" width="10">
                                            :</td>
                                        <td colspan="5">
                                            <asp:Label ID="Address" runat="server" Text="---"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100">
                                            &nbsp;</td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td align="center" width="10">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                            3. <span class="style9">Fee Dues Status</span></td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                    <asp:GridView ID="GridView2" Width="100%" 
                                    runat="server" AutoGenerateColumns="False" CellPadding="2">
                                <Columns>
                                    <asp:BoundField DataField="SNO" HeaderText="S.No.">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Type" HeaderText="Type">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Mode" HeaderText="Mode">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Required" HeaderText="Required">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Deposit" HeaderText="Deposited">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Scholarship" HeaderText="Scholarship">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Balance" HeaderText="Balance">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Status" HeaderText="Status">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="75px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="75px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="By" HeaderText="Permitted Amt.">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="190px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="190px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Till" HeaderText="Upto">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                    </asp:BoundField>
                                </Columns>
                                        <HeaderStyle BackColor="#D7DBDE" Font-Bold="True" />
                                        <RowStyle Font-Size="10px" />
                                </asp:GridView>
                                        </td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                            &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                            4.<span class="style9"> <span class="style9"Document Dues Status</span></span>
                                            Document Dues Status</span></td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                    <asp:GridView ID="GridView1" Width="100%" 
                                    runat="server" AutoGenerateColumns="False" CellPadding="2">
                                <Columns>
                                    <asp:BoundField DataField="SNO" HeaderText="S.No.">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DOCTYPE" HeaderText="DOCTYPE">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DOCNAME" HeaderText="Type">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="UPLOADON" HeaderText="Upl. On">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="APPON" HeaderText="App. On">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="PHY" HeaderText="Physical">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Status" HeaderText="Status">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="95px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="95px" />
                                                            </asp:BoundField>
                                </Columns>
                                        <HeaderStyle BackColor="#D5DCE2" Font-Bold="True" Font-Size="11px" />
                                        <RowStyle Font-Size="10px" />
                                </asp:GridView>
                                    <asp:GridView ID="GridView3" Width="100%" 
                                    runat="server" AutoGenerateColumns="False" CellPadding="2" 
                                        Caption="&lt;u&gt;&lt;b style=&quot;line-height:25px&quot;&gt;Semester / Year Wise Marksheets of Graduation&lt;/b&gt;&lt;/u&gt;">
                                <Columns>
                                    <asp:BoundField DataField="SNO" HeaderText="S.No.">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DOCTYPE" HeaderText="DOCTYPE">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DOCNAME" HeaderText="Type">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="UPLOADON" HeaderText="Upl. On">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="APPON" HeaderText="App. On">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="PHY" HeaderText="Physical">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Status" HeaderText="Status">
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="95px" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="95px" />
                                                            </asp:BoundField>
                                </Columns>
                                        <HeaderStyle BackColor="#D5DCE2" Font-Bold="True" Font-Size="11px" />
                                        <RowStyle Font-Size="10px" />
                                </asp:GridView>
                                        </td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                * Note:  <span class="style11">if you have any financial dues or document dues, 
                                then you are advised to clear them before/till the permission date .</span></td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="text-align: left; padding-left: 20px;">
                                Student&#39;s Signature</td>
                            <td style="text-align: right; padding-right: 20px;" align="right">
                                Parent/Guardian&#39;s Signature</td>
                        </tr>
                        <tr>
                            <td style="text-align: left" colspan="2">
                                &nbsp;</td>
                        </tr>
                        </table>
        
    
    </div></center>
    </form>
</body>
</html>
