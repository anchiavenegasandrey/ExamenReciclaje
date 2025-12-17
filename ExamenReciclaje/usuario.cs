using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamenReciclaje
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public int Puntos { get; set; }
    }


    public class Material
    {
        public int IdMaterial { get; set; }
        public string Nombre { get; set; }
        public int PuntosPorKg { get; set; }
    }


    public class Reciclaje
    {
        public int IdReciclaje { get; set; }
        public int IdUsuario { get; set; }
        public int IdMaterial { get; set; }
        public decimal CantidadKg { get; set; }
        public DateTime Fecha { get; set; }
    }
    
    }
