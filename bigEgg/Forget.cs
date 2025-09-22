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

namespace bigEgg
{
    public partial class Forget : Form
    {
        System.Security.Cryptography.SHA256 Hash = SHA256.Create();

        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        public string account;


        public Forget()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Show兩個form都可以點 ; ShowDialog只能點新的form
            //F1.ShowDialog(this);    //子頁面，做完才能回來
            // F2.show  同時存在兩個
            textBox1.Clear();
            this.Close();
            this.Dispose();
        }

        //Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321
        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022;Initial Catalog = BigEgg; Integrated Security=true;"))
            {
                sqlconn.Open();
                SqlCommand sqlcommand = new SqlCommand();
                sqlcommand.Connection = sqlconn;

                try
                {
                    sqlcommand.CommandText = "INSERT INTO Membership ([number_id]) VALUES (@NumberId)";
                    sqlcommand.Parameters.AddWithValue("@NumberId", textBox1.Text);
                    sqlcommand.ExecuteNonQuery();  //把 SQL 指令丟給資料庫處理 
                }
                catch (Exception ee)
                {
                    if (ee is SqlException)
                    {
                        sqlcommand.CommandText = "SELECT number_id FROM Membership WHERE number_id = @NumberId";
                        sqlcommand.Parameters.Clear(); // 清除之前的參數
                        sqlcommand.Parameters.AddWithValue("@NumberId", textBox1.Text);
                        using (SqlDataReader sqldatareader = sqlcommand.ExecuteReader())
                        {
                            if (sqldatareader.HasRows)    //有找到
                            {
                                MessageBox.Show("帳號正確。");
                                account = textBox1.Text;
                                Reset F2 = new Reset();
                                this.Hide();
                                //F2.Show(this);    //子頁面，做完才能回來
                                F2.ShowDialog();
                                //this.Close();
                            }
                            else   //沒找到
                            {
                                MessageBox.Show("查無此帳號：" + ee.Message);   //顯示錯誤訊息
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("請將錯誤訊息反映給客服部門：" + ee.Message);   //顯示錯誤訊息
                    }
                }
            }

        }
    }
}
