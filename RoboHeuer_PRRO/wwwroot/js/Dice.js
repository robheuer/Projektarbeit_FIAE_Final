
let button = document.getElementById('b1');
let div = document.getElementById('ausgabe')

const initialImage = "/img/Dice/dados-4.gif"
let clicks = 0;
let somaTotal = 0;

button.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;
    let diceImg1 = document.getElementById('dice1');
    diceImg1.src = "/img/Dice/dice" + int + ".png";

    clicks++;
    somaTotal += int;

    let p = document.createElement('p');
    p.textContent = int;
    div.appendChild(p);
   
    if (clicks === 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + somaTotal;
        div.appendChild(resultado);

        
        
        setTimeout(() => {
            clicks = 0;
            somaTotal = 0;
            
            diceImg1.src = initialImage;
            
        }, 1000); 
        
    }
    
});


let button2 = document.getElementById('b2');
let div2 = document.getElementById("ausgabe2");

let clicks1 = 0;
let somaTotal1 = 0;


button2.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;
    let diceImg2 = document.getElementById('dice2');
    diceImg2.src = "/img/Dice/dice" + int + ".png";
    clicks1++;
    somaTotal1 += int;

    let sumdiv = document.createElement('p');
    sumdiv.textContent = int;
    div2.appendChild(sumdiv);

    if (clicks1 == 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + somaTotal1;
        div2.appendChild(resultado);


        setTimeout(() => {
            clicks1 = 0;
            somaTotal1 = 0;
           
            diceImg2.src = initialImage;

        }, 1000); 
    }

});

