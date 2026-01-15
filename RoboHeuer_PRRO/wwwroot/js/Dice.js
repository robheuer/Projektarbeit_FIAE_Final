document.addEventListener("DOMContentLoaded", function () {
    let button = document.getElementById('b1');
    let div = document.getElementById('ausgabe')

    const initialImage = "/img/Dice/dados-4.gif"
    let clicks = 0;
    let sumtotal = 0;

    let finish = false;
    let finish1 = false;

    ///*function to generate the value to the Dice1 , when clicking on the Button1 */
    //button.addEventListener('click', () => {
    //    let int = Math.floor(Math.random() * 6) + 1;
    //    let diceImg1 = document.getElementById('dice1');
    //    diceImg1.src = "/img/Dice/dice" + int + ".png";

    //    clicks++;
    //    sumtotal += int;

    //    let p = document.createElement('p');
    //    p.textContent = int;
    //    div.appendChild(p);
    //    /*function to Sum the value when the user roll the dice 2 times */
    //    if (clicks === 2) {
    //        let resultado = document.createElement('p');
    //        resultado.textContent = "Total: " + sumtotal;
    //        div.appendChild(resultado);

    //        finish = true;
    //        checkWinner(); /*function to see the winner */


    //        setTimeout(() => {
    //            clicks = 0;
    //            sumtotal = 0;

    //            diceImg1.src = initialImage;

    //        }, 1000);

    //    }

    //});

    ///*function to generate the value to the Dice1 , when clicking on the Button1 */
    //let button2 = document.getElementById('b2');
    //let div2 = document.getElementById("ausgabe2");

    //let clicks1 = 0;
    //let sumtotal1 = 0;


    //button2.addEventListener('click', () => {
    //    let int = Math.floor(Math.random() * 6) + 1;
    //    let diceImg2 = document.getElementById('dice2');
    //    diceImg2.src = "/img/Dice/dice" + int + ".png";
    //    clicks1++;
    //    sumtotal1 += int;

    //    let sumdiv = document.createElement('p');
    //    sumdiv.textContent = int;
    //    div2.appendChild(sumdiv);

    //    if (clicks1 == 2) {
    //        let resultado = document.createElement('p');
    //        resultado.textContent = "Total: " + sumtotal1;
    //        div2.appendChild(resultado);
    //        finish1 = true;
    //        checkWinner()

    //        setTimeout(() => {
    //            clicks1 = 0;
    //            sumtotal1 = 0;

    //            diceImg2.src = initialImage;

    //        }, 1000);
    //    }

    //});

    /*function to see the winner */
    function checkWinner() {
        let info = "";
        let info2 = "";
        if (!finish || !finish1) return;
        if (sumtotal > sumtotal1) {
            info = "Du hast  gewonnen";
            info2 = "Gut Gematch!"
        }
        else if (sumtotal < sumtotal1) {
            info = "Der Roboter hat  gewonnen";
            info2 = "erneut spielen";
        }
        else {
            info = "Es steht unentschieden.";
        }

        document.getElementById("winnerText").textContent = info;
        
        document.getElementById("motivationText").textContent = info2;
        document.getElementById("winnerPopup").style.display = "block"



        finish = false;
        finish1 = false;

    }

    //add event ot theb button to a new start of dice rolling;
    let newStart = document.getElementById("newStart");

    newStart.addEventListener('click', () => {
        location.reload();
    });

    //pop UP for the first information to play the game ; 
    let clickPop = document.getElementById("closePopUp");
    let popup = document.getElementById("popUp");

    clickPop.addEventListener("click", () => {
        popup.style.display = "none";
    });




});