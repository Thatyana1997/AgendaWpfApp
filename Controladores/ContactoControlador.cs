using AgendaWpfApp.Modelos;
using System;
using System.IO;
using System.Text.Json;

namespace AgendaWpfApp.Controladores
{
    public class ContactoControlador
    {
        public static Contacto[] contactos;
        private static int contador;

        public ContactoControlador()
        {
            contactos = new Contacto[0];
            contador = 0;
        }

        public bool TelefonoExiste(string telefono)
        {
            for (int i = 0; i < contador; i++)
            {
                if (contactos[i].Telefono == telefono)
                {
                    return true;
                }
            }
            return false;
        }

        public bool Agregar(Contacto nuevo)
        {
            if (TelefonoExiste(nuevo.Telefono))
            {
                return false;
            }

            Array.Resize(ref contactos, contador + 1);
            contactos[contador] = nuevo;
            contador++;
            return true;
        }

        public void Actualizar(int indice, Contacto editado)
        {
            if (indice >= 0 && indice < contador)
            {
                contactos[indice] = editado;
            }
        }

        public void Eliminar(int indice)
        {
            if (indice < 0 || indice >= contador) return;
            for (int i = indice; i < contador - 1; i++)
            {
                contactos[i] = contactos[i + 1];
            }
            contador--;
            Array.Resize(ref contactos, contador);
        }

        public Contacto[] ObtenerTodos()
        {
            return contactos;
        }

        public void Exportar(string ruta)
        {
            string json = JsonSerializer.Serialize(contactos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ruta, json);
        }

        public void Importar(string ruta)
        {
            if (File.Exists(ruta))
            {
                string json = File.ReadAllText(ruta);
                contactos = JsonSerializer.Deserialize<Contacto[]>(json) ?? new Contacto[0];
                contador = contactos.Length;
            }
        }
    }
}
