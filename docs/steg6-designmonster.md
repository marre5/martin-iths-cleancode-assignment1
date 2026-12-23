# Steg 6: Designmönster

## Repository

Jag valde **Repository**. Det infördes redan i steg 3 (`ICustomerRepository`, `INoteRepository` i `Repositories.cs`).

- **Problemet:** All logik pratade direkt med den statiska listan i `Store`. Om listan byts mot en databas hade allt behövt ändras, och testerna delade samma data.
- **Lösningen:** Bara `InMemoryCustomerRepository` och `InMemoryNoteRepository` vet att datan ligger i en lista. Tjänsterna får ett gränssnitt via DI och vet inte var datan kommer ifrån.
- **Varför:** Om en datbabas kommer i nästa labb som nämnt så är det bra förberedelse. Då skriver man en ny repository-klass och ändrar en rad i `Program.cs`, resten av koden rörs inte.
- **Kostnad:** Fler filer och ett lager till att läsa sig igenom. För en så här liten app hade det kanske varit överdrivet, men om t.ex. en databas introduceras så är det perfekt.