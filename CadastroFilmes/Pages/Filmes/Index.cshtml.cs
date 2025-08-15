using CadastroFilmes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CadastroFilmes.Pages.Filmes
{
    public class IndexModel : PageModel
    {
        public List<Filme> filmes { get; set; } = new List<Filme>();
        private readonly Services.FilmeServiceTXT _filmeService;
        public IndexModel(Services.FilmeServiceTXT filmeService)
        {
            _filmeService = filmeService;
        }

        public void OnGet()
        {
            filmes = _filmeService.CarregarFilmes();
        }
    }
}
