using System.Globalization;
using Pizzaria.Models;

namespace Pizzaria.Infra
{
    public static class Formatacao
    {
        private static readonly CultureInfo Brasil = new("pt-BR");
        private static readonly TimeZoneInfo Fuso = ObterFuso();

        public static string Moeda(this decimal valor) => valor.ToString("C", Brasil);
        public static string Moeda(this decimal? valor) => (valor ?? 0).Moeda();

        /// <summary>As datas são gravadas em UTC e exibidas no horário de Brasília.</summary>
        public static string DataHora(this DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuso)
                .ToString("dd/MM/yyyy HH:mm", Brasil);

        public static string Texto(this StatusPedido status) => status switch
        {
            StatusPedido.Recebido => "Recebido",
            StatusPedido.EmPreparo => "Em Preparo",
            StatusPedido.SaiuParaEntrega => "Saiu para Entrega",
            StatusPedido.Entregue => "Entregue",
            StatusPedido.Cancelado => "Cancelado",
            _ => status.ToString()
        };

        public static string Cor(this StatusPedido status) => status switch
        {
            StatusPedido.Recebido => "bg-primary",
            StatusPedido.EmPreparo => "bg-warning text-dark",
            StatusPedido.SaiuParaEntrega => "bg-info text-dark",
            StatusPedido.Entregue => "bg-success",
            _ => "bg-secondary"
        };

        public static string Texto(this FormaPagamento forma) => forma switch
        {
            FormaPagamento.Pix => "Pix",
            FormaPagamento.Dinheiro => "Dinheiro",
            FormaPagamento.CartaoCredito => "Cartão de Crédito",
            FormaPagamento.CartaoDebito => "Cartão de Débito",
            _ => forma.ToString()
        };

        private static TimeZoneInfo ObterFuso()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.CreateCustomTimeZone("BRT", TimeSpan.FromHours(-3), "Brasília", "Brasília");
            }
        }
    }
}
