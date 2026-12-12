# Etapa I — Echipa și User Stories

## 1. Datele echipei și ale temei

- **Disciplina:** Inginerie Software II (IS2) — Proiect Serviciu WEB
- **Coordonator:** Bogdan MOCANU
- **Responsabili temă:** Bogdan MOCANU, Silviu Pantelimon
- **Grupa:** 643AB
- **Membrii echipei:**
  1. **Ilie Marian-Ionut** (Grupa 643AB)
  2. **Debruyker Ioana-Beatrice** (Grupa 643AB)
- **Aplicația:** **Wellness Hub** — platformă web ASP.NET Core MVC pentru monitorizarea nutriției, activității fizice, hidratării, greutății și stării de bine, cu suport multi-profil și generare de rapoarte.

---

## 2. User Stories

### US-01: Înregistrare și autentificare cont
**Ca** utilizator nou, **vreau** să îmi pot crea un cont cu email și parolă (cu acceptarea termenilor și politicii de confidențialitate), **astfel încât** datele mele și ale familiei să fie protejate și separate de alte conturi.
- **Criterii de acceptanță:**
  - Validare email unic și parolă minim 6 caractere (stocată ca hash PBKDF2).
  - Bifa explicită pentru Termeni și Confidențialitate este obligatorie.
  - Există autentificare rapidă pe cont demonstrativ (`demo@wellnesshub.ro`) pentru testare imediată.
  - Utilizatorul își poate schimba parola sau își poate șterge definitiv contul (GDPR Art. 17).

### US-02: Gestionarea mai multor profiluri pe același cont
**Ca** membru al unei familii sau al unui grup, **vreau** să pot crea, selecta, edita și șterge mai multe profiluri în cadrul aceluiași cont, **astfel încât** fiecare persoană să aibă propriile măsurători, ținte calorice și adresă de email pentru notificări.
- **Criterii de acceptanță:**
  - Ecran dedicat de selecție a profilului activ cu afișarea țintei calorice, greutății și IMC-ului.
  - Calcul automat BMR (cu alegerea strategiei: Mifflin-St Jeor, Harris-Benedict sau Katch-McArdle), TDEE, macronutrienți și necesar de apă.
  - Sistemul nu permite ștergerea ultimului profil din cont.

### US-03: Jurnal alimentar zilnic cu calcul per gramaj
**Ca** utilizator, **vreau** să pot înregistra alimente pe mese (Mic dejun, Prânz, Cină, Gustări) specificând gramajul consumat sau o porție uzuală, **astfel încât** să văd exact caloriile și macronutrienții acumulați în ziua respectivă.
- **Criterii de acceptanță:**
  - Căutare rapidă fără diacritice în catalog (endpoint JSON `/Catalog/QuickSearch`).
  - Calcul proporțional față de valorile per 100g și previzualizare instant înainte de salvare.
  - Posibilitatea de editare a gramajului direct din tabel, ștergere intrare și copiere a meselor din ziua precedentă.
  - Opțiune de adăugare manuală (*Altceva*) cu salvare automată în catalogul personal.

### US-04: Monitorizare activități sportive (MET) și hidratare
**Ca** utilizator activ, **vreau** să înregistrez durata exercițiilor fizice și cantitatea de apă băută, **astfel încât** caloriile arse și progresul hidratării să se reflecte automat în bilanțul zilnic.
- **Criterii de acceptanță:**
  - Calcul calorii arse folosind formula `MET × greutate (kg) × durata (ore)`.
  - Butoane rapide pentru apă (`+200 ml`, `+250 ml`, `+500 ml`, `+750 ml`) și buton Undo pentru ultima adăugare.

### US-05: Administrare catalog personal (CRUD complet) și import CSV
**Ca** utilizator, **vreau** să pot căuta, filtra, sorta, adăuga, edita și șterge alimente și exerciții personale, precum și să import liste din CSV/TXT, **astfel încât** baza mea de produse să fie completă și actualizată.
- **Criterii de acceptanță:**
  - Paginare, filtrare pe categorie, sortare (alfabetic, calorii, proteine) și filtru „Doar ale mele”.
  - Operații Create / Read / Update / Delete pentru alimentele și exercițiile create de cont, cu blocarea ștergerii dacă sunt deja referite în jurnal.
  - Import CSV compatibil atât cu formatul complet (`;`), cât și cu formatul simplu `nume,calorii`.

### US-06: Urmărirea evoluției greutății și a stării de bine
**Ca** utilizator, **vreau** să înregistrez cântăririle (greutate, talie) și jurnalul zilnic de stare (somn, calitate somn, dispoziție, energie, stres, pași), **astfel încât** să observ corelațiile dintre stilul de viață și progresul meu.
- **Criterii de acceptanță:**
  - Grafic al greutății pe ultimele 90 de zile cu linie de țintă, IMC calculat și istoric tabelar cu posibilitate de ștergere.
  - Formular zilnic pentru somn, dispoziție (1–5), energie (1–5), stres (1–5), pași și note + tabel istoric cu ștergere.

### US-07: Dashboard și statistici grafice cu export Excel (CSV)
**Ca** utilizator, **vreau** să vizualizez rezumatul zilei curente (inel caloric, scor wellness, serie de zile consecutive) și grafice pe 7/14/30/90 de zile, **astfel încât** să îmi evaluez aderența la obiective.
- **Criterii de acceptanță:**
  - Dashboard cu inel de progres, macronutrienți, hidratare rapidă, sfat zilnic și grafic săptămânal.
  - Statistici cu aderență (`±10%` față de țintă), top 10 alimente consumate, distribuție pe mese și export CSV cu BOM UTF-8.

### US-08: Alerte automate și rapoarte pe email
**Ca** utilizator, **vreau** să primesc notificări automate în aplicație (la atingerea țintei de proteine/apă/pași/serie sau la depășirea limitei calorice) și să pot genera/trimite rapoarte zilnice, săptămânale și lunare pe email, **astfel încât** să rămân motivat și informat.
- **Criterii de acceptanță:**
  - Notificările sunt generate automat prin mecanism de tip Observer (fără duplicare în aceeași zi).
  - Rapoartele pot fi previzualizate HTML, printate/salvate PDF și trimise pe email (SMTP real sau `.eml` local).

### US-09: Accesibilitate, temă Light/Dark și conformitate legală
**Ca** utilizator, **vreau** să pot comuta între tema luminoasă și cea întunecată și să consult paginile de confidențialitate, termeni, cookies și retur, **astfel încât** aplicația să fie confortabilă și transparentă.
- **Criterii de acceptanță:**
  - Comutator Light/Dark persistent în `localStorage`.
  - Pagini dedicate pentru Confidențialitate, Termeni și condiții (cu avertisment medical), Politica de cookies și Retur.

### US-10: Containerizare și rulare cu Docker Compose
**Ca** membru al echipei / evaluator, **vreau** să pot porni aplicația web împreună cu o bază de date PostgreSQL prin Docker Compose folosind scripturi dedicate, **astfel încât** proiectul să ruleze identic pe orice sistem de operare.
- **Criterii de acceptanță:**
  - `Dockerfile` multi-stage pentru aplicația ASP.NET Core (.NET 10).
  - `deploy/docker-compose.yml` cu servicii `wellnesshub-db` (PostgreSQL) și `wellnesshub-web`.
  - Scripturi de build, start, stop și logs (`.ps1`, `.sh` și `.bat`).
