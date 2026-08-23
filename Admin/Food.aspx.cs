using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI.WebControls;
using System.IO;

public partial class Admin_Food : System.Web.UI.Page
{
    string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminUser"] == null) Response.Redirect("AdminLogin.aspx");
        if (!IsPostBack) { BindCategories(); fillGrid(); }
    }

    void BindCategories()
    {
        OleDbConnection cn = new OleDbConnection(str);
        OleDbCommand cmd = new OleDbCommand("select * from Category", cn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        ddlCategory.DataSource = dt;
        ddlCategory.DataTextField = "CategoryName";
        ddlCategory.DataValueField = "CategoryID";
        ddlCategory.DataBind();
    }

    void fillGrid()
    {
        OleDbConnection cn = new OleDbConnection(str);
        OleDbCommand cmd = new OleDbCommand("select * from Food", cn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        grdFood.DataSource = ds;
        grdFood.DataBind();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string filename = "";
        if (fuFoodImage.HasFile)
        {
            filename = fuFoodImage.FileName;
            string path = Server.MapPath("~/Images/" + filename);
            fuFoodImage.SaveAs(path);
        }

        OleDbConnection cn = new OleDbConnection(str);
        string query = "insert into Food([FoodName], [CategoryID], [Price], [Description], [FoodImage]) values(@name, @cat, @price, @desc, @img)";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@name", txtFoodName.Text);
        cmd.Parameters.AddWithValue("@cat", Convert.ToInt32(ddlCategory.SelectedValue));
        cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
        cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
        cmd.Parameters.AddWithValue("@img", filename);
        
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        
        lblMessage.Text = "Food Added Successfully!";
        fillGrid();
    }

    protected void grdFood_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(grdFood.DataKeys[e.RowIndex].Value);
        OleDbConnection cn = new OleDbConnection(str);
        OleDbCommand cmd = new OleDbCommand("delete from Food where FoodID=@id", cn);
        cmd.Parameters.AddWithValue("@id", id);
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        fillGrid();
    }
}
