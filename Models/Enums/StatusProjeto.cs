using System.ComponentModel.DataAnnotations;

public enum StatusProjeto
{
    [Display(Name = "Em Desenvolvimento")]
    EmDesenvolvimento,

    [Display(Name = "Em Condições de Defesa")]
    EmCondicoesDeDefesa,

    [Display(Name = "Completo Sem Implantar")]
    CompletoSemImplantar,

    [Display(Name = "Implantado")]
    Implantado
}