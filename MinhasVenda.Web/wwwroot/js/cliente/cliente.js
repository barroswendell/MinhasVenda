document.addEventListener("input", function (event) {
    if (event.target.name === "Telefone") {
        event.target.value = event.target.value.replace(/[^\d()+\-\s]/g, "");
    }
});
