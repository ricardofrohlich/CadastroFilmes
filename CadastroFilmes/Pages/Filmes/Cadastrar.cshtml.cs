using CadastroFilmes.Models;
using CadastroFilmes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CadastroFilmes.Pages.Filmes
{
    public class CadastrarModel : PageModel
    {
        [BindProperty]
        public Filme filme { get; set; } = new Filme();
        private readonly FilmeServiceTXT _filmeService;
        public CadastrarModel(FilmeServiceTXT filmeService)
        {
            _filmeService = filmeService;
        }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                _filmeService.AdicionarFilme(filme);
                TempData["Mensagem"] = "Filme cadastrado com sucesso!";
                TempData["MensagemTipo"] = "success"; // success, error, warning, info
                return RedirectToPage("Index");
            }
            return Page();
        }
    }
}
