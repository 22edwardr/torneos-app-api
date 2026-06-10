using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Competicion
{
    public long Id { get; set;}
    public required int Season {get; set;}
    [StringLength(50)]
    public required string Nombre {get; set;}
    [StringLength(50)]
    public required string ProveedorMarcadores {get; set;}
    public bool Activo {get;set;}
    public int PuntosPorResultado {get; set;} = 0;
    public int PuntosPorDiferenciaGol {get; set;} = 0;
    public int PuntosPorResultadoExacto {get; set;} = 0;
    public int PuntosPorCampeon {get; set;} = 0;
    public long? IdEquipoCampeon {get; set;}
    public Guid? IdUsuarioCampeon {get; set;}
    
}