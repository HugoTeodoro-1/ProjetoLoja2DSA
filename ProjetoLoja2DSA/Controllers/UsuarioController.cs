//IMPORTA AS BIBLIOTECAS QUE SERÃO UTILIZADAS NO PROJETO

using Microsoft.AspNetCore.Mvc;
using ProjetoLoja2DSA.Repositorio;

//DEFINE O NOME E ONDE A CLASSE USUARIOCONTROLLER ESTÁ LOCALIZADA
//NAMESPACE AJUDA A ORGANIZAR O CÓDIGO E EVITAR CONFLITOS
namespace ProjetoLoja2DSA.Controllers
{
    //CLASSE USUARIO CONTROLLER QUE ESTÁ HERDANDO DA CLASSE CONTROLLER
    public class UsuarioController : Controller
    {
        //DECLARA A VARIAVEL PRIVADA  E SOMENTE LEITURA DO TIPO USUARIOREPOSITORIO
        //INSTANCIA O USUARIOCONTROLLER PARA SER ATRIBUIDO NO CONSTRUTOR E INTERAJIR COM OS DADOS
        private readonly UsuarioRepositorio _usuarioRepositorio;

        //DEFINE O CONSTRUTOR DA CLASSE USUARIOCONTROLLER 
        //RECEBE A INSTANCIA DE USUARIOREPOSITORIO  COM PARAMETROS
        public UsuarioController(UsuarioRepositorio usuarioRepositorio)
        {
            //O CONSTRUTOR É CHAMADO QUANDO UMA NOVA INSTANCIA É CRIADA
            _usuarioRepositorio = usuarioRepositorio;
        }
        [HttpGet]
        //INTERFACE QUE REPRESENTA O RESULTADO DA PÁGINA
        public IActionResult login()
        {
            //RETORNA A PAGINA INDEX
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            var usuario = _usuarioRepositorio.ObterUsuario(email);

            if (usuario != null && usuario.senha != senha)
            {
                return RedirectToAction("Index", "Cliente");
            }
            ModelState.AddModelError("", "Email / senha Inválidos");


            //RETORNA A PAGINA INDEX
            return View();
        }

    }
}
