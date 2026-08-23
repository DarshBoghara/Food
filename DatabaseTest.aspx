<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DatabaseTest.aspx.cs" Inherits="DatabaseTest" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Database Test</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial, sans-serif; padding: 50px;">
            <h2>Database Connection Test</h2>
            <asp:Button ID="btnTest" runat="server" Text="Test Database Connection" OnClick="btnTest_Click" style="padding: 10px; background-color: #007bff; color: white; border: none; cursor: pointer; border-radius: 5px;" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" Font-Bold="true"></asp:Label>
        </div>
    </form>
</body>
</html>
