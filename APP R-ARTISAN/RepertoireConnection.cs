
using Microsoft.Data.SqlClient;
using System.Data;

namespace APP_R_ARTISAN
{
    public class RepertoireConnection
    {
        private readonly string Con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\APP R-ARTISAN\\Database1.mdf\";Integrated Security=True";

        public List<ARTgs> GetARTgs()
        {
            var art = new List<ARTgs>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();

                    string sql = "SELECT * FROM artisan order by Id desc";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ARTgs connect = new ARTgs();

                                connect.Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                                connect.NetP = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                connect.DateNaisse = reader.IsDBNull(2) ? "" : reader.GetDateTime(2).ToString("yyyy-MM-dd");
                                connect.Adresse = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                connect.QetC = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                connect.ContetMail = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                connect.Cin = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6);
                                connect.IMpro = reader.IsDBNull(7) ? "" : reader.GetString(7);
                                connect.NIFstat = reader.IsDBNull(8) ? "" : reader.GetString(8);
                                connect.GrpetAsso = reader.IsDBNull(9) ? "" : reader.GetString(9);
                                connect.Filiere = reader.IsDBNull(10) ? "" : reader.GetString(10);
                                connect.Metier = reader.IsDBNull(11) ? "" : reader.GetString(11);
                                connect.Debut = reader.IsDBNull(12) ? "" : reader.GetDateTime(12).ToString("yyyy-MM-dd");
                                connect.lieuVente = reader.IsDBNull(13) ? "" : reader.GetString(13); 
                                connect.MatPrem = reader.IsDBNull(14) ? "" : reader.GetString(14);
                                connect.Blem = reader.IsDBNull(15) ? "" : reader.GetString(15);
                                connect.Region = reader.IsDBNull(16) ? "" : reader.GetString(16);
                                connect.DateRecens = reader.IsDBNull(17) ? "" : reader.GetDateTime(17).ToString("yyyy-MM-dd");
                                connect.ProduitFini = reader.IsDBNull(18) ? "" : reader.GetString(18);
                                connect.sexe = reader.IsDBNull(19) ? "" : reader.GetString(19);
                                connect.lieunaisse = reader.IsDBNull(20) ? "" : reader.GetString(20);

                                connect.district = reader.IsDBNull(21) ? "" : reader.GetString(21);
                                connect.debutnif = reader.IsDBNull(22) ? "" : reader.GetDateTime(22).ToString("yyyy-MM-dd");
                                connect.sourcemat = reader.IsDBNull(23) ? "" : reader.GetString(23);
                                art.Add(connect);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exeption :" + ex.ToString());
            }

            return art;

        }

