//import drawMsg from "./HelpFunctions.js";
import * as help from "./HelpFunctions.js";
//für das fenster bei spiel ende 
let main = document.getElementById('main');
let btext = "New Game";
let Vheader = "Verloren";
let Gheader = "Gewonnen";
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
let count = 0;
let count1 = 0;
let count2 = 0;
let sum = 0;
let sum1 = 0;
let n = 0;
let bild;





button2.addEventListener('click', async () => {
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
        img.setAttribute("KValue", count);
        wrapper.appendChild(item);
        item.appendChild(img);
        sum += count;
    }
    let sumdiv = document.createElement('p');
    sumdiv.textContent = sum;
    grid.appendChild(sumdiv);

    for (let i = 0; i < 2; i++) {
    let wrapper = document.createElement('div');
    wrapper.className = 'wrapper';
    km1.appendChild(wrapper);

    await fetch("/Blackjack/GetData")
    .then(r => r.json())
    .then(data => {
        console.log(data);
        count1 = data[1];
        bild = data[2];
    });
    let item1 = document.createElement('div');
    item1.className = 'karte';
    let img = document.createElement('img');
    img.src = bild;
    img.setAttribute("KValue", count1);
    wrapper.appendChild(item1);
    item1.appendChild(img);
    sum1 += count1
    }
    let sumdiv2 = document.createElement('p');
    sumdiv2.textContent = sum1;
    grid1.appendChild(sumdiv2);


    for (let i = 0; i < 2; i++) {
        let current = document.getElementById('start')
        current.value = "Neu starten"
        //alert(count2);
        if (count2 > 2) {
            document.getElementById('grid1').innerHTML = "";
            document.getElementById('grid').innerHTML = "";
            count2 = -1;
            sum = 0;
            sum1 = 0;
            location.reload();
            clearList();

        }
        count2++;
    }
    let asse = document.querySelectorAll('div#grid1 img')
    for (let ass = 0; ass < asse.length; ass++) {
        if (asse[ass].getAttribute("kvalue") == 1 && sum1 + 10 <= 21) {
            asse[ass].setAttribute("kvalue", "11");
            let p = document.querySelectorAll('div#grid1 p')
            console.log(p);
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
    img.setAttribute("KValue", count);
    wrapper.appendChild(item);
    item.appendChild(img);

    sum += count;
    let p = document.querySelectorAll('div#grid p');
    p[0].remove();
    let sumdiv = document.createElement('p');
    sumdiv.textContent = sum;
    grid.appendChild(sumdiv);

    lose_win();
});

button3.addEventListener('click', async () => {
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
        img.setAttribute("KValue", count);
        wrapper.appendChild(item);
        item.appendChild(img);
        sum1 += count;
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
        grid1.appendChild(sumdiv);
        if (sum1 > sum && sum1 < 21 && sum < 21) {
            //setTimeout(() => {
                help.drawMsg(main, btext, Vheader, sum);
                //alert("du hast Verloren " + sum);
                //clearList();
            //}, 100)
            //setTimeout(reload, 5000);
        }
        lose_win2();
    }
});

const r = document.getElementById('messegeWindowRegeln');
const r2 = r.firstElementChild;

const maskAnimation = r.lastElementChild.animate(
    [{ opacity: "0.7" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
maskAnimation.pause();

const modalWindowAnimation = r2.animate(
    [{ transform: "translate(0px, 0px)" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
modalWindowAnimation.pause();

const arrowAnimation = regeln.animate(
    [{ transform: "translate(-1520px, 80px)" }],
    { duration: 600, easing: "ease-in-out", fill: "forwards" }
);
arrowAnimation.pause();

let isOpen = false;
regeln.addEventListener('click', () => {
   /* let r = document.getElementById('messegeWindowRegeln');
    
    z = true;
   // r.classList.toggle("ex");
    //r.firstElementChild.classList.toggle("ex");
    //r.lastElementChild.classList.toggle("ex");
    let r2 = r.firstElementChild;

    const maskAnimation = r.lastElementChild.animate(
        [
            { opacity: "0.7" }
        ],
        {
            duration: 600,
            easing: "ease-in-out",
            fill: "forwards"
        });
    
    const modalWindowAnimation = r2.animate(
        [
            { transform: "translate(0px, 0px)" }
        ],
        {
            duration: 600,
            easing: "ease-in-out",
            fill: "forwards"
        });
   
    const arrowAnimation = regeln.animate(
        [

            { transform: "translate(-1520px, 80px)" }
        ],
        {
            duration: 600,
            easing: "ease-in-out",
            fill: "forwards"
        }
    );*/
    regeln.classList.toggle("ex");
    const direction = isOpen ? -1 : 1; // wenn offen dann true wenn zu dann false

    maskAnimation.playbackRate = direction;
    modalWindowAnimation.playbackRate = direction;
    arrowAnimation.playbackRate = direction;

    maskAnimation.play();
    modalWindowAnimation.play();
    arrowAnimation.play();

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
                help.drawMsg(main, btext, Vheader, sum);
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
                help.drawMsg(main, btext, Gheader, sum);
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
            help.drawMsg(main, btext, Gheader, sum);
            //alert("du hast Gewonnen " + sum);
          //  clearList();
        //}, 100)
        //setTimeout(reload, 5000);
    }
    else if (sum > 21) {
        //setTimeout(() => {
            help.drawMsg(main, btext, Vheader, sum);
            //alert("du hast Verloren " + sum);
          //  clearList();
        //}, 100)
        //setTimeout(reload, 5000);
    }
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


//karte von 1 auf 14 ändern und wieder zurück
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
grid.addEventListener('mousemove', (e) => {

    let closestCard = e.target.closest('div.wrapper');
    if (!closestCard) {
        return;
    }

    /*console.log(closestCard);

    console.log(e.clientX);*/

    const rect = closestCard.getBoundingClientRect();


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
    closestCard.addEventListener('mouseout', () => {
        closestCard.style.transition = "1s ease-in-out";
        closestCard.style.transform = "perspective(600px) rotateY(-" + 0 + "deg)" + "rotateX(" + 0 + "deg)";
        closestCard.style.scale = '1.0'
    });
});

grid1.addEventListener('mousemove', (e) => {

    let closestCard = e.target.closest('div.wrapper');
    if (!closestCard) {
        return;
    }

    /*console.log(closestCard);

    console.log(e.clientX);*/

    const rect = closestCard.getBoundingClientRect();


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
    closestCard.addEventListener('mouseout', () => {
        closestCard.style.transition = "1s ease-in-out";
        closestCard.style.transform = "perspective(600px) rotateY(-" + 0 + "deg)" + "rotateX(" + 0 + "deg)";
        closestCard.style.scale = '1.0'
    });
});