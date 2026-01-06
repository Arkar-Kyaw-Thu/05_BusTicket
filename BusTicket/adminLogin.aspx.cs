using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace BusTicket
{
    public partial class adminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void loginBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from AdminTable  where Name='" + phnoTxt.Text + "' and Password='" + passwordTxt.Text + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                
                phnoTxt.Text = "";
                passwordTxt.Text = "";
                Response.Write("<script>alert('Login Successfully')</script>");
                Response.Redirect("adminDashboard.aspx");

            }
        }
    }
}