Napraviti web aplikaciju u C#/HTML/JS/T-SQL programskim jezicima koja korisniku omogućuje 
upravljanje partnerima osiguravajućeg društva. 
Aplikacija treba prikazati tri stranice: lista svih partnera, forma za unos novog partnera i forma za unos broja police partnera sa iznosom police. 
Informacije o partneru koje treba prikazivati i spremati su: 

- FirstName (alfanumerik, min 2 znaka, max 255, obavezno) 
- LastName (alfanumerik, min 2 znaka, max 255, obavezno) 
- Address (alfanumerik) 
- PartnerNumber (broj, točno 20 znamenki, obavezno) 
- CroatianPIN (hrvatski OIB podatak, neobavezno) 
- PartnerTypeId (int (moguće samo dvije vrijednosti: 1 - Personal, 2 - Legal), obavezno) 
- CreatedAtUtc (DateTime, defaultno upisuje trenutni UTC+0 datum u trenutku zapisa rekorda u bazu, obavezno) 
- CreateByUser (email adresa, max 255 znakova, obavezno) 
- IsForeign (bool, obazvezno) 
- ExternalCode (alfanumerik min 10, max 20 znakova, jedinstven) 
- Gender (slovo (jedine opcije su M, F ili N), obavezno) 

Informacije o polici koje treba prikazivati i spremati su:         
- Broj police (alfanumerik, min 10 znaka, max 15, obavezno) 
- Iznos police (decimal, obavezno) 
Stranice web aplikacije: 
1.) (default/početna stranica) lista svih partnera osiguravajućeg društva 
- prikazuje sve podatke osim FirstName, LastName, Address, CreateByUser, ExternalCode o pratneru 
po stupcima, sortirana je po datumu zapisa od najnovijeg prema najstarijem partneru - za FirstName i LastName prikazuje jedan stupac FullName koji spaja prethodna dva podatka - klikom na redak se podiže modalni prozor koji prikazuje sve detalje (sve (Address, CreatedBy...) 
osim FirstName, LastName koji se opet vide kao FullName) odabranog partnera - prozor je moguće zatvoriti i ponovno kliknuti na nekog drugog partnera - na vrhu stranice iznad liste se nalazi gumb koji korisnika navigira na drugu stranicu - forma za unos 
partnera - gumb za unos police partnera koji otvara dijalog za unos detalja police - partner sa više od 5 polica ili iznosom većim od 5000kn mora biti označen * prije imena i real time-u  
2.) forma za unos partnera - prikazuje formu sa svim podacima partnera - validira sve podatke na pokušaj spremanja, sprečava neispravan unos - omogučava siguran unos novog partnera klikom na gumbna dnu forme - nakon uspješnot spremanja preusmjerava korisnika na listu u kojoj se na vrhu vidi novouneseni 
partner - novi redak se u slučaju uspješnog preusmjerenja nakon spremanja mora vizualno izdvajati 
(npr. ima svijetliju ili tamniju pozadinu, bold font i sl.) 
Tehnički zahtjevi: - podatke o partnerima spremati u bazu podataka po izboru - koristiti Dapper Micro ORM biblioteku za spajanje na bazu iz C#-a - koristiti Bootstrap4 UI biblioteku za oblikovanje HTML sučelja - rješenje postaviti na javni github.com repozitorij i završni commit taggirati sa "isporuka-v1" 
Prema zadatku se postavite kao da ga isporučujete krajnjem korisniku, te se zapitajte s kojom 
razinom kvalitete bi isporuku očekivao Vaš naručitelj. Sve što mislite da možete dodati je dobrodošlo, no fokusirajte se na ispunjavanje prethodno zadanih zahtjeva. 
