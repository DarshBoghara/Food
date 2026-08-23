<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="Admin_AdminLogin" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Admin Login</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
        }
        .admin-login-box {
            background: #fff;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.2);
            width: 350px;
            border-top: 5px solid #333;
        }
        .admin-login-box h2 {
            margin-top: 0;
            text-align: center;
            color: #333;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #555;
        }
        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
        }
        .btn-admin {
            width: 100%;
            padding: 12px;
            background-color: #333;
            color: white;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
        }
        .btn-admin:hover {
            background-color: #555;
        }
        .text-center {
            text-align: center;
        }
        .error {
            color: red;
            font-weight: bold;
            display: block;
            margin-bottom: 15px;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="admin-login-box">
            <h2>Admin Portal</h2>
            <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
            
            <div class="form-group">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Admin Username"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Password"></asp:TextBox>
            </div>
            
            <asp:Button ID="btnLogin" runat="server" Text="Secure Login" OnClick="btnLogin_Click" CssClass="btn-admin" />
            
            <div class="text-center" style="margin-top: 15px;">
                <a href="../Default.aspx" style="color: #666; text-decoration: none; font-size: 14px;">&larr; Back to Main Site</a>
            </div>
        </div>
    </form>
</body>
</html>
