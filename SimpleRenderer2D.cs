using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SlotMachine2
{
    /// <summary>
    /// Sistem simplu de randare 2D folosind VBO și shaders pentru OpenTK 4.x
    /// </summary>
    public static class SimpleRenderer2D
    {
        private static int shaderProgram;
        private static int vbo;
        private static int vao;
        private static bool initialized = false;

        /// <summary>
        /// Inițializează renderer-ul 2D
        /// </summary>
        public static void Initialize()
        {
            if (initialized) return;

            // Creează shader-ul simplu pentru randare 2D
            string vertexShaderSource = @"
#version 330 core
layout (location = 0) in vec2 aPosition;
layout (location = 1) in vec2 aTexCoord;
layout (location = 2) in vec4 aColor;

uniform mat4 projection;

out vec2 TexCoord;
out vec4 Color;

void main()
{
    gl_Position = projection * vec4(aPosition, 0.0, 1.0);
    TexCoord = aTexCoord;
    Color = aColor;
}";

            string fragmentShaderSource = @"
#version 330 core
in vec2 TexCoord;
in vec4 Color;

uniform sampler2D uTexture;
uniform bool useTexture;

out vec4 FragColor;

void main()
{
    if (useTexture)
    {
        FragColor = texture(uTexture, TexCoord) * Color;
    }
    else
    {
        FragColor = Color;
    }
}";

            // Compilează shader-ele
            int vertexShader = CompileShader(ShaderType.VertexShader, vertexShaderSource);
            int fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentShaderSource);

            // Creează programul shader
            shaderProgram = GL.CreateProgram();
            GL.AttachShader(shaderProgram, vertexShader);
            GL.AttachShader(shaderProgram, fragmentShader);
            GL.LinkProgram(shaderProgram);

            // Verifică erorile de linkare
            GL.GetProgram(shaderProgram, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(shaderProgram);
                throw new Exception($"Eroare la linkarea shader-ului: {infoLog}");
            }

            // Șterge shader-ele (nu mai sunt necesare după linkare)
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);

            // Creează VBO și VAO
            vbo = GL.GenBuffer();
            vao = GL.GenVertexArray();

            GL.BindVertexArray(vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            // Configurează atributele vertex-ului
            // Position (vec2)
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // TexCoord (vec2)
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // Color (vec4)
            GL.VertexAttribPointer(2, 4, VertexAttribPointerType.Float, false, 8 * sizeof(float), 4 * sizeof(float));
            GL.EnableVertexAttribArray(2);

            GL.BindVertexArray(0);

            initialized = true;
        }

        /// <summary>
        /// Compilează un shader
        /// </summary>
        private static int CompileShader(ShaderType type, string source)
        {
            int shader = GL.CreateShader(type);
            GL.ShaderSource(shader, source);
            GL.CompileShader(shader);

            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                GL.DeleteShader(shader);
                throw new Exception($"Eroare la compilarea shader-ului: {infoLog}");
            }

            return shader;
        }

        /// <summary>
        /// Setează matricea de proiecție
        /// </summary>
        public static void SetProjection(Matrix4 projection)
        {
            GL.UseProgram(shaderProgram);
            int projectionLocation = GL.GetUniformLocation(shaderProgram, "projection");
            GL.UniformMatrix4(projectionLocation, false, ref projection);
        }

        /// <summary>
        /// Desenează un dreptunghi colorat
        /// </summary>
        public static void DrawRectangle(float x, float y, float width, float height, Color4 color)
        {
            if (!initialized) Initialize();

            float[] vertices = new float[]
            {
                // Position      // TexCoord  // Color
                x, y,           0.0f, 0.0f, color.R, color.G, color.B, color.A,
                x + width, y,   1.0f, 0.0f, color.R, color.G, color.B, color.A,
                x + width, y + height, 1.0f, 1.0f, color.R, color.G, color.B, color.A,
                x, y + height,  0.0f, 1.0f, color.R, color.G, color.B, color.A
            };

            GL.UseProgram(shaderProgram);
            GL.BindVertexArray(vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            int useTextureLocation = GL.GetUniformLocation(shaderProgram, "useTexture");
            GL.Uniform1(useTextureLocation, 0); // Nu folosește textură

            GL.DrawArrays(PrimitiveType.TriangleFan, 0, 4);
            GL.BindVertexArray(0);
        }

        /// <summary>
        /// Desenează o textură
        /// </summary>
        public static void DrawTexture(int textureId, float x, float y, float width, float height)
        {
            if (!initialized) Initialize();

            float[] vertices = new float[]
            {
                // Position      // TexCoord  // Color (alb pentru textură)
                x, y,           0.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f,
                x + width, y,   1.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f,
                x + width, y + height, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f,
                x, y + height,  0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f
            };

            GL.UseProgram(shaderProgram);
            GL.BindVertexArray(vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, textureId);

            int useTextureLocation = GL.GetUniformLocation(shaderProgram, "useTexture");
            GL.Uniform1(useTextureLocation, 1); // Folosește textură

            int textureLocation = GL.GetUniformLocation(shaderProgram, "uTexture");
            GL.Uniform1(textureLocation, 0);

            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            GL.DrawArrays(PrimitiveType.TriangleFan, 0, 4);

            GL.Disable(EnableCap.Blend);
            GL.BindVertexArray(0);
        }

        /// <summary>
        /// Curăță resursele
        /// </summary>
        public static void Cleanup()
        {
            if (!initialized) return;

            GL.DeleteProgram(shaderProgram);
            GL.DeleteBuffer(vbo);
            GL.DeleteVertexArray(vao);
            initialized = false;
        }
    }
}

