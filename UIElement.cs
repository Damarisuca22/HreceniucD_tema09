using OpenTK.Mathematics;

namespace SlotMachine2
{
    /// <summary>
    /// Tipuri de elemente UI
    /// </summary>
    public enum UIElementType
    {
        Button,
        NumericUpDown,
        Label
    }

    /// <summary>
    /// Clasă de bază pentru elementele UI (butoane, controale)
    /// </summary>
    public class UIElement
    {
        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; }
        public UIElementType Type { get; set; }
        public string Text { get; set; }
        public bool IsHovered { get; private set; }
        public bool IsPressed { get; private set; }
        public Action? OnClick { get; set; }
        public int Value { get; set; } // Pentru NumericUpDown
        public int MinValue { get; set; }
        public int MaxValue { get; set; }

        public UIElement(Vector2 position, Vector2 size, UIElementType type, string text = "")
        {
            Position = position;
            Size = size;
            Type = type;
            Text = text;
            IsHovered = false;
            IsPressed = false;
            Value = 1;
            MinValue = 1;
            MaxValue = 20;
        }

        /// <summary>
        /// Verifică dacă un punct (coordonate mouse) este în interiorul elementului
        /// </summary>
        public bool ContainsPoint(Vector2 point)
        {
            return point.X >= Position.X && point.X <= Position.X + Size.X &&
                   point.Y >= Position.Y && point.Y <= Position.Y + Size.Y;
        }

        /// <summary>
        /// Actualizează starea hover
        /// </summary>
        public void UpdateHover(Vector2 mousePosition)
        {
            IsHovered = ContainsPoint(mousePosition);
        }

        /// <summary>
        /// Gestionează click-ul mouse-ului
        /// </summary>
        public bool HandleClick(Vector2 mousePosition)
        {
            if (ContainsPoint(mousePosition))
            {
                if (Type == UIElementType.NumericUpDown)
                {
                    // Verifică dacă click-ul este pe butonul de incrementare sau decrementare
                    float buttonWidth = 30;
                    float leftButtonX = Position.X;
                    float rightButtonX = Position.X + Size.X - buttonWidth;

                    if (mousePosition.X < leftButtonX + buttonWidth)
                    {
                        // Buton stânga (decrementare)
                        Value = Math.Max(MinValue, Value - 1);
                        return true;
                    }
                    else if (mousePosition.X > rightButtonX)
                    {
                        // Buton dreapta (incrementare)
                        Value = Math.Min(MaxValue, Value + 1);
                        return true;
                    }
                }
                else
                {
                    // Buton normal
                    OnClick?.Invoke();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Desenează elementul UI folosind SimpleRenderer2D
        /// </summary>
        public void Render()
        {
            // Setează culoarea în funcție de tip și stare
            Color4 color = Color4.White;
            if (Type == UIElementType.Button)
            {
                color = IsHovered ? new Color4(0.7f, 0.7f, 0.9f, 1.0f) : new Color4(0.5f, 0.5f, 0.7f, 1.0f);
            }
            else if (Type == UIElementType.NumericUpDown)
            {
                color = new Color4(0.9f, 0.9f, 0.9f, 1.0f);
            }
            else if (Type == UIElementType.Label)
            {
                color = new Color4(1.0f, 1.0f, 1.0f, 1.0f);
            }

            // Desenează dreptunghiul de fundal
            SimpleRenderer2D.DrawRectangle(Position.X, Position.Y, Size.X, Size.Y, color);

            // Desenează bordură (folosind 4 linii)
            float borderWidth = 2.0f;
            SimpleRenderer2D.DrawRectangle(Position.X, Position.Y, Size.X, borderWidth, Color4.Black); // Top
            SimpleRenderer2D.DrawRectangle(Position.X, Position.Y + Size.Y - borderWidth, Size.X, borderWidth, Color4.Black); // Bottom
            SimpleRenderer2D.DrawRectangle(Position.X, Position.Y, borderWidth, Size.Y, Color4.Black); // Left
            SimpleRenderer2D.DrawRectangle(Position.X + Size.X - borderWidth, Position.Y, borderWidth, Size.Y, Color4.Black); // Right
        }
    }
}

