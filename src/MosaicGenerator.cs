using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;

namespace LegoMosaicCreator
{
    public static class MosaicGenerator
    {
        public static Bitmap GenerateLegoMosaic(Bitmap originalImage, Size boardSize, 
                                                List<LegoColor> legoColors, bool useDithering, float contrast, float saturation)
        {
            Bitmap processedImage = originalImage;
            if (contrast != 1.0f || saturation != 1.0f)
            {
                processedImage = ApplyContrastSaturationFilter(originalImage, contrast, saturation);
            }
            
            Bitmap sampledImage = CreateSampledImage(processedImage, boardSize);
            
            Bitmap mosaic;
            if (useDithering)
            {
                mosaic = ApplyCIELabDithering(sampledImage, legoColors);
            }
            else
            {
                mosaic = new Bitmap(boardSize.Width, boardSize.Height, PixelFormat.Format32bppArgb);
                for (int y = 0; y < boardSize.Height; y++)
                {
                    for (int x = 0; x < boardSize.Width; x++)
                    {
                        Color originalColor = sampledImage.GetPixel(x, y);
                        LegoColor legoColor = ColorHelper.FindNearestLegoColor(originalColor, legoColors);
                        mosaic.SetPixel(x, y, legoColor.Color);
                    }
                }
            }
            
            return mosaic;
        }

        private static Bitmap CreateSampledImage(Bitmap original, Size targetSize)
        {
            Bitmap sampled = new Bitmap(targetSize.Width, targetSize.Height, PixelFormat.Format32bppArgb);
            float xRatio = (float)original.Width / targetSize.Width;
            float yRatio = (float)original.Height / targetSize.Height;

            for (int y = 0; y < targetSize.Height; y++)
            {
                for (int x = 0; x < targetSize.Width; x++)
                {
                    int startX = (int)(x * xRatio);
                    int startY = (int)(y * yRatio);
                    int endX = (int)((x + 1) * xRatio);
                    int endY = (int)((y + 1) * yRatio);
                    Rectangle sourceRect = new Rectangle(startX, startY, endX - startX, endY - startY);
                    Color avgColor = GetAverageColor(original, sourceRect);
                    sampled.SetPixel(x, y, avgColor);
                }
            }
            return sampled;
        }

        private static Color GetAverageColor(Bitmap image, Rectangle rect)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return Color.Black;

            long totalR = 0, totalG = 0, totalB = 0;
            int pixelCount = 0;
            int endX = Math.Min(rect.Right, image.Width);
            int endY = Math.Min(rect.Bottom, image.Height);

            for (int y = rect.Y; y < endY; y++)
            {
                for (int x = rect.X; x < endX; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    totalR += pixel.R;
                    totalG += pixel.G;
                    totalB += pixel.B;
                    pixelCount++;
                }
            }
            
            if (pixelCount == 0) return Color.Black;
            return Color.FromArgb((int)(totalR / pixelCount), (int)(totalG / pixelCount), (int)(totalB / pixelCount));
        }

