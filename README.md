Hemsida för Slöjdmästaren

Om: 

Sidan är skapad med hjälp av .NET.Asp MVC.
En hemsida med produkter och kontaktinformation till en slöjdlärare och uppfinnare som kallar sig för Slöjdmästaren.

Starta programmet:
Förutsatt att du har .NET SDK installerat så börjar du med att klona ner repot till din hårddisk.
Därefter ställer du dig i root-mappen, detta kan du göra genom terminalen eller i Windows genom att högerklicka på mappen och välja "Öppna i terminal".
Kör kommandot dotnet run(eller dotnet watch) för att starta en lokal server. Du kan sedan titta på sidan genom den localhost-adress som visas i terminalen.




Om programmets datastruktur:

Jag valde att lägga kontaktsidan under Home-controllern då det inte kändes motiverat att skapa en separat ny controller för en så liten sak. Detta beror på att jag anser dem ha
ungefär samma ansvarsområde: att presentera enkel information.

Däremot har jag skapat en ny controller för att hantera produkter och produktsidorna. Det är fördelaktigt att ha detta i en egen controller-struktur då detta är helt eget ansvarsområde.
Hade man haft dem båda under samma hade det också funnits en risk att home-controllern med tiden hade växt sig onödigt stor och komplicerad.

Under models skapade jag en klass för produkterna och ett interface för att controllern ska kunna hämta produkterna. Jag skapade också en klass som heter MockProductRepository
där produkter kan skapas som objekt och sparas i en lista. På detta vis med objekt som sparas i listor blir produktlistan väldigt enkelt att bygga ut i framtiden.

Dessa produkter hämtas genom interfacet av controllern och visas sedan dynamiskt i Views. Nya produkter kan läggas till utan att ändra koden i  views.

Genom att använda interface är det också förberett för att i framtiden byta ut min nuvarande produktlista mot exempelvis en databas.

