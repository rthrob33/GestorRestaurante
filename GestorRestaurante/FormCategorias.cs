using System;
using System.Linq;
using System.Windows.Forms;
using GestorRestaurante.Data;
using GestorRestaurante.Models;

namespace GestorRestaurante
{
    public class FormCategorias : Form
    {
        private DataGridView dgv;
        private TextBox txtNombre;
        private Button btnAgregar, btnEditar, btnEliminar;

        public FormCategorias()
        {
            Text = "Mantenimiento de Categorías";
            Width = 600; Height = 400;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 560, Height = 240, ReadOnly = true, AutoGenerateColumns = false };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 400 });

            txtNombre = new TextBox { Left = 10, Top = 260, Width = 400 };
            btnAgregar = new Button { Text = "Agregar", Left = 420, Top = 258 };
            btnEditar = new Button { Text = "Editar", Left = 420, Top = 295 };
            btnEliminar = new Button { Text = "Eliminar", Left = 500, Top = 295 };

            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.Add(dgv); Controls.Add(txtNombre); Controls.Add(btnAgregar); Controls.Add(btnEditar); Controls.Add(btnEliminar);

            LoadData();
        }

        private void LoadData()
        {
            dgv.DataSource = null;
            dgv.DataSource = DataStore.Categorias.Select(c => new { c.Id, c.Nombre }).ToList();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre)) { MessageBox.Show("Ingrese un nombre de categoría."); return; }
            DataStore.AddCategoria(new Categoria { Nombre = nombre });
            txtNombre.Clear(); LoadData();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Seleccione una categoría."); return; }
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            var cat = DataStore.Categorias.FirstOrDefault(c => c.Id == id);
            if (cat == null) return;
            string nuevo = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nuevo)) { MessageBox.Show("Ingrese el nuevo nombre."); return; }
            cat.Nombre = nuevo;
            DataStore.UpdateCategoria(cat);
            txtNombre.Clear(); LoadData();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Seleccione una categoría."); return; }
            int id = (int)dgv.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("¿Eliminar categoría? Esto también eliminará platillos asociados.", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DataStore.DeleteCategoria(id);
            LoadData();
        }
    }
}
