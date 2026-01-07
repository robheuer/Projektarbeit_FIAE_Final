const words = [
  "haus","baum","auto","hund","katze","stuhl","tisch","fenster","tuer","wasser",
  "brot","apfel","milch","hand","fuss","kopf","auge","ohr","mund","nase",
  "sonne","mond","stern","himmel","regen","wind","schnee","feuer","erde","stein",
  "weg","berg","fluss","see","wald","feld","garten","blume","gras","blatt",
  "wurzel","zweig","frucht","beere","fisch","vogel","maus","pferd","kuh","schwein",
  "schaf","ziege","huhn","ente","biene","ameise","spinne","wurm","frosch","schlange",
  "loewe","tiger","baer","wolf","fuchs","hase","hirsch","eule","adler","kranich",
  "taube","rabe","schwan",

  "stadt","dorf","strasse","platz","bruecke","bahnhof","schule","lehrer","schueler","klasse",
  "buch","heft","stift","tafel","uhr","zeit","tag","nacht","morgen","abend",
  "woche","monat","jahr","arbeit","beruf","firma","buero","laden","markt","preis",
  "geld","konto","karte","telefon","computer","tastatur","mauspad","bildschirm","internet","email",
  "passwort","nummer","adresse","name","familie","mutter","vater","bruder","schwester","kind",
  "baby","freund","nachbar","gast","arzt","patient","krankenhaus","apotheke","medikament","schmerz",
  "ruhe","hilfe","frage","antwort","idee","plan","ziel",

  "denken","wissen","lernen","merken","vergessen","verstehen","erklaeren","sprechen","hoeren","sehen",
  "lesen","schreiben","laufen","gehen","fahren","reisen","bleiben","kommen","beginnen","enden",
  "suchen","finden","verlieren","gewinnen","spielen","arbeiten","schlafen","essen","trinken","kochen",
  "backen","putzen","waschen","ordnen","bauen","malen","zeichnen","singen","tanzen","lachen",
  "weinen","hoffen","glauben","lieben","hassen","fuerchten","wuenschen","traeumen","planen","entscheiden",
  "versuchen","scheitern","erfolgen","veraendern","wachsen","fallen","steigen","sinken","oeffnen","schliessen",
  "tragen","werfen","ziehen","druecken","halten",

  "energie","strom","licht","waerme","kaelte","luft","druck","kraft","tempo","richtung",
  "form","farbe","linie","punkt","flaeche","raum","tiefe","hoehe","breite","laenge",
  "gewicht","masse","zahl","rechnung","summe","produkt","gleichung","fehler","loesung","beispiel",
  "regel","system","ordnung","chaos","struktur","prozess","entwicklung","fortschritt","stillstand","veraenderung",
  "erfahrung","kenntnis","weisheit","logik","fantasie","kreativitaet","aufgabe","uebung","pruefung","ergebnis",
  "bewertung","note","zielsetzung","motivation","disziplin","routine","pause","konzentration","fokus","aufmerksamkeit",
  "geduld",

  "entscheidung","verantwortung","moeglichkeit","schwierigkeit","erleichterung","herausforderung","verbesserung","verschlechterung","zusammenhang","unterschied",
  "aehnlichkeit","vergleich","bedeutung","wirkung","ursache","folge","absicht","zufall","vertrauen","misstrauen",
  "ehrlichkeit","gerechtigkeit","freiheit","sicherheit","risiko","chance","gefahr","schutz","kontrolle","verlust",
  "gewinn","erfolg","misserfolg","zufriedenheit","enttaeuschung","hoffnung","angst","mut","zweifel","neugier",
  "interesse","leidenschaft","gewohnheit","tradition","kultur","sprache","kommunikation","information","nachricht","meinung",
  "diskussion","argument","beweis","fazit","schluss","entscheidungshilfe"
];

const randomWord = words[Math.floor(Math.random() * words.length)];

const wordBlock = document.getElementById('word');
const guessMessege = document.getElementById('guess-massege');
const guessEingabe = document.getElementById('guess-eingabe');
const guessButton = document.getElementById('guess-eingabe_ready');
const eingabe = document.getElementById('eingabe');
const eingabeReady = document.getElementById('eingabeReady');
const eingabeMessege = document.getElementById('eingabe-messege');
const hanger = document.getElementById('hanger');
const alphabet = document.getElementById('alphabet');
const lettersPeak = alphabet.querySelectorAll('span');

let isWin = false;

let word = "";
let letter = "";

let counter = 1;
let isGuess = false;

let versuche = 0;

wordBlock.innerHTML = "";
console.log(randomWord);

for(let i in randomWord){ 

    let spanblock = document.createElement('span');

    spanblock.innerHTML = '<p class="dn">' + randomWord[i] + '</p>';

    wordBlock.appendChild(spanblock);
}

const letters = document.querySelectorAll('span')

const howMany = Math.floor(Math.random() * 2);
console.log(howMany + 1);
for(let i = 0; i < howMany + 1; i++){
    const randomLetterToOpen = Math.floor(Math.random() * randomWord.length);
    letters[randomLetterToOpen].firstChild.classList.remove('dn');
}

guessEingabe.addEventListener('input', function(){
    let val1 = document.getElementById('guess-eingabe').value;

    console.log(val1);

    if(val1.match(/\W|\d/)){
        guessMessege.classList.add('db');
        guessMessege.textContent = "Es sollte kein Sonderzeichen sein";
        guessButton.disabled = true;
        
    }
    else if(val1.length > 1){
        guessMessege.classList.add('db');
        guessMessege.textContent = "Nicht länger als 1 Zeichen.";
        guessButton.disabled = true;

    }else if(val1.length < 1){
        guessButton.disabled = true;
        guessMessege.classList.remove('db');
    }
    else{
        guessMessege.classList.remove('db');
        guessButton.disabled = false;
    }
});

const hangmanDraw = function(){
    if(counter > 6){
        alert("GameOver\nDas Wort war: " + randomWord + ".\nGl next time.");
        setTimeout(() => {
            window.location.reload();
        }, 2000);
    }

    hanger.children[counter].classList.remove("dn");
    counter++;
}
const winCheck = function(){
    for(let i of letters)
    {
        if(i.firstChild.classList.contains('dn')){
            isWin = false;
            return;
        }
    }

    setTimeout(() => {
        alert("Grats\nAnzahl der Versuchen: " + versuche + ".");
    }, 20);    

    setTimeout(() => {
        window.location.reload();
    }, 1000);
}
const guessButtonEvent = (letter) =>{
    guessEingabe.value = "";
    guessButton.disabled = true;

    for(let i in randomWord){
        if(randomWord[i] === letter){
            letters[i].firstChild.classList.remove('dn');
            isGuess = true;
        }
    }

    for(let i = 0; i < alphabet.childElementCount; i++){
        if (alphabet.children[i].firstChild.textContent === letter){
            alphabet.children[i].classList.add('cross');
        }
    }

    ++versuche;

    winCheck();

    if (!isGuess){
        hangmanDraw();
    };

    isGuess = false;

    guessEingabe.focus();
};

window.addEventListener("keydown", (event) => {
    if(event.key === 'Enter'){
        if(guessButton.disabled == false){
            guessButtonEvent(guessEingabe.value);
        }
    }
});

guessButton.addEventListener('click', () => {
    guessButtonEvent(guessEingabe.value);
});

alphabet.addEventListener("click", (e) => {
    const letter = e.target.closest("p");

    if (!letter || !alphabet.contains(letter)) return;

    if(!letter.classList.contains('cross')){
        guessButtonEvent(letter.textContent);
    }

    letter.classList.add('cross');
});