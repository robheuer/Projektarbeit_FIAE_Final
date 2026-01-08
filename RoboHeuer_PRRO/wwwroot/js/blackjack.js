let grid = document.getElementById('grid');
let button = document.getElementById('ziehen');
let grid1 = document.getElementById('grid1');
let button2 = document.getElementById('start');
let button3 = document.getElementById('halten');
let dis_buttons = document.querySelectorAll('#ziehen, #halten');


button.addEventListener('click', () => {
    fetch("/Blackjack/GetData")
        .then(r => r.json())
        .then(data => {
            console.log(data);
        });

    let wrapper = document.createElement('div');
    wrapper.className = 'wrapper';
    grid.appendChild(wrapper);
    let item = document.createElement('div');
    item.className = 'karte1';
    item.textContent = data[1];
    wrapper.appendChild(item);

    sum += data[1];
    let p = document.querySelectorAll('div#grid p');
    p[0].remove();
    let sumdiv = document.createElement('p');
    sumdiv.textContent = sum;
    grid.appendChild(sumdiv);

});


button2.addEventListener('click', () => {
    dis_buttons.forEach(n => n.disabled = false);
    for (let i = 0; i < 2; i++) {
        let wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        grid.appendChild(wrapper);
        count = Math.floor(Math.random() * (13 - 1 + 1)) + 1
        let item = document.createElement('div');
        item.className = 'karte1';
        item.textContent = count;
        wrapper.appendChild(item);
        sum += count;
    }
    let sumdiv = document.createElement('p');
    sumdiv.textContent = sum;
    grid.appendChild(sumdiv);

    for (let i = 0; i < 2; i++) {
        let wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        grid1.appendChild(wrapper);
        fetch("/Blackjack/GetData")
            .then(r => r.json())
            .then(data => {
                console.log(data);
            });
        let item1 = document.createElement('div');
        item1.className = 'karte';
        item1.textContent = data[1];
        wrapper.appendChild(item1);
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
        }
        count2++;
    }
    let asse = document.querySelectorAll('div#grid1 div.karte')
    for (let ass in asse) {
        if (asse[ass].textContent == 1 && sum1 + 13 <= 21) {
            asse[ass].textContent = 14
            let p = document.querySelectorAll('div#grid1 p')
            console.log(p);
            p[0].textContent = p[0].textContent - 1 + 14
            sum1 += 13
        }
    }
    lose_win3();
});