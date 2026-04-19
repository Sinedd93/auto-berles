using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Autok_és_Rendeles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Service services = new Service();
            string ujra = "";


            do
            {
                Console.WriteLine(".....Menü.....");
                Console.WriteLine("1.Jármű fevétele");
                Console.WriteLine("2.Jármű módosítása");
                Console.WriteLine("3.Jármű törlése");
                Console.WriteLine("4.Megrendelő felvétel");
                Console.WriteLine("5.Megrendelő Módosítás");
                Console.WriteLine("6.Megrendelő Törlés");
                Console.WriteLine("7.Bérlés felvétel");
                Console.WriteLine("8.Bérlés módosítás");
                Console.WriteLine("9.Bérlés törlés");
                Console.WriteLine("10.Megrendelők Lista");
                Console.WriteLine("11.Bérlések Lista");
                Console.WriteLine("12.Jármű Lista");
                ujra = Console.ReadLine();

                

                if(ujra == "1")
                {
                    string valasz = "";

                    do
                    {
                        Console.WriteLine("1.Autók 2.Motorok");
                        valasz = Console.ReadLine();

                        if(valasz == "1")
                        {
                            bool siker = false;
                            string rendszam = "";
                            do
                            {
                                Console.Write("Adja meg a rendszámot:");
                                rendszam = Console.ReadLine();

                                if (string.IsNullOrEmpty(rendszam))
                                {
                                    Console.WriteLine("A rendszám megadása kötelező!");
                                }
                                else
                                {
                                    siker = true;
                                }
                            }
                            while (!siker);

                            bool siker2 = false;
                            DateTime datum;

                            do
                            {
                                Console.Write("Adja meg a dátumot (pl: 2000-01-01): ");

                                if (DateTime.TryParse(Console.ReadLine(), out datum))
                                {
                                    siker2 = true;
                                }
                                else
                                {
                                    Console.WriteLine("Nem megfelelő dátum formátum!");
                                }

                            }
                            while (!siker2);

                            

                            foreach(var l in services.GetAllAutotipus())
                            {
                                Console.WriteLine(l.ToString());
                            }

                            Console.WriteLine("Adja meg az autó típusát:");
                            AutoTipus autotipus;

                            while(!Enum.TryParse(Console.ReadLine(),true,out autotipus))
                            {
                                Console.WriteLine("Nem megfelelő autótípus... Próbáld újra:");
                            }

                            int km;

                            Console.Write("Adja meg a km/h állást: ");

                            while (!int.TryParse(Console.ReadLine(), out km) || km <= 0)
                            {
                                Console.Write("Hibás km... Próbáld újra: ");
                            }

                            try
                            {
                                services.Autofelvetel(autotipus, km, rendszam, datum);
                            }
                            catch(ArgumentException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        else if(valasz == "2")
                        {
                            bool siker = false;
                            string rendszam = "";
                            do
                            {
                                Console.Write("Adja meg a rendszámot:");
                                rendszam = Console.ReadLine();

                                if (string.IsNullOrEmpty(rendszam))
                                {
                                    Console.WriteLine("A rendszám megadása kötelező!");
                                }
                                else
                                {
                                    siker = true;
                                }
                            }
                            while (!siker);

                            bool siker2 = false;
                            DateTime datum;

                            do
                            {
                                Console.Write("Adja meg a dátumot (pl: 2000-01-01): ");

                                if (DateTime.TryParse(Console.ReadLine(), out datum))
                                {
                                    siker2 = true;
                                }
                                else
                                {
                                    Console.WriteLine("Nem megfelelő dátum formátum!");
                                }

                            }
                            while (!siker2);

                            foreach(var l in services.GetAllMotortipus())
                            {
                                Console.WriteLine(l.ToString());
                            }

                            Console.WriteLine("Adja meg az autó típusát:");
                            MotorTipus motortipus;

                            while (!Enum.TryParse(Console.ReadLine(), true, out motortipus))
                            {
                                Console.WriteLine("Nem megfelelő autótípus... Próbáld újra:");
                            }

                            bool siker3 = false;
                            int km = 0;
                            do
                            {
                                Console.Write("Adja meg a km/h állást:");
                                km = Convert.ToInt32(Console.ReadLine());
                                siker3 = true;
                            }
                            while (!siker3);

                            try
                            {
                                services.MotorFelvétel(motortipus, km, rendszam, datum);
                            }
                            catch(ArgumentException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }


                    }
                    while (valasz != "1" && valasz != "2");
                }
                else if(ujra == "2")
                {
                    foreach(var l in services.GetAll())
                    {
                        Console.WriteLine(l.ToString());
                    }

                    int id;
                    Console.Write("Add meg az ID-t: ");

                    while (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.Write("Hibás ID! Próbáld újra: ");
                    }

                    
                    Console.Write("Új rendszám: ");
                    string rendszam = Console.ReadLine();

                    DateTime datum;

                    Console.Write("Adja meg az új éjváratot:");

                    while (!DateTime.TryParse(Console.ReadLine(), out datum))
                    {
                        Console.Write("Hibás dátum... Próbáld újra");
                    }

                    int km;
                    Console.Write("Új km: ");
                    while (!int.TryParse(Console.ReadLine(), out km) || km <= 0)
                    {
                        Console.Write("Hibás km... Próbáld újra:");
                    }

                    

                    Console.WriteLine("1.Autó 2.Motor");
                    string tipusValasz = Console.ReadLine();

                    

                    if (tipusValasz == "1")
                    {
                        foreach(var l in services.GetAll())
                        {
                            Console.WriteLine(l.ToString());
                        }

                        AutoTipus autoTipus;
                        Console.Write("Adjon meg egy új autó típust:");
                        while (!Enum.TryParse(Console.ReadLine(), true, out autoTipus))
                        {
                            Console.WriteLine("Hibás típus... Próbáld újra");
                        }

                        if (!services.AutoModositas(id, rendszam, datum, km, autoTipus))
                        {
                            Console.WriteLine("Nincs ilyen ID vagy nem autó!");
                        }
                        else
                        {
                            Console.WriteLine("Sikeres módosítás!");
                        }
                    }
                    else if (tipusValasz == "2")
                    {
                        foreach(var l in services.GetAll())
                        {
                            Console.WriteLine(l.ToString());
                        }

                        MotorTipus motorTipus;
                        Console.Write("Adjon meg egy új motor típust:");
                        while (!Enum.TryParse(Console.ReadLine(), true, out motorTipus))
                        {
                            Console.WriteLine("Hibás típus... Próbáld újra:");
                        }

                        if (!services.MotorModositas(id, rendszam, datum, km, motorTipus))
                        {
                            Console.WriteLine("Nincs ilyen ID vagy nem motor!");
                        }
                        else
                        {
                            Console.WriteLine("Sikeres módosítás!");
                        }
                    }


                }
                else if(ujra == "3")
                {
                    foreach(var l in services.GetAll())
                    {
                        Console.WriteLine(l.ToString());
                    }

                    int id;
                    Console.Write("Add meg az ID-t: ");

                    while (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.Write("Hibás ID! Próbáld újra: ");
                    }

                    if (!services.JarmuTorles(id))
                    {
                        Console.WriteLine("Nincs ilyen ID!");
                    }
                    else
                    {
                        Console.WriteLine("Sikeres törlés!");
                    }
                }
                else if(ujra == "4")
                {
                    string nev = "";
                    bool siker = false;
                    do
                    {
                        Console.Write("Adja meg a megrendelő nevét:");
                        nev = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(nev))
                        {
                            Console.WriteLine("A név megadása kötelező!");
                        }
                        else
                        {
                            siker = true;
                        }
                    }
                    while (!siker);

                    string email = "";
                    bool siker2 = false;
                    do
                    {
                        Console.Write("Adja meg az Emailt:");
                        email = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(email))
                        {
                            Console.WriteLine("Az email megadása kötelező!");
                        }
                        else
                        {
                            siker2 = true;
                        }
                    }
                    while (!siker2);

                    string lakcim = "";
                    bool siker3 = false;

                    do
                    {
                        Console.Write("Adja meg a lakcímet:");
                        lakcim = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(lakcim))
                        {
                            Console.WriteLine("A lakcím megadása kötelező!");
                        }
                        else
                        {
                            siker3 = true;
                        }
                    }
                    while (!siker3);

                    string telefon = "";
                    bool siker4 = false;

                    do
                    {
                        Console.Write("Adja meg a telefonszámot:");
                        telefon = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(telefon))
                        {
                            Console.WriteLine("A telefonszám megadása kötelező!");
                        }
                        else
                        {
                            siker4 = true;
                        }
                    }
                    while (!siker4);

                    try
                    {
                        services.MegrendeloFelvetel(nev, email, lakcim, telefon);
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
                else if(ujra == "5")
                {
                    foreach(var m in services.GetAllMegrendelo())
                    {
                        Console.WriteLine(m.ToString());
                    }

                    int id;

                    Console.Write("Adja meg az ID-t:");

                    while (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Nincs Ilyen ID-val rendelkező személy... Próbáld újra:");
                    }



                    string nev = "";
                    bool siker = false;

                    do
                    {
                        Console.Write("Adja meg az új nevet:");
                        nev = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(nev))
                        {
                            Console.WriteLine("A név megadása kötelező!");
                        }
                        else
                        {
                            siker = true;
                        }
                    }
                    while(!siker);

                    string email = "";
                    bool siker2 = false;

                    do
                    {
                        Console.Write("Adja meg az új Emailt:");
                        email = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(email))
                        {
                            Console.WriteLine("Az email megadása kötelező!");
                        }
                        else
                        {
                            siker2 = true;
                        }
                    }
                    while(!siker2);

                    string lakcim = "";
                    bool siker3 = false;

                    do
                    {
                        Console.Write("Adja meg az új lakcímet:");
                        lakcim = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(lakcim))
                        {
                            Console.WriteLine("A lakcím megadása kötelező!");
                        }
                        else
                        {
                            siker3 = true;
                        }
                    }
                    while(!siker3);

                    string telefon = "";
                    bool siker4 = false;

                    do
                    {
                        Console.Write("Adja meg az új telefonszámot:");
                        telefon = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(telefon))
                        {
                            Console.WriteLine("A telefonszám megadása kötelező!");
                        }
                        else
                        {
                            siker4 = true;
                        }
                    }
                    while(!siker4);

                    try
                    {
                        if (services.MegrendeloModositas(id, nev, email, lakcim, telefon))
                        {
                            Console.WriteLine("Sikeres módosítás!");
                        }
                       
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }


                }
                else if(ujra == "6")
                {
                    foreach (var m in services.GetAllMegrendelo())
                    {
                        Console.WriteLine(m.ToString());
                    }

                    int id;

                    Console.Write("Adja meg az ID-t:");

                    while(!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.Write("Nincs ilyen ID... Próbáld újra:");
                    }

                    if (services.MegrendeloTorles(id))
                    {
                        Console.WriteLine("Sikeres Törlés!");
                    }
                }
                else if(ujra == "7")
                {
                    foreach(var j in services.GetAll())
                    {
                        Console.WriteLine(j.ToString());
                    }



                    int jarmuid = 0;
                    int megrendeloid;
                    Console.Write("Adja meg a keresett jármű ID-t:");

                    

                    while (!int.TryParse(Console.ReadLine(),out jarmuid))
                    {
                        Console.Write("Nincs ilyen ID... Próbáld újra:");
                    }

                    foreach (var m in services.GetAllMegrendelo())
                    {
                        Console.WriteLine(m.ToString());
                    }

                    Console.Write("Adja meg a keresett megrendelő ID-t: ");

                    while(!int.TryParse(Console.ReadLine(),out megrendeloid))
                    {
                        Console.Write("Nincs ilyen ID... Próbáld újra:");
                    }


                    DateTime kezdet;
                    DateTime vege;

                    while (true)
                    {
                        Console.Write("Adja meg a bérlés kezdetét:");

                        if (!DateTime.TryParse(Console.ReadLine(), out kezdet))
                        {
                            Console.WriteLine("Hibás dátum!");
                            continue;
                        }

                        if (kezdet < DateTime.Now)
                        {
                            Console.WriteLine("Nem lehet múltbeli dátum!");
                            continue;
                        }

                        break;
                    }

                    while (true)
                    {
                        Console.Write("Adja meg a bérlés végét:");

                        if (!DateTime.TryParse(Console.ReadLine(), out vege))
                        {
                            Console.WriteLine("Hibás dátum!");
                            continue;
                        }

                        if (vege <= kezdet)
                        {
                            Console.WriteLine("A vége legyen nagyobb mint a kezdete!");
                            continue;
                        }

                        break;
                    }

                    var idoszak = new BerlesIdoszak(kezdet, vege);

                    try
                    {
                        if(services.BerlesFelvetel(jarmuid,megrendeloid, idoszak))
                        {
                            Console.WriteLine("Sikeres felvétel");
                        }
                        else
                        {
                            Console.WriteLine("A jarmu már fogalt vagy hibás adat!");
                        }
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    
                    
                }
                else if(ujra == "8")
                {
                    foreach(var b in services.GetAllBerles())
                    {
                        Console.WriteLine(b.ToString());
                    }

                    int id;

                    Console.Write("A módosításhoz adja meg az ID-t");

                    while(!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.Write("Nincs ilyen ID... Próbáld újra:");
                    }

                    int jarmuid;

                    Console.Write("Adja meg az új JarmuId-t:");

                    while(!int.TryParse(Console.ReadLine(),out jarmuid))
                    {
                        Console.Write("Nincs ilyen jarmuID... Próbáld újra:");
                    }

                    int megrendeloid;

                    Console.Write("Adja meg az új MegrendeloID-t:");

                    while(!int.TryParse(Console.ReadLine(),out megrendeloid))
                    {
                        Console.Write("Nincs ilyen MegrendeloID... Próbáld újra:");
                    }


                    DateTime kezdet;
                    DateTime vege;

                    while (true)
                    {
                        Console.Write("Adja meg az új bérlés kezdetét:");

                        if (!DateTime.TryParse(Console.ReadLine(), out kezdet))
                        {
                            Console.WriteLine("Hibás dátum!");
                            continue;
                        }

                        if (kezdet < DateTime.Now)
                        {
                            Console.WriteLine("Nem lehet múltbeli dátum!");
                            continue;
                        }

                        break;
                    }

                    while (true)
                    {
                        Console.Write("Adja meg az új bérlés végét:");

                        if (!DateTime.TryParse(Console.ReadLine(), out vege))
                        {
                            Console.WriteLine("Hibás dátum!");
                            continue;
                        }

                        if (vege <= kezdet)
                        {
                            Console.WriteLine("A vége legyen nagyobb mint a kezdete!");
                            continue;
                        }

                        break;
                    }

                    var ujidoszak = new BerlesIdoszak(kezdet, vege);

                    if (services.BerlesModositas(id, jarmuid, megrendeloid, ujidoszak))
                    {
                        Console.WriteLine("Sikeres módosítás!");
                    }


                }
                else if(ujra == "9")
                {
                    foreach(var b in services.GetAllBerles())
                    {
                        Console.WriteLine(b.ToString());
                    }

                    int id;

                    Console.Write("Adj meg bérlés ID-t:");

                    while(!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.Write("Nincs ilyen ID... Próbáld újra:");
                    }

                    if (services.BerlesTorles(id))
                    {
                        Console.WriteLine("Sikeres törlés!");
                    }
                }
                else if(ujra == "10")
                {
                    foreach(var m in services.GetAllMegrendelo())
                    {
                        Console.WriteLine(m.ToString());
                    }
                }
                else if(ujra == "11")
                {
                    foreach(var b in services.GetAllBerles())
                    {
                        Console.WriteLine(b.ToString());
                    }
                }
                else if(ujra == "12")
                {
                    foreach(var j in services.GetAll())
                    {
                        Console.WriteLine(j.ToString());
                    }
                }
                

                Console.WriteLine();

                Console.WriteLine("Szeretne új műveletet végezni?(Igen/Nem):");
                ujra = Console.ReadLine().ToLower();
            }
            while (ujra.ToLower() == "igen");
        }
    }
}
