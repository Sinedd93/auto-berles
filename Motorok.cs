using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public enum MotorTipus
    {
        Yamaha,BMW,Harley,Ninja,Kawasaki
    }
    public class Motorok:Jarmuvek
    {
        #region Adattagok
        
        private MotorTipus motortipus;
        private int km;
        #endregion

        #region Konstruktor
      
        public Motorok(MotorTipus motortipus,int km,string rendszam,DateTime evjarat)
            :base(rendszam,evjarat)
        {
            
            this.MotorTipus = motortipus;
            this.Km = km;
        }
        #endregion

        #region Alprogramok
        public override string ToString()
        {
            return $"{base.ToString()}-->Motortipus:{MotorTipus} Km:{Km}";
        }
        #endregion

        #region Tulajdonságok
        public MotorTipus MotorTipus
        {
            get => motortipus;
            set => motortipus = value;
        }
        public int Km
        {
            get => km;
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("A km megadása kötelező és nem lehet nulla!");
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
