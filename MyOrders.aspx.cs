using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class MyOrders : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Session["UserID"] == null) { Response.Redirect("Login.aspx"); return; }
        if (!IsPostBack)
        {
            string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
            OleDbConnection cn = new OleDbConnection(str);
            OleDbCommand cmd = new OleDbCommand("select * from Orders where UserID=@u", cn);
            cmd.Parameters.AddWithValue("@u", Convert.ToInt32(Session["UserID"]));
            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            grdOrders.DataSource = dt;
            grdOrders.DataBind();
        }
    }
}
