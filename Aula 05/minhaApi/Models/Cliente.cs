using System.ComponentModel.DataAnnotations;
using minhaApi.Validations;

namespace minhaApi.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "A idade não pode ser negativa")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório")]
        [CpfValidation(ErrorMessage = "CPF inválido")]
        public string Cpf { get; set; } = string.Empty;
    }
}