namespace EmpaqueRosasApp.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string TipoCaja { get; set; }
        public string CodigoEtiqueta { get; set; }
        public string Estado { get; set; }
        public string FechaCierre { get; set; }
        public string MotivoReapertura { get; set; }

        public int MaximoBonches
        {
            get
            {
                if (TipoCaja == "QB")
                    return 4;
                return 8;
            }
        }

        public string Titulo
        {
            get { return CodigoEtiqueta + " - " + TipoCaja; }
        }

        public string EstadoTexto
        {
            get
            {
                if (Estado == "Cerrada")
                    return "Cerrada el " + FechaCierre;
                return "Armando";
            }
        }

        public Color EstadoColor
        {
            get
            {
                if (Estado == "Cerrada")
                    return Color.FromArgb("#A88BC4");
                return Color.FromArgb("#C27A92");
            }
        }
    }
}
