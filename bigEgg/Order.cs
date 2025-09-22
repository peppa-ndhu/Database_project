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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bigEgg
{
    public partial class Order : Form
    {
        SqlConnection sqlconn;
        SqlCommand sqlcommand;
        SqlDataReader sqldatareader;
        //宣告SqlDataAdapter
        SqlDataAdapter sqlDataAdapter;
        DataTable DBTable = new DataTable();
        int RecordNo = 0;//第幾筆資料
        public string memberID = ((Login)Application.OpenForms["Login"]).memberID.ToString();

        public Order()
        {
            InitializeComponent();
            dataGridView1.CellClick += dataGridView1_CellClick;
            string userName = ((Login)Application.OpenForms["Login"]).UserName.ToString();
            label2.Text = userName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(memberID);
            //初始化配置記憶體，設定SQL SERVER連線字串
            //sqlconn = new SqlConnection("Data Source=MSI\\EXPRESS2022;Initial Catalog = BigEgg; Integrated Security=false;user id=sqluser; password =654321");
            sqlconn = new SqlConnection("Data Source=DESKTOP-SF4QJI2\\DB2022; Initial Catalog = BigEgg; Integrated Security = true;");
            //建立連線
            sqlconn.Open();
            //建立SqlCommand執行Select動作
            sqlcommand = new SqlCommand("Select[booking_id],[booking_date],[show_id],[ticket_status] from [Ticket] WHERE member_id=@memberID", sqlconn);
            sqlcommand.Parameters.Add("@memberID", SqlDbType.Int);
            sqlcommand.Parameters["@memberID"].Value = memberID;
            sqlDataAdapter = new SqlDataAdapter();
            sqlDataAdapter.SelectCommand = sqlcommand;
            sqlDataAdapter.Fill(DBTable);
            dataGridView1.DataSource = DBTable;

          
        }
       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Console.WriteLine("Cell Clicked!"); // 或 MessageBox.Show("Cell Clicked!");

            // 檢查是否點擊的是訂單編號列（假設編號列是第一列）
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                // 獲取選定的行的索引
                int selectedIndex = e.RowIndex;

                // 獲取選定行的訂單編號
                string booking_id = dataGridView1.Rows[selectedIndex].Cells["booking_id"].Value.ToString();

                // 獲取其他訂單相關的資訊（例如訂單日期、show_id、ticket_status等）
                // 注意：這裡應該根據你的資料表中的欄位名稱調整
                string booking_date = dataGridView1.Rows[selectedIndex].Cells["booking_date"].Value.ToString();
                string show_id = dataGridView1.Rows[selectedIndex].Cells["show_id"].Value.ToString();
                string ticket_status = dataGridView1.Rows[selectedIndex].Cells["ticket_status"].Value.ToString();

                // 在這裡你可以使用這些資訊創建一個新的窗體，顯示詳細訂單信息
                OrderDetailsForm orderDetailsForm = new OrderDetailsForm(booking_id);

                this.Hide();
                // 顯示訂單紀錄視窗
                orderDetailsForm.ShowDialog();
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form3 = new Form2();
            form3.Show();
            this.Hide();
        }
    }
}
