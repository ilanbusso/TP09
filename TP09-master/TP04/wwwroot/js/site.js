
let aciertos = 0;
let letras = [];
function compararLetra(form, palabra, letras, intentos) {
    var formLetra = document.getElementById("formLetra");
    var letra = formLetra.letra.value.toLowerCase();

    if (!letras.includes(letra)) {
        letras.push(letra);
    }
    let comoVa = Array(palabra.length).fill('_');
    comoVa = comparar(palabra, letras, comoVa);

    for (let i = 0; i < comoVa.length; i++) {
        if (comoVa[i] !== '_') {
            aciertos++;
        }
    }
    if (aciertos === palabra.length) {
        alert("¡Has ganado!");
    }
    else {
    document.getElementById("comoVa").textContent = comoVa.join(" ");
    document.getElementById("letrasIngresadas").textContent = letras.join(", ");
    }    
}


function comparar(palabra, letras, comoVa) {
    for (let i = 0; i < palabra.length; i++) {
        for (let j = 0; j < letras.length; j++) {
            if (letras[j] === palabra[i]) {
                comoVa[i] = letras[j];
                break;
            }
        }
    }
    return comoVa;
}
function compararPalabra(form, palabra) {
    var formPalabra = document.getElementById("formPalabra");
    var respuesta = formPalabra.Palabra.value.toLowerCase();
    if (respuesta === palabra) {
        alert("¡Has ganado!");
    }
    else {
        alert("Palabra incorrecta. Has perdido :( La palabra correcta era: " + palabra);
    }
}