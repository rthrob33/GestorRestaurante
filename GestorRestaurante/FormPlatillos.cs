using System;
using System.Linq;
using System.Windows.Forms;
using GestorRestaurante.Data;
using GestorRestaurante.Models;

namespace GestorRestaurante
{
    public class FormPlatillos : Form
    {
        private DataGridView dgv;
        private TextBox txtNombre, txtPrecio;
        private ComboBox cboCategoria;
        private Button btnAgregar, btnEditar, btnEliminar;

        public FormPlatillos()
        {
            Text = "Mantenimiento de Platillos";
            Width = 700; Height = 450;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 660, Height = 250, ReadOnly = true, AutoGenerateColumns = false };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Categoría", DataPropertyName = "CategoriaNombre", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "Precio", Width = 100 });

            txtNombre = new TextBox { Left = 10, Top = 270, Width = 200 };
            cboCategoria = new ComboBox { Left = 220, Top = 270, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            txtPrecio = new TextBox { Left = 430, Top = 270, Width = 100 };

            btnAgregar = new Button { Text = "Agregar", Left = 550, Top = 268 };
            btnEditar = new Button { Text = "Editar", Left = 550, Top = 305 };
            btnEliminar = new Button { Text = "Eliminar", Left = 550, Top = 340 };

            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.Add(dgv); Controls.Add(txtNombre); Controls.Add(cboCategoria);
            Controls.Add(txtPrecio); Controls.Add(btnAgregar); Controls.Add(btnEditar); Controls.Add(btnEliminar);

            LoadCategorias();
            LoadData();
        }

        private void LoadCategorias()
        {
            cboCategoria.DataSource = null;
            cboCategoria.DataSource = DataStore.Categorias.ToList();
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "Id";
        }

        private void LoadData()
        {
            dgv.DataSource = null;
            dgv.DataSource = DataStore.Platillos.Select(p => new
            {
                p.Id,
                p.Nombre,
                CategoriaNombre = p.Categoria?.Nombre,
                p.Precio
            }).ToList();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("Ingrese un nombre de platillo."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Ingrese un precio válido."); return; }
            if (cboCategoria.SelectedItem == null) { MessageBox.Show("Seleccione una categoría."); return; }

            var plat = new Platillo
            {
                Nombre = txtNombre.Text.Trim(),
                Precio = precio,
                Categoria = (Categoria)cboCategoria.SelectedItem
            };
            DataStore.AddPlatillo(plat);
            txtNombre.Clear(); txtPrecio.Clear();
            LoadData();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Seleccione un platillo."); return; }
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            var plat = DataStore.Platillos.FirstOrDefault(p => p.Id == id);
            if (plat == null) return;

            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("Ingrese un nombre de platillo."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Ingrese un precio válido."); return; }
            if (cboCategoria.SelectedItem == null) { MessageBox.Show("Seleccione una categoría."); return; }

            plat.Nombre = txtNombre.Text.Trim();
            plat.Precio = precio;
            plat.Categoria = (Categoria)cboCategoria.SelectedItem;
            DataStore.UpdatePlatillo(plat);

            txtNombre.Clear(); txtPrecio.Clear();
            LoadData();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Seleccione un platillo."); return; }
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("¿Eliminar platillo?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DataStore.DeletePlatillo(id);
            LoadData();
        }
    }
}
