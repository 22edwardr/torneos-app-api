using APIMapping.Local.Pocos;
using Enums;
using IdentityEntities;

namespace ServicesContracts;

public interface ICargueCompeticionService
{
    public Task<ApiLocal> Iniciar(ProveedorMarcadoresEnum proveedorMarcadores,List<Usuario> usuarios, Dictionary<string,string>? opciones = null);
    public Task<ApiLocal> Actualizar(ProveedorMarcadoresEnum proveedorMarcadores,Dictionary<string,string>? opciones = null);
}