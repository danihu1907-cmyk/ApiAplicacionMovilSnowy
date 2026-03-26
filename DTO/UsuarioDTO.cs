namespace AReyes.DTO
{
    public class UsuarioDTO
    {
        public string NombreUsuario { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public string? Contrasena{ get; set; }
        public string Rol { get; set; }
    }
}
