# Lego Mosaic Creator

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Platform](https://img.shields.io/badge/Platform-Windows-blue)](https://www.microsoft.com/windows)
[![Language](https://img.shields.io/badge/Language-C%23-green)](https://docs.microsoft.com/en-us/dotnet/csharp/)

[Italiano](#descrizione-del-progetto) | [English](#project-description)

---

## Descrizione del Progetto

**Lego Mosaic Creator** è un'applicazione desktop sviluppata in C# (Windows Forms) che permette di trasformare qualsiasi immagine digitale in un mosaico realistico in stile mattoncini Lego.

Il software utilizza algoritmi avanzati di elaborazione delle immagini e conversione dei colori (spazio colore CIELab) per mappare i pixel dell'immagine originale ai colori standard dei mattoncini, offrendo opzioni per il dithering e la regolazione dell'immagine.

### Funzionalità Principali

*   **Caricamento Immagini:** Supporta formati comuni come JPG, PNG e BMP.
*   **Strumento di Ritaglio (Crop):** Seleziona, ridimensiona e sposta l'area di interesse direttamente sull'immagine originale.
*   **Configurazione Griglia:** Imposta il numero di colonne e righe (studs) per definire la risoluzione del mosaico.
*   **Elaborazione Immagine:**
    *   Regolazione di **Contrasto** e **Saturazione**.
    *   Supporto per **Dithering** (Floyd-Steinberg modificato) per sfumature più morbide.
    *   Algoritmo di matching del colore basato sulla distanza euclidea nello spazio **CIELab**.
*   **Anteprima Realistica:**
    *   Visualizzazione dei pezzi come "Rotondi" (studs) o "Quadrati" (pixel/tile).
    *   Effetto trasparenza.
    *   Colore della base (Baseplate) personalizzabile.
*   **Statistiche e Legenda:** Calcolo automatico del numero totale di pezzi e lista dettagliata dei colori necessari.
*   **Esportazione:**
    *   Salvataggio dell'immagine del mosaico (PNG/JPG).
    *   Generazione istruzioni in formato **Testo (.txt)**.
    *   Generazione istruzioni in formato **HTML** con visualizzazione grafica del piano di costruzione.
*   **Interfaccia Utente:** Tema scuro moderno per una migliore esperienza visiva.

### Requisiti
*   Windows OS
*   .NET Framework 4.7.2 o superiore

---

## Project Description

**Lego Mosaic Creator** is a desktop application developed in C# (Windows Forms) that allows you to transform any digital image into a realistic Lego-style brick mosaic.

The software uses advanced image processing and color conversion algorithms (CIELab color space) to map the original image pixels to standard brick colors, offering options for dithering and image adjustments.

### Key Features

*   **Image Loading:** Supports common formats like JPG, PNG, and BMP.
*   **Cropping Tool:** Select, resize, and move the area of interest directly on the original image.
*   **Grid Configuration:** Set the number of columns and rows (studs) to define the mosaic resolution.
*   **Image Processing:**
    *   Adjust **Contrast** and **Saturation**.
    *   **Dithering** support (modified Floyd-Steinberg) for smoother gradients.
    *   Color matching algorithm based on Euclidean distance in **CIELab** space.
*   **Realistic Preview:**
    *   View pieces as "Round" (studs) or "Square" (pixels/tiles).
    *   Transparency effect.
    *   Customizable Baseplate color.
*   **Stats & Legend:** Automatic calculation of the total piece count and a detailed list of required colors.
*   **Export Options:**
    *   Save the mosaic image (PNG/JPG).
    *   Generate instructions in **Text (.txt)** format.
    *   Generate instructions in **HTML** format with a graphical build plan.
*   **User Interface:** Modern dark theme for a better visual experience.

### Requirements
*   Windows OS
*   .NET Framework 4.7.2 or higher

---

## Screenshots

*(Add screenshots of the application here / Inserire qui gli screenshot dell'applicazione)*

## Installation / Installazione

1.  Clone the repository / Clona la repository:
    ```bash
    git clone https://github.com/username/LegoMosaicCreator.git
    ```
2.  Open the solution in Visual Studio / Apri la soluzione in Visual Studio.
3.  Build and Run / Compila ed Esegui.

## License

This project is licensed under the MIT License - see the LICENSE file for details.