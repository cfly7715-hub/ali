using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ali.Foms
{
    public partial class FRMCustomer : Form
    {
        string opration = "";
        public FRMCustomer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void FRMCustomer_Load(object sender, EventArgs e)
        {
            DT op = new DT();
          
        }

        private void btnSvae_Click(object sender, EventArgs e)
        {
            if (opration=="Insert")
            {
                MessageBox.Show("لقد تمت عملية الاضافة");
            }
            else
            {
                MessageBox.Show("لقد تمت عملية التعديل");
            }
            btnRet_Click(null,null);
        }
        void chick(bool x)
        {
            btnSvae.Enabled = x;
            btnRet.Enabled = x;
            btnNew.Enabled = !x;
            btnUpdate.Enabled = !x;
            btnDelet.Enabled = !x;

            txtAddress.ReadOnly = !x;
            txtCustName.ReadOnly = !x;
            txtCustNo.ReadOnly = !x;
            txtPhone.ReadOnly = !x;
        }
        void clear()
        {
            txtAddress.Clear();
            txtCustName.Clear();
            txtCustNo.Clear();
            txtPhone.Clear();
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            opration = "Insert";
            chick(true);
            clear();
            txtCustName.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            opration = "Update";
            chick(true);
        }

        private void btnRet_Click(object sender, EventArgs e)
        {
            chick(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
         SqlConnection Con=new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename="+Application.StartupPath+"\\MydataBase.mdf;Integrated Security=True");
        // SqlCommand Com;
         try
         {
             Con.Open();
             MessageBox.Show("لقد تم الاتصال بقاعدة البيانات");
         }
         catch (Exception)
         {
             MessageBox.Show("عذرا لم يتم الاتصال بقاعدة البيانات يرجى النظر إلى الأكواد");
          
         }
         finally
         {
             Con.Close();
             MessageBox.Show("لقد تم اغلاق قاعدة البيانات");
         }
        }

    }
}
