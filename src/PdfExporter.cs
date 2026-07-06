using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MiAppEscritorio;

public static class PdfExporter
{
    public static string ExportToPdf()
    {
        var sesion = DataManager.SesionActual;
        if (sesion == null) return null;

        Settings.License = LicenseType.Community;
        Directory.CreateDirectory(DataManager.PdfsDir);

        var ruta = Path.Combine(DataManager.PdfsDir, sesion.Nombre + ".pdf");
        for (int i = 1; File.Exists(ruta); i++)
            ruta = Path.Combine(DataManager.PdfsDir, $"{sesion.Nombre}_{i}.pdf");

        var salones = DataManager.Data.Salones;
        var clases = sesion.Clases;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.PageColor("#ffffff");
                page.DefaultTextStyle(x => x.FontSize(10));
                page.Header().Element(ComposeHeader);
                page.Content().Element(x => ComposeContent(x, salones, clases));
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf(ruta);

        return ruta;
    }

    private static void ComposeHeader(IContainer container)
    {
        container.Row(row => row.RelativeItem().Column(col =>
        {
            col.Item().Text("HORARIOS PRE-ICFES D&J SAS").FontSize(20).SemiBold().FontColor("#1976d2");
            col.Item().Text("Sesión: " + DataManager.SesionActual.Nombre).FontSize(14).FontColor("#616161");
            if (DataManager.ModoPreIcfesActivo)
                col.Item().Text("Modo Pre-ICFES Activo (Receso de 09:50 a 10:10)").FontSize(12).FontColor("#f44336");
        }));
    }

    private static void ComposeContent(IContainer container, List<Salon> salones, List<Clase> clases)
    {
        container.PaddingVertical(1, Unit.Centimetre).Column(col =>
        {
            void Grado(string grado, string titulo)
            {
                var lista = salones.Where(s => s.Grado == grado).OrderBy(s => s.Nombre).ToList();
                if (lista.Count == 0) return;
                col.Item().PaddingBottom(5).Text(titulo).FontSize(14).SemiBold().FontColor("#1976d2");
                col.Item().PaddingBottom(20).Element(c => RenderTabla(c, lista, clases, grado));
            }
            Grado("10", "GRADO DÉCIMO (10°)");
            Grado("11", "GRADO ONCE (11°)");
        });
    }

    private static void RenderTabla(IContainer container, List<Salon> salones, List<Clase> clases, string grado)
    {
        var bloques = Engine.ObtenerBloquesPorDefecto(grado);
        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.ConstantColumn(120);
                foreach (var _ in bloques) cols.RelativeColumn();
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text("Salón");
                foreach (var (ini, fin) in bloques)
                    header.Cell().Element(HeaderCell).Text($"{ini:hh\\:mm} - {fin:hh\\:mm}");
            });

            foreach (var salon in salones)
            {
                table.Cell().Element(BodyCell).Text(salon.Nombre ?? "");
                foreach (var (ini, fin) in bloques)
                {
                    var clase = clases.FirstOrDefault(c => c.SalonId == salon.Id && c.HoraInicio == ini && c.HoraFin == fin);
                    if (clase != null)
                    {
                        var profe = DataManager.Data.Profesores.FirstOrDefault(p => p.Id == clase.ProfesorId)?.Nombre ?? "N/A";
                        var mat = DataManager.Data.Materias.FirstOrDefault(m => m.Id == clase.MateriaId)?.Nombre ?? "N/A";
                        table.Cell().Element(BodyCell).Text(mat + "\n" + profe);
                    }
                    else
                        table.Cell().Element(BodyCell).Text("---");
                }
            }
        });

        static IContainer HeaderCell(IContainer c) => CellBase(c, "#1976d2").AlignCenter();
        static IContainer BodyCell(IContainer c) => CellBase(c, "#ffffff").AlignCenter().AlignMiddle();
        static IContainer CellBase(IContainer c, string bg) =>
            c.Border(1).BorderColor("#bdbdbd").Background(bg).PaddingVertical(5).PaddingHorizontal(5);
    }
}
