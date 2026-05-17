using System.ComponentModel.DataAnnotations;

namespace Academico.Models;

public class Professor
{
    public int ProfessorID { get; set; }

    [Required(ErrorMessage = "Informe o nome do professor.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [Display(Name = "Data de nascimento")]
    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }

    [Required(ErrorMessage = "Informe a titulação.")]
    [Display(Name = "Titulação")]
    public string Titulacao { get; set; } = string.Empty;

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
