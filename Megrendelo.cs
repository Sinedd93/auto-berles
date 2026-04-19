using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public class Megrendelo
    {
        #region Adattagok
        private int id;
        private string nev;
        private string email;
        private string lakcim;
        private string telefon;
        #endregion

        #region Konstruktor
        public Megrendelo(string nev,string email,string lakcim,string telefon)
        {
            this.Nev = nev;
            this.Email = email;
            this.Lakcim = lakcim;
            this.Telefon = telefon;
        }
        #endregion

        #region Alprogramok
        public override string ToString()
        {
            return $"Id:{Id} --> Név:{Nev} (Email:{Email}) -> Lakcím:{Lakcim} -> Telefon:{Telefon}";
        }
        #endregion

        #region Tulajdonságok
        public int Id { get => id; set => id = value; }
        public string Nev
        {
            get => nev;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("A név megadása kötelező!");
                }
                else
                {
                    nev = value;
                }
            }
        }
        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Az email megadása kötelező!");
                }
                else
                {
                    email = value;
                }
            }
        }
        public string Lakcim
        {
            get => lakcim;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("A lakcím megadása kötelező!");
                }
                else
                {
                    lakcim = value;
                }
            }
        }
        public string Telefon
        {
            get => telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("A telefonszám megadása kötelező!");
                }
                else
                {
                    telefon = value;
                }
            }
        }
        #endregion
    }
}
