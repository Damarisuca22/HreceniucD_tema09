using OpenTK.Graphics.OpenGL4;
using System.Drawing;
using System.Drawing.Imaging;

namespace SlotMachine2
{
    /// <summary>
    /// Clasă pentru încărcarea și gestionarea texturilor OpenGL
    /// </summary>
    public class TextureLoader
    {
        /// <summary>
        /// Încarcă o textură dintr-un fișier PNG
        /// </summary>
        /// <param name="path">Calea către fișierul imagine</param>
        /// <returns>ID-ul texturii OpenGL</returns>
        public static int LoadTexture(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Fișierul textură nu a fost găsit: {path}");
            }

            // Generează un ID pentru textură
            int textureId = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, textureId);

            // Încarcă imaginea folosind System.Drawing
            using (Bitmap bitmap = new Bitmap(path))
            {
                // Convertește la format RGBA
                BitmapData data = bitmap.LockBits(
                    new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                // Încarcă datele în OpenGL
                GL.TexImage2D(
                    TextureTarget.Texture2D,
                    0,
                    PixelInternalFormat.Rgba,
                    bitmap.Width,
                    bitmap.Height,
                    0,
                    OpenTK.Graphics.OpenGL4.PixelFormat.Bgra,
                    PixelType.UnsignedByte,
                    data.Scan0);

                bitmap.UnlockBits(data);
            }

            // Setează parametrii de filtrare
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);

            return textureId;
        }

        /// <summary>
        /// Șterge o textură din memorie
        /// </summary>
        /// <param name="textureId">ID-ul texturii de șters</param>
        public static void DeleteTexture(int textureId)
        {
            GL.DeleteTexture(textureId);
        }
    }
}