        private static Bitmap ApplyContrastSaturationFilter(Bitmap original, float contrast, float saturation)
        {
            Bitmap adjusted = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(adjusted))
            {
                float r = 0.3086f * (1 - saturation);
                float gr = 0.6094f * (1 - saturation);
                float b = 0.0820f * (1 - saturation);
                float t = (1.0f - contrast) / 2.0f;

                ColorMatrix cm = new ColorMatrix(new float[][] {
                    new float[] {contrast * (r + saturation), contrast * r, contrast * r, 0, 0},
                    new float[] {contrast * gr, contrast * (gr + saturation), contrast * gr, 0, 0},
                    new float[] {contrast * b, contrast * b, contrast * (b + saturation), 0, 0},
                    new float[] {0, 0, 0, 1, 0},
                    new float[] {t, t, t, 0, 1}
                });

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(cm);
                g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);
            }
            return adjusted;
        }

        private static Bitmap ApplyCIELabDithering(Bitmap image, List<LegoColor> legoColors)
        {
            Bitmap result = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            
            var lBuffer = new double[image.Width, image.Height];
            var aBuffer = new double[image.Width, image.Height];
            var bBuffer = new double[image.Width, image.Height];

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    CIELab lab = ColorHelper.RgbToCIELab(image.GetPixel(x, y));
                    lBuffer[x, y] = lab.L;
                    aBuffer[x, y] = lab.A;
                    bBuffer[x, y] = lab.B;
                }
            }

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    var currentLab = new CIELab { L = lBuffer[x, y], A = aBuffer[x, y], B = bBuffer[x, y] };

                    LegoColor match = FindNearestLegoColorInLab(currentLab, legoColors);
                    result.SetPixel(x, y, match.Color);
                    
                    double errorL = currentLab.L - match.LabColor.L;
                    double errorA = currentLab.A - match.LabColor.A;
                    double errorB = currentLab.B - match.LabColor.B;

                    if (x + 1 < image.Width)
                        DistributeLabError(lBuffer, aBuffer, bBuffer, x + 1, y, errorL, errorA, errorB, 7.0 / 16.0);
                    if (y + 1 < image.Height)
                    {
                        if (x > 0)
                            DistributeLabError(lBuffer, aBuffer, bBuffer, x - 1, y + 1, errorL, errorA, errorB, 3.0 / 16.0);
                        DistributeLabError(lBuffer, aBuffer, bBuffer, x, y + 1, errorL, errorA, errorB, 5.0 / 16.0);
                        if (x + 1 < image.Width)
                            DistributeLabError(lBuffer, aBuffer, bBuffer, x + 1, y + 1, errorL, errorA, errorB, 1.0 / 16.0);
                    }
                }
            }
            return result;
        }

        private static LegoColor FindNearestLegoColorInLab(CIELab targetLab, List<LegoColor> legoColors)
        {
            LegoColor nearest = legoColors[0];
            double minDistance = double.MaxValue;
            foreach (var color in legoColors)
            {
                double dL = targetLab.L - color.LabColor.L;
                double dA = targetLab.A - color.LabColor.A;
                double dB = targetLab.B - color.LabColor.B;
                double distance = dL * dL + dA * dA + dB * dB;
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = color;
                }
            }
            return nearest;
        }
        
        private static void DistributeLabError(double[,] l, double[,] a, double[,] b, int x, int y, double erL, double erA, double erB, double factor)
        {
            l[x, y] += erL * factor;
            a[x, y] += erA * factor;
            b[x, y] += erB * factor;
        }
        
        public static Bitmap CreatePreview(Bitmap original, int scaleFactor, Color baseplateColor, PieceType pieceType, bool transparentEffect)
        {
            int newWidth = original.Width * scaleFactor;
            int newHeight = original.Height * scaleFactor;
            Bitmap scaled = new Bitmap(newWidth, newHeight, PixelFormat.Format32bppArgb);
            
            using (Graphics g = Graphics.FromImage(scaled))
            {
                g.Clear(baseplateColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int padding = 1;
                int diameter = scaleFactor - (padding * 2);
                
                for (int y = 0; y < original.Height; y++)
                {
                    for (int x = 0; x < original.Width; x++)
                    {
                        Color pixelColor = original.GetPixel(x, y);
                        int posX = (x * scaleFactor) + padding;
                        int posY = (y * scaleFactor) + padding;

                        int alpha = transparentEffect ? 180 : 255;
                        Color drawColor = Color.FromArgb(alpha, pixelColor);
                        
                        using (var brush = new SolidBrush(drawColor))
                        {
                            if (pieceType == PieceType.Round)
                                g.FillEllipse(brush, posX, posY, diameter, diameter);
                            else
                                g.FillRectangle(brush, posX, posY, diameter, diameter);
                        }

                        // Disegna lo stud (tondo) sopra se non è trasparente, per dare effetto 3D
                        if (!transparentEffect)
                        {
                            using (var studBrush = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
                            {
                                int studSize = diameter / 2;
                                int studOffset = (diameter - studSize) / 2;
                                g.FillEllipse(studBrush, posX + studOffset, posY + studOffset, studSize, studSize);
                            }
                        }
                        
                        if (pixelColor.R < 40 && pixelColor.G < 40 && pixelColor.B < 40)
                        {
                            using (var borderPen = new Pen(Color.FromArgb(60, 60, 60), 1))
                            {
                                if (pieceType == PieceType.Round)
                                    g.DrawEllipse(borderPen, posX, posY, diameter, diameter);
                                else
                                    g.DrawRectangle(borderPen, posX, posY, diameter, diameter);
                            }
                        }
                    }
                }
            }
            return scaled;
        }

        public static void SaveInstructions(Bitmap mosaic, List<LegoColor> legoColors, string filePath, Func<string, string> loc)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine(loc("Export_Title"));
                writer.WriteLine("============================");
                writer.WriteLine($"\n" + string.Format(loc("Export_Dimensions"), mosaic.Width, mosaic.Height) + "\n");
                
                var colorCount = new Dictionary<Color, int>();
                for (int y = 0; y < mosaic.Height; y++)
                {
                    for (int x = 0; x < mosaic.Width; x++)
                    {
                        Color pixelColor = mosaic.GetPixel(x, y);
                        if (!colorCount.ContainsKey(pixelColor)) colorCount[pixelColor] = 0;
                        colorCount[pixelColor]++;
                    }
                }

                var colorMap = new Dictionary<Color, string>();
                var colorCharMap = new Dictionary<Color, char>();
                char currentChar = 'A';
                
                writer.WriteLine(loc("Export_LegendTitle"));
                writer.WriteLine("---------------------------------------");
                foreach (var legoColor in legoColors)
                {
                    if (colorCount.ContainsKey(legoColor.Color))
                    {
                        colorMap[legoColor.Color] = legoColor.Name;
                        colorCharMap[legoColor.Color] = currentChar;
                        writer.WriteLine($"{currentChar}: {legoColor.Name} - {colorCount[legoColor.Color]}");
                        currentChar++;
                    }
                }

                writer.WriteLine("\n" + loc("Export_BuildPlanTitle"));
                writer.WriteLine("--------------------");

                for (int y = 0; y < mosaic.Height; y++)
                {
                    for (int x = 0; x < mosaic.Width; x++)
                    {
                        Color pixelColor = mosaic.GetPixel(x, y);
                        writer.Write((colorCharMap.ContainsKey(pixelColor) ? colorCharMap[pixelColor] : '?') + " ");
                    }
                    writer.WriteLine();
                }
                
                writer.WriteLine($"\n" + string.Format(loc("Export_Total"), mosaic.Width * mosaic.Height));
            }
        }

        public static void SaveInstructionsAsHtml(Bitmap mosaic, List<LegoColor> legoColors, string filePath, PieceType pieceType, Func<string, string> loc)
        {
            var sb = new StringBuilder();
            string borderRadius = pieceType == PieceType.Round ? "50%" : "0%";
            
            // Header and CSS
            sb.AppendLine($"<!DOCTYPE html><html><head><title>{loc("Html_Title")}</title><style>");
            sb.AppendLine("body { font-family: 'Segoe UI', sans-serif; background-color: #2D2D30; color: #F1F1F1; margin: 20px; }");
            sb.AppendLine("h1, h2 { color: #00AEEF; border-bottom: 2px solid #555; padding-bottom: 5px; }");
            sb.AppendLine(".container { display: flex; flex-wrap: wrap; gap: 30px; }");
            sb.AppendLine(".plan, .legend { background-color: #3E3E42; padding: 15px; border-radius: 8px; }");
            sb.AppendLine(".plan table { border-collapse: collapse; }");
            sb.AppendLine($".plan td {{ width: 20px; height: 20px; border: 1px solid #555; border-radius: {borderRadius}; }}");
            sb.AppendLine(".legend table { border-collapse: collapse; width: 100%; }");
            sb.AppendLine(".legend th, .legend td { padding: 8px; text-align: left; border-bottom: 1px solid #555; }");
            sb.AppendLine(".color-swatch { width: 20px; height: 20px; display: inline-block; vertical-align: middle; border-radius: 50%; border: 1px solid #888; }");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine($"<h1>{loc("Html_Title")}: {mosaic.Width}x{mosaic.Height}</h1>");
            
            var colorCount = new Dictionary<Color, int>();
            for (int y = 0; y < mosaic.Height; y++) {
                for (int x = 0; x < mosaic.Width; x++) {
                    Color pixelColor = mosaic.GetPixel(x, y);
                    if (!colorCount.ContainsKey(pixelColor)) colorCount[pixelColor] = 0;
                    colorCount[pixelColor]++;
                }
            }

            // Main Container
            sb.AppendLine("<div class='container'>");

            // Legend/Parts List
            sb.AppendLine($"<div class='legend'><h2>{loc("Html_LegendHeader")}</h2><table>");
            sb.AppendLine($"<tr><th>{loc("Html_ColColor")}</th><th>{loc("Html_ColName")}</th><th>{loc("Html_ColQty")}</th></tr>");
            foreach (var legoColor in legoColors)
            {
                if (colorCount.ContainsKey(legoColor.Color))
                {
                    string hexColor = $"#{legoColor.Color.R:X2}{legoColor.Color.G:X2}{legoColor.Color.B:X2}";
                    sb.AppendLine($"<tr><td><span class='color-swatch' style='background-color:{hexColor}'></span></td><td>{legoColor.Name}</td><td>{colorCount[legoColor.Color]}</td></tr>");
                }
            }
            sb.AppendLine($"<tr><td colspan='2'><b>{loc("Html_Total")}</b></td><td><b>{mosaic.Width * mosaic.Height}</b></td></tr>");
            sb.AppendLine("</table></div>");

            // Build Plan
            sb.AppendLine($"<div class='plan'><h2>{loc("Export_BuildPlanTitle")}</h2><table>");
            for (int y = 0; y < mosaic.Height; y++)
            {
                sb.AppendLine("<tr>");
                for (int x = 0; x < mosaic.Width; x++)
                {
                    Color pixelColor = mosaic.GetPixel(x, y);
                    string hexColor = $"#{pixelColor.R:X2}{pixelColor.G:X2}{pixelColor.B:X2}";
                    sb.AppendLine($"<td style='background-color:{hexColor}'></td>");
                }
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table></div>");

            sb.AppendLine("</div></body></html>"); // Close container and body/html

            File.WriteAllText(filePath, sb.ToString());
        }
    }
}