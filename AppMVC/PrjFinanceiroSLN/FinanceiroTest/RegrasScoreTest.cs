using PrjFinanceiro.Models;
using PrjFinanceiro.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceiroTest
{
    public class RegrasScoreTest
    {
        [Fact]
        public void RegraSaldoMinimo_DeveSubtrair30Pontos_QuandoSaldoForMenorQue100()
        {
            // Arrange
            var regra = new RegraSaldoMinimo();
            var cliente = new Cliente { Nome = "Teste" };
            var conta = new ContaBancaria { Saldo = 50m }; // Saldo < 100

            // Act
            int resultado = regra.CalcularPontuacao(cliente, conta);

            // Assert
            Assert.Equal(-30, resultado);
        }
        [Fact]
        public void RegraDensidadeSuldesteRetorna()
        {
            var regra = new RegraDensidadeSuldeste();
            var cliente = new Cliente { Nome = "hudson", EstadoUF = "SP" };

            int resultado = regra.CalcularPontuacao(cliente,null);

            Assert.Equal(50, resultado);
        }
        [Fact]
        public void RegraDensidadeSuldeste_SemEstadoRetornaA0()
        {
            var regra = new RegraDensidadeSuldeste();
            var cliente = new Cliente { Nome = "hudson" };

            int resultado = regra.CalcularPontuacao(cliente, null);

            Assert.Equal(0, resultado);
        }
        [Fact]
        public void RegraDensidadeSuldesteEstadoDiferenteRetornaA0()
        {
            var regra = new RegraDensidadeSuldeste();
            var cliente = new Cliente { Nome = "hudson" ,EstadoUF = "SE" };

            int resultado = regra.CalcularPontuacao(cliente, null);

            Assert.Equal(0, resultado);
        }
        [Fact]
        public void RegraDensidadeSuldeste_semClienteRetornaA0()
        {
            var regra = new RegraDensidadeSuldeste();

            int resultado = regra.CalcularPontuacao(null, null);

            Assert.Equal(0, resultado);
        }
    }
}
