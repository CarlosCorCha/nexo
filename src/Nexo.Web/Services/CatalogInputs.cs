using System.ComponentModel.DataAnnotations;

namespace Nexo.Web.Services;

public sealed class OrganizationInput
{
    [Required(ErrorMessage = "Escribe el nombre de la organización.")]
    [StringLength(160, ErrorMessage = "El nombre admite hasta 160 caracteres.")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = "";
    public int Revision { get; set; }
}

public sealed class EmployeeInput
{
    [Range(1, long.MaxValue, ErrorMessage = "Selecciona una organización activa.")]
    [Display(Name = "Organización")]
    public long OrganizationId { get; set; }
    [Display(Name = "Departamento")]
    public long? DepartmentId { get; set; }
    [Required(ErrorMessage = "Escribe el código del empleado.")]
    [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,23}$", ErrorMessage = "Usa de 1 a 24 letras sin tildes, números, guiones o guiones bajos.")]
    [Display(Name = "Código")]
    public string Code { get; set; } = "";
    [Required(ErrorMessage = "Escribe el nombre del empleado.")]
    [StringLength(120, ErrorMessage = "El nombre admite hasta 120 caracteres.")]
    [Display(Name = "Nombre")]
    public string DisplayName { get; set; } = "";
    [Required(ErrorMessage = "Escribe el correo del empleado.")]
    [StringLength(160, ErrorMessage = "El correo admite hasta 160 caracteres.")]
    [EmailAddress(ErrorMessage = "Escribe una dirección de correo válida.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = "";
    public int Revision { get; set; }
}

public sealed class TeamInput
{
    [Range(1, long.MaxValue, ErrorMessage = "Selecciona una organización activa.")]
    [Display(Name = "Organización")]
    public long OrganizationId { get; set; }
    [Required(ErrorMessage = "Escribe el código del equipo.")]
    [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,23}$", ErrorMessage = "Usa de 1 a 24 letras sin tildes, números, guiones o guiones bajos.")]
    [Display(Name = "Código")]
    public string Code { get; set; } = "";
    [Required(ErrorMessage = "Escribe el nombre del equipo.")]
    [StringLength(120, ErrorMessage = "El nombre admite hasta 120 caracteres.")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = "";
    public int Revision { get; set; }
}

public sealed record CatalogError(string Field, string Message);
public sealed record CatalogResult(long? Id, IReadOnlyList<CatalogError> Errors, bool Conflict = false, bool Missing = false)
{
    public bool Succeeded => Errors.Count == 0 && !Missing;
    public static CatalogResult Success(long id) => new(id, []);
    public static CatalogResult Invalid(string message, string field = "") => new(null, [new(field, message)]);
    public static CatalogResult Stale() => new(null, [new("", "Este registro ha cambiado. Vuelve a abrirlo antes de guardar; tus cambios no se han aplicado.")], Conflict: true);
    public static CatalogResult NotFound() => new(null, [], Missing: true);
}
