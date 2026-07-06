using System.Text.Json;

namespace MiAppEscritorio;

public static class DataManager
{
    // Rutas ancladas al directorio del ejecutable: la app funciona igual desde ZIP, acceso directo o doble clic.
    public static string BaseDir => AppContext.BaseDirectory;
    private static string FilePath => Path.Combine(BaseDir, "preicfes_data_v2.json");
    private static string ProfesoresDir => Path.Combine(BaseDir, "Archivos", "Profesores");
    public static string PdfsDir => Path.Combine(BaseDir, "Archivos", "PDFs");

    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public static AppData Data { get; private set; } = new();
    public static Sesion SesionActual { get; set; }

    public static bool ModoPreIcfesActivo
    {
        get => Data.ModoPreIcfes;
        set { Data.ModoPreIcfes = value; SaveData(); }
    }

    public static void LoadData()
    {
        try
        {
            if (File.Exists(FilePath))
                Data = JsonSerializer.Deserialize<AppData>(File.ReadAllText(FilePath)) ?? new AppData();
            else
            {
                InitializeDefaultData();
                SaveData();
            }

            // Los .dat individuales por profesor tienen prioridad (compatibilidad con versión anterior).
            if (Directory.Exists(ProfesoresDir))
            {
                var externos = new List<Profesor>();
                foreach (var f in Directory.GetFiles(ProfesoresDir, "*.dat"))
                {
                    try
                    {
                        var p = JsonSerializer.Deserialize<Profesor>(File.ReadAllText(f));
                        if (p != null) externos.Add(p);
                    }
                    catch { /* archivo corrupto: se ignora sin perder el resto */ }
                }
                if (externos.Count > 0) Data.Profesores = externos;
            }
        }
        catch
        {
            InitializeDefaultData();
        }

        if (Data.Sesiones.Count == 0)
            Data.Sesiones.Add(new Sesion());
        SesionActual = Data.Sesiones[0];

        try
        {
            Directory.CreateDirectory(ProfesoresDir);
            Directory.CreateDirectory(PdfsDir);
        }
        catch { }
    }

    public static void SaveData()
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Data, JsonOpts));

            if (!Directory.Exists(ProfesoresDir)) return;
            foreach (var f in Directory.GetFiles(ProfesoresDir, "*.dat"))
                File.Delete(f);
            foreach (var p in Data.Profesores)
            {
                var safe = string.Join("_", p.Nombre.Split(Path.GetInvalidFileNameChars()));
                var name = $"{safe}_{p.Id[..Math.Min(5, p.Id.Length)]}.dat";
                File.WriteAllText(Path.Combine(ProfesoresDir, name), JsonSerializer.Serialize(p, JsonOpts));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al guardar datos: " + ex.Message, "Pre-ICFES",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void InitializeDefaultData()
    {
        Data = new AppData();
        for (int i = 1; i <= 4; i++) Data.Salones.Add(new Salon { Nombre = $"Exitosos {i}", Grado = "11" });
        for (int i = 5; i <= 8; i++) Data.Salones.Add(new Salon { Nombre = $"Exitosos {i}", Grado = "10" });
        foreach (var n in new[] { "Matemáticas", "Sociales", "Lectura Crítica", "Inglés", "Física", "Ciencias Naturales" })
            Data.Materias.Add(new Materia { Nombre = n });
    }

    public static void AgregarSesion(string nombre)
    {
        var s = new Sesion { Nombre = nombre };
        Data.Sesiones.Add(s);
        SesionActual = s;
        SaveData();
    }
}
