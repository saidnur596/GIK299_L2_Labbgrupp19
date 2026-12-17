# Reflektion – Lab 2: Temperaturanalys

## Arbetet med uppgiften

Under arbetet med laborationen har vi utvecklat ett program i C# som analyserar temperaturer för 31 dagar i maj. Vi valde att dela upp programmet i olika metoder för att göra koden tydligare och enklare att arbeta med. Klassen `TemperaturAnalys` ansvarar för att lagra temperaturerna och utföra beräkningarna, medan `Program.cs` används för att starta programmet och anropa metoderna.

Temperaturerna genereras slumpmässigt mellan 5 och 22 grader med en decimal. Vi valde detta eftersom det gör att vi kan testa programmet utan att behöva mata in 31 temperaturvärden manuellt varje gång.

## Val av datastruktur

Vi valde att använda en array för att lagra temperaturerna. Eftersom vi visste att maj har 31 dagar passade en array med 31 platser bra för uppgiften. Varje plats i arrayen representerar en dag i maj. Exempelvis motsvarar index 0 den första maj och index 30 den sista maj.

En fördel med en array är att det är enkelt att komma åt och arbeta med värden genom deras index. Vi har bland annat använt loopar för att gå igenom temperaturerna och utföra olika beräkningar.

## Begränsningar och möjliga förbättringar

En begränsning med en array är att storleken bestäms när den skapas. I vårt program fungerar det bra eftersom vi alltid arbetar med 31 dagar. Om vi däremot skulle vilja analysera flera månader, där antalet dagar varierar, skulle lösningen behöva utvecklas.

En möjlig förbättring hade varit att använda en lista, eftersom den kan växa och minska i storlek. Vi hade också kunnat utveckla programmet så att användaren själv väljer månad och år.

## Arbetsfördelning

Under laborationen har vi delat upp arbetet mellan gruppmedlemmarna. Ilyas Abdi Dahir ansvarade för användarberättelse 8, som handlar om att visa temperaturen för en vald dag samt temperaturen för föregående och nästa dag.

Abdimaalik ansvarade för användarberättelse 9, som handlar om att hitta den vanligaste temperaturen, alltså typvärdet.

Båda funktionerna utvecklades utifrån samma temperaturdata och integrerades i det gemensamma programmet. På så sätt kunde vi dela upp arbetsuppgifterna samtidigt som vi arbetade med samma projekt.

## Vad vi har lärt oss

Genom laborationen har vi fått öva på objektorienterad programmering i C#. Vi har arbetat med klasser, objekt, metoder, arrayer och loopar. Vi har också fått en bättre förståelse för hur man kan dela upp ett större problem i mindre delar.

En annan viktig del har varit att testa och felsöka programmet. Under arbetets gång upptäckte vi att små misstag i exempelvis variabelnamn och klammerparenteser kan orsaka fel. Genom att testa funktionerna steg för steg har vi lärt oss att hitta och rätta sådana problem.

Sammanfattningsvis har laborationen gett oss en bättre förståelse för hur man kan använda C# för att hantera och analysera data med hjälp av objektorienterad programmering.