/*public void AjouterArtisan(ARTgs artisan)
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\TP L2\\tp csharp\\APP R-ARTISAN\\APP R-ARTISAN\\Database1.mdf\";Integrated Security=True";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"
            INSERT INTO ARTISAN (
                NetP, DateNaisse, Adresse, QetC, ContetMail, Cin, IMpro,
                NIFstat, GrpetAsso, Filiere, Metier, Debut, lieuVente,
                MatPrem, Blem, Region, DateRecens, ProduitFini
            )
            VALUES (
                @NetP, @DateNaisse, @Adresse, @QetC, @ContetMail, @Cin, @IMpro,
                @NIFstat, @GrpetAsso, @Filiere, @Metier, @Debut, @lieuVente,
                @MatPrem, @Blem, @Region, @DateRecens, @ProduitFini
            )";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@NetP", artisan.NetP);
                command.Parameters.AddWithValue("@DateNaisse", artisan.DateNaisse);
                command.Parameters.AddWithValue("@Adresse", artisan.Adresse);
                command.Parameters.AddWithValue("@QetC", artisan.QetC);
                command.Parameters.AddWithValue("@ContetMail", artisan.ContetMail);
                command.Parameters.AddWithValue("@Cin", artisan.Cin);
                command.Parameters.AddWithValue("@IMpro", artisan.IMpro);
                command.Parameters.AddWithValue("@NIFstat", artisan.NIFstat);
                command.Parameters.AddWithValue("@GrpetAsso", artisan.GrpetAsso);
                command.Parameters.AddWithValue("@Filiere", artisan.Filiere);
                command.Parameters.AddWithValue("@Metier", artisan.Metier);
                command.Parameters.AddWithValue("@Debut", artisan.Debut);
                command.Parameters.AddWithValue("@lieuVente", artisan.lieuVente);
                command.Parameters.AddWithValue("@MatPrem", artisan.MatPrem);
                command.Parameters.AddWithValue("@Blem", artisan.Blem);
                command.Parameters.AddWithValue("@Region", artisan.Region);
                command.Parameters.AddWithValue("@DateRecens", artisan.DateRecens);
                command.Parameters.AddWithValue("@ProduitFini", artisan.ProduitFini);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }

    public ARTgs? GetARTg(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = " SELECT * FROM artisan where Id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ARTgs connect = new ARTgs();

                                connect.Id = reader.GetInt32(0);
                                connect.NetP = reader.GetString(1);
                                connect.DateNaisse = reader.GetDateTime(2).ToString();
                                connect.Adresse = reader.GetString(3);
                                connect.QetC = reader.GetString(4);
                                connect.ContetMail = reader.GetString(5);
                                connect.Cin = reader.GetInt32(6);
                                connect.IMpro = reader.GetString(7);
                                connect.NIFstat = reader.GetString(8);
                                connect.GrpetAsso = reader.GetString(9);
                                connect.Filiere = reader.GetString(10);
                                connect.Metier = reader.GetString(11);
                                connect.Debut = reader.GetDateTime(12).ToString();
                                connect.lieuVente = reader.GetString(13);
                                connect.MatPrem = reader.GetString(14);
                                connect.Blem = reader.GetString(15);
                                connect.Region = reader.GetString(16);
                                connect.DateRecens = reader.GetDateTime(17).ToString();
                                connect.ProduitFini = reader.GetString(18);

                                return connect;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exeption :" + ex.ToString());
            }
            return null;
        }*/
        public ARTgs? GetARTg(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT * FROM artisan WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ARTgs
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    NetP = reader["NetP"]?.ToString() ?? "",
                                    DateNaisse = reader["DateNaisse"]?.ToString() ?? "",
                                    Adresse = reader["Adresse"]?.ToString() ?? "",
                                    QetC = reader["QetC"]?.ToString() ?? "",
                                    ContetMail = reader["ContetMail"]?.ToString() ?? "",
                                    Cin = reader["Cin"] != DBNull.Value ? Convert.ToDecimal(reader["Cin"]) : 0,
                                    IMpro = reader["IMpro"]?.ToString() ?? "",
                                    NIFstat = reader["NIFstat"]?.ToString() ?? "",
                                    GrpetAsso = reader["GrpetAsso"]?.ToString() ?? "",
                                    Filiere = reader["Filiere"]?.ToString() ?? "",
                                    Metier = reader["Metier"]?.ToString() ?? "",
                                    Debut = reader["Debut"]?.ToString() ?? "",
                                    lieuVente = reader["lieuVente"]?.ToString() ?? "",
                                    MatPrem = reader["MatPrem"]?.ToString() ?? "",
                                    Blem = reader["Blem"]?.ToString() ?? "",
                                    Region = reader["Region"]?.ToString() ?? "",
                                    DateRecens = reader["DateRecens"]?.ToString() ?? "",
                                    ProduitFini = reader["ProduitFini"]?.ToString() ?? "",
                                    sexe = reader["sexe"]?.ToString() ?? "",
                                    lieunaisse = reader["lieunaiss"]?.ToString() ?? "",

                                    district = reader["district"]?.ToString() ?? "",
                                    debutnif = reader["debutnif"]?.ToString() ?? "",
                                    sourcemat = reader["sourcemat"]?.ToString() ?? "",
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception : " + ex.Message);
            }

            return null;
        }


        public void CreateArtisan(ARTgs connect)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {

                    connection.Open();
                    string sql = "INSERT INTO artisan (Region, NetP, DateNaisse, Adresse, QetC, ContetMail, Cin, IMpro, NIFstat, GrpetAsso, Filiere, Metier, ProduitFini, Debut, DateRecens, lieuVente, MatPrem, Blem,sexe,lieunaiss,district,debutnif,sourcemat) " +
                                 "VALUES (@Region, @NetP, @DateNaisse, @Adresse, @QetC, @ContetMail, @Cin, @IMpro, @NIFstat, @GrpetAsso, @Filiere, @Metier, @PoduitFini, @Debut, @DateRecens, @lieuVente, @MatPrem, @Blem,@sexe,@lieunaiss,@district,@debutnif,@sourcemat)";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Region", connect.Region);
                        cmd.Parameters.AddWithValue("@NetP", connect.NetP);
                        cmd.Parameters.Add("@DateNaisse", SqlDbType.Date).Value = DateTime.Parse(connect.DateNaisse);
                        cmd.Parameters.AddWithValue("@Adresse", connect.Adresse);
                        cmd.Parameters.AddWithValue("@QetC", connect.QetC);
                        cmd.Parameters.AddWithValue("@ContetMail", connect.ContetMail);
                        cmd.Parameters.AddWithValue("@Cin", connect.Cin);
                        cmd.Parameters.AddWithValue("@IMpro", connect.IMpro);
                        cmd.Parameters.AddWithValue("@NIFstat", connect.NIFstat);
                        cmd.Parameters.AddWithValue("@GrpetAsso", connect.GrpetAsso);
                        cmd.Parameters.AddWithValue("@Filiere", connect.Filiere);
                        cmd.Parameters.AddWithValue("@Metier", connect.Metier);
                        cmd.Parameters.AddWithValue("@PoduitFini", connect.ProduitFini);
                        cmd.Parameters.Add("@Debut", SqlDbType.Date).Value = DateTime.Parse(connect.Debut);
                        cmd.Parameters.Add("@DateRecens", SqlDbType.Date).Value = DateTime.Parse(connect.DateRecens);
                        cmd.Parameters.AddWithValue("@lieuVente", connect.lieuVente);
                        cmd.Parameters.AddWithValue("@MatPrem", connect.MatPrem);
                        cmd.Parameters.AddWithValue("@Blem", connect.Blem);
                        cmd.Parameters.AddWithValue("@sexe", connect.sexe);
                        cmd.Parameters.AddWithValue("@lieunaiss", connect.lieunaisse);

                        cmd.Parameters.AddWithValue("@district", connect.district);
                        cmd.Parameters.Add("@debutnif", SqlDbType.Date).Value = DateTime.Parse(connect.Debut);
                        cmd.Parameters.AddWithValue("@sourcemat", connect.sourcemat);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("un(e) ARTISAN a été enregistrer " +
                        "veuillez metre à joure votre liste poure voire le nouveau artisan .");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exeption :" + ex.ToString());
            }
        }
        public void ModificationArtisan(ARTgs connect)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    DialogResult result = MessageBox.Show(
                    "Souhaitez-vous enregistrer les modifications ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
);

                    if (result != DialogResult.Yes)
                    {
                        MessageBox.Show("Action annulée.");
                        return;
                    }


                    connection.Open();
                    string sql = " UPDATE artisan SET Region=@Region, NetP = @NetP, DateNaisse = @DateNaisse, Adresse = @Adresse, QetC = @QetC , ContetMail = @ContetMail, Cin = @Cin, IMpro = @IMpro," +
                        " NIFstat = @NIFstat, GrpetAsso = @GrpetAsso, Filiere = @Filiere, Metier =  @Metier, ProduitFini = @ProduitFini, Debut = @Debut, DateRecens = @DateRecens, lieuVente = @lieuVente, MatPrem = @MatPrem, Blem = @Blem , sexe = @sexe , lieunaiss = @lieunaiss , district = @district , debutnif = @debutnif , sourcemat = @sourcemat WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", connect.Id);
                        cmd.Parameters.AddWithValue("@Region", connect.Region);
                        cmd.Parameters.AddWithValue("@NetP", connect.NetP);
                        cmd.Parameters.Add("@DateNaisse", SqlDbType.Date).Value = DateTime.Parse(connect.DateNaisse);
                        cmd.Parameters.AddWithValue("@Adresse", connect.Adresse);
                        cmd.Parameters.AddWithValue("@QetC", connect.QetC);
                        cmd.Parameters.AddWithValue("@ContetMail", connect.ContetMail);
                        cmd.Parameters.AddWithValue("@Cin", connect.Cin);
                        cmd.Parameters.AddWithValue("@IMpro", connect.IMpro);
                        cmd.Parameters.AddWithValue("@NIFstat", connect.NIFstat);
                        cmd.Parameters.AddWithValue("@GrpetAsso", connect.GrpetAsso);
                        cmd.Parameters.AddWithValue("@Filiere", connect.Filiere);
                        cmd.Parameters.AddWithValue("@Metier", connect.Metier);
                        cmd.Parameters.AddWithValue("@ProduitFini", connect.ProduitFini);
                        cmd.Parameters.Add("@Debut", SqlDbType.Date).Value = DateTime.Parse(connect.Debut);
                        cmd.Parameters.Add("@DateRecens", SqlDbType.Date).Value = DateTime.Parse(connect.DateRecens);
                        cmd.Parameters.AddWithValue("@lieuVente", connect.lieuVente);
                        cmd.Parameters.AddWithValue("@MatPrem", connect.MatPrem);
                        cmd.Parameters.AddWithValue("@Blem", connect.Blem);
                        cmd.Parameters.AddWithValue("@sexe", connect.sexe);
                        cmd.Parameters.AddWithValue("@lieunaiss", connect.lieunaisse);

                        cmd.Parameters.AddWithValue("@district", connect.district);
                        cmd.Parameters.Add("@debutnif", SqlDbType.Date).Value = DateTime.Parse(connect.Debut);
                        cmd.Parameters.AddWithValue("@sourcemat", connect.sourcemat);

                        cmd.ExecuteNonQuery();


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exeption :" + ex.ToString());
            }
        }

        public void SupretionArtisan(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {

                    connection.Open();
                    string sql = " Delete from artisan WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Voulez vous vraiment suprimer cette Artisandans ta base de donner ? .");
            }
        }
        //total des artisan
        public int GetTotalArtisans()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        //total des artisan homme
        public int GetTotalArtisansHomme()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan where sexe = 'Homme'";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        //total des artisan Femme
        public int GetTotalArtisansFemme()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan where sexe = 'Femme'";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        //echarge automatique du statistique
        // Déclaration dans une classe centrale ou statique
        public static class ArtisanEvents
        {
            public static event Action? ArtisanDataChanged;
            public static void NotifyArtisanChanged() => ArtisanDataChanged?.Invoke();
        }
        public int GetTotalArtisansHommeParCategorie(string categorie)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan WHERE Filiere = @categorie";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@categorie", categorie);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        public int GetTotalArtisansParDistrict(string district)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan WHERE district = @district";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@district", district);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }

        public int GetTotalArtisansNifstat0()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan where NIFstat = '' ";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        public int GetTotalArtisansNifstat()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Con))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM artisan where NIFstat != '' ";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du comptage des artisans : " + ex.Message);
                return -1;
            }
        }
        public Dictionary<string, int> GetTotalArtisansParDistrict()
        {
            var resultats = new Dictionary<string, int>();
            using (var conn = new SqlConnection(Con))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT district, COUNT(*) AS total FROM artisan GROUP BY district ORDER BY district", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string district = reader["district"].ToString();
                        int total = Convert.ToInt32(reader["total"]);
                        resultats[district] = total;
                    }
                }
            }
            return resultats;
        }

    }
}
