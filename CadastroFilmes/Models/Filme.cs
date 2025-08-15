using System.ComponentModel.DataAnnotations;

namespace CadastroFilmes.Models
{
    public class Filme
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O título é obrigatório"), StringLength(100)]
        public string Titulo { get; set; }

        [Range(1888, 2025, ErrorMessage = "O ano deve estar entre 1888 e 2025")]
        public int? Ano { get; set; }
    }
}
