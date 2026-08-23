using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Web.UI.WebControls;

public partial class Admin_Category : System.Web.UI.Page
{
    string str = ConfigurationManager.ConnectionStrings["FoodDB"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminUser"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
        }

        if (!IsPostBack)
        {
            fillGrid();
        }
    }

    void fillGrid()
    {
        OleDbConnection cn = new OleDbConnection(str);
        string query = "select * from Category";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        grdCategory.DataSource = ds;
        grdCategory.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        OleDbConnection cn = new OleDbConnection(str);
        string query = "insert into Category([CategoryName]) values(@name)";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@name", txtCategory.Text);
        
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        
        lblMessage.Text = "Category Added Successfully!";
        txtCategory.Text = "";
        fillGrid();
    }

    protected void grdCategory_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdCategory.EditIndex = e.NewEditIndex;
        fillGrid();
    }

    protected void grdCategory_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdCategory.EditIndex = -1;
        fillGrid();
    }

    protected void grdCategory_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(grdCategory.DataKeys[e.RowIndex].Value);
        TextBox txt = (TextBox)grdCategory.Rows[e.RowIndex].FindControl("txtEditCat");
        
        OleDbConnection cn = new OleDbConnection(str);
        string query = "update Category set [CategoryName]=@name where [CategoryID]=@id";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@name", txt.Text);
        cmd.Parameters.AddWithValue("@id", id);
        
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        
        grdCategory.EditIndex = -1;
        fillGrid();
        lblMessage.Text = "Category Updated!";
    }

    protected void grdCategory_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(grdCategory.DataKeys[e.RowIndex].Value);
        
        OleDbConnection cn = new OleDbConnection(str);
        string query = "delete from Category where CategoryID=@id";
        OleDbCommand cmd = new OleDbCommand(query, cn);
        cmd.Parameters.AddWithValue("@id", id);
        
        cn.Open();
        cmd.ExecuteNonQuery();
        cn.Close();
        
        fillGrid();
        lblMessage.Text = "Category Deleted!";
    }
}
