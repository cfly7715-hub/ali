using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace ali
{
    public class DT
    {
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=" + Application.StartupPath + "\\MydataBase.mdf;Integrated Security=True");

        private SqlCommand Com;

        /// <summary>
        /// هذة الدالة تستقبل تعليمة وترجع قيمة
        /// </summary>
        public bool QuaryNon(string txt)
        {
            try
            {
                OpenCon();
                Com = new SqlCommand();
                Com.Connection = Con;
                Com.CommandType = CommandType.Text;
                Com.CommandText = txt;
                Com.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                
               return false;
            }
            finally
                {
                    CloseCon();
                }
        }

        /// <summary>
        /// هذة الدالة لا تستقبل وتنفذ تعليمة وترجع جدول
        /// </summary>
        public DataTable QuaryValue(string txt)
        {
            try
            {
                OpenCon();
                Com = new SqlCommand();
                Com.Connection = Con;
                Com.CommandType = CommandType.Text;
                Com.CommandText = txt;
                DataTable t=new DataTable();
                t.Load(Com.ExecuteReader());
                return t;
            }
            catch (Exception)
            {

                return new DataTable();
            }
            finally
            {
                CloseCon();
            }
        }

        /// <summary>
        /// هذة الدالة لا تستقبل وتنفذ تعليمة وترجع قيمة صحيحة
        /// </summary>
        public int String2Int(string txt)
        {
            DataTable d = QuaryValue(txt);
            if (d.Rows.Count == 1)
            {
                return Convert.ToInt32(d.Rows[0][0]);
            }
            else
                return 0;
        }
        /// <summary>
        /// هذة الدالة لا تستقبل وتنفذ تعليمة وترجع قيمة نصية
        /// </summary>
        public string Int2String(string txt)
        {
            DataTable d = QuaryValue(txt);
            if (d.Rows.Count == 1)
            {
                return d.Rows[0][0].ToString();
            }
            else
                return "";
        }

        /// <summary>
        /// هذه الدالة تقوم بفتح الاتصال بقاعدة البيانات
        /// </summary>
        public void OpenCon()
        {
            if (Con.State==ConnectionState.Closed)
            {
                Con.Open();
            }
        }

        /// <summary>
        /// هذه الدالة تقوم بإغلاق الاتصال بقاعدة البيانات
        /// </summary>
        public void CloseCon()
        {
            if (Con.State == ConnectionState.Open)
            {
                Con.Close();
            }
        }

        public void FilllComboBox(ComboBox Combo, string TableName, string ColName, string ColValue)
        {
            try
            {
            string str = "select "+ColName+","+ColValue+" from "+TableName+"";
            DataTable t = QuaryValue(str);
            Combo.DataSource = t;
            Combo.DisplayMember = ColName;
            Combo.ValueMember = ColValue;
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }
    }
}
