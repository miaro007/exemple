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
    public partial class ListeArtisan : UserControl
    {
        public ListeArtisan()
        {
            InitializeComponent();
            ReadClient();
        }
        public void ReadClient()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Id");
            dt.Columns.Add("NetP");
            dt.Columns.Add("DateNaisse");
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

            this.dgvArtisan.DataSource = dt;
        }

        private void ListeArtisan_Load(object sender, EventArgs e)
        {
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ReadClient();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
           
        }
    }
}
