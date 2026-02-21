using Microsoft.Data.SqlClient;
using PdfSharp.Pdf.Content.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_R_ARTISAN
{
    public partial class ajoutnationnal : Form
    {
        private readonly string Con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Database1.mdf\";Integrated Security=True";
        private string id;
        private ajoutartisan parentForm;
        public ajoutnationnal(ajoutartisan aj)
        {
            InitializeComponent();
            id = aj.ValeurId;
            parentForm = aj;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {

                    connection.Open();
                    string sql = "UPDATE artisan SET hierarchie = @hierarchie, nbe = @nbe, compta = @compta, sect = @sect, metiersect = @metiersect, lieuexerc = @lieuexerc WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@hierarchie", hierarchie.Text);
                        cmd.Parameters.AddWithValue("@nbe", nbempl.Value);
                        cmd.Parameters.AddWithValue("@compta", fichecomptable.Text);
                        cmd.Parameters.AddWithValue("@sect", secteure.Text);
                        cmd.Parameters.AddWithValue("@metiersect", metier.Text);
                        cmd.Parameters.AddWithValue("@lieuexerc", lieuexercice.Text);
                        cmd.Parameters.AddWithValue("@Id", id); // Valeur récupérée depuis ton UserControl ou autre

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("un(e) ARTISAN a été enregistrer " +
                        "veuillez metre à joure votre liste poure voire le nouveau artisan .");
                    ajoutartisan.GenererFicheArtisanatPDF();// Appel direct
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exeption :" + ex.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
