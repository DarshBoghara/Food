using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class FoodDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Request.QueryString["id"] != null)
        {
            string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
            OleDbConnection cn = new OleDbConnection(str);
            OleDbCommand cmd = new OleDbCommand("select * from Food where FoodID=@id", cn);
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Request.QueryString["id"]));
            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                lblName.Text = dt.Rows[0]["FoodName"].ToString();
                lblPrice.Text = dt.Rows[0]["Price"].ToString();
                lblDesc.Text = dt.Rows[0]["Description"].ToString();
                imgFood.ImageUrl = "~/Images/" + dt.Rows[0]["FoodImage"].ToString();
            }
        }
    }

    protected void btnAddCart_Click(object sender, EventArgs e)
    {
        if(Session["UserID"] == null) { Response.Redirect("Login.aspx"); return; }
        
        DataTable dtCart;
        if(Session["Cart"] == null)
        {
            dtCart = new DataTable();
            dtCart.Columns.Add("FoodID");
            dtCart.Columns.Add("FoodName");
            dtCart.Columns.Add("Price");
            dtCart.Columns.Add("Quantity");
            dtCart.Columns.Add("Total");
        }
        else
        {
            dtCart = (DataTable)Session["Cart"];
        }

        DataRow dr = dtCart.NewRow();
        dr["FoodID"] = Request.QueryString["id"];
        dr["FoodName"] = lblName.Text;
        dr["Price"] = lblPrice.Text;
        dr["Quantity"] = 1;
        dr["Total"] = Convert.ToDouble(lblPrice.Text) * 1;
        dtCart.Rows.Add(dr);

        Session["Cart"] = dtCart;
        lblMessage.Text = "Added to Cart successfully!";
    }
}
