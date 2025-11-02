using MySql.Data.MySqlClient;
using System;
using System.Net;
using System.Windows.Forms;

namespace Assetsystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }




        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;user id=root;password=;database=assetsystem;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("✅ Connection successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Connection failed:\n" + ex.Message);
                }
            }
        }


        private void btnAddAsset_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;user id=root;password=;database=assetsystem;";

            string query = @"INSERT INTO assetsystem (asset_name, purchase_date, notes)
                     VALUES (@name, @date, @notes);";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", txtAssetName.Text);
                cmd.Parameters.AddWithValue("@date", dtpPurchaseDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ Asset added successfully!");

                    // Optional: clear inputs
                    txtAssetName.Clear();
                    txtNotes.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error adding asset:\n" + ex.Message);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

