using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public enum AutoTipus
    {
        Mercedes,Audi,BMW,Toyota,Opel,Skoda,Seat,Honda,Mazda
    }
    public class Autok : Jarmuvek
    {
        #region Adattagok
        private AutoTipus autotipus;
        private int km;
        #endregion

        #region Konstruktor
       
        public Autok(AutoTipus autotipus,int km,string rendszam,DateTime evjarat)
            :base(rendszam,evjarat)
        {
            this.AutoTipus = autotipus;
            this.Km = km;
        }
        #endregion

        #region Alprogramok
        public override string ToString()
        {
            return $"{base.ToString()}-->Autótipus:{AutoTipus} Km:{Km}";
        }
        #endregion

        #region Tulajdonságok
        
        public AutoTipus AutoTipus
        {
            get => autotipus; set => autotipus = value;
        }
        public int Km
        {
            get => km;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("A km nem lehet nulla és megadésa kötelező!");
                }
                else
                {
                    km = value;
                }
            }
        }

        
        #endregion
    }
}
