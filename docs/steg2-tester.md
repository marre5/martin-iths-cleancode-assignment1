# Steg 2: Säkerhetsnät

## Pricing Tests
- **Standrard (125):** Bra test där testet följer en regel som är tydlig. Pris + 25% moms
- **Premium (112,5):** Bra test där testet följer en regel som är tydlig. 10% rabatt FÖRE moms
- **VIP (105):** Misstänksamt, förklaringen i namnet är sämre än tidigare och anger bara ett resultat inte vad som görs. Rabatten dras också av EFTER moms nu istället. Alltså testas inte en regel?
- **SAKNAS:** Vad händer när t.ex. priset är 0 och när priset är tal som inte är positivt?

## Helpers Test
- **Normal e-post:** Den visar grön och det är ett bra test, en vanlig adress.
- **Bara @ godkänns:** Den visar grön och det är oklart varför, det är inte en giltig mailadress. Testet godkänner en bugg.
- **E-post utan domän är ogiltig:** Den visar röd för att koden godkänner adressen då den bara kollar efter @ men mailadressen saknar domän så det är inte en giltig adress.

## CrmService Tests
- **Sök på företag:** Den visar grön och det är ett bra test.
- **Sök på namn oavsett stora/små bokstäver:** Den visar röd för att koden bara bryr sig om stora/små bokstäver på namnet, inte på företaget. Bra test som hittar en bugg.
- **Ny kund efter delete får id 3:** Den visar grön men det är fel. Id blir antal kunder + 1, så efter en delete får två kunder id 3. Testet godkänner en bugg.
- **Varje kund får unikt id:** Den visar röd och det är bra, den hittar samma id-bugg som testet ovanför godkänner.
- **Premiumkund kan inte arkiveras:** Den visar grön men det är tveksamt. En PremiumCustomer kastar fel där en vanlig Customer fungerar, vilket bryter mot LSP. Testet låser alltså in det som om det vore rätt?
- **Totalvärde:** Den visar grön och är okej, men pengar räknas med double vilket kan ge avrundningsfel. Kan vara därför priserna har så många decimaler i appen?
- **SAKNAS:** Tester för Update, anteckningar, Stats, ExportCsv och dubbla e-postadresser. Alla tester delar också samma Store, så de kan påverka varandra.