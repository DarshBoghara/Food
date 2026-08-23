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
                string queryOrder = "insert into Orders([UserID], [OrderDate], [TotalAmount], [Status]) values(?, ?, ?, 'Pending')";
                OleDbCommand cmdOrder = new OleDbCommand(queryOrder, cn);
                cmdOrder.Parameters.Add("@u", OleDbType.Integer).Value = Convert.ToInt32(Session["UserID"]);
                cmdOrder.Parameters.Add("@d", OleDbType.Date).Value = DateTime.Now;
                cmdOrder.Parameters.Add("@t", OleDbType.Currency).Value = Convert.ToDecimal(grandTotal);
                cmdOrder.ExecuteNonQuery();

                // Get last OrderID (simplified logic for MS Access)
                OleDbCommand cmdId = new OleDbCommand("SELECT @@IDENTITY", cn);
                int orderId = Convert.ToInt32(cmdId.ExecuteScalar());

                // Insert OrderDetails
                foreach (DataRow row in dt.Rows)
                {
                    string qDetail = "insert into OrderDetails([OrderID], [FoodID], [Quantity], [Price]) values(?, ?, ?, ?)";
                    OleDbCommand cmdDetail = new OleDbCommand(qDetail, cn);
                    cmdDetail.Parameters.Add("@o", OleDbType.Integer).Value = orderId;
                    cmdDetail.Parameters.Add("@f", OleDbType.Integer).Value = Convert.ToInt32(row["FoodID"]);
                    cmdDetail.Parameters.Add("@q", OleDbType.Integer).Value = Convert.ToInt32(row["Quantity"]);
                    cmdDetail.Parameters.Add("@p", OleDbType.Currency).Value = Convert.ToDecimal(row["Price"]);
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

    protected void grdCart_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        if (Session["Cart"] != null)
        {
            DataTable dt = (DataTable)Session["Cart"];
            dt.Rows.RemoveAt(e.RowIndex);
            Session["Cart"] = dt;
            grdCart.DataSource = dt;
            grdCart.DataBind();
        }
    }
}
