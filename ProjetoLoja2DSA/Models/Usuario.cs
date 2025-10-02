using System.Net;

namespace ProjetoLoja2DSA.Models
{
    public class Usuario
    {
        //acessores realizando o encapsulmento dos dados
        public int Id { get; set; }
        public string ?Nome { get; set; }
        public string ?Email { get; set; }
        public string ?Senha { get; set; }
    }
}
