using Microsoft.EntityFrameworkCore;
using IAJURIDICA_BackendDef.Models;

namespace IAJURIDICA_BackendDef.Models
{
    public class LegalAIDbContext : DbContext
    {
        public LegalAIDbContext(DbContextOptions<LegalAIDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<UsuarioRol> UsuarioRoles { get; set; }
        public DbSet<Contrato> Contratos { get; set; }
        public DbSet<VersionContrato> VersionesContrato { get; set; }
        public DbSet<Clausula> Clausulas { get; set; }
        public DbSet<EmbeddingClausula> EmbeddingsClausula { get; set; }
        public DbSet<Jurisdiccion> Jurisdicciones { get; set; }
        public DbSet<Ley> Leyes { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<VersionArticulo> VersionesArticulo { get; set; }
        public DbSet<EmbeddingArticulo> EmbeddingsArticulo { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }
        public DbSet<CitaRespuesta> CitasRespuesta { get; set; }
        public DbSet<Plantilla> Plantillas { get; set; }
        public DbSet<PreguntaPlantilla> PreguntasPlantilla { get; set; }
        public DbSet<DocumentoGenerado> DocumentosGenerados { get; set; }
        public DbSet<Caso> Casos { get; set; }
        public DbSet<DocumentoCaso> DocumentosCaso { get; set; }
        public DbSet<Recordatorio> Recordatorios { get; set; }
        public DbSet<Consentimiento> Consentimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración adicional si es necesaria
        }
    }
}
