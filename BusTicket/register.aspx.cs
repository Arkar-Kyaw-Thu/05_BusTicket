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
    public partial class register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void registerBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from UserTable  where Phno='" + phnoTxt.Text + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                Response.Write("<script>alert('This phone number is already register!')</script>");
            }
            else
            {
                rdr.Close();
                SqlCommand insertCmd = new SqlCommand("insert into UserTable (Name,Phno,Address,Password) values(@n1,@n2,@n3,@n4);", conn);
                insertCmd.Parameters.AddWithValue("@n1", nameTxt.Text);
                insertCmd.Parameters.AddWithValue("@n2", phnoTxt.Text);
                insertCmd.Parameters.AddWithValue("@n3", addressTxt.Text);
                insertCmd.Parameters.AddWithValue("@n4", passwordTxt.Text);
                insertCmd.ExecuteNonQuery();
                conn.Close();
                Response.Write("<script>alert('Register Successfully!')</script>");
            }
        }
    }
}