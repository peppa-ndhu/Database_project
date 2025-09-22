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

namespace bigEgg
{
    //Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=DESKTOP-SF4QJI2\\DB2022;Initial Catalog = BigEgg; Integrated Security=true;";
        private bool userLoggedIn = false;
        public Form1()
        {
            InitializeComponent();
            LoadShowData();
        }

        private void LoadShowData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT name_of_program, showtime, Picture FROM Show";
                    SqlCommand cmd = new SqlCommand(query, connection);

                    SqlDataReader reader = cmd.ExecuteReader();

                    int labelIndex = 1; 
                    int buttonIndex = 1;
                    int pictureBoxIndex = 1;

                    while (reader.Read())
                    {
                        string programName = reader["name_of_program"].ToString();
                        string showTime = reader["showtime"].ToString();
                        string imageData = reader["Picture"].ToString();

                        Label dateLabel = (Label)this.Controls.Find("date" + labelIndex.ToString(), true)[0];
                        dateLabel.Text = showTime;

                        Button nameLabel = (Button)this.Controls.Find("name" + buttonIndex.ToString(), true)[0];
                        nameLabel.Text = programName;

                        PictureBox pictureBox = (PictureBox)this.Controls.Find("pictureBox" + pictureBoxIndex.ToString(), true)[0];
                        pictureBox.ImageLocation = imageData;
                        pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

                        labelIndex++;
                        buttonIndex++;
                        pictureBoxIndex++;

                        if (labelIndex > 6 || buttonIndex > 6 || pictureBoxIndex > 6)
                            break;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("資料載入失敗: " + ex.Message);
            }
        }
        private System.Drawing.Image byteArrayToImage(byte[] byteArrayIn)
        {
            System.IO.MemoryStream ms = new System.IO.MemoryStream(byteArrayIn);
            System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
            return returnImage;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
           
        }

        private void log_in_Click(object sender, EventArgs e)
        {
            Login form3 = new Login();
            form3.Show();
            this.Hide();
        }

        private void check_order_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
            else
            {
                Order form3 = new Order();
                form3.Show();
                this.Hide();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!userLoggedIn)
            {
                MessageBox.Show("請先登入");
                return;
            }
        }
    }
}
