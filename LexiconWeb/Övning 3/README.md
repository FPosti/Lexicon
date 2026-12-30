# Övning 3: Det digitala parkeringsgaraget (WCAG & SEO)

En live-karta för SmartParking AB, där startkoden har städats upp för semantik, SEO och tillgänglighet.

## Lösning

- **Semantik:** `<header>`, `<nav>`, `<main>`, `<section>` och `<footer>` i stället för anonyma `<div>`-taggar.
- **SEO:** beskrivande `<title>`, meta description och rubriker i ordning (`<h1>` till `<h2>`).
- **Tangentbord:** parkeringsrutorna är `<button>` och har en tydlig fokusram.
- **Skärmläsare:** `aria-label` anger om rutan är ledig eller upptagen, och emojin är dold med `aria-hidden`.
- **Kontrast och klickytor:** ljusare infotext och större menylänkar.

Rutorna går att markera, men inget händer när man klickar på dem. Det ingick inte i uppgiften.

## Filer

- `övning3.html` – sidans struktur
- `övning3.css` – layout och utseende

## Visa sidan

Öppna `övning3.html` i en webbläsare.

## Testa med Lighthouse

1. Starta en lokal server i mappen `Övning 3`:

   ```powershell
   python -m http.server 5500 --bind 127.0.0.1
   ```

2. Öppna `http://localhost:5500/övning3.html` i Chrome.
3. Tryck F12 och välj Lighthouse, Desktop, Accessibility och SEO.
4. Klicka på Analyze page load. Målet är 100 poäng i båda kategorierna.
