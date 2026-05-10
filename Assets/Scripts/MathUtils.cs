using UnityEngine;

namespace PolyStasis
{
    /// Static math/utility helpers — hash, seeded RNG, clamping, colour palette.
    internal static class MathUtils
    {
        public static uint Hash(string input)
        {
            uint h = 2166136261;
            foreach (char c in input)
            {
                h ^= c;
                h *= 16777619;
            }
            return h;
        }

        public static System.Func<float> Mulberry32(int seed)
        {
            uint state = (uint)seed;
            return () =>
            {
                state += 0x6D2B79F5;
                uint t = state;
                t = (t ^ (t >> 15)) * (1 | t);
                t ^= t + (t ^ (t >> 7)) * (61 | t);
                return ((t ^ (t >> 14)) >> 8) / 16777215f;
            };
        }

        public static float Clamp(float v, float min, float max) =>
            Mathf.Min(max, Mathf.Max(min, v));

        public static Color PaletteColor(float v)
        {
            Color[] colors =
            {
                HexToColor(0x5C7A96),
                HexToColor(0x7A90A8),
                HexToColor(0x8A9EB8),
                HexToColor(0x6B85A0),
                HexToColor(0x8898A8),
                HexToColor(0x4A6280),
            };
            return colors[Mathf.FloorToInt(v * colors.Length) % colors.Length];
        }

        public static Color HexToColor(uint hex)
        {
            return new Color(
                ((hex >> 16) & 0xFF) / 255f,
                ((hex >> 8) & 0xFF) / 255f,
                (hex & 0xFF) / 255f,
                1f
            );
        }

        public static Color HslToRgb(float h, float s, float l)
        {
            float c = (1f - Mathf.Abs(2f * l - 1f)) * s;
            float x = c * (1f - Mathf.Abs((h * 6f) % 2f - 1f));
            float m = l - c / 2f;
            float r = 0, g = 0, b = 0;
            if (h < 1f / 6f) { r = c; g = x; }
            else if (h < 2f / 6f) { r = x; g = c; }
            else if (h < 3f / 6f) { g = c; b = x; }
            else if (h < 4f / 6f) { g = x; b = c; }
            else if (h < 5f / 6f) { r = x; b = c; }
            else { r = c; b = x; }
            return new Color(r + m, g + m, b + m);
        }

        public static Shader FindShader()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s != null) return s;
            s = Shader.Find("Standard");
            return s;
        }
    }
}
