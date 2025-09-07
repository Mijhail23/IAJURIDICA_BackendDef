using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAJURIDICA_BackendDef.Models
{
    public class Cliente
    {
        [Key]
        public int idCliente { get; set; }
        [Required]
        public string nombre { get; set; }
        public DateTime fechaCreacion { get; set; }
        public ICollection<Usuario> Usuarios { get; set; }
        public ICollection<Contrato> Contratos { get; set; }
        public ICollection<Consulta> Consultas { get; set; }
        public ICollection<Caso> Casos { get; set; }
        public ICollection<DocumentoGenerado> DocumentosGenerados { get; set; }
        public ICollection<Consentimiento> Consentimientos { get; set; }
    }

    public class Usuario
    {
        [Key]
        public int idUsuario { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [Required]
        public string correo { get; set; }
        [Required]
        public string nombre { get; set; }
        [Required]
        public string hashContrasena { get; set; }
        public DateTime fechaCreacion { get; set; }
        public bool activo { get; set; }
        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
        public ICollection<Consulta> Consultas { get; set; }
        public ICollection<Caso> CasosResponsable { get; set; }
        public ICollection<DocumentoGenerado> DocumentosGenerados { get; set; }
        public ICollection<Consentimiento> Consentimientos { get; set; }
    }

    public class Rol
    {
        [Key]
        public int idRol { get; set; }
        [Required]
        public string nombre { get; set; }
        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
    }

    public class UsuarioRol
    {
        [Key]
        public int idUsuarioRol { get; set; }
        [ForeignKey("Usuario")]
        public int idUsuario { get; set; }
        public Usuario Usuario { get; set; }
        [ForeignKey("Rol")]
        public int idRol { get; set; }
        public Rol Rol { get; set; }
    }

    public class Contrato
    {
        [Key]
        public int idContrato { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [Required]
        public string titulo { get; set; }
        [Required]
        public string creadoPor { get; set; }
        public DateTime fechaCreacion { get; set; }
        public ICollection<VersionContrato> Versiones { get; set; }
    }

    public class VersionContrato
    {
        [Key]
        public int idVersion { get; set; }
        [ForeignKey("Contrato")]
        public int idContrato { get; set; }
        public Contrato Contrato { get; set; }
        public int numeroVersion { get; set; }
        public string rutaArchivo { get; set; }
        public string hashArchivo { get; set; }
        public bool esActual { get; set; }
        public DateTime fechaSubida { get; set; }
        public ICollection<Clausula> Clausulas { get; set; }
    }

    public class Clausula
    {
        [Key]
        public int idClausula { get; set; }
        [ForeignKey("VersionContrato")]
        public int idVersion { get; set; }
        public VersionContrato VersionContrato { get; set; }
        public int numeroClausula { get; set; }
        public int numeroPagina { get; set; }
        public string texto { get; set; }
        public string etiquetaRiesgo { get; set; }
        public bool esAmbiguo { get; set; }
        public EmbeddingClausula Embedding { get; set; }
    }

    public class EmbeddingClausula
    {
        [Key, ForeignKey("Clausula")]
        public int idClausula { get; set; }
        public byte[] vector { get; set; }
        public int dimension { get; set; }
        public Clausula Clausula { get; set; }
    }

    public class Jurisdiccion
    {
        [Key]
        public int idJurisdiccion { get; set; }
        public string codigoPais { get; set; }
        public string region { get; set; }
        public string nombre { get; set; }
        public ICollection<Ley> Leyes { get; set; }
        public ICollection<Plantilla> Plantillas { get; set; }
    }

    public class Ley
    {
        [Key]
        public int idLey { get; set; }
        [ForeignKey("Jurisdiccion")]
        public int idJurisdiccion { get; set; }
        public Jurisdiccion Jurisdiccion { get; set; }
        public string codigo { get; set; }
        public string titulo { get; set; }
        public string categoria { get; set; }
        public ICollection<Articulo> Articulos { get; set; }
    }

    public class Articulo
    {
        [Key]
        public int idArticulo { get; set; }
        [ForeignKey("Ley")]
        public int idLey { get; set; }
        public Ley Ley { get; set; }
        public int numero { get; set; }
        public string encabezado { get; set; }
        public ICollection<VersionArticulo> Versiones { get; set; }
    }

    public class VersionArticulo
    {
        [Key]
        public int idVersionArticulo { get; set; }
        [ForeignKey("Articulo")]
        public int idArticulo { get; set; }
        public Articulo Articulo { get; set; }
        public int numeroVersion { get; set; }
        public string texto { get; set; }
        public string urlFuente { get; set; }
        public DateTime vigenteDesde { get; set; }
        public DateTime? vigenteHasta { get; set; }
        public bool esActual { get; set; }
        public EmbeddingArticulo Embedding { get; set; }
    }

    public class EmbeddingArticulo
    {
        [Key, ForeignKey("VersionArticulo")]
        public int idVersionArticulo { get; set; }
        public byte[] vector { get; set; }
        public int dimension { get; set; }
        public VersionArticulo VersionArticulo { get; set; }
    }

    public class Consulta
    {
        [Key]
        public int idConsulta { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [ForeignKey("Usuario")]
        public int idUsuario { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime fechaConsulta { get; set; }
        public string textoPregunta { get; set; }
        public ICollection<Respuesta> Respuestas { get; set; }
    }

    public class Respuesta
    {
        [Key]
        public int idRespuesta { get; set; }
        [ForeignKey("Consulta")]
        public int idConsulta { get; set; }
        public Consulta Consulta { get; set; }
        public string textoRespuesta { get; set; }
        public DateTime fechaCreacion { get; set; }
        public bool tieneRiesgo { get; set; }
        public ICollection<CitaRespuesta> Citas { get; set; }
    }

    public class CitaRespuesta
    {
        [Key]
        public int idCita { get; set; }
        [ForeignKey("Respuesta")]
        public int idRespuesta { get; set; }
        public Respuesta Respuesta { get; set; }
        public string tipoFuente { get; set; }
        public int idFuente { get; set; }
        public double puntaje { get; set; }
    }

    public class Plantilla
    {
        [Key]
        public int idPlantilla { get; set; }
        public string nombre { get; set; }
        public string categoria { get; set; }
        [ForeignKey("Jurisdiccion")]
        public int idJurisdiccion { get; set; }
        public Jurisdiccion Jurisdiccion { get; set; }
        public int numeroVersion { get; set; }
        public string cuerpo { get; set; }
        public bool activa { get; set; }
        public ICollection<PreguntaPlantilla> Preguntas { get; set; }
        public ICollection<DocumentoGenerado> DocumentosGenerados { get; set; }
    }

    public class PreguntaPlantilla
    {
        [Key]
        public int idPregunta { get; set; }
        [ForeignKey("Plantilla")]
        public int idPlantilla { get; set; }
        public Plantilla Plantilla { get; set; }
        public string enunciado { get; set; }
        public string nombreVariable { get; set; }
        public string tipoDato { get; set; }
        public bool requerido { get; set; }
    }

    public class DocumentoGenerado
    {
        [Key]
        public int idDocumento { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [ForeignKey("Usuario")]
        public int idUsuario { get; set; }
        public Usuario Usuario { get; set; }
        [ForeignKey("Plantilla")]
        public int idPlantilla { get; set; }
        public Plantilla Plantilla { get; set; }
        public DateTime fechaCreacion { get; set; }
        public string rutaArchivo { get; set; }
        public string respuestasJson { get; set; }
    }

    public class Caso
    {
        [Key]
        public int idCaso { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [ForeignKey("Usuario")]
        public int idUsuarioResponsable { get; set; }
        public Usuario UsuarioResponsable { get; set; }
        public string titulo { get; set; }
        public string tipoAsunto { get; set; }
        public DateTime fechaApertura { get; set; }
        public string estado { get; set; }
        public ICollection<DocumentoCaso> Documentos { get; set; }
        public ICollection<Recordatorio> Recordatorios { get; set; }
    }

    public class DocumentoCaso
    {
        [Key]
        public int idDocumentoCaso { get; set; }
        [ForeignKey("Caso")]
        public int idCaso { get; set; }
        public Caso Caso { get; set; }
        public string tipoFuente { get; set; }
        public int idFuente { get; set; }
    }

    public class Recordatorio
    {
        [Key]
        public int idRecordatorio { get; set; }
        [ForeignKey("Caso")]
        public int idCaso { get; set; }
        public Caso Caso { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public string descripcion { get; set; }
        public DateTime fechaEnviado { get; set; }
    }

    public class Consentimiento
    {
        [Key]
        public int idConsentimiento { get; set; }
        [ForeignKey("Cliente")]
        public int idCliente { get; set; }
        public Cliente Cliente { get; set; }
        [ForeignKey("Usuario")]
        public int idUsuario { get; set; }
        public Usuario Usuario { get; set; }
        public string alcance { get; set; }
        public DateTime fechaOtorgado { get; set; }
        public DateTime? fechaRevocado { get; set; }
    }
}
