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
    public partial class Login : Form
    {

        //宣告物件forget為Forget
        Forget forget = new Forget();

        byte[] salt;    //要加的Salt
        byte[] PasswordAndSalt;     //串接後的二進制串列
        string BasePassword;
        System.Security.Cryptography.SHA256 Hash = SHA256.Create();

        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        public string UserName;
        public string memberID;
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source = DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true");
            sqlconn.Open();
            sqlcommand = new SqlCommand("Select * from Membership Where  number_id = @number_id ", sqlconn); // ' + UserID + '
            sqlcommand.Parameters.Add("@number_id", SqlDbType.VarChar);
            sqlcommand.Parameters["@number_id"].Value = textBox1.Text;
            sqldatareader = sqlcommand.ExecuteReader();
            if (sqldatareader != null && sqldatareader.HasRows)
            {
                sqldatareader.Read();    //讀取現在這筆內容，指標指到下一筆  
                //轉回Byte
                byte[] salt = Convert.FromBase64String(sqldatareader["password_salt"].ToString());
                byte[] Source = Encoding.Default.GetBytes(textBox2.Text);   //密碼轉二進制
                PasswordAndSalt = Source.Concat(salt).ToArray();    //二進制密碼 + 二進制Salt
                byte[] Crypto = Hash.ComputeHash(PasswordAndSalt);      //進行Hash加密
                BasePassword = Convert.ToBase64String(Crypto);     //把加密後的字串從Byte[]轉為Base64字串
                if (sqldatareader["password_hash"].ToString() == BasePassword) //新打的密碼跟抓出來的密碼加Salt一樣表示對了
                {
                    //UserName = sqldatareader["name"].ToString();
                    //MessageBox.Show(sqldatareader["password_salt"].ToString());
                    MessageBox.Show("帳號密碼正確，登入成功\n" + sqldatareader["name"].ToString().TrimEnd() + "登入系統。");
                    UserName = sqldatareader["name"].ToString();
                    //MessageBox.Show(UserName);
                    Form2 form2 = new Form2();
                    form2.Show();
                    this.Hide();
                }
                else    //沒找到
                {
                    //MessageBox.Show(sqldatareader["password_salt"].ToString());
                    MessageBox.Show("帳號密碼不正確，請重新輸入");   //顯示錯誤訊息
                }

            }
            else
            {
                MessageBox.Show("此帳號不存在，請先註冊 !");   //顯示錯誤訊息
            }
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //this.Hide();
            //Show兩個form都可以點 ; ShowDialog只能點新的form
            forget.ShowDialog();
            //this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Register F1 = new Register();
            this.Hide();
            //F1.Show(this);    //子頁面，做完才能回來
            F1.ShowDialog();
            this.Close();
        }
    }
}
