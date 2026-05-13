document.addEventListener("submit", function (event) {
    if (!event.target.classList.contains("form-inativar")) {
        return;
    }

    if (!confirm("Confirma a inativacao deste registro?")) {
        event.preventDefault();
    }
});

function configurarValidacaoPtBr() {
    if (!window.jQuery || !window.jQuery.validator) {
        return;
    }

    $("[data-val-number]").attr("data-val-number", "Informe um numero valido.");

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || /^-?\d+([.,]\d+)?$/.test(value);
    };

    $.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) {
            return true;
        }

        const normalizado = String(value).replace(/\./g, "").replace(",", ".");
        const minimo = Number(String(param[0]).replace(/\./g, "").replace(",", "."));
        const maximo = Number(String(param[1]).replace(/\./g, "").replace(",", "."));
        const numero = Number(normalizado);
        return numero >= minimo && numero <= maximo;
    };

    $.extend($.validator.messages, {
        number: "Informe um numero valido.",
        required: "Este campo e obrigatorio.",
        range: $.validator.format("Informe um valor entre {0} e {1}."),
        min: $.validator.format("Informe um valor maior ou igual a {0}."),
        max: $.validator.format("Informe um valor menor ou igual a {0}."),
        maxlength: $.validator.format("Informe no maximo {0} caracteres.")
    });

    $("form").each(function () {
        const validator = $(this).data("validator");
        if (validator) {
            validator.settings.messages = $.extend(true, validator.settings.messages, $.validator.messages);

            Object.keys(validator.settings.messages).forEach(function (campo) {
                if (validator.settings.messages[campo] && validator.settings.messages[campo].number) {
                    validator.settings.messages[campo].number = "Informe um numero valido.";
                }
            });
        }
    });
}

document.addEventListener("DOMContentLoaded", configurarValidacaoPtBr);
