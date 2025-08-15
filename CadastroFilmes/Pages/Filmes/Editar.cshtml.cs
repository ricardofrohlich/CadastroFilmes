using CadastroFilmes.Models;
using CadastroFilmes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CadastroFilmes.Pages.Filmes
{
    public class EditarModel : PageModel
    {
        private readonly FilmeServiceTXT _filmeServiceTXT;

        public EditarModel(FilmeServiceTXT filmeServiceTXT)
        {
            _filmeServiceTXT = filmeServiceTXT;
        }

        [BindProperty]
        public Filme filme { get; set; } = new Filme();

        public IActionResult OnGet(int id)
        {
            var existente = _filmeServiceTXT.ObterPorId(id);
            if (existente == null)
            {
                TempData["Mensagem"] = "Filme não encontrado.";
                TempData["MensagemTipo"] = "danger";
                return RedirectToPage("Index");
            }

            filme = existente; // preenche o form
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            var ok = _filmeServiceTXT.AtualizarFilme(filme);
            TempData["Mensagem"] = ok ? "Filme atualizado com sucesso!" : "Filme não encontrado para atualização.";
            TempData["MensagemTipo"] = ok ? "success" : "danger";
            return RedirectToPage("Index");

        }
    }
}
