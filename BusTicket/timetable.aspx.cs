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
    public partial class timetable : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["const"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            int ij = 0;
            int busNum = 0, tripNum = 0,timeNum;
            conn.Open();
            SqlCommand bcount = new SqlCommand("SELECT COUNT(DISTINCT BusName) FROM BusTable", conn);
            busNum = (int)bcount.ExecuteScalar();
            conn.Close();
            conn.Open();
            SqlCommand bcmd = new SqlCommand("select distinct BusName from BusTable;", conn);
            SqlDataReader brdr = bcmd.ExecuteReader();
            String[] busName = new String[busNum];
            while (brdr.Read())
            {
                busName[ij] = brdr["BusName"].ToString();
                ij++;
            }
            conn.Close();

            conn.Open();
            SqlCommand trcount = new SqlCommand("SELECT COUNT(DISTINCT Trip) FROM TimeTable", conn);
            tripNum = (int)trcount.ExecuteScalar();
            conn.Close();
            ij = 0;
            conn.Open();
            SqlCommand cmd = new SqlCommand("select distinct Trip from TimeTable;", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            String[] trip = new String[tripNum];
            while (rdr.Read())
            {
                trip[ij] = rdr["Trip"].ToString();
                ij++;
            }
            conn.Close();

            Table table = new Table();
            table.Width = Unit.Percentage(100);
            table.CellPadding = 5;
            table.CellSpacing = 20;

            foreach (String b in busName) 
            {
                TableRow row1 = new TableRow();
                TableCell cell1 = new TableCell();
                cell1.RowSpan = 4;
                cell1.Text = b;
                row1.Cells.Add(cell1);
                for (int i = 0; i < trip.Length; i++)
                {
                    TableCell cell = new TableCell();
                    if (i <= trip.Length)
                    {
                        cell.Text = trip[i];
                    }
                    else
                    {
                        cell.Text = "-";
                    }
                    row1.Cells.Add(cell);
                }
                table.Rows.Add(row1);
                String[,] timeToLeave=new String[3,6];

                timeNum = 0;
                foreach (String t in trip)
                {
                    conn.Open();
                    SqlCommand tcmd = new SqlCommand("select TimeToLeave from BusTable where BusName='"+b+"' and Trip='" + t + "';", conn);
                    SqlDataReader trdr = tcmd.ExecuteReader();
                    if (trdr.HasRows)
                    {
                        int timeRow = 0;
                        while (trdr.Read())
                        {
                            timeToLeave[timeRow,timeNum]=trdr["TimeToLeave"].ToString();
                            timeRow++;
                        }
                        timeNum++;
                    }
                    else 
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            timeToLeave[j, timeNum] = "-";
                        }
                        timeNum++;
                    }
                    conn.Close();
                }
                for (int j = 0; j < 3; j++)
                {
                    TableRow row2 = new TableRow();
                    row2.Style.Add("text-align", "center");
                    for (int i = 0; i < 6; i++)
                    {
                        TableCell cell = new TableCell();
                        cell.Text = timeToLeave[j,i];
                        row2.Cells.Add(cell);
                    }
                table.Rows.Add(row2);
                }

                TableRow row3 = new TableRow();
                TableCell cell3 = new TableCell();
                cell3.ColumnSpan = 7;
                cell3.Text = "<hr />";
                row3.Cells.Add(cell3);
                table.Rows.Add(row3);
                
            }

            Panel1.Controls.Add(table);
           
        }
    }
}