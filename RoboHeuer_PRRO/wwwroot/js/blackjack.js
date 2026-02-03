
import * as help from "./HelpFunctions.js";
//für das fenster bei spiel ende 
let main = document.getElementById('main');
let btext = "New Game";
let Vheader = "Verloren!!!";
let Gheader = "Gewonnen!!!";
//////////////////////////
let grid = document.getElementById('grid');
let km = document.getElementById('km');
let button = document.getElementById('ziehen');
let grid1 = document.getElementById('grid1');
let km1 = document.getElementById('km1');
let button2 = document.getElementById('start');
let button3 = document.getElementById('halten');
let dis_buttons = document.querySelectorAll('#ziehen, #halten');
let regeln = document.getElementById('regeln');
let kartenstappel = document.getElementById('kartenstappel');
let count = 0;
let count1 = 0;
let counter_kartenstappel = 0;
let sum = 0;
let sum1 = 0;
let bild;
let playerCardsCounter = 0;
let cpuCardsCounter = 0;
let rueckseite = "/img/playingCards/kartenruecken.png";
let current = document.getElementById('start');
const card_draw_sound = new Audio("/mp3/carddraw.mp3");

function cardFadeInAnimation(kartenmaenge, counter) {
    //console.log(kartenmaenge.lastElementChild.firstElementChild);
    
    let kartenmaengeProps = kartenmaenge.firstElementChild.firstElementChild.getBoundingClientRect();

    //console.log(kartenmaengeProps);
    

    let cardWidth = kartenmaengeProps.width / 2;
    //let cardWidth = 75;
    /*
    kartenmaenge.firstElementChild.firstElementChild.animate(
        [{ top: "calc(50% - 100px)", left: "" + cardWidth * counter + "px" }],
        { duration: 600, easing: "ease-in-out", fill: "forwards" }
    );
    */
   /* kartenmaenge.animate(
        [{ left: "-" + (a / 2) + "px" }],
        { duration: 600, easing: "ease-in-out", fill: "forwards" }
    );*/

    kartenmaenge.lastElementChild.firstElementChild.style.top = "calc(50% - 100px)";
    kartenmaenge.lastElementChild.firstElementChild.style.left = "" + cardWidth * counter + "px";
    kartenmaenge.lastElementChild.firstElementChild.style.boxShadow = "4px 10px 18px 0px rgba(0, 0, 0, 0.25)";

    let a = (counter * 75) + 150 - 60;
    //console.log(a);
    kartenmaenge.style.left = "-" + (a / 2) + "px";

    counter++;
    return counter;

};
function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

