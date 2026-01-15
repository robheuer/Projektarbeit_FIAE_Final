
let button = document.getElementById('b1');
let div = document.getElementById('ausgabe')

const initialImage = "/img/Dice/dados-4.gif"
let clicks = 0;
let sumtotal = 0;

let finish = false;
let finish1 = false;


button.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;
    let diceImg1 = document.getElementById('dice1');
    diceImg1.src = "/img/Dice/dice" + int + ".png";

    clicks++;
    sumtotal += int;

    let p = document.createElement('p');
    p.textContent = int;
    div.appendChild(p);
   
    if (clicks === 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + sumtotal;
        div.appendChild(resultado);

        finish = true;
        checkWinner();
        
        
        setTimeout(() => {
            clicks = 0;
            sumtotal = 0;
            
            diceImg1.src = initialImage;
            
        }, 1000); 
        
    }
    
});


let button2 = document.getElementById('b2');
let div2 = document.getElementById("ausgabe2");

let clicks1 = 0;
let sumtotal1 = 0;


button2.addEventListener('click', () => {
    let int = Math.floor(Math.random() * 6) + 1;
    let diceImg2 = document.getElementById('dice2');
    diceImg2.src = "/img/Dice/dice" + int + ".png";
    clicks1++;
    sumtotal1 += int;

    let sumdiv = document.createElement('p');
    sumdiv.textContent = int;
    div2.appendChild(sumdiv);

    if (clicks1 == 2) {
        let resultado = document.createElement('p');
        resultado.textContent = "Total: " + sumtotal1;
        div2.appendChild(resultado);
        finish1 = true;
        checkWinner()

        setTimeout(() => {
            clicks1 = 0;
            sumtotal1 = 0;
           
            diceImg2.src = initialImage;

        }, 1000); 
    }

});


function checkWinner() {
    let info = "";
    if (!finish || !finish1) return;
    if (sumtotal > sumtotal1) {
         info = "Player 1 Wins ";
    }
    else if (sumtotal < sumtotal1) {
        info = "Player 2 Wins";
    }
    else {
        info = "Is a Draw";
    }

    document.getElementById("winnerText").textContent = info;
    document.getElementById("winnerPopup").style.display = "block"

    

    finish = false;
    finish1 = false;

}


let newStart = document.getElementById("newStart");

newStart.addEventListener('click', () => {
    location.reload();
});


