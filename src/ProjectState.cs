using System;
using System.Collections.Generic;

namespace LegoMosaicCreator
{
    public class ProjectState
    {
        public string ImageBase64 { get; set; }
        public int Columns { get; set; }
        public int Rows { get; set; }
        public int Contrast { get; set; }
        public int Saturation { get; set; }
        public bool Dithering { get; set; }
        public int PieceTypeIndex { get; set; }
        public int BaseplateColorArgb { get; set; }
        public bool Transparent { get; set; }
        // Opzionale: salvare anche i colori personalizzati se modificati
    }
}
