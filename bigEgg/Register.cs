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
using System.Xml.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace bigEgg
{
    public partial class Register : Form
    {
        //整個Class都可以使用的全域變數
        byte[] salt; //要附加的二進制鹽巴
        byte[] PassAndSalt; //串接salt後的二進制字串列
        string SaltHash;
        string Password;
        string gender;
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        SqlDataAdapter sqlDataAdapter;
        DataTable DBTable;
        System.Security.Cryptography.SHA256 HASH = SHA256.Create();

        public Register()
        {
            InitializeComponent();
            //產生 salt
            new RNGCryptoServiceProvider().GetBytes(salt = new byte[5]);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //連接資料庫
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security=true;");
            sqlconn.Open();

            // HASH
            if (textBox7.Text == textBox8.Text)
            {
                byte[] sourse = Encoding.Default.GetBytes(textBox8.Text); //密碼轉二進制
                PassAndSalt = sourse.Concat(salt).ToArray();
                byte[] crypto = HASH.ComputeHash(PassAndSalt); //進行HASH加密
                Password = Convert.ToBase64String(crypto); //把加密後的字串從Byte[]轉為Base字串、密碼hash
                SaltHash = Convert.ToBase64String(salt); // salt hash            
            }
            else
            {
                MessageBox.Show("密碼輸入錯誤，請重新輸入");
                sqlconn.Close();
                return;
            }

            //gender
            if (this.checkBox1.Checked == true)
            {
                gender = checkBox1.Text;
                if (this.checkBox2.Checked == true)
                {
                    gender = null;
                    MessageBox.Show("性別重複輸入，請重新輸入");
                    sqlconn.Close();
                    return;
                }
            }
            else if (this.checkBox2.Checked == true)
            {
                gender = checkBox2.Text;
                if (this.checkBox1.Checked == true)
                {
                    gender = null;
                    MessageBox.Show("性別重複輸入，請重新輸入");
                    sqlconn.Close();
                    return;
                }
            }


            string tel = textBox5.Text; tel = tel.Trim();
            bool telcheck = Regex.IsMatch(tel, @"^09[0-9]{8}$");//規則:09開頭，後面接著8個0~9的數字，@是避免跳脫字元
                                                                //isMatch回傳布林值T或F
            if (telcheck == false)
            {
                MessageBox.Show("手機格式錯誤，請重新輸入，正確格式為'0987654321'");
                sqlconn.Close();
                return;
            }

            // 檢查帳號是否重複
            SqlCommand checkCommand = new SqlCommand("SELECT COUNT(*) FROM Membership WHERE number_id = @NumberId", sqlconn);
            checkCommand.Parameters.AddWithValue("@NumberId", textBox2.Text);
            int count = (int)checkCommand.ExecuteScalar();
            if (count > 0)
            {
                MessageBox.Show("帳號重複，請另取帳號名稱。");
            }
            else
            {
                sqlcommand = new SqlCommand("INSERT INTO dbo.Membership (name,number_id,gender,birthday,mail,phone,address,password_hash,password_salt) VALUES (@MemberName,@NumberID,@Gender,@Birthday,@Mail,@Phone,@Address,@PasswordHash,@PasswordSalt)", sqlconn);
                sqlcommand.Parameters.AddWithValue("@MemberName", textBox1.Text);
                sqlcommand.Parameters.AddWithValue("@NumberID", textBox2.Text);
                sqlcommand.Parameters.AddWithValue("@Gender", gender); // 性別
                sqlcommand.Parameters.AddWithValue("@Birthday", textBox3.Text);
                sqlcommand.Parameters.AddWithValue("@Mail", textBox4.Text);
                sqlcommand.Parameters.AddWithValue("@Phone", tel);
                sqlcommand.Parameters.AddWithValue("@Address", textBox6.Text);

                sqlcommand.Parameters.AddWithValue("@PasswordHash", Password);// 密碼
                sqlcommand.Parameters.AddWithValue("@PasswordSalt", SaltHash);

                int rowsAffected = sqlcommand.ExecuteNonQuery();
                MessageBox.Show("註冊成功!");
                this.Hide();
            }
            Login F2 = new Login();
            //this.Hide;
            //F2.Show(this);    //子頁面，做完才能回來
            F2.ShowDialog();
            this.Close();
        }
    }
}