using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Drawing;
using System.Drawing.Imaging;

namespace SlotMachine2
{
    /// <summary>
    /// Clasa principală a jocului - fereastra și logica de randare
    /// </summary>
    public class SlotMachineGame : GameWindow
    {
        private SlotMachine slotMachine;
        private int[] textureIds; // ID-urile texturilor pentru cele 4 simboluri
        private UIElement? spinButton;
        private UIElement? cyclesUpDown;
        private UIElement? resultLabel;
        private Vector2 mousePosition;
        private double lastFrameTime;

        // Dimensiuni sloturi
        private const int SlotWidth = 250;
        private const int SlotHeight = 300;
        private const int SlotSpacing = 20;
        private const int StartX = 50;
        private const int StartY = 100;

        public SlotMachineGame() : base(GameWindowSettings.Default, new NativeWindowSettings()
        {
            ClientSize = new Vector2i(800, 600),
            Title = "Mașină de Sloturi - OpenTK"
        })
        {
            slotMachine = new SlotMachine();
            textureIds = new int[4];
            mousePosition = Vector2.Zero;
            lastFrameTime = 0;
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            // Inițializează OpenGL
            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            // Inițializează renderer-ul 2D
            SimpleRenderer2D.Initialize();

            // Configurează matricea de proiecție pentru coordonate 2D
            Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0, ClientSize.X, ClientSize.Y, 0, -1, 1);
            SimpleRenderer2D.SetProjection(projection);

            // Încarcă texturile
            LoadTextures();

            // Creează elementele UI
            CreateUIElements();
        }

        /// <summary>
        /// Încarcă toate texturile din folderul Resources
        /// </summary>
        private void LoadTextures()
        {
            string[] textureFiles = { "cherry.png", "lemon.png", "orange.png", "bar.png" };
            string resourcesPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources");

            for (int i = 0; i < textureFiles.Length; i++)
            {
                string texturePath = Path.Combine(resourcesPath, textureFiles[i]);
                try
                {
                    textureIds[i] = TextureLoader.LoadTexture(texturePath);
                    Console.WriteLine($"Textură încărcată: {textureFiles[i]}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Eroare la încărcarea texturii {textureFiles[i]}: {ex.Message}");
                    textureIds[i] = 0; // Textură invalidă
                }
            }
        }

        /// <summary>
        /// Creează elementele UI (butoane, controale)
        /// </summary>
        private void CreateUIElements()
        {
            // Buton "Trage!"
            spinButton = new UIElement(
                new Vector2(350, 450),
                new Vector2(100, 40),
                UIElementType.Button,
                "Trage!"
            );
            spinButton.OnClick = () =>
            {
                if (!slotMachine.IsSpinning && cyclesUpDown != null)
                {
                    slotMachine.StartSpin(cyclesUpDown.Value);
                }
            };

            // Numeric Up-Down pentru cicluri
            cyclesUpDown = new UIElement(
                new Vector2(350, 410),
                new Vector2(100, 30),
                UIElementType.NumericUpDown,
                "Cicluri"
            );
            cyclesUpDown.MinValue = 1;
            cyclesUpDown.MaxValue = 20;
            cyclesUpDown.Value = 5;

            // Label pentru rezultat
            resultLabel = new UIElement(
                new Vector2(300, 510),
                new Vector2(200, 40),
                UIElementType.Label,
                ""
            );
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            double currentTime = GLFW.GetTime();
            double deltaTime = currentTime - lastFrameTime;
            lastFrameTime = currentTime;

            // Actualizează mașina de sloturi
            slotMachine.Update(deltaTime);

            // Actualizează textul label-ului de rezultat
            if (resultLabel != null)
            {
                if (!string.IsNullOrEmpty(slotMachine.ResultMessage))
                {
                    resultLabel.Text = slotMachine.ResultMessage;
                }
                else
                {
                    resultLabel.Text = "";
                }
            }

            // Actualizează starea hover pentru elementele UI
            spinButton?.UpdateHover(mousePosition);
            cyclesUpDown?.UpdateHover(mousePosition);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            // Actualizează matricea de proiecție dacă fereastra s-a redimensionat
            Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0, ClientSize.X, ClientSize.Y, 0, -1, 1);
            SimpleRenderer2D.SetProjection(projection);

            // Desenează sloturile
            DrawSlots();

            // Desenează elementele UI
            DrawUI();

