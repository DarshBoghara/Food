using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class Admin_AdminLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
        OleDbConnection cn = new OleDbConnection(str);
        
        string query = "SELECT * FROM Admin WHERE [Username]=@user AND [Password]=@pass";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());
        
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        
        if (dt.Rows.Count > 0)
        {
            Session["AdminUser"] = dt.Rows[0]["Username"].ToString();
            Response.Redirect("Dashboard.aspx");
        }
        else
        {
            lblMessage.Text = "Invalid Username or Password!";
        }
    }
}
