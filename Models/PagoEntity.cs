// Models/PagoEntity.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace AReyes.Models
{
    public class PagoEntity
    {
        public string PagoId { get; set; }
        public string MercadoPagoId { get; set; } // ID del pago en Mercado Pago

        public string Folio { get; set; } // Número de orden único

        public decimal MontoTotal { get; set; }

        public string Moneda { get; set; }


        public string Estado { get; set; } // approved, pending, rejected


        public string MetodoPago { get; set; } // credit_card, debit_card, etc.


        public string UltimosDigitos { get; set; } // Últimos 4 dígitos de tarjeta

        public DateTime FechaPago { get; set; }


        public string EmailCliente { get; set; }

        public string NombreCliente { get; set; }

        public string DireccionEnvio { get; set; }

    }
}