document.addEventListener("DOMContentLoaded", function () {
    // Pede confirmação antes de ações sensíveis.
    document.querySelectorAll("form[data-confirmar]").forEach(function (form) {
        form.addEventListener("submit", function (evento) {
            if (!window.confirm(form.dataset.confirmar)) {
                evento.preventDefault();
            }
        });
    });

    // Evita envio duplicado (ex.: dois cliques em "Confirmar pedido").
    document.querySelectorAll("form.envio-unico").forEach(function (form) {
        form.addEventListener("submit", function (evento) {
            if (window.jQuery && window.jQuery.validator && !window.jQuery(form).valid()) {
                return;
            }
            if (form.dataset.enviado) {
                evento.preventDefault();
                return;
            }
            form.dataset.enviado = "1";
        });
    });
    window.addEventListener("pageshow", function () {
        document.querySelectorAll("form.envio-unico").forEach(function (form) {
            delete form.dataset.enviado;
        });
    });

    // Troco só aparece para pagamento em dinheiro.
    var forma = document.getElementById("FormaPagamento");
    var troco = document.getElementById("grupo-troco");
    if (forma && troco) {
        var alternar = function () {
            var dinheiro = forma.value === "Dinheiro";
            troco.hidden = !dinheiro;
            if (!dinheiro) {
                troco.querySelector("input").value = "";
            }
        };
        forma.addEventListener("change", function () {
            alternar();
            if (window.jQuery && window.jQuery.fn.valid) {
                window.jQuery(forma).valid();
            }
        });
        alternar();
    }
});
