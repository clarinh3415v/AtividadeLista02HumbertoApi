using AtividadeLista02HumbertoApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AtividadeLista02HumbertoApi.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
       

       [HttpPost("imc")]
        public IActionResult CalcularIMC([FromQuery] Pessoa pessoa)
        {
            if (pessoa.Altura <= 0 || pessoa.Peso <= 0)
        {
            return BadRequest("Altura e peso devem ser maiores que zero.");
        }

            double imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);
            return Ok(new { IMC = imc });
        }

        [HttpGet("situacao")]
        public IActionResult ObterSituacao([FromQuery] AtividadeLista02HumbertoApi.Models.Pessoa pessoa)
        {
        double imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);
        string situacao;

        if (imc < 18.5)
        {
        situacao = "Abaixo do peso";
        }
        else if (imc < 24.9)
        {
        situacao = "Peso normal";
        }
        else if (imc < 29.9)
        {
        situacao = "Sobrepeso";
        }
        else
        {
        situacao = "Obesidade";
        }

    return Ok(new { IMC = imc, Situacao = situacao });
    
    }

        IActionResult Ok(object value)
        {
            throw new NotImplementedException();
        }
    }
}