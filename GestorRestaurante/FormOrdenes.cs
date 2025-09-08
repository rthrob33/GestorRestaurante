using System;
using System.Linq;
using System.Windows.Forms;
using GestorRestaurante.Data;
using GestorRestaurante.Models;

namespace GestorRestaurante
{
    public class FormOrdenes : Form
    {
        private ComboBox cboCategorias;
        private ListBox lstPlatillos;
        private DataGridView dgvPedido;
        private Label lblTotal;
        private Button btnAgregar, btnEliminar;

        private Orden ordenActual = new Orden();

        public FormOrdenes()
        {
            Text = "Gestión de Órdenes";
            Width = 800; Height = 500;

            cboCategorias = new ComboBox { Left = 10, Top = 10, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            lstPlatillos = new ListBox { Left = 10, Top = 50, Width = 200, Height = 300 };
            btnAgregar = new Button { Text = "Agregar al Pedido", Left = 10, Top = 360, Width = 200 };

            dgvPedido = new DataGridView { Left = 230, Top = 10, Width = 540, Height = 350, ReadOnly = true, AutoGenerateColumns = false };
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Platillo", DataPropertyName = "PlatilloNombre", Width = 200 });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 80 });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "Precio", Width = 100 });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 120 });

            btnEliminar = new Button { Text = "Eliminar seleccionado", Left = 230, Top = 370, Width = 200 };
            lblTotal = new Label { Text = "Total: Q0.00", Left = 650, Top = 370, Width = 200, Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold) };

            Controls.Add(cboCategorias);
            Controls.Add(lstPlatillos);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPedido);
            Controls.Add(btnEliminar);
            Controls.Add(lblTotal);

            cboCategorias.SelectedIndexChanged += CboCategorias_SelectedIndexChanged;
            btnAgregar.Click += BtnAgregar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            LoadCategorias();
            RefrescarPedido();
        }

        private void LoadCategorias()
        {
            cboCategorias.DataSource = null;
            cboCategorias.DataSource = DataStore.Categorias.ToList();
            cboCategorias.DisplayMember = "Nombre";
            cboCategorias.ValueMember = "Id";
        }

        private void CboCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCategorias.SelectedItem is Categoria cat)
            {
                lstPlatillos.DataSource = null;
                lstPlatillos.DataSource = DataStore.GetPlatillosByCategoria(cat.Id);
                lstPlatillos.DisplayMember = "Nombre";
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (lstPlatillos.SelectedItem is Platillo plat)
            {
                var detalle = ordenActual.Detalles.FirstOrDefault(d => d.Platillo.Id == plat.Id);
                if (detalle != null)
                {
                    detalle.Cantidad++;
                }
                else
                {
                    ordenActual.Detalles.Add(new DetalleOrden { Platillo = plat, Cantidad = 1 });
                }
                RefrescarPedido();
            }
            else
            {
                MessageBox.Show("Seleccione un platillo para agregar.");
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPedido.CurrentRow == null) { MessageBox.Show("Seleccione un platillo en el pedido."); return; }
            int index = dgvPedido.CurrentRow.Index;
            if (index >= 0 && index < ordenActual.Detalles.Count)
            {
                ordenActual.Detalles.RemoveAt(index);
                RefrescarPedido();
            }
        }

        private void RefrescarPedido()
        {
            dgvPedido.DataSource = null;
            dgvPedido.DataSource = ordenActual.Detalles.Select(d => new
            {
                PlatilloNombre = d.Platillo.Nombre,
                d.Cantidad,
                d.Precio,
                d.Subtotal
            }).ToList();

            lblTotal.Text = $"Total: Q{ordenActual.Total:N2}";
        }
    }
}
