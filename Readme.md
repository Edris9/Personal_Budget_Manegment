# Personal Budget Tracker

## Projektbeskrivning
Personal Budget Tracker är ett konsolbaserat budgethanteringssystem utvecklat i C#. Systemet tillåter användare att registrera sig som antingen administratör eller anställd, och hantera sina ekonomiska transaktioner genom att registrera inkomster och utgifter.

## Funktioner

### Allmänna funktioner
- Användarregistrering med lösenordsstyrka-validering
- Inloggningssystem med rollbaserad åtkomst
- Två användarroller: Admin och Anställd

### Admin-funktioner
Administratörer har full kontroll över systemet och kan:
- Visa alla transaktioner i systemet
- Ta bort transaktioner
- Redigera befintliga transaktioner
- Sätta och hantera budget
- Visa budgetstatus (budget, använt belopp, återstående)
- Hantera användarkonton (lägga till, ta bort, visa användare)
- Visa totalt saldo

### Anställd-funktioner
Anställda har begränsad åtkomst och kan:
- Lägga till nya transaktioner (inkomster eller utgifter)
- Visa alla transaktioner
- Visa sitt totala saldo

## Systemstruktur

Projektet använder objektorienterad programmering med följande klassstruktur:

### Klasser
- **UserBas**: Basklass för användare, innehåller användarnamn, lösenord och roll
- **Admin**: Ärver från UserBas, innehåller admin-specifika metoder
- **EmployeeUser**: Ärver från UserBas, innehåller anställd-specifika metoder
- **Transaction**: Representerar en enskild transaktion med beskrivning, belopp, kategori, datum och skapare
- **BudgetManager**: Hanterar alla transaktioner (lägga till, visa, ta bort, redigera, beräkna saldo)
- **EmployeeManager**: Hanterar användarregistrering, inloggning och användarhantering

### Transaktionshantering
Varje transaktion innehåller:
- Beskrivning (t.ex. "Lön", "Matinköp")
- Belopp (positivt för inkomst, negativt för utgift)
- Kategori (t.ex. "Mat", "Transport", "Hyra", "Inkomst")
- Datum (format: YYYY-MM-DD)
- Skapad av (användarnamn)
- Transaktions-ID (unikt nummer för identifiering)

### Budgethantering
Administratörer kan sätta en budget som systemet använder för att beräkna:
- Total budget
- Totalt använt belopp (endast utgifter)
- Återstående budget
- Total balans (inkomster minus utgifter)

## Hur man kör programmet

1. Öppna projektet i Visual Studio eller annan C# IDE
2. Kompilera och kör projektet
3. Vid start visas huvudmenyn med följande alternativ:
   - Logga in (om du har ett befintligt konto)
   - Skapa konto (välj roll: Admin eller Anställd)
   - Avsluta programmet
