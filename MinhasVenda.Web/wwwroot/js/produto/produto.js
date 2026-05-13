document.addEventListener("input", function (event) {
    if (event.target.name === "ValorSugerido") {
        event.target.value = event.target.value.replace(/[^\d.,]/g, "");
    }
});