            SwapBuffers();
        }

        /// <summary>
        /// Desenează cele 3 sloturi cu simbolurile curente
        /// </summary>
        private void DrawSlots()
        {
            for (int i = 0; i < 3; i++)
            {
                int x = StartX + i * (SlotWidth + SlotSpacing);
                int y = StartY;
                int symbolIndex = slotMachine.CurrentSymbols[i];

                // Desenează fundalul slotului
                SimpleRenderer2D.DrawRectangle(x, y, SlotWidth, SlotHeight, new Color4(1.0f, 1.0f, 1.0f, 1.0f));

                // Desenează bordură (folosind 4 linii)
                float borderWidth = 3.0f;
                SimpleRenderer2D.DrawRectangle(x, y, SlotWidth, borderWidth, Color4.Black); // Top
                SimpleRenderer2D.DrawRectangle(x, y + SlotHeight - borderWidth, SlotWidth, borderWidth, Color4.Black); // Bottom
                SimpleRenderer2D.DrawRectangle(x, y, borderWidth, SlotHeight, Color4.Black); // Left
                SimpleRenderer2D.DrawRectangle(x + SlotWidth - borderWidth, y, borderWidth, SlotHeight, Color4.Black); // Right

                // Desenează textura simbolului
                if (symbolIndex >= 0 && symbolIndex < textureIds.Length && textureIds[symbolIndex] != 0)
                {
                    SimpleRenderer2D.DrawTexture(textureIds[symbolIndex], x + 25, y + 25, SlotWidth - 50, SlotHeight - 50);
                }
            }
        }


        /// <summary>
        /// Desenează elementele UI (butoane, controale, text)
        /// </summary>
        private void DrawUI()
        {
            // Desenează butonul "Trage!"
            if (spinButton != null)
            {
                spinButton.Render();
                DrawText(spinButton.Position + spinButton.Size / 2, "Trage!", 16, Color4.Black);
            }

            // Desenează Numeric Up-Down
            if (cyclesUpDown != null)
            {
                cyclesUpDown.Render();
                string cyclesText = $"Cicluri: {cyclesUpDown.Value}";
                DrawText(cyclesUpDown.Position + new Vector2(cyclesUpDown.Size.X / 2, cyclesUpDown.Size.Y / 2), cyclesText, 14, Color4.Black);
            }

            // Desenează label-ul de rezultat
            if (resultLabel != null && !string.IsNullOrEmpty(resultLabel.Text))
            {
                resultLabel.Render();
                Color4 resultColor = resultLabel.Text.Contains("CÂȘTIGAT") ? Color4.Green : Color4.Red;
                DrawText(resultLabel.Position + resultLabel.Size / 2, resultLabel.Text, 20, resultColor);
            }
        }

        /// <summary>
        /// Desenează text folosind TextRenderer
        /// </summary>
        private void DrawText(Vector2 position, string text, int fontSize, Color4 color)
        {
            TextRenderer.DrawText(position, text, fontSize, color, true);
        }

        protected override void OnMouseMove(MouseMoveEventArgs e)
        {
            base.OnMouseMove(e);
            mousePosition = new Vector2(e.Position.X, e.Position.Y);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButton.Left)
            {
                // Folosește poziția mouse-ului din MouseState
                Vector2 clickPos = new Vector2(MouseState.X, MouseState.Y);
                spinButton?.HandleClick(clickPos);
                cyclesUpDown?.HandleClick(clickPos);
            }
        }

        protected override void OnUnload()
        {
            base.OnUnload();

            // Șterge texturile simbolurilor
            foreach (int textureId in textureIds)
            {
                if (textureId != 0)
                {
                    TextureLoader.DeleteTexture(textureId);
                }
            }

            // Șterge cache-ul de texturi pentru text
            TextRenderer.ClearCache();

            // Curăță renderer-ul
            SimpleRenderer2D.Cleanup();
        }
    }
}

/// <summary>
/// Clasa Program - punctul de intrare al aplicației
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Generează imaginile dacă nu există
        GenerateImagesIfNeeded();

        using (var game = new SlotMachine2.SlotMachineGame())
        {
            game.Run();
        }
    }

    /// <summary>
    /// Generează imaginile simbolurilor dacă nu există deja
    /// </summary>
    static void GenerateImagesIfNeeded()
    {
        string resourcesPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources");
        Directory.CreateDirectory(resourcesPath);

        string[] imageFiles = { "cherry.png", "lemon.png", "orange.png", "bar.png" };
        bool allExist = imageFiles.All(f => File.Exists(Path.Combine(resourcesPath, f)));

        if (!allExist)
        {
            Console.WriteLine("Generând imaginile simbolurilor...");
            int width = 200;
            int height = 200;

            CreateSymbolImage(Path.Combine(resourcesPath, "cherry.png"), width, height, "C", System.Drawing.Color.Red);
            CreateSymbolImage(Path.Combine(resourcesPath, "lemon.png"), width, height, "L", System.Drawing.Color.Yellow);
            CreateSymbolImage(Path.Combine(resourcesPath, "orange.png"), width, height, "P", System.Drawing.Color.Orange);
            CreateSymbolImage(Path.Combine(resourcesPath, "bar.png"), width, height, "S", System.Drawing.Color.Blue);
            Console.WriteLine("Imagini generate cu succes!");
        }
    }

    static void CreateSymbolImage(string filepath, int width, int height, string letter, System.Drawing.Color color)
    {
        using (Bitmap bitmap = new Bitmap(width, height))
        {
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.White);

                // Desenează un cerc colorat
                int margin = 20;
                using (SolidBrush brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, margin, margin, width - 2 * margin, height - 2 * margin);
                }
                using (Pen pen = new Pen(System.Drawing.Color.Black, 3))
                {
                    g.DrawEllipse(pen, margin, margin, width - 2 * margin, height - 2 * margin);
                }

                // Desenează litera în centru
                using (Font font = new Font("Arial", 80, FontStyle.Bold))
                {
                    SizeF textSize = g.MeasureString(letter, font);
                    float x = (width - textSize.Width) / 2;
                    float y = (height - textSize.Height) / 2;
                    g.DrawString(letter, font, Brushes.White, x, y);
                }
            }

            bitmap.Save(filepath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}