kartenstappel.addEventListener('click', async () => {
    current.value = "Neu starten";
  
    if (counter_kartenstappel <= 0) {
        dis_buttons.forEach(n => n.disabled = false);
        for (let i = 0; i < 2; i++) {
            let wrapper = document.createElement('div');
            wrapper.className = 'wrapper';
            km.appendChild(wrapper);

            await fetch("/Blackjack/GetData")
                .then(r => r.json())
                .then(data => {
                    console.log(data);
                    count = data[1];
                    bild = data[2];
                });

            let item = document.createElement('div');
            item.className = 'karte1';
            let img = document.createElement('img');
            img.src = bild;
            img.classList.add("front", "card-side");
            let rimg = document.createElement('img');
            rimg.src = rueckseite;
            rimg.classList.add("back", "card-side");
            img.setAttribute("KValue", count);
            wrapper.appendChild(item);
            item.appendChild(img);
            item.appendChild(rimg);
            sum += count;

            playerCardsCounter = cardFadeInAnimation(km, playerCardsCounter);
            card_draw_sound.play();

            let front = km.lastChild.firstChild.firstChild;
            let back = km.lastChild.firstChild.lastChild;
            back.animate(
                [
                    { transform: 'rotateY(0deg) scale(1)' },
                    { transform: 'rotateY(90deg) scale(1.2)' },
                    { transform: 'rotateY(180deg) scale(1)' }
                ],
                {
                    duration: 600,
                    easing: 'ease-in-out',
                    fill: 'forwards'
                }
            );
            front.animate(
                [
                    { transform: 'rotateY(-180deg) scale(1)' },
                    { transform: 'rotateY(-90deg) scale(1.2)' },
                    { transform: 'rotateY(0deg) scale(1)' }
                ],
                {
                    duration: 600,
                    easing: 'ease-in-out',
                    fill: 'forwards'
                }
            );



            await sleep(600);
        }
        let pSpieler = document.getElementById('standspieler');
        pSpieler.textContent = sum;

        for (let i = 0; i < 2; i++) {
            let wrapper = document.createElement('div');
            wrapper.className = 'wrapper';
            km1.appendChild(wrapper);

            await fetch("/Blackjack/GetData")
                .then(r => r.json())
                .then(data => {
                    count1 = data[1];
                    bild = data[2];
                });
            let item1 = document.createElement('div');
            item1.className = 'karte';
            let img = document.createElement('img');
            img.src = bild;
            img.setAttribute("KValue", count1);
            let rimg = document.createElement('img');
            rimg.src = rueckseite;
            rimg.classList.add("back", "card-side");
            wrapper.appendChild(item1);
            item1.appendChild(img);
            item1.appendChild(rimg);
            sum1 += count1
            cpuCardsCounter = cardFadeInAnimation(km1, cpuCardsCounter);
            card_draw_sound.play();

            let front = km1.lastChild.firstChild.firstChild;
            let back = km1.lastChild.firstChild.lastChild;
            back.animate(
                [
                    { transform: 'rotateY(0deg) scale(1)' },
                    { transform: 'rotateY(90deg) scale(1.2)' },
                    { transform: 'rotateY(180deg) scale(1)' }
                ],
                {
                    duration: 600,
                    easing: 'ease-in-out',
                    fill: 'forwards'
                }
            );
            front.animate(
                [
                    { transform: 'rotateY(-180deg) scale(1)' },
                    { transform: 'rotateY(-90deg) scale(1.2)' },
                    { transform: 'rotateY(0deg) scale(1)' }
                ],
                {
                    duration: 600,
                    easing: 'ease-in-out',
                    fill: 'forwards'
                }
            );


            await sleep(600);
        }
        let pCpu = document.getElementById('standcpu');
        pCpu.textContent = sum1;

        let asse = document.querySelectorAll('div#grid1 img')
        for (let ass = 0; ass < asse.length; ass++) {
            if (asse[ass].getAttribute("kvalue") == 1 && sum1 + 10 <= 21) {
                asse[ass].setAttribute("kvalue", "11");
                let p = document.querySelectorAll('div#grid1 p')
                p[0].textContent = p[0].textContent - 1 + 11
                sum1 += 10
            }
        }
        lose_win3();
    }
    else {
        await fetch("/Blackjack/GetData")
            .then(r => r.json())
            .then(data => {
                count = data[1]
                bild = data[2];
            });
        
        let wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        km.appendChild(wrapper);
        let item = document.createElement('div');
        item.className = 'karte1';
        let img = document.createElement('img');
        img.src = bild;
        let rimg = document.createElement('img');
        rimg.src = rueckseite;
        rimg.classList.add("back", "card-side");
        img.setAttribute("KValue", count);
        wrapper.appendChild(item);
        item.appendChild(img);
        item.appendChild(rimg);
        sum += count;
        let p = document.querySelectorAll('div#grid p');
        p[0].remove();
        let sumdiv = document.createElement('p');
        sumdiv.textContent = sum;
        sumdiv.id = "standspieler";
        grid.appendChild(sumdiv);
        playerCardsCounter = cardFadeInAnimation(km, playerCardsCounter);
        card_draw_sound.play();
        let front = km.lastChild.firstChild.firstChild;
        let back = km.lastChild.firstChild.lastChild;
        back.animate(
            [
                { transform: 'rotateY(0deg) scale(1)' },
                { transform: 'rotateY(90deg) scale(1.2)' },
                { transform: 'rotateY(180deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        front.animate(
            [
                { transform: 'rotateY(-180deg) scale(1)' },
                { transform: 'rotateY(-90deg) scale(1.2)' },
                { transform: 'rotateY(0deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );

        lose_win();
    }
    counter_kartenstappel++;
});



button2.addEventListener('click', async () => {
    counter_kartenstappel++;
    if (current.value == "Neu starten") {
        clearList();
        location.reload();
    }
    
    current.value = "Neu starten";

    dis_buttons.forEach(n => n.disabled = false);
    for (let i = 0; i < 2; i++) {
        let wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        km.appendChild(wrapper);

        await fetch("/Blackjack/GetData")
        .then(r => r.json())
            .then(data => {
            console.log(data);
            count = data[1];
            bild = data[2];
        });

        let item = document.createElement('div');
        item.className = 'karte1';
        //item.textContent = count;
        let img = document.createElement('img');
        img.src = bild;
        img.classList.add("front", "card-side");
        let rimg = document.createElement('img');
        rimg.src = rueckseite;
        rimg.classList.add("back", "card-side");
        img.setAttribute("KValue", count);
        wrapper.appendChild(item);
        item.appendChild(img);
        item.appendChild(rimg);
        sum += count;

        playerCardsCounter = cardFadeInAnimation(km, playerCardsCounter);
        card_draw_sound.play();

        let front = km.lastChild.firstChild.firstChild;
        let back = km.lastChild.firstChild.lastChild;
        back.animate(
            [
                { transform: 'rotateY(0deg) scale(1)' },
                { transform: 'rotateY(90deg) scale(1.2)' },
                { transform: 'rotateY(180deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        front.animate(
            [
                { transform: 'rotateY(-180deg) scale(1)' },
                { transform: 'rotateY(-90deg) scale(1.2)' },
                { transform: 'rotateY(0deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        

        
        await sleep(600);
    }
    let pSpieler = document.getElementById('standspieler');
    pSpieler.textContent = sum;
    //let sumdiv = document.createElement('p');
    //sumdiv.textContent = sum;
    //grid.appendChild(sumdiv);

    for (let i = 0; i < 2; i++) {
    let wrapper = document.createElement('div');
    wrapper.className = 'wrapper';
    km1.appendChild(wrapper);

    await fetch("/Blackjack/GetData")
    .then(r => r.json())
    .then(data => {
        //console.log(data);
        count1 = data[1];
        bild = data[2];
    });
    let item1 = document.createElement('div');
    item1.className = 'karte';
    let img = document.createElement('img');
    img.src = bild;
    img.setAttribute("KValue", count1);
    let rimg = document.createElement('img');
    rimg.src = rueckseite;
    rimg.classList.add("back", "card-side");
    wrapper.appendChild(item1);
    item1.appendChild(img);
    item1.appendChild(rimg);
    sum1 += count1
    cpuCardsCounter = cardFadeInAnimation(km1, cpuCardsCounter);
    card_draw_sound.play();

        let front = km1.lastChild.firstChild.firstChild;
        let back = km1.lastChild.firstChild.lastChild;
        back.animate(
            [
                { transform: 'rotateY(0deg) scale(1)' },
                { transform: 'rotateY(90deg) scale(1.2)' },
                { transform: 'rotateY(180deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        front.animate(
            [
                { transform: 'rotateY(-180deg) scale(1)' },
                { transform: 'rotateY(-90deg) scale(1.2)' },
                { transform: 'rotateY(0deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        

    await sleep(600);
    }
    let pCpu = document.getElementById('standcpu');
    pCpu.textContent = sum1;
    /*let sumdiv2 = document.createElement('p');
    sumdiv2.textContent = sum1;
    grid1.appendChild(sumdiv2);*/

    
   
    let asse = document.querySelectorAll('div#grid1 img')
    for (let ass = 0; ass < asse.length; ass++) {
        if (asse[ass].getAttribute("kvalue") == 1 && sum1 + 10 <= 21) {
            asse[ass].setAttribute("kvalue", "11");
            let p = document.querySelectorAll('div#grid1 p')
            //console.log(p);
            p[0].textContent = p[0].textContent - 1 + 11
            sum1 += 10
        }
    }
    lose_win3();  

});

button.addEventListener('click', async () => {
    await fetch("/Blackjack/GetData")
        .then(r => r.json())
        .then(data => {
            count = data[1]
            bild = data[2];
        });
    //alert("this first");

    let wrapper = document.createElement('div');
    wrapper.className = 'wrapper';
    km.appendChild(wrapper);
    let item = document.createElement('div');
    item.className = 'karte1';
    let img = document.createElement('img');
    img.src = bild;
    let rimg = document.createElement('img');
    rimg.src = rueckseite;
    rimg.classList.add("back", "card-side");
    img.setAttribute("KValue", count);
    wrapper.appendChild(item);
    item.appendChild(img);
    item.appendChild(rimg);
    sum += count;
    let p = document.querySelectorAll('div#grid p');
    p[0].remove();
    let sumdiv = document.createElement('p');
    sumdiv.textContent = sum;
    sumdiv.id = "standspieler";
    grid.appendChild(sumdiv);
    playerCardsCounter = cardFadeInAnimation(km, playerCardsCounter);
    card_draw_sound.play();
    let front = km.lastChild.firstChild.firstChild;
    let back = km.lastChild.firstChild.lastChild;
    back.animate(
        [
            { transform: 'rotateY(0deg) scale(1)' },
            { transform: 'rotateY(90deg) scale(1.2)' },
            { transform: 'rotateY(180deg) scale(1)' }
        ],
        {
            duration: 600,
            easing: 'ease-in-out',
            fill: 'forwards'
        }
    );
    front.animate(
        [
            { transform: 'rotateY(-180deg) scale(1)' },
            { transform: 'rotateY(-90deg) scale(1.2)' },
            { transform: 'rotateY(0deg) scale(1)' }
        ],
        {
            duration: 600,
            easing: 'ease-in-out',
            fill: 'forwards'
        }
    );

    lose_win();
});

button3.addEventListener('click', async () => {
    let asse = document.querySelectorAll('div#grid img');
    if (sum > 21) {
        for (let ass = 0; ass < asse.length; ass++) {
            //console.log(asse[ass].textContent)
            if (asse[ass].getAttribute("kvalue") == 11) {
                asse[ass].setAttribute("kvalue", "1");
                let p = document.querySelectorAll('div#grid p');
                p[0].textContent = p[0].textContent - 11 + 1;
                sum = sum - 11 + 1
            }
        }
    }
    while (sum1 < sum && sum1 < 21 && sum <= 21) {
        let asse = document.querySelectorAll('div#grid1 img')
        let wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        km1.appendChild(wrapper);
        await fetch("/Blackjack/GetData")
            .then(r => r.json())
            .then(data => {
                count = data[1]
                bild = data[2];
            });
        let item = document.createElement('div');
        item.className = 'karte';
        let img = document.createElement('img');
        img.src = bild;
        let rimg = document.createElement('img');
        rimg.src = rueckseite;
        rimg.classList.add("back", "card-side");
        img.setAttribute("KValue", count);
        wrapper.appendChild(item);
        item.appendChild(img);
        item.appendChild(rimg);
        sum1 += count;
        card_draw_sound.play();
        for (let ass = 0; ass < asse.length; ass++) {
            if (asse[ass].getAttribute("kvalue") == 1 && sum1 + 10 < 21) {
                asse[ass].setAttribute("kvalue", "11");
                let p = document.querySelectorAll('div#grid1 p');
                p[0].textContent = p[0].textContent + 10
                sum1 += 10
            }
        }
        let p = document.querySelectorAll('div#grid1 p');
        p[0].remove();
        let sumdiv = document.createElement('p');
        sumdiv.textContent = sum1;
        sumdiv.id = "standcpu";
        grid1.appendChild(sumdiv);
        if (sum1 > sum && sum1 < 21 && sum < 21) {
            //setTimeout(() => {
            help.drawMsg(main, btext, Vheader, "deine Hand", sum, "Hand von der CPU", sum1);
            help.playLoseSound();
            sendscore(0);
            /*setTimeout(() => {
                alert("test");
            }, 4000);*/
                //alert("du hast Verloren " + sum);
                //clearList();
            //}, 100)
            //setTimeout(reload, 5000);
        }
        cpuCardsCounter = cardFadeInAnimation(km1, cpuCardsCounter);

        let front = km1.lastChild.firstChild.firstChild;
        let back = km1.lastChild.firstChild.lastChild;
        back.animate(
            [
                { transform: 'rotateY(0deg) scale(1)' },
                { transform: 'rotateY(90deg) scale(1.2)' },
                { transform: 'rotateY(180deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        front.animate(
            [
                { transform: 'rotateY(-180deg) scale(1)' },
                { transform: 'rotateY(-90deg) scale(1.2)' },
                { transform: 'rotateY(0deg) scale(1)' }
            ],
            {
                duration: 600,
                easing: 'ease-in-out',
                fill: 'forwards'
            }
        );
        

        await sleep(600);

        lose_win2();
    }
});

let mask = document.getElementById('mask');
const r = document.getElementById('messegeWindowRegeln');
const r2 = r.firstElementChild;

/*const maskAnimation = mask.animate(
    [{ display: "block", opacity: "0.7"}],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
maskAnimation.pause();

const modalWindowAnimation = r2.animate(
    [{ transform: "translate(0px, 0px)", display: "flex"}],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
modalWindowAnimation.pause();

const arrowAnimation = regeln.animate(
    [{ transform: "translate(-1520px, 80px)" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
arrowAnimation.pause();

const shadow = r.animate(
    [{display: "block" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
shadow.pause();

let isOpen = false;
regeln.addEventListener('click', () => {
    r.style.display = r.style.display === "block" ? "none" : "block";
    regeln.classList.toggle("ex");
    const direction = isOpen ? -1 : 1; // wenn offen dann true wenn zu dann false

    maskAnimation.playbackRate = direction;
    modalWindowAnimation.playbackRate = direction;
    arrowAnimation.playbackRate = direction;
    shadow.playbackRate = direction;

    maskAnimation.play();
    modalWindowAnimation.play();
    arrowAnimation.play();
    shadow.play();

   
    isOpen = !isOpen;
});*/
const maskAnimation = mask.animate(
    [{ opacity: "0.7" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
maskAnimation.pause();

const modalWindowAnimation = r2.animate(
    [{ transform: "translate(0px, 0px)"}],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
modalWindowAnimation.pause();

const arrowAnimation = regeln.animate(
    [{ transform: "translate(-1520px, 80px)" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
arrowAnimation.pause();

const shadow = r.animate(
    [{ }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
shadow.pause();

let isOpen = false;
regeln.addEventListener('click', () => {
    const direction = isOpen ? -1 : 1; // wenn offen dann true wenn zu dann false
    regeln.classList.toggle("ex");
  
    if (getComputedStyle(r).display == "none") {
        mask.style.display = "block";
        r2.style.display = "flex";
        r.style.display = "block";

        maskAnimation.playbackRate = direction;
        modalWindowAnimation.playbackRate = direction;
        arrowAnimation.playbackRate = direction;
        shadow.playbackRate = direction;
        maskAnimation.play();
        modalWindowAnimation.play();
        arrowAnimation.play();
        shadow.play();
    }
    else {
        maskAnimation.playbackRate = direction;
        modalWindowAnimation.playbackRate = direction;
        arrowAnimation.playbackRate = direction;
        shadow.playbackRate = direction;
        maskAnimation.play();
        modalWindowAnimation.play();
        arrowAnimation.play();
        shadow.play();

        setTimeout(() => {
            mask.style.display = "none";
            r2.style.display = "none";
            r.style.display = "none"; 
        }, 1000);

        
    }
    
    isOpen = !isOpen;
});


main.addEventListener('click', (e) => {
    if (e.target.id === "rmModal") {
        clearList();
        reload();
    }
});

function reload() {
    location.reload();
}
////////////////////////////// Funktionen
const lose_win = function () {
    let asse = document.querySelectorAll('div#grid img')
    if (sum > 21) {
        for (let ass = 0; ass < asse.length; ass++) {
            //console.log(asse[ass].textContent)
            if (asse[ass].getAttribute("kvalue") == 11) {
                asse[ass].setAttribute("kvalue", "1");
                let p = document.querySelectorAll('div#grid p');
                p[0].textContent = p[0].textContent - 11 + 1;
                sum = sum - 11 + 1
            }
        }
        if (sum > 21) {
            //setTimeout(() => {
                //alert("du hast Verloren " + sum);
            help.drawMsg(main, btext, Vheader, "deine Hand", sum, "Hand von der CPU", sum1);
            help.playLoseSound();
            sendscore(0);
           /* setTimeout(() => {
                alert("test");
            }, 4000);*/
                //clearList();
            //}, 100)
            //setTimeout(reload, 5000);
        }
    }
}
const lose_win2 = function () {
    /*if(sum == 21 && sum1 != 21){
        setTimeout(() => { 
            alert("du hast Gewonnen" + sum);
        }, 0)
        setTimeout(reload, 5000);
    }*/
    if (sum1 > 21) {
        let asse = document.querySelectorAll('div#grid1 img')
        for (let ass = 0; ass < asse.length; ass++) {
            //console.log(asse[ass].textContent)
            if (asse[ass].getAttribute("kvalue") == 11) {
                asse[ass].setAttribute("kvalue", "1");
                let p = document.querySelectorAll('div#grid1 p');
                p[0].textContent = p[0].textContent - 11 + 1;
                sum1 = sum1 - 11 + 1
            }
        }
        if (sum1 > 21 && sum <= 21 /*|| sum > sum1 && sum < 21*/) {
            //setTimeout(() => {
            help.drawMsg(main, btext, Gheader, "deine Hand", sum, "Hand von der CPU", sum1);
            help.playWinSound();
            
            sendscore(1);
            setTimeout(() => {
                help.startCompositionByName("win_spieler");
            }, 4000);
                //alert("du hast Gewonnen " + sum);
                //clearList();
            //}, 100)
            //setTimeout(reload, 5000);
        }
    }
}
const lose_win3 = function () {
    if (sum < 21 && sum1 > 21) {
        //setTimeout(() => {
        help.drawMsg(main, btext, Gheader, "deine Hand", sum, "Hand von der CPU", sum1);
        help.playWinSound();
        //setTimeout(help.startCompositionByName("win_spieler"), 4000);
        //help.startCompositionByName("win_spieler");
        sendscore(1);
        setTimeout(() => {
            help.startCompositionByName("win_spieler");
        }, 4000);
            //alert("du hast Gewonnen " + sum);
          //  clearList();
        //}, 100)
        //setTimeout(reload, 5000);
    }
    else if (sum > 21) {
        //setTimeout(() => {
        help.drawMsg(main, btext, Vheader, "deine Hand", sum, "Hand von der CPU", sum1);
        help.playLoseSound();
        sendscore(0);
       /* setTimeout(() => {
            alert("test");
        }, 4000);*/
            //alert("du hast Verloren " + sum);
          //  clearList();
        //}, 100)
        //setTimeout(reload, 5000);
    }
}
const sendscore = function (winnerState) {
    const data = {
        
        win: winnerState,
        
    };

    fetch("/blackjack/PostScore", {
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
}



const clearList = function () {
    fetch('/Blackjack/ClearList', {
        method: 'POST',
        headers: {
            'X-Requested-With': 'XMLHttpRequest'
        }
    })
        .then(r => {
            if (!r.ok) throw new Error('Failed');
            console.log('List cleared');
        });
}
/////////////////////////////////////////////////


//karte von 1 auf 11 ändern und wieder zurück
const asse = document.getElementById('grid')
//console.log(asse);
asse.addEventListener('click', (e) => {
    //console.log(e.target.textContent)
    if (e.target.getAttribute("kvalue") == 1) {
        e.target.setAttribute("kvalue", "11");
        let p = document.querySelectorAll('div#grid p');
        p[0].textContent = p[0].textContent - 1 + 11;
        sum = sum - 1 + 11
    }
    else if (e.target.getAttribute("kvalue") == 11) {
        e.target.setAttribute("kvalue", "1");
        let p = document.querySelectorAll('div#grid p');
        p[0].textContent = p[0].textContent - 11 + 1;
        sum = sum - 11 + 1
    }
});

/////////////////Karten Animation
/*grid.addEventListener('mousemove', (e) => {

    const wrapper = e.target.closest('div.wrapper');
    if (!wrapper) return;

    const closestCard = wrapper.firstElementChild;
    if (!closestCard) return;

   

    const rect = closestCard.getBoundingClientRect();

    closestCard.style.zIndex = "999";
    closestCard.style.position = "relative"

    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    const percentX = x / rect.width - 0.5;
    const percentY = y / rect.height - 0.5;

    const rotateY = percentX * 25 * 2;
    const rotateX = -percentY * 25 * 2;
    closestCard.style.transition = " 0.2s ease-is"
    closestCard.style.transform = `
        perspective(600px)
        rotateX(${rotateX}deg)
        rotateY(${rotateY}deg)
        `;
   closestCard.style.scale = '1.2'
    closestCard.addEventListener('mouseleave', () => {

        closestCard.style.zIndex = "0";
        closestCard.style.position = "absolute"

        closestCard.style.transition = "1s ease-in-out";
        closestCard.style.transform = "perspective(600px) rotateY(-" + 0 + "deg)" + "rotateX(" + 0 + "deg)";
        closestCard.style.scale = '1.0'
    });
});*/

////////////////// alte für maus
/*let activeCard = null;

function resetCard(card) {
   // card.style.zIndex = "0";
    card.parentElement.style.zIndex = "0";
    //card.style.position = "absolute";
    card.style.transition = "transform 0.6s ease";
    card.style.transform = `
    perspective(600px)
    rotateX(0deg)
    rotateY(0deg)
    scale(1)
  `;
}

grid.addEventListener('mousemove', (e) => {
    const wrapper = e.target.closest('.wrapper');
    
    // Maus ist NICHT mehr über einer Karte
    if (!wrapper) {
        if (activeCard) {
            resetCard(activeCard);
            activeCard = null;
        }
        return;
    }

    const card = wrapper.firstElementChild;
    if (!card) return;

    // Wechsel der Karte
    if (activeCard && activeCard !== card) {
        resetCard(activeCard);
    }

    activeCard = card;

    const rect = card.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    const percentX = x / rect.width - 0.5;
    const percentY = y / rect.height - 0.5;

    const rotateY = percentX * 50;
    const rotateX = -percentY * 50;

    //card.style.position = "relative";
    wrapper.style.zIndex = "999";
    //card.style.zIndex = "999";
    card.style.transition = "transform 0.15s ease-out";
    card.style.transform = `
    perspective(600px)
    rotateX(${rotateX}deg)
    rotateY(${rotateY}deg)
    scale(1.2)
  `;
    
});

// WICHTIG: wenn Maus das gesamte Grid verlässt
grid.addEventListener('mouseleave', () => {
    if (activeCard) {
        resetCard(activeCard);
        activeCard = null;
    }
});*/
/////////////////////////////////////////////////////////
function enableTilt(grid) {
    let activeCard = null;
    let activeWrapper = null;

    /* ---------------- MOUSE (HOVER) ---------------- */

    grid.addEventListener('pointermove', (e) => {
        if (e.pointerType !== "mouse") return;

        const wrapper = e.target.closest('.wrapper');

        if (!wrapper) {
            reset();
            return;
        }

        const card = wrapper.firstElementChild;
        if (!card) return;

        if (activeCard && activeCard !== card) {
            reset();
        }

        activeWrapper = wrapper;
        activeCard = card;

        applyTilt(e, card, wrapper);
    });

    grid.addEventListener('pointerleave', () => {
        reset();
    });

    /* ---------------- TOUCH / PEN ---------------- */

    grid.addEventListener('pointerdown', (e) => {
        if (e.pointerType === "mouse") return;

        const wrapper = e.target.closest('.wrapper');
        if (!wrapper) return;

        activeWrapper = wrapper;
        activeCard = wrapper.firstElementChild;
        if (!activeCard) return;

        wrapper.setPointerCapture(e.pointerId);
    });

    grid.addEventListener('pointermove', (e) => {
        if (e.pointerType === "mouse") return;
        if (!activeCard || !activeWrapper) return;

        applyTilt(e, activeCard, activeWrapper);
    });

    grid.addEventListener('pointerup', (e) => {
        if (activeWrapper) {
            activeWrapper.releasePointerCapture(e.pointerId);
        }
        reset();
    });

    grid.addEventListener('pointercancel', reset);

    /* ---------------- HELPERS ---------------- */

    function applyTilt(e, card, wrapper) {
        let clientX, clientY;

        if (e.touches) {
            clientX = e.touches[0].clientX;
            clientY = e.touches[0].clientY;
        } else {
            clientX = e.clientX;
            clientY = e.clientY;
        }

        const rect = card.getBoundingClientRect();


        const x = Math.max(0, Math.min(clientX - rect.left, rect.width));
        const y = Math.max(0, Math.min(clientY - rect.top, rect.height));

        const percentX = x / rect.width;
        const percentY = y / rect.height;

        const MAX_ROTATION = 15;

        const rotateY = (percentX - 0.5) * MAX_ROTATION * 2;
        let rotateX = (0.5 - percentY) * MAX_ROTATION * 2;

       
        rotateX = Math.max(0, rotateX);

        wrapper.style.zIndex = "999";
        card.style.transition = "transform 0.1s ease-out";
        card.style.transform = `
        perspective(600px)
        rotateX(${rotateX}deg)
        rotateY(${rotateY}deg)
        scale(1.2)
        `;
    }

    function reset() {
        if (!activeCard || !activeWrapper) return;

        activeCard.style.transition = "transform 0.3s ease";
        activeCard.style.transform = `
            perspective(600px)
            rotateX(0deg)
            rotateY(0deg)
            scale(1)
        `;

        activeWrapper.style.zIndex = "";
        activeCard = null;
        activeWrapper = null;
    }
}
enableTilt(grid);
enableTilt(grid1);



/////////////////////// alte für maus 
/*grid1.addEventListener('mousemove', (e) => {
    const wrapper = e.target.closest('.wrapper');

    // Maus ist NICHT mehr über einer Karte
    if (!wrapper) {
        if (activeCard) {
            resetCard(activeCard);
            activeCard = null;
        }
        return;
    }

    const card = wrapper.firstElementChild;
    if (!card) return;

    // Wechsel der Karte
    if (activeCard && activeCard !== card) {
        resetCard(activeCard);
    }

    activeCard = card;

    const rect = card.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    const percentX = x / rect.width - 0.5;
    const percentY = y / rect.height - 0.5;

    const rotateY = percentX * 50;
    const rotateX = -percentY * 50;

    //card.style.position = "relative";
    //card.style.zIndex = "999";
    wrapper.style.zIndex = "999";
    card.style.transition = "transform 0.15s ease-out";
    card.style.transform = `
    perspective(600px)
    rotateX(${rotateX}deg)
    rotateY(${rotateY}deg)
    scale(1.2)
  `;
});

// WICHTIG: wenn Maus das gesamte Grid verlässt
grid1.addEventListener('mouseleave', () => {
    if (activeCard) {
        resetCard(activeCard);
        activeCard = null;
    }
});*/
///////////////////////////////////////////////////