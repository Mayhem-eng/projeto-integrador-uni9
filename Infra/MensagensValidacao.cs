using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Pizzaria.Infra
{
    /// <summary>Traduz as mensagens automáticas do MVC (valores que não puderam ser convertidos).</summary>
    public static class MensagensValidacao
    {
        public static void UsarPortugues(this DefaultModelBindingMessageProvider mensagens)
        {
            mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido.");
            mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' é inválido para {campo}.");
            mensagens.SetValueMustNotBeNullAccessor(_ => "Preencha este campo.");
            mensagens.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
            mensagens.SetUnknownValueIsInvalidAccessor(campo => $"Valor inválido para {campo}.");
            mensagens.SetMissingBindRequiredValueAccessor(campo => $"Informe o campo {campo}.");
            mensagens.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido.");
            mensagens.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Valor inválido.");
            mensagens.SetNonPropertyValueMustBeANumberAccessor(() => "O valor deve ser um número.");
        }
    }
}
