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
        private string oldFullName, oldPhone, oldDOB;
        private bool isEdit = false; //tracks if the form is in edit mode
        public AddUpdateForm()
        {
            InitializeComponent();
        }
        // Constructor for Edit mode
        public AddUpdateForm(string fullName, string phone, string dob)
        {
            InitializeComponent();

            isEdit = true;

            oldFullName = fullName;
            oldPhone = phone;
            oldDOB = dob;

            textBox1.Text = fullName;
            textBox2.Text = phone;
            textBox3.Text = dob;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                SqlCommand cmd;

                if (isEdit)
                {
                    // Update existing user
                    cmd = new SqlCommand("Book.dbo.sp_UpdateTextBook", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OldFullName", oldFullName);
                    cmd.Parameters.AddWithValue("@OldPhone", oldPhone);
                    cmd.Parameters.AddWithValue("@OldDOB", DateTime.Parse(oldDOB));

                    cmd.Parameters.AddWithValue("@NewFullName", textBox1.Text);
                    cmd.Parameters.AddWithValue("@NewPhone", textBox2.Text);
                    cmd.Parameters.AddWithValue("@NewDOB", DateTime.Parse(textBox3.Text));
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
                conn.Close();
            }

            MessageBox.Show("Operation successful", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
