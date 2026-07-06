using System.Globalization;
using System.Text;

namespace MiAppEscritorio.Ui;

public record FaqItem(string Pregunta, string Respuesta, string[] Claves);

public static class FaqData
{
    public static readonly List<FaqItem> Items = new()
    {
        new("¿Cómo agrego un profesor?",
            "Ve a la pestaña PROFESORES, escribe el nombre, marca una o varias materias que dicta, ajusta su disponibilidad horaria y el máximo de clases por día, y pulsa AGREGAR NUEVO. El profesor queda guardado automáticamente.",
            new[] { "profesor", "agregar", "crear", "nuevo", "docente" }),

        new("¿Cómo funciona el Randomizer (autocompletar)?",
            "El Randomizer llena todos los salones automáticamente: respeta la disponibilidad de cada profesor, su límite de clases diarias, evita choques de horario y nunca repite la misma materia en un salón el mismo día. Además balancea la carga para que ningún profesor quede sobrecargado. Se recomienda tener 8 o más profesores para llenar todos los bloques.",
            new[] { "randomizer", "autocompletar", "automatico", "generar", "horario", "aleatorio" }),

        new("¿Por qué quedan huecos (---) en el horario?",
            "Un hueco significa que no había ningún profesor libre en ese bloque con una materia que el salón no hubiera visto ese día. Soluciones: crea más profesores, amplía su disponibilidad, súbeles el máximo de clases por día o asigna esa clase manualmente en ASIGNAR CLASES.",
            new[] { "hueco", "huecos", "vacio", "---", "falta", "incompleto" }),

        new("¿Qué es el Modo PRE-ICFES?",
            "Cuando está activado (interruptor naranja en la barra lateral), la app bloquea cualquier clase que se cruce con el receso oficial de 09:50 a 10:10. Desactívalo solo si necesitas horarios sin receso.",
            new[] { "modo", "pre-icfes", "preicfes", "receso", "descanso" }),

        new("¿Cómo exporto el horario a PDF y dónde se guarda?",
            "En la pestaña HORARIOS pulsa EXPORTAR A PDF. El archivo se genera con el nombre de la sesión activa y se guarda en la carpeta Archivos\\PDFs, junto al programa. Se abre automáticamente al terminar.",
            new[] { "pdf", "exportar", "imprimir", "guardar", "archivo" }),

        new("¿Cómo creo o cambio de sesión (sábado)?",
            "Cada sesión representa un día de clases. En la barra lateral usa el selector SESIÓN para cambiar entre sesiones, o pulsa + para crear una nueva. Cada sesión tiene su propio horario independiente.",
            new[] { "sesion", "sabado", "dia", "cambiar", "nueva" }),

        new("¿Dónde se guardan mis datos? ¿Cómo hago respaldo?",
            "Todo se guarda junto al programa: preicfes_data_v2.json (salones, materias, sesiones y horarios) y la carpeta Archivos\\Profesores (un archivo por profesor). Para respaldar, copia esos archivos a otra ubicación. Para restaurar, vuelve a colocarlos junto al ejecutable.",
            new[] { "datos", "respaldo", "backup", "copia", "restaurar", "json" }),

        new("¿Cómo asigno una clase manualmente?",
            "Ve a ASIGNAR CLASES, elige salón, profesor, materia y el bloque horario (inicio y fin), y pulsa GUARDAR CLASE MANUAL. La app valida automáticamente choques de horario, materias repetidas y el receso Pre-ICFES.",
            new[] { "asignar", "manual", "clase", "bloque", "guardar" }),

        new("¿Cómo edito o elimino un profesor?",
            "En PROFESORES haz clic sobre un profesor de la lista: sus datos se cargan en el formulario. Modifícalos y pulsa GUARDAR CAMBIOS, o pulsa ELIMINAR SELECCIONADO para borrarlo (sus clases asignadas también se eliminan de todas las sesiones).",
            new[] { "editar", "eliminar", "borrar", "modificar", "cambiar", "profesor" }),

        new("¿La app necesita internet?",
            "No. Funciona 100% sin conexión y no envía ni descarga nada. Todos los datos permanecen en tu equipo.",
            new[] { "internet", "conexion", "online", "red", "privacidad" }),
    };

    private static string Normalizar(string s)
    {
        var formD = s.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in formD)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        return sb.ToString();
    }

    // Búsqueda por coincidencia de palabras clave, insensible a mayúsculas y tildes.
    public static List<FaqItem> Buscar(string consulta)
    {
        if (string.IsNullOrWhiteSpace(consulta)) return Items;
        var q = Normalizar(consulta);
        var palabras = q.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2).ToArray();

        return Items
            .Select(item =>
            {
                int score = 0;
                var texto = Normalizar(item.Pregunta + " " + item.Respuesta);
                foreach (var clave in item.Claves)
                    if (q.Contains(Normalizar(clave))) score += 3;
                foreach (var w in palabras)
                    if (texto.Contains(w)) score += 1;
                return (item, score);
            })
            .Where(x => x.score > 0)
            .OrderByDescending(x => x.score)
            .Select(x => x.item)
            .ToList();
    }
}
