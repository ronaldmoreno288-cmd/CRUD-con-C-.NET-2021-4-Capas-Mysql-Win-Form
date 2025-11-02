using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using capaEntidad;
using capaNegocio;





namespace capaPresentacion1
{
    public partial class frClientes : Form
    {
        CNCliente cNCliente = new CNCliente(); //instancia de la clase CNCliente

        public frClientes()
        {
            InitializeComponent();
        }

        private void frClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            gridDatos.DataSource = cNCliente.ObtenerDatos().Tables["tbl"]; //carga los datos en el DataGridView al cargar el formulario
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e) //botón que limpia los campos
        {

            LimpiarForm();
        }

        private void LimpiarForm() // Creacion de metodo para limpiar el formulario
        {
            txtId.Value = 0; /*esto recibe un valor numérico*/
            txtNombre.Text = string.Empty; /*esto también recibe una cadena de texto vacía*/
            txtApellido.Text = string.Empty;
            picFoto.Image = null; //*esto limpia la imagen del PictureBox

        }

        /*evento linkLabel para cargar la foto*/
        private void lnkFoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            ofdFoto.FileName = string.Empty; //esto nos permite que se inicialice totalmente vacio

            if (ofdFoto.ShowDialog() == DialogResult.OK)
            {
                picFoto.Load(ofdFoto.FileName);
            }
            ofdFoto.FileName = string.Empty;

        }


        /*evento botón guardar para crear una instancia de CECliente
        y asignar los valores que tengamos en el formulario*/
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bool Resultado;

            // Se inicializan los miembros requeridos en el inicializador de objeto
            CECliente cECliente = new CECliente()
            {
                Id = (int)txtId.Value,
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Foto = picFoto.ImageLocation //la ruta de la imagen
            };

            Resultado = CNCliente.ValidarDatos(cECliente);

            if (Resultado == false)
            {
                return; //si el resultado es falso, no continúa con el guardado
            }

            if (cECliente.Id == 0)
            {
                cNCliente.CrearCliente(cECliente); //llama al método CrearCliente de la capa de negocio 
            }
            else
            {
                cNCliente.EditarCliente(cECliente); //llama al método EditarCliente de la capa de negocio
            }
            CargarDatos();
            LimpiarForm();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {   
            if (txtId.Value == 0) return; //si el id es 0, no hace nada

            if (MessageBox.Show("¿Deseas eliminar el resgistro?","Titulo",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Se inicializan los miembros requeridos en el inicializador de objeto
                CECliente cE = new CECliente()
                {
                    Id = (int)txtId.Value,
                    Nombre = string.Empty,
                    Apellido = string.Empty,
                    Foto = string.Empty
                };
                cNCliente.EliminarECliente(cE); //llama al método EliminarECliente de la capa de negocio
                CargarDatos();
                LimpiarForm();
            }
        }


       private void gridDatos_CellContentClick(object sender, DataGridViewCellEventArgs e) //  evento para cargar los datos en los campos al hacer clic en una fila del DataGridView
        {
            txtId.Value = (int)gridDatos.CurrentRow.Cells["id"].Value; //asigna el valor de la celda id al campo txtId
            txtNombre.Text = gridDatos.CurrentRow.Cells["nombres"].Value.ToString(); //asigna el valor de la celda nombres al campo txtNombre   
            txtApellido.Text = gridDatos.CurrentRow.Cells["apellidos"].Value.ToString(); //asigna el valor de la celda apellidos al campo txtApellido
            picFoto.Load(gridDatos.CurrentRow.Cells["foto"].Value.ToString()); //carga la imagen en el PictureBox


        }
        
        private void gridDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}