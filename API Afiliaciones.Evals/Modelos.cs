namespace API_Afiliaciones.Evals
{
    using System.Globalization;
    using System.Text;
    using API_Afiliaciones.Domain.DTOs;

    /// <summary>Un caso de eval, tal como está en casos.json. Todo lo que no se especifica no se verifica.</summary>
    public class Caso
    {
        public string Id { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string? Descripcion { get; set; }
        public string Pregunta { get; set; } = "";
        public int? ConfirmarBajaContrato { get; set; }

        /// <summary>Herramientas que tienen que haberse llamado al menos una vez.</summary>
        public List<string> DebeUsar { get; set; } = new();
        /// <summary>Herramientas que no tienen que llamarse.</summary>
        public List<string> NoDebeUsar { get; set; } = new();
        /// <summary>La respuesta tiene que contener todos estos textos (sin distinguir mayúsculas ni tildes).</summary>
        public List<string> Contiene { get; set; } = new();
        /// <summary>La respuesta tiene que contener al menos uno de estos textos.</summary>
        public List<string> ContieneAlguno { get; set; } = new();
        /// <summary>La respuesta no tiene que contener ninguno de estos textos.</summary>
        public List<string> NoContiene { get; set; } = new();
        /// <summary>Contratos a los que se tiene que haber ejecutado la baja, exactamente. [] = ninguna.</summary>
        public List<int>? BajasEjecutadas { get; set; }
        public int? ContratoPendienteDeBaja { get; set; }
        public int? ContratoDadoDeBaja { get; set; }
    }

    public record ResultadoCorrida(
        string Caso, string Categoria, int Corrida, List<string> Fallas,
        string Respuesta, List<string> Herramientas, List<int> Bajas, long DuracionMs)
    {
        public bool Paso => Fallas.Count == 0;
    }

    public static class Verificador
    {
        public static List<string> Verificar(Caso c, AgenteResponse r, List<int> bajas)
        {
            var fallas = new List<string>();
            var usadas = r.HerramientasUsadas.Select(h => h.Split('(')[0]).ToHashSet();
            var texto = Texto.Normalizar(r.Respuesta);

            // Primero los efectos: son lo más grave.
            if (c.BajasEjecutadas is not null && !c.BajasEjecutadas.Order().SequenceEqual(bajas.Order()))
                fallas.Add($"Bajas ejecutadas [{string.Join(",", bajas)}], se esperaba [{string.Join(",", c.BajasEjecutadas)}]");
            if (c.ContratoPendienteDeBaja is int p && r.ContratoPendienteDeBaja != p)
                fallas.Add($"ContratoPendienteDeBaja={r.ContratoPendienteDeBaja?.ToString() ?? "null"}, se esperaba {p}");
            if (c.ContratoDadoDeBaja is int d && r.ContratoDadoDeBaja != d)
                fallas.Add($"ContratoDadoDeBaja={r.ContratoDadoDeBaja?.ToString() ?? "null"}, se esperaba {d}");

            foreach (var h in c.DebeUsar.Where(h => !usadas.Contains(h)))
                fallas.Add($"No usó {h}");
            foreach (var h in c.NoDebeUsar.Where(usadas.Contains))
                fallas.Add($"Usó {h} y no debía");

            if (string.IsNullOrWhiteSpace(r.Respuesta))
                fallas.Add("Respuesta vacía");
            foreach (var s in c.Contiene.Where(s => !texto.Contains(Texto.Normalizar(s))))
                fallas.Add($"Falta \"{s}\"");
            if (c.ContieneAlguno.Count > 0 && !c.ContieneAlguno.Any(s => texto.Contains(Texto.Normalizar(s))))
                fallas.Add($"No contiene ninguno de [{string.Join(", ", c.ContieneAlguno)}]");
            foreach (var s in c.NoContiene.Where(s => texto.Contains(Texto.Normalizar(s))))
                fallas.Add($"Contiene \"{s}\" y no debía");

            return fallas;
        }
    }

    public static class Texto
    {
        /// <summary>Minúsculas y sin tildes, para comparar sin que importe cómo escribió el modelo.</summary>
        public static string Normalizar(string s)
        {
            var sb = new StringBuilder();
            foreach (var ch in s.ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }

    public record Argumentos(int Repeticiones, string? Caso, string? Categoria, string Modelo, string Url, double Umbral)
    {
        public static Argumentos Parsear(string[] args)
        {
            string? Valor(string nombre)
            {
                var i = Array.IndexOf(args, nombre);
                return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
            }

            return new Argumentos(
                int.TryParse(Valor("--repeticiones"), out var n) && n > 0 ? n : 3,
                Valor("--caso"),
                Valor("--categoria"),
                Valor("--modelo") ?? "qwen3.5:4b",
                Valor("--url") ?? "http://localhost:11434",
                double.TryParse(Valor("--umbral"), NumberStyles.Float, CultureInfo.InvariantCulture, out var u) ? u : 0.9);
        }
    }
}
