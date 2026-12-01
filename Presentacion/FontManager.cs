using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    public enum FontWeight
    {
        Regular,
        Medium,
        SemiBold,
        Bold
    }

    /// <summary>Carga las caras Inter privadas y mantiene sus recursos hasta salir.</summary>
    public static class FontManager
    {
        private static readonly Dictionary<FontWeight, PrivateFontCollection> Collections =
            new Dictionary<FontWeight, PrivateFontCollection>();
        private static readonly List<IntPtr> MemoryBlocks = new List<IntPtr>();
        private static readonly Dictionary<string, Font> Fonts = new Dictionary<string, Font>();
        private static readonly object Sync = new object();
        private static bool _initialized;
        private static bool _exitHandlerRegistered;
        private static string _uiFamily = "Segoe UI";

        public static Font GetFont(float size, FontWeight weight, string familyOverride = null)
        {
            lock (Sync)
            {
                EnsureInitialized();
                string key = size.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) +
                    "|" + weight + "|" + (familyOverride ?? "Inter");
                if (Fonts.TryGetValue(key, out Font cached)) return cached;

                Font created = TryCreateFont(size, weight, familyOverride);
                Fonts.Add(key, created);
                return created;
            }
        }

        public static bool IsManaged(Font font)
        {
            if (font == null) return false;
            lock (Sync) return Fonts.Values.Any(cached => ReferenceEquals(cached, font));
        }

        private static Font TryCreateFont(float size, FontWeight weight, string familyOverride)
        {
            FontStyle fallbackStyle = weight == FontWeight.Bold || weight == FontWeight.SemiBold
                ? FontStyle.Bold : FontStyle.Regular;

            if (!string.IsNullOrWhiteSpace(familyOverride))
            {
                try { return new Font(familyOverride, size, fallbackStyle, GraphicsUnit.Point); }
                catch { /* Usa Inter o Segoe UI debajo. */ }
            }

            try
            {
                return new Font(_uiFamily, size, fallbackStyle, GraphicsUnit.Point);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("No se pudo crear la fuente " + _uiFamily + ": " + ex.Message);
            }

            try
            {
                if (Collections.TryGetValue(weight, out PrivateFontCollection collection) &&
                    collection.Families.Length > 0)
                {
                    FontFamily family = collection.Families[0];
                    return new Font(family, size, FontStyle.Regular, GraphicsUnit.Point);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("No se pudo crear una fuente Inter: " + ex.Message);
            }

            try { return new Font("Segoe UI", size, fallbackStyle, GraphicsUnit.Point); }
            catch { return SystemFonts.MessageBoxFont; }
        }

        private static void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;
            string[] installedFamilies = FontFamilyNames();
            _uiFamily = installedFamilies.Contains("Optima", StringComparer.OrdinalIgnoreCase)
                ? "Optima"
                : installedFamilies.Contains("Candara", StringComparer.OrdinalIgnoreCase)
                    ? "Candara" : "Segoe UI";
            Debug.WriteLine("Tipografía de interfaz seleccionada: " + _uiFamily);
            LoadFace(FontWeight.Regular, "Inter-Regular.ttf");
            LoadFace(FontWeight.Medium, "Inter-Medium.ttf");
            LoadFace(FontWeight.SemiBold, "Inter-SemiBold.ttf");
            LoadFace(FontWeight.Bold, "Inter-Bold.ttf");
            if (!_exitHandlerRegistered)
            {
                Application.ApplicationExit += (_, __) => ReleaseResources();
                _exitHandlerRegistered = true;
            }
        }

        private static string[] FontFamilyNames()
        {
            try { return FontFamily.Families.Select(family => family.Name).ToArray(); }
            catch { return new[] { "Segoe UI" }; }
        }

        private static void LoadFace(FontWeight weight, string fileName)
        {
            IntPtr memory = IntPtr.Zero;
            PrivateFontCollection collection = null;
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                string resource = assembly.GetManifestResourceNames().FirstOrDefault(name =>
                    name.EndsWith(".Resources.Fonts." + fileName, StringComparison.OrdinalIgnoreCase));
                if (resource == null) throw new InvalidOperationException("No existe el recurso " + fileName);

                using (var stream = assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null) throw new InvalidOperationException("No se pudo leer " + resource);
                    byte[] bytes;
                    using (var copy = new MemoryStream())
                    {
                        stream.CopyTo(copy);
                        bytes = copy.ToArray();
                    }
                    memory = Marshal.AllocCoTaskMem(bytes.Length);
                    Marshal.Copy(bytes, 0, memory, bytes.Length);
                    collection = new PrivateFontCollection();
                    collection.AddMemoryFont(memory, bytes.Length);
                }

                if (collection.Families.Length == 0)
                    throw new InvalidOperationException("Inter no expuso ninguna familia para " + fileName);

                Collections[weight] = collection;
                MemoryBlocks.Add(memory);
                memory = IntPtr.Zero;
                Debug.WriteLine("Inter " + weight + " cargada como: " + collection.Families[0].Name);
            }
            catch (Exception ex)
            {
                collection?.Dispose();
                if (memory != IntPtr.Zero) Marshal.FreeCoTaskMem(memory);
                Debug.WriteLine("Inter " + weight + " no disponible; se usará Segoe UI: " + ex.Message);
            }
        }

        private static void ReleaseResources()
        {
            lock (Sync)
            {
                foreach (Font font in Fonts.Values) font.Dispose();
                Fonts.Clear();
                foreach (PrivateFontCollection collection in Collections.Values) collection.Dispose();
                Collections.Clear();
                foreach (IntPtr block in MemoryBlocks) Marshal.FreeCoTaskMem(block);
                MemoryBlocks.Clear();
            }
        }
    }
}
