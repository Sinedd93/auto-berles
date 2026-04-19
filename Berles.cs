using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    public class Berles
    {
        #region Adattagok
        private int id;
        private int jarmuId;
        private int megrendeloId;
        private BerlesIdoszak idoszak;
        #endregion

        #region Konstruktor
        public Berles(int jarmuId,int megrendeloId,BerlesIdoszak idoszak)
        {
            this.JarmuId = jarmuId;
            this.MegrendeloId = megrendeloId;
            this.Idoszak = idoszak;
        }
        #endregion

        #region Alprogramok
        public override string ToString()
        {
            return $"Id:{Id}  Jarmuazonosító:({JarmuId}) Megrendeloazonosító:({MegrendeloId}) Bérlés kezdete:{idoszak.Kezdet.ToShortDateString()}-Bérlés vége:{idoszak.Vege.ToShortDateString()}";
        }
        #endregion


        #region Tulajdonságok
        public int JarmuId { get => jarmuId; set => jarmuId = value; }
        public int MegrendeloId { get => megrendeloId; set => megrendeloId = value; }
        public int Id { get => id; set => id = value; }
        public BerlesIdoszak Idoszak { get => idoszak; set => idoszak = value; }
        #endregion

    }
}
