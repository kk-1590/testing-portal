<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InvalidAccess.aspx.cs" Inherits="WebApplication2.Appointment.InvalidAccess" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script>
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
        
        </script>
        <link rel="shortcut icon" href="../assets/images/logo.ico" type="image/x-icon" >
</head>
<body>
    <form id="form1" runat="server">
    <center><div>
    <center><img src="../img/Invalid.PNG" /><asp:Label ID="Label1" style="display:none;" runat="server" 
            Text="Label"></asp:Label>
&nbsp;</div></center>
<script type="text/javascript">
    function OnClose() {


        if (window.opener != null && !window.opener.closed) {
            window.opener.HideModalDiv();
        }
        this.close();
    }

    window.onunload = OnClose;


        </script>
    </form>
</body>
</html>

