using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public class Service
    {
        #region Adattagok
        private List<Jarmuvek> list;
        private List<Megrendelo> megrendelolista;
        private List<Berles> berleslista;
        #endregion

        #region Konstruktor
        public Service()
        {
            ABKezelo.Connection();
            list = ABKezelo.JarmuBeolvas();
            megrendelolista = ABKezelo.MegrendeloBeolvas();
            berleslista = ABKezelo.BerlesBeolvas();
            
        }
        #endregion

        #region Alprogramok
        public void Autofelvetel(AutoTipus autotipus,int km,string rendszam,DateTime evjarat)
        {
            var jarmu = new Autok(autotipus, km,rendszam, evjarat);
            list.Add(jarmu);
            ABKezelo.JarmuFelvetel(jarmu);
            list = ABKezelo.JarmuBeolvas();
            
        }
        public void MotorFelvétel(MotorTipus motortipus,int km,string rendszam,DateTime evjarat)
        {
            var jarmu = new Motorok(motortipus, km,rendszam, evjarat);
            list.Add(jarmu);
            ABKezelo.JarmuFelvetel(jarmu);
            list = ABKezelo.JarmuBeolvas();
            
        }
        public bool AutoModositas(int id,string rendszam,DateTime evjarat,int km,AutoTipus tipus)
        {
            var talalt = list.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;

            talalt.Rendszam = rendszam;
            talalt.Evjarat = evjarat;

            if(talalt is Autok auto)
            {
                auto.AutoTipus = (AutoTipus)tipus;
                auto.Km = km;
            }

            ABKezelo.JarmuModositas(talalt);
            
            return true;
        }
        public bool MotorModositas(int id, string rendszam, DateTime evjarat, int km, MotorTipus tipus)
        {
            var talalt = list.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;

            talalt.Rendszam = rendszam;
            talalt.Evjarat = evjarat;

            if (talalt is Motorok motor)
            {
                motor.MotorTipus = tipus;
                motor.Km = km;
            }

            ABKezelo.JarmuModositas(talalt);

            return true;
        }
        public bool JarmuTorles(int id)
        {
            var talalt = list.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;
            list.Remove(talalt);
            ABKezelo.JarmuTörlés(talalt);
            return true;
        }
        public List<Jarmuvek> GetAll()
        {
            return list.ToList();
        }
        public List<Megrendelo> GetAllMegrendelo()
        {
            return megrendelolista.ToList();
        }
        public List<Berles> GetAllBerles()
        {
            return berleslista.ToList();
        }
        public List<AutoTipus> GetAllAutotipus()
        {
            return Enum.GetValues(typeof(AutoTipus)).Cast<AutoTipus>().ToList();
        }
        public List<MotorTipus> GetAllMotortipus()
        {
            return Enum.GetValues(typeof(MotorTipus)).Cast<MotorTipus>().ToList();
        }
        public void MegrendeloFelvetel(string nev,string email,string lakcim,string telefon)
        {
            var megrendelo = new Megrendelo(nev, email, lakcim, telefon);
            megrendelolista.Add(megrendelo);
            ABKezelo.MegrendeloFelvetel(megrendelo);
            megrendelolista = ABKezelo.MegrendeloBeolvas();
            
        }
        public bool MegrendeloModositas(int id,string nev,string email,string lakcim,string telefon)
        {
            var talalt = megrendelolista.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;

            talalt.Nev = nev;
            talalt.Email = email;
            talalt.Lakcim = lakcim;
            talalt.Telefon = telefon;

            ABKezelo.MegrendeloModositas(talalt);

            return true;
        }
        public bool MegrendeloTorles(int id)
        {
            var talalt = megrendelolista.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;

            megrendelolista.Remove(talalt);
            ABKezelo.MegrendeloTorles(talalt);

            return true;
        }
        public bool BerlesFelvetel(int jarmuid,int megrendeloid,BerlesIdoszak idoszak)
        {
            var talaljarmu = list.FirstOrDefault(x => x.Id == jarmuid);
            var talaltmegrendelo = megrendelolista.FirstOrDefault(x => x.Id == megrendeloid);
            

            if(talaljarmu == null || talaltmegrendelo == null)
                return false;


            if (berleslista.Any(b =>
                    b.JarmuId == jarmuid &&
                    idoszak.Kezdet < b.Idoszak.Vege &&
                    idoszak.Vege > b.Idoszak.Kezdet))
            {
                return false;
            }

            var berles = new Berles(jarmuid, megrendeloid, idoszak);
            berleslista.Add(berles);
            ABKezelo.BerlesFelvetel(berles);
            berleslista = ABKezelo.BerlesBeolvas();

            return true;

        }
        public bool BerlesModositas(int id,int jarmuid,int megrendeloid,BerlesIdoszak idoszak)
        {
            var talalt = berleslista.FirstOrDefault(x => x.Id == id);

            if (talalt == null)
                return false;

           

            foreach (var b in berleslista)
            {
                if(b.Id != id)
                {
                    if (b.JarmuId == jarmuid)
                    {
                        if (idoszak.Kezdet < b.Idoszak.Vege &&
                            idoszak.Vege > b.Idoszak.Kezdet)
                        {
                            return false;
                        }
                    }
                }
                
            }

            talalt.JarmuId = jarmuid;
            talalt.MegrendeloId = megrendeloid;
            talalt.Idoszak = idoszak;

            ABKezelo.BerlesModositas(talalt);
            

            return true;
        }
        public bool BerlesTorles(int id)
        {
            var talalt = berleslista.FirstOrDefault(x => x.Id == id);

            if(talalt == null)
                return false;

            berleslista.Remove(talalt);

            ABKezelo.BerlesTorles(talalt);
            

            return true;
        }
       
        #endregion
    }
}
