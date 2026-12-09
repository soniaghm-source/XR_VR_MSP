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
            { "HOW TO PLAY", new[] { "MODE D'EMPLOI", "COMO JOGAR" } },
            { "RIDE 1\nMISSION ASTER", new[] { "MANÈGE 1\nMISSION ASTER", "DIVERSÃO 1\nMISSÃO ASTER" } },
            { "PHOTO ROOM", new[] { "SALLE PHOTO", "SALA DE FOTOS" } },
            { "RIDE 2\nGRAND PRIX", new[] { "MANÈGE 2\nGRAND PRIX", "DIVERSÃO 2\nGRANDE PRÉMIO" } },
            { "1. Buy a ticket at the machine.\n2. Scan it at the gate.\n3. Press BOARD.\n4. Grab the blasters (side button).\n5. Trigger = shoot targets and robots.\n6. Shoot the moon rocks to send them back!\n7. Final planet: shoot it fast!", new[] {
                "1. Achète un ticket à la machine.\n2. Scanne-le à la barrière.\n3. Appuie sur EMBARQUER.\n4. Attrape les blasters (bouton latéral).\n5. Gâchette = tirer sur les cibles et les robots.\n6. Tire sur les pierres lunaires pour les renvoyer !\n7. Planète finale : tire le plus vite possible !",
                "1. Compra um bilhete na máquina.\n2. Passa-o na barreira.\n3. Carrega em EMBARCAR.\n4. Agarra os blasters (botão lateral).\n5. Gatilho = disparar nos alvos e robôs.\n6. Dispara nas pedras lunares para as devolver!\n7. Planeta final: dispara o mais rápido possível!" } },
            { "1. Grab your photo at the kiosk.\n2. Find the glowing seat.\n3. Sit on it to launch... ride 2!", new[] {
                "1. Récupère ta photo à la borne.\n2. Trouve le siège lumineux.\n3. Assieds-toi pour décoller... vers le manège 2 !",
                "1. Recolhe a tua foto no quiosque.\n2. Encontra o assento luminoso.\n3. Senta-te para descolar... para a diversão 2!" } },
            { "1. Look to your right: the robot is your rival.\n2. Grab the wheel with BOTH hands (side buttons).\n3. Turn it like a real wheel.\n4. Trigger = accelerate.\n5. Beat the robot to the finish line!", new[] {
                "1. Regarde à ta droite : le robot est ton rival.\n2. Attrape le volant avec LES DEUX mains (boutons latéraux).\n3. Tourne-le comme un vrai volant.\n4. Gâchette = accélérer.\n5. Arrive avant le robot à la ligne !",
                "1. Olha para a direita: o robô é o teu rival.\n2. Agarra o volante com AS DUAS mãos (botões laterais).\n3. Vira-o como um volante a sério.\n4. Gatilho = acelerar.\n5. Chega à meta antes do robô!" } },
            { "Grab the wheel with BOTH hands (side buttons)\nTrigger = accelerate", new[] { "Attrape le volant à DEUX mains (boutons latéraux)\nGâchette = accélérer", "Agarra o volante com AS DUAS mãos (botões laterais)\nGatilho = acelerar" } },
            { "SCORE: {0}\nDrones: {1}/{2}  Hits taken: {3}\nAccuracy: {4}% ({5}/{6})", new[] { "SCORE : {0}\nDrones : {1}/{2}  Touché : {3}\nPrécision : {4}% ({5}/{6})", "PONTOS: {0}\nDrones: {1}/{2}  Atingido: {3}\nPrecisão: {4}% ({5}/{6})" } },
            { "Photo taken! Accuracy: {0}%\nPress EXIT to get off the ride", new[] { "Photo prise ! Précision : {0}%\nAppuie sur EXIT pour descendre", "Foto tirada! Precisão: {0}%\nCarrega em EXIT para sair" } },
            { "TRAINING 1/2\nGrab a blaster:\nhold the SIDE button (middle finger)", new[] { "ENTRAÎNEMENT 1/2\nAttrape un blaster :\nmaintiens le bouton LATÉRAL (majeur)", "TREINO 1/2\nAgarra um blaster:\nmantém o botão LATERAL (dedo médio)" } },
            { "TRAINING 2/2\nPull the TRIGGER (index finger)\nto shoot!", new[] { "ENTRAÎNEMENT 2/2\nAppuie sur la GÂCHETTE (index)\npour tirer !", "TREINO 2/2\nCarrega no GATILHO (indicador)\npara disparar!" } },
            { "PERFECT! You're ready.\nTip: grab the 2nd blaster too!", new[] { "PARFAIT ! Tu es prêt.\nAstuce : prends aussi le 2e blaster !", "PERFEITO! Estás pronto.\nDica: agarra também o 2.º blaster!" } },
            { "TRAINING 1/3\nGrab the wheel with BOTH hands:\nhold the SIDE buttons", new[] { "ENTRAÎNEMENT 1/3\nAttrape le volant à DEUX mains :\nmaintiens les boutons LATÉRAUX", "TREINO 1/3\nAgarra o volante com AS DUAS mãos:\nmantém os botões LATERAIS" } },
            { "TRAINING 2/3\nTurn the wheel left and right\n(keep holding it)", new[] { "ENTRAÎNEMENT 2/3\nTourne le volant à gauche puis à droite\n(sans le lâcher)", "TREINO 2/3\nVira o volante para a esquerda e direita\n(sem o largar)" } },
            { "TRAINING 3/3\nPull the TRIGGER (index finger)\nto accelerate", new[] { "ENTRAÎNEMENT 3/3\nAppuie sur la GÂCHETTE (index)\npour accélérer", "TREINO 3/3\nCarrega no GATILHO (indicador)\npara acelerar" } },
            { "PERFECT! Ready to race?", new[] { "PARFAIT ! Prêt pour la course ?", "PERFEITO! Pronto para correr?" } },
            { "The robot has finished!\nKeep going to the line!", new[] { "Le robot a fini !\nContinue jusqu'à la ligne !", "O robô terminou!\nContinua até à meta!" } },
            { "GG! YOU WIN!", new[] { "GG ! TU AS GAGNÉ !", "GG! GANHASTE!" } },
            { "LOSER!", new[] { "LOSER !", "LOSER!" } },
            { "Time: {0} s", new[] { "Temps : {0} s", "Tempo: {0} s" } },
            { "NEW RECORD!", new[] { "NOUVEAU RECORD !", "NOVO RECORDE!" } },
            { "{0} s   {1}\n{2} km/h   Lap {3}/{4}", new[] { "{0} s   {1}\n{2} km/h   Tour {3}/{4}", "{0} s   {1}\n{2} km/h   Volta {3}/{4}" } },
            { "HIGH SCORES", new[] { "MEILLEURS SCORES", "MELHORES PONTUAÇÕES" } },
            { "RIDE 1 - BEST SCORE", new[] { "MANÈGE 1 - MEILLEUR SCORE", "DIVERSÃO 1 - MELHOR PONTUAÇÃO" } },
            { "RIDE 2 - BEST TIME", new[] { "MANÈGE 2 - MEILLEUR TEMPS", "DIVERSÃO 2 - MELHOR TEMPO" } },
            { "{0} pts\naccuracy {1}%", new[] { "{0} pts\nprécision {1}%", "{0} pts\nprecisão {1}%" } },
            { "No record yet!", new[] { "Pas encore de record !", "Ainda sem recorde!" } },
            { "SECRET LEVEL!\nHold on tight!", new[] { "NIVEAU SECRET !\nAccroche-toi !", "NÍVEL SECRETO!\nSegura-te bem!" } },
            { "SECRET LEVEL COMPLETE!", new[] { "NIVEAU SECRET TERMINÉ !", "NÍVEL SECRETO CONCLUÍDO!" } },
            { "{0} HITS!!!", new[] { "{0} TIRS !!!", "{0} TIROS!!!" } },
            { "LEVEL UNLOCKED!", new[] { "NIVEAU DÉBLOQUÉ !", "NÍVEL DESBLOQUEADO!" } },
            { "{0} s   {1}\n{2} km/h   {3}%", new[] { "{0} s   {1}\n{2} km/h   {3}%", "{0} s   {1}\n{2} km/h   {3}%" } },
            { "OUCH! Obstacle!", new[] { "AÏE ! Obstacle !", "AI! Obstáculo!" } },
            { "Look to your right!", new[] { "Regarde à ta droite !", "Olha para a tua direita!" } },
            { "Good luck! ;)", new[] { "Bonne chance ! ;)", "Boa sorte! ;)" } },
            { "1st", new[] { "1er", "1.º" } },
            { "2nd", new[] { "2e", "2.º" } },
            { "{0} s   {1}\n{2} km/h   Lap {3}", new[] { "{0} s   {1}\n{2} km/h   Tour {3}", "{0} s   {1}\n{2} km/h   Volta {3}" } },
            { "YOU WIN!", new[] { "TU AS GAGNÉ !", "GANHASTE!" } },
            { "THE ROBOT WINS!", new[] { "LE ROBOT A GAGNÉ !", "O ROBÔ GANHOU!" } },
            { "Well played!", new[] { "Bien joué !", "Bem jogado!" } },
            { "Too fast for you!", new[] { "Trop rapide pour toi !", "Rápido demais para ti!" } },
            { "Grab the wheel (side button) and turn!\nTrigger = accelerate", new[] { "Attrape le volant (bouton latéral) et tourne !\nGâchette = accélérer", "Agarra o volante (botão lateral) e vira!\nGatilho = acelerar" } },
            { "Hold a trigger to accelerate!", new[] { "Appuie sur une gâchette pour accélérer !", "Carrega num gatilho para acelerar!" } },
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
