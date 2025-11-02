using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using capaDatos;
using capaEntidad;

namespace capaNegocio
{ 
    public class CNCliente
    {
        CDCliente cDCliente = new CDCliente(); //instancia de la clase CDCliente para acceder a sus métodos

        // CA1822: El método puede ser estático porque no accede a datos de instancia
        public static bool ValidarDatos(CECliente Cliente) //accediendo al metodo ValidarDatos para evitar campos vacíos
        {
            bool Resultado = true;

            if (Cliente.Nombre == String.Empty) //  verifica si el nombre está vacío
            {
                Resultado = false;
                MessageBox.Show("El nombre es obligatorio. ");
            }
            if (Cliente.Apellido == String.Empty) //verifica si el apellido está vacío
            {
                Resultado = false;
                MessageBox.Show("El apellido es obligatorio. ");
            }

            if (Cliente.Foto == null) //verifica si la foto está vacía
            {
                Resultado = false;
                MessageBox.Show("La foto es obligatoria. ");
            }

            return Resultado;
        }

        public void PruebaMysql()
        {
            cDCliente.PruebaConexion(); 
        }

        public void CrearCliente(CECliente cE) //método para crear un nuevo cliente
        {
            cDCliente.Crear(cE);
        }

        public void EditarCliente(CECliente cE) // metodo para editar datos de un cliente
        {
            cDCliente.Editar(cE);
        }

        public void EliminarECliente(CECliente cE) // metodo para Eliminar datos de un cliente
        {
            cDCliente.Eliminar(cE);
        }



        public DataSet ObtenerDatos() // 
        {

            return cDCliente.Listar();

        }




    }
}
