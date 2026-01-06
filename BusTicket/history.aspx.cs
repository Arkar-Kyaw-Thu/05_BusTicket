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
    public partial class history : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["uid"]), cid = 0;
            int num = 0;
            conn.Open();
            SqlCommand bcount = new SqlCommand("SELECT COUNT(Cid) FROM BookingTable where Uid='" + uid + "';", conn);
            cid = (int)bcount.ExecuteScalar();
            conn.Close();
            int[] cnum=new int[cid];
            int[] tnum = new int[cid];
            String[] dtnum=new String[cid];
            String[] route=new String[cid];
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BookingTable where Uid='" + uid + "' ORDER By Date DESC;", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                DateTime parsedDate;
                string sFormat = string.Empty;

                if (DateTime.TryParse(rdr["Date"].ToString(), out parsedDate))
                {
                    sFormat = parsedDate.ToString("yyyy-MM-dd");
                }
                cnum[num] = Convert.ToInt32(rdr["Cid"]);
                tnum[num] = Convert.ToInt32(rdr["Tid"]);
                dtnum[num] =  sFormat+ ", " + rdr["TimeToLeave"].ToString();
                num++;
            }
            conn.Close();

            num = 0;
            foreach(int t in tnum){
                conn.Open();
                SqlCommand cmd1 = new SqlCommand("select * from TimeTable where Tid='" + t + "';", conn);
                SqlDataReader rdr1 = cmd1.ExecuteReader();
                if (rdr1.Read())
                {

                    route[num] = rdr1["TripStart"].ToString() + " to " + rdr1["TripEnd"].ToString();
                    num++;
                }
                conn.Close();
            }

            num = 0;
            foreach (int c in cnum)
            {
                Table table = new Table();
                table.Style.Add("padding","20px");
                table.Style.Add("border","1px solid black");
                table.Style.Add("margin","10px");
                table.Style.Add("width","90%");
                table.Style.Add("height","60px");

                TableRow row1 = new TableRow();
                TableCell cell1 = new TableCell();
                cell1.Text = "<h3>Booking</h3>";
                row1.Cells.Add(cell1);

                TableCell cell2 = new TableCell();
                cell2.Style.Add("text-align", "right");
                cell2.Text = dtnum[num];
                row1.Cells.Add(cell2);
                table.Rows.Add(row1);

                TableRow row2 = new TableRow();
                TableCell cell21 = new TableCell();
                cell21.Text = route[num];
                row2.Cells.Add(cell21);

                TableCell cell22 = new TableCell();
                Button detailBtn = new Button();
                detailBtn.ID = c.ToString();
                detailBtn.Text = "Detail";
                detailBtn.Height = Unit.Pixel(40);
                detailBtn.Width = Unit.Pixel(80);
                detailBtn.Click += new EventHandler(DetailBtn_Click);
                cell22.Style.Add("text-align", "right");
                cell22.Controls.Add(detailBtn);
                row2.Cells.Add(cell22);
                table.Rows.Add(row2);

                Panel1.Controls.Add(table);
                num++;
            }
        }
        protected void DetailBtn_Click(object sender, EventArgs e)
        {
            Panel2.Visible = true;
            Button clickedButton = (Button)sender;
            string cid = clickedButton.ID;
            cidTxt.Text = cid;
            int tid = 0;
            String busname = "", timetoleave = "", date = "", seat = "",Status="";
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BookingTable where Cid='" + Convert.ToInt32(cid) + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                tid = Convert.ToInt32(rdr["Tid"]);
                busname = rdr["BusName"].ToString();
                timetoleave = rdr["TimeToLeave"].ToString();
                date = rdr["Date"].ToString();
                seat = rdr["Seat"].ToString();
                Status = rdr["Status"].ToString();

            }
            busnameLbl.Text = busname;
            timelbl.Text = timetoleave;

            DateTime parsedDate;
            string sFormat = string.Empty;

            if (DateTime.TryParse(date, out parsedDate))
            {
                sFormat = parsedDate.ToString("yyyy-MM-dd");
            }
            dateLbl.Text = sFormat;
            seatLbl.Text = seat;
            conn.Close();

            conn.Open();
            SqlCommand ccmd = new SqlCommand("select * from CustomerTable where Cid='" + Convert.ToInt32(cid) + "';", conn);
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

            if (Status == "Unpaid")
            {
                paidImage.ImageUrl = "/images/warning.png";
                paidLbl.Text = "This Booking is not paid!";
                paidLbl.ForeColor = Color.Red;
                noticeLbl.Text = "Booking လုပ်ထားတဲ့ရက်မတိုင်ခင် ရှေ့ရက်တွင်ငွေပေးချေရန်!";
                noticeLbl.ForeColor = Color.Red;
                Payment.Visible = true;
                Cancel.Visible = true;
            }
            else if (Status == "Paid  ")
            {
                paidImage.ImageUrl = "/images/check.png";
                paidLbl.Text = "Payment Successfully!";
                paidLbl.ForeColor = Color.Lime;
                noticeLbl.Text = "";
                Payment.Visible = false;
                Cancel.Visible = true;
            }
            else {
                paidImage.ImageUrl = "/images/cancelled.png";
                paidLbl.Text = "This Booking is cancelled!";
                paidLbl.ForeColor = Color.Red;
                noticeLbl.Text = "";
                Payment.Visible = false;
                Cancel.Visible=false;
            }

            conn.Open();
            SqlCommand tcmd = new SqlCommand("select * from TimeTable where Tid='" + tid + "';", conn);
            SqlDataReader trdr = tcmd.ExecuteReader();
            if (trdr.Read())
            {
                startLbl.Text = trdr["TripStart"].ToString();
                endLbl.Text = trdr["TripEnd"].ToString();
                priceLbl.Text = trdr["Price"].ToString();
                pTxt.Text = trdr["Price"].ToString();
            }
            conn.Close();
            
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
            paidImage.ImageUrl = "/images/check.png";
            sPanel.Visible = false;
            paidLbl.Text = "Payment Successfully!";
            paidLbl.ForeColor = Color.Lime;
            noticeLbl.Text = "";
            Payment.Visible = false;
            Cancel.Visible = true;
        }

        protected void cancel_Click(object sender, EventArgs e)
        {
            paymentForm.Visible = false;
            cPanel.Visible = true;
        }

        protected void yesBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("Update BookingTable set Status='Cancel' where Cid='" + Convert.ToInt32(cidTxt.Text) + "'", conn);
            cmd2.ExecuteNonQuery();
            conn.Close();

            paymentForm.Visible = false;
            ccPanel.Visible = true;
        }

        protected void okcBtn_Click(object sender, EventArgs e)
        {
            paidImage.ImageUrl = "/images/cancelled.png";
            cPanel.Visible = false;
            ccPanel.Visible = false;
            paidLbl.Text = "This Booking is cancelled!";
            paidLbl.ForeColor = Color.Red;
            noticeLbl.Text = "";
            Payment.Visible = false;
            Cancel.Visible = false;
        }

        protected void noBtn_Click(object sender, EventArgs e)
        {
            cPanel.Visible = false;
        }
    }
}