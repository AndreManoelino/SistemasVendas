namespace SistemaVendas.Models
{
    public class Cliente(string nome, string email, string telefone, string cidade, string bairro, string numeroCasa) : Pessoa(nome, email, telefone)
    {
        public string Cidade { get; private set; } = cidade;
        public string Bairro { get; private set; } = bairro;
        public string NumeroCasa { get; private set; } = numeroCasa;


        public void AtualizarEndereco(string cidade, string bairro, string numeroCasa)
        {
            Cidade = cidade;
            Bairro = bairro;
            NumeroCasa = numeroCasa;
        }
        public string ObeterEnderecoCompleto()
        {
            return $"{Bairro}, N° {NumeroCasa} - {Cidade}";
        }
    }
}