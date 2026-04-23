using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace minhaApi.Validations
{
    public class CpfValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            var input = value?.ToString();
            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult("O CPF é obrigatório.");

            var cpf = input.Replace(".", "").Replace("-", "");

            if (!Regex.IsMatch(cpf, @"^\d{11}$"))
                return new ValidationResult("CPF deve conter 11 dígitos numéricos.");

            if (IsCpfInvalido(cpf))
                return new ValidationResult("CPF inválido.");

            return ValidationResult.Success!;
        }

        private bool IsCpfInvalido(string cpf)
        {
            if (new string(cpf[0], cpf.Length) == cpf)
                return true;

            int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += (tempCpf[i] - '0') * multiplicador1[i];

            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            string digito = resto.ToString();
            tempCpf += digito;

            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += (tempCpf[i] - '0') * multiplicador2[i];

            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            digito += resto.ToString();

            return !cpf.EndsWith(digito);
        }
    }
}