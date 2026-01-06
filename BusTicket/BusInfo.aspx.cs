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
    public partial class BusInfo : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                
                int bid = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "Edit")
                {
                    editPanel.Visible=true;
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select * from BusTable  where Bid='" + bid +"';", conn);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {

                        eidTxt.Text = bid.ToString();
                        enameTxt.Text = rdr["BusName"].ToString();
                        elcienceTxt.Text = rdr["LicenceNo"].ToString();
                        etripTxt.Text = rdr["Trip"].ToString();
                        etimeTxt.Text=rdr["TimeToLeave"].ToString();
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
            SqlCommand cmd = new SqlCommand("insert into BusTable(BusName,LicenceNo,Trip,TimeToLeave) values('" + anameTxt.Text + "','" + alcienceTxt.Text + "','" + atripTxt.Text + "','" + atimeTxt.Text + "');", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            addPanel.Visible = false;
        }

        protected void cancelBtn_Click(object sender, EventArgs e)
        {
            editPanel.Visible = false;
            eidTxt.Text = "";
            eidTxt.Text = "";
            enameTxt.Text = "";
            elcienceTxt.Text = "";
            etripTxt.Text = "";
        }

        protected void editBusBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            int bid = Convert.ToInt32(eidTxt.Text);
            SqlCommand cmd = new SqlCommand("update BusTable set BusName='" + enameTxt.Text + "',LicenceNo='" + elcienceTxt.Text + "',Trip='" + etripTxt.Text + "',TimeToLeave='" + etimeTxt.Text + "' where Bid='" + bid + "';", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            editPanel.Visible = false;

        }

        protected void deleteBusBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            int bid = Convert.ToInt32(eidTxt.Text);
            SqlCommand cmd = new SqlCommand("delete from BusTable where Bid='" + bid + "';", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            show();
            editPanel.Visible = false;
        }
        void show() 
        {
            GridView1.DataSourceID = "";
            SqlDataSource1.SelectCommand = "SELECT * FROM [BusTable]";
            GridView1.DataSourceID = "SqlDataSource1";
            GridView1.DataBind();
        }
    }
}