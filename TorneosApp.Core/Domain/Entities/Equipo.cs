using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class Equipo : IEquatable<Equipo>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set;}
    [StringLength(50)]
    public required string Nombre { get; set;}
    [StringLength(200)]
    public string? Crest {get; set;}

    public override bool Equals(object? obj)
    {
        return Equals(obj as Equipo);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }

    public bool Equals(Equipo? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this,other)) return true;

        return Id == other.Id;
    }
}

