using System.Collections.Generic;

namespace PrjFinanceiro.Models
{
    public class RegraDensidadeSuldeste : IRegraEscore
    {
        public int CalcularPontuacao(Cliente cliente, ContaBancaria conta)
        {
            if (cliente == null) 
            { 
                return 0;
            
            }
            var estados = new List<string> {"SP" ,"RJ" ,"ES","MG" };
            if (estados.Contains(cliente.EstadoUF))
            {
                return 50;
            }
            return 0;
        }
    }
}
