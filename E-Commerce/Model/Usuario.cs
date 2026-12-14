namespace Model
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set;  } = string.Empty;
        public string Cargo = "Usuario";
      
        public Usuarios(string nome, string email, string senha)
        {
            
            Nome = nome;
            Email = email;
            Senha = senha;
            
        }
    }
}
