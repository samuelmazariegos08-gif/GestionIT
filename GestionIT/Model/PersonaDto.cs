using GestionIT.Data.Entities;

namespace GestionIT.Model;

public record PersonaDto(int Id, string NombreCompleto, string Correo, RolPersona Rol);
