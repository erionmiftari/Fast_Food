# Demo Plan — Airbnb App
**Autor:** Erion Miftari

---

## 1. Titulli i projektit

**Airbnb App** — Sistem për menaxhimin e banesave për qira, ndërtuar në C# me arkitekturë të shtresuar.

---

## 2. Problemi që zgjidh

Pronari i banesave nuk ka një mënyrë të strukturuar për të menaxhuar ofertat e veta për qira. Pa një sistem, ai duhet të mbajë të dhënat në letër ose spreadsheet pa validim, pa filtrim dhe pa statistika. Airbnb App zgjidh këtë duke ofruar një mjet të thjeshtë ku pronari mund të shtojë, modifikojë, fshijë dhe kërkojë banesa, si dhe të shohë statistika mbi çmimet — gjithçka e ruajtur automatikisht në file.

---

## 3. Përdoruesit kryesorë

**Pronari / Host-i** — personi që menaxhon banesat e veta për qira. Ai:
- shton listings të reja
- përditëson çmimet dhe informacionin
- filtron dhe kërkon sipas titullit dhe çmimit
- shikon statistika për të kuptuar gamën e çmimeve

---

## 4. Flow-i që do ta demonstroj

**Kërkim → Filtër → Rezultat → Statistika**

### Hapat e demo-s live:
1. Ekzekuto `dotnet run`
2. Zgjedh **opsioni 1 — Listo** dhe shfaq të gjitha listings
3. Apliko filtrim sipas çmimit (p.sh. min: 30, max: 150)
4. Apliko sortim sipas çmimit rritës
5. Shfaq rezultatin e filtruar
6. Shko te **opsioni 6 — Statistika** për të parë total, mesatare, min, max
7. Shto një listing të ri me **opsioni 3 — Shto** dhe verifikoji se u ruajt

**Pse zgjodha këtë flow?**  
Ky flow tregon gjithçka në një rrjedhë të vetme: UI → Service → Repository → CSV. Është i qartë vizualisht, ka validim, ka filtrim real dhe statistika — dhe tregon arkitekturën e shtresave pa pasur nevojë të hapet kodi.

---

## 5. Një problem real që e kam zgjidhur

**Problemi:** `FileRepository` kishte `Console.WriteLine` brenda shtresës së të dhënave kur mungonte CSV file-i. Kjo e priste ndarjen e shtresave — shtresa e të dhënave nuk duhet të dijë asgjë për UI.

**Ku ishte:** `Data/FileRepository.cs` → metoda `LoadFromCsv()`

**Si e zgjidha:** Shtova parametrin opsional `Action<string>? onMissingFileCreated` në konstruktor. Tani `FileRepository` thërret callback-un kur mungon file-i, dhe UI kalon `msg => Console.WriteLine(msg)`. Repository mbetet i pastër dhe i testueshëm pa UI.

```csharp
// Në Program.cs
var repo = new FileRepository(dataPath, msg => Console.WriteLine(msg));

// Në FileRepository — nuk ka më Console direkt
_onMissingFileCreated?.Invoke("File nuk u gjet, po krijoj file të ri...");
```

---

## 6. Çka mbetet ende e dobët

**Integrim i modeleve User dhe Booking** — modelet ekzistojnë në projekt (`User.cs`, `Booking.cs`) por nuk janë të lidhura me listings në asnjë flow real. Një përdorues nuk mund të bëjë rezervim aktualisht. Kjo është kufizimi më i madh i fazës aktuale dhe do të adresohet kur të shtohet backend API.

---

## 7. Struktura e prezantimit (5–7 min)

| Koha | Pjesa | Çka bëj |
|------|-------|---------|
| 0:00 – 0:45 | **Hyrja** | Prezantoj projektin dhe problemin që zgjidh në 2-3 fjali |
| 0:45 – 2:30 | **Demo live** | Ekzekutoj `dotnet run`, tregoj flow: listo → filtro → statistika → shto |
| 2:30 – 4:00 | **Shpjegimi teknik** | Tregoj strukturën e folderëve, shpjegoj UI→Service→Repository me 2-3 rreshta kodi |
| 4:00 – 5:30 | **Problemi + zgjidhja** | Shpjegoj callback-un për FileRepository — problem real i zgjidhur me arsye |
| 5:30 – 6:30 | **Çka mbetet** | Booking/User nuk janë të integruara — tregoj ndershmëri teknike |
| 6:30 – 7:00 | **Mbyllja** | Projekt funksional, i dokumentuar, i testuar, gati për fazën tjetër |

---

## Plan B (nëse diçka nuk funksionon live)

- **Screenshot** i output-it të menusë gjendet në `docs/implementation.md`
- **README** tregon si ekzekutohet projekti hap pas hapi
- **Kodi** është i hapur në GitHub — mund të tregohet direkt pa ekzekutim
- **CSV** me 5 rekorde fillestare ekziston gjithmonë në `Data/listings.csv`