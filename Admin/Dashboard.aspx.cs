using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class Admin_Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminUser"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
        }

        if (!IsPostBack)
        {
            LoadStats();
        }
    }

    private void LoadStats()
    {
        string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
        using (OleDbConnection cn = new OleDbConnection(str))
        {
            try
            {
                cn.Open();
                
                // Categories
                OleDbCommand cmdCat = new OleDbCommand("SELECT COUNT(*) FROM Category", cn);
                lblCategories.Text = cmdCat.ExecuteScalar().ToString();
                
                // Food
                OleDbCommand cmdFood = new OleDbCommand("SELECT COUNT(*) FROM Food", cn);
                lblFood.Text = cmdFood.ExecuteScalar().ToString();
                
                // Orders
                OleDbCommand cmdOrder = new OleDbCommand("SELECT COUNT(*) FROM Orders", cn);
                lblOrders.Text = cmdOrder.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                // In a real app we'd log this, but this is a simple college project
            }
        }
    }
}
