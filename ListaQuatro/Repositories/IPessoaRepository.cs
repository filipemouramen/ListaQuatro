using ListaQuatro.Models;

namespace ListaQuatro.Repositories
{
    public interface IPessoaRepository
    {
        List<Pessoa> ObterTodos();
        Pessoa ObterPorCpf(string cpf);
        List<Pessoa> ObterPorNome(string nome);
        List<Pessoa> ObterComImcBom();
        void Adicionar(Pessoa pessoa);
        void Atualizar(string cpf, Pessoa pessoa);
        void Deletar(string cpf);
    }
}