import * as help from "./HelpFunctions.js";



document.addEventListener("DOMContentLoaded", function () {
    //let button = document.getElementById('b1');
    //let div = document.getElementById('ausgabe')

    //const initialImage = "/img/Dice/dados-4.gif"
    //let clicks = 0;
    //let sumtotal = 0;

    //let finish = false;
    //let finish1 = false;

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
    //            //clicks = 0;
    //            //sumtotal = 0;

    //            diceImg1.src = initialImage;

    //        }, 1000);

    //    }

    //});

    ///*function to generate the value to the Dice1 , when clicking on the Button1 */
    //let button2 = document.getElementsByClassName('dice1');
    //let div2 = document.getElementById("ausgabe2");

    //let clicks1 = 0;
    //let sumtotal1 = 0;


    
    //    let int2 = Math.floor(Math.random() * 6) + 1;
    //    let diceImg2 = document.getElementById('dice2');
    //    diceImg2.src = "/img/Dice/dice" + int2 + ".png";
    //    clicks1++;
    //    sumtotal1 += int2;

    //    let sumdiv = document.createElement('p');
    //    sumdiv.textContent = int2;
    //    div2.appendChild(sumdiv);

    //    if (clicks1 == 2) {
    //        let resultado1 = document.createElement('p');
    //        resultado.textContent = "Total: " + sumtotal1;
    //        div2.appendChild(resultado1);
    //        finish1 = true;
    //        checkWinner()

    //        setTimeout(() => {
    //            //clicks1 = 0;
    //            //sumtotal1 = 0;

    //            diceImg2.src = initialImage;

    //        }, 1000);
    //    }

    //});

    
    const draw_sound = new Audio("/mp3/kidding_me.mp3");
    function checkWinner() {
        let winnerState = 0;
        let info = "";
        let info2 = "";
        let punkteText = "";
        if (!finish || !finish1) return;
        if (sumtotal > sumtotal1) {
            info = "Du hast  gewonnen ";
            info2 = "Gut Gematch!"
            punkteText = `Deine Punkten ${sumtotal} \n\n Roboter Punkte : ${sumtotal1} `;
            help.playWinSound();
            winnerState = 1;
           
        }
        else if (sumtotal < sumtotal1) {
            info = "Der Roboter hat  gewonnen";
            info2 = "erneut spielen";
            punkteText = `Deine Punkten ${sumtotal} \n\n Roboter Punkte : ${sumtotal1} `;
            help.playLoseSound();
            winnerState = 0;
            
        }
        else {
            info = "Es steht unentschieden.";
            punkteText = `Deine Punkten ${sumtotal}  \n\n Roboter Punkte : ${sumtotal1} `;
            draw_sound.play();
            winnerState = 2;
        }

        document.getElementById("winnerText").textContent = info;
        document.getElementById("punkte").textContent = punkteText;
        document.getElementById("motivationText").textContent = info2;
        document.getElementById("winnerPopup").style.display = "block"

        setTimeout(() => {
            document.getElementById("winnerPopup").style.display = "block";
        }, 1500);

        console.log("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
        const data = {
            //userName: "Spieler10",
            win: winnerState,
            totalUserscore: sumtotal
            
            
        };

        fetch("/dice/PostScore", { 
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        })
            .then(async res => {
                console.log("Status:", res.status);
                const text = await res.text();
                console.log("Response:", text);

                if (!res.ok) throw new Error("Fehler beim Speichern");
                return JSON.parse(text);
            })
            .then(result => console.log("Gespeichert:", result))
            .catch(err => console.error(err));
        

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

    /*---------------------------------------------------- */

    //same button that give values to both Dices at the same Time----
    let button = document.getElementById('b1');
    let div = document.getElementById('ausgabe')
    let div1 = document.getElementById('ausgabe2')
    const initialImage = "/img/Dice/dados-4.gif"
    let clicks = 0;
    let sumtotal = 0;
    let clicks1 = 0;
    let sumtotal1 = 0;

    let finish = false;
    let finish1 = false;
    //path to the music of the dice 
    const dice_sound = new Audio("/mp3/dice_roll.mp3");
    button.addEventListener('click', () => {
        let int = Math.floor(Math.random() * 6) + 1;
        let int2 = Math.floor(Math.random() * 6) + 1;
        //use of the music, for the dice rolling 
        dice_sound.play();
        let diceImg1 = document.getElementById('dice1');
        let diceImg2 = document.getElementById('dice2');
        diceImg1.src = "/img/Dice/dice" + int + ".png";
        diceImg2.src = "/img/Dice/dice" + int2 + ".png";

        clicks++;
        sumtotal += int;
        clicks1++
        sumtotal1 += int2;

        //added tinme out to the dice show the number that gives and then go back once more to the original (roated/gif) dice 
        //works on the dice number 1 :dice1;
        setTimeout(() => {
            //clicks = 0;
            //sumtotal = 0;

            diceImg1.src = initialImage;
            finish = false;
             /*function to see the winner */

        }, 1000)

        let p = document.createElement('p');
        p.textContent = int;

        div.appendChild(p);
        /*function to Sum the value when the user roll the dice 2 times */
        if (clicks === 2) {
            let resultado = document.createElement('p');
            resultado.textContent = "Total: " + sumtotal;
            div.appendChild(resultado);
           
            /*function to see the winner */


            setTimeout(() => {
                //clicks = 0;
                //sumtotal = 0;

                diceImg1.src = initialImage;
                finish = true;
                checkWinner(); /*function to see the winner */

            }, 2000);


        }
       
        let p2 = document.createElement('p');
        p2.textContent = int2;
        setTimeout(() => {
            //clicks = 0;
            //sumtotal = 0;

            diceImg2.src = initialImage;
            finish = false;
            /*function to see the winner */

        }, 1000)
        
        div1.appendChild(p2);

       
        /*function to Sum the value when the user roll the dice 2 times */
        if (clicks === 2)
        {
            let resultado1 = document.createElement('p');
            resultado1.textContent = "Total: " + sumtotal1;
            div1.appendChild(resultado1);
            ; 
            finish1 = true;
            checkWinner(); /*function to see the winner */


            setTimeout(() => {
                //clicks = 0;
                //sumtotal = 0;

                diceImg2.src = initialImage;


            }, 2000);

            
        }



    });


});