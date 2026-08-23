using System;
using System.Configuration;
using System.Data.OleDb;

public partial class Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) {}
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
        OleDbConnection cn = new OleDbConnection(str);
        string query = "insert into Users([Name], [Email], [Password], [Phone], [Address]) values(@n, @e, @p, @ph, @a)";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@n", txtName.Text);
        cmd.Parameters.AddWithValue("@e", txtEmail.Text);
        cmd.Parameters.AddWithValue("@p", txtPassword.Text);
        cmd.Parameters.AddWithValue("@ph", txtPhone.Text);
        cmd.Parameters.AddWithValue("@a", txtAddress.Text);
        
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        
        lblMessage.Text = "Registration Successful! Please login.";
    }
}
