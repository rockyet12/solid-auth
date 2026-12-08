namespace SolidAuth.Contracts;

/// <summary>
/// Cuerpo de error uniforme de la API. No revela detalles internos:
/// solo un código estable y un mensaje apto para el usuario final.
/// </summary>
public sealed record ApiError(string Code, string Message);
