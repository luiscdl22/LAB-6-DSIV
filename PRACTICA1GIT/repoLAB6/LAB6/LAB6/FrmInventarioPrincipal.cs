using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Libreria.LN;
using Libreria.LN.Entidades;
using Microsoft.VisualBasic;

namespace LAB6
{
    public partial class FrmInventarioPrincipal : Form
    {
        
      
         private LibrosLN _logica;
        

        public FrmInventarioPrincipal()
        {
            InitializeComponent();
            this.Text = "Inventario de Libros - Biblioteca UTP"; // Cambiar encabezado
            
            _logica = new LibrosLN();

            // Carga los ítems del filtro
            cmbGeneroFiltro.Items.AddRange(new string[] { "Novelas", "Terror", "Fantasía", "Historia", "Poemas" });
            cmbGeneroFiltro.SelectedIndex = 0; // Selecciona un valor por defecto

            
            btnEliminar.Enabled = false;       //deshabilitar botones hasta implementar funcionalidades
            btnActualizar.Enabled = false;

            CargarLibros();
        }



        private void CargarLibros()
        {
            try
            {
                var libros = _logica.ObtenerLibros();
                dgvLibros.DataSource = libros;
                // Opcional: Ajustar nombres de columnas
                if (dgvLibros.Columns.Contains("CantidadDisponible"))
                    dgvLibros.Columns["CantidadDisponible"].HeaderText = "Stock Disponible";
                btnEliminar.Enabled = dgvLibros.Rows.Count > 0;
                btnActualizar.Enabled = dgvLibros.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                //valida que haya algo para filtrar
                if (cmbGeneroFiltro.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, seleccione un genero para filtrar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string generoSeleccionado = cmbGeneroFiltro.SelectedItem.ToString();
                var (librosFiltrados, cantidadTitulos) = _logica.ObtenerYContarPorGenero(generoSeleccionado);

                dgvLibros.DataSource = librosFiltrados;
                lblCantidadTitulos.Text = $"Títulos listados: {cantidadTitulos}";

                //Mensaje si no hay resultados
                if(cantidadTitulos == 0)
                {
                    MessageBox.Show($"No se encontraron libros del genero '{generoSeleccionado}'.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Usa 'using' para asegurar que el formulario se libere de la memoria
            using (var frmGestion = new FrmGestionLibro())
            {
                if (frmGestion.ShowDialog() == DialogResult.OK)
                {
                    CargarLibros();
                }
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un libro para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar el libro seleccionado?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Validar que la celda Id existe y tiene valor
                    if (dgvLibros.CurrentRow.Cells["Id"].Value == null)
                    {
                        MessageBox.Show("No se pudo obtener el ID del libro.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Obtener el ID del libro seleccionado desde el DataGridView
                    int idLibro = (int)dgvLibros.CurrentRow.Cells["Id"].Value;

                    _logica.EliminarLibro(idLibro); // Llama a la Capa Logica de Negocio

                    MessageBox.Show("Libro eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarLibros();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //metodo para activar y verificar los botones
        private void verificarBotones()
        {
            if (dgvLibros.Rows.Count > 0) //si hay filas
            {
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnAgregar.Enabled = true;
            }
            else
            {
                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
                btnAgregar.Enabled = true; // Permitir agregar nuevos libros
            }
        }

        private void dgvLibros_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            verificarBotones();
        }

        //actualizar cantidad de ejemplares
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null)
            {
                MessageBox.Show("Por favor seleccione un libro para actualizar su cantidad", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //validar que existe el ID y la celda tiene valor
                if (dgvLibros.CurrentRow.Cells["Id"].Value == null)
                {
                    MessageBox.Show("No se pudo obtener el ID del libro.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idLibro = (int)dgvLibros.CurrentRow.Cells["Id"].Value;
                String titulo = dgvLibros.CurrentRow.Cells["Titulo"].Value.ToString();
                int cantidadActual = (int)dgvLibros.CurrentRow.Cells["CantidadDisponible"].Value;

                // Solicitar la nueva cantidad al usuario
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Libro: {titulo}\nCantidad actual: {cantidadActual}\n\nIngrese la nueva cantidad de ejemplares:",
                "Actualizar Cantidad",
                cantidadActual.ToString()
                );

                if (string.IsNullOrWhiteSpace(input))
                    return;

                if (!int.TryParse(input, out int nuevaCantidad))
                {
                    MessageBox.Show("Por favor, ingrese un número válido.",
                                    "Dato Inválido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // Validar que no sea negativo
                if (nuevaCantidad < 0)
                {
                    MessageBox.Show("La cantidad no puede ser negativa.",
                                    "Dato Inválido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // Llamar a la capa de lógica para actualizar
                _logica.ActualizarCantidad(idLibro, nuevaCantidad);

                MessageBox.Show("Cantidad actualizada exitosamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}",
                                "Error de Sistema",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

        }
    }
}
