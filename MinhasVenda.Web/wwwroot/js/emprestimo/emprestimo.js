(function () {
    const parseDecimal = (value) => Number(String(value || "0").replace(/\./g, "").replace(",", ".")) || 0;
    const formatDecimal = (value) => value.toFixed(2).replace(".", ",");

    function atualizarValores() {
        const valorEmprestadoInput = document.querySelector(".js-valor-emprestado");
        const percentualInput = document.querySelector(".js-percentual-juros");
        const pagoInput = document.querySelector(".js-valor-pago");
        const jurosInput = document.querySelector(".js-valor-juros");
        const totalInput = document.querySelector(".js-total-juros");
        const restanteInput = document.querySelector(".js-valor-restante");

        if (!valorEmprestadoInput || !percentualInput || !pagoInput || !jurosInput || !totalInput || !restanteInput) {
            return;
        }

        const valorEmprestado = parseDecimal(valorEmprestadoInput.value);
        const percentual = parseDecimal(percentualInput.value);
        const juros = valorEmprestado * percentual / 100;
        const total = valorEmprestado + juros;
        const pago = Math.min(parseDecimal(pagoInput.value), total);

        jurosInput.value = formatDecimal(juros);
        totalInput.value = formatDecimal(total);
        restanteInput.value = formatDecimal(Math.max(total - pago, 0));
    }

    document.addEventListener("input", function (event) {
        if (event.target.matches(".js-valor-emprestado, .js-percentual-juros, .js-valor-pago")) {
            atualizarValores();
        }
    });

    atualizarValores();
})();
