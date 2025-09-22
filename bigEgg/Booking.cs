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
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bigEgg
{
    public partial class Booking : Form
    {
        bookingSuccessful bookingSuccessful = new bookingSuccessful();
        Order Order = new Order();
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        int countA = 0, countB = 0, countC = 0, countD = 0, countE = 0, countF = 0, countBB = 0, countCC = 0, countFF = 0;
        public string seat;
        public string memberID = ((Login)Application.OpenForms["Login"]).memberID.ToString();
        public string showID = ((Form3)Application.OpenForms["Form3"]).selectedShowId.ToString();

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(this, showID);
            form3.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            form3.Show();
            this.Hide();
        }

        public DateTime dateTime;

        public Booking()
        {
            InitializeComponent();
            string userName = ((Login)Application.OpenForms["Login"]).UserName.ToString();
            label1.Text = userName;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if((string)comboBox1.SelectedItem == "全票")
            {
                comboBox2.Items.Clear();
                comboBox2.Text = "請選擇";
                label7.Text = "0 元";
                comboBox2.Items.Add(new MyItem("A區(NT$3380)", "A區"));
                comboBox2.Items.Add(new MyItem("B區(NT$2680)", "B區"));
                comboBox2.Items.Add(new MyItem("C區(NT$2380)", "C區"));
                comboBox2.Items.Add(new MyItem("D區(NT$2080)", "D區"));
                comboBox2.Items.Add(new MyItem("E區(NT$1680)", "E區"));
                comboBox2.Items.Add(new MyItem("F區(NT$1380)", "F區"));
            }
            else if((string)comboBox1.SelectedItem == "身心障礙票")
            {
                comboBox2.Items.Clear();
                comboBox2.Text = "請選擇";
                label7.Text = "0 元";
                comboBox2.Items.Add(new MyItem("特B區(NT$1340)", "特B區"));
                comboBox2.Items.Add(new MyItem("特C區(NT$1190)", "特C區"));
                comboBox2.Items.Add(new MyItem("特F區(NT$690)", "特F區"));
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "請選擇")
            {
                MessageBox.Show("請選擇票種", "Error");
            }
            else if(comboBox2.Text == "請選擇")
            {
                MessageBox.Show("請選擇區域", "Error");
            }
            else if (comboBox3.Text == "請選擇")
            {
                MessageBox.Show("請選擇付款方式", "Error");
            }
            else
            {
                dateTime = DateTime.Now;
                //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
                sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
                sqlconn.Open();
                sqlcommand = new SqlCommand("Select seat_id from dbo.Seat WHERE booking_status='未訂位' and seat_status='良好' and area_id=@areaID",sqlconn);
                sqlcommand.Parameters.Add("@areaID", SqlDbType.NVarChar);
                sqlcommand.Parameters["@areaID"].Value = ((MyItem)comboBox2.SelectedItem).RealValue;
                sqldatareader = sqlcommand.ExecuteReader();
                if (sqldatareader.HasRows)
                {
                    sqldatareader.Read();
                    seat = sqldatareader[0].ToString();
                    sqlcommand = new SqlCommand("Update dbo.Seat SET booking_status='已訂位' WHERE seat_id=@seatID", sqlconn);
                    sqlcommand.Parameters.Add("@seatID", SqlDbType.Int);
                    sqlcommand.Parameters["@seatID"].Value = seat;
                    sqldatareader.Close();
                    sqlcommand.ExecuteNonQuery();
                }
                else { MessageBox.Show("此區座位已滿，請儘速選其他區域", "訂票失敗"); }
                sqlcommand = new SqlCommand("Select money from dbo.Area WHERE area_id=@areaID", sqlconn);
                sqlcommand.Parameters.Add("@areaID", SqlDbType.NVarChar);
                sqlcommand.Parameters["@areaID"].Value = ((MyItem)comboBox2.SelectedItem).RealValue;
                sqldatareader = sqlcommand.ExecuteReader();
                sqldatareader.Read();
                int ticketPrice = (int)sqldatareader[0] * (int)numericUpDown1.Value;
                sqlcommand = new SqlCommand("Insert into dbo.Ticket (seat_id, show_id, ticket_type, ticket_num, price, member_id, booking_date, payment_way) VALUES (@seatID, @showID, @ticketType, @ticketNum, @ticketPrice, @memberID, @bookingDate, @paymentWay)", sqlconn);
                sqlcommand.Parameters.Add("@seatID", SqlDbType.Int);
                sqlcommand.Parameters["@seatID"].Value = seat;
                sqlcommand.Parameters.Add("@showID", SqlDbType.Int);
                sqlcommand.Parameters["@showID"].Value = showID;
                sqlcommand.Parameters.Add("@ticketType", SqlDbType.NVarChar);
                sqlcommand.Parameters["@ticketType"].Value = (string)comboBox1.SelectedItem;
                sqlcommand.Parameters.Add("@ticketNum", SqlDbType.Int);
                sqlcommand.Parameters["@ticketNum"].Value = (int)numericUpDown1.Value;
                sqlcommand.Parameters.Add("@ticketPrice", SqlDbType.Int);
                sqlcommand.Parameters["@ticketPrice"].Value = ticketPrice;
                sqlcommand.Parameters.Add("@memberID", SqlDbType.Int);
                sqlcommand.Parameters["@memberID"].Value = memberID;
                sqlcommand.Parameters.Add("@bookingDate", SqlDbType.DateTime);
                sqlcommand.Parameters["@bookingDate"].Value = dateTime;
                sqlcommand.Parameters.Add("@paymentWay", SqlDbType.NVarChar);
                sqlcommand.Parameters["@paymentWay"].Value = (string)comboBox3.SelectedItem;
                sqldatareader.Close();
                sqlcommand.ExecuteNonQuery();
                this.Hide();
                bookingSuccessful.ShowDialog();
                this.Close();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
            sqlconn.Open();
            sqlcommand = new SqlCommand("Select money from dbo.Area WHERE area_id=@areaID", sqlconn);
            sqlcommand.Parameters.Add("@areaID", SqlDbType.NVarChar);
            sqlcommand.Parameters["@areaID"].Value = ((MyItem)comboBox2.SelectedItem).RealValue;
            sqldatareader = sqlcommand.ExecuteReader();
            sqldatareader.Read();
            int money = sqldatareader.GetInt32(0);
            int ticketPrice = money * (int)numericUpDown1.Value;
            label7.Text = ticketPrice.ToString() + " 元";
            sqldatareader.Close();
            sqlconn.Close();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if(comboBox2.Text != "請選擇")
            {
                //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
                sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
                sqlconn.Open();
                sqlcommand = new SqlCommand("Select money from dbo.Area WHERE area_id=@areaID", sqlconn);
                sqlcommand.Parameters.Add("@areaID", SqlDbType.NVarChar);
                sqlcommand.Parameters["@areaID"].Value = ((MyItem)comboBox2.SelectedItem).RealValue;
                sqldatareader = sqlcommand.ExecuteReader();
                sqldatareader.Read();
                int money = sqldatareader.GetInt32(0);
                int ticketPrice = money * (int)numericUpDown1.Value;
                label7.Text = ticketPrice.ToString() + " 元";
                sqldatareader.Close();
                sqlconn.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order.ShowDialog();
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
            sqlconn.Open();
            sqlcommand = new SqlCommand("Select name_of_program from dbo.Show WHERE show_id=@showID", sqlconn);
            sqlcommand.Parameters.Add("@showID", SqlDbType.Int);
            sqlcommand.Parameters["@showID"].Value = showID;
            sqldatareader = sqlcommand.ExecuteReader();
            sqldatareader.Read();
            label8.Text = "節目名稱： " + sqldatareader[0].ToString();
            sqldatareader.Close();

            sqlcommand = new SqlCommand("Select area_id from dbo.Seat WHERE booking_status='未訂位' and seat_status='良好'", sqlconn);
            sqldatareader = sqlcommand.ExecuteReader();
            while (sqldatareader.Read())
            {
                if (sqldatareader[0].ToString() == "A區")
                {
                    countA += 1;
                }
                else if (sqldatareader[0].ToString() == "B區")
                {
                    countB += 1;
                }
                else if (sqldatareader[0].ToString() == "C區")
                {
                    countC += 1;
                }
                else if (sqldatareader[0].ToString() == "D區")
                {
                    countD += 1;
                }
                else if (sqldatareader[0].ToString() == "E區")
                {
                    countE += 1;
                }
                else if (sqldatareader[0].ToString() == "F區")
                {
                    countF += 1;
                }
                else if (sqldatareader[0].ToString() == "特B區")
                {
                    countBB += 1;
                }
                else if (sqldatareader[0].ToString() == "特C區")
                {
                    countCC += 1;
                }
                else
                {
                    countFF += 1;
                }
            }
            label9.Text = label9.Text + countA;
            label10.Text = label10.Text + countB;
            label11.Text = label11.Text + countC;
            label12.Text = label12.Text + countD;
            label13.Text = label13.Text + countE;
            label14.Text = label14.Text + countF;
            label15.Text = label15.Text + countBB;
            label16.Text = label16.Text + countCC;
            label17.Text = label17.Text + countFF;
        }
    }

    struct MyItem
    {
        public MyItem(string displayName, string realValue)
        {
            DisplayName = displayName;
            RealValue = realValue;
        }
        public string DisplayName { get; set; }
        public string RealValue { get; set; }
        // must have this override method to display the right string.
        public override string ToString()
        {
            return DisplayName;
        }
    }
}
