using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Data.SqlClient;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

namespace bigEgg
{
    public partial class OrderDetailsForm : Form
    {
        Order Order = new Order();
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;

        public OrderDetailsForm(string booking_id)
        {
            Console.WriteLine($"Creating OrderDetailsForm for Booking ID: {booking_id}"); // 或 MessageBox.Show($"Creating OrderDetailsForm for Booking ID: {booking_id}");

            InitializeComponent();

            // 初始化配置記憶體，設定 SQL SERVER 連線字串
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
            
            string memberID = ((Login)Application.OpenForms["Login"]).UserName.ToString();
            label24.Text = memberID;

            try
            {
                // 建立連線
                sqlconn.Open();

                // 使用參數化查詢以防 SQL 注入
                sqlcommand = new SqlCommand("SELECT [booking_id], [show_id], [ticket_type], [ticket_num], [seat_id], [price], [payment_way], [ticket_status], [ticket_number], [booking_date], [payment_date] FROM [Ticket] WHERE [booking_id] = @Booking_id", sqlconn);
                sqlcommand.Parameters.AddWithValue("@booking_id", booking_id);

                // 執行查詢
                sqldatareader = sqlcommand.ExecuteReader();

                // 檢查是否有資料
                if (sqldatareader.Read())
                {
                    // 將查詢結果賦值給 Label 控制元件
                    label12.Text = sqldatareader["booking_id"].ToString();
                    label14.Text = sqldatareader["ticket_type"].ToString();
                    label15.Text = sqldatareader["ticket_num"].ToString();
                    label17.Text = sqldatareader["price"].ToString() + "元";
                    label18.Text = sqldatareader["payment_way"].ToString();
                    label19.Text = sqldatareader["ticket_status"].ToString();
                    label20.Text = sqldatareader["ticket_number"].ToString();
                    label21.Text = sqldatareader["booking_date"].ToString();
                    label22.Text = sqldatareader["payment_date"].ToString();
                }
                string showID = sqldatareader["show_id"].ToString();
                string seatID = sqldatareader["seat_id"].ToString();
                sqldatareader.Close();
                sqlcommand = new SqlCommand("Select [name_of_program] from [dbo].[Show] WHERE show_id=@showID", sqlconn);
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
                sqldatareader.Close();
            }
            catch (Exception ex)
            {
                // 處理例外情況（例如，資料庫連線錯誤）
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
            finally
            {
                // 關閉資料庫連線和釋放資源
                if (sqlconn != null && sqlconn.State == ConnectionState.Open)
                    sqlconn.Close();
                if (sqldatareader != null && !sqldatareader.IsClosed)
                    sqldatareader.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Order.ShowDialog();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            form3.Show();
            this.Hide();
        }
    }
}
