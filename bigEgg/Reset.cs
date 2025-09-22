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
    public partial class Reset : Form
    {
        //整個class都可以使用的全域變數
        byte[] salt; //要附加的二進制鹽巴
        byte[] PassAndSalt; //串接salt後的二進制串列
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        System.Security.Cryptography.SHA256 Hash = SHA256.Create();
        public Reset()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 初始化 SQL 連線字串
            //string connectionString = "Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321";
            string connectionString = "Data Source=DESKTOP-SF4QJI2\\DB2022;Initial Catalog = BigEgg; Integrated Security=true;";

            // 使用 using 保證連線關閉
            using (SqlConnection sqlconn = new SqlConnection(connectionString))
            {
                sqlconn.Open(); // 打開連線

                // 建立 SQL 查詢命令
                using (SqlCommand sqlcommand = new SqlCommand("SELECT member_id, password_salt FROM dbo.Membership WHERE number_id = @number_id", sqlconn))
                {
                    //Forget F1 = new Forget();
                    string number_id = ((Forget)Application.OpenForms["Forget"]).account.ToString();
                    sqlcommand.Parameters.Add("@number_id", SqlDbType.NVarChar).Value = number_id;

                    using (SqlDataReader sqldatareader = sqlcommand.ExecuteReader())
                    {
                        if (sqldatareader.Read()) // 如果找到符合條件的資料
                        {
                            byte[] saltFromDb = Convert.FromBase64String(sqldatareader["password_salt"].ToString());
                            byte[] source = Encoding.Default.GetBytes(textBox1.Text);
                            byte[] passwordAndSalt = source.Concat(saltFromDb).ToArray();
                            byte[] crypto = Hash.ComputeHash(passwordAndSalt);
                            string newPasswordHash = Convert.ToBase64String(crypto);
                            string member_id = sqldatareader["member_id"].ToString();

                            sqldatareader.Close(); // 關閉原本的讀取器
                            if (textBox1.Text != textBox2.Text)
                            {
                                MessageBox.Show("密碼不一致，請重新輸入。");
                            }
                            // 更新密碼的 SQL 命令
                            else
                            {
                                using (SqlCommand updateCommand = new SqlCommand("UPDATE [dbo].[Membership] SET password_hash = @password_hash WHERE member_id = @member_id", sqlconn))
                                {
                                    updateCommand.Parameters.Add("@member_id", SqlDbType.NVarChar).Value = member_id;
                                    updateCommand.Parameters.Add("@password_hash", SqlDbType.NVarChar).Value = newPasswordHash;

                                    updateCommand.ExecuteNonQuery(); // 執行更新密碼的 SQL 指令
                                    MessageBox.Show("成功更新密碼。");
                                    //this.Hide();
                                    //Login F2 = new Login();
                                    //F2.ShowDialog(this);    //子頁面，做完才能回來
                                    this.Close();
                                    this.Dispose();
                                }
                            }
                        }

                        else
                        {
                            MessageBox.Show("未找到符合條件的資料。");
                        }
                    }
                }
            }
        }
    }
    
}
