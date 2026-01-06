using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Data.SqlClient;
using System.Configuration;

namespace BusTicket
{
    public partial class booking : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        int tid;
        String BusName,TimeToLeave,date;


        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void startDrl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (startDrl.SelectedItem.Text != "Choose")
            {
                endDrl.Enabled = true;
                busRdo.Enabled = false;
                timeRdo.Enabled = false;
                endDrl.Items.Clear();
                priceLable.Text = "";
                busRdo.Items.Clear();
                timeRdo.Items.Clear();
                seat_restart();
                tid = 0;
                BusName="";
                TimeToLeave = "";
                date = "";
                conn.Open();
                endDrl.Items.Add("Choose");
                SqlCommand cmd = new SqlCommand("select * from TimeTable  where TripStart='" + startDrl.SelectedItem.Text + "';", conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    endDrl.Items.Add(rdr["TripEnd"].ToString());
                }
                conn.Close();
            }
        }

        protected void endDrl_SelectedIndexChanged(object sender, EventArgs e)
        {
            busRdo.Enabled = true;
            conn.Open();
            if (endDrl.SelectedItem.Text != "Choose")
            {
                SqlCommand cmd = new SqlCommand("select * from TimeTable  where TripStart='" + startDrl.SelectedItem.Text + "' and TripEnd='" + endDrl.SelectedItem.Text + "';", conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    priceLable.Text = rdr["Price"].ToString();
                    String trip = rdr["Trip"].ToString();
                    conn.Close();

                    busRdo.Items.Clear();
                    timeRdo.Items.Clear();
                    conn.Open();
                    SqlCommand cmd1 = new SqlCommand("select distinct BusName from BusTable  where Trip='" + trip + "';", conn);
                    SqlDataReader rdr1 = cmd1.ExecuteReader();
                    while (rdr1.Read())
                    {
                        busRdo.Items.Add(rdr1["BusName"].ToString());
                    }
                }
                conn.Close();
            }
            else
            {
                busRdo.Items.Clear();
                timeRdo.Items.Clear();
            }
        }

        protected void busRdo_SelectedIndexChanged(object sender, EventArgs e)
        {
            timeRdo.Enabled = true;
            String trip="";
            conn.Open();
            SqlCommand cmd1 = new SqlCommand("select * from TimeTable  where TripStart='" + startDrl.SelectedItem.Text + "' and TripEnd='" + endDrl.SelectedItem.Text + "';", conn);
            SqlDataReader rdr1 = cmd1.ExecuteReader();
            if (rdr1.Read())
            {
                trip = rdr1["Trip"].ToString();
            }
            conn.Close();
            timeRdo.Items.Clear();
            seat_restart();
            conn.Open();
            SqlCommand cmd = new SqlCommand("select distinct TimeToLeave from BusTable  where BusName='" + busRdo.SelectedItem.Text + "' and Trip='"+trip+"';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                timeRdo.Items.Add(rdr["TimeToLeave"].ToString());
            }
            conn.Close();
        }

        protected void timeRdo_SelectedIndexChanged(object sender, EventArgs e)
        {
            check_seat();
        }

        protected void dateTxt_TextChanged(object sender, EventArgs e)
        {
            String  currentDay = DateTime.Now.ToString("dd");
            String currentMonth = DateTime.Now.ToString("MM");
            String currentYear = DateTime.Now.ToString("yyyy");

            DateTime parsedDate;
            string sDay = string.Empty;
            string sMonth = string.Empty;
            string sYear = string.Empty;

            if (DateTime.TryParse(dateTxt.Text, out parsedDate))
            {
                sDay = parsedDate.ToString("dd");
                sMonth = parsedDate.ToString("MM");
                sYear = parsedDate.ToString("yyyy");
            }

            if(Convert.ToInt32(currentYear)==Convert.ToInt32(sYear))
            {
                if(Convert.ToInt32(currentMonth)==Convert.ToInt32(sMonth))
                {
                    if (Convert.ToInt32(currentDay) + 2 <= Convert.ToInt32(sDay))
                    {
                        notiLable.Text = "";
                        check_seat();
                    }
                    else {
                        notiLable.Text = "နှစ်ရက်ကြိုပီး bookingလုပ်ပါ";
                    }
                }
            }
        }

        void check_seat()
        {
            conn.Open();
            SqlCommand cmd1 = new SqlCommand("select * from TimeTable  where TripStart='" + startDrl.SelectedItem.Text + "' and TripEnd='" + endDrl.SelectedItem.Text + "';", conn);
            SqlDataReader rdr1 = cmd1.ExecuteReader();
            if (rdr1.Read())
            {
                tid = Convert.ToInt32(rdr1["tid"]);
            }
            conn.Close();
            BusName = busRdo.SelectedItem.Text;
            TimeToLeave = timeRdo.SelectedItem.Text;
            date = dateTxt.Text;
            if (tid !=0 && BusName !="" && TimeToLeave !="" && date !="")
            {
                seat_restart();
                conn.Open();
                SqlCommand cmd = new SqlCommand("select Seat from BookingTable where Tid='" + tid + "' and BusName='" + BusName + "' and TimeToLeave='" + TimeToLeave + "' and Date='" + date + "' and Status!='Cancel';", conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    if (rdr["Seat"].ToString() == A1.Text)
                    {
                        A1.Enabled = false;
                        A1.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A2.Text)
                    {
                        A2.Enabled = false;
                        A2.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A3.Text)
                    {
                        A3.Enabled = false;
                        A3.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A4.Text)
                    {
                        A4.Enabled = false;
                        A4.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A5.Text)
                    {
                        A5.Enabled = false;
                        A5.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A6.Text)
                    {
                        A6.Enabled = false;
                        A6.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A7.Text)
                    {
                        A7.Enabled = false;
                        A7.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A8.Text)
                    {
                        A8.Enabled = false;
                        A8.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A9.Text)
                    {
                        A9.Enabled = false;
                        A9.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A10.Text)
                    {
                        A10.Enabled = false;
                        A10.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A11.Text)
                    {
                        A11.Enabled = false;
                        A11.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A12.Text)
                    {
                        A12.Enabled = false;
                        A12.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A13.Text)
                    {
                        A13.Enabled = false;
                        A13.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A14.Text)
                    {
                        A14.Enabled = false;
                        A14.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A15.Text)
                    {
                        A15.Enabled = false;
                        A15.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A16.Text)
                    {
                        A16.Enabled = false;
                        A16.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A17.Text)
                    {
                        A17.Enabled = false;
                        A17.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A18.Text)
                    {
                        A18.Enabled = false;
                        A18.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A19.Text)
                    {
                        A19.Enabled = false;
                        A19.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == A20.Text)
                    {
                        A20.Enabled = false;
                        A20.BackColor = Color.Red;
                    }

                    if (rdr["Seat"].ToString() == B1.Text)
                    {
                        B1.Enabled = false;
                        B1.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B2.Text)
                    {
                        B2.Enabled = false;
                        B2.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B3.Text)
                    {
                        B3.Enabled = false;
                        B3.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B4.Text)
                    {
                        B4.Enabled = false;
                        B4.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B5.Text)
                    {
                        B5.Enabled = false;
                        B5.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B6.Text)
                    {
                        B6.Enabled = false;
                        B6.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B7.Text)
                    {
                        B7.Enabled = false;
                        B7.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B8.Text)
                    {
                        B8.Enabled = false;
                        B8.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B9.Text)
                    {
                        B9.Enabled = false;
                        B9.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B10.Text)
                    {
                        B10.Enabled = false;
                        B10.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B11.Text)
                    {
                        B11.Enabled = false;
                        B11.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B12.Text)
                    {
                        B12.Enabled = false;
                        B12.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B13.Text)
                    {
                        B13.Enabled = false;
                        B13.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B14.Text)
                    {
                        B14.Enabled = false;
                        B14.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B15.Text)
                    {
                        B15.Enabled = false;
                        B15.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B16.Text)
                    {
                        B16.Enabled = false;
                        B16.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B17.Text)
                    {
                        B17.Enabled = false;
                        B17.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B18.Text)
                    {
                        B18.Enabled = false;
                        B18.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B19.Text)
                    {
                        B19.Enabled = false;
                        B19.BackColor = Color.Red;
                    }
                    if (rdr["Seat"].ToString() == B20.Text)
                    {
                        B20.Enabled = false;
                        B20.BackColor = Color.Red;
                    }

                }
                conn.Close();
            }
        }

        void seat_restart() 
        {
            A1.Enabled = true;
            A1.BackColor = Color.White;

            A2.Enabled = true;
            A2.BackColor = Color.White;

            A3.Enabled = true;
            A3.BackColor = Color.White;

            A4.Enabled = true;
            A4.BackColor = Color.White;

            A5.Enabled = true;
            A5.BackColor = Color.White;

            A6.Enabled = true;
            A6.BackColor = Color.White;

            A7.Enabled = true;
            A7.BackColor = Color.White;

            A8.Enabled = true;
            A8.BackColor = Color.White;

            A9.Enabled = true;
            A9.BackColor = Color.White;

            A10.Enabled = true;
            A10.BackColor = Color.White;

            A11.Enabled = true;
            A11.BackColor = Color.White;

            A12.Enabled = true;
            A12.BackColor = Color.White;

            A13.Enabled = true;
            A13.BackColor = Color.White;

            A14.Enabled = true;
            A14.BackColor = Color.White;

            A15.Enabled = true;
            A15.BackColor = Color.White;

            A16.Enabled = true;
            A16.BackColor = Color.White;

            A17.Enabled = true;
            A17.BackColor = Color.White;

            A18.Enabled = true;
            A18.BackColor = Color.White;

            A19.Enabled = true;
            A19.BackColor = Color.White;

            A20.Enabled = true;
            A20.BackColor = Color.White;

            B1.Enabled = true;
            B1.BackColor = Color.White;

            B2.Enabled = true;
            B2.BackColor = Color.White;

            B3.Enabled = true;
            B3.BackColor = Color.White;

            B4.Enabled = true;
            B4.BackColor = Color.White;

            B5.Enabled = true;
            B5.BackColor = Color.White;

            B6.Enabled = true;
            B6.BackColor = Color.White;

            B7.Enabled = true;
            B7.BackColor = Color.White;

            B8.Enabled = true;
            B8.BackColor = Color.White;

            B9.Enabled = true;
            B9.BackColor = Color.White;

            B10.Enabled = true;
            B10.BackColor = Color.White;

            B11.Enabled = true;
            B11.BackColor = Color.White;

            B12.Enabled = true;
            B12.BackColor = Color.White;

            B13.Enabled = true;
            B13.BackColor = Color.White;

            B14.Enabled = true;
            B14.BackColor = Color.White;

            B15.Enabled = true;
            B15.BackColor = Color.White;

            B16.Enabled = true;
            B16.BackColor = Color.White;

            B17.Enabled = true;
            B17.BackColor = Color.White;

            B18.Enabled = true;
            B18.BackColor = Color.White;

            B19.Enabled = true;
            B19.BackColor = Color.White;

            B20.Enabled = true;
            B20.BackColor = Color.White;

        }

        protected void bookingBtn_Click(object sender, EventArgs e)
        {
            String seat="";
            int uid = Convert.ToInt32(Session["uid"]);
            conn.Open();
            SqlCommand cmd1 = new SqlCommand("select * from TimeTable  where TripStart='" + startDrl.SelectedItem.Text + "' and TripEnd='" + endDrl.SelectedItem.Text + "';", conn);
            SqlDataReader rdr1 = cmd1.ExecuteReader();
            if (rdr1.Read())
            {
                tid = Convert.ToInt32(rdr1["tid"]);
            }
            conn.Close();
            BusName = busRdo.SelectedItem.Text;
            TimeToLeave = timeRdo.SelectedItem.Text;
            DateTime parsedDate;

            if (DateTime.TryParse(dateTxt.Text, out parsedDate))
            {
                date = parsedDate.ToString("yyyy-MM-dd");
            }
           
            if(A1.Checked){
                seat = A1.Text;
            } 
            if (A2.Checked)
            {
                seat = A2.Text;
            }
            if (A3.Checked)
            {
                seat = A3.Text;
            }
            if (A4.Checked)
            {
                seat = A4.Text;
            }
            if (A5.Checked)
            {
                seat = A5.Text;
            }
            if (A6.Checked)
            {
                seat = A6.Text;
            }
            if (A7.Checked)
            {
                seat = A7.Text;
            }
            if (A8.Checked)
            {
                seat = A8.Text;
            }
            if (A9.Checked)
            {
                seat = A9.Text;
            }
            if (A10.Checked)
            {
                seat = A10.Text;
            }
            if (A11.Checked)
            {
                seat = A11.Text;
            }
            if (A12.Checked)
            {
                seat = A12.Text;
            }
            if (A13.Checked)
            {
                seat = A13.Text;
            }
            if (A14.Checked)
            {
                seat = A14.Text;
            }
            if (A15.Checked)
            {
                seat = A15.Text;
            }
            if (A16.Checked)
            {
                seat = A16.Text;
            }
            if (A17.Checked)
            {
                seat = A17.Text;
            }
            if (A18.Checked)
            {
                seat = A18.Text;
            }
            if (A19.Checked)
            {
                seat = A19.Text;
            }
            if (A20.Checked)
            {
                seat = A20.Text;
            }

            if (B1.Checked)
            {
                seat = B1.Text;
            }
            if (B2.Checked)
            {
                seat = B2.Text;
            }
            if (B3.Checked)
            {
                seat = B3.Text;
            }
            if (B4.Checked)
            {
                seat =B4.Text;
            }
            if (B5.Checked)
            {
                seat = B5.Text;
            }
            if (B6.Checked)
            {
                seat = B6.Text;
            }
            if (B7.Checked)
            {
                seat = B7.Text;
            }
            if (B8.Checked)
            {
                seat = B8.Text;
            }
            if (B9.Checked)
            {
                seat = B9.Text;
            }
            if (B10.Checked)
            {
                seat = B10.Text;
            }
            if (B11.Checked)
            {
                seat = B11.Text;
            }
            if (B12.Checked)
            {
                seat = B12.Text;
            }
            if (B13.Checked)
            {
                seat = B13.Text;
            }
            if (B14.Checked)
            {
                seat = B14.Text;
            }
            if (B15.Checked)
            {
                seat = B15.Text;
            }
            if (B16.Checked)
            {
                seat = B16.Text;
            }
            if (B17.Checked)
            {
                seat = B17.Text;
            }
            if (B18.Checked)
            {
                seat = B18.Text;
            }
            if (B19.Checked)
            {
                seat = B19.Text;
            }
            if (B20.Checked)
            {
                seat = B20.Text;
            }

            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into BookingTable(Uid,Tid,BusName,TimeToLeave,Date,Seat,Status) values('" + uid + "','" + tid + "','" + BusName + "','" + TimeToLeave + "' ,'" + date + "','" + seat + "' ,'Unpaid');", conn);
            cmd.ExecuteNonQuery();
            conn.Close();

            String NRC = numDdl.SelectedItem.Text+"/"+bTxt.Text+"(N)"+numTxt.Text;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("insert into CustomerTable(Name,Gender,Age,Phno,NRC) values('" + nameTxt.Text + "','" + genderRdo.SelectedItem.Text + "','" + Convert.ToInt32(ageTxt.Text) + "','" + phnoTxt.Text + "','" + NRC + "')", conn);
            cmd2.ExecuteNonQuery();
            conn.Close();

            Response.Redirect("bookingDetail.aspx");
        }

    }
}