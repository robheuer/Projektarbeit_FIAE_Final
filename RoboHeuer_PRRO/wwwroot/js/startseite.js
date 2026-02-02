let liste = [
    "HarryPotter",
    "SherlockHolmes",
    "JamesBond",
    "LukeSkywalker",
    "DarthVader",
    "HanSolo",
    "LeiaOrgana",
    "FrodoBeutlin",
    "Gandalf",
    "Aragorn",
    "Batman",
    "Superman",
    "WonderWoman",
    "SpiderMan",
    "IronMan",
    "CaptainAmerica",
    "Hulk",
    "Thor",
    "Loki",
    "Thanos",
    "MickyMaus",
    "DonaldDuck",
    "Goofy",
    "Simba",
    "Mufasa",
    "Scar",
    "Elsa",
    "Anna",
    "Olaf",
    "Aladdin",
    "PeterPan",
    "WinniePuuh",
    "Ferkel",
    "Shrek",
    "Esel",
    "DerGestiefelteKater",
    "Po",
    "Alex",
    "Marty",
    "KoenigJulien",
    "HomerSimpson",
    "BartSimpson",
    "MargeSimpson",
    "LisaSimpson",
    "NedFlanders",
    "NarutoUzumaki",
    "SasukeUchiha",
    "SonGoku",
    "Vegeta",
    "Pikachu",
    "AshKetchum",
    "SailorMoon",
    "Totoro",
    "LightYagami",
    "Ryuk",
    "Kratos",
    "LaraCroft",
    "NathanDrake",
    "Mario",
    "Luigi",
    "Sonic",
    "PacMan",
    "Link",
    "Zelda",
    "GeraltVonRiva",
    "Yennefer",
    "Ciri",
    "ArthurMorgan",
    "JohnMarston",
    "MasterChief",
    "Neo",
    "Morpheus",
    "Trinity",
    "TerminatorT800",
    "SarahConnor",
    "RockyBalboa",
    "Rambo",
    "IndianaJones",
    "HannibalLecter",
    "Joker",
    "HarleyQuinn",
    "JackSparrow",
    "DavyJones",
    "ForrestGump",
    "TylerDurden",
    "LordVoldemort",
    "AlbusDumbledore",
    "DoctorWho",
    "DarthMaul",
    "DerMandalorianer",
    "Groot",
    "Rocket",
    "WalterWhite",
    "JessePinkman",
    "Ellie",
    "JoelMiller",
    "KingKong",
    "Godzilla",
    "SpongeBob",
    "PatrickStar"];
let zufall_button = document.getElementById('zufall');



zufall_button.addEventListener('click', async () => {
    let index = Math.floor(Math.random() * 101);
    let random_number = Math.floor(Math.random() * 1001);
    let random_name = liste[index] + "#" + random_number;
    document.getElementById('UserName').value = random_name; 
});

const form = document.querySelector('form');

form.addEventListener('submit', async (e) => {
    e.preventDefault(); // impede o submit imediato

    const emailInput = document.getElementById('Email').value.trim();
    const username = document.getElementById('UserName').value;

    // 1️⃣ enviar email se houver email
    if (emailInput !== "") {
        try {
            await fetch('/Email/SentEMail', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ Email: emailInput, Username: username })
            });
        } catch (err) {
            console.error("Erro ao enviar email:", err);
        }
    }

    // 2️⃣ agora sim, submete o form normalmente
    form.submit();
}); }
});

