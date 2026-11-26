
using System.ComponentModel.DataAnnotations;

namespace ApiPets.Validations
{
    public class CpfValidation : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            string? cpf = value?.ToString();

            if (string.IsNullOrWhiteSpace(cpf))
                return true;

            if (cpf.Length != 11 || !cpf.All(char.IsDigit))
                return false;

            // Verifica se todos os números são iguais
            if (cpf.Distinct().Count() == 1)
                return false;

            int[] numeros = cpf.Select(c => int.Parse(c.ToString())).ToArray();

            // Calcula o primeiro dígito verificador
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += numeros[i] * (10 - i);

            int resto = soma % 11;
            int primeiroDigito = resto < 2 ? 0 : 11 - resto;

            if (numeros[9] != primeiroDigito)
                return false;

            // Calcula o segundo dígito verificador
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += numeros[i] * (11 - i);

            resto = soma % 11;
            int segundoDigito = resto < 2 ? 0 : 11 - resto;

            return numeros[10] == segundoDigito;
        }
    }

}
