using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters;
using TheArtOfDevHtmlRenderer.Adapters.Entities;
using static APP_R_ARTISAN.RepertoireConnection;

namespace APP_R_ARTISAN
{
    public partial class ajoutartisan : UserControl
    {
        public ajoutartisan()
        {
            InitializeComponent();
            regioncombo.DropDownStyle = ComboBoxStyle.DropDownList;
            sexecombo.DropDownStyle = ComboBoxStyle.DropDownList;
            Filierecombo.DropDownStyle = ComboBoxStyle.DropDownList;

        }


        private void ajoutartisan_Load(object sender, EventArgs e)
        {

        }
        //Modiffier
        private int artId = 0;
        //recuperation pour la fiche national
        public string ValeurId
        {
            get { return labId.Text; }
        }
        public void modifierartisan(ARTgs newartisan)
        {
            this.labId.Text = newartisan.Id.ToString();
            this.NetP.Text = newartisan.NetP;
            this.Datenaiss.Text = newartisan.DateNaisse;
            this.Adressetxt.Text = newartisan.Adresse;
            this.communetxt.Text = newartisan.QetC;
            this.contacttxt.Text = newartisan.ContetMail;
            this.cintxt.Text = newartisan.Cin.ToString();
            this.improtxt.Text = newartisan.IMpro;
            this.nifstattxt.Text = newartisan.NIFstat;
            this.grptxt.Text = newartisan.GrpetAsso;
            this.Filierecombo.Text = newartisan.Filiere;
            this.Metiercombo.Text = newartisan.Metier;
            this.datedebut.Text = newartisan.Debut;
            this.lieudeventetxt.Text = newartisan.lieuVente;
            this.matierepremtxt.Text = newartisan.Metier;
            this.Problrmetxt.Text = newartisan.Blem;
            this.regioncombo.Text = newartisan.Region;
            this.daterecens.Text = newartisan.DateRecens;
            this.produitfinitxt.Text = newartisan.ProduitFini;
            this.sexecombo.Text = newartisan.sexe;
            this.lieunaissetxt.Text = newartisan.lieunaisse;

            this.district.Text = newartisan.district;
            this.datedebutnif.Text = newartisan.debutnif;
            this.sourcemat.Text = newartisan.sourcemat;

            this.artId = newartisan.Id;

        }
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            ARTgs newartisan = new ARTgs();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        //ajout
        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(NetP.Text) ||
                string.IsNullOrWhiteSpace(Datenaiss.Text) ||
                string.IsNullOrWhiteSpace(Adressetxt.Text) ||
                string.IsNullOrWhiteSpace(communetxt.Text) ||
                string.IsNullOrWhiteSpace(contacttxt.Text) ||
                string.IsNullOrWhiteSpace(cintxt.Text) ||
                string.IsNullOrWhiteSpace(improtxt.Text) ||
                string.IsNullOrWhiteSpace(grptxt.Text) ||
                string.IsNullOrWhiteSpace(Filierecombo.Text) ||
                string.IsNullOrWhiteSpace(Metiercombo.Text) ||
                string.IsNullOrWhiteSpace(datedebut.Text) ||
                string.IsNullOrWhiteSpace(lieudeventetxt.Text) ||
                string.IsNullOrWhiteSpace(matierepremtxt.Text) ||
                string.IsNullOrWhiteSpace(Problrmetxt.Text) ||
                string.IsNullOrWhiteSpace(regioncombo.Text) ||
                string.IsNullOrWhiteSpace(daterecens.Text) ||
                string.IsNullOrWhiteSpace(produitfinitxt.Text) ||
                string.IsNullOrWhiteSpace(sexecombo.Text) ||
                string.IsNullOrWhiteSpace(district.Text) ||
                string.IsNullOrWhiteSpace(datedebutnif.Text) ||
                string.IsNullOrWhiteSpace(sourcemat.Text) ||
                string.IsNullOrWhiteSpace(lieunaissetxt.Text))
            {
                MessageBox.Show("tout les champs doit être remplit pour faire une enregistrement !.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {

                ARTgs newartisan = new ARTgs();

                newartisan.Id = this.artId;
                newartisan.NetP = this.NetP.Text;
                newartisan.DateNaisse = this.Datenaiss.Text;
                newartisan.Adresse = this.Adressetxt.Text;
                newartisan.QetC = this.communetxt.Text;
                newartisan.ContetMail = this.contacttxt.Text;
                newartisan.Cin = decimal.Parse(this.cintxt.Text);
                newartisan.IMpro = this.improtxt.Text;
                newartisan.NIFstat = this.nifstattxt.Text;
                newartisan.GrpetAsso = this.grptxt.Text;
                newartisan.Filiere = this.Filierecombo.Text;
                newartisan.Metier = this.Metiercombo.Text;
                newartisan.Debut = this.datedebut.Text;
                newartisan.lieuVente = this.lieudeventetxt.Text;
                newartisan.MatPrem = this.matierepremtxt.Text;
                newartisan.Blem = this.Problrmetxt.Text;
                newartisan.Region = this.regioncombo.Text;
                newartisan.DateRecens = this.daterecens.Text;
                newartisan.ProduitFini = this.produitfinitxt.Text;
                newartisan.sexe = this.sexecombo.Text;
                newartisan.lieunaisse = this.lieunaissetxt.Text;

                newartisan.district = this.district.Text;
                newartisan.debutnif = this.datedebutnif.Text;
                newartisan.sourcemat = this.sourcemat.Text;

                var repo = new RepertoireConnection();

                if (newartisan.Id == 0)
                {
                    repo.CreateArtisan(newartisan);
                    vidation();
                    ArtisanEvents.NotifyArtisanChanged();

                }
                else
                {
                    repo.ModificationArtisan(newartisan);
                    vidation();
                    ArtisanEvents.NotifyArtisanChanged();
                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Souhaitez-vous annuler l'enregistrement  ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
);

            if (result != DialogResult.Yes)
            {
                MessageBox.Show("Action annulée.");
                return;
            }
            vidation();
        }
        private void vidation()
        {
            this.labId.Text = "ID :";
            this.NetP.Text = "";
            this.Datenaiss.Text = "";
            this.Adressetxt.Text = "";
            this.communetxt.Text = "";
            this.contacttxt.Text = "";
            this.cintxt.Text = "";
            this.improtxt.Text = "";
            this.nifstattxt.Text = "";
            this.grptxt.Text = "";
            this.Filierecombo.Text = null;
            this.Metiercombo.Text = null;
            this.datedebut.Text = "";
            this.lieudeventetxt.Text = "";
            this.matierepremtxt.Text = "";
            this.Problrmetxt.Text = "";
            this.regioncombo.Text = null;
            this.daterecens.Text = "";
            this.produitfinitxt.Text = "";
            this.lieunaissetxt.Text = "";
            this.sexecombo.Text = null;

            this.datedebutnif.Text = "";
            this.district.Text = null;
            this.sourcemat.Text = null;
            this.artId = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }
        //fangalana ny donner rehetra ao anaty champ de text
        private ARTgs RecupererArtisanDepuisFormulaire()
        {
            return new ARTgs
            {
                NetP = this.NetP.Text,
                DateNaisse = this.Datenaiss.Text,
                Adresse = this.Adressetxt.Text,
                QetC = this.communetxt.Text,
                ContetMail = this.contacttxt.Text,
                Cin = Convert.ToDecimal(this.cintxt.Text),
                IMpro = this.improtxt.Text,
                NIFstat = this.nifstattxt.Text,
                GrpetAsso = this.grptxt.Text,
                Filiere = this.Filierecombo.Text,
                Metier = this.Metiercombo.Text,
                Debut = this.datedebut.Text,
                lieuVente = this.lieudeventetxt.Text,
                ProduitFini = this.produitfinitxt.Text,
                MatPrem = this.matierepremtxt.Text,
                Blem = this.Problrmetxt.Text,
                Region = this.regioncombo.Text,
                DateRecens = this.daterecens.Text,
                sexe = this.sexecombo.Text,
                lieunaisse = this.lieunaissetxt.Text,

                district = this.district.Text,
                debutnif = this.datedebutnif.Text,
                sourcemat = this.sourcemat.Text
            };
        }
        //design du pdf
        public static void GenererPDFArtisan(ARTgs artisan)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Fiche Artisan";
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titreFont = new XFont("Arial", 16);
            XFont sectionFont = new XFont("Arial", 12);
            XFont contenuFont = new XFont("Arial", 10);

            int x = 40, y = 40, largeur = (int)page.Width - 80;

            // 🔷 Logos
            string logoGauche = "D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Image\\MTA_COULEUR-1.png";
            string logoDroite = "D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Image\\logo-normal.jpg";

            if (File.Exists(logoGauche))
                gfx.DrawImage(XImage.FromFile(logoGauche), x, y, 80, 80);
            if (File.Exists(logoDroite))
            {
                double centerLogoX = page.Width / 2 - 65; // centré pour une image de 130px
                gfx.DrawImage(XImage.FromFile(logoDroite), centerLogoX, y - 30, 130, 80);
            }

            // 🔴 Titre
            gfx.DrawString("FICHE DE RECENSEMENT", titreFont, XBrushes.Black, new XRect(page.Width - 250, y + 45, 200, 20), XStringFormats.TopLeft);
            y += 100;
            gfx.DrawString("RÉGION : " + artisan.Region, contenuFont, XBrushes.Black, page.Width - 200, y);

            // 🟩 Section I
            gfx.DrawString("I - IDENTIFICATION DE L'ARTISAN", sectionFont, XBrushes.Black, x, y);
            gfx.DrawString("(Mombamomba'ny Mpanao Asa tanana)", contenuFont, XBrushes.Black, x + 10, y + 15); y += 35;

            string[] section1 = {
            $"1) Nom et prénom / Anarana sy fanampiana : {artisan.NetP}",
            $"2) Date et lieu de naissance / Daty sy toerana nahaterahana : {artisan.DateNaisse} à {artisan.lieunaisse}",
            $"3) Adresse / Adiresy : {artisan.Adresse}",
            $"4) Fokontany et Commune / Fokontany sy Kaominina : {artisan.QetC}",
            $"5) Contact et mail / Laharan-tariby sy mailaka : {artisan.ContetMail}",
            $"6) CIN / Kara-panondro : {artisan.Cin}",
            $"7) Numéro carte professionnelle / Laharana kata maha : {artisan.IMpro}",
            $"8) Numéro statistique et NIF / Laharana antotra sy heta : {artisan.NIFstat}",
            $"Groupement / Fikambanana : {artisan.GrpetAsso}"
        };

            foreach (var champ in section1)
            {
                gfx.DrawString(champ, contenuFont, XBrushes.Black, x, y);
                y += 15;
                gfx.DrawLine(XPens.Black, x, y, x + largeur, y);
                y += 20;
            }

            // 🟦 Section II
            gfx.DrawString("II - SECTEUR D'ACTIVITÉ", sectionFont, XBrushes.Black, x, y);
            gfx.DrawString("(Asa tanana tanaderahana)", contenuFont, XBrushes.Black, x + 10, y + 15); y += 35;

            string[] section2 = {
            $"FILIÈRE / Seham-pihariana : {artisan.Filiere}",
            $"MÉTIER / Asa : {artisan.Metier}",
            $"DÉBUT D'ACTIVITÉ / Fotoana nanombohana : {artisan.Debut}",
            $"PRODUITS FINIS / Vokatra : {artisan.ProduitFini}",
            $"LIEU DE VENTE / Toerana ivarotana : {artisan.lieuVente}",
            $"MATIÈRES PREMIÈRES / Akora fototra : {artisan.MatPrem}",
            $"PROBLÈMES RENCONTRÉS / Olana sedraina : {artisan.Blem}"
        };

            foreach (var champ in section2)
            {
                gfx.DrawString(champ, contenuFont, XBrushes.Black, x, y);
                y += 15;
                gfx.DrawLine(XPens.Black, x, y, x + largeur, y);
                y += 20;
            }

            // 📅 Footer
            gfx.DrawString($"Agent recenseur : ", contenuFont, XBrushes.Black, x, y);
            gfx.DrawString($"Date de recensement : {artisan.DateRecens}", contenuFont, XBrushes.Black, page.Width - 250, y);

            // 💾 Sauvegarde
            string tempPath = Path.Combine(Path.GetTempPath(), "FicheArtisanat_A4.pdf");
            document.Save(tempPath);

            // 📤 Ouvrir avec l’application par défaut
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        //pdf regionnal vide
        public static void pdfregionnalVide()
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Fiche Artisan";
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titreFont = new XFont("Arial", 16);
            XFont sectionFont = new XFont("Arial", 12);
            XFont contenuFont = new XFont("Arial", 10);

            int x = 40, y = 40, largeur = (int)page.Width - 80;

            // 🔷 Logos
            string logoGauche = "D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Image\\MTA_COULEUR-1.png";
            string logoDroite = "D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Image\\logo-normal.jpg";

            if (File.Exists(logoGauche))
                gfx.DrawImage(XImage.FromFile(logoGauche), x, y, 80, 80);
            if (File.Exists(logoDroite))
            {
                double centerLogoX = page.Width / 2 - 65;
                gfx.DrawImage(XImage.FromFile(logoDroite), centerLogoX, y - 30, 130, 80);
            }

            // 🔴 Titre
            gfx.DrawString("FICHE DE RECENSEMENT", titreFont, XBrushes.Black, new XRect(page.Width - 250, y + 45, 200, 20), XStringFormats.TopLeft);
            y += 100;
            gfx.DrawString("RÉGION : ........................................", contenuFont, XBrushes.Black, page.Width - 200, y);

            // 🟩 Section I
            gfx.DrawString("I - IDENTIFICATION DE L'ARTISAN", sectionFont, XBrushes.Black, x, y);
            gfx.DrawString("(Mombamomba'ny Mpanao Asa tanana)", contenuFont, XBrushes.Black, x + 10, y + 15); y += 35;

            string[] section1 = {
        "1) Nom et prénom / Anarana sy fanampiana : .....................................................",
        "2) Date et lieu de naissance / Daty sy toerana nahaterahana : .....................................................",
        "3) Adresse / Adiresy : .....................................................",
        "4) Fokontany et Commune / Fokontany sy Kaominina : .....................................................",
        "5) Contact et mail / Laharan-tariby sy mailaka : .....................................................",
        "6) CIN / Kara-panondro : .....................................................",
        "7) Numéro carte professionnelle / Laharana kata maha : .....................................................",
        "8) Numéro statistique et NIF / Laharana antotra sy heta : .....................................................",
        "Groupement / Fikambanana : ....................................................."
    };

            foreach (var champ in section1)
            {
                gfx.DrawString(champ, contenuFont, XBrushes.Black, x, y);
                y += 15;
                gfx.DrawLine(XPens.Black, x, y, x + largeur, y);
                y += 20;
            }

            // 🟦 Section II
            gfx.DrawString("II - SECTEUR D'ACTIVITÉ", sectionFont, XBrushes.Black, x, y);
            gfx.DrawString("(Asa tanana tanaderahana)", contenuFont, XBrushes.Black, x + 10, y + 15); y += 35;

            string[] section2 = {
        "FILIÈRE / Seham-pihariana : .....................................................",
        "MÉTIER / Asa : .....................................................",
        "DÉBUT D'ACTIVITÉ / Fotoana nanombohana : .....................................................",
        "PRODUITS FINIS / Vokatra : .....................................................",
        "LIEU DE VENTE / Toerana ivarotana : .....................................................",
        "MATIÈRES PREMIÈRES / Akora fototra : .....................................................",
        "PROBLÈMES RENCONTRÉS / Olana sedraina : ....................................................."
    };

            foreach (var champ in section2)
            {
                gfx.DrawString(champ, contenuFont, XBrushes.Black, x, y);
                y += 15;
                gfx.DrawLine(XPens.Black, x, y, x + largeur, y);
                y += 20;
            }

            // 📅 Footer
            gfx.DrawString("Agent recenseur : .....................................................", contenuFont, XBrushes.Black, x, y);
            gfx.DrawString("Date de recensement : ....../....../......", contenuFont, XBrushes.Black, page.Width - 250, y);

            // 💾 Sauvegarde
            //string filename = "Fiche_Artisan_Vide.pdf";
            //document.Save(filename);
            //Process.Start(new ProcessStartInfo(filename) { UseShellExecute = true });

            // 📂 Fichier temporaire
            string tempPath = Path.Combine(Path.GetTempPath(), "FicheArtisanat_A4.pdf");
            document.Save(tempPath);

            // 📤 Ouvrir avec l’application par défaut
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }


