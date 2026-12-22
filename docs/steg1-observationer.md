# Steg 1: Observationer

## 1. Pris inkl. moms visas med för många decimaler
Flera kunder (t.ex. Bo Testsson och Erik Prov) visar pris inkl. moms med
många decimaler. Ett pris borde avrundas till två decimaler (öre) eller
heltal. Kan vara fel datatyp?

## 2. Sökningen ger oväntade träffar
Sökning på "anna" ger "Hanna" som träff. Det verkar som att sökningen
matchar var som helst i namnet istället för på hela namnet eller början
av namnet. Oklart om det är avsiktligt men vanliga sökningar ger inte såna resultat och det bör därför undvikas.

## 3. Gränssnittet är svåröverskådligt
Listan är svår att läsa och ser klumpig ut. Det går inte att sortera
eller filtrera på status, vilket gör det svårt att hitta t.ex. alla
aktiva kunder. Det ser också inte bra ut, designen på sidan matchar inte texten som inte är modifierad alls och allmänt så ser hemsidan inte bra ut.