using System.ComponentModel.DataAnnotations;

public class Projeto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(100, ErrorMessage = "Máximo de 100 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Sigla é obrigatória")]
    [RegularExpression(@"^\S*$", ErrorMessage = "Sigla não pode conter espaços")]
    public string Sigla { get; set; }

    [Required]
    [Range(2000, 3000)]
    public int Ano { get; set; }

    [Required]
    public StatusProjeto Status { get; set; }
}