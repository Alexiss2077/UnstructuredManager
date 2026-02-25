using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace UnstructuredManager
{
    /// <summary>Representa un bloque de subtítulo SRT.</summary>
    public class SrtEntry
    {
        public int    Numero    { get; set; }
        public string TiempoIni { get; set; } = "00:00:00,000";
        public string TiempoFin { get; set; } = "00:00:00,000";
        public string Texto     { get; set; } = "";

        public TimeSpan TiempoIniSpan => ParseSrtTime(TiempoIni);
        public TimeSpan TiempoFinSpan => ParseSrtTime(TiempoFin);
        public TimeSpan Duracion      => TiempoFinSpan - TiempoIniSpan;

        public static TimeSpan ParseSrtTime(string s)
        {
            // Formato: HH:mm:ss,mmm
            var m = Regex.Match(s, @"(\d+):(\d+):(\d+)[,.](\d+)");
            if (!m.Success) return TimeSpan.Zero;
            return new TimeSpan(0,
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                int.Parse(m.Groups[3].Value),
                int.Parse(m.Groups[4].Value));
        }

        public static string FormatSrtTime(TimeSpan t) =>
            $"{(int)t.TotalHours:D2}:{t.Minutes:D2}:{t.Seconds:D2},{t.Milliseconds:D3}";

        public bool TiemposValidos()
        {
            try
            {
                var ini = TiempoIniSpan;
                var fin = TiempoFinSpan;
                return ini >= TimeSpan.Zero && fin > ini;
            }
            catch { return false; }
        }
    }

    /// <summary>Lee y escribe archivos .srt.</summary>
    public static class SrtParser
    {
        public static List<SrtEntry> Leer(string texto)
        {
            var lista   = new List<SrtEntry>();
            var bloques = Regex.Split(texto.Trim(), @"\r?\n\r?\n");

            foreach (var bloque in bloques)
            {
                var lineas = bloque.Trim().Split('\n');
                if (lineas.Length < 2) continue;

                var entry = new SrtEntry();

                // Línea 1: número
                if (!int.TryParse(lineas[0].Trim(), out int num)) continue;
                entry.Numero = num;

                // Línea 2: tiempos
                var tiempos = Regex.Match(lineas[1].Trim(),
                    @"(\d{2}:\d{2}:\d{2}[,.]\d{3})\s*-->\s*(\d{2}:\d{2}:\d{2}[,.]\d{3})");
                if (!tiempos.Success) continue;
                entry.TiempoIni = tiempos.Groups[1].Value.Replace('.', ',');
                entry.TiempoFin = tiempos.Groups[2].Value.Replace('.', ',');

                // Líneas 3+: texto
                var textoLineas = new List<string>();
                for (int i = 2; i < lineas.Length; i++)
                    textoLineas.Add(lineas[i].TrimEnd('\r'));
                entry.Texto = string.Join(Environment.NewLine, textoLineas).Trim();

                lista.Add(entry);
            }

            return lista;
        }

        public static string Escribir(IEnumerable<SrtEntry> entradas)
        {
            var sb = new StringBuilder();
            int idx = 1;
            foreach (var e in entradas)
            {
                sb.AppendLine(idx.ToString());
                sb.AppendLine($"{e.TiempoIni} --> {e.TiempoFin}");
                sb.AppendLine(e.Texto);
                sb.AppendLine();
                idx++;
            }
            return sb.ToString().TrimEnd() + Environment.NewLine;
        }

        /// <summary>Valida solapamientos y devuelve lista de advertencias.</summary>
        public static List<string> Validar(List<SrtEntry> entradas)
        {
            var warns = new List<string>();
            for (int i = 0; i < entradas.Count; i++)
            {
                var e = entradas[i];
                if (!e.TiemposValidos())
                    warns.Add($"#{e.Numero}: tiempo de inicio mayor o igual al de fin.");
                if (string.IsNullOrWhiteSpace(e.Texto))
                    warns.Add($"#{e.Numero}: texto vacío.");
                if (i > 0 && e.TiempoIniSpan < entradas[i - 1].TiempoFinSpan)
                    warns.Add($"#{e.Numero}: se solapa con el subtítulo anterior.");
            }
            return warns;
        }
    }
}
