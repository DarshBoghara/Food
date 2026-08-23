using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;

public partial class Cart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Session["UserID"] == null) { Response.Redirect("Login.aspx"); return; }
        if (!IsPostBack)
        {
            if (Session["Cart"] != null)
            {
                DataTable dt = (DataTable)Session["Cart"];
                grdCart.DataSource = dt;
                grdCart.DataBind();
            }
        }
    }

    protected void btnCheckout_Click(object sender, EventArgs e)
    {
        if (Session["Cart"] != null)
        {
            try
            {
                DataTable dt = (DataTable)Session["Cart"];
                double grandTotal = 0;
                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToDouble(row["Total"]);
                }

                string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;
                OleDbConnection cn = new OleDbConnection(str);
                cn.Open();

                // Insert into Orders
                string queryOrder = "insert into Orders([UserID], [OrderDate], [TotalAmount], [Status]) values(@u, @d, @t, 'Pending')";
                OleDbCommand cmdOrder = new OleDbCommand(queryOrder, cn);
                cmdOrder.Parameters.AddWithValue("@u", Convert.ToInt32(Session["UserID"]));
                cmdOrder.Parameters.AddWithValue("@d", DateTime.Now);
                cmdOrder.Parameters.AddWithValue("@t", Convert.ToDecimal(grandTotal));
                cmdOrder.ExecuteNonQuery();

                // Get last OrderID (simplified logic for MS Access)
                OleDbCommand cmdId = new OleDbCommand("SELECT @@IDENTITY", cn);
                int orderId = Convert.ToInt32(cmdId.ExecuteScalar());

                // Insert OrderDetails
                foreach (DataRow row in dt.Rows)
                {
                    string qDetail = "insert into OrderDetails([OrderID], [FoodID], [Quantity], [Price]) values(@o, @f, @q, @p)";
                    OleDbCommand cmdDetail = new OleDbCommand(qDetail, cn);
                    cmdDetail.Parameters.AddWithValue("@o", orderId);
                    cmdDetail.Parameters.AddWithValue("@f", Convert.ToInt32(row["FoodID"]));
                    cmdDetail.Parameters.AddWithValue("@q", Convert.ToInt32(row["Quantity"]));
                    cmdDetail.Parameters.AddWithValue("@p", Convert.ToDecimal(row["Price"]));
                    cmdDetail.ExecuteNonQuery();
                }

                cn.Close();
                Session["Cart"] = null;
                lblMessage.Text = "Order Placed Successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                grdCart.DataSource = null;
                grdCart.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Checkout Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
