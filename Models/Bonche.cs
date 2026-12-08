namespace EmpaqueRosasApp.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; }
        public string Cosechador { get; set; }
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; }

        // Datos que vienen de otras tablas (JOIN)
        public string VariedadNombre { get; set; }
        public string CodigoEtiqueta { get; set; }
        public string Cliente { get; set; }

        public string Detalle
        {
            get { return "Bloque " + Bloque + " - " + Cosechador; }
        }

        public string Medidas
        {
            get { return LongitudCm + " cm - " + Tallos + " tallos"; }
        }

        public string EstadoTexto
        {
            get
            {
                if (Rechazado)
                    return "Rechazado: " + CausaRechazo;
                return "Aprobado";
            }
        }

        public Color EstadoColor
        {
            get
            {
                if (Rechazado)
                    return Color.FromArgb("#D9737F");
                return Color.FromArgb("#7FA88B");
            }
        }

        // Regla: 25 tallos, salvo los de 80 cm o más que tienen 20
        public static int CalcularTallos(int longitudCm)
        {
            if (longitudCm >= 80)
                return 20;
            return 25;
        }
    }
}
