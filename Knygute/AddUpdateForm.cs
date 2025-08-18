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
        private int? currentId = null;
        private bool isEdit = false; //tracks if the form is in edit mode
        public AddUpdateForm()
        {
            InitializeComponent();
        }
        // Constructor for Edit mode
        public AddUpdateForm(int id, string fullName, string phone, string dob)
        {
            InitializeComponent();

            isEdit = true;

            currentId = id;
            textBox1.Text = fullName;
            textBox2.Text = phone;
            textBox3.Text = dob;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = DatabaseConnection.GetConnection();
            SqlCommand cmd;

            if (currentId.HasValue) // edit mode
            {
                cmd = new SqlCommand("Book.dbo.sp_UpdateTextBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", currentId.Value);
                cmd.Parameters.AddWithValue("@Full_Name", textBox1.Text);
                cmd.Parameters.AddWithValue("@Phone_Number", textBox2.Text);
                cmd.Parameters.AddWithValue("@Date_of_Birth", DateTime.Parse(textBox3.Text));
            }
            else // add mode
            {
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
