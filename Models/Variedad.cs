namespace EmpaqueRosasApp.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Color { get; set; }
        public int LongitudMinCm { get; set; }
        public int LongitudMaxCm { get; set; }

        public string Rango
        {
            get { return LongitudMinCm + " - " + LongitudMaxCm + " cm"; }
        }

        public string NombreCompleto
        {
            get { return Nombre + " (" + Color + ", " + Rango + ")"; }
        }
    }
}
