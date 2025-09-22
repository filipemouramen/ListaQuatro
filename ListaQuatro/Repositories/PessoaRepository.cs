using ListaQuatro.Models;

namespace ListaQuatro.Repositories
{
    public class PessoaRepository : IPessoaRepository
    {
        private static List<Pessoa> _pessoas = new List<Pessoa>();

        public void Adicionar(Pessoa pessoa)
        {
            _pessoas.Add(pessoa);
        }

        public void Atualizar(string cpf, Pessoa pessoa)
        {
            var pessoaExistente = _pessoas.FirstOrDefault(p => p.Cpf == cpf);
            if (pessoaExistente != null)
            {
                pessoaExistente.Nome = pessoa.Nome;
                pessoaExistente.Peso = pessoa.Peso;
                pessoaExistente.Altura = pessoa.Altura;
            }
        }

        public void Deletar(string cpf)
        {
            var pessoa = _pessoas.FirstOrDefault(p => p.Cpf == cpf);
            if (pessoa != null)
            {
                _pessoas.Remove(pessoa);
            }
        }
        public Pessoa ObterPorCpf(string cpf)
        {
            return _pessoas.FirstOrDefault(p => p.Cpf == cpf);
        }

        public List<Pessoa> ObterPorNome(string nome)
        {
            return _pessoas
                .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Pessoa> ObterComImcBom()
        {
            return _pessoas
                .Where(p => p.CalcularImc() >= 18 && p.CalcularImc() <= 24)
                .ToList();
        }
        public List<Pessoa> ObterTodos()
        {
            return _pessoas;
        }
    }
}