        //bouton imprimer en pdf regional
        private void guna2Button5_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(NetP.Text) ||
                string.IsNullOrWhiteSpace(Datenaiss.Text) ||
                string.IsNullOrWhiteSpace(Adressetxt.Text) ||
                string.IsNullOrWhiteSpace(communetxt.Text) ||
                string.IsNullOrWhiteSpace(contacttxt.Text) ||
                string.IsNullOrWhiteSpace(cintxt.Text) ||
                string.IsNullOrWhiteSpace(improtxt.Text) ||
                string.IsNullOrWhiteSpace(grptxt.Text) ||
                string.IsNullOrWhiteSpace(Filierecombo.Text) ||
                string.IsNullOrWhiteSpace(Metiercombo.Text) ||
                string.IsNullOrWhiteSpace(datedebut.Text) ||
                string.IsNullOrWhiteSpace(lieudeventetxt.Text) ||
                string.IsNullOrWhiteSpace(matierepremtxt.Text) ||
                string.IsNullOrWhiteSpace(Problrmetxt.Text) ||
                string.IsNullOrWhiteSpace(regioncombo.Text) ||
                string.IsNullOrWhiteSpace(daterecens.Text) ||
                string.IsNullOrWhiteSpace(produitfinitxt.Text) ||
                string.IsNullOrWhiteSpace(sexecombo.Text) ||
                string.IsNullOrWhiteSpace(lieunaissetxt.Text))
            {
                MessageBox.Show("tout les champs doit être remplit pour l'afficher dans le fiche !.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show(
                "Souhaitez-vous vraiment convertir en pdf cette information ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
               );

                if (result != DialogResult.Yes)
                {
                    MessageBox.Show("Annulation de convertion reussie .");
                    return;
                }


                var artisan = RecupererArtisanDepuisFormulaire();
                GenererPDFArtisan(artisan);
                vidation();
            }
        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void daterecens_ValueChanged(object sender, EventArgs e)
        {

        }
        private void regioncombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ton code ici
        }

        private void NetP_TextChanged(object sender, EventArgs e)
        {

        }

        private void NetP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Empêche la saisie
            }
        }

        //pdf nationnal
        public static void GenererFicheArtisanatPDF()
        {
            var doc = new PdfSharp.Pdf.PdfDocument();
            doc.Info.Title = "Fiche Artisanat";

            // 📐 Marges optimisées
            double margeGauche = 30;
            double margeDroite = PdfSharp.PageSizeConverter.ToSize(PdfSharp.PageSize.A4).Width - 30;
            double margeHaute = 30;
            double margeBasse = PdfSharp.PageSizeConverter.ToSize(PdfSharp.PageSize.A4).Height - 30;
            double y = margeHaute;

            // 🖋 Polices compactes
            var fontTitre = new XFont("Arial", 14);
            var fontSection = new XFont("Arial", 10);
            var fontTexte = new XFont("Arial", 9);
            var fontCase = new XFont("Arial", 9);

            // 📄 Page initiale
            var page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);

            // 🔁 Nouvelle page
            void NouvellePage()
            {
                page = doc.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                gfx = XGraphics.FromPdfPage(page);
                y = margeHaute;
            }

            // 📌 Ligne simple
            void Ligne(string txt, XFont font = null, double x = 30, double espace = 16)
            {
                var f = font ?? fontTexte;
                if (y + espace > margeBasse) NouvellePage();
                gfx.DrawString(txt, f, XBrushes.Black, new XRect(x, y, margeDroite - x, page.Height), XStringFormats.TopLeft);
                y += espace;
            }

            // 📌 Cases en 3 colonnes
            void CasesTroisColonnes(string[] options, double x1 = 40, double x2 = 220, double x3 = 400, double espace = 14)
            {
                int bloc = (int)Math.Ceiling(options.Length / 3.0);
                var col1 = options.Take(bloc).ToArray();
                var col2 = options.Skip(bloc).Take(bloc).ToArray();
                var col3 = options.Skip(bloc * 2).ToArray();

                int lignes = Math.Max(col1.Length, Math.Max(col2.Length, col3.Length));

                for (int i = 0; i < lignes; i++)
                {
                    if (y + espace > margeBasse) NouvellePage();

                    if (i < col1.Length)
                        gfx.DrawString("☐ " + col1[i], fontCase, XBrushes.Black, new XRect(x1, y, 160, page.Height), XStringFormats.TopLeft);

                    if (i < col2.Length)
                        gfx.DrawString("☐ " + col2[i], fontCase, XBrushes.Black, new XRect(x2, y, 160, page.Height), XStringFormats.TopLeft);

                    if (i < col3.Length)
                        gfx.DrawString("☐ " + col3[i], fontCase, XBrushes.Black, new XRect(x3, y, 160, page.Height), XStringFormats.TopLeft);

                    y += espace;
                }
            }
            void CasesDeuxColonnes(string[] options, double x1 = 40, double x2 = 300, double espace = 14)
            {
                int bloc = (int)Math.Ceiling(options.Length / 2.0);
                var col1 = options.Take(bloc).ToArray();
                var col2 = options.Skip(bloc).ToArray();

                int lignes = Math.Max(col1.Length, col2.Length);

                for (int i = 0; i < lignes; i++)
                {
                    if (y + espace > margeBasse) NouvellePage();

                    if (i < col1.Length)
                        gfx.DrawString("☐ " + col1[i], fontCase, XBrushes.Black, new XRect(x1, y, 240, page.Height), XStringFormats.TopLeft);

                    if (i < col2.Length)
                        gfx.DrawString("☐ " + col2[i], fontCase, XBrushes.Black, new XRect(x2, y, 240, page.Height), XStringFormats.TopLeft);

                    y += espace;
                }
            }


            // 🧾 Contenu de la fiche
            Ligne("FICHE ARTISANAT", fontTitre, 220, 30);
            Ligne("Date : ....../....../......");
            Ligne("Monsieur / Madame : ............................................................");
            Ligne("Nationalité : ............................................................");
            Ligne("Adresse précise à Madagascar : ............................................................");

            Ligne("Hiérarchie :", fontSection);
            CasesTroisColonnes(new[] { "Le maître-artisan", "L’artisan", "Le compagnon-artisan", "L’apprenti-artisan", "L’aide familiale" });

            Ligne("Nombre d’employé : ......................   Dont apprentis : ......................");
            Ligne("Âge : ............................................................");
            Ligne("Date de début d’activité : ............................................................");

            Ligne("Lieu d’approvisionnement en matières premières :", fontSection);
            CasesTroisColonnes(new[] { "Marché local", "Central d’achat spécifique" });

            Ligne("Provenance des matières premières :", fontSection);
            CasesTroisColonnes(new[] { "Locale", "Régionale", "Importée" });

            Ligne("Lieu de distribution des produits :", fontSection);
            CasesTroisColonnes(new[] {
        "Marché artisanal", "Boutique spécialisée", "Vente directe", "Plateforme en ligne",
        "Autres", "Réseaux sociaux", "Foires et expositions", "Clients étrangers / Export"
    });

            Ligne("Lieu d’exercice du métier :", fontSection);
            CasesTroisColonnes(new[] { "Domicile", "Atelier personnel", "Atelier collectif", "Autres" });

            Ligne("Possession de carte d’artisan :", fontSection);
            CasesTroisColonnes(new[] { "OUI", "NON" });

            Ligne("Fiche comptable :", fontSection);
            CasesTroisColonnes(new[] { "Carnet manuel", "Fichier Excel", "Application mobile", "Pas de comptabilité" });

            Ligne("SECTEUR DE L’ALIMENTATION :", fontSection);
            CasesTroisColonnes(new[] {
        "Boucher", "Boulanger", "Charcutier", "Confiseur", "Chocolatier", "Glacier",
        "Traiteur", "Tripier", "Volailleur", "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DU BÂTIMENT :", fontSection);
            CasesTroisColonnes(new[] {
        "Monteur-électricien", "Canalisateur", "Carreleur-mosaïste", "Charpentier", "Chauffagiste",
        "Conducteur d’engin", "Couvreur", "Installateur sanitaire", "Maçon", "Mosaïste",
        "Peintre en bâtiment", "Plâtrier-plaquiste", "Plombier", "Technicien en réseau de communication",
        "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DE LA FABRICATION :", fontSection);
            CasesTroisColonnes(new[] {
        "Bijoutier joaillier", "Bonnetier", "Bottier", "Carrossier", "Céramiste", "Chaudronnier",
        "Constructeur bois", "Ébéniste", "Doreur", "Constructeur d’ouvrages d’art", "Costumier",
        "Façonneur", "Électricien automobile", "Électrotechnicien", "Ferronnier", "Fraiseur",
        "Frigoriste", "Graphiste", "Graveur sur pierre", "Horloger", "Imprimeur", "Infographiste",
        "Joaillier", "Lapidaire", "Marbrier", "Maroquinier", "Marqueteur", "Métallier",
        "Modéliste", "Modéliste-maquettiste", "Modiste", "Opticien", "Orfèvre", "Peintre en décor",
        "Retoucheur", "Sculpteur sur bois", "Tapissier", "Sculpteur sur pierre", "Sérigraphe",
        "Serrurier-métallier", "Tailleur de pierre", "Tonnelier", "Tourneur sur bois", "Verrier",
        "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DES SERVICES :", fontSection);
            CasesTroisColonnes(new[] {
        "Ambulancier", "Chauffeur de taxi", "Coiffeur", "Cordonnier", "Lunetier", "Esthéticienne",
        "Installateur en électroménager", "Plombier", "Peintre", "Mécanicien cycles et motocycles",
        "Fleuriste", "Mécanicien d’engins", "Naturaliste", "Orthoprothésiste", "Paysagiste",
        "Photographe", "Tailleur", "Prothésiste dentaire", "Réparateur d’automobiles"
    });
            // 🧩 FILIÈRES
            Ligne("FILIERE ", fontTitre, 220, 30);
            Ligne("FILIÈRE : BOIS ET DÉRIVÉS", fontSection);
            CasesTroisColonnes(new[] {
        "Scierie", "Menuiserie", "Ebénisterie", "Charpenterie", "Sculpture",
        "Fabrication de charbon", "Marqueterie", "Autre à préciser..."
    });

            Ligne("FILIÈRE : MÉTAUX ET TRAVAIL DES MÉTAUX", fontSection);
            CasesTroisColonnes(new[] {
        "Ferronnerie", "Fabrication d'articles de ménage", "Fonderie", "Forge",
        "Fabrication d'outillages agricoles", "Ferblanterie", "Boulonnerie", "Visserie",
        "Marqueterie", "Gravure", "Dourure", "Tôlerie Soudure",
        "Mécanique Travail au tour", "Autre à préciser..."
    });

            Ligne("FILIÈRE : PIERRE ET BIJOUTERIE", fontSection);
            CasesTroisColonnes(new[] {
        "Taille de pierre", "Lapidaire", "Bijouterie", "Orfèvrerie",
        "Joaillerie", "Sculpture", "Autre à préciser..."
    });

            Ligne("FILIÈRE : TEXTILE ET HABILLEMENT", fontSection);
            CasesTroisColonnes(new[] {
        "Capitonnage", "Filature", "Tissage", "Tapisserie", "Broderie",
        "Confection", "Couture", "Tricotage", "Dentellerie", "Peinture sur soie",
        "Style mode Batik", "Autre à préciser..."
    });

            Ligne("FILIÈRE : AMÉNAGEMENT DE L'HABITAT", fontSection);
            CasesTroisColonnes(new[] {
        "Chauderie", "Cimenterie", "Briqueterie", "Tuilerie", "Carrelage",
        "Fabrication de produits sanitaires et accessoires", "Miroiterie", "Toiture",
        "Fabrication d'articles de ménage", "Moulage", "Mosaïque", "Vitrerie",
        "Fabrication de peinture", "Fabrication de staff", "Peinture", "Art floral",
        "Tapisserie", "Maçonnerie", "Plomberie", "Installation électrique",
        "Poterie", "Autre à préciser..."
    });

            Ligne("FILIÈRE : FIBRES VÉGÉTALES", fontSection);
            CasesTroisColonnes(new[] {
        "Vannerie", "Sparterie", "Tissage", "Tressage", "Papier Antemoro",
        "Autre à préciser..."
    });

            Ligne("FILIÈRE : DIVERS ANIMAL", fontSection);
            CasesTroisColonnes(new[] {
        "Tannerie", "Maroquinerie", "Cordonnerie", "Taxidermie",
        "Travail de la corne", "Travail de l'écaille", "Travail de l'os",
        "Travail du coquillage", "Autre à préciser..."
    });
            Ligne("FILIÈRE : AGRO-ALIMENTAIRE ET ALIMENTAIRE", fontSection);
            CasesDeuxColonnes(new[] {
        "Transformation de produits agricoles",
        "Transformation de produits forestiers",
        "Transformation de produits halieutiques",
        "Transformation de produits d’élevage",
        "Transformation de produits vivriers",
        "Transformation de fruits et légumes",
        "Transformation de céréales",
        "Transformation de tubercules",
        "Transformation de légumineuses",
        "Transformation de produits laitiers",
        "Transformation de viande",
        "Transformation de poissons",
        "Transformation de mollusques",
        "Transformation de produits apicoles",
        "Transformation de produits aromatiques et médicinaux",
        "Transformation de produits de cueillette",
        "Transformation de produits de chasse",
        "Transformation de produits de la mer",
        "Transformation de produits locaux",
        "Transformation de produits importés",
        "Transformation de produits biologiques",
        "Transformation de produits conventionnels",
        "Transformation de produits artisanaux",
        "Transformation de produits industriels",
        "Transformation de produits semi-industriels",
        "Transformation de produits traditionnels",
        "Transformation de produits modernes",
        "Fabrication de boissons non alcoolisées",
        "Fabrication de boissons alcoolisées",
        "Fabrication de glaces et sorbets",
        "Fabrication de produits boulangers",
        "Fabrication de produits pâtissiers",
        "Fabrication de produits de confiserie",
        "Fabrication de produits de chocolaterie",
        "Fabrication de produits de biscuiterie",
        "Fabrication de produits de viennoiserie",
        "Fabrication de produits végétariens",
        "Fabrication de produits véganes",
        "Fabrication de produits fermentés",
        "Fabrication de produits séchés",
        "Fabrication de produits fumés",
        "Fabrication de produits en conserve",
        "Fabrication de produits surgelés",
        "Fabrication de produits prêts à consommer",
        "Fabrication de produits semi-préparés",
        "Fabrication de produits à base de farine",
        "Fabrication de produits à base de riz",
        "Fabrication de produits à base de maïs",
        "Fabrication de produits à base de manioc",
        "Fabrication de produits à base de soja",
        "Fabrication de produits à base de fruits",
        "Fabrication de produits à base de légumes",
        "Fabrication de produits à base de viande",
        "Fabrication de produits à base de poisson",
        "Fabrication de produits à base de lait",
        "Fabrication de produits à base d’œufs",
        "Fabrication de produits à base de miel",
        "Fabrication de produits à base de plantes",
        "Fabrication de produits à base de graines",
        "Fabrication de produits à base de noix",
        "Fabrication de produits à base de céréales",
        "Fabrication de produits à base de tubercules",
        "Fabrication de produits à base de légumineuses",
        "Fabrication de produits à base de produits exotiques",
        "Fabrication de produits à base de produits locaux",
        "Fabrication de produits à base de produits importés",
        "Fabrication de produits à base de produits biologiques",
        "Fabrication de produits à base de produits conventionnels",
        "Fabrication de produits à base de produits artisanaux",
        "Fabrication de produits à base de produits industriels",
        "Fabrication de produits à base de produits semi-industriels",
        "Fabrication de produits à base de produits traditionnels",
        "Fabrication de produits à base de produits modernes",
        "Fabrication de biscuits, biscottes et pâtisseries de conservation",
        "Fabrication d'autres produits alimentaires",
        "Fabrication de sucre",
        "Fabrication de cacao, chocolat et de produits de confiserie",
        "Décorticage du thé et du café",
        "Fabrication de plats préparés",
        "Fabrication de condiments et assaisonnements",
        "Fabrication d'aliments homogénéisés et diététiques",
        "Fabrication d'autres produits alimentaires n.c.",
        "Autre à préciser..."
    });

            // 🧴 FILIÈRE : CORPS GRAS ET HYGIÈNE
            Ligne("FILIÈRE : CORPS GRAS ET HYGIÈNE", fontSection);
            CasesDeuxColonnes(new[] {
        "Cosmétique",
        "Fabrication de graisses et huiles végétales",
        "Fabrication de margarine et graisses comestibles similaires",
        "Fabrication de savon",
        "Autre à préciser..."
    });
            Ligne("FILIÈRE : PEINTURE, PHOTOGRAPHIE ET ART GRAPHIQUE", fontSection);
            CasesDeuxColonnes(new[] {
            "Sérigraphie",
            "Travaux de préparation d'impression",
            "Graphisme-décoration",
            "Activités graphiques n.c.a.",
            "Reliure et activités connexes",
            "Autre à préciser..."
        });

            Ligne("FILIÈRE : CULTURE ET LOISIRS", fontSection);
            CasesDeuxColonnes(new[] {
            "Reproduction d'enregistrements",
            "Autre à préciser..."
        });

            Ligne("FILIÈRE : MICRO-MÉCANIQUE, ÉLECTRONIQUE, INFORMATIQUE, FROID ET ÉLECTROTECHNIQUE", fontSection);
            Ligne("à préciser...", fontCase);

            Ligne("FILIÈRE : SOIE", fontSection);
            Ligne("Moulinage et texturation de la soie et des textiles artificiels ou synthétiques", fontSection);
            Ligne("Autre à préciser...", fontSection);

            Ligne("AUTRES FILIÈRES", fontSection);
            Ligne("Autres métiers à préciser...", fontCase);

            // 📂 Fichier temporaire
            string tempPath = Path.Combine(Path.GetTempPath(), "FicheArtisanat_A4.pdf");
            doc.Save(tempPath);

            // 📤 Ouvrir avec l’application par défaut
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (
            string.IsNullOrWhiteSpace(NetP.Text) ||
            string.IsNullOrWhiteSpace(Datenaiss.Text) ||
            string.IsNullOrWhiteSpace(Adressetxt.Text) ||
            string.IsNullOrWhiteSpace(communetxt.Text) ||
            string.IsNullOrWhiteSpace(contacttxt.Text) ||
            string.IsNullOrWhiteSpace(cintxt.Text) ||
            string.IsNullOrWhiteSpace(improtxt.Text) ||
            string.IsNullOrWhiteSpace(grptxt.Text) ||
            string.IsNullOrWhiteSpace(Filierecombo.Text) ||
            string.IsNullOrWhiteSpace(Metiercombo.Text) ||
            string.IsNullOrWhiteSpace(datedebut.Text) ||
            string.IsNullOrWhiteSpace(lieudeventetxt.Text) ||
            string.IsNullOrWhiteSpace(matierepremtxt.Text) ||
            string.IsNullOrWhiteSpace(Problrmetxt.Text) ||
            string.IsNullOrWhiteSpace(regioncombo.Text) ||
            string.IsNullOrWhiteSpace(daterecens.Text) ||
            string.IsNullOrWhiteSpace(produitfinitxt.Text) ||
            string.IsNullOrWhiteSpace(sexecombo.Text) ||
            string.IsNullOrWhiteSpace(lieunaissetxt.Text))
            {
                MessageBox.Show("tout les champs doit être remplit pour l'afficher dans le fiche !.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show(
                "Souhaitez-vous vraiment convertir en pdf cette information ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
               );

                if (result != DialogResult.Yes)
                {
                    MessageBox.Show("Annulation de convertion reussie .");
                    return;
                }


                ajoutnationnal details = new ajoutnationnal(this);
                var sd = details.ShowDialog();

                if (result == DialogResult.OK)
                {
                    GenererFicheArtisanatPDF(); // ✅ Ne se déclenche que si l’utilisateur a validé
                }
                vidation();
            }

        }



        //pdfnationnal vide
        public static void PDFnationnalvide()
        {
            var doc = new PdfSharp.Pdf.PdfDocument();
            doc.Info.Title = "Fiche Artisanat";

            // 📐 Marges optimisées
            double margeGauche = 30;
            double margeDroite = PdfSharp.PageSizeConverter.ToSize(PdfSharp.PageSize.A4).Width - 30;
            double margeHaute = 30;
            double margeBasse = PdfSharp.PageSizeConverter.ToSize(PdfSharp.PageSize.A4).Height - 30;
            double y = margeHaute;

            // 🖋 Polices compactes
            var fontTitre = new XFont("Arial", 14);
            var fontSection = new XFont("Arial", 10);
            var fontTexte = new XFont("Arial", 9);
            var fontCase = new XFont("Arial", 9);

            // 📄 Page initiale
            var page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);

            // 🔁 Nouvelle page
            void NouvellePage()
            {
                page = doc.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                gfx = XGraphics.FromPdfPage(page);
                y = margeHaute;
            }

            // 📌 Ligne simple
            void Ligne(string txt, XFont font = null, double x = 30, double espace = 16)
            {
                var f = font ?? fontTexte;
                if (y + espace > margeBasse) NouvellePage();
                gfx.DrawString(txt, f, XBrushes.Black, new XRect(x, y, margeDroite - x, page.Height), XStringFormats.TopLeft);
                y += espace;
            }

            // 📌 Cases en 3 colonnes
            void CasesTroisColonnes(string[] options, double x1 = 40, double x2 = 220, double x3 = 400, double espace = 14)
            {
                int bloc = (int)Math.Ceiling(options.Length / 3.0);
                var col1 = options.Take(bloc).ToArray();
                var col2 = options.Skip(bloc).Take(bloc).ToArray();
                var col3 = options.Skip(bloc * 2).ToArray();

                int lignes = Math.Max(col1.Length, Math.Max(col2.Length, col3.Length));

                for (int i = 0; i < lignes; i++)
                {
                    if (y + espace > margeBasse) NouvellePage();

                    if (i < col1.Length)
                        gfx.DrawString("☐ " + col1[i], fontCase, XBrushes.Black, new XRect(x1, y, 160, page.Height), XStringFormats.TopLeft);

                    if (i < col2.Length)
                        gfx.DrawString("☐ " + col2[i], fontCase, XBrushes.Black, new XRect(x2, y, 160, page.Height), XStringFormats.TopLeft);

                    if (i < col3.Length)
                        gfx.DrawString("☐ " + col3[i], fontCase, XBrushes.Black, new XRect(x3, y, 160, page.Height), XStringFormats.TopLeft);

                    y += espace;
                }
            }
            void CasesDeuxColonnes(string[] options, double x1 = 40, double x2 = 300, double espace = 14)
            {
                int bloc = (int)Math.Ceiling(options.Length / 2.0);
                var col1 = options.Take(bloc).ToArray();
                var col2 = options.Skip(bloc).ToArray();

                int lignes = Math.Max(col1.Length, col2.Length);

                for (int i = 0; i < lignes; i++)
                {
                    if (y + espace > margeBasse) NouvellePage();

                    if (i < col1.Length)
                        gfx.DrawString("☐ " + col1[i], fontCase, XBrushes.Black, new XRect(x1, y, 240, page.Height), XStringFormats.TopLeft);

                    if (i < col2.Length)
                        gfx.DrawString("☐ " + col2[i], fontCase, XBrushes.Black, new XRect(x2, y, 240, page.Height), XStringFormats.TopLeft);

                    y += espace;
                }
            }


            // 🧾 Contenu de la fiche
            Ligne("FICHE ARTISANAT", fontTitre, 220, 30);
            Ligne("Date : ....../....../......");
            Ligne("Monsieur / Madame : ............................................................");
            Ligne("Nationalité : ............................................................");
            Ligne("Adresse précise à Madagascar : ............................................................");

            Ligne("Hiérarchie :", fontSection);
            CasesTroisColonnes(new[] { "Le maître-artisan", "L’artisan", "Le compagnon-artisan", "L’apprenti-artisan", "L’aide familiale" });

            Ligne("Nombre d’employé : ......................   Dont apprentis : ......................");
            Ligne("Âge : ............................................................");
            Ligne("Date de début d’activité : ............................................................");

            Ligne("Lieu d’approvisionnement en matières premières :", fontSection);
            CasesTroisColonnes(new[] { "Marché local", "Central d’achat spécifique" });

            Ligne("Provenance des matières premières :", fontSection);
            CasesTroisColonnes(new[] { "Locale", "Régionale", "Importée" });

            Ligne("Lieu de distribution des produits :", fontSection);
            CasesTroisColonnes(new[] {
        "Marché artisanal", "Boutique spécialisée", "Vente directe", "Plateforme en ligne",
        "Autres", "Réseaux sociaux", "Foires et expositions", "Clients étrangers / Export"
    });

            Ligne("Lieu d’exercice du métier :", fontSection);
            CasesTroisColonnes(new[] { "Domicile", "Atelier personnel", "Atelier collectif", "Autres" });

            Ligne("Possession de carte d’artisan :", fontSection);
            CasesTroisColonnes(new[] { "OUI", "NON" });

            Ligne("Fiche comptable :", fontSection);
            CasesTroisColonnes(new[] { "Carnet manuel", "Fichier Excel", "Application mobile", "Pas de comptabilité" });

            Ligne("SECTEUR DE L’ALIMENTATION :", fontSection);
            CasesTroisColonnes(new[] {
        "Boucher", "Boulanger", "Charcutier", "Confiseur", "Chocolatier", "Glacier",
        "Traiteur", "Tripier", "Volailleur", "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DU BÂTIMENT :", fontSection);
            CasesTroisColonnes(new[] {
        "Monteur-électricien", "Canalisateur", "Carreleur-mosaïste", "Charpentier", "Chauffagiste",
        "Conducteur d’engin", "Couvreur", "Installateur sanitaire", "Maçon", "Mosaïste",
        "Peintre en bâtiment", "Plâtrier-plaquiste", "Plombier", "Technicien en réseau de communication",
        "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DE LA FABRICATION :", fontSection);
            CasesTroisColonnes(new[] {
        "Bijoutier joaillier", "Bonnetier", "Bottier", "Carrossier", "Céramiste", "Chaudronnier",
        "Constructeur bois", "Ébéniste", "Doreur", "Constructeur d’ouvrages d’art", "Costumier",
        "Façonneur", "Électricien automobile", "Électrotechnicien", "Ferronnier", "Fraiseur",
        "Frigoriste", "Graphiste", "Graveur sur pierre", "Horloger", "Imprimeur", "Infographiste",
        "Joaillier", "Lapidaire", "Marbrier", "Maroquinier", "Marqueteur", "Métallier",
        "Modéliste", "Modéliste-maquettiste", "Modiste", "Opticien", "Orfèvre", "Peintre en décor",
        "Retoucheur", "Sculpteur sur bois", "Tapissier", "Sculpteur sur pierre", "Sérigraphe",
        "Serrurier-métallier", "Tailleur de pierre", "Tonnelier", "Tourneur sur bois", "Verrier",
        "Autre à préciser : ............................................................"
    });

            Ligne("SECTEUR DES SERVICES :", fontSection);
            CasesTroisColonnes(new[] {
        "Ambulancier", "Chauffeur de taxi", "Coiffeur", "Cordonnier", "Lunetier", "Esthéticienne",
        "Installateur en électroménager", "Plombier", "Peintre", "Mécanicien cycles et motocycles",
        "Fleuriste", "Mécanicien d’engins", "Naturaliste", "Orthoprothésiste", "Paysagiste",
        "Photographe", "Tailleur", "Prothésiste dentaire", "Réparateur d’automobiles"
    });
            // 🧩 FILIÈRES
            Ligne("FILIERE ", fontTitre, 220, 30);
            Ligne("FILIÈRE : BOIS ET DÉRIVÉS", fontSection);
            CasesTroisColonnes(new[] {
        "Scierie", "Menuiserie", "Ebénisterie", "Charpenterie", "Sculpture",
        "Fabrication de charbon", "Marqueterie", "Autre à préciser..."
    });

            Ligne("FILIÈRE : MÉTAUX ET TRAVAIL DES MÉTAUX", fontSection);
            CasesTroisColonnes(new[] {
        "Ferronnerie", "Fabrication d'articles de ménage", "Fonderie", "Forge",
        "Fabrication d'outillages agricoles", "Ferblanterie", "Boulonnerie", "Visserie",
        "Marqueterie", "Gravure", "Dourure", "Tôlerie Soudure",
        "Mécanique Travail au tour", "Autre à préciser..."
    });

            Ligne("FILIÈRE : PIERRE ET BIJOUTERIE", fontSection);
            CasesTroisColonnes(new[] {
        "Taille de pierre", "Lapidaire", "Bijouterie", "Orfèvrerie",
        "Joaillerie", "Sculpture", "Autre à préciser..."
    });

            Ligne("FILIÈRE : TEXTILE ET HABILLEMENT", fontSection);
            CasesTroisColonnes(new[] {
        "Capitonnage", "Filature", "Tissage", "Tapisserie", "Broderie",
        "Confection", "Couture", "Tricotage", "Dentellerie", "Peinture sur soie",
        "Style mode Batik", "Autre à préciser..."
    });

            Ligne("FILIÈRE : AMÉNAGEMENT DE L'HABITAT", fontSection);
            CasesTroisColonnes(new[] {
        "Chauderie", "Cimenterie", "Briqueterie", "Tuilerie", "Carrelage",
        "Fabrication de produits sanitaires et accessoires", "Miroiterie", "Toiture",
        "Fabrication d'articles de ménage", "Moulage", "Mosaïque", "Vitrerie",
        "Fabrication de peinture", "Fabrication de staff", "Peinture", "Art floral",
        "Tapisserie", "Maçonnerie", "Plomberie", "Installation électrique",
        "Poterie", "Autre à préciser..."
    });

            Ligne("FILIÈRE : FIBRES VÉGÉTALES", fontSection);
            CasesTroisColonnes(new[] {
        "Vannerie", "Sparterie", "Tissage", "Tressage", "Papier Antemoro",
        "Autre à préciser..."
    });

            Ligne("FILIÈRE : DIVERS ANIMAL", fontSection);
            CasesTroisColonnes(new[] {
        "Tannerie", "Maroquinerie", "Cordonnerie", "Taxidermie",
        "Travail de la corne", "Travail de l'écaille", "Travail de l'os",
        "Travail du coquillage", "Autre à préciser..."
    });
            Ligne("FILIÈRE : AGRO-ALIMENTAIRE ET ALIMENTAIRE", fontSection);
            CasesDeuxColonnes(new[] {
        "Transformation de produits agricoles",
        "Transformation de produits forestiers",
        "Transformation de produits halieutiques",
        "Transformation de produits d’élevage",
        "Transformation de produits vivriers",
        "Transformation de fruits et légumes",
        "Transformation de céréales",
        "Transformation de tubercules",
        "Transformation de légumineuses",
        "Transformation de produits laitiers",
        "Transformation de viande",
        "Transformation de poissons",
        "Transformation de mollusques",
        "Transformation de produits apicoles",
        "Transformation de produits aromatiques et médicinaux",
        "Transformation de produits de cueillette",
        "Transformation de produits de chasse",
        "Transformation de produits de la mer",
        "Transformation de produits locaux",
        "Transformation de produits importés",
        "Transformation de produits biologiques",
        "Transformation de produits conventionnels",
        "Transformation de produits artisanaux",
        "Transformation de produits industriels",
        "Transformation de produits semi-industriels",
        "Transformation de produits traditionnels",
        "Transformation de produits modernes",
        "Fabrication de boissons non alcoolisées",
        "Fabrication de boissons alcoolisées",
        "Fabrication de glaces et sorbets",
        "Fabrication de produits boulangers",
        "Fabrication de produits pâtissiers",
        "Fabrication de produits de confiserie",
        "Fabrication de produits de chocolaterie",
        "Fabrication de produits de biscuiterie",
        "Fabrication de produits de viennoiserie",
        "Fabrication de produits végétariens",
        "Fabrication de produits véganes",
        "Fabrication de produits fermentés",
        "Fabrication de produits séchés",
        "Fabrication de produits fumés",
        "Fabrication de produits en conserve",
        "Fabrication de produits surgelés",
        "Fabrication de produits prêts à consommer",
        "Fabrication de produits semi-préparés",
        "Fabrication de produits à base de farine",
        "Fabrication de produits à base de riz",
        "Fabrication de produits à base de maïs",
        "Fabrication de produits à base de manioc",
        "Fabrication de produits à base de soja",
        "Fabrication de produits à base de fruits",
        "Fabrication de produits à base de légumes",
        "Fabrication de produits à base de viande",
        "Fabrication de produits à base de poisson",
        "Fabrication de produits à base de lait",
        "Fabrication de produits à base d’œufs",
        "Fabrication de produits à base de miel",
        "Fabrication de produits à base de plantes",
        "Fabrication de produits à base de graines",
        "Fabrication de produits à base de noix",
        "Fabrication de produits à base de céréales",
        "Fabrication de produits à base de tubercules",
        "Fabrication de produits à base de légumineuses",
        "Fabrication de produits à base de produits exotiques",
        "Fabrication de produits à base de produits locaux",
        "Fabrication de produits à base de produits importés",
        "Fabrication de produits à base de produits biologiques",
        "Fabrication de produits à base de produits conventionnels",
        "Fabrication de produits à base de produits artisanaux",
        "Fabrication de produits à base de produits industriels",
        "Fabrication de produits à base de produits semi-industriels",
        "Fabrication de produits à base de produits traditionnels",
        "Fabrication de produits à base de produits modernes",
        "Fabrication de biscuits, biscottes et pâtisseries de conservation",
        "Fabrication d'autres produits alimentaires",
        "Fabrication de sucre",
        "Fabrication de cacao, chocolat et de produits de confiserie",
        "Décorticage du thé et du café",
        "Fabrication de plats préparés",
        "Fabrication de condiments et assaisonnements",
        "Fabrication d'aliments homogénéisés et diététiques",
        "Fabrication d'autres produits alimentaires n.c.",
        "Autre à préciser..."
    });

            // 🧴 FILIÈRE : CORPS GRAS ET HYGIÈNE
            Ligne("FILIÈRE : CORPS GRAS ET HYGIÈNE", fontSection);
            CasesDeuxColonnes(new[] {
        "Cosmétique",
        "Fabrication de graisses et huiles végétales",
        "Fabrication de margarine et graisses comestibles similaires",
        "Fabrication de savon",
        "Autre à préciser..."
    });
            Ligne("FILIÈRE : PEINTURE, PHOTOGRAPHIE ET ART GRAPHIQUE", fontSection);
            CasesDeuxColonnes(new[] {
            "Sérigraphie",
            "Travaux de préparation d'impression",
            "Graphisme-décoration",
            "Activités graphiques n.c.a.",
            "Reliure et activités connexes",
            "Autre à préciser..."
        });

            Ligne("FILIÈRE : CULTURE ET LOISIRS", fontSection);
            CasesDeuxColonnes(new[] {
            "Reproduction d'enregistrements",
            "Autre à préciser..."
        });

            Ligne("FILIÈRE : MICRO-MÉCANIQUE, ÉLECTRONIQUE, INFORMATIQUE, FROID ET ÉLECTROTECHNIQUE", fontSection);
            Ligne("à préciser...", fontCase);

            Ligne("FILIÈRE : SOIE", fontSection);
            Ligne("Moulinage et texturation de la soie et des textiles artificiels ou synthétiques", fontSection);
            Ligne("Autre à préciser...", fontSection);

            Ligne("AUTRES FILIÈRES", fontSection);
            Ligne("Autres métiers à préciser...", fontCase);

            // 📂 Fichier temporaire
            string tempPath = Path.Combine(Path.GetTempPath(), "FicheArtisanat_A4.pdf");
            doc.Save(tempPath);

            // 📤 Ouvrir avec l’application par défaut
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            PDFnationnalvide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pdfregionnalVide();
        }
    }

}
