namespace MiAppEscritorio;

public static class Engine
{
    private static readonly TimeSpan RecesoInicio = new(9, 50, 0);
    private static readonly TimeSpan RecesoFin = new(10, 10, 0);

    private static bool Solapan(TimeSpan aIni, TimeSpan aFin, TimeSpan bIni, TimeSpan bFin)
        => aIni < bFin && bIni < aFin;

    public static (bool EsValido, string Mensaje) ValidarAsignacion(Clase nueva)
    {
        if (DataManager.SesionActual == null)
            return (false, "No hay una sesión activa.");

        if (nueva.HoraFin <= nueva.HoraInicio)
            return (false, "La hora de fin debe ser posterior a la hora de inicio.");

        if (DataManager.ModoPreIcfesActivo && Solapan(nueva.HoraInicio, nueva.HoraFin, RecesoInicio, RecesoFin))
            return (false, "En Modo Pre-ICFES no se pueden asignar clases durante el receso (09:50 - 10:10).");

        foreach (var c in DataManager.SesionActual.Clases)
        {
            if (c.Id == nueva.Id) continue;

            if (c.SalonId == nueva.SalonId && c.MateriaId == nueva.MateriaId)
                return (false, "El salón ya tiene asignada esta materia en este día.");

            if (c.ProfesorId == nueva.ProfesorId && Solapan(nueva.HoraInicio, nueva.HoraFin, c.HoraInicio, c.HoraFin))
            {
                var salon = DataManager.Data.Salones.FirstOrDefault(s => s.Id == c.SalonId)?.Nombre ?? "otro salón";
                return (false, $"El profesor ya está asignado en el salón {salon} en ese bloque horario.");
            }

            if (c.SalonId == nueva.SalonId && Solapan(nueva.HoraInicio, nueva.HoraFin, c.HoraInicio, c.HoraFin))
                return (false, "El salón ya tiene una clase asignada en este horario.");
        }
        return (true, "Válido");
    }

    // Autocompleta el horario balanceando carga: prefiere siempre al profesor con menos clases asignadas.
    public static int Randomizer()
    {
        var sesion = DataManager.SesionActual;
        if (sesion == null) return 0;

        sesion.Clases.Clear();
        var rnd = new Random();
        var salones = DataManager.Data.Salones.OrderBy(_ => rnd.Next()).ToList();
        var materias = DataManager.Data.Materias;
        var profes = DataManager.Data.Profesores;
        if (salones.Count == 0 || materias.Count == 0 || profes.Count == 0) return 0;

        int asignadas = 0;
        foreach (var salon in salones)
        {
            foreach (var (inicio, fin) in ObtenerBloquesPorDefecto(salon.Grado))
            {
                var candidatos = new List<(Profesor P, Materia M)>();
                foreach (var p in profes)
                {
                    if (p.DisponibleDesde > inicio || p.DisponibleHasta < fin) continue;
                    if (sesion.Clases.Count(c => c.ProfesorId == p.Id) >= p.MaxClasesDia) continue;

                    foreach (var matId in p.MateriasIds)
                    {
                        var mat = materias.FirstOrDefault(m => m.Id == matId);
                        if (mat == null) continue;
                        var prueba = new Clase
                        {
                            SalonId = salon.Id, MateriaId = mat.Id, ProfesorId = p.Id,
                            HoraInicio = inicio, HoraFin = fin
                        };
                        if (ValidarAsignacion(prueba).EsValido)
                            candidatos.Add((p, mat));
                    }
                }
                if (candidatos.Count == 0) continue;

                var minCarga = candidatos.Min(c => sesion.Clases.Count(x => x.ProfesorId == c.P.Id));
                var mejores = candidatos.Where(c => sesion.Clases.Count(x => x.ProfesorId == c.P.Id) == minCarga).ToList();
                var (profe, materia) = mejores[rnd.Next(mejores.Count)];

                sesion.Clases.Add(new Clase
                {
                    SalonId = salon.Id, MateriaId = materia.Id, ProfesorId = profe.Id,
                    HoraInicio = inicio, HoraFin = fin
                });
                asignadas++;
            }
        }
        DataManager.SaveData();
        return asignadas;
    }

    public static List<(TimeSpan Inicio, TimeSpan Fin)> ObtenerBloquesPorDefecto(string grado)
    {
        var bloques = new List<(TimeSpan, TimeSpan)> { (new TimeSpan(8, 0, 0), RecesoInicio) };
        bloques.Add(grado == "11"
            ? (RecesoFin, new TimeSpan(12, 0, 0))
            : (RecesoFin, new TimeSpan(11, 5, 0)));
        return bloques;
    }
}
