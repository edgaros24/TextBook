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


namespace Knygute
{
    public partial class AddUpdateForm: Form
    {
        public bool IsEdit { get; set; } = false;
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DOB { get; set; }
        public AddUpdateForm()
        {
            InitializeComponent();
            this.Load += AddUpdateForm_Load;
        }
        private void AddUpdateForm_Load(object sender, EventArgs e)
        {
            if (IsEdit)
            {
                textBox1.Text = FullName;
                textBox2.Text = Phone;
                textBox3.Text = DOB;
            }
        }

        public static void ShowForm(bool isEdit, string fullName = "", string phone = "", string dob = "", object id = null)
        {
            using (AddUpdateForm form = new AddUpdateForm()) { 
                form.IsEdit = isEdit;
                form.FullName = fullName;
                form.Phone = phone;
                form.DOB = dob;
                form.Tag = id;

                form.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = DatabaseConnection.GetConnection();
            SqlCommand cmd;

            if (IsEdit)
            {
                // Update existing user
                cmd = new SqlCommand("Book.dbo.sp_UpdateTextBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", this.Tag);
                cmd.Parameters.AddWithValue("@Full_Name", textBox1.Text);
                cmd.Parameters.AddWithValue("@Phone_Number", textBox2.Text);
                cmd.Parameters.AddWithValue("@Date_of_Birth", DateTime.Parse(textBox3.Text));
            }
            else
            {
                // Add new user
                cmd = new SqlCommand("Book.dbo.sp_AddToTextBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Full_Name", textBox1.Text);
                cmd.Parameters.AddWithValue("@Phone_Number", textBox2.Text);
                cmd.Parameters.AddWithValue("@Date_of_Birth", DateTime.Parse(textBox3.Text));
            }

            cmd.ExecuteNonQuery();

            MessageBox.Show("Operation successful", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
