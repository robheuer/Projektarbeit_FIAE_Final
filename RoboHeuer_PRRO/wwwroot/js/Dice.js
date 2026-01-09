

let button = document.getElementById('b1');
let div = document.getElementById('ausgabe')

let clicks = 0;
let somaTotal = 0;

button.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;


    clicks++;
    somaTotal += int;

    let p = document.createElement('p');
    p.textContent = int;
    div.appendChild(p);

    if (clicks === 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + somaTotal;
        div.appendChild(resultado);

        // reset opcional
        clicks = 0;
        somaTotal = 0;
    }
});


let button2 = document.getElementById('b2');
let div2 = document.getElementById("ausgabe2");

let clicks1 = 0;
let somaTotal1 = 0;


button2.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;

    clicks1++;
    somaTotal1 += int;

    let sumdiv = document.createElement('p');
    sumdiv.textContent = int;
    div2.appendChild(sumdiv);

    if (clicks1 == 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + somaTotal1;
        div2.appendChild(resultado);

        clicks1 = 0;
        somaTotal1 = 0;
    }

});

// button to leave the game in the page 03.,

const botao3 = document.getElementById('b4');

botao3.addEventListener('click', () => {
    alert("Clique detectado!");
    window.open("javaScript/4_leavePage.html", "_blank"); // mesma pasta do HTML atual
});


