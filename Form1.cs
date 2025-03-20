using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormCrudSql
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-JE2CGHI0;Initial Catalog=crudsqlform;Integrated Security=True;Trust Server Certificate=True");

        private void button1_Click(object sender, EventArgs e)
        {
           
            con.Open();

            int productId;
            if (int.TryParse(textBox1.Text, out productId))
            {
                string itemName = textBox2.Text;
                string design = textBox3.Text;
                string color = comboBox1.Text;

                SqlCommand command = new SqlCommand("INSERT INTO ProductInfo (ProductID, ItemName, Design, Color, InsertDate) VALUES (@ProductID, @ItemName, @Design, @Color, GETDATE())", con); // GETDATE() for InsertDate

                command.Parameters.AddWithValue("@ProductID", productId);
                command.Parameters.AddWithValue("@ItemName", itemName);
                command.Parameters.AddWithValue("@Design", design);
                command.Parameters.AddWithValue("@Color", color);


                command.ExecuteNonQuery();
                MessageBox.Show("Successfully Inserted.");
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric value for Product ID.");
            }

            con.Close();
            BindData();
        }
        void BindData()
        {
            SqlCommand command = new SqlCommand("select * from ProductInfo", con);
            SqlDataAdapter sd = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;  
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-JE2CGHI0;Initial Catalog=crudsqlform;Integrated Security=True;Trust Server Certificate=True");
            con.Open();

            int productId;
            if (int.TryParse(textBox1.Text, out productId))
            {
                string itemName = textBox2.Text;
                string design = textBox3.Text;
                string color = comboBox1.Text;


                SqlCommand command = new SqlCommand("UPDATE ProductInfo SET ItemName = @ItemName, Design = @Design, Color = @Color, UpdateDate = GETDATE() WHERE ProductID = @ProductID", con); // GETDATE() for UpdateDate

                command.Parameters.AddWithValue("@ProductID", productId);
                command.Parameters.AddWithValue("@ItemName", itemName);
                command.Parameters.AddWithValue("@Design", design);
                command.Parameters.AddWithValue("@Color", color);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product updated successfully.");
                }
                else
                {
                    MessageBox.Show("Product with ID " + productId + " not found.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric value for Product ID.");
            }

            con.Close();
            BindData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int productId = -1; // Initialize to an invalid value

            
            if (dataGridView1.SelectedRows.Count > 0) 
            {
                productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value); 
            }
            
            else if (int.TryParse(textBox1.Text, out productId))
            {
                
            }
            else
            {
                MessageBox.Show("Please select a product from the grid or enter a valid Product ID.");
                return; 
            }

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-JE2CGHI0;Initial Catalog=crudsqlform;Integrated Security=True;Trust Server Certificate=True");
            con.Open();

            // Check if the ProductID exists
            SqlCommand checkCommand = new SqlCommand("SELECT COUNT(*) FROM ProductInfo WHERE ProductID = @ProductID", con);
            checkCommand.Parameters.AddWithValue("@ProductID", productId);
            int count = (int)checkCommand.ExecuteScalar();

            if (count > 0)
            {
                // ProductID exists, show confirmation dialog
                DialogResult result = MessageBox.Show("Are you sure you want to delete Product ID " + productId + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Insert into DeletedRecords
                    SqlCommand insertDeleted = new SqlCommand("INSERT INTO DeletedRecords (ProductID, ItemName, Design, Color, InsertDate, DeletionDate) SELECT ProductID, ItemName, Design, Color, InsertDate, GETDATE() FROM ProductInfo WHERE ProductID = @ProductID", con);
                    insertDeleted.Parameters.AddWithValue("@ProductID", productId);
                    insertDeleted.ExecuteNonQuery();

                    // Delete from ProductInfo
                    SqlCommand deleteCommand = new SqlCommand("DELETE FROM ProductInfo WHERE ProductID = @ProductID", con);
                    deleteCommand.Parameters.AddWithValue("@ProductID", productId);
                    deleteCommand.ExecuteNonQuery();

                    MessageBox.Show("Product deleted successfully.");
                }
            }
            else
            {
                // ProductID does not exist
                MessageBox.Show("Product with ID " + productId + " does not exist.");
            }

            con.Close();
            BindData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox1.SelectedIndex = -1; 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-JE2CGHI0;Initial Catalog=crudsqlform;Integrated Security=True;Trust Server Certificate=True");
            con.Open();

            // Get the last deleted record
            SqlCommand recoverCommand = new SqlCommand("SELECT TOP 1 ProductID, ItemName, Design, Color, InsertDate FROM DeletedRecords ORDER BY DeletionDate DESC", con);
            SqlDataReader reader = recoverCommand.ExecuteReader();

            if (reader.Read())
            {
                int productId = reader.GetInt32(0);
                string itemName = reader.GetString(1);
                string design = reader.GetString(2);
                string color = reader.GetString(3);
                DateTime insertDate = reader.GetDateTime(4);

                reader.Close();

                // Insert back into ProductInfo
                SqlCommand insertCommand = new SqlCommand("INSERT INTO ProductInfo (ProductID, ItemName, Design, Color, InsertDate) VALUES (@ProductID, @ItemName, @Design, @Color, @InsertDate)", con);
                insertCommand.Parameters.AddWithValue("@ProductID", productId);
                insertCommand.Parameters.AddWithValue("@ItemName", itemName);
                insertCommand.Parameters.AddWithValue("@Design", design);
                insertCommand.Parameters.AddWithValue("@Color", color);
                insertCommand.Parameters.AddWithValue("@InsertDate", insertDate);
                insertCommand.ExecuteNonQuery();

                // Delete from DeletedRecords
                SqlCommand deleteDeleted = new SqlCommand("DELETE FROM DeletedRecords WHERE ProductID = @ProductID", con);
                deleteDeleted.Parameters.AddWithValue("@ProductID", productId);
                deleteDeleted.ExecuteNonQuery();

                MessageBox.Show("Last deleted product recovered.");
            }
            else
            {
                reader.Close();
                MessageBox.Show("No deleted products found.");
            }

            con.Close();
            BindData();
        }
    }
}
