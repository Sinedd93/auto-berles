using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public abstract class Jarmuvek
    {
        #region Adattagok;
        private string rendszam;
        private DateTime evjarat;
        private int id;
        #endregion

        #region Konstruktor
        public Jarmuvek(string rendszam,DateTime evjarat)
        {
            this.Rendszam = rendszam;
            this.Evjarat = evjarat;
        }
        #endregion

        #region Alprogramok
        public override string ToString()
        {
            return $"Id:{id} --> Rendszam:{Rendszam}  Évjarat:{Evjarat.ToShortDateString()}";
        }
        #endregion

        #region Tulajdonságok
      
        public string Rendszam
        {
            get => rendszam;
            set
            {
                if (value.Length != 7)
                {
                    throw new ArgumentException("A rendszámnak 7 karakter hosszúnak kell lennie!");
                }
                else
                {
                    rendszam = value;
                }
            }
        }
        public DateTime Evjarat
        {
            get => evjarat;
            set
            {
                if(value > DateTime.Now)
                {
                    throw new ArgumentException("Az évjárat nem lehet a jövőben!");
                }
                else
                {
                    evjarat = value;
                }
            }
        }

        public int Id { get => id; set => id = value; }
        #endregion
    }
}
