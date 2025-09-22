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
using System.Reflection.Emit;

namespace bigEgg
{
    public partial class Form3 : Form
    {
        private Form callingForm;
        //string connectionString = "Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321";
        string connectionString = "Data Source=DESKTOP-SF4QJI2\\DB2022;Initial Catalog = BigEgg; Integrated Security=true;";
        public string selectedShowId;
        public Form3(Form callingForm, string showId)
        {
            InitializeComponent();
            this.callingForm = callingForm;
            Login loginForm = Application.OpenForms["Login"] as Login;
            if (loginForm.UserName != null)
            {
                string userName = loginForm.UserName.ToString();
                label2.Text = userName;
            }
            else
            {
                MessageBox.Show("未找到 Login Form 實例。");
            }
            //string memberID = ((Login)Application.OpenForms["Login"]).UserName.ToString();
            //label2.Text = memberID;
            selectedShowId = showId;
            LoadShowInfo();
        }
        //public Form3(string showId)
        //{
            //InitializeComponent();
            //selectedShowId = showId;
            //LoadShowInfo();
        //}
        private void LoadShowInfo()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //MessageBox.Show("?");
                    string query = "SELECT * FROM Show WHERE show_id = @selectedShowId";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.Add("@selectedShowId", SqlDbType.Int);
                    cmd.Parameters["@selectedShowId"].Value = selectedShowId;
                    SqlDataReader reader = cmd.ExecuteReader();
                    //MessageBox.Show(selectedShowId);
                    //label2.Text = ((Login)Application.OpenForms["Login"]).UserName.ToString(); //無法顯示，錯誤!!!

                    if (reader.Read())
                    {
                        string programName = reader["name_of_program"].ToString();
                        string showTime = reader["showtime"].ToString();
                        string organizer = reader["organizer"].ToString();
                        string productionUnit = reader["production_unit"].ToString();
                        string imageData = reader["Picture"].ToString();

                        // 將資料顯示在 Form3 的 Label 上
                        Info.Text = $"節目名稱： {programName}";
                        label3.Text = $"時間： {showTime}";
                        label4.Text = $"主辦單位： {organizer}";
                        label5.Text = $"製作單位： {productionUnit}";

                        pictureBox2.ImageLocation = imageData;
                        pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("資料載入失敗: " + ex.Message);
            }
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            // form3.Show();
            this.Hide();
            callingForm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Booking form3 = new Booking();
            form3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Order form3 = new Order();
            form3.Show();
            this.Hide();
        }
    }
}
