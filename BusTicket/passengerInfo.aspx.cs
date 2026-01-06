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
    public partial class passengerInfo : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);

        void showAll() 
        {
            String checkDay = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            int dnum = 0, cnum = 0, num = 0;
            conn.Open();
            SqlCommand bcount = new SqlCommand("SELECT COUNT(Date) FROM BookingTable where Date!='"+checkDay+"';", conn);
            dnum = (int)bcount.ExecuteScalar();
            conn.Close();
            String[] dateGroup = new String[dnum];
            conn.Open();
            SqlCommand cmd = new SqlCommand("select distinct Date from BookingTable where Date!='" + checkDay + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                DateTime parsedDate;
                if (DateTime.TryParse(rdr["Date"].ToString(), out parsedDate))
                {
                    dateGroup[num] = parsedDate.ToString("yyyy-MM-dd");

                }
                num++;
            }
            conn.Close();


            foreach (String date in dateGroup)
            {
                Label lbl = new Label();
                lbl.Text = date;
                Panel1.Controls.Add(lbl);

                conn.Open();
                bcount = new SqlCommand("SELECT COUNT(cid) FROM BookingTable where Date='" + date + "';", conn);
                cnum = (int)bcount.ExecuteScalar();
                conn.Close();
                int[] cid = new int[cnum];
                int[] tid = new int[cnum];
                String[] bus = new String[cnum];
                String[] time = new String[cnum];
                String[] route = new String[cnum];
                String[] status = new String[cnum];
                String[] seat = new String[cnum];

                num = 0;
                conn.Open();
                cmd = new SqlCommand("SELECT * FROM BookingTable where Date='" + date + "';", conn);
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    cid[num] = Convert.ToInt32(rdr["Cid"]);
                    tid[num] = Convert.ToInt32(rdr["Tid"]);
                    bus[num] = rdr["BusName"].ToString();
                    time[num] = rdr["TimeToLeave"].ToString();
                    status[num] = rdr["Status"].ToString();
                    seat[num] = rdr["Seat"].ToString();
                    num++;
                }
                conn.Close();

                num = 0;
                foreach (int t in tid)
                {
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
                foreach (int c in cid)
                {
                    Table table = new Table();
                    table.Style.Add("padding", "20px");
                    table.Style.Add("border", "1px solid black");
                    table.Style.Add("margin", "10px");
                    table.Style.Add("width", "90%");
                    table.Style.Add("height", "60px");

                    TableRow row1 = new TableRow();
                    TableCell cell1 = new TableCell();
                    cell1.Text = bus[num];
                    row1.Cells.Add(cell1);

                    TableCell cell2 = new TableCell();
                    cell2.Style.Add("text-align", "right");
                    cell2.Text = seat[num]+", "+time[num];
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
        }

        void expDate() {
            String checkDay = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            cDateLbl.Text = checkDay;
            int cid = 0;
            int num = 0;
            conn.Open();
            SqlCommand bcount = new SqlCommand("SELECT COUNT(Cid) FROM BookingTable where Date='" + checkDay + "';", conn);
            cid = (int)bcount.ExecuteScalar();
            conn.Close();
            int[] cnum = new int[cid];
            int[] tnum = new int[cid];
            String[] dtnum = new String[cid];
            String[] route = new String[cid];
            String[] status = new String[cid];
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BookingTable where Date='" + checkDay + "';", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
               
                cnum[num] = Convert.ToInt32(rdr["Cid"]);
                tnum[num] = Convert.ToInt32(rdr["Tid"]);
                dtnum[num] = rdr["TimeToLeave"].ToString();
                status[num] = rdr["Status"].ToString();
                num++;
            }
            conn.Close();

            num = 0;
            foreach (int t in tnum)
            {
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
                table.Style.Add("padding", "20px");
                table.Style.Add("border", "1px solid black");
                table.Style.Add("margin", "10px");
                table.Style.Add("width", "90%");
                table.Style.Add("height", "60px");

                TableRow row1 = new TableRow();
                TableCell cell = new TableCell();
                cell.RowSpan = 2;
                Image img = new Image();
                if (status[num] == "Unpaid") {
                    img.ImageUrl = "/images/warning.png";
                }
                else if (status[num] == "Paid  ") {
                    img.ImageUrl = "/images/check.png";
                }
                else {
                    img.ImageUrl = "/images/cancelled.png"; 
                }
                img.Width = 50;
                img.Height = 50;
                cell.Controls.Add(img);
                row1.Cells.Add(cell);

                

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

                Panel3.Controls.Add(table);
                num++;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            showAll();
            expDate();

        }

        protected void DetailBtn_Click(object sender, EventArgs e)
        {
            Panel2.Visible = true;
            Button clickedButton = (Button)sender;
            string cid = clickedButton.ID;
            cidTxt.Text = cid;
            int tid = 0;
            String busname = "", timetoleave = "", date = "", seat = "", Status = "";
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
                paidLbl.ForeColor = System.Drawing.Color.Red;
                noticeLbl.ForeColor = System.Drawing.Color.Red;
                
                Cancel.Visible = true;
            }
            else if (Status == "Paid  ")
            {
                paidImage.ImageUrl = "/images/check.png";
                paidLbl.Text = "This Booking is paid!!";
                paidLbl.ForeColor = System.Drawing.Color.Lime;
                noticeLbl.Text = "";
                Cancel.Visible = false;
            }
            else
            {
                paidImage.ImageUrl = "/images/cancelled.png";
                paidLbl.Text = "This Booking is cancelled!";
                paidLbl.ForeColor = System.Drawing.Color.Red;
                noticeLbl.Text = "";
                Cancel.Visible = false;
            }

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
        protected void cancel_Click(object sender, EventArgs e)
        {
            //paymentForm.Visible = false;
            //cPanel.Visible = true;
        }

        protected void xxBtn_Click(object sender, EventArgs e)
        {
            Panel2.Visible = false;
        }
        
    }
}