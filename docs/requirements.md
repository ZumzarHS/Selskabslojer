# Requirements – Selskabsløjer

## 1. Projektbeskrivelse

Selskabsløjer er en webbaseret platform, hvor brugere kan oprette, dele og spille forskellige selskabs- og festspil.

Platformen skal gøre det nemt at finde underholdning til sociale sammenkomster, særligt forfester og andre arrangementer, hvor deltagerne ønsker at spille sammen.

Platformen indeholder forskellige spilskabeloner, som brugerne kan anvende til at oprette deres egne spil. Spillene kan deles offentligt med andre eller holdes private.

Deltagelse i spil skal være så enkel som muligt. Spillere skal derfor kunne deltage som gæster uden at oprette en konto.

## 2. Målgruppe

Platformens primære målgruppe er personer, der ønsker at spille selskabs- og festspil sammen med venner og bekendte.

Spillene skal især egne sig til:
- Forfester og fester.
- Sociale sammenkomster.
- Aftener med venner.
- Andre situationer, hvor en gruppe ønsker fælles underholdning.

## 3. Brugerroller

### 3.1 Registreret bruger

En registreret bruger skal på sigt kunne:
- Oprette og administrere sine egne spil.
- Gemme spil som kladder.
- Redigere eksisterende spil.
- Publicere og afpublicere spil.
- Vælge, om et spil skal være offentligt eller privat.

### 3.2 Vært

En vært er en gæst uden en registreret konto, som starter og administrerer en konkret spilsession.

En vært skal kunne:
- Starte en spilsession med et tilgængeligt spil.
- Se og administrere sessionens lobby.
- Se tilsluttede spillere og deres forbindelsesstatus.
- Starte og styre spillets forløb.
- Se spillets aktuelle status og resultater.

Værten deltager som udgangspunkt ikke aktivt i selve spillet.

### 3.3 Gæstespiller

En gæstespiller skal kunne:
- Deltage i en spilsession via en unik sessionskode eller QR-kode.
- Vælge et spillernavn.
- Deltage uden at oprette en konto.
- Udføre de handlinger, som det aktuelle spil tillader.
- Genoprette forbindelsen til en igangværende session.

## 4. Spil og spilskabeloner

### 4.1 Spilskabeloner

Platformen skal indeholde forskellige spilskabeloner, som hver især definerer deres egen spiloplevelse.

En spilskabelon bestemmer blandt andet:
- Hvilke indstillinger og hvilket indhold et spil kan indeholde.
- Hvordan spillet konfigureres og redigeres.
- Hvordan en spilsession forløber.
- Hvilke handlinger spillere kan udføre.
- Hvordan point og resultater håndteres.
- Hvordan spillet præsenteres på forskellige enheder.

### 4.2 Oprettelse af spil

Brugere skal kunne oprette egne spil ved at vælge en spilskabelon og udfylde dens tilhørende indhold og indstillinger.

Et spil skal blandt andet have:
- En titel.
- En beskrivelse.
- En spilskabelon.
- Det indhold og de indstillinger, som spilskabelonen kræver.
- En ejer.
- En synlighedsindstilling.

### 4.3 Offentlige og private spil

Offentlige spil skal kunne findes og spilles af andre brugere.

Private spil skal kun være tilgængelige for ejeren og personer, der får adgang gennem en relevant delings- eller invitationsmekanisme.

## 5. Spilsessioner

En spilsession repræsenterer en konkret gennemspilning af et gemt spil.

En spilsession skal:
- Oprettes med udgangspunkt i et eksisterende spil.
- Have en unik sessionskode.
- Have én vært.
- Understøtte deltagelse via QR-kode.
- Håndtere deltagere og eventuelle hold.
- Håndtere spillets aktuelle tilstand og progression.
- Håndtere svar, point og resultater efter spilskabelonens regler.
- Kunne afsluttes.

Flere spilsessioner skal kunne oprettes ud fra det samme gemte spil uden at påvirke hinanden.

Ændringer i et gemt spil må ikke påvirke allerede igangværende spilsessioner.

## 6. Spiloplevelse og enheder

Platformen skal understøtte forskellige roller og visninger afhængigt af spiltypen.

Eksempelvis:
- En vært kan vise spillet på en computer eller et TV.
- Deltagere kan bruge deres egne mobiltelefoner til at deltage.
- Nogle spil kan primært styres fra værtens skærm.
- Andre spil kan kræve aktiv interaktion fra deltagernes telefoner.

Den enkelte spilskabelon skal kunne definere, hvilke visninger og interaktioner der er nødvendige.

## 7. Realtidsfunktionalitet

Spilsessioner skal understøtte synkroniseret kommunikation mellem deltagerne.

Relevante hændelser kan eksempelvis være:
- En spiller tilslutter sig spillet.
- En spiller forlader spillet permanent.
- En spiller mister eller genopretter forbindelsen.
- Et spil startes.
- En ny runde eller et spørgsmål præsenteres.
- En spiller afgiver et svar.
- En runde afsluttes.
- Point opdateres.
- Spillet afsluttes.

Alle deltagere skal kunne se relevante opdateringer uden manuelt at genindlæse siden.

## 8. MVP – første version

Den første version skal fokusere på at få platformens grundlæggende spiloplevelse til at fungere.

MVP'en skal som minimum indeholde:

1. En oversigt over tilgængelige spil.
2. Mulighed for at vælge og starte en spilsession med et eksisterende spil.
3. Spildefinitioner skal i første omgang oprettes og vedligeholdes gennem seeddata i databasen.
4. De tilgængelige spil skal være offentlige.
5. Oprettelse af en spilsession med unik sessionskode.
6. Mulighed for at deltage i en session via sessionskode eller QR-kode.
7. Deltagelse som gæst uden brugeroprettelse.
8. En gæstespiller, der starter en session, bliver automatisk vært.
9. Værten skal kunne se tilsluttede spillere i lobbyen og starte spillet.
10. Realtidskommunikation mellem vært og deltagere.
11. Gennemførelse af en komplet spilrunde med svar og resultater.
12. Klar afslutning med visning af eventuel vinder.

Den første spilskabelon forventes at være et afstemningsspil, eksempelvis "X eller Y", da det giver mulighed for at afprøve både spilprogression, deltagelse og realtidsfunktionalitet.

Brugerregistrering, spiloprettelse og redigering er ikke en del af MVP'en, men skal understøttes af platformens langsigtede design.

## 9. Mulige udvidelser

Følgende funktioner er relevante på længere sigt, men er ikke nødvendigvis en del af MVP'en:

- Flere spilskabeloner.
- Holdbaserede spil.
- Historik over tidligere spilsessioner.
- Favoritmarkering af spil.
- Søgning og filtrering af offentlige spil.
- Bedømmelser og kommentarer.
- Deling af spil mellem brugere.
- Flere indstillinger for private spil.
- Mulighed for at genoptage afbrudte spilsessioner.
- Statistik og ranglister.