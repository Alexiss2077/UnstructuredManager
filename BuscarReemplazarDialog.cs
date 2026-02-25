using System;
using System.Windows.Forms;

namespace UnstructuredManager
{
    internal class BuscarReemplazarDialog : Form
    {
        public string Buscar     => txtBuscar.Text;
        public string Reemplazar => txtReemplazar.Text;

        private TextBox txtBuscar     = null!;
        private TextBox txtReemplazar = null!;

        public BuscarReemplazarDialog()
        {
            this.Text = "Buscar y Reemplazar";
            this.Size = new System.Drawing.Size(420, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.BackColor = System.Drawing.Color.White;

            var lblB  = new Label  { Text = "Buscar:",      Location = new System.Drawing.Point(14, 18), Size = new System.Drawing.Size(80, 22) };
            txtBuscar = new TextBox{ Location = new System.Drawing.Point(100, 15), Size = new System.Drawing.Size(290, 23) };
            var lblR  = new Label  { Text = "Reemplazar:",  Location = new System.Drawing.Point(14, 56), Size = new System.Drawing.Size(80, 22) };
            txtReemplazar = new TextBox{ Location = new System.Drawing.Point(100, 53), Size = new System.Drawing.Size(290, 23) };

            var btnOk = new Button { Text = "Reemplazar todo", DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(180, 120), Size = new System.Drawing.Size(130, 30),
                FlatStyle = FlatStyle.Flat, BackColor = System.Drawing.Color.FromArgb(50, 70, 140),
                ForeColor = System.Drawing.Color.White };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCa = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel,
                Location = new System.Drawing.Point(320, 120), Size = new System.Drawing.Size(80, 30),
                FlatStyle = FlatStyle.Flat };

            this.AcceptButton = btnOk; this.CancelButton = btnCa;
            this.Controls.AddRange(new Control[] { lblB, txtBuscar, lblR, txtReemplazar, btnOk, btnCa });
        }
    }
}
