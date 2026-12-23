# Steg 7: Anti-patterns och code smells

## Fixat i steg 3
- God class: CrmService gjorde allt. Delade upp den i en service per sak.
- Global data: All kod gick direkt mot den statiska Store. Fixat med repository och DI.
- Lång if/else på kundtyp i prisberäkningen. Nu en klass per kundtyp istället.
- PremiumCustomer kastade fel i Archive(), bröt mot LSP. Fixat med CanBeArchived.
- Magiskt tal: 1.25 för moms stod på flera ställen. Nu Vat.Multiplier.

## Inte fixat, fixas längre fram om kunden vill
- Kundtyp och status är vanliga strängar, ett stavfel märks inte. Borde vara enum.
- OldCalc i Helpers används inte (död kod).
- Pengar räknas med double, därför blir det många decimaler. Borde vara decimal.
