using System.Diagnostics;

namespace MiAppEscritorio.Ui;

public class MainForm : Form
{
    // Navegación
    private NavButton _navHorarios, _navAsignar, _navProfesores, _navAyuda;
    private Panel _pnlHorarios, _pnlAsignar, _pnlProfesores, _pnlAyuda;
    private Panel _content;

    // Sesión / modo
    private ComboBox _cbSesiones;
    private CheckBox _chkModo;

    // Asignar clases
    private ComboBox _cbSalones, _cbProfesores, _cbMaterias;
    private DateTimePicker _dtInicio, _dtFin;

    // Profesores
    private TextBox _txtProfesor;
    private CheckedListBox _clbMaterias;
    private DateTimePicker _dtDesde, _dtHasta;
    private NumericUpDown _nudMax;
    private ListBox _listProfesores;
    private NeonButton _btnAgregar, _btnActualizar, _btnEliminar;
    private Profesor _profesorSel;

    // Ayuda
    private TextBox _txtBusqueda;
    private FlowLayoutPanel _faqFlow;

    public MainForm()
    {
        DataManager.LoadData();

        Text = "Pre-ICFES System · D&J SAS";
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        MinimumSize = new Size(1000, 660);
        Size = new Size(1220, 780);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Theme.F(10.5f);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        BuildSidebar();
        BuildContent();
        Theme.DoubleBuffer(this);
        RefrescarCombos();
        MostrarPagina(_pnlHorarios, _navHorarios);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
        => Theme.PaintAppBackground(e.Graphics, ClientRectangle);

    // ---------- SIDEBAR ----------
    private void BuildSidebar()
    {
        var side = new GlassCard { Dock = DockStyle.Left, Width = 250, Padding = new Padding(14, 20, 14, 20) };

        var logoImg = new PictureBox
        {
            Image = Theme.Logo(),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(76, 76),
            BackColor = Color.Transparent,
            Margin = new Padding(10, 0, 0, 8)
        };
        var logo = Theme.Lbl("PRE-ICFES", Theme.Cyan, 17f, FontStyle.Bold);
        var logoSub = Theme.Lbl("SYSTEM  ·  D&J SAS", Theme.TextDim, 8.5f);

        _navHorarios = new NavButton { Text = "◧  HORARIOS" };
        _navAsignar = new NavButton { Text = "✎  ASIGNAR CLASES", Accent = Theme.Violet };
        _navProfesores = new NavButton { Text = "☰  PROFESORES", Accent = Theme.Magenta };
        _navAyuda = new NavButton { Text = "?  AYUDA / FAQ", Accent = Theme.Green };

        _navHorarios.Click += (_, _) => MostrarPagina(_pnlHorarios, _navHorarios);
        _navAsignar.Click += (_, _) => MostrarPagina(_pnlAsignar, _navAsignar);
        _navProfesores.Click += (_, _) => MostrarPagina(_pnlProfesores, _navProfesores);
        _navAyuda.Click += (_, _) => MostrarPagina(_pnlAyuda, _navAyuda);

        var lblSesion = Theme.Lbl("SESIÓN ACTIVA", Theme.Cyan, 8.5f, FontStyle.Bold);
        _cbSesiones = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        Theme.Style(_cbSesiones);
        _cbSesiones.SelectedIndexChanged += (_, _) =>
        {
            if (_cbSesiones.SelectedItem is Sesion s)
                DataManager.SesionActual = s;
        };

        var btnNueva = new NeonButton { Text = "+", Width = 42, Height = 32, Radius = 9 };
        btnNueva.Click += (_, _) =>
        {
            var nombre = InputDialog.Pedir(this, "Nueva Sesión", "Nombre de la nueva sesión:",
                $"Sábado {DataManager.Data.Sesiones.Count + 1}");
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                DataManager.AgregarSesion(nombre.Trim());
                RefrescarCombos();
            }
        };

        _chkModo = new CheckBox
        {
            Text = "MODO PRE-ICFES",
            Checked = DataManager.ModoPreIcfesActivo,
            ForeColor = Theme.Orange,
            Font = Theme.FSemi(9.5f),
            AutoSize = true,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
        _chkModo.CheckedChanged += (_, _) => DataManager.ModoPreIcfesActivo = _chkModo.Checked;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 12
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // logo imagen
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // logo
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // logo sub
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));       // spacer
        for (int i = 0; i < 4; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // nav
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));       // spacer flexible
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // sesión label
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // sesión combo + btn
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));           // modo

        var sesionRow = new FlowLayoutPanel { AutoSize = true, BackColor = Color.Transparent, Margin = new Padding(6, 4, 0, 12), WrapContents = false };
        sesionRow.Controls.Add(_cbSesiones);
        btnNueva.Margin = new Padding(6, 0, 0, 0);
        sesionRow.Controls.Add(btnNueva);

        logo.Margin = new Padding(10, 0, 0, 0);
        logoSub.Margin = new Padding(12, 0, 0, 0);
        lblSesion.Margin = new Padding(10, 0, 0, 6);
        _chkModo.Margin = new Padding(10, 4, 0, 0);
        foreach (var nav in new[] { _navHorarios, _navAsignar, _navProfesores, _navAyuda })
            nav.Dock = DockStyle.Fill;

        layout.Controls.Add(logoImg);
        layout.Controls.Add(logo);
        layout.Controls.Add(logoSub);
        layout.Controls.Add(new Panel { Height = 1, BackColor = Color.Transparent });
        layout.Controls.Add(_navHorarios);
        layout.Controls.Add(_navAsignar);
        layout.Controls.Add(_navProfesores);
        layout.Controls.Add(_navAyuda);
        layout.Controls.Add(new Panel { BackColor = Color.Transparent });
        layout.Controls.Add(lblSesion);
        layout.Controls.Add(sesionRow);
        layout.Controls.Add(_chkModo);

        side.Controls.Add(layout);
        Controls.Add(side);

        var margin = new Panel { Dock = DockStyle.Left, Width = 16, BackColor = Color.Transparent };
        Controls.Add(margin);
        margin.BringToFront();
    }

    // ---------- CONTENIDO ----------
    private void BuildContent()
    {
        _content = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(8, 20, 24, 20) };
        Controls.Add(_content);
        _content.BringToFront();

        _pnlHorarios = BuildHorariosPage();
        _pnlAsignar = BuildAsignarPage();
        _pnlProfesores = BuildProfesoresPage();
        _pnlAyuda = BuildAyudaPage();

        foreach (var p in new[] { _pnlHorarios, _pnlAsignar, _pnlProfesores, _pnlAyuda })
        {
            p.Dock = DockStyle.Fill;
            p.Visible = false;
            _content.Controls.Add(p);
        }
    }

    private void MostrarPagina(Panel pagina, Button nav)
    {
        foreach (var p in new[] { _pnlHorarios, _pnlAsignar, _pnlProfesores, _pnlAyuda })
            p.Visible = p == pagina;
        foreach (var n in new[] { _navHorarios, _navAsignar, _navProfesores, _navAyuda })
        {
            bool active = n == nav;
            var accent = (n is NavButton nb) ? nb.Accent : Theme.Cyan;
            n.BackColor = active ? Color.FromArgb(34, accent) : Color.Transparent;
            n.ForeColor = active ? accent : Theme.TextDim;
        }
    }

    // ---------- PÁGINA: HORARIOS ----------
    private Panel BuildHorariosPage()
    {
        var page = new Panel { BackColor = Color.Transparent };
        var card = new GlassCard { Padding = new Padding(36) };
        CentrarCard(page, card, 560, 520);

        var titulo = Theme.Lbl("Horarios", Theme.Text, 20f, FontStyle.Bold);
        var info = Theme.Lbl(
            "El Randomizer llena todos los salones automáticamente.\n" +
            "• Respeta disponibilidad y límite diario de cada profesor.\n" +
            "• No repite materia en el mismo salón el mismo día.\n" +
            "• Balancea la carga entre profesores.\n" +
            "Ideal: 8 o más profesores registrados.", Theme.TextDim, 10f);
        info.MaximumSize = new Size(480, 0);

        var btnRandom = new NeonButton { Text = "⚡  AUTOCOMPLETAR HORARIO (RANDOMIZER)", Width = 480, Height = 56 };
        var btnPreview = new NeonButton { Text = "◈  PREVISUALIZAR HORARIO", Width = 480, Height = 56, Accent = Theme.Violet };
        var btnPdf = new NeonButton { Text = "⬇  EXPORTAR A PDF", Width = 480, Height = 56, Accent = Theme.Green };

        btnRandom.Click += (_, _) =>
        {
            try
            {
                int n = Engine.Randomizer();
                var extra = DataManager.Data.Profesores.Count < 8
                    ? "\n\nNOTA: Tienes pocos profesores registrados. Con 8 o más se llenan todos los salones simultáneamente."
                    : "\n\nSi quedaron huecos, no había profesores libres con materias nuevas para ese salón.";
                MessageBox.Show(this, $"Se asignaron {n} bloques de clase.{extra}", "Randomizer",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error en Randomizer: " + ex.Message, "Pre-ICFES",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        btnPreview.Click += (_, _) => { using var f = new PreviewForm(); f.ShowDialog(this); };
        btnPdf.Click += (_, _) =>
        {
            try
            {
                var ruta = PdfExporter.ExportToPdf();
                if (ruta == null) return;
                MessageBox.Show(this, "PDF generado exitosamente en:\n" + ruta, "Exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo { FileName = ruta, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al exportar PDF: " + ex.Message, "Pre-ICFES",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Color.Transparent, WrapContents = false };
        titulo.Margin = new Padding(0, 0, 0, 12);
        info.Margin = new Padding(2, 0, 0, 26);
        btnRandom.Margin = new Padding(0, 0, 0, 16);
        btnPreview.Margin = new Padding(0, 0, 0, 16);
        flow.Controls.AddRange(new Control[] { titulo, info, btnRandom, btnPreview, btnPdf });
        card.Controls.Add(flow);
        return page;
    }

    // ---------- PÁGINA: ASIGNAR ----------
    private Panel BuildAsignarPage()
    {
        var page = new Panel { BackColor = Color.Transparent };
        var card = new GlassCard { Padding = new Padding(36) };
        CentrarCard(page, card, 520, 560);

        _cbSalones = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 440 };
        _cbProfesores = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 440 };
        _cbMaterias = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 440 };
        _dtInicio = new DateTimePicker { Width = 130, Value = DateTime.Today.AddHours(8) };
        _dtFin = new DateTimePicker { Width = 130, Value = DateTime.Today.AddHours(9).AddMinutes(50) };
        foreach (var c in new Control[] { _cbSalones, _cbProfesores, _cbMaterias, _dtInicio, _dtFin })
            Theme.Style(c);

        var horaRow = new FlowLayoutPanel { AutoSize = true, BackColor = Color.Transparent, WrapContents = false };
        horaRow.Controls.Add(_dtInicio);
        var sep = Theme.Lbl("—", Theme.TextDim, 11f);
        sep.Margin = new Padding(10, 6, 10, 0);
        horaRow.Controls.Add(sep);
        horaRow.Controls.Add(_dtFin);

        var btnGuardar = new NeonButton { Text = "✓  GUARDAR CLASE MANUAL", Width = 440, Height = 52, Accent = Theme.Violet };
        btnGuardar.Click += (_, _) =>
        {
            if (_cbSalones.SelectedItem is not Salon salon ||
                _cbProfesores.SelectedItem is not Profesor profe ||
                _cbMaterias.SelectedItem is not Materia materia)
            {
                MessageBox.Show(this, "Selecciona salón, profesor y materia.", "Pre-ICFES",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var clase = new Clase
            {
                SalonId = salon.Id,
                ProfesorId = profe.Id,
                MateriaId = materia.Id,
                HoraInicio = _dtInicio.Value.TimeOfDay,
                HoraFin = _dtFin.Value.TimeOfDay
            };
            var (ok, msg) = Engine.ValidarAsignacion(clase);
            if (!ok)
            {
                MessageBox.Show(this, msg, "CONFLICTO DETECTADO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DataManager.SesionActual.Clases.Add(clase);
            DataManager.SaveData();
            MessageBox.Show(this, "Clase asignada exitosamente.", "Pre-ICFES",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Color.Transparent, WrapContents = false };
        var titulo = Theme.Lbl("Asignar clase manual", Theme.Text, 20f, FontStyle.Bold);
        titulo.Margin = new Padding(0, 0, 0, 20);
        flow.Controls.Add(titulo);
        void AddField(string label, Control c)
        {
            var l = Theme.Lbl(label, Theme.TextDim, 9f, FontStyle.Bold);
            l.Margin = new Padding(2, 8, 0, 4);
            flow.Controls.Add(l);
            flow.Controls.Add(c);
        }
        AddField("SALÓN", _cbSalones);
        AddField("PROFESOR", _cbProfesores);
        AddField("MATERIA", _cbMaterias);
        AddField("HORARIO (INICIO — FIN)", horaRow);
        btnGuardar.Margin = new Padding(0, 24, 0, 0);
        flow.Controls.Add(btnGuardar);
        card.Controls.Add(flow);
        return page;
    }

    // ---------- PÁGINA: PROFESORES ----------
    private Panel BuildProfesoresPage()
    {
        var page = new Panel { BackColor = Color.Transparent };
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Formulario
        var cardForm = new GlassCard { Dock = DockStyle.Fill, Padding = new Padding(26), Margin = new Padding(0, 0, 10, 0) };
        _txtProfesor = new TextBox();
        _clbMaterias = new CheckedListBox { Height = 128 };
        _dtDesde = new DateTimePicker { Width = 120, Value = DateTime.Today.AddHours(8) };
        _dtHasta = new DateTimePicker { Width = 120, Value = DateTime.Today.AddHours(12) };
        _nudMax = new NumericUpDown { Minimum = 1, Maximum = 12, Value = 4, Width = 70 };
        foreach (var c in new Control[] { _txtProfesor, _clbMaterias, _dtDesde, _dtHasta, _nudMax })
            Theme.Style(c);

        _btnAgregar = new NeonButton { Text = "＋  AGREGAR NUEVO", Height = 48, Accent = Theme.Magenta };
        _btnActualizar = new NeonButton { Text = "✓  GUARDAR CAMBIOS", Height = 48, Enabled = false };
        _btnEliminar = new NeonButton { Text = "✕  ELIMINAR SELECCIONADO", Height = 48, Accent = Theme.Red, Enabled = false };

        _btnAgregar.Click += (_, _) => GuardarProfesor(nuevo: true);
        _btnActualizar.Click += (_, _) => GuardarProfesor(nuevo: false);
        _btnEliminar.Click += (_, _) =>
        {
            if (_profesorSel == null) return;
            if (MessageBox.Show(this, $"¿Eliminar al profesor {_profesorSel.Nombre}?\nSus clases se quitarán de todas las sesiones.",
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
                return;
            foreach (var s in DataManager.Data.Sesiones)
                s.Clases.RemoveAll(c => c.ProfesorId == _profesorSel.Id);
            DataManager.Data.Profesores.Remove(_profesorSel);
            DataManager.SaveData();
            LimpiarFormularioProfesor();
            RefrescarCombos();
        };

        var formFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Color.Transparent, WrapContents = false, AutoScroll = true };
        var tituloF = Theme.Lbl("Profesores", Theme.Text, 20f, FontStyle.Bold);
        tituloF.Margin = new Padding(0, 0, 0, 14);
        formFlow.Controls.Add(tituloF);
        void AddF(string label, Control c)
        {
            var l = Theme.Lbl(label, Theme.TextDim, 9f, FontStyle.Bold);
            l.Margin = new Padding(2, 8, 0, 4);
            formFlow.Controls.Add(l);
            formFlow.Controls.Add(c);
        }
        AddF("NOMBRE", _txtProfesor);
        AddF("MATERIAS QUE DICTA (marca una o varias)", _clbMaterias);

        var dispRow = new FlowLayoutPanel { AutoSize = true, BackColor = Color.Transparent, WrapContents = false };
        dispRow.Controls.Add(_dtDesde);
        var sep2 = Theme.Lbl("—", Theme.TextDim, 11f);
        sep2.Margin = new Padding(8, 6, 8, 0);
        dispRow.Controls.Add(sep2);
        dispRow.Controls.Add(_dtHasta);
        var lblMax = Theme.Lbl("MÁX. CLASES/DÍA:", Theme.TextDim, 9f, FontStyle.Bold);
        lblMax.Margin = new Padding(20, 7, 6, 0);
        dispRow.Controls.Add(lblMax);
        dispRow.Controls.Add(_nudMax);
        AddF("DISPONIBILIDAD", dispRow);

        _btnAgregar.Margin = new Padding(0, 18, 0, 8);
        _btnActualizar.Margin = new Padding(0, 0, 0, 8);
        formFlow.Controls.AddRange(new Control[] { _btnAgregar, _btnActualizar, _btnEliminar });
        cardForm.Controls.Add(formFlow);

        // Ancho de campos responsivo al tamaño de la tarjeta
        cardForm.Resize += (_, _) =>
        {
            int w = Math.Max(260, cardForm.ClientSize.Width - 60);
            foreach (var c in new Control[] { _txtProfesor, _clbMaterias, _btnAgregar, _btnActualizar, _btnEliminar })
                c.Width = w;
        };

        // Lista
        var cardList = new GlassCard { Dock = DockStyle.Fill, Padding = new Padding(26), Margin = new Padding(10, 0, 0, 0) };
        var tituloL = Theme.Lbl("LISTA DE PROFESORES  (clic para editar)", Theme.Magenta, 10f, FontStyle.Bold);
        tituloL.Dock = DockStyle.Top;
        _listProfesores = new ListBox { Dock = DockStyle.Fill, ItemHeight = 26, IntegralHeight = false };
        Theme.Style(_listProfesores);
        _listProfesores.SelectedIndexChanged += (_, _) =>
        {
            if (_listProfesores.SelectedItem is not Profesor p) return;
            _profesorSel = p;
            _txtProfesor.Text = p.Nombre;
            for (int i = 0; i < _clbMaterias.Items.Count; i++)
                _clbMaterias.SetItemChecked(i, _clbMaterias.Items[i] is Materia m && p.MateriasIds.Contains(m.Id));
            _dtDesde.Value = DateTime.Today.Add(p.DisponibleDesde);
            _dtHasta.Value = DateTime.Today.Add(p.DisponibleHasta);
            _nudMax.Value = Math.Clamp(p.MaxClasesDia, (int)_nudMax.Minimum, (int)_nudMax.Maximum);
            _btnAgregar.Enabled = false;
            _btnActualizar.Enabled = true;
            _btnEliminar.Enabled = true;
        };
        var listWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 12, 0, 0) };
        listWrap.Controls.Add(_listProfesores);
        cardList.Controls.Add(listWrap);
        cardList.Controls.Add(tituloL);

        grid.Controls.Add(cardForm, 0, 0);
        grid.Controls.Add(cardList, 1, 0);
        page.Controls.Add(grid);
        return page;
    }

    private void GuardarProfesor(bool nuevo)
    {
        var nombre = _txtProfesor.Text.Trim();
        var materias = _clbMaterias.CheckedItems.OfType<Materia>().Select(m => m.Id).ToList();
        if (nombre.Length == 0 || materias.Count == 0)
        {
            MessageBox.Show(this, "Escribe el nombre y marca al menos una materia.", "Pre-ICFES",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_dtHasta.Value.TimeOfDay <= _dtDesde.Value.TimeOfDay)
        {
            MessageBox.Show(this, "La disponibilidad final debe ser posterior a la inicial.", "Pre-ICFES",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var p = nuevo ? new Profesor() : _profesorSel;
        if (p == null) return;
        p.Nombre = nombre;
        p.MateriasIds = materias;
        p.DisponibleDesde = _dtDesde.Value.TimeOfDay;
        p.DisponibleHasta = _dtHasta.Value.TimeOfDay;
        p.MaxClasesDia = (int)_nudMax.Value;
        if (nuevo) DataManager.Data.Profesores.Add(p);
        DataManager.SaveData();
        LimpiarFormularioProfesor();
        RefrescarCombos();
    }

    private void LimpiarFormularioProfesor()
    {
        _txtProfesor.Clear();
        for (int i = 0; i < _clbMaterias.Items.Count; i++) _clbMaterias.SetItemChecked(i, false);
        _dtDesde.Value = DateTime.Today.AddHours(8);
        _dtHasta.Value = DateTime.Today.AddHours(12);
        _nudMax.Value = 4;
        _profesorSel = null;
        _btnAgregar.Enabled = true;
        _btnActualizar.Enabled = false;
        _btnEliminar.Enabled = false;
        _listProfesores.ClearSelected();
    }

    // ---------- PÁGINA: AYUDA / FAQ ----------
    private Panel BuildAyudaPage()
    {
        var page = new Panel { BackColor = Color.Transparent };
        var card = new GlassCard { Dock = DockStyle.Fill, Padding = new Padding(30) };

        var titulo = Theme.Lbl("Centro de Ayuda", Theme.Text, 20f, FontStyle.Bold);
        titulo.Dock = DockStyle.Top;
        var subt = Theme.Lbl("Escribe tu pregunta o haz clic en una para ver la respuesta.", Theme.TextDim, 10f);
        subt.Dock = DockStyle.Top;

        _txtBusqueda = new TextBox { Dock = DockStyle.Top, PlaceholderText = "  Ej: ¿por qué quedan huecos en el horario?" };
        Theme.Style(_txtBusqueda);
        _txtBusqueda.Font = Theme.F(12f);
        _txtBusqueda.TextChanged += (_, _) => RenderFaq(FaqData.Buscar(_txtBusqueda.Text));

        _faqFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 14, 0, 0)
        };
        _faqFlow.Resize += (_, _) =>
        {
            foreach (Control c in _faqFlow.Controls)
                c.Width = Math.Max(300, _faqFlow.ClientSize.Width - 26);
        };

        var searchWrap = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent, Padding = new Padding(0, 14, 0, 0) };
        searchWrap.Controls.Add(_txtBusqueda);

        card.Controls.Add(_faqFlow);
        card.Controls.Add(searchWrap);
        card.Controls.Add(subt);
        card.Controls.Add(titulo);
        page.Controls.Add(card);

        RenderFaq(FaqData.Items);
        return page;
    }

    private void RenderFaq(List<FaqItem> items)
    {
        _faqFlow.SuspendLayout();
        // Clear() solo desengancha los controles: hay que liberarlos para no fugar
        // handles ni acumular tarjetas vivas al filtrar repetidamente.
        var viejos = _faqFlow.Controls.Cast<Control>().ToArray();
        _faqFlow.Controls.Clear();
        foreach (var v in viejos) v.Dispose();
        int w = Math.Max(300, _faqFlow.ClientSize.Width - 26);

        if (items.Count == 0)
        {
            var vacio = Theme.Lbl(
                "No encontré una respuesta para eso. 🛈\n" +
                "Prueba con palabras como: profesor, randomizer, PDF, sesión, huecos, respaldo, receso.",
                Theme.Orange, 11f);
            vacio.Margin = new Padding(6, 10, 0, 0);
            _faqFlow.Controls.Add(vacio);
        }

        foreach (var item in items)
        {
            var itemCard = new GlassCard { Width = w, Height = 54, Radius = 12, Margin = new Padding(2, 4, 2, 4) };
            var q = new Label
            {
                Text = "▸  " + item.Pregunta,
                Dock = DockStyle.Top,
                Height = 54,
                ForeColor = Theme.Cyan,
                Font = Theme.FSemi(11f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 12, 0),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            var a = new Label
            {
                Text = item.Respuesta,
                Dock = DockStyle.Fill,
                ForeColor = Theme.Text,
                Font = Theme.F(10.5f),
                Padding = new Padding(18, 2, 16, 10),
                BackColor = Color.Transparent,
                Visible = false
            };
            bool abierto = false;
            q.Click += (_, _) =>
            {
                abierto = !abierto;
                a.Visible = abierto;
                q.Text = (abierto ? "▾  " : "▸  ") + item.Pregunta;
                using var g = a.CreateGraphics();
                var size = g.MeasureString(item.Respuesta, a.Font, itemCard.Width - 40);
                itemCard.Height = abierto ? 54 + (int)size.Height + 24 : 54;
            };
            itemCard.Controls.Add(a);
            itemCard.Controls.Add(q);
            _faqFlow.Controls.Add(itemCard);
        }
        _faqFlow.ResumeLayout();
    }

    // ---------- HELPERS ----------
    // Centra una tarjeta en su página y la mantiene centrada al redimensionar.
    private static void CentrarCard(Panel page, GlassCard card, int width, int height)
    {
        card.Size = new Size(width, height);
        void Recolocar()
        {
            card.Left = Math.Max(0, (page.ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(0, (page.ClientSize.Height - card.Height) / 2);
        }
        page.Resize += (_, _) => Recolocar();
        page.Controls.Add(card);
        Recolocar();
    }

    private void RefrescarCombos()
    {
        void Bind(ComboBox cb, object source)
        {
            cb.DataSource = null;
            cb.DataSource = source;
        }
        Bind(_cbSesiones, DataManager.Data.Sesiones.ToList());
        if (DataManager.SesionActual != null)
            _cbSesiones.SelectedItem = DataManager.Data.Sesiones.FirstOrDefault(s => s.Id == DataManager.SesionActual.Id);
        Bind(_cbSalones, DataManager.Data.Salones.ToList());
        Bind(_cbProfesores, DataManager.Data.Profesores.ToList());
        Bind(_cbMaterias, DataManager.Data.Materias.ToList());

        _clbMaterias.Items.Clear();
        foreach (var m in DataManager.Data.Materias) _clbMaterias.Items.Add(m);

        _listProfesores.Items.Clear();
        foreach (var p in DataManager.Data.Profesores) _listProfesores.Items.Add(p);
    }
}
