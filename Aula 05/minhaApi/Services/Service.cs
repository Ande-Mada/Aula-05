using System.Collections.Generic;
using System.Linq;
using minhaApi.Models;
namespace minhaApi.Services
{
    public class ProdutoService
    {
        private List<Produto> _produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 350 },
            new Produto { Id = 2, Nome = "Smartphone", Preco = 150 },
        };

        public List<Produto> ObterTodos()
        {
            return _produtos;
        }

        public Produto? ObterporId(int id) => _produtos.FirstOrDefault(p => p.Id == id);

        public Produto Adicionar(Produto produto)
        {
            produto.Id = _produtos.Count + 1;
            _produtos.Add(produto);
            return produto;
        }

        public Produto? Atualizar(int id, Produto produtoAtualizado)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                produto.Nome = produtoAtualizado.Nome;
                produto.Preco = produtoAtualizado.Preco;
                return produto;
            }
            return null;
        }

        public bool Remover(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                _produtos.Remove(produto);
                return true;
            }
            return false;
        }
    }
}

