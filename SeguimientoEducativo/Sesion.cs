namespace SeguimientoEducativo
{
                 
                                                                   
                                                                    
                                              
                  
    public static class Sesion
    {
        public static int IdDocente { get; set; }
        public static string NombreDocente { get; set; }
        public static bool EsAdmin { get; set; }

        public static bool HayDocente => IdDocente > 0;
    }
}
