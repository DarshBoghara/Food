<%@ Page Title="Category Management" Language="C#" MasterPageFile="~/Admin/AdminMaster.master" AutoEventWireup="true" CodeFile="Category.aspx.cs" Inherits="Admin_Category" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Label ID="lblMessage" runat="server" Font-Bold="true"></asp:Label>
    
    <div class="admin-card">
        <h3>Add New Category</h3>
        <div class="form-row">
            <label>Category Name</label>
            <asp:TextBox ID="txtCategory" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvCat" runat="server" ControlToValidate="txtCategory" ErrorMessage="Required!" ForeColor="Red" ValidationGroup="add" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Insert Category" CssClass="admin-btn" OnClick="btnAdd_Click" ValidationGroup="add" />
    </div>
    
    <div class="admin-card">
        <h3>Current Categories</h3>
        <asp:GridView ID="grdCategory" runat="server" AutoGenerateColumns="False" CssClass="admin-grid" GridLines="None" DataKeyNames="CategoryID" OnRowCancelingEdit="grdCategory_RowCancelingEdit" OnRowDeleting="grdCategory_RowDeleting" OnRowEditing="grdCategory_RowEditing" OnRowUpdating="grdCategory_RowUpdating">
            <Columns>
                <asp:BoundField DataField="CategoryID" HeaderText="ID" ReadOnly="True" />
                <asp:TemplateField HeaderText="Category Name">
                    <ItemTemplate>
                        <asp:Label ID="lblCatName" runat="server" Text='<%# Eval("CategoryName") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditCat" runat="server" Text='<%# Eval("CategoryName") %>'></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ControlStyle-CssClass="admin-btn" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
