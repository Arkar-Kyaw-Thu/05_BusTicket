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
    public partial class bookingFormDetail : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            int uid = 0, cid = 0, tid = 0;
            String busname = "", timetoleave = "", date = "", seat = "";
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BookingTable where Uid='" + uid + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                cid = Convert.ToInt32(rdr["Cid"]);
                uid = Convert.ToInt32(rdr["Uid"]);
                tid = Convert.ToInt32(rdr["Tid"]);
                busname = rdr["BusName"].ToString();
                timetoleave = rdr["TimeToLeave"].ToString();
                date = rdr["Date"].ToString();
                seat = rdr["Seat"].ToString();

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
                startLbl.Text = trdr["TripStart"].ToString();
                endLbl.Text = trdr["TripEnd"].ToString();
                priceLbl.Text = trdr["Price"].ToString();
            }
            conn.Close();
        }

        protected void Later_Click(object sender, EventArgs e)
        {
            Response.Redirect("bookingForm.aspx");
        }

    }
}