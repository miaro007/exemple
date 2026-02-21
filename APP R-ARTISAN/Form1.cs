using APP_R_ARTISAN;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static APP_R_ARTISAN.RepertoireConnection;


namespace APP_R_ARTISAN
{
    public partial class Form1 : Form
    {
        private readonly string Con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Database1.mdf\";Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
            ReadClient();
            panel2.Controls.Add(ajoutartisan1);
            panel2.Controls.Add(statistiqueForm1);
            panel2.Controls.Add(acceuil1);

            ajoutartisan1.Visible = false;
            panel3.Visible = false;
            statistiqueForm1.Visible = false;
            acceuil1.Visible = true;

            txttitre.Visible = true;
            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = false;

            dgvList.ColumnHeadersHeight = 35;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void listeArtisan1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            SwitchTo(ajoutartisan1);
            txttitre.Visible = false;
            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = true;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ajoutartisan1.Visible = false;
            statistiqueForm1.Visible = false;
            panel3.Visible = true;
            txttitre.Visible = false;
            txt1.Visible = false;
            txt2.Visible = true;
            txt3.Visible = false;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SwitchTo(statistiqueForm1);
            txttitre.Visible = false;
            txt1.Visible = true;
            txt2.Visible = false;
            txt3.Visible = false;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void ajoutartisan1_Load(object sender, EventArgs e)
        {

        }
        //affichage sur le liste
        public void ReadClient()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Id");
            dt.Columns.Add("NetP");
            dt.Columns.Add("DateNaisse");
            dt.Columns.Add("sexe");
            dt.Columns.Add("lieunaiss");
            dt.Columns.Add("Adresse");
            dt.Columns.Add("QetC");
            dt.Columns.Add("ContetMail");
            dt.Columns.Add("Cin");
            dt.Columns.Add("IMpro");
            dt.Columns.Add("NIFstat");
            dt.Columns.Add("GrpetAsso");
            dt.Columns.Add("Filiere");
            dt.Columns.Add("Metier");
            dt.Columns.Add("Debut");
            dt.Columns.Add("lieuVente");
            dt.Columns.Add("MatPrem");
            dt.Columns.Add("Blem");
            dt.Columns.Add("Region");
            dt.Columns.Add("DateRecens");
            dt.Columns.Add("ProduitFini");
            dt.Columns.Add("district");
            dt.Columns.Add("debutnifstat");
            dt.Columns.Add("sourcematiere");


            var repertoire = new RepertoireConnection();
            var clients = repertoire.GetARTgs();

            foreach (var connect in clients)
            {
                var row = dt.NewRow();


                row["Id"] = connect.Id;
                row["NetP"] = connect.NetP;
                row["DateNaisse"] = connect.DateNaisse;
                row["sexe"] = connect.sexe;
                row["lieunaiss"] = connect.lieunaisse;
                row["Adresse"] = connect.Adresse;
                row["QetC"] = connect.QetC;
                row["ContetMail"] = connect.ContetMail;
                row["Cin"] = connect.Cin;
                row["IMpro"] = connect.IMpro;
                row["NIFstat"] = connect.NIFstat;
                row["GrpetAsso"] = connect.GrpetAsso;
                row["Filiere"] = connect.Filiere;
                row["Metier"] = connect.Metier;
                row["Debut"] = connect.Debut;
                row["lieuVente"] = connect.lieuVente;
                row["MatPrem"] = connect.MatPrem;
                row["Blem"] = connect.Blem;
                row["Region"] = connect.Region;
                row["DateRecens"] = connect.DateRecens;
                row["ProduitFini"] = connect.ProduitFini;
                row["district"] = connect.district;
                row["debutnifstat"] = connect.debutnif;
                row["sourcematiere"] = connect.sourcemat;

                dt.Rows.Add(row);
            }

            this.dgvList.DataSource = dt;
        }
        public void SwitchTo(UserControl control)
        {
            foreach (Control c in panel2.Controls)
                c.Visible = false;

            control.Visible = true;
        }
        private void guna2Button5_Click_1(object sender, EventArgs e)
        {
            if (dgvList.SelectedRows.Count == 0) return;

            var val = dgvList.SelectedRows[0].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(val)) return;

            if (!int.TryParse(val, out int clientId)) return;

            var repo = new RepertoireConnection();
            var artisan = repo.GetARTg(clientId);
            if (artisan == null)
            {
                MessageBox.Show("Artisan introuvable.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Si tout est OK, injecte les données et affiche
            ajoutartisan1.modifierartisan(artisan);
            SwitchTo(ajoutartisan1);

        }

        //code du supretion
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (dgvList.SelectedRows.Count == 0) return;

            var val = dgvList.SelectedRows[0].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(val)) return;

            if (!int.TryParse(val, out int clientId)) return;

            DialogResult result = MessageBox.Show(
            "Souhaitez-vous suprimer cette information ??",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                MessageBox.Show("Action annulée.");
                return;
            }

            var repo = new RepertoireConnection();
            repo.SupretionArtisan(clientId);

            ArtisanEvents.NotifyArtisanChanged(); // ça va déclencher LoadTotal() indirectement

            MessageBox.Show("Suppretion reussie...");
        }

        private void guna2Button6_Click_1(object sender, EventArgs e)
        {
            ReadClient();
        }
        // code du recherche
        private void recherche(object sender, EventArgs e)
        {
            string recherche = txtRecherche.Text.Trim().ToLower();

            CurrencyManager cm = (CurrencyManager)BindingContext[dgvList.DataSource];
            cm.SuspendBinding();  //  Suspend la gestion de devise

            foreach (DataGridViewRow row in dgvList.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = false;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(recherche))
                    {
                        visible = true;
                        break;
                    }
                }

                row.Visible = visible;
            }

            cm.ResumeBinding();  //  Reprend la gestion une fois fini
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            SwitchTo(acceuil1);
            txttitre.Visible = true;
            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = false;
        }
    }
}

