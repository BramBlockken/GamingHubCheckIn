# GamingHubCheckIn

Proof of concept van een check-in- en uitleensysteem voor een gaming hub. Een vrijwilliger checkt studenten in en houdt bij wie welk materiaal leent.

Het systeem is niet in gebruik. Ik heb het gemaakt om het idee uit te werken en om te oefenen met clean architecture in .NET.

## Wat kan het?

- Een vrijwilliger start een dienst met zijn naam. Elke actie wordt aan die dienst gekoppeld.
- Studenten inchecken en uitchecken op naam.
- Headsets, muizen, toetsenborden en controllers uitlenen en terugnemen.
- Zien wie er binnen is en welk materiaal nog uitgeleend is.
- In het logboek terugkijken wat er gebeurd is.

## Technologie

- Backend: C#, .NET 11, ASP.NET Core, Entity Framework Core en SQLite
- Frontend: React, TypeScript, Vite en TanStack Query

## Opbouw

| Map | Inhoud |
| --- | --- |
| `src/GamingHubCheckIn.Domain` | De regels, zonder afhankelijkheden |
| `src/GamingHubCheckIn.AppLogic` | Wat een vrijwilliger kan doen |
| `src/GamingHubCheckIn.Infrastructure` | Database en queries |
| `src/GamingHubCheckIn.Contracts` | Gegevens die de API ontvangt en teruggeeft |
| `src/GamingHubCheckIn.Api` | De endpoints |
| `web` | De frontend |
| `tests` | De tests per laag |

## Starten

Je hebt de .NET 11 SDK en Node.js nodig.

De API, in een eerste terminal:

    dotnet run --project src/GamingHubCheckIn.Api --launch-profile http

De database en het voorbeeldmateriaal worden bij de eerste start aangemaakt.

De frontend, in een tweede terminal:

    cd web
    npm install
    npm run dev

Open daarna http://localhost:5173.

De tests:

    dotnet test

## Demo

Op https://gaminghub.bramblockken.com kun je de app uitproberen met verzonnen gegevens. Elke bezoeker krijgt een eigen databank, die na 2 uur ongebruikt verdwijnt. Alles daarvoor staat in `src/GamingHubCheckIn.Api/Demo` en staat uit tenzij `Demo__Enabled` op `true` staat.

De demo starten, met een Docker-netwerk `web`:

    docker compose -f compose.demo.yaml up -d --build

## Beperkingen

- Er is geen login. De vrijwilliger vult alleen een naam in, dus gebruik het buiten de demo alleen intern.
- Een eerdere versie werkte met studentenkaarten via NFC. Die is vervangen door inchecken op naam.
