using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Training.Utils;

[Table("contatti")] // nome della tabella reale
public class Contatti
{
    [Key] // <- questo definisce la chiave primaria
    public int Id { get; }
    public string? Nome { get; set; }
    public string? Telefono { get; set; }
}