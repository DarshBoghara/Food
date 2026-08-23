using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) {}
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
        OleDbConnection cn = new OleDbConnection(str);
        string query = "select * from Users where [Email]=@e and [Password]=@p";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@e", txtEmail.Text);
        cmd.Parameters.AddWithValue("@p", txtPassword.Text);
        
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        
        if (dt.Rows.Count > 0)
        {
            Session["UserID"] = dt.Rows[0]["UserID"].ToString();
            Session["UserName"] = dt.Rows[0]["Name"].ToString();
            Response.Redirect("Home.aspx");
        }
        else
        {
            lblMessage.Text = "Invalid Email or Password!";
        }
    }
}
