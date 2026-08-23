using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class DatabaseTest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnTest_Click(object sender, EventArgs e)
    {
        try
        {
            string cs = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
            using (OleDbConnection con = new OleDbConnection(cs))
            {
                con.Open();
                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM Food", con))
                {
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Database Connected Successfully!<br/>Food Items: " + count;
                }
            }
        }
        catch (Exception ex)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = "Connection Failed!<br/>Error Details: " + ex.Message;
        }
    }
}
