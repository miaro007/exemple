using Guna.Charts.Interfaces;
using Guna.Charts.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static APP_R_ARTISAN.RepertoireConnection;

namespace APP_R_ARTISAN
{
    public partial class StatistiqueForm : UserControl
    {
        public StatistiqueForm()
        {
            InitializeComponent();
            ArtisanEvents.ArtisanDataChanged += LoadTotal;
            LoadTotal();
            ArtisanEvents.ArtisanDataChanged += MettreAJourGraphique;
            MettreAJourGraphique();
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }
        //total des artisan
        public void LoadTotal()
        {
            int total = new RepertoireConnection().GetTotalArtisans();
            int totalHomme = new RepertoireConnection().GetTotalArtisansHomme();
            int totalFemme = new RepertoireConnection().GetTotalArtisansFemme();
            labtotal.Text = total.ToString();
            labhomme.Text = totalHomme.ToString();
            labfemme.Text = totalFemme.ToString();

            int totalBois = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Bois et Divers");
            labBois.Text = totalBois.ToString();

            int totalmetau = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Metaux et travail des metaux");
            labmetaux.Text = totalmetau.ToString();

            int totalbijou = new RepertoireConnection().GetTotalArtisansHommeParCategorie("pierre et bijouterie");
            labpiere.Text = totalbijou.ToString();

            int totaltext = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Textile et habillement");
            labtextill.Text = totaltext.ToString();

            int totalamenag = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Amenagement de l'Habitat");
            labamenage.Text = totalamenag.ToString();

            int totalfibre = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Fibres Vegetales");
            labfibre.Text = totalfibre.ToString();

            int totaldivers = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Divers Animal");
            labdivers.Text = totaldivers.ToString();

            int totalagro = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Agro-Alimentaire et Alimentaire");
            labagroaliment.Text = totalagro.ToString();

            int totalcops = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Coprs gras et Hygyennes");
            labcopsgras.Text = totalcops.ToString();

            int totalphoto = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Photograhie,Peinture et art graphique");
            labphoto.Text = totalphoto.ToString();

            int totalcult = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Cultures et Loisir");
            labculture.Text = totalcult.ToString();

            int totalmicro = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Micro -mecanique,Electronique,Informatique,Froid et éléctrotechnique");
            labmicromec.Text = totalmicro.ToString();

            int totalsoi = new RepertoireConnection().GetTotalArtisansHommeParCategorie("La Soie");
            lablasoi.Text = totalsoi.ToString();

            int totalautre = new RepertoireConnection().GetTotalArtisansHommeParCategorie("Autre");
            labautre.Text = totalautre.ToString();
            //nifstat
            int totalnifstat0 = new RepertoireConnection().GetTotalArtisansNifstat0();
            nifnon.Text =totalnifstat0.ToString();

            int totalnifstat = new RepertoireConnection().GetTotalArtisansNifstat();
            nifoui.Text = totalnifstat.ToString();
            //district
            // Liste des districts ciblés
            var districts = new List<string>
        {
            "Ambalavao", "Ambohimahasoa", "Fianarantsoa 1",
            "Ikalamavony", "Isandra", "Lalangina", "Vohibato"
        };

            // Instance de connexion
            var rc = new RepertoireConnection();

            // Dictionnaire pour lier chaque district à son label UI
            var labelsParDistrict = new Dictionary<string, Label>
                {
                    { "Ambalavao", labAmbalavao },
                    { "Ambohimahasoa", labAmbohimahasoa },
                    { "Fianarantsoa 1", labFianarantsoa },
                    { "Ikalamavony", labIkalamavony },
                    { "Isandra", labIsandra },
                    { "Lalangina", labLalangina },
                    { "Vohibato", labVohibato }
                };

            // Boucle sur chaque district
            foreach (var district in districts)
            {
                int totale = rc.GetTotalArtisansParDistrict(district);
                if (labelsParDistrict.ContainsKey(district))
                {
                    labelsParDistrict[district].Text = totale.ToString();
                }
            }

            labautre.Text = totalautre.ToString();
        }
        private void StatistiqueForm_Load(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaChart1_Load(object sender, EventArgs e)
        {
            affichegraphepoint();
        }
        private void affichegraphepoint()
        {
            // 2. Créer le dataset de type ligne
            var lineDataset = new GunaLineDataset();
            lineDataset.Label = "Filiere";
            lineDataset.FillColor = Color.FromArgb(100, Color.SteelBlue); // zone sous la ligne
            lineDataset.BorderColor = Color.SteelBlue;                    // couleur de la ligne
            lineDataset.PointRadius = 4;                                  // taille des points
            lineDataset.BorderWidth = 2;

            // 3. Ajouter les points de données
            lineDataset.DataPoints.Add("Bois", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Bois et Divers"));
            lineDataset.DataPoints.Add("Métaux", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Metaux et travail des metaux"));
            lineDataset.DataPoints.Add("Bijouterie", new RepertoireConnection().GetTotalArtisansHommeParCategorie("pierre et bijouterie"));
            lineDataset.DataPoints.Add("Textile", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Textile et habillement"));
            lineDataset.DataPoints.Add("Habitat", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Amenagement de l'Habitat"));
            lineDataset.DataPoints.Add("Fibres", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Fibres Vegetales"));
            lineDataset.DataPoints.Add("Animal", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Divers Animal"));
            lineDataset.DataPoints.Add("Agro", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Agro-Alimentaire et Alimentaire"));
            lineDataset.DataPoints.Add("Hygiène", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Coprs gras et Hygyennes"));
            lineDataset.DataPoints.Add("Art Graphique", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Photograhie,Peinture et art graphique"));
            lineDataset.DataPoints.Add("Loisir", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Cultures et Loisir"));
            lineDataset.DataPoints.Add("Microtech", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Micro -mecanique,Electronique,Informatique,Froid et éléctrotechnique"));
            lineDataset.DataPoints.Add("Soie", new RepertoireConnection().GetTotalArtisansHommeParCategorie("La Soie"));
            lineDataset.DataPoints.Add("Autre", new RepertoireConnection().GetTotalArtisansHommeParCategorie("Autre"));

            // 4. Ajouter le dataset au graphique
            grapheline.Datasets.Add(lineDataset);

            // 5. Mettre à jour l'affichage
            grapheline.Update();

        }
        private void MettreAJourGraphique()
        {
            grapheline.Datasets.Clear();
            affichegraphepoint();
            AfficherDiagrammeEnBarres();
        }
        private void pieguna_Load(object sender, EventArgs e)
        {
            AfficherDiagrammeEnBarres();
        }
        private void AfficherDiagrammeEnBarres()
        {
            // Nettoyage du graphique
            batton.Datasets.Clear();
            batton.Title.Text = "Répartition des artisans par district";
            batton.YAxes.GridLines.Display = false;
            batton.XAxes.GridLines.Display = false;
            batton.Legend.Display = false;
            batton.BackColor = Color.Transparent;

            // Création du dataset en barres
            var barDataset = new GunaBarDataset
            {
                Label = "Artisans par district",
            };

            // Couleurs personnalisées (optionnel)
            var couleurs = new List<Color>
    {
        Color.CornflowerBlue, Color.Gray, Color.Green, Color.Gold,
        Color.Pink, Color.MediumPurple, Color.LightSkyBlue, Color.Red,
        Color.Cyan, Color.Orange, Color.LightCoral, Color.Plum,
        Color.LightBlue, Color.LightPink
    };

            var rc = new RepertoireConnection();
            var data = rc.GetTotalArtisansParDistrict();

            int i = 0;
            foreach (var item in data)
            {
                barDataset.DataPoints.Add(item.Key, item.Value);
                // Appliquer une couleur si tu veux varier
                if (i < couleurs.Count)
                    barDataset.BorderColors.Add(couleurs[i]);
                else
                    barDataset.BorderColors.Add(couleurs[i]);
                i++;
            }

            // Ajout au graphique et mise à jour
            batton.Datasets.Add(barDataset);
            batton.Update();
        }


    }
}

