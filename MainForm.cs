using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UnstructuredManager
{
    public partial class MainForm : Form
    {
        // ── Estado ───────────────────────────────────────────────────
        private enum ModoActivo { Ninguno, SRT, RTF }

        private ModoActivo _modo = ModoActivo.Ninguno;
        private string? _rutaActual = null;
        private bool _modificado = false;
        private bool _esNuevo = false;
        private bool _actualizando = false;

        // SRT
        private List<SrtEntry> _entradas = new();
        private int _indiceSeleccionado = -1;

        public MainForm()
        {
            InitializeComponent();
            AplicarEstilosGrid();
            CargarFuentesRTF();
            ActualizarUI();
        }

        private void AplicarEstilosGrid()
        {
            gridSrt.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(110, 60, 10);
            gridSrt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridSrt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridSrt.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 240);
            gridSrt.DefaultCellStyle.Font = new Font("Consolas", 9f);
        }

        private void CargarFuentesRTF()
        {
            _actualizando = true;
            cboRtfFuenteTS.Items.Clear();
            foreach (FontFamily ff in FontFamily.Families)
                cboRtfFuenteTS.Items.Add(ff.Name);
            cboRtfFuenteTS.Text = "Calibri";
            cboRtfTamanoTS.Text = "12";
            _actualizando = false;
        }

        // ════════════════════════════════════════════════════════════
        //  HANDLERS DESIGNER
        // ════════════════════════════════════════════════════════════

        private void tsmiNuevoSRT_Click(object sender, EventArgs e) => NuevoSRT();
        private void tsmiNuevoRTF_Click(object sender, EventArgs e) => NuevoRTF();
        private void tsmiAbrir_Click(object sender, EventArgs e) => AbrirArchivo();
        private void tsmiGuardar_Click(object sender, EventArgs e) => GuardarArchivo();
        private void tsmiGuardarComo_Click(object sender, EventArgs e) => GuardarComo();
        private void tsmiEliminar_Click(object sender, EventArgs e) => EliminarArchivo();
        private void tsmiSalir_Click(object sender, EventArgs e) => Application.Exit();
        private void tsmiBuscar_Click(object sender, EventArgs e) => AbrirBuscar();
        private void tsmiReemplazar_Click(object sender, EventArgs e) => AbrirReemplazar();
        private void tsmiValidarSRT_Click(object sender, EventArgs e) => ValidarSRT();
        private void tsmiDesplazarSRT_Click(object sender, EventArgs e) => DesplazarTiemposSRT();
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) => ConfirmarSalida(e);

        // SRT grid + editor
        private void gridSrt_SelectionChanged(object sender, EventArgs e) => CargarEditorSRT();
        private void gridSrt_CellDoubleClick(object sender, DataGridViewCellEventArgs e) => txtSrtTexto.Focus();
        private void btnSrtAgregar_Click(object sender, EventArgs e) => AgregarEntradaSRT();
        private void btnSrtEliminar_Click(object sender, EventArgs e) => EliminarEntradaSRT();
        private void btnSrtSubir_Click(object sender, EventArgs e) => MoverEntradaSRT(-1);
        private void btnSrtBajar_Click(object sender, EventArgs e) => MoverEntradaSRT(+1);
        private void btnSrtAplicar_Click(object sender, EventArgs e) => AplicarEdicionSRT();
        private void txtSrtTiempo_TextChanged(object sender, EventArgs e) => ActualizarDuracionLabel();

        // RTF editor
        private void rtfEditor_TextChanged(object sender, EventArgs e) => RTFTextChanged();
        private void rtfEditor_SelectionChanged(object sender, EventArgs e) => SincronizarBarraRTF();
        private void rtfEditor_KeyDown(object sender, KeyEventArgs e) => RTFKeyDown(e);
        private void btnRtfBold_Click(object sender, EventArgs e) => AplicarFormatoRTF(FormatoRTF.Bold);
        private void btnRtfItalic_Click(object sender, EventArgs e) => AplicarFormatoRTF(FormatoRTF.Italic);
        private void btnRtfUnder_Click(object sender, EventArgs e) => AplicarFormatoRTF(FormatoRTF.Underline);
        private void btnRtfIzq_Click(object sender, EventArgs e) => AplicarAlineacion(HorizontalAlignment.Left);
        private void btnRtfCentro_Click(object sender, EventArgs e) => AplicarAlineacion(HorizontalAlignment.Center);
        private void btnRtfDer_Click(object sender, EventArgs e) => AplicarAlineacion(HorizontalAlignment.Right);
        private void btnRtfJust_Click(object sender, EventArgs e) => AplicarJustificado();
        private void btnRtfColor_Click(object sender, EventArgs e) => AplicarColorTexto();
        private void btnRtfFondo_Click(object sender, EventArgs e) => AplicarColorFondo();

        private void cboRtfFuente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_actualizando || rtfEditor.SelectionLength == 0 && rtfEditor.Text.Length == 0) return;
            if (cboRtfFuenteTS.SelectedItem is string fuente)
                rtfEditor.SelectionFont = new Font(fuente,
                    rtfEditor.SelectionFont?.Size ?? 12f,
                    rtfEditor.SelectionFont?.Style ?? FontStyle.Regular);
            MarcarModificado();
        }

        private void cboRtfTamano_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_actualizando) return;
            if (float.TryParse(cboRtfTamanoTS.Text, out float pt))
            {
                string familia = rtfEditor.SelectionFont?.FontFamily.Name ?? "Calibri";
                FontStyle estilo = rtfEditor.SelectionFont?.Style ?? FontStyle.Regular;
                rtfEditor.SelectionFont = new Font(familia, pt, estilo);
                MarcarModificado();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  OPERACIONES DE ARCHIVO
        // ════════════════════════════════════════════════════════════

        private void NuevoSRT()
        {
            if (!ConfirmarDescartarCambios()) return;
            using var dlg = new SaveFileDialog { Title = "Nuevo archivo SRT", Filter = "Subtítulos SRT (*.srt)|*.srt", FileName = "nuevo.srt" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _modo = ModoActivo.SRT;
            _rutaActual = dlg.FileName;
            _esNuevo = true;
            _modificado = false;
            _entradas = new List<SrtEntry>();

            // Una entrada de ejemplo para empezar
            _entradas.Add(new SrtEntry { Numero = 1, TiempoIni = "00:00:01,000", TiempoFin = "00:00:04,000", Texto = "Primer subtítulo" });

            MostrarPanelSRT();
            CargarGridSRT();
            ActualizarUI();
            MostrarEstado($"Nuevo SRT: {Path.GetFileName(_rutaActual)}");
        }

        private void NuevoRTF()
        {
            if (!ConfirmarDescartarCambios()) return;
            using var dlg = new SaveFileDialog { Title = "Nuevo archivo RTF", Filter = "Texto enriquecido RTF (*.rtf)|*.rtf", FileName = "nuevo.rtf" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _modo = ModoActivo.RTF;
            _rutaActual = dlg.FileName;
            _esNuevo = true;
            _modificado = false;

            MostrarPanelRTF();
            _actualizando = true;
            rtfEditor.Clear();
            rtfEditor.Font = new Font("Calibri", 12f);
            _actualizando = false;
            ActualizarUI();
            MostrarEstado($"Nuevo RTF: {Path.GetFileName(_rutaActual)}");
        }

        private void AbrirArchivo()
        {
            if (!ConfirmarDescartarCambios()) return;
            using var dlg = new OpenFileDialog
            {
                Title = "Abrir archivo",
                Filter = "Archivos soportados (*.srt;*.rtf)|*.srt;*.rtf|Subtítulos SRT (*.srt)|*.srt|Texto enriquecido RTF (*.rtf)|*.rtf"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string ext = Path.GetExtension(dlg.FileName).ToLowerInvariant();
            try
            {
                if (ext == ".srt") AbrirSRT(dlg.FileName);
                else if (ext == ".rtf") AbrirRTF(dlg.FileName);
                else MessageBox.Show("Formato no soportado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirSRT(string ruta)
        {
            string texto = File.ReadAllText(ruta, Encoding.UTF8);
            _entradas = SrtParser.Leer(texto);
            _modo = ModoActivo.SRT;
            _rutaActual = ruta;
            _esNuevo = false;
            _modificado = false;

            MostrarPanelSRT();
            CargarGridSRT();
            ActualizarUI();
            MostrarEstado($"SRT abierto: {Path.GetFileName(ruta)}  —  {_entradas.Count} subtítulos");
        }

        private void AbrirRTF(string ruta)
        {
            _modo = ModoActivo.RTF;
            _rutaActual = ruta;
            _esNuevo = false;
            _modificado = false;

            MostrarPanelRTF();
            _actualizando = true;
            rtfEditor.LoadFile(ruta, RichTextBoxStreamType.RichText);
            _actualizando = false;

            ActualizarUI();
            ActualizarEstadisticasRTF();
            MostrarEstado($"RTF abierto: {Path.GetFileName(ruta)}");
        }

        private void GuardarArchivo()
        {
            if (_rutaActual == null) return;
            if (_esNuevo) { GuardarComo(); return; }

            try
            {
                if (_modo == ModoActivo.SRT)
                {
                    File.WriteAllText(_rutaActual, SrtParser.Escribir(_entradas), new UTF8Encoding(false));
                }
                else if (_modo == ModoActivo.RTF)
                {
                    rtfEditor.SaveFile(_rutaActual, RichTextBoxStreamType.RichText);
                }
                _modificado = false;
                ActualizarTitulo();
                MostrarEstado($"Guardado: {Path.GetFileName(_rutaActual)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarComo()
        {
            string filtro = _modo == ModoActivo.SRT
                ? "Subtítulos SRT (*.srt)|*.srt"
                : "Texto enriquecido RTF (*.rtf)|*.rtf";
            string nombreBase = _rutaActual != null ? Path.GetFileName(_rutaActual) : "archivo";

            using var dlg = new SaveFileDialog { Title = "Guardar Como", Filter = filtro, FileName = nombreBase };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _rutaActual = dlg.FileName;
            _esNuevo = false;
            GuardarArchivo();
            ActualizarUI();
        }

        private void EliminarArchivo()
        {
            if (_rutaActual == null) return;
            string nombre = Path.GetFileName(_rutaActual);
            var res = MessageBox.Show($"¿Eliminar '{nombre}' del disco?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (res != DialogResult.Yes) return;

            try
            {
                if (!_esNuevo && File.Exists(_rutaActual)) File.Delete(_rutaActual);
                _modo = ModoActivo.Ninguno; _rutaActual = null; _modificado = false; _esNuevo = false;
                _entradas.Clear();
                panelSRT.Visible = false;
                panelRTF.Visible = false;
                ActualizarUI();
                MostrarEstado($"Eliminado: {nombre}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  SRT — OPERACIONES
        // ════════════════════════════════════════════════════════════

        private void CargarGridSRT()
        {
            _actualizando = true;
            gridSrt.Rows.Clear();
            int idx = 0;
            foreach (var e in _entradas)
            {
                gridSrt.Rows.Add(idx + 1, e.TiempoIni, e.TiempoFin,
                    $"{(int)e.Duracion.TotalSeconds}s", e.Texto.Replace(Environment.NewLine, " ↵ "));

                // Resaltar filas con problemas
                if (!e.TiemposValidos() || string.IsNullOrWhiteSpace(e.Texto))
                    gridSrt.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 220);

                idx++;
            }
            RenumerarEntradas();
            ActualizarTitulo();
            _actualizando = false;
        }

        private void CargarEditorSRT()
        {
            if (_actualizando) return;
            int idx = gridSrt.CurrentRow?.Index ?? -1;
            _indiceSeleccionado = idx;
            if (idx < 0 || idx >= _entradas.Count) return;

            _actualizando = true;
            var e = _entradas[idx];
            txtSrtTexto.Text = e.Texto;
            txtSrtIni.Text = e.TiempoIni;
            txtSrtFin.Text = e.TiempoFin;
            ActualizarDuracionLabel();
            lblSrtEditorTitle.Text = $"  Editor — Subtítulo #{e.Numero}";
            _actualizando = false;
        }

        private void AgregarEntradaSRT()
        {
            int pos = _indiceSeleccionado >= 0 ? _indiceSeleccionado + 1 : _entradas.Count;

            // Sugerir tiempos basados en el anterior
            string ini = "00:00:00,000", fin = "00:00:03,000";
            if (pos > 0 && pos <= _entradas.Count)
            {
                var prev = _entradas[pos - 1];
                ini = prev.TiempoFin;
                var t = SrtEntry.ParseSrtTime(prev.TiempoFin) + TimeSpan.FromSeconds(0.5);
                fin = SrtEntry.FormatSrtTime(t + TimeSpan.FromSeconds(3));
                ini = SrtEntry.FormatSrtTime(t);
            }

            var nueva = new SrtEntry { Numero = pos + 1, TiempoIni = ini, TiempoFin = fin, Texto = "Nuevo subtítulo" };
            _entradas.Insert(pos, nueva);
            MarcarModificado();
            CargarGridSRT();
            gridSrt.CurrentCell = gridSrt.Rows[pos].Cells[0];
        }

        private void EliminarEntradaSRT()
        {
            if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _entradas.Count) return;
            var res = MessageBox.Show($"¿Eliminar el subtítulo #{_entradas[_indiceSeleccionado].Numero}?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;
            _entradas.RemoveAt(_indiceSeleccionado);
            MarcarModificado();
            CargarGridSRT();
        }

        private void MoverEntradaSRT(int delta)
        {
            int idx = _indiceSeleccionado;
            int nuevoIdx = idx + delta;
            if (idx < 0 || nuevoIdx < 0 || nuevoIdx >= _entradas.Count) return;
            (_entradas[idx], _entradas[nuevoIdx]) = (_entradas[nuevoIdx], _entradas[idx]);
            MarcarModificado();
            CargarGridSRT();
            gridSrt.CurrentCell = gridSrt.Rows[nuevoIdx].Cells[0];
        }

        private void AplicarEdicionSRT()
        {
            if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _entradas.Count) return;
            var e = _entradas[_indiceSeleccionado];

            // Validar formato de tiempos
            if (!Regex.IsMatch(txtSrtIni.Text.Trim(), @"^\d{2}:\d{2}:\d{2},\d{3}$") ||
                !Regex.IsMatch(txtSrtFin.Text.Trim(), @"^\d{2}:\d{2}:\d{2},\d{3}$"))
            {
                MessageBox.Show("Formato de tiempo inválido. Use HH:MM:SS,mmm", "Error de formato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            e.TiempoIni = txtSrtIni.Text.Trim();
            e.TiempoFin = txtSrtFin.Text.Trim();
            e.Texto = txtSrtTexto.Text.Trim();

            if (!e.TiemposValidos())
            {
                MessageBox.Show("El tiempo de inicio debe ser menor que el de fin.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MarcarModificado();
            CargarGridSRT();
            gridSrt.CurrentCell = gridSrt.Rows[_indiceSeleccionado].Cells[0];
            MostrarEstado($"Subtítulo #{e.Numero} actualizado.");
        }

        private void ActualizarDuracionLabel()
        {
            try
            {
                var ini = SrtEntry.ParseSrtTime(txtSrtIni.Text);
                var fin = SrtEntry.ParseSrtTime(txtSrtFin.Text);
                var dur = fin - ini;
                if (dur > TimeSpan.Zero)
                {
                    lblSrtDurVal.Text = $"{dur.TotalSeconds:F2}s";
                    lblSrtDurVal.ForeColor = Color.FromArgb(40, 110, 40);
                }
                else
                {
                    lblSrtDurVal.Text = "⚠ inválido";
                    lblSrtDurVal.ForeColor = Color.Red;
                }
            }
            catch
            {
                lblSrtDurVal.Text = "—";
            }
        }

        private void RenumerarEntradas()
        {
            for (int i = 0; i < _entradas.Count; i++)
                _entradas[i].Numero = i + 1;
        }

        private void ValidarSRT()
        {
            if (_modo != ModoActivo.SRT) return;
            var warns = SrtParser.Validar(_entradas);
            if (warns.Count == 0)
                MessageBox.Show($"✔ El archivo SRT es válido.\n{_entradas.Count} subtítulos, sin errores.", "Validación correcta",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Se encontraron los siguientes problemas:\n\n" + string.Join("\n", warns),
                    $"Validación — {warns.Count} advertencia(s)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void DesplazarTiemposSRT()
        {
            if (_modo != ModoActivo.SRT || _entradas.Count == 0) return;
            string? resp = Prompt("Desplazar tiempos", "Milisegundos a desplazar (negativo = adelantar):", "0");
            if (resp == null || !int.TryParse(resp, out int ms)) return;

            var delta = TimeSpan.FromMilliseconds(ms);
            foreach (var e in _entradas)
            {
                var ini = e.TiempoIniSpan + delta;
                var fin = e.TiempoFinSpan + delta;
                if (ini < TimeSpan.Zero || fin < TimeSpan.Zero)
                {
                    MessageBox.Show("El desplazamiento produce tiempos negativos. Operación cancelada.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                e.TiempoIni = SrtEntry.FormatSrtTime(ini);
                e.TiempoFin = SrtEntry.FormatSrtTime(fin);
            }

            MarcarModificado();
            CargarGridSRT();
            MostrarEstado($"Tiempos desplazados {ms:+#;-#;0} ms.");
        }

        // ════════════════════════════════════════════════════════════
        //  RTF — OPERACIONES
        // ════════════════════════════════════════════════════════════

        private enum FormatoRTF { Bold, Italic, Underline }

        private void AplicarFormatoRTF(FormatoRTF fmt)
        {
            if (rtfEditor.SelectionLength == 0) return;
            var font = rtfEditor.SelectionFont ?? rtfEditor.Font;
            FontStyle estilo = font.Style;
            estilo ^= fmt switch
            {
                FormatoRTF.Bold => FontStyle.Bold,
                FormatoRTF.Italic => FontStyle.Italic,
                FormatoRTF.Underline => FontStyle.Underline,
                _ => FontStyle.Regular
            };
            rtfEditor.SelectionFont = new Font(font.FontFamily, font.Size, estilo);
            MarcarModificado();
        }

        private void AplicarAlineacion(HorizontalAlignment alin)
        {
            rtfEditor.SelectionAlignment = alin;
            MarcarModificado();
        }

        // Justificado: HorizontalAlignment no tiene valor Justify en WinForms,
        // se aplica mediante EM_SETPARAFORMAT vía P/Invoke.
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref PARAFORMAT2 lp);
        private const int EM_SETPARAFORMAT = 0x0447;
        private const int PFM_ALIGNMENT = 0x0008;
        private const short PFA_JUSTIFY = 4;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct PARAFORMAT2
        {
            public uint cbSize;
            public uint dwMask;
            public short wNumbering;
            public short wReserved;
            public int dxStartIndent;
            public int dxRightIndent;
            public int dxOffset;
            public short wAlignment;
            public short cTabCount;
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 32)]
            public int[] rgxTabs;
            public int dySpaceBefore;
            public int dySpaceAfter;
            public int dyLineSpacing;
            public short sStyle;
            public byte bLineSpacingRule;
            public byte bOutlineLevel;
            public short wShadingWeight;
            public short wShadingStyle;
            public short wNumberingStart;
            public short wNumberingStyle;
            public short wNumberingTab;
            public short wBorderSpace;
            public short wBorderWidth;
            public short wBorders;
        }

        private void AplicarJustificado()
        {
            var pf = new PARAFORMAT2
            {
                cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(PARAFORMAT2)),
                dwMask = PFM_ALIGNMENT,
                wAlignment = PFA_JUSTIFY
            };
            SendMessage(rtfEditor.Handle, EM_SETPARAFORMAT, IntPtr.Zero, ref pf);
            MarcarModificado();
        }

        private void AplicarColorTexto()
        {
            using var dlg = new ColorDialog { Color = rtfEditor.SelectionColor, FullOpen = true };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                rtfEditor.SelectionColor = dlg.Color;
                MarcarModificado();
            }
        }

        private void AplicarColorFondo()
        {
            using var dlg = new ColorDialog { Color = rtfEditor.SelectionBackColor, FullOpen = true };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                rtfEditor.SelectionBackColor = dlg.Color;
                MarcarModificado();
            }
        }

        private void SincronizarBarraRTF()
        {
            if (_modo != ModoActivo.RTF) return;
            _actualizando = true;
            var font = rtfEditor.SelectionFont;
            if (font != null)
            {
                cboRtfFuenteTS.Text = font.FontFamily.Name;
                cboRtfTamanoTS.Text = ((int)font.Size).ToString();
            }
            _actualizando = false;
        }

        private void RTFTextChanged()
        {
            if (_actualizando) return;
            MarcarModificado();
            ActualizarEstadisticasRTF();
        }

        private void ActualizarEstadisticasRTF()
        {
            string texto = rtfEditor.Text;
            int chars = texto.Length;
            int palabras = string.IsNullOrWhiteSpace(texto)
                ? 0
                : texto.Split(new char[] { ' ', '\n', '\r', '\t' },
                    StringSplitOptions.RemoveEmptyEntries).Length;
            int lineas = texto.Split('\n').Length;
            lblRtfStats.Text = $"Palabras: {palabras}  |  Caracteres: {chars}  |  Líneas: {lineas}";
        }

        private void RTFKeyDown(KeyEventArgs e)
        {
            if (_modo != ModoActivo.RTF) return;
            if (e.Control && e.KeyCode == Keys.B) { AplicarFormatoRTF(FormatoRTF.Bold); e.Handled = true; }
            if (e.Control && e.KeyCode == Keys.I) { AplicarFormatoRTF(FormatoRTF.Italic); e.Handled = true; }
            if (e.Control && e.KeyCode == Keys.U) { AplicarFormatoRTF(FormatoRTF.Underline); e.Handled = true; }
        }

        // ════════════════════════════════════════════════════════════
        //  BUSCAR / REEMPLAZAR
        // ════════════════════════════════════════════════════════════

        private void AbrirBuscar()
        {
            if (_modo == ModoActivo.Ninguno) return;
            string? termino = Prompt("Buscar", "Texto a buscar:");
            if (string.IsNullOrEmpty(termino)) return;

            if (_modo == ModoActivo.RTF)
            {
                int inicio = rtfEditor.SelectionStart + rtfEditor.SelectionLength;
                int idx = rtfEditor.Text.IndexOf(termino, inicio, StringComparison.OrdinalIgnoreCase);
                if (idx < 0) idx = rtfEditor.Text.IndexOf(termino, 0, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    rtfEditor.Select(idx, termino.Length);
                    rtfEditor.ScrollToCaret();
                    MostrarEstado($"Encontrado: '{termino}' en posición {idx}.");
                }
                else MostrarEstado($"'{termino}' no encontrado.");
            }
            else if (_modo == ModoActivo.SRT)
            {
                bool encontrado = false;
                for (int i = 0; i < _entradas.Count; i++)
                {
                    if (_entradas[i].Texto.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                        _entradas[i].TiempoIni.Contains(termino))
                    {
                        gridSrt.CurrentCell = gridSrt.Rows[i].Cells[0];
                        MostrarEstado($"Encontrado en subtítulo #{_entradas[i].Numero}.");
                        encontrado = true; break;
                    }
                }
                if (!encontrado) MostrarEstado($"'{termino}' no encontrado.");
            }
        }

        private void AbrirReemplazar()
        {
            if (_modo == ModoActivo.Ninguno) return;
            using var dlg = new BuscarReemplazarDialog();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string buscar = dlg.Buscar;
            string reemplazar = dlg.Reemplazar;
            if (string.IsNullOrEmpty(buscar)) return;

            int count = 0;
            if (_modo == ModoActivo.RTF)
            {
                string nuevo = rtfEditor.Text.Replace(buscar, reemplazar,
                    StringComparison.OrdinalIgnoreCase);
                count = (rtfEditor.Text.Length - nuevo.Length) / (buscar.Length - reemplazar.Length == 0
                    ? 1 : buscar.Length - reemplazar.Length);
                // Contar ocurrencias
                count = Regex.Matches(rtfEditor.Text, Regex.Escape(buscar), RegexOptions.IgnoreCase).Count;
                // Reemplazar preservando el RTF
                string rtfAntes = rtfEditor.Rtf;
                rtfEditor.Rtf = Regex.Replace(rtfAntes, Regex.Escape(buscar), reemplazar, RegexOptions.IgnoreCase);
                MarcarModificado();
            }
            else if (_modo == ModoActivo.SRT)
            {
                foreach (var e in _entradas)
                {
                    if (e.Texto.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                    {
                        count++;
                        e.Texto = Regex.Replace(e.Texto, Regex.Escape(buscar), reemplazar, RegexOptions.IgnoreCase);
                    }
                }
                if (count > 0) { MarcarModificado(); CargarGridSRT(); }
            }
            MostrarEstado($"Reemplazadas {count} ocurrencias de '{buscar}'.");
        }

        // ════════════════════════════════════════════════════════════
        //  UI HELPERS
        // ════════════════════════════════════════════════════════════

        private void MostrarPanelSRT()
        {
            panelRTF.Visible = false;
            panelSRT.Visible = true;
            panelSRT.BringToFront();
            MostrarBotonesSRT(true);
            MostrarBotonesRTF(false);
        }

        private void MostrarPanelRTF()
        {
            panelSRT.Visible = false;
            panelRTF.Visible = true;
            panelRTF.BringToFront();
            MostrarBotonesSRT(false);
            MostrarBotonesRTF(true);
        }

        private void MostrarBotonesSRT(bool v)
        {
            btnSrtAgregarTS.Visible = v;
            btnSrtEliminarTS.Visible = v;
            btnSrtSubirTS.Visible = v;
            btnSrtBajarTS.Visible = v;
            btnSrtValidarTS.Visible = v;
            sepSRT.Visible = v;
            tsmiValidarSRT.Enabled = v;
            tsmiDesplazarSRT.Enabled = v;
        }

        private void MostrarBotonesRTF(bool v)
        {
            btnRtfBoldTS.Visible = v; btnRtfItalicTS.Visible = v; btnRtfUnderTS.Visible = v;
            sepRTF1.Visible = v; cboRtfFuenteTS.Visible = v; cboRtfTamanoTS.Visible = v;
            sepRTF2.Visible = v; btnRtfIzqTS.Visible = v; btnRtfCentroTS.Visible = v;
            btnRtfDerTS.Visible = v; btnRtfJustTS.Visible = v;
            sepRTF3.Visible = v; btnRtfColorTS.Visible = v; btnRtfFondoTS.Visible = v;
        }

        private void MarcarModificado()
        {
            _modificado = true;
            ActualizarTitulo();
        }

        private void ActualizarTitulo()
        {
            string nombre = _rutaActual != null ? Path.GetFileName(_rutaActual) : "Sin archivo";
            string tipo = _modo switch { ModoActivo.SRT => "SRT", ModoActivo.RTF => "RTF", _ => "" };
            string flag = _modificado ? " *" : "";
            this.Text = $"UnstructuredManager [{tipo}]  —  {nombre}{flag}";
            lblArchivoStatus.Text = _rutaActual != null ? $"  {_rutaActual}" : "";

            if (_modo == ModoActivo.SRT)
                lblSrtTitle.Text = $"  Lista de subtítulos  —  {nombre}{flag}  ({_entradas.Count} entradas)";
            if (_modo == ModoActivo.RTF)
                lblRtfTitle.Text = $"  Editor RTF  —  {nombre}{flag}";
        }

        private void ActualizarUI()
        {
            bool hay = _modo != ModoActivo.Ninguno;
            tsmiGuardar.Enabled = hay;
            tsmiGuardarComo.Enabled = hay;
            tsmiEliminar.Enabled = hay && _rutaActual != null && !_esNuevo;
            tsmiEditar.Enabled = hay;
            tsmiBuscar.Enabled = hay;
            tsmiReemplazar.Enabled = hay;
            btnGuardarTS.Enabled = hay;
            btnEliminarTS.Enabled = hay && _rutaActual != null && !_esNuevo;
            ActualizarTitulo();
        }

        private void MostrarEstado(string texto) => lblStatus.Text = texto;

        private bool ConfirmarDescartarCambios()
        {
            if (!_modificado) return true;
            var res = MessageBox.Show("Hay cambios sin guardar. ¿Descartar y continuar?",
                "Cambios pendientes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) return true;
            if (res == DialogResult.No) { GuardarArchivo(); return !_modificado; }
            return false;
        }

        private void ConfirmarSalida(FormClosingEventArgs e)
        {
            if (!_modificado) return;
            var res = MessageBox.Show("Hay cambios sin guardar. ¿Guardar antes de salir?",
                "Cambios pendientes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) GuardarArchivo();
            else if (res == DialogResult.Cancel) e.Cancel = true;
        }

        private static string? Prompt(string titulo, string mensaje, string? valorInicial = null)
        {
            using var frm = new Form
            {
                Text = titulo,
                Size = new Size(420, 140),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Text = mensaje, Dock = DockStyle.Top, Height = 34, Padding = new Padding(10, 10, 8, 0) };
            var txt = new TextBox { Dock = DockStyle.Top, Text = valorInicial ?? "" };
            var pan = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(6, 4, 6, 4)
            };
            var btnOk = new Button { Text = "Aceptar", DialogResult = DialogResult.OK, Width = 80 };
            var btnCa = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Width = 80 };
            frm.AcceptButton = btnOk; frm.CancelButton = btnCa;
            pan.Controls.AddRange(new Control[] { btnCa, btnOk });
            frm.Controls.AddRange(new Control[] { lbl, txt, pan });
            txt.SelectAll();
            return frm.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }
    }
}