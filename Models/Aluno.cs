using System.ComponentModel.DataAnnotations;

namespace Academico.Models;

public class Aluno
{
    public int AlunoID { get; set; }

    [Required(ErrorMessage = "Informe o nome do aluno.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail do aluno.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o telefone.")]
    [Display(Name = "Telefone")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "Use um telefone válido. Ex.: (24) 99999-9999")]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o endereço.")]
    [Display(Name = "Endereço")]
    public string Endereco { get; set; } = string.Empty;

    [Display(Name = "Complemento")]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Informe o bairro.")]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o município.")]
    [Display(Name = "Município")]
    public string Municipio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a UF.")]
    [Display(Name = "UF")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "A UF deve conter 2 letras.")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o CEP.")]
    [Display(Name = "CEP")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Use um CEP válido. Ex.: 27210-080")]
    public string Cep { get; set; } = string.Empty;
}
