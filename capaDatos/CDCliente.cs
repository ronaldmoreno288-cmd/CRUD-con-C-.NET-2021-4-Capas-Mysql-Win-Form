using capaDatos;
using capaEntidad;
using MySql.Data.MySqlClient;   //librería para conectar con MySQL
using Mysqlx.Crud;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;





namespace capaDatos
{
    public class CDCliente
    {
        string CadenaConexion = "server=127.0.0.1;User=localhost;User=root;Password=123456;Port=3306;database=curso_cs"; //cadena de conexión a la base de datos

        public void PruebaConexion ()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion); //objeto de conexión a MySQL


            try
            {
                mySqlConnection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos: " + ex.Message);
                return;
            }
            mySqlConnection.Close();
            MessageBox.Show("Conexión exitosa a la base de datos.");

        }  
                
        public void Crear(CECliente cE) // método para crear un nuevo cliente
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "INSERT INTO `clientes` (`nombres`, `apellidos`, `foto`) VALUES ('" + cE.Nombre + "', '"+ cE.Apellido + "','" + MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "')";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro Creado");
        }

        public void Editar(CECliente cE) 
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "UPDATE `clientes` SET `nombres`='" + cE.Nombre + "', `apellidos`= '" + cE.Apellido + "', `foto`= '" + MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "' WHERE  `id`= " + cE.Id + ";";                  
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro actualizado!");
        }

        public void Eliminar(CECliente cE) //método para eliminar un cliente
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "DELETE FROM `clientes` WHERE  `id`= " + cE.Id + ";"; //consulta para eliminar un registro de la tabla clientes
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro Eliminado");
        }

        public DataSet Listar() //método para listar los clientes
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "SELECT * FROM `clientes` LIMIT 1000"; //consulta para seleccionar todos los registros de la tabla clientes 
            MySqlDataAdapter Adaptador;
            DataSet dataSet = new DataSet();

            Adaptador = new MySqlDataAdapter(Query, mySqlConnection);
            Adaptador.Fill(dataSet, "tbl"); //llena el dataset con los datos de la tabla

            return dataSet;
        }


    }
}