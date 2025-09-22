using ListaQuatro.Models;
using ListaQuatro.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ListaQuatro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoaController : ControllerBase
    {
        private readonly IPessoaRepository _pessoaRepository;

        public PessoaController(IPessoaRepository pessoaRepository)
        {
            _pessoaRepository = pessoaRepository;
        }

        [HttpGet("ObterTodos")]
        public ActionResult<List<Pessoa>> ObterTodos()
        {
            return Ok(_pessoaRepository.ObterTodos());
        }

        [HttpGet("ObterPorCpf/{cpf}")]
        public ActionResult<Pessoa> ObterPorCpf(string cpf)
        {
            var pessoa = _pessoaRepository.ObterPorCpf(cpf);
            if (pessoa == null) return NotFound("Pessoa não encontrada.");
            return Ok(pessoa);
        }

        [HttpGet("ObterPorNome/{nome}")]
        public ActionResult<List<Pessoa>> ObterPorNome(string nome)
        {
            var pessoas = _pessoaRepository.ObterPorNome(nome);
            if (pessoas == null || !pessoas.Any()) return NotFound("Nenhuma pessoa encontrada com esse nome.");
            return Ok(pessoas);
        }

        [HttpGet("ObterComImcBom")]
        public ActionResult<List<Pessoa>> ObterComImcBom()
        {
            var pessoas = _pessoaRepository.ObterComImcBom();
            if (pessoas == null || !pessoas.Any()) return NotFound("Nenhuma pessoa com IMC considerado bom foi encontrada.");
            return Ok(pessoas);
        }
    }
}