KvizHub – Platforma za testiranje znanja

Opis projekta

KvizHub je veb aplikacija za proveru znanja kroz interaktivne kvizove iz različitih oblasti. Korisnicima omogućava rešavanje kvizova sa vremenskim ograničenjem, pregled ostvarenih rezultata i poređenje rezultata sa drugim korisnicima putem rang liste.

Projekat je proširen i unapređen u okviru diplomskog rada koji se bavi optimizacijom korisničke strane primenom mehanizama React okvira.

Funkcionalnosti

Korisnici

Registracija i prijavljivanje.

Pregled i filtriranje dostupnih kvizova.

Rešavanje kvizova sa vremenskim ograničenjem.

Automatsko izračunavanje rezultata.

Pregled prethodno ostvarenih rezultata.

Pregled rang liste.

Administratori

Kreiranje, pregled, izmena i brisanje kvizova.

Upravljanje pitanjima i kategorijama.

Pregled rezultata korisnika.

Tehnologije

Frontend

React

JavaScript

React Router

React Bootstrap

Redux Toolkit

RTK Query

Axios

Backend

Backend aplikacije obezbeđuje obradu zahteva, upravljanje podacima, autentifikaciju i poslovnu logiku sistema.

Optimizacija korisničke strane

U okviru projekta razmatrane su i primenjene izmene usmerene na organizaciju React komponenti, upravljanje stanjem aplikacije i komunikaciju sa serverskim API-jem.

Redux Toolkit – centralizovano upravljanje stanjem aplikacije.

RTK Query – upravljanje API zahtevima i keširanje podataka.

Izdvajanje komponenti – izdvajanje elemenata kvizova i pitanja u zasebne komponente radi bolje modularnosti i ponovne upotrebe koda.

Upravljanje API komunikacijom – organizacija komunikacije frontend dela aplikacije sa backend servisom.

Efekti optimizacija procenjuju se poređenjem ponašanja i performansi aplikacije pre i posle izmena. Konkretni rezultati merenja biće prikazani nakon sprovođenja testiranja.

Pokretanje frontenda

Potrebno je imati instaliran Node.js i npm.

Otvoriti terminal u direktorijumu frontend/quiz-web-app.

Instalirati zavisnosti:

npm install

Pokrenuti aplikaciju u razvojnom režimu:

npm start

Otvoriti adresu http://localhost:3000.

Backend servis mora biti pokrenut i pravilno konfigurisan da bi funkcionalnosti koje zavise od serverskih zahteva radile.

Ispitivanje performansi

Radi procene uspešnosti optimizacija, potrebno je uporediti početnu i optimizovanu verziju aplikacije pod istim uslovima testiranja.

Mogu se pratiti sledeći pokazatelji:

Vreme učitavanja stranica.

Veličina produkcionog paketa.

Broj i trajanje API zahteva.

Broj ponovnih renderovanja komponenti.

Potrošnja resursa tokom rešavanja kvizova.

Rezultati merenja i zaključci o efektima optimizacija biće dokumentovani u diplomskom radu.

Licenca

Projekat je namenjen akademskoj upotrebi. Licenca repozitorijuma definiše uslove korišćenja i distribucije izvornog koda.