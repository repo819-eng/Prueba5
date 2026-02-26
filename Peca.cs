using System;

namespace ExamenPrueba4
{
    public class Peca
    {
        // Propiedades que pide el examen
        public string Tipus { get; set; }
        public DateTime Data { get; set; }

        // Constructor para crear la pieza con su nombre
        public Peca(string nom)
        {
            this.Tipus = nom;
            this.Data = DateTime.Now; // Fecha automática
        }
    }
}