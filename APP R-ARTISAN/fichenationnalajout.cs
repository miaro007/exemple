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
    public partial class fichenationnalajout : UserControl
    {
        public fichenationnalajout()
        {
            InitializeComponent();
            clbHierarchie.Items.AddRange(new string[]
                {
                        "Le maître-artisan",
                        "L’artisan",
                        "Le compagnon-artisan",
                        "L’apprenti-artisan",
                        "L’aide familiale"
                });
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void fichenationnalajout_Load(object sender, EventArgs e)
        {

        }
        /*
         * private void InitializeListBoxes()
{
    // Hiérarchie

    // Lieu d’approvisionnement
    clbApprovisionnement.Items.AddRange(new string[]
    {
        "Marché local",
        "Central d’achat spécifique"
    });

    // Provenance des matières premières
    clbProvenance.Items.AddRange(new string[]
    {
        "Local",
        "Régional",
        "Importé"
    });

    // Lieu de distribution des produits
    clbDistribution.Items.AddRange(new string[]
    {
        "Marché artisanal",
        "Boutique spécialisée",
        "Vente directe",
        "Plateforme en ligne",
        "Autres",
        "Réseaux sociaux",
        "Foires et expositions",
        "Clients étrangers / Export"
    });

    // Lieu d’exercice du métier
    clbExercice.Items.AddRange(new string[]
    {
        "Domicile",
        "Atelier personnel",
        "Atelier collectif",
        "Autres"
    });

    // Fiche comptable
    clbComptabilite.Items.AddRange(new string[]
    {
        "Carnet manuel",
        "Fichier Excel",
        "Application mobile",
        "Pas de comptabilité"
    });

    // Optionnel : style visuel Guna UI2
    foreach (var clb in new[] { clbHierarchie, clbApprovisionnement, clbProvenance, clbDistribution, clbExercice, clbComptabilite })
    {
        clb.CheckOnClick = true;
        clb.Font = new Font("Segoe UI", 9);
        clb.BorderStyle = BorderStyle.FixedSingle;
        clb.Size = new Size(250, 100); // Ajuste selon ton layout
    }
}
manomboka et le secteure
        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Si l'utilisateur tente de cocher (et non décocher)
            if (e.NewValue == CheckState.Checked)
            {
                int checkedCount = checkedListBox1.CheckedItems.Count;

                // Si l'élément actuel n'est pas encore coché, on ajoute 1 au total
                if (checkedListBox1.GetItemCheckState(e.Index) == CheckState.Unchecked)
                    checkedCount++;

                // Si on dépasse 3, on annule le check
                if (checkedCount > 3)
                {
                    MessageBox.Show("Vous ne pouvez sélectionner que 3 éléments maximum.", "Limite atteinte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.NewValue = CheckState.Unchecked;
                }
            }
        }
        //recurer les elemenet
        List<string> selections = new List<string>();

        foreach (var item in checkedListBox1.CheckedItems)
        {
            selections.Add(item.ToString()); // ou item.ToString().Trim() si besoin
        }
        //les ajouter dans la base de donner
        using (SqlConnection conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=NomDeTaBase;Integrated Security=True"))
        {
            conn.Open();

            foreach (string nom in selections)
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Selections (NomSelection) VALUES (@nom)", conn))
                {
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        string[] alimentation = {
    "Boucher", "Boulanger", "Charcutier", "Chocolatier", "Confiseur",
    "Glacier", "Traiteur", "Tripier", "Volailleur"
};

        string[] batiment = {
    "Canalisateur", "Carreleur-mosaïste", "Charpentier", "Chauffagiste",
    "Conducteur d’engin", "Couvreur", "Installateur sanitaire", "Maçon",
    "Monteur-électricien", "Mosaïste", "Peintre en bâtiment", "Plâtrier-plaquiste",
    "Plombier", "Technicien en réseau de communication"
};

        string[] fabrication = {
    "Bijoutier joaillier", "Bonnetier", "Bottier", "Carrossier", "Céramiste",
    "Chaudronnier", "Constructeur bois", "Constructeur d’ouvrages d’art", "Costumier",
    "Doreur", "Ébéniste", "Électricien automobile", "Électrotechnicien", "Façonneur",
    "Ferronnier", "Fraiseur", "Frigoriste", "Graphiste", "Graveur sur pierre",
    "Horloger", "Imprimeur", "Infographiste", "Joaillier", "Lapidaire", "Marbrier",
    "Maroquinier", "Marqueteur", "Métallier", "Modéliste", "Modéliste-maquettiste",
    "Modiste", "Opticien", "Orfèvre", "Peintre en décor", "Retoucheur",
    "Sculpteur sur bois", "Sculpteur sur pierre", "Sérigraphe", "Serrurier-métallier",
    "Tailleur de pierre", "Tapissier", "Tonnelier", "Tourneur sur bois", "Verrier"
};

        string[] services = {
    "Ambulancier", "Blanchisseur", "Chauffeur de taxi", "Coiffeur", "Cordonnier",
    "Esthéticienne", "Fleuriste", "Installateur en électroménager", "Lunetier",
    "Maquilleur", "Mécanicien cycles et motocycles", "Mécanicien d’engins",
    "Naturaliste", "Orthoprothésiste", "Paysagiste", "Peintre", "Photographe",
    "Prothésiste dentaire", "Réparateur d’automobiles", "Réparateur électroménager",
    "Réparateur électronique", "Tailleur", "Teinturier pressing"
};

        checkedListBox1.Items.AddRange(alimentation);
        checkedListBox1.Items.AddRange(batiment);
        checkedListBox1.Items.AddRange(fabrication);
        checkedListBox1.Items.AddRange(services);


        string[] boisEtDerives = {
    "Charpenterie", "Ebénisterie", "Fabrication de charbon", "Marqueterie",
    "Menuiserie", "Scierie", "Sculpture"
};

        string[] metaux = {
    "Boulonnerie", "Dorage", "Fabrication d'articles de ménage", "Fabrication d'outillages agricoles",
    "Ferblanterie", "Ferronnerie", "Forge", "Fonderie", "Gravure", "Marqueterie",
    "Mécanique Travail au tour", "Soudure", "Tôlerie", "Visserie"
};

        string[] pierreBijouterie = {
    "Bijouterie", "Joaillerie", "Lapidaire", "Orfèvrerie", "Sculpture", "Taille de pierre"
};

        string[] textile = {
    "Batik", "Broderie", "Capitonage", "Confection", "Couture", "Dentellerie",
    "Filature", "Peinture sur soie", "Style mode Batik", "Tapisserie", "Tissage", "Tricotage"
};

        string[] habitat = {
    "Art floral", "Briqueterie", "Carrelage", "Chaudière", "Cimenterie",
    "Fabrication d'articles de ménage", "Fabrication de produits sanitaires et accessoires",
    "Fabrication de staff", "Installation électrique", "Maçonnerie", "Miroiterie",
    "Mosaïque", "Moulage", "Peinture", "Plomberie", "Poterie", "Tapisserie", "Toiture", "Vitrerie"
};

        string[] fibresVegetales = {
    "Papier Antemoro", "Sparterie", "Tissage", "Tressage", "Vannerie"
};

        string[] animal = {
    "Cordonnerie", "Maroquinerie", "Tannerie", "Taxidermie",
    "Travail de la corne", "Travail de l'écaille", "Travail de l'os", "Travail de coquillage"
};

        string[] agroAlimentaire = {
    "Boulangerie-pâtisserie", "Fabrication de biscuits, biscottes et pâtisseries de conservation",
    "Fabrication de cacao, chocolat et de produits de confiserie", "Fabrication de condiments et assaisonnements",
    "Fabrication de jus de fruits et légumes", "Fabrication de margarine et graisses comestibles similaires",
    "Fabrication de pâtes alimentaires", "Fabrication de pain", "Fabrication de plats préparés",
    "Fabrication de sucre", "Fabrication de thé ou du café", "Fabrication d'aliments homogénéisés et diététiques",
    "Fabrication d'autres produits alimentaires", "Fabrication d'autres produits alimentaires n.c.",
    "Préparation de jus de fruits et légumes", "Transformation et conservation de fruits",
    "Transformation et conservation de fruits et légumes", "Transformation et conservation de pommes de terre",
    "Transformation et conservation de longue durée de légumes"
};

        string[] hygiene = {
    "Cosmétique", "Fabrication de graisses et huiles végétales",
    "Fabrication de margarine et graisses comestibles similaires", "Fabrication de savon"
};

        checkedListBox1.Items.AddRange(boisEtDerives);
        checkedListBox1.Items.AddRange(metaux);
        checkedListBox1.Items.AddRange(pierreBijouterie);
        checkedListBox1.Items.AddRange(textile);
        checkedListBox1.Items.AddRange(habitat);
        checkedListBox1.Items.AddRange(fibresVegetales);
        checkedListBox1.Items.AddRange(animal);
        checkedListBox1.Items.AddRange(agroAlimentaire);
        checkedListBox1.Items.AddRange(hygiene);

        string[] peintureGraphique = {
    "Activités graphiques n.c.a.", "Graphisme-décoration", "Reliure et activités connexes",
    "Sérigraphie", "Travaux de préparation d'impression"
};

        string[] cultureLoisirs = {
    "Reproduction d'enregistrements"
};

        string[] filiereSoie = {
    "Moulinnage et texturation de la soie et des textiles artificiels ou synthétiques"
};

        checkedListBox1.Items.AddRange(peintureGraphique);
        checkedListBox1.Items.AddRange(cultureLoisirs);
        checkedListBox1.Items.AddRange(filiereSoie);

        */

    }
}
