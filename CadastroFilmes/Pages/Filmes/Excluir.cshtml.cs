using CadastroFilmes.Models;
using CadastroFilmes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CadastroFilmes.Pages.Filmes
{
    public class ExcluirModel : PageModel
    {
        private readonly FilmeServiceTXT _filmeService;
        public ExcluirModel(FilmeServiceTXT filmeService)
        {
            _filmeService = filmeService;
        }
        public Filme? filme { get; set; }
        public IActionResult OnGet(int id)
        {
            filme = _filmeService.ObterPorId(id);
            if (filme == null)
            {
                TempData["Mensagem"] = "Filme não encontrado.";
                TempData["MensagemTipo"] = "danger";
                RedirectToPage("Index");
            }
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var ok = _filmeService.DeletarFilme(id);
            if (ok)
            {
                TempData["Mensagem"] = "Filme excluído com sucesso.";
                TempData["MensagemTipo"] = "success";
            }
            else
            {
                TempData["Mensagem"] = "Erro ao excluir o filme.";
                TempData["MensagemTipo"] = "danger";
            }
            return RedirectToPage("Index");
        }
    }
}
