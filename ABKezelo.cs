using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public class ABKezelo
    {
        #region Adattagok
        static SqlConnection connection;
        static SqlCommand command;
        #endregion

        #region Alprogramok
        public static void Connection()
        {
            try
            {
                connection = new SqlConnection();
                connection.ConnectionString = ConfigurationManager.ConnectionStrings["Berlesek"].ConnectionString;
                connection.Open();

                command = new SqlCommand();
                command.Connection = connection;

            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void Disconect()
        {
            try
            {
                connection.Close();
                command.Dispose();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static List<Jarmuvek> JarmuBeolvas()
        {
            try
            {
                List<Jarmuvek> lista = new List<Jarmuvek>();

                command.CommandText = @"
               SELECT j.Id, j.Rendszam, j.Evjarat,
               a.AutoTipus, a.Km AS KmAuto,
               m.MotorTipus, m.Km AS KmMotor
               FROM Jarmuvek j
               LEFT JOIN Autok a ON j.Id = a.Id
               LEFT JOIN Motorok m ON j.Id = m.Id";

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string rendszam = reader["Rendszam"].ToString();
                        DateTime evjarat = (DateTime)reader["Evjarat"];

                        if (reader["AutoTipus"] != DBNull.Value)
                        {
                            AutoTipus autoTipus = (AutoTipus)(int)reader["AutoTipus"];
                            int km = (int)reader["KmAuto"];

                            var autok = new Autok(autoTipus, km, rendszam, evjarat);
                            autok.Id = id;

                            lista.Add(autok);
                        }
                        else if (reader["MotorTipus"] != DBNull.Value)
                        {
                            MotorTipus motorTipus = (MotorTipus)(int)reader["MotorTipus"];
                            int km = (int)reader["KmMotor"];

                            var motorok = new Motorok(motorTipus, km, rendszam, evjarat);
                            motorok.Id = id;

                            lista.Add(motorok);
                        }

                    }

                    reader.Close();
                }
                return lista;
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static List<Megrendelo> MegrendeloBeolvas()
        {
            try
            {
                List<Megrendelo> lista = new List<Megrendelo>();

                command.CommandText = "SELECT * FROM [Megrendelo]";

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string nev = reader["Nev"].ToString();
                        string email = reader["Email"].ToString();
                        string lakcim = reader["Lakcim"].ToString();
                        string telefon = reader["Telefon"].ToString();

                        var megrendelo = new Megrendelo(nev,email,lakcim, telefon);
                        megrendelo.Id = id;
                        lista.Add(megrendelo);
                    }
                    reader.Close();
                }

                return lista;
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static List<Berles> BerlesBeolvas()
        {
            try
            {
                List<Berles> lista = new List<Berles>();

                command.CommandText = "SELECT * FROM [Berles]";

                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        int jarmuid = (int)reader["JarmuId"];
                        int megrendeloId = (int)reader["MegrendeloId"];
                        DateTime kezdet = (DateTime)reader["Kezdet"];
                        DateTime vege = (DateTime)reader["Vege"];

                        var idoszak = new BerlesIdoszak(kezdet, vege);

                        var berles = new Berles(jarmuid, megrendeloId, idoszak);
                        berles.Id = id;
                        lista.Add(berles);
                    }
                    reader.Close();
                }

                return lista;
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void JarmuFelvetel(Jarmuvek uj)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "INSERT INTO [Jarmuvek] ([Rendszam],[Evjarat]) OUTPUT INSERTED.Id VALUES(@r,@e)";

                command.Parameters.AddWithValue("@r", uj.Rendszam);
                command.Parameters.AddWithValue("@e", uj.Evjarat);

                uj.Id = (int)command.ExecuteScalar();

                command.Parameters.Clear();

                if(uj is Autok auto)
                {
                    command.CommandText = "INSERT INTO [Autok] (Id,AutoTipus,Km) VALUES(@i,@a,@k)";

                    command.Parameters.AddWithValue("@i", uj.Id);
                    command.Parameters.AddWithValue("@a", (int)auto.AutoTipus);
                    command.Parameters.AddWithValue("@k", auto.Km);
                }
                else if(uj is Motorok motor)
                {
                    command.CommandText = "INSERT INTO [Motorok] (Id,MotorTipus,Km) VALUES(@i,@m,@k)";

                    command.Parameters.AddWithValue("@i", uj.Id);
                    command.Parameters.AddWithValue("@m", (int)motor.MotorTipus);
                    command.Parameters.AddWithValue("@k", motor.Km);
                }

                command.ExecuteNonQuery();
                    
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void JarmuModositas(Jarmuvek modosit)
        {
            try
            {
                command.Parameters.Clear();

                command.CommandText = "UPDATE [Jarmuvek] SET [Rendszam] = @r, [Evjarat] = @e WHERE [Id] = @i";
                command.Parameters.AddWithValue("@i", modosit.Id);
                command.Parameters.AddWithValue("@r", modosit.Rendszam);
                command.Parameters.AddWithValue("@e", modosit.Evjarat);

                command.ExecuteNonQuery();

                command.Parameters.Clear();

                if(modosit is Autok auto)
                {
                    command.CommandText = "UPDATE [Autok] SET [AutoTipus] = @a, [Km] = @k WHERE [Id] = @i";

                    command.Parameters.AddWithValue("@i", modosit.Id);
                    command.Parameters.AddWithValue("@a", (int)auto.AutoTipus);
                    command.Parameters.AddWithValue("@k", auto.Km);

                    command.ExecuteNonQuery();
                }
                else if(modosit is Motorok motor)
                {
                    command.CommandText = "UPDATE [Motorok] SET [MotorTipus] = @m, [Km] = @k WHERE [Id] = @i";

                    command.Parameters.AddWithValue("@i", modosit.Id);
                    command.Parameters.AddWithValue("@m", (int)motor.MotorTipus);
                    command.Parameters.AddWithValue("@k", motor.Km);

                    command.ExecuteNonQuery();
                }
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void JarmuTörlés(Jarmuvek torles)
        {
            try
            {
                command.Parameters.Clear();

                if (torles is Autok)
                {
                    command.CommandText = "DELETE FROM [Autok] WHERE [Id] = @i";
                    command.Parameters.AddWithValue("@i", torles.Id);
                    command.ExecuteNonQuery();
                }
                else if (torles is Motorok)
                {
                    command.CommandText = "DELETE FROM [Motorok] WHERE [Id] = @i";
                    command.Parameters.AddWithValue("@i", torles.Id);
                    command.ExecuteNonQuery();
                }

                command.Parameters.Clear();

                command.CommandText = "DELETE FROM [Jarmuvek] WHERE [Id] = @i";
                command.Parameters.AddWithValue("@i", torles.Id);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void MegrendeloFelvetel(Megrendelo uj)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "INSERT INTO [Megrendelo] ([Nev],[Email],[Lakcim],[Telefon]) OUTPUT INSERTED.Id VALUES (@n,@e,@l,@t)";

                command.Parameters.AddWithValue("@n", uj.Nev);
                command.Parameters.AddWithValue("@e", uj.Email);
                command.Parameters.AddWithValue("@l",uj.Lakcim);
                command.Parameters.AddWithValue("@t", uj.Telefon);

                uj.Id = (int)command.ExecuteScalar();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void MegrendeloModositas(Megrendelo modositas)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "UPDATE [Megrendelo] SET [Nev] = @n,[Email] = @e ,[Lakcim] = @l,[Telefon] = @t WHERE [Id] = @i";

                command.Parameters.AddWithValue("@i", modositas.Id);
                command.Parameters.AddWithValue("@n", modositas.Nev);
                command.Parameters.AddWithValue("@e", modositas.Email);
                command.Parameters.AddWithValue("@l", modositas.Lakcim);
                command.Parameters.AddWithValue("@t", modositas.Telefon);

                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void MegrendeloTorles(Megrendelo torles)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "DELETE FROM [Megrendelo] WHERE [Id] = @i";

                command.Parameters.AddWithValue("@i", torles.Id);

                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void BerlesFelvetel(Berles uj)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "INSERT INTO [Berles] ([JarmuId],[MegrendeloId],[Kezdet],[Vege]) OUTPUT INSERTED.Id VALUES (@j,@m,@k,@v)";

                command.Parameters.AddWithValue("@j", uj.JarmuId);
                command.Parameters.AddWithValue("@m", uj.MegrendeloId);
                command.Parameters.AddWithValue("@k", uj.Idoszak.Kezdet);
                command.Parameters.AddWithValue("@v", uj.Idoszak.Vege);

                uj.Id = (int)command.ExecuteScalar();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void BerlesModositas(Berles modositas)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "UPDATE [Berles] SET [JarmuId] = @j,[MegrendeloId] = @m,[Kezdet] = @k,[Vege] = @v WHERE [Id] = @i";

                command.Parameters.AddWithValue("@i", modositas.Id);
                command.Parameters.AddWithValue("@j", modositas.JarmuId);
                command.Parameters.AddWithValue("@m",modositas.MegrendeloId);
                command.Parameters.AddWithValue("@k", modositas.Idoszak.Kezdet);
                command.Parameters.AddWithValue("@v", modositas.Idoszak.Vege);

                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        public static void BerlesTorles(Berles torles)
        {
            try
            {
                command.Parameters.Clear();
                command.CommandText = "DELETE FROM [Berles] WHERE [Id] = @i";

                command.Parameters.AddWithValue("@i", torles.Id);

                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                throw new ABKivetel(ex.Message);
            }
        }
        #endregion
    }
}
