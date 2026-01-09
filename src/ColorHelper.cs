using System;
using System.Collections.Generic;
using System.Drawing;

namespace LegoMosaicCreator
{
    public struct LegoColor
    {
        public string Name;
        public Color Color;
        // Cache for CIELAB representation to avoid repeated calculations
        public CIELab LabColor;

        public LegoColor(string name, Color color)
        {
            Name = name;
            Color = color;
            LabColor = ColorHelper.RgbToCIELab(color);
        }
    }

    public struct CIELab
    {
        public double L; // Lightness (0-100)
        public double A; // Green-Red (-128 to 127)
        public double B; // Blue-Yellow (-128 to 127)
    }

    public static class ColorHelper
    {
        // Definisce i 15 colori standard dei mattoncini Lego 1x1
        public static List<LegoColor> GetStandardLegoColors()
        {
            return new List<LegoColor>
            {
                new LegoColor("Bianco", Color.FromArgb(255, 255, 255)),
                new LegoColor("Nero", Color.FromArgb(0, 0, 0)),
                new LegoColor("Giallo", Color.FromArgb(255, 255, 0)),
                new LegoColor("Rosso", Color.FromArgb(255, 0, 0)),
                new LegoColor("Azzurro", Color.FromArgb(0, 191, 255)),
                new LegoColor("Blu", Color.FromArgb(0, 0, 255)),
                new LegoColor("Arancione", Color.FromArgb(255, 165, 0)),
                new LegoColor("Verde Scuro", Color.FromArgb(0, 100, 0)),
                new LegoColor("Verde Chiaro", Color.FromArgb(144, 238, 144)),
                new LegoColor("Rosa", Color.FromArgb(255, 192, 203)),
                new LegoColor("Panna", Color.FromArgb(255, 253, 208)),
                new LegoColor("Grigio Chiaro", Color.FromArgb(211, 211, 211)),
                new LegoColor("Grigio Scuro", Color.FromArgb(105, 105, 105)),
                new LegoColor("Marrone", Color.FromArgb(165, 42, 42)),
                new LegoColor("Viola", Color.FromArgb(128, 0, 128))
            };
        }
        
        // Trova il colore Lego più vicino a un colore dato usando lo spazio colore CIELAB
        public static LegoColor FindNearestLegoColor(Color targetColor, List<LegoColor> legoColors)
        {
            if (legoColors == null || legoColors.Count == 0)
                return new LegoColor("Unknown", targetColor);

            CIELab targetLab = RgbToCIELab(targetColor);
            
            LegoColor nearestColor = legoColors[0];
            double minDistance = double.MaxValue;
            
            foreach (LegoColor legoColor in legoColors)
            {
                // La distanza è ora calcolata in uno spazio percettivamente uniforme
                double distance = CalculateCIELabDistance(targetLab, legoColor.LabColor);
                
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestColor = legoColor;
                }
            }
            
            return nearestColor;
        }

        // Calcola la distanza Euclidea tra due colori nello spazio CIELAB
        private static double CalculateCIELabDistance(CIELab lab1, CIELab lab2)
        {
            double dL = lab1.L - lab2.L;
            double dA = lab1.A - lab2.A;
            double dB = lab1.B - lab2.B;
            // Usa la formula CIE Delta E 2000 per una maggiore precisione (semplificata qui per velocità)
            return Math.Sqrt(dL * dL + dA * dA + dB * dB);
        }

        #region Color Space Conversion

        // Standard D65 illuminant reference white
        private const double refX = 95.047;
        private const double refY = 100.000;
        private const double refZ = 108.883;

        public static CIELab RgbToCIELab(Color rgb)
        {
            // Step 1: RGB to XYZ
            double r = rgb.R / 255.0;
            double g = rgb.G / 255.0;
            double b = rgb.B / 255.0;

            r = (r > 0.04045) ? Math.Pow((r + 0.055) / 1.055, 2.4) : r / 12.92;
            g = (g > 0.04045) ? Math.Pow((g + 0.055) / 1.055, 2.4) : g / 12.92;
            b = (b > 0.04045) ? Math.Pow((b + 0.055) / 1.055, 2.4) : b / 12.92;

            r *= 100.0;
            g *= 100.0;
            b *= 100.0;

            double x = r * 0.4124 + g * 0.3576 + b * 0.1805;
            double y = r * 0.2126 + g * 0.7152 + b * 0.0722;
            double z = r * 0.0193 + g * 0.1192 + b * 0.9505;

            // Step 2: XYZ to CIELab
            x /= refX;
            y /= refY;
            z /= refZ;

            x = (x > 0.008856) ? Math.Pow(x, 1.0 / 3.0) : (7.787 * x) + (16.0 / 116.0);
            y = (y > 0.008856) ? Math.Pow(y, 1.0 / 3.0) : (7.787 * y) + (16.0 / 116.0);
            z = (z > 0.008856) ? Math.Pow(z, 1.0 / 3.0) : (7.787 * z) + (16.0 / 116.0);

            return new CIELab
            {
                L = (116.0 * y) - 16.0,
                A = 500.0 * (x - y),
                B = 200.0 * (y - z)
            };
        }

        #endregion
        
        // Calcola la luminosità di un colore
        public static double CalculateLuminance(Color color)
        {
            // Formula per la luminosità percepita (luma)
            return 0.299 * color.R + 0.587 * color.G + 0.114 * color.B;
        }
    }
}