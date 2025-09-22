using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bigEgg
{
    public partial class bookingSuccessful : Form
    {
        Order Order = new Order();
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;

        public bookingSuccessful()
        {
            InitializeComponent();
            string userName = ((Login)Application.OpenForms["Login"]).UserName.ToString();
            label1.Text = userName;
        }

        private void bookingSuccessful_Load(object sender, EventArgs e)
        {
            string seatID = ((Booking)Application.OpenForms["Booking"]).seat.ToString();
            DateTime dateTime = ((Booking)Application.OpenForms["Booking"]).dateTime;
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
            sqlconn.Open();
            sqlcommand = new SqlCommand("Select * from dbo.Ticket WHERE seat_id=@seatID", sqlconn);
            sqlcommand.Parameters.Add("@seatID", SqlDbType.Int);
            sqlcommand.Parameters["@seatID"].Value = seatID;
            sqldatareader = sqlcommand.ExecuteReader();
            sqldatareader.Read();

            string showID = sqldatareader[2].ToString();
            label12.Text = sqldatareader[0].ToString();
            label14.Text = sqldatareader[3].ToString();
            label15.Text = sqldatareader[4].ToString();
            label17.Text = sqldatareader[10].ToString();
            label18.Text = sqldatareader[5].ToString() + "元";
            label19.Text = dateTime.AddDays(2).ToString();
            sqldatareader.Close();

            sqlcommand = new SqlCommand("Select name_of_program from dbo.Show WHERE show_id=@showID", sqlconn);
            sqlcommand.Parameters.Add("@showID", SqlDbType.Int);
            sqlcommand.Parameters["@showID"].Value = showID;
            sqldatareader = sqlcommand.ExecuteReader();
            sqldatareader.Read();
            label13.Text = sqldatareader[0].ToString();
            sqldatareader.Close();

            sqlcommand = new SqlCommand("Select area_id from dbo.Seat WHERE seat_id=@seatID", sqlconn);
            sqlcommand.Parameters.Add("@seatID", SqlDbType.Int);
            sqlcommand.Parameters["@seatID"].Value = seatID;
            sqldatareader = sqlcommand.ExecuteReader();
            sqldatareader.Read();
            string areaID = sqldatareader[0].ToString();
            label16.Text = areaID + seatID;
            sqldatareader.Close() ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            form3.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            form3.Show();
            this.Hide();
        }
    }
}
