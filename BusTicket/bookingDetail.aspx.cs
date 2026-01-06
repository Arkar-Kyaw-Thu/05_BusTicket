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
    public partial class bookingDetail : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["uid"]), cid = 0, tid = 0;
            String busname="",timetoleave="",date="",seat="";
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BookingTable where Uid='"+uid+"';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read()){
                cid = Convert.ToInt32(rdr["Cid"]);
                uid = Convert.ToInt32(rdr["Uid"]);
                tid=Convert.ToInt32(rdr["Tid"]);
                busname=rdr["BusName"].ToString();
                timetoleave=rdr["TimeToLeave"].ToString();
                DateTime parsedDate;
                if (DateTime.TryParse(rdr["Date"].ToString(), out parsedDate))
                {
                    date = parsedDate.ToString("yyyy-MM-dd");
                }
                seat=rdr["Seat"].ToString();
                
            }
            cidTxt.Text = cid.ToString();
            busnameLbl.Text = busname;
            timelbl.Text = timetoleave;
            dateLbl.Text = date;
            seatLbl.Text = seat;
            conn.Close();

            conn.Open();
            SqlCommand ccmd = new SqlCommand("select * from CustomerTable where Cid='" + cid + "';", conn);
            SqlDataReader crdr = ccmd.ExecuteReader();
            if (crdr.Read())
            {
                nameLbl.Text = crdr["Name"].ToString();
                genderLbl.Text = crdr["Gender"].ToString();
                ageLbl.Text = crdr["Age"].ToString();
                phnoLbl.Text = crdr["Phno"].ToString();
                nrcLbl.Text = crdr["NRC"].ToString();
            }
            conn.Close();

            conn.Open();
            SqlCommand tcmd = new SqlCommand("select * from TimeTable where Tid='" + tid + "';", conn);
            SqlDataReader trdr = tcmd.ExecuteReader();
            if (trdr.Read())
            {
                startLbl.Text=trdr["TripStart"].ToString();
                endLbl.Text = trdr["TripEnd"].ToString();
                priceLbl.Text = trdr["Price"].ToString();
                pTxt.Text = trdr["Price"].ToString();
            }
            conn.Close();
        }

        protected void Later_Click(object sender, EventArgs e)
        {
            Response.Redirect("home.aspx");
        }

        protected void Payment_Click(object sender, EventArgs e)
        {
            paymentForm.Visible = true;
            
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            paymentPanel.Visible = true;
            titleLbl.Text = "KBZPay";
        }

        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            paymentPanel.Visible = true;
            titleLbl.Text = "WaveMoney";
        }

        protected void xBtn_Click(object sender, EventArgs e)
        {
            paymentForm.Visible = false;
            paymentPanel.Visible = false;
        }

        protected void payBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("Update BookingTable set Status='Paid  ' where Cid='"+Convert.ToInt32(cidTxt.Text)+"'", conn);
            cmd2.ExecuteNonQuery();
            conn.Close();

            paymentForm.Visible = false;
            sPanel.Visible = true;
        }

        protected void okBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("home.aspx");
        }
    }
}