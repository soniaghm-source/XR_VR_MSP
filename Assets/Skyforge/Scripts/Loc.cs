using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    public enum Langue { Anglais, Francais, Portugais }

    /// <summary>
    /// Game translations. The English text is the key; French and Portuguese are looked up here.
    /// English is the default language. The choice is made in the character creator.
    /// </summary>
    public static class Loc
    {
        public static Langue Langue { get; private set; } = Langue.Anglais;
        public static event Action Changed;

        public static void Choisir(Langue l) { Langue = l; Changed?.Invoke(); }

        // English key -> { French, Portuguese }
        static readonly Dictionary<string, string[]> T_ = new Dictionary<string, string[]>
        {
            // Character creator
            { "CREATE YOUR CHARACTER", new[] { "CRÉE TON PERSONNAGE", "CRIA A TUA PERSONAGEM" } },
            { "HAIR", new[] { "CHEVEUX", "CABELO" } },
            { "SKIN", new[] { "PEAU", "PELE" } },
            { "START", new[] { "JOUER", "JOGAR" } },
            { "LANGUAGE", new[] { "LANGUE", "IDIOMA" } },
            { "Hair: {0}\nSkin: {1}", new[] { "Cheveux : {0}\nPeau : {1}", "Cabelo: {0}\nPele: {1}" } },
            { "Look at your hands: that's you!", new[] { "Regarde tes mains : c'est toi !", "Olha para as tuas mãos: és tu!" } },
            { "Pink afro", new[] { "Afro rose", "Afro cor-de-rosa" } },
            { "Green mohawk", new[] { "Crête verte", "Crista verde" } },
            { "Blue spikes", new[] { "Pics bleus", "Picos azuis" } },
            { "Yellow pigtails", new[] { "Couettes jaunes", "Totós amarelos" } },
            { "Alien green", new[] { "Vert alien", "Verde alien" } },
            { "Ice blue", new[] { "Bleu glacier", "Azul gelo" } },
            { "Galaxy purple", new[] { "Violet galaxie", "Roxo galáxia" } },
            { "Sunset orange", new[] { "Orange soleil", "Laranja pôr do sol" } },
            // Hall
            { "WELCOME, RECRUIT!\n1. Get a ticket from the machine\n2. Place it on the reader\n3. Go through the gate and BOARD",
              new[] { "BIENVENUE, RECRUE !\n1. Prenez un ticket à la machine\n2. Posez-le sur le lecteur\n3. Passez la barrière et EMBARQUEZ",
                      "BEM-VINDO, RECRUTA!\n1. Tira um bilhete na máquina\n2. Coloca-o no leitor\n3. Passa a barreira e EMBARCA" } },
            { "TICKETS\nPress the button", new[] { "TICKETS\nAppuyez sur le bouton", "BILHETES\nCarrega no botão" } },
            { "TICKET", new[] { "TICKET", "BILHETE" } },
            { "Lost and found", new[] { "Objets trouvés", "Perdidos e achados" } },
            { "PLACE YOUR TICKET HERE", new[] { "POSEZ VOTRE TICKET ICI", "COLOCA O TEU BILHETE AQUI" } },
            { "BOARD", new[] { "EMBARQUER", "EMBARCAR" } },
            { "ACCESS GRANTED\nHave a good flight, recruit!", new[] { "ACCÈS AUTORISÉ\nBon vol, recrue !", "ACESSO AUTORIZADO\nBom voo, recruta!" } },
            { "DENIED", new[] { "REFUSÉ", "RECUSADO" } },
            { "THIS IS NOT A TICKET", new[] { "CECI N'EST PAS UN TICKET", "ISTO NÃO É UM BILHETE" } },
            { "TICKET ALREADY USED", new[] { "TICKET DÉJÀ UTILISÉ", "BILHETE JÁ USADO" } },
            { "EXPIRED TICKET", new[] { "TICKET PÉRIMÉ", "BILHETE EXPIRADO" } },
            // Ride
            { "Get ready...", new[] { "Préparez-vous...", "Prepara-te..." } },
            { "TAKE-OFF IN {0}...\nGrab the blasters!", new[] { "DÉCOLLAGE DANS {0}...\nAttrapez les blasters !", "DESCOLAGEM EM {0}...\nAgarra os blasters!" } },
            { "MISSION: destroy the drones!\nShoot the moon rocks!", new[] { "MISSION : détruisez les drones !\nAbattez les pierres lunaires !", "MISSÃO: destrói os drones!\nAbate as pedras lunares!" } },
            { "FINAL TARGET!\nShoot the planet!", new[] { "CIBLE FINALE !\nTirez sur la planète !", "ALVO FINAL!\nDispara contra o planeta!" } },
            { "SCORE: {0}\nDrones: {1}/{2}  Hits taken: {3}", new[] { "SCORE : {0}\nDrones : {1}/{2}  Touché : {3}", "PONTOS: {0}\nDrones: {1}/{2}  Atingido: {3}" } },
            { "SHOOT THE PLANET!\n{0}", new[] { "TIREZ SUR LA PLANÈTE !\n{0}", "DISPARA CONTRA O PLANETA!\n{0}" } },
            { "GO!", new[] { "PARTEZ !", "JÁ!" } },
            { "{0} s\nHits: {1}", new[] { "{0} s\nTirs : {1}", "{0} s\nTiros: {1}" } },
            { "TIME'S UP!\n{0} hits = +{1} points", new[] { "TEMPS ÉCOULÉ !\n{0} tirs = +{1} points", "TEMPO ESGOTADO!\n{0} tiros = +{1} pontos" } },
            { "SMILE!", new[] { "SOURIEZ !", "SORRI!" } },
            { "Photo taken!\nPress EXIT to get off the ride", new[] { "Photo prise !\nAppuyez sur SORTIR pour descendre", "Foto tirada!\nCarrega em SAIR para descer" } },
            { "EXIT", new[] { "SORTIR", "SAIR" } },
            // Photo room
            { "PHOTO GALLERY", new[] { "GALERIE PHOTO", "GALERIA DE FOTOS" } },
            { "Your photo number: {0}\nType it on the kiosk keypad, then OK to print it", new[] { "Numéro de votre photo : {0}\nTapez-le sur le clavier de la borne, puis OK pour l'imprimer", "Número da tua foto: {0}\nEscreve-o no teclado do quiosque e carrega em OK para imprimir" } },
            { "No photo yet: take the ride first!", new[] { "Pas encore de photo : faites d'abord le manège !", "Ainda não há foto: anda primeiro na diversão!" } },
            { "FINAL SCORE: {0}", new[] { "SCORE FINAL : {0}", "PONTUAÇÃO FINAL: {0}" } },
            { "PLAY AGAIN", new[] { "REJOUER", "JOGAR OUTRA VEZ" } },
            { "Hi! I'm Bip, your co-pilot!\nGrab your blasters!", new[] { "Salut ! Je suis Bip, ton copilote !\nAttrape tes blasters !", "Olá! Sou o Bip, o teu copiloto!\nAgarra os blasters!" } },
            { "Here we go!\nShoot the red drones!", new[] { "C'est parti !\nTire sur les drones rouges !", "Vamos lá!\nDispara contra os drones vermelhos!" } },
            { "Watch out,\nenemies are attacking!", new[] { "Attention,\nles ennemis nous attaquent !", "Cuidado,\nos inimigos estão a atacar!" } },
            { "Hold on,\nI'll protect you!", new[] { "Attends,\nje te protège !", "Espera,\neu protejo-te!" } },
            { "Nice shot!\nSend it back!", new[] { "Bien joué !\nRenvoie-la-leur !", "Boa!\nDevolve-lha!" } },
            { "Ouch!\nAre you okay?", new[] { "Aïe !\nÇa va ?", "Ai!\nEstás bem?" } },
            { "A giant robot!\nAim between its punches!", new[] { "Un robot géant !\nVise entre ses coups de poing !", "Um robô gigante!\nAponta entre os socos!" } },
            { "A giant planet!\nShoot it fast!", new[] { "Une planète géante !\nTire vite !", "Um planeta gigante!\nDispara depressa!" } },
            { "Well done, hero!\nSmile for the photo!", new[] { "Bravo, héros !\nSouris pour la photo !", "Muito bem, herói!\nSorri para a foto!" } },
            { "Sit here!", new[] { "Assieds-toi ici !", "Senta-te aqui!" } },
            { "HOLD ON TIGHT!\n{0}", new[] { "ACCROCHE-TOI !\n{0}", "SEGURA-TE!\n{0}" } },
            { "LIFT-OFF!", new[] { "DÉCOLLAGE !", "DESCOLAGEM!" } },
            { "RIDE 2\nCOMING SOON", new[] { "MANÈGE 2\nBIENTÔT", "DIVERSÃO 2\nEM BREVE" } },
            { "BACK TO THE HALL", new[] { "RETOUR AU HALL", "VOLTAR AO HALL" } },
            { "Grab your printed photo!", new[] { "Attrapez votre photo imprimée !", "Agarra a tua foto impressa!" } },
        };

        /// <summary>Translates an English text into the chosen language.</summary>
        public static string T(string anglais)
        {
            if (string.IsNullOrEmpty(anglais) || Langue == Langue.Anglais) return anglais;
            return T_.TryGetValue(anglais, out var tr) ? tr[(int)Langue - 1] : anglais;
        }

        public static string F(string anglais, params object[] args) => string.Format(T(anglais), args);

        public static bool Existe(string anglais) => T_.ContainsKey(anglais);
    }
}
