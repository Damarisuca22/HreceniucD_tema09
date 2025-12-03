using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Drawing;
using System.Drawing.Imaging;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace SlotMachine2
{
    /// <summary>
    /// Clasă helper pentru desenarea textului folosind texturi generate
    /// </summary>
    public static class TextRenderer
    {
        private static Dictionary<string, int> textureCache = new Dictionary<string, int>();

        /// <summary>
        /// Desenează text la o poziție specificată
        /// </summary>
        public static void DrawText(Vector2 position, string text, int fontSize, Color4 color, bool centerAlign = true)
        {
            if (string.IsNullOrEmpty(text)) return;

            string cacheKey = $"{text}_{fontSize}_{color}";
            int textureId;

            // Verifică cache-ul
            if (!textureCache.ContainsKey(cacheKey))
            {
                textureId = CreateTextTexture(text, fontSize, color);
                textureCache[cacheKey] = textureId;
            }
            else
            {
                textureId = textureCache[cacheKey];
            }

            // Calculează dimensiunile textului
            SizeF textSize = MeasureText(text, fontSize);
            float width = textSize.Width;
            float height = textSize.Height;

            // Calculează poziția (centrare dacă este necesar)
            float x = centerAlign ? position.X - width / 2 : position.X;
            float y = centerAlign ? position.Y - height / 2 : position.Y;

            // Desenează textura
            DrawTexture(textureId, x, y, width, height);
        }

        /// <summary>
        /// Creează o textură din text
        /// </summary>
        private static int CreateTextTexture(string text, int fontSize, Color4 color)
        {
            // Măsoară textul
            SizeF textSize = MeasureText(text, fontSize);
            int width = (int)Math.Ceiling(textSize.Width) + 10;
            int height = (int)Math.Ceiling(textSize.Height) + 10;

            // Creează bitmap
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Desenează textul
                    using (Font font = new Font("Arial", fontSize, FontStyle.Bold))
                    {
                        System.Drawing.Color drawColor = System.Drawing.Color.FromArgb(
                            (int)(color.A * 255),
                            (int)(color.R * 255),
                            (int)(color.G * 255),
                            (int)(color.B * 255));

                        using (SolidBrush brush = new SolidBrush(drawColor))
                        {
                            g.DrawString(text, font, brush, 5, 5);
                        }
                    }
                }

                // Convertește la textură OpenGL
                int textureId = GL.GenTexture();
                GL.BindTexture(TextureTarget.Texture2D, textureId);

                BitmapData data = bitmap.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format32bppArgb);

                GL.TexImage2D(
                    TextureTarget.Texture2D,
                    0,
                    PixelInternalFormat.Rgba,
                    width,
                    height,
                    0,
                    OpenTK.Graphics.OpenGL4.PixelFormat.Bgra,
                    PixelType.UnsignedByte,
                    data.Scan0);

                bitmap.UnlockBits(data);

                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

                return textureId;
            }
        }

        /// <summary>
        /// Măsoară dimensiunile textului
        /// </summary>
        private static SizeF MeasureText(string text, int fontSize)
        {
            using (Bitmap tempBitmap = new Bitmap(1, 1))
            {
                using (Graphics g = Graphics.FromImage(tempBitmap))
                {
                    using (Font font = new Font("Arial", fontSize, FontStyle.Bold))
                    {
                        return g.MeasureString(text, font);
                    }
                }
            }
        }

        /// <summary>
        /// Desenează o textură la o poziție și dimensiune specificată
        /// </summary>
        private static void DrawTexture(int textureId, float x, float y, float width, float height)
        {
            SimpleRenderer2D.DrawTexture(textureId, x, y, width, height);
        }

        /// <summary>
        /// Șterge toate texturile din cache
        /// </summary>
        public static void ClearCache()
        {
            foreach (var textureId in textureCache.Values)
            {
                GL.DeleteTexture(textureId);
            }
            textureCache.Clear();
        }
    }
}

