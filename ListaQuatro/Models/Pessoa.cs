using System.ComponentModel.DataAnnotations;

namespace ListaQuatro.Models
{
    public class Pessoa
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve conter 11 dígitos.")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "O peso é obrigatório.")]
        [Range(1, 500, ErrorMessage = "O peso deve estar entre 1 e 500 kg.")]
        public double Peso { get; set; }

        [Required(ErrorMessage = "A altura é obrigatória.")]
        [Range(0.5, 3.0, ErrorMessage = "A altura deve estar entre 0.5m e 3.0m.")]
        public double Altura { get; set; }

        public double CalcularImc()
        {
            return Math.Round(Peso / (Altura * Altura), 2);
        }
    }
}