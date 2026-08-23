<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/AdminMaster.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Admin_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Welcome Admin</h2>
    
    <div style="display: flex; gap: 20px; margin-top: 30px;">
        <div class="card" style="background-color: #f1f1f1; border-top: 5px solid #8b0000;">
            <h3>Total Categories</h3>
            <h1 style="color: #8b0000;">
                <asp:Label ID="lblCategories" runat="server" Text="0"></asp:Label>
            </h1>
        </div>
        
        <div class="card" style="background-color: #f1f1f1; border-top: 5px solid #ffa500;">
            <h3>Total Food Items</h3>
            <h1 style="color: #ffa500;">
                <asp:Label ID="lblFood" runat="server" Text="0"></asp:Label>
            </h1>
        </div>
        
        <div class="card" style="background-color: #f1f1f1; border-top: 5px solid #333;">
            <h3>Total Orders</h3>
            <h1 style="color: #333;">
                <asp:Label ID="lblOrders" runat="server" Text="0"></asp:Label>
            </h1>
        </div>
    </div>
</asp:Content>
