using CadastroFilmes.Models;

namespace CadastroFilmes.Services
{
    public class FilmeServiceTXT
    {
        private readonly string caminho = "filmes.txt";

        public List<Filme> CarregarFilmes()
        {
            var Filmes = new List<Filme>();
            if (System.IO.File.Exists(caminho))
            {
                var linhas = System.IO.File.ReadAllLines(caminho);
                foreach (var linha in linhas)
                {
                    var partes = linha.Split(';');

                    Filme filme = new Filme
                    {
                        Id = int.Parse(partes[0]),
                        Titulo = partes[1],
                        Ano = int.Parse(partes[2])
                    };
                    Filmes.Add(filme);
                }
            }
            else
            {
                // Se o arquivo não existir, cria um novo arquivo vazio
                System.IO.File.Create(caminho).Close();
            }
            return Filmes;
        }

        public void SalvarFilmes(List<Filme> filmes)
        {
            var linhas = new List<string>();
            foreach (var filme in filmes)
            {
                linhas.Add(filme.Id + ";" + filme.Titulo + ";" + filme.Ano);
            }
            System.IO.File.WriteAllLines(caminho, linhas);

        }

        public void AdicionarFilme(Filme novoFilme)
        {
            //carregar a lista de filmes
            var filmes = CarregarFilmes();
            //adicionar o novo filme à lista
            filmes.Add(novoFilme);
            //gravar no arquivo a lista atualizada
            SalvarFilmes(filmes);
        }

        public bool AtualizarFilme(Filme filmeAtualizado)
        {
            var filmes = CarregarFilmes();
            var idx = filmes.FindIndex(f => f.Id == filmeAtualizado.Id);
            if (idx < 0) return false;

            // Mantém o Id e atualiza os demais campos
            filmes[idx].Titulo = filmeAtualizado.Titulo;
            filmes[idx].Ano = filmeAtualizado.Ano;

            SalvarFilmes(filmes);
            return true;
        }

        public bool DeletarFilme(int id)
        {
            var filmes = CarregarFilmes();
            var removido = filmes.RemoveAll(f => f.Id == id);
            if (removido > 0)
            {
                SalvarFilmes(filmes);
                return true;
            }
            return false;
        }

        public Filme? ObterPorId(int id)
        {
            var filme = CarregarFilmes().FirstOrDefault(f => f.Id == id);
            return filme;
        }
    }
}
