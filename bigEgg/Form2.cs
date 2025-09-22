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
    public partial class Form2 : Form
    {
        //string connectionString = "MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321";
        string connectionString = "Data Source=DESKTOP-SF4QJI2\\DB2022;Initial Catalog = BigEgg; Integrated Security=true;";
        
        public Form2()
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
                    Login loginForm = Application.OpenForms["Login"] as Login;
                    if (loginForm.UserName != null)
                    {
                        string userName = loginForm.UserName.ToString();
                        label8.Text = userName;
                    }
                    else
                    {
                        //MessageBox.Show("未找到 Login Form 實例。");
                    }

                    
                    

                    string query = "SELECT show_id, name_of_program, showtime, Picture FROM Show";
                    SqlCommand cmd = new SqlCommand(query, connection);

                    SqlDataReader reader = cmd.ExecuteReader();
 
                    int labelIndex = 1;
                    int buttonIndex = 1;
                    int pictureBoxIndex = 1;

                    while (reader.Read())
                    {
                        string showId = reader["show_id"].ToString();
                        string programName = reader["name_of_program"].ToString();
                        string showTime = reader["showtime"].ToString();
                        string imageData = reader["Picture"].ToString();

                        Label dateLabel = (Label)this.Controls.Find("date" + labelIndex.ToString(), true)[0];
                        dateLabel.Text = showTime;

                        Button nameLabel = (Button)this.Controls.Find("name" + buttonIndex.ToString(), true)[0];
                        nameLabel.Text = programName;
                        nameLabel.Tag = showId;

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
        //private void nameButton_Click(object sender, EventArgs e)
        //{
            //Button clickedButton = sender as Button;

            //if (clickedButton != null)
            //{
                //string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                //Form3 form3 = new Form3(showId);
                //form3.ShowDialog();
            //}
        //}
        private void button4_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
            //this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
            //this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
            //this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
            //this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton != null)
            {
                string showId = clickedButton.Tag.ToString();
                // 創建 Form3 實例，將 showId 傳遞給 Form3
                Form3 form3 = new Form3(this, showId);
                form3.ShowDialog();
                this.Hide();
            }
            //Form3 form3 = new Form3(this);
            //form3.Show();
            //this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Order form3 = new Order();
            form3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.Show();
            this.Close();
        }
    }
}
