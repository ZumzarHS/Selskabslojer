# Game Templates

## 1. X or Y

### Opstart
- Antal spillere: Minimum 2.
- Spillet foregår individuelt – der er ikke holdspil.
- Spillet har to faste, konkrete valgmuligheder: `OptionX` og `OptionY`.
- De samme valgmuligheder bruges til alle spørgsmål i spillet.
- Hvert spørgsmål har præcis ét korrekt svar: `X` eller `Y`.
- Værten kan deltage som spiller eller udelukkende styre spillet.

### Konfigurationsformat

Spillets konfiguration indeholder `optionX`, `optionY` og en `questions`-liste. Valgmulighederne indeholder den tekst, spillerne skal vælge imellem. Hvert spørgsmål har:
- `text`: Selve spørgsmålet.
- `correctAnswer`: Identifikatoren for det korrekte valg (`X` eller `Y`).
- `explanation`: En valgfri forklaring, der vises efter afsløringen.

Eksempel:

```json
{
  "optionX": "Laks",
  "optionY": "Hval",
  "questions": [
    {
      "text": "Hvilken af de to er et pattedyr?",
      "correctAnswer": "Y",
      "explanation": "Hvaler er pattedyr og trækker vejret med lunger."
    }
  ]
}
```

### Hvordan spilles det?
1. Værten viser og læser spørgsmålet højt på sin skærm.
2. Spillerne vælger på deres mobiler mellem de konkrete valgmuligheder `OptionX` og `OptionY`. Spørgsmålet vises ikke på spillernes mobiler.
3. Værten kan se det samlede antal afgivne svar, men ikke hvem der har svaret eller deres valg.
4. Når alle har svaret, eller værten vælger at afslutte svarrunden, afsløres det korrekte svar.
5. Storskærmen viser teksten for det korrekte valg samt det samlede antal korrekte og forkerte svar.
6. Hver spiller får vist sit eget resultat på mobilen. Spillere med et forkert svar får beskeden "Drik".
7. Spillere, der ikke har afgivet et svar, tæller ikke som forkerte.
8. Værten går videre til næste spørgsmål.

### Værtens rolle
- X or Y understøtter værtsdeltagelse. Værten vælger ved sessionsoprettelse, om vedkommende vil deltage.
- Værtens valg gemmes i sessionens konfigurationssnapshot og ændrer ikke spillets delte konfiguration.
- Værten kan aldrig se andre spilleres individuelle svar. Efter afsløring vises den samlede svarfordeling.
- Hvis værten deltager, kan værten også se sit eget svar.
- 
### Spillets afslutning
- Spillet afsluttes, når alle spørgsmål er blevet gennemgået.
- Der er ikke noget pointsystem eller nogen samlet vinder.