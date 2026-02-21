using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace APP_R_ARTISAN
{
    public partial class LOGIN : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename=D:\TP L2\tp csharp\APP R-ARTISAN\APP R-ARTISAN\Database1.mdf;Integrated Security = True");
        public LOGIN()
        {
            InitializeComponent();

        }

        private void LOGIN_Load(object sender, EventArgs e)
        {

        }

        private void labconnect_Click(object sender, EventArgs e)
        {
            if (login_Usern.Text == "" || login_Passw.Text == "")
            {
                erreur.Text = "Entrer votre identification d'administrateure !";
            }
            else
            {
                if (con.State == ConnectionState.Closed)
                {
                    try
                    {
                        erreur.Text = "";
                        con.Open();
                        string selectdata = "SELECT * FROM admin WHERE email = @email AND password = @password";
                        using (SqlCommand cmd = new SqlCommand(selectdata, con))
                        {
                            cmd.Parameters.AddWithValue("@email", login_Usern.Text.Trim());
                            cmd.Parameters.AddWithValue("@password", login_Passw.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                suc.Text = "loging succesfully";
                                Form1 mf = new Form1();
                                mf.Show();
                                this.Hide();
                            }
                            else
                            {
                                erreur.Text = "incorect username / password";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        erreur.Text = "erreur de connexion" + ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
        }

        private void login_Passw_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
