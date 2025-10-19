using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace sistemaa
{
    internal class controlador
    {
        public string ctrlRegistro(string nombre, string usuario, string password, string confirmar)
        {
            modelo modelo = new modelo();
            string respuesta = "";

            // Validar campos vacíos
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(usuario) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmar))
            {
                respuesta = "Por favor, llena todos los campos.";
            }
            else
            {
                // Validar que las contraseñas coincidan
                if (password != confirmar)
                {
                    respuesta = "Las contraseñas no coinciden.";
                }
                else
                {
                    // 🔒 Encriptar contraseña con SHA1
                    string passwordEncriptada = generarSHA1(password);

                    // Crear objeto usuario
                    usuarios u = new usuarios();
                    u.Nombre = nombre;
                    u.Usuario = usuario;
                    u.Password = passwordEncriptada;

                    // Llamar al modelo
                    int resultado = modelo.registro(u);

                    if (resultado > 0)
                    {
                        respuesta = "Usuario registrado correctamente.";
                    }
                    else
                    {
                        respuesta = "Error al registrar el usuario.";
                    }
                }
            }

            return respuesta;
        }

        // 🔑 Método para generar hash SHA1
        public string generarSHA1(string cadena)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(cadena);
            byte[] hashBytes = sha1.ComputeHash(inputBytes);

            // Convertir a cadena hexadecimal
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("x2"));
            }

            return sb.ToString();
        }
    }
}
