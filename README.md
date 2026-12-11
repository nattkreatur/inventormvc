//////////////////////////////
//Hemsida för Slöjdmästaren///
//////////////////////////////

*****************************************************************************************************************************************************************
Om: 

Sidan är skapad med hjälp av .NET.Asp MVC.
En hemsida med produkter och kontaktinformation till en slöjdlärare och uppfinnare som kallar sig för Slöjdmästaren.

*****************************************************************************************************************************************************************

Hur du startar programmet:

Förutsatt att du har .NET SDK installerat så börjar du med att klona ner repot till din hårddisk.
Därefter ställer du dig i root-mappen, detta kan du göra genom terminalen eller i Windows genom att högerklicka på mappen och välja "Öppna i terminal".
Kör kommandot dotnet run(eller dotnet watch) för att starta en lokal server. Du kan sedan titta på sidan genom den localhost-adress som visas i terminalen.

*****************************************************************************************************************************************************************

Om struktur:

Strukturen är byggd efter MVC-mönstret(Models, Views, Controllers).

Under Home controller ligger startsidan och kontakt-sidan. De delar controller för att de har samma ansvarsområde, att presentera enkel textpresentation.

Under Product controller ligger indexsidan för produkter. Product har ett helt eget ansvarsområde och är därför separerad från Home.
Själva produkterna skapas som objekt i MockProductRepository. De är instanser av Product-klassen och läggs till i en lista.
Produkterna hämtas som IEnumerable genom egenskapen AllProducts. IEnumerable är bra här för att det inte är beronde av en viss typ av lista så listan kan lätt bytas ut.

Sedan används ett interface för att för att controllern ska kunna hämta listan med produkter från från Models och presentera dem i Views.
Tanken är att MockProductRepository senare ska kunna ersättas och resten av koden ska isåfall fortsatt kunna stå sig bra.

Fördelen med strukturen som helhet är att produkterna samlas på ett ställe och att sortimentet enkelt kan uppdateras.

*****************************************************************************************************************************************************************

