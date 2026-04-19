🚗 Autók és Rendelés rendszer
📌 Projekt leírás

Ez a projekt egy C# konzolos alkalmazás, amely egy egyszerű jármű bérlési rendszert valósít meg.
A rendszer lehetővé teszi járművek, megrendelők és bérlések kezelését, valamint biztosítja az üzleti szabályok betartását (pl. egy jármű nem bérelhető ki egyszerre több időszakra).

🧱 Felépítés (Architecture)

A projekt réteges felépítést követ:

🟢 1. UI réteg
Program.cs
Konzolos menürendszer
Felhasználói input kezelése
Navigáció a funkciók között
🟡 2. Üzleti logika (Business Logic)
Service.cs
A rendszer „agya”

Feladata:

validációk
üzleti szabályok kezelése
objektumok kezelése
döntéshozatal
🔵 3. Adatelérés (Data Access)
ABKezelo.cs

Feladata:

adatbázis kapcsolat
SQL műveletek (SELECT, INSERT, UPDATE, DELETE)
adatok betöltése objektumokká
🗄️ Adatbázis

A rendszer relációs adatbázist használ az alábbi táblákkal:

Jarmuvek
Autok
Motorok
Megrendelo
Berles

Kapcsolatok:

Autó/Motor → Jármű (öröklés jelleg)
Bérlés → Jármű + Megrendelő
⚙️ Fő funkciók
🚗 Jármű kezelés
Jármű felvétele (autó / motor)
Jármű módosítása
Jármű törlése
Jármű lista lekérdezése
👤 Megrendelő kezelés
Új megrendelő felvétele
Adatok módosítása
Törlés
Lista lekérdezés
📅 Bérlés kezelés
Bérlés létrehozása
Módosítás
Törlés
Lista lekérdezés
🧠 Üzleti logika (kiemelt rész)

A rendszer biztosítja, hogy:

👉 egy jármű nem bérelhető ki ugyanarra az időszakra kétszer

Ez LINQ segítségével lett megvalósítva:

if (berleslista.Any(b =>
    b.JarmuId == jarmuid &&
    idoszak.Kezdet < b.Idoszak.Vege &&
    idoszak.Vege > b.Idoszak.Kezdet))
{
    return false;
}

Ez ellenőrzi az időszakok átfedését.

🔄 Adatkezelés folyamata
Program induláskor:
list = ABKezelo.JarmuBeolvas();
Adatok betöltése listákba:
járművek
megrendelők
bérlések
Műveletek során:
lista frissítése
adatbázis frissítése
🧩 Használt technológiák
C# (.NET)
OOP (objektumorientált programozás)
LINQ
SQL adatbázis
ADO.NET (SqlConnection, SqlCommand)
Git & GitHub
Visual Studio
🛠️ Fejlesztési lépések

A projekt fejlesztése során:

Alap modellek létrehozása
(Jarmuvek, Autok, Motorok, Megrendelo, Berles)
Adatbázis struktúra kialakítása
Adatelérési réteg implementálása (ABKezelo)
Üzleti logika megírása (Service)
CRUD műveletek
validációk
bérlés ütközés ellenőrzés
Konzolos UI kialakítása (Program.cs)
Hibák javítása:
adatbetöltés javítása
bérlés logika finomítása
Verziókezelés:
Git inicializálás
commitok készítése
GitHub repository létrehozása
push
🌐 Verziókezelés

A projekt Git segítségével lett verziókezelve:

git init
git add .
git commit -m "elso commit"
git remote add origin <repo-url>
git push -u origin main
📌 További fejlesztési lehetőségek
Grafikus felület (WinForms / WPF)
Webes verzió (ASP.NET)
API réteg
Jogosultságkezelés
Tesztelés (unit tesztek)
👨‍💻 Készítette

C# fejlesztési gyakorlati projekt
Fókusz: üzleti logika, adatkezelés, rendszertervezés
