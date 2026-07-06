namespace MiAppEscritorio;

public class Materia
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "";
    public override string ToString() => Nombre;
}

public class Salon
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "";
    public string Grado { get; set; } = "";
    public override string ToString() => Nombre;
}

public class Profesor
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "";
    public List<string> MateriasIds { get; set; } = new();
    public int MaxClasesDia { get; set; } = 4;
    public TimeSpan DisponibleDesde { get; set; } = new(8, 0, 0);
    public TimeSpan DisponibleHasta { get; set; } = new(12, 0, 0);
    public override string ToString() => Nombre;
}

public class Clase
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SalonId { get; set; } = "";
    public string ProfesorId { get; set; } = "";
    public string MateriaId { get; set; } = "";
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string BloqueHorario => $"{HoraInicio:hh\\:mm} - {HoraFin:hh\\:mm}";
}

public class Sesion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "Sábado 1";
    public List<Clase> Clases { get; set; } = new();
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public override string ToString() => Nombre;
}

public class AppData
{
    public List<Materia> Materias { get; set; } = new();
    public List<Salon> Salones { get; set; } = new();
    public List<Profesor> Profesores { get; set; } = new();
    public List<Sesion> Sesiones { get; set; } = new();
    public bool ModoPreIcfes { get; set; } = true;
}
