using System.Collections.Generic;
using System.Linq;
using minhaApi.Models;

namespace minhaApi.Services
{
    public class ClienteService
    {
        private List<Cliente> _clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nome = "João", Email = "joao@email.com" },
            new Cliente { Id = 2, Nome = "Maria", Email = "maria@email.com" },
        };

        public List<Cliente> ObterTodos()
        {
            return _clientes;
        }

        public Cliente? ObterPorId(int id) => _clientes.FirstOrDefault(c => c.Id == id);

        public Cliente Adicionar(Cliente cliente)
        {
            cliente.Id = _clientes.Count + 1;
            _clientes.Add(cliente);
            return cliente;
        }

        public Cliente? Atualizar(int id, Cliente clienteAtualizado)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null)
            {
                cliente.Nome = clienteAtualizado.Nome;
                cliente.Email = clienteAtualizado.Email;
                return cliente;
            }
            return null;
        }

        public bool Remover(int id)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null)
            {
                _clientes.Remove(cliente);
                return true;
            }
            return false;
        }
    }
}