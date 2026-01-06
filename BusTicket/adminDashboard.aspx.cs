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
    public partial class adminDashboard : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            DateTime current = DateTime.Now;
            String month = current.ToString("MM");
            int income = 0,tnum=0,num=0;
            conn.Open();
            SqlCommand tcount = new SqlCommand("SELECT COUNT(tid) FROM BookingTable WHERE Month(Date)='" + month + "' and Status!='Cancel'", conn);
            tnum = (int)tcount.ExecuteScalar();
            conn.Close();

            int[] tid = new int[tnum];
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT tid FROM BookingTable WHERE Month(Date)='" + month + "' and Status!='Cancel'", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read()) 
            {
                tid[num] = Convert.ToInt32(rdr["Tid"]);
                num++;
            }
            conn.Close();

            foreach(int t in tid){
                conn.Open();
                cmd = new SqlCommand("SELECT Price FROM TimeTable WHERE tid='" + t + "';", conn);
                rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    income += Convert.ToInt32(rdr["Price"]);
                }
                conn.Close();
            }
            incomeLbl.Text = income.ToString();

            conn.Open();
            SqlCommand bcount = new SqlCommand("SELECT COUNT(BusName) FROM BusTable", conn);
            busNum.Text = bcount.ExecuteScalar().ToString();
            conn.Close();

            conn.Open();
            SqlCommand count = new SqlCommand("SELECT COUNT(Cid) FROM BookingTable WHERE Date>='" + current + "' and Status!='Cancel'", conn);
            bookingNum.Text = count.ExecuteScalar().ToString();
            conn.Close();

            
            conn.Open();
            cmd = new SqlCommand("SELECT Count(distinct Trip) FROM TimeTable ;", conn);
            int trnum = (int)cmd.ExecuteScalar();
            conn.Close();

            String[] trip=new String[trnum];
            num = 0;
            conn.Open();
            cmd = new SqlCommand("SELECT distinct Trip FROM TimeTable ;", conn);
            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                trip[num]=rdr["Trip"].ToString();
                num++;
            }
            conn.Close();

            var series = Chart1.Series["Series1"];
            foreach(String tr in trip)
            {
                conn.Open();
                cmd = new SqlCommand("SELECT distinct Tid FROM TimeTable where Trip='"+tr+"';", conn);
                int tnum1 = (int)cmd.ExecuteScalar();
                conn.Close();

                String[] tid1 = new String[trnum];
                num = 0;
                conn.Open();
                cmd = new SqlCommand("SELECT distinct Tid FROM TimeTable where Trip='" + tr + "';", conn);
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    tid1[num] = rdr["Tid"].ToString();
                    num++;
                }
                conn.Close();
                int tripCount = 0;
                foreach(String t in tid1)
                {
                    conn.Open();
                    cmd = new SqlCommand("SELECT * FROM BookingTable where Tid='" + t + "'and Month(Date)='" + month + "' and Status='Paid  ';", conn);
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        tripCount++;
                    }
                    conn.Close();
                }
                series.Points.AddXY(tr, tripCount);
                
            }
            Chart1.ChartAreas["ChartArea1"].AxisX.Title = "Route";
            Chart1.ChartAreas["ChartArea1"].AxisY.Title = "Booking Number";
            Chart1.Titles.Add("Number of Booking per Route");

            conn.Open();
            cmd = new SqlCommand("SELECT Count(distinct BusName) FROM BusTable ;", conn);
            int bnum = (int)cmd.ExecuteScalar();
            conn.Close();

            String[] busname=new String[bnum];
            num = 0;
            conn.Open();
            cmd = new SqlCommand("SELECT distinct BusName FROM BusTable ;", conn);
            rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                busname[num]=rdr["BusName"].ToString();
                num++;
            }
            conn.Close();

            var series1 = Chart2.Series["Series1"];
            foreach(String b in busname)
            {
                int busCount=0;
                    conn.Open();
                    cmd = new SqlCommand("SELECT * FROM BookingTable where BUsName='" + b + "'and Month(Date)='" + month + "' and Status='Paid  ';", conn);
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        busCount++;
                    }
                    conn.Close();
                series1.Points.AddXY(b, busCount); 
            }
            Chart2.ChartAreas["ChartArea1"].AxisX.Title = "Bus Gate";
            Chart2.ChartAreas["ChartArea1"].AxisY.Title = "Booking Number";
            Chart2.Titles.Add("Number of Booking per Bus Gate");
        
        }


    }
}