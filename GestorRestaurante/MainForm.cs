using System;
using System.Windows.Forms;

namespace GestorRestaurante
{
    public class MainForm : Form
    {
        private Button btnCategorias;
        private Button btnPlatillos;
        private Button btnOrdenes;

        public MainForm()
        {
            Text = "Gestor de Restaurante";
            Width = 420; Height = 200;

            btnCategorias = new Button { Text = "Mantenimiento Categorías", Left = 20, Top = 20, Width = 350 };
            btnPlatillos = new Button { Text = "Mantenimiento Platillos", Left = 20, Top = 60, Width = 350 };
            btnOrdenes = new Button { Text = "Gestión de Órdenes", Left = 20, Top = 100, Width = 350 };

            btnCategorias.Click += (s, e) => { var f = new FormCategorias(); f.ShowDialog(); };
            btnPlatillos.Click += (s, e) => { var f = new FormPlatillos(); f.ShowDialog(); };
            btnOrdenes.Click += (s, e) => { var f = new FormOrdenes(); f.ShowDialog(); };

            Controls.Add(btnCategorias);
            Controls.Add(btnPlatillos);
            Controls.Add(btnOrdenes);
        }
    }
}
