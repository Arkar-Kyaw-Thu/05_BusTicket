using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BusTicket
{
    public partial class routeInfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                
                int bid = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "Edit")
                {
                    editPanel.Visible=true;
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select * from TimeTable  where Tid='" + bid +"';", conn);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {

                        eidTxt.Text = bid.ToString();
                        etripTxt.Text = rdr["Trip"].ToString();
                        estartTxt.Text = rdr["TripStart"].ToString();
                        eendTxt.Text = rdr["TripEnd"].ToString();
                        epriceTxt.Text=rdr["Price"].ToString();
                    }
                }
            }
        }

        protected void addButton_Click(object sender, EventArgs e)
        {
            addPanel.Visible = true;
        }

        protected void aCancelBtn_Click(object sender, EventArgs e)
        {
            addPanel.Visible = false;
        }

        protected void addBusBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into TimeTable(Trip,TripStart,TripEnd,Price) values('" + atripTxt.Text + "','" + astartTxt.Text + "','" + aendTxt.Text + "','" + Convert.ToInt32(apriceTxt.Text) + "');", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            addPanel.Visible = false;
        }

        protected void cancelBtn_Click(object sender, EventArgs e)
        {
            editPanel.Visible = false;
            eidTxt.Text = "";
            etripTxt.Text = "";
            estartTxt.Text = "";
            eendTxt.Text = "";
            epriceTxt.Text = "";
        }

        protected void editBusBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            int tid = Convert.ToInt32(eidTxt.Text);
            SqlCommand cmd = new SqlCommand("update TimeTable set Trip='" + etripTxt.Text + "',TripStart='" + estartTxt.Text + "',TripEnd='" + eendTxt.Text + "',Price='" + Convert.ToInt32(epriceTxt.Text) + "' where TId='" + tid + "';", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            editPanel.Visible = false;

        }

        protected void deleteBusBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            int tid = Convert.ToInt32(eidTxt.Text);
            SqlCommand cmd = new SqlCommand("delete from TimeTable where TId='" + tid + "';", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            editPanel.Visible = false;
        }
        void show() 
        {
            GridView1.DataSourceID = "";
            SqlDataSource1.SelectCommand = "SELECT * FROM [TimeTable]";
            GridView1.DataSourceID = "SqlDataSource1";
            GridView1.DataBind();
        }
  
    }
}