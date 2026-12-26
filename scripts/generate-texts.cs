#:property PublishAot=false
// Generates src/SeijiMan/Content/Lang/{en,pt-BR,es,it,de}.json from the table below.
// Every text lives in one place with all five languages side by side, so a key can never be
// added to one language and forgotten in another. Run from the repository root:
//
//     dotnet run scripts/generate-texts.cs
//
// Rules (checked by the tests): Latin-1 characters only (the fonts have nothing else), and
// placeholders {0}, {1}... must match across languages.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

var codes = new[] { "en", "pt-BR", "es", "it", "de" };

// Key, English, Portuguese (Brazil), Spanish, Italian, German.
var texts = new (string Key, string En, string Pt, string Es, string It, string De)[]
{
    ("language.choose", "Choose your language", "Escolha seu idioma", "Elige tu idioma", "Scegli la tua lingua", "Wähle deine Sprache"),

    // Main menu.
    ("menu.subtitle", "Public money dash", "A corrida do dinheiro público", "La carrera del dinero público", "La corsa al denaro pubblico", "Der Wettlauf ums Steuergeld"),
    ("menu.career", "Career", "Carreira", "Carrera", "Carriera", "Karriere"),
    ("menu.quickPlay", "Quick play", "Jogo rápido", "Partida rápida", "Partita veloce", "Schnelles Spiel"),
    ("menu.shop", "Shop", "Loja", "Tienda", "Negozio", "Laden"),
    ("menu.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("menu.quit", "Quit", "Sair", "Salir", "Esci", "Beenden"),
    ("quit.confirm", "Quit the game?", "Sair do jogo?", "¿Salir del juego?", "Uscire dal gioco?", "Spiel beenden?"),
    ("quit.yes", "Yes, quit", "Sim, sair", "Sí, salir", "Sì, esci", "Ja, beenden"),
    ("quit.no", "Cancel", "Cancelar", "Cancelar", "Annulla", "Abbrechen"),
    ("menu.hint", "Arrows: navigate  ·  Enter: select  ·  Esc: back", "Setas: navegar  ·  Enter: escolher  ·  Esc: voltar", "Flechas: navegar  ·  Enter: elegir  ·  Esc: volver", "Frecce: naviga  ·  Invio: scegli  ·  Esc: indietro", "Pfeile: wählen  ·  Enter: bestätigen  ·  Esc: zurück"),
    ("menu.hint.touch", "Tap: select  ·  Tap again or OK: confirm", "Toque: selecionar  ·  Toque de novo ou OK: confirmar", "Toque: seleccionar  ·  Otro toque u OK: confirmar", "Tocco: seleziona  ·  Altro tocco o OK: conferma", "Tippen: auswählen  ·  Nochmal oder OK: bestätigen"),

    // Options.
    ("options.title", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("options.language", "Language", "Idioma", "Idioma", "Lingua", "Sprache"),
    ("options.masterVolume", "Master volume", "Volume geral", "Volumen general", "Volume generale", "Gesamtlautstärke"),
    ("options.musicVolume", "Music", "Música", "Música", "Musica", "Musik"),
    ("options.sfxVolume", "Sound effects", "Efeitos sonoros", "Efectos de sonido", "Effetti sonori", "Soundeffekte"),
    ("options.control", "Controls", "Controles", "Controles", "Comandi", "Steuerung"),
    ("options.display", "Display", "Tela", "Pantalla", "Schermo", "Anzeige"),
    ("options.theme", "Theme", "Tema", "Tema", "Tema", "Farbschema"),
    ("options.visualEffects", "Motion effects", "Efeitos de movimento", "Efectos de movimiento", "Effetti di movimento", "Bewegungseffekte"),
    ("options.visualEffects.help", "Screen shake and particles. Turn them off if motion bothers you.", "Tremor de tela e partículas. Desligue se o movimento incomodar.", "Temblor de pantalla y partículas. Desactívalos si el movimiento te molesta.", "Tremolio dello schermo e particelle. Disattivali se il movimento ti disturba.", "Bildschirmwackeln und Partikel. Schalte sie aus, wenn Bewegung dich stört."),
    ("options.on", "On", "Ligado", "Sí", "Sì", "An"),
    ("options.off", "Off", "Desligado", "No", "No", "Aus"),
    ("options.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("display.windowed", "Window", "Janela", "Ventana", "Finestra", "Fenster"),
    ("display.fullscreen", "Fullscreen", "Tela cheia", "Pantalla completa", "Schermo intero", "Vollbild"),
    ("theme.Cabinet", "Cabinet", "Gabinete", "Gabinete", "Gabinetto", "Kabinett"),
    ("theme.RetroGreen", "Retro green", "Verde retrô", "Verde retro", "Verde retrò", "Retro-Grün"),
    ("theme.Sunset", "Sunset", "Pôr do sol", "Atardecer", "Tramonto", "Sonnenuntergang"),
    ("theme.Paper", "Paper", "Papel", "Papel", "Carta", "Papier"),
    ("control.keyboard", "Keyboard", "Teclado", "Teclado", "Tastiera", "Tastatur"),
    ("control.mouse", "Mouse", "Mouse", "Ratón", "Mouse", "Maus"),
    ("control.gamepad", "Gamepad", "Controle", "Mando", "Gamepad", "Gamepad"),
    ("control.touch", "Touch", "Toque", "Táctil", "Tocco", "Touch"),
    ("control.disconnected", "{0} (not connected)", "{0} (desconectado)", "{0} (desconectado)", "{0} (non collegato)", "{0} (nicht verbunden)"),
    ("control.keyboard.help", "Arrows or WASD: run  ·  Esc or P: pause", "Setas ou WASD: correr  ·  Esc ou P: pausa", "Flechas o WASD: correr  ·  Esc o P: pausa", "Frecce o WASD: corri  ·  Esc o P: pausa", "Pfeile oder WASD: laufen  ·  Esc oder P: Pause"),
    ("control.mouse.help", "Seiji-Man follows the mouse  ·  Esc or P: pause", "Seiji-Man segue o mouse  ·  Esc ou P: pausa", "Seiji-Man sigue al ratón  ·  Esc o P: pausa", "Seiji-Man segue il mouse  ·  Esc o P: pausa", "Seiji-Man folgt der Maus  ·  Esc oder P: Pause"),
    ("control.gamepad.help", "Left stick or D-pad: run  ·  Start: pause", "Analógico ou direcional: correr  ·  Start: pausa", "Stick izquierdo o cruceta: correr  ·  Start: pausa", "Levetta sinistra o croce: corri  ·  Start: pausa", "Linker Stick oder Steuerkreuz: laufen  ·  Start: Pause"),
    ("control.touch.help", "Swipe anywhere: he keeps running that way", "Deslize o dedo em qualquer lugar: ele segue correndo para lá", "Desliza el dedo donde quieras: sigue corriendo hacia allí", "Scorri il dito ovunque: continua a correre da quella parte", "Irgendwo wischen: Er läuft in diese Richtung weiter"),

    // Screenshot and video capture (F2, F3).
    ("capture.screenshotSaved", "Screenshot saved", "Captura de tela salva", "Captura guardada", "Screenshot salvato", "Screenshot gespeichert"),
    ("capture.recordingStarted", "Recording... (F3 to stop)", "Gravando... (F3 para parar)", "Grabando... (F3 para parar)", "Registrazione... (F3 per fermare)", "Aufnahme... (F3 zum Beenden)"),
    ("capture.videoSaved", "Video saved", "Vídeo salvo", "Vídeo guardado", "Video salvato", "Video gespeichert"),
    ("capture.ffmpegMissing", "Recording needs ffmpeg installed", "A gravação precisa do ffmpeg instalado", "La grabación necesita ffmpeg instalado", "La registrazione richiede ffmpeg installato", "Die Aufnahme braucht installiertes ffmpeg"),
    ("capture.failed", "Capture failed", "A captura falhou", "La captura falló", "Cattura non riuscita", "Aufnahme fehlgeschlagen"),
    ("saves.temporary", "Saves are in a temporary folder and may be lost", "Os saves estão em uma pasta temporária e podem se perder", "Las partidas están en una carpeta temporal y pueden perderse", "I salvataggi sono in una cartella temporanea e possono andare persi", "Spielstände liegen in einem temporären Ordner und können verloren gehen"),
    ("debug.hint", "F9: clear stage  ·  F10: get arrested", "F9: vencer a fase  ·  F10: ser preso", "F9: superar la fase  ·  F10: ser arrestado", "F9: supera il livello  ·  F10: farsi arrestare", "F9: Stufe schaffen  ·  F10: verhaftet werden"),

    // Pause.
    ("pause.title", "Paused", "Pausado", "Pausa", "Pausa", "Pause"),
    ("pause.resume", "Resume", "Continuar", "Continuar", "Riprendi", "Weiter"),
    ("pause.restart", "Restart", "Recomeçar", "Reiniciar", "Ricomincia", "Neu starten"),
    ("pause.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("pause.quit", "Give up", "Desistir", "Rendirse", "Arrenditi", "Aufgeben"),

    // Career map.
    ("career.title", "Career", "Carreira", "Carrera", "Carriera", "Karriere"),
    ("career.needs", "Needs {0} stars", "Exige {0} estrelas", "Pide {0} estrellas", "Servono {0} stelle", "Braucht {0} Sterne"),
    ("career.needs.one", "Needs {0} star", "Exige {0} estrela", "Pide {0} estrella", "Serve {0} stella", "Braucht {0} Stern"),
    ("career.reset", "Reset career progress", "Apagar progresso da carreira", "Borrar progreso de la carrera", "Azzera la carriera", "Karriere zurücksetzen"),
    ("career.resetConfirm", "Press again to erase", "Pressione de novo para apagar", "Pulsa otra vez para borrar", "Premi di nuovo per cancellare", "Nochmal drücken zum Löschen"),
    ("career.reset.help", "Erases stars and records. Favors and cosmetics are kept.", "Apaga estrelas e recordes. Favores e visuais continuam.", "Borra estrellas y récords. Los favores y los cosméticos se conservan.", "Cancella stelle e record. Favori e accessori restano.", "Löscht Sterne und Rekorde. Gefallen und Kosmetik bleiben."),
    ("career.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("career.help", "Each stage gives up to three stars: collect every tax coin, beat the par time, and leave no evidence behind. Stars open new stages.", "Cada fase dá até três estrelas: recolher todos os impostos, bater o tempo-alvo e não deixar provas. Estrelas abrem novas fases.", "Cada fase da hasta tres estrellas: recoger todos los impuestos, batir el tiempo objetivo y no dejar pruebas. Las estrellas abren nuevas fases.", "Ogni livello dà fino a tre stelle: raccogliere tutte le tasse, battere il tempo e non lasciare prove. Le stelle aprono nuovi livelli.", "Jede Stufe gibt bis zu drei Sterne: alle Steuern einsammeln, die Zielzeit schlagen und keine Beweise hinterlassen. Sterne öffnen neue Stufen."),
    ("career.locked.help", "Collect {0} stars to open this stage.", "Junte {0} estrelas para abrir esta fase.", "Reúne {0} estrellas para abrir esta fase.", "Raccogli {0} stelle per aprire questo livello.", "Sammle {0} Sterne, um diese Stufe zu öffnen."),
    ("career.locked.help.one", "Collect {0} star to open this stage.", "Junte {0} estrela para abrir esta fase.", "Consigue {0} estrella para abrir esta fase.", "Ottieni {0} stella per aprire questo livello.", "Sammle {0} Stern, um diese Stufe zu öffnen."),
    ("career.evidence", "Evidence to destroy: {0}", "Provas para apagar: {0}", "Pruebas por destruir: {0}", "Prove da distruggere: {0}", "Beweise zu vernichten: {0}"),
    ("career.par", "Par time: {0}", "Tempo-alvo: {0}", "Tiempo objetivo: {0}", "Tempo da battere: {0}", "Zielzeit: {0}"),
    ("career.best", "Best score: {0}", "Melhor pontuação: {0}", "Mejor puntuación: {0}", "Miglior punteggio: {0}", "Bestwert: {0}"),
    ("career.bestTime", "Best time: {0}", "Melhor tempo: {0}", "Mejor tiempo: {0}", "Miglior tempo: {0}", "Bestzeit: {0}"),

    // Stages: name, short description (career map) and tips (intro page).
    ("stage.CityHall", "City Hall", "Prefeitura", "Ayuntamiento", "Municipio", "Rathaus"),
    ("stage.Council", "Council", "Câmara", "Cámara", "Consiglio", "Stadtrat"),
    ("stage.PublicWorks", "Public Works", "Obras Públicas", "Obras Públicas", "Lavori Pubblici", "Bauamt"),
    ("stage.Customs", "Customs", "Alfândega", "Aduana", "Dogana", "Zollamt"),
    ("stage.Archive", "Public Archive", "Arquivo Público", "Archivo Público", "Archivio Pubblico", "Stadtarchiv"),
    ("stage.Palace", "The Palace", "O Palácio", "El Palacio", "Il Palazzo", "Der Palast"),
    ("stage.CityHall.description", "A small town, a big briefcase. The investigators here are slow and love coffee.", "Cidade pequena, maleta grande. Os investigadores daqui são lentos e adoram um café.", "Pueblo pequeño, maletín grande. Los investigadores aquí son lentos y adoran el café.", "Paese piccolo, valigetta grande. Gli investigatori qui sono lenti e adorano il caffè.", "Kleine Stadt, großer Koffer. Die Ermittler sind hier langsam und lieben Kaffee."),
    ("stage.Council.description", "Side tunnels to slip away, and a prosecutor who knows where you are heading.", "Túneis laterais para escapulir e uma promotora que sabe aonde você vai.", "Túneles laterales para escabullirse y una fiscal que sabe adónde vas.", "Tunnel laterali per svignarsela e una procuratrice che sa dove stai andando.", "Seitentunnel zum Verschwinden und eine Staatsanwältin, die dein Ziel kennt."),
    ("stage.PublicWorks.description", "A construction site that never ends. Barriers open and close all the time.", "Uma obra que nunca acaba. Barreiras abrem e fecham o tempo todo.", "Una obra que nunca termina. Las barreras se abren y se cierran sin parar.", "Un cantiere che non finisce mai. Le barriere si aprono e si chiudono di continuo.", "Eine Baustelle ohne Ende. Absperrungen öffnen und schließen sich ständig."),
    ("stage.Customs.description", "One-way conveyor belts and a patrol car that is terrible at corners.", "Esteiras de mão única e uma viatura péssima nas curvas.", "Cintas de sentido único y un coche patrulla pésimo en las curvas.", "Nastri a senso unico e una volante pessima in curva.", "Einbahn-Förderbänder und ein Streifenwagen, der Kurven hasst."),
    ("stage.Archive.description", "Someone cut the power. Purely by accident. Watch out for the flashlights.", "Alguém cortou a luz. Puro acidente. Cuidado com as lanternas.", "Alguien cortó la luz. Puro accidente. Cuidado con las linternas.", "Qualcuno ha staccato la luce. Puro caso. Attento alle torce.", "Jemand hat den Strom abgestellt. Reiner Zufall. Achte auf die Taschenlampen."),
    ("stage.Palace.description", "The top of the career. Everybody is after you, and immunity barely lasts.", "O topo da carreira. Todos estão atrás de você, e a imunidade mal dura.", "La cima de la carrera. Todos te persiguen y la inmunidad apenas dura.", "Il vertice della carriera. Tutti ti inseguono e l'immunità dura pochissimo.", "Der Gipfel der Karriere. Alle jagen dich, und die Immunität hält kaum an."),
    ("stage.CityHall.help", "Collect every tax coin without being arrested. Evidence can only be destroyed under Parliamentary Immunity: take a decree, then run to the folders. While it lasts, touch the investigators to send them to a desk job.", "Recolha todos os impostos sem ser preso. Provas só podem ser apagadas com Imunidade Parlamentar: pegue um decreto e corra até as pastas. Enquanto ela durar, encoste nos investigadores para mandá-los a um serviço interno.", "Recoge todos los impuestos sin que te arresten. Las pruebas solo se destruyen con Inmunidad Parlamentaria: toma un decreto y corre a las carpetas. Mientras dure, toca a los investigadores para mandarlos a una oficina.", "Raccogli tutte le tasse senza farti arrestare. Le prove si distruggono solo con l'Immunità Parlamentare: prendi un decreto e corri ai fascicoli. Finché dura, tocca gli investigatori per spedirli in ufficio.", "Sammle alle Steuern ein, ohne verhaftet zu werden. Beweise lassen sich nur mit Immunität vernichten: hol dir ein Dekret und lauf zu den Akten. Solange sie gilt, schickst du Ermittler per Berührung in den Innendienst."),
    ("stage.Council.help", "Corridors that leave one side of the screen come back on the other. The prosecutor does not follow you: she cuts you off ahead. When she is in front, turn around.", "Corredores que saem por um lado da tela voltam pelo outro. A promotora não segue você: ela corta o caminho na frente. Se ela aparecer adiante, dê meia-volta.", "Los pasillos que salen por un lado de la pantalla vuelven por el otro. La fiscal no te sigue: te corta el paso por delante. Si aparece enfrente, da media vuelta.", "I corridoi che escono da un lato dello schermo rientrano dall'altro. La procuratrice non ti segue: ti taglia la strada. Se te la trovi davanti, torna indietro.", "Gänge, die auf einer Seite enden, gehen auf der anderen weiter. Die Staatsanwältin folgt dir nicht, sie schneidet dir den Weg ab. Steht sie vor dir, dreh um."),
    ("stage.PublicWorks.help", "Barriers come in two groups: when one closes, the other opens. They flash yellow just before moving. The rules are the same for everybody, so a closed barrier can also save you.", "As barreiras têm dois grupos: quando um fecha, o outro abre. Elas piscam em amarelo pouco antes. A regra vale para todos, então uma barreira fechada também pode salvar você.", "Las barreras van en dos grupos: cuando uno se cierra, el otro se abre. Parpadean en amarillo justo antes. La regla vale para todos, así que una barrera cerrada también puede salvarte.", "Le barriere sono in due gruppi: quando uno si chiude, l'altro si apre. Lampeggiano di giallo poco prima. La regola vale per tutti: una barriera chiusa può anche salvarti.", "Es gibt zwei Gruppen von Absperrungen: schließt die eine, öffnet die andere. Kurz vorher blinken sie gelb. Das gilt für alle: eine geschlossene Sperre kann dich auch retten."),
    ("stage.Customs.help", "Belts are faster, but only go one way, for you and for them. The patrol car is very fast on straights and slow after corners: keep turning. It cannot be sent to a desk job, not even with immunity.", "As esteiras são mais rápidas, mas só vão para um lado, para você e para eles. A viatura voa nas retas e é lenta depois das curvas: vire sempre. Ela não pode ser afastada, nem com imunidade.", "Las cintas son más rápidas, pero de sentido único, para ti y para ellos. El coche patrulla vuela en las rectas y es lento tras las curvas: gira mucho. No se puede apartar, ni con inmunidad.", "I nastri sono più veloci ma a senso unico, per te e per loro. La volante vola sui rettilinei ed è lenta dopo le curve: svolta spesso. Non si può trasferire, nemmeno con l'immunità.", "Bänder sind schneller, laufen aber nur in eine Richtung, für alle. Der Streifenwagen rast auf Geraden und ist nach Kurven langsam: bieg oft ab. Versetzen lässt er sich nie, auch nicht mit Immunität."),
    ("stage.Archive.help", "You only see the corridor around you. Flashlights show where the danger is and stop at the walls. Decrees and folders glow a little. There are four folders here: plan the route before taking a decree.", "Você só enxerga o corredor à sua volta. As lanternas mostram onde está o perigo e param nas paredes. Decretos e pastas brilham um pouco. Aqui há quatro pastas: planeje a rota antes de pegar um decreto.", "Solo ves el pasillo a tu alrededor. Las linternas muestran el peligro y se detienen en las paredes. Los decretos y las carpetas brillan un poco. Aquí hay cuatro carpetas: planea la ruta antes de tomar un decreto.", "Vedi solo il corridoio intorno a te. Le torce mostrano il pericolo e si fermano ai muri. Decreti e fascicoli brillano un po'. Qui ci sono quattro fascicoli: pianifica il percorso prima di prendere un decreto.", "Du siehst nur den Gang um dich herum. Taschenlampen zeigen die Gefahr und enden an Wänden. Dekrete und Akten leuchten schwach. Hier gibt es vier Akten: plane den Weg, bevor du ein Dekret nimmst."),
    ("stage.Palace.help", "Two investigators, the prosecutor, the auditor and the patrol car, with tunnels, barriers and belts. Immunity is very short: take a decree only when you already know where to run.", "Dois investigadores, a promotora, o auditor e a viatura, com túneis, barreiras e esteiras. A imunidade é muito curta: só pegue um decreto quando já souber para onde correr.", "Dos investigadores, la fiscal, el auditor y el coche patrulla, con túneles, barreras y cintas. La inmunidad es muy corta: toma un decreto solo cuando ya sepas adónde correr.", "Due investigatori, la procuratrice, il revisore e la volante, con tunnel, barriere e nastri. L'immunità è brevissima: prendi un decreto solo quando sai già dove correre.", "Zwei Ermittler, die Staatsanwältin, der Prüfer und der Streifenwagen, dazu Tunnel, Absperrungen und Bänder. Die Immunität ist sehr kurz: nimm ein Dekret erst, wenn du weißt, wohin."),

    // Intro pages: the plot before each stage.
    ("intro.chapter", "Chapter {0}", "Capítulo {0}", "Capítulo {0}", "Capitolo {0}", "Kapitel {0}"),
    ("intro.start", "Start!", "Começar!", "¡Empezar!", "Via!", "Los!"),
    ("intro.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("intro.goal", "Par time {0}  ·  Evidence to destroy: {1}  ·  The last coin ends the stage", "Tempo-alvo {0}  ·  Provas para apagar: {1}  ·  A última moeda encerra a fase", "Tiempo objetivo {0}  ·  Pruebas: {1}  ·  La última moneda termina la fase", "Tempo {0}  ·  Prove da distruggere: {1}  ·  L'ultima moneta chiude il livello", "Zielzeit {0}  ·  Beweise: {1}  ·  Die letzte Münze beendet die Stufe"),
    ("intro.CityHall", "Seiji-Man won the election by promising everything to everybody. Today is his first day at work, and he has already found what he came for: corridors paved with other people's money.", "Seiji-Man venceu a eleição prometendo tudo a todos. Hoje é seu primeiro dia de trabalho, e ele já encontrou o que veio buscar: corredores forrados com o dinheiro dos outros.", "Seiji-Man ganó las elecciones prometiéndoselo todo a todos. Hoy es su primer día de trabajo y ya encontró lo que buscaba: pasillos cubiertos con el dinero de los demás.", "Seiji-Man ha vinto le elezioni promettendo tutto a tutti. Oggi è il suo primo giorno di lavoro e ha già trovato ciò che cercava: corridoi lastricati di soldi altrui.", "Seiji-Man hat die Wahl gewonnen, weil er allen alles versprach. Heute ist sein erster Arbeitstag, und er hat schon gefunden, was er suchte: Gänge voller Geld anderer Leute."),
    ("intro.Council", "Promoted to the council! The debates are long, the seats are soft, and nobody reads what gets voted. Nobody except the new prosecutor.", "Promovido à Câmara! Os debates são longos, as poltronas são macias e ninguém lê o que é votado. Ninguém, exceto a nova promotora.", "¡Ascendido a la Cámara! Los debates son largos, los sillones son blandos y nadie lee lo que se vota. Nadie, excepto la nueva fiscal.", "Promosso al Consiglio! I dibattiti sono lunghi, le poltrone morbide e nessuno legge ciò che si vota. Nessuno, tranne la nuova procuratrice.", "Befördert in den Stadtrat! Die Debatten sind lang, die Sessel weich, und niemand liest, worüber abgestimmt wird. Niemand außer der neuen Staatsanwältin."),
    ("intro.PublicWorks", "A bridge to nowhere, budgeted three times. The site has been open for eleven years, and the only thing that moves are the barriers. And the money, of course.", "Uma ponte que liga nada a lugar nenhum, orçada três vezes. A obra tem onze anos, e a única coisa que se move são as barreiras. E o dinheiro, claro.", "Un puente a ninguna parte, presupuestado tres veces. La obra lleva once años y lo único que se mueve son las barreras. Y el dinero, claro.", "Un ponte verso il nulla, finanziato tre volte. Il cantiere è aperto da undici anni e le uniche cose che si muovono sono le barriere. E i soldi, certo.", "Eine Brücke ins Nichts, dreimal bezahlt. Die Baustelle besteht seit elf Jahren, und das Einzige, was sich bewegt, sind die Absperrungen. Und das Geld, natürlich."),
    ("intro.Customs", "Gifts from friendly companies arrive by container. Unfortunately, so do inspections. The belts never stop, and somebody parked a patrol car by the door.", "Presentes de empresas amigas chegam de contêiner. Infelizmente, a fiscalização também. As esteiras não param, e alguém estacionou uma viatura na porta.", "Los regalos de empresas amigas llegan en contenedor. Por desgracia, las inspecciones también. Las cintas no paran y alguien aparcó un coche patrulla en la puerta.", "I regali delle aziende amiche arrivano in container. Purtroppo anche i controlli. I nastri non si fermano mai e qualcuno ha parcheggiato una volante all'ingresso.", "Geschenke befreundeter Firmen kommen per Container. Leider auch die Kontrollen. Die Bänder stehen nie still, und vor der Tür parkt ein Streifenwagen."),
    ("intro.Archive", "Every signature of his career is stored here. What a coincidence that the lights went out tonight. What a pity that the auditor brought flashlights for everybody.", "Todas as assinaturas da carreira dele estão guardadas aqui. Que coincidência a luz ter caído justo hoje. Que pena o auditor ter trazido lanternas para todos.", "Todas las firmas de su carrera están guardadas aquí. Qué casualidad que la luz se fuera justo hoy. Qué lástima que el auditor trajera linternas para todos.", "Tutte le firme della sua carriera sono custodite qui. Che coincidenza che la luce sia saltata proprio stasera. Che peccato che il revisore abbia portato torce per tutti.", "Hier liegt jede Unterschrift seiner Karriere. Was für ein Zufall, dass gerade heute der Strom ausfiel. Wie schade, dass der Prüfer Taschenlampen für alle dabeihat."),
    ("intro.Palace", "The red carpet, the marble, the biggest safe in the country. Everybody he ever dodged is waiting inside. One last term, one last briefcase.", "O tapete vermelho, o mármore, o maior cofre do país. Todos de quem ele já escapou esperam lá dentro. Um último mandato, uma última maleta.", "La alfombra roja, el mármol, la caja fuerte más grande del país. Todos los que esquivó lo esperan dentro. Un último mandato, un último maletín.", "Il tappeto rosso, il marmo, la cassaforte più grande del Paese. Dentro lo aspettano tutti quelli che ha schivato. Un ultimo mandato, un'ultima valigetta.", "Der rote Teppich, der Marmor, der größte Tresor des Landes. Drinnen warten alle, denen er je entwischt ist. Eine letzte Amtszeit, ein letzter Koffer."),
    ("pickup.Tax", "Tax coin", "Imposto", "Impuesto", "Tassa", "Steuermünze"),
    ("pickup.Bag", "Cash bag", "Mala de dinheiro", "Bolsa de dinero", "Borsa di soldi", "Geldsack"),
    ("pickup.Immunity", "Immunity", "Imunidade", "Inmunidad", "Immunità", "Immunität"),
    ("pickup.Evidence", "Evidence", "Prova", "Prueba", "Prova", "Beweis"),
    ("pickup.Tax.help", "Collect them all to clear the stage", "Recolha todos para vencer a fase", "Recógelos todos para superar la fase", "Raccoglile tutte per vincere", "Alle einsammeln, um zu gewinnen"),
    ("pickup.Bag.help", "Worth $300, but not for long", "Vale $300, mas some logo", "Vale $300, pero dura poco", "Vale $300, ma sparisce presto", "300 $ wert, aber schnell weg"),
    ("pickup.Immunity.help", "For a few seconds, they run from you", "Por alguns segundos, eles fogem de você", "Unos segundos, ellos huyen de ti", "Per pochi secondi fuggono da te", "Kurz fliehen alle vor dir"),
    ("pickup.Evidence.help", "Destroy it under immunity or pay a fine", "Apague com imunidade ou pague multa", "Destrúyela con inmunidad o paga multa", "Distruggila con immunità o paghi", "Mit Immunität vernichten, sonst Strafe"),

    // Result screen: the newspaper. All names and headlines are fictional.
    ("news.paper", "THE DAILY EXCUSE", "O DIÁRIO DA DESCULPA", "EL DIARIO DE LA EXCUSA", "IL QUOTIDIANO DELLA SCUSA", "DIE TÄGLICHE AUSREDE"),
    ("news.cleared.CityHall", "CITY SAFE FOUND EMPTY", "COFRE DA CIDADE APARECE VAZIO", "LA CAJA DE LA CIUDAD, VACÍA", "CASSAFORTE DEL COMUNE VUOTA", "STADTKASSE LEER AUFGEFUNDEN"),
    ("news.cleared.Council", "COUNCIL VOTES ITSELF A RAISE", "CÂMARA APROVA AUMENTO PRÓPRIO", "LA CÁMARA SE SUBE EL SUELDO", "IL CONSIGLIO SI ALZA LO STIPENDIO", "STADTRAT ERHÖHT EIGENE BEZÜGE"),
    ("news.cleared.PublicWorks", "BRIDGE COSTS TRIPLE, STILL NO RIVER", "PONTE TRIPLICA DE PREÇO, FALTA O RIO", "EL PUENTE TRIPLICA SU PRECIO, SIN RÍO", "PONTE TRIPLICATO, MANCA IL FIUME", "BRÜCKE DREIMAL SO TEUER, FLUSS FEHLT"),
    ("news.cleared.Customs", "CONTAINER VANISHES IN BROAD DAYLIGHT", "CONTÊINER SOME EM PLENA LUZ DO DIA", "UN CONTENEDOR SE ESFUMA A PLENO DÍA", "CONTAINER SPARISCE IN PIENO GIORNO", "CONTAINER AM HELLEN TAG VERSCHWUNDEN"),
    ("news.cleared.Archive", "ARCHIVE LOSES LIGHT, THEN PAPERS", "ARQUIVO PERDE A LUZ E OS PAPÉIS", "EL ARCHIVO PIERDE LA LUZ Y LOS PAPELES", "ARCHIVIO: VIA LA LUCE, VIA LE CARTE", "ARCHIV OHNE STROM, DANN OHNE AKTEN"),
    ("news.cleared.Palace", "SEIJI-MAN RETIRES TO PRIVATE ISLAND", "SEIJI-MAN SE APOSENTA EM ILHA PRIVADA", "SEIJI-MAN SE RETIRA A SU ISLA PRIVADA", "SEIJI-MAN IN PENSIONE SULLA SUA ISOLA", "SEIJI-MAN ZIEHT AUF PRIVATINSEL"),
    ("outro.CityHall", "\"I am as surprised as you are,\" said Seiji-Man, wearing a new watch.", "\"Estou tão surpreso quanto vocês\", disse Seiji-Man, de relógio novo.", "\"Estoy tan sorprendido como ustedes\", dijo Seiji-Man, con reloj nuevo.", "\"Sono sorpreso quanto voi\", ha detto Seiji-Man, con un orologio nuovo.", "\"Ich bin genauso überrascht wie Sie\", sagte Seiji-Man mit neuer Armbanduhr."),
    ("outro.Council", "The motion passed in eleven seconds. The debate on school lunches was postponed again.", "A proposta passou em onze segundos. O debate sobre a merenda foi adiado de novo.", "La moción se aprobó en once segundos. El debate sobre los comedores escolares se aplazó otra vez.", "La mozione è passata in undici secondi. Il dibattito sulle mense scolastiche è stato rinviato di nuovo.", "Der Antrag ging in elf Sekunden durch. Die Debatte über Schulessen wurde wieder vertagt."),
    ("outro.PublicWorks", "Residents ask who paid for it. Residents did.", "Moradores perguntam quem pagou a conta. Foram os moradores.", "Los vecinos preguntan quién lo pagó. Lo pagaron los vecinos.", "I residenti chiedono chi ha pagato. Hanno pagato i residenti.", "Die Anwohner fragen, wer das bezahlt hat. Die Anwohner."),
    ("outro.Customs", "Officials confirm that forty tons of \"office supplies\" were never there.", "Autoridades confirmam que quarenta toneladas de \"material de escritório\" nunca existiram.", "Las autoridades confirman que cuarenta toneladas de \"material de oficina\" nunca existieron.", "Le autorità confermano che quaranta tonnellate di \"cancelleria\" non sono mai esistite.", "Behörden bestätigen: Vierzig Tonnen \"Büromaterial\" hat es nie gegeben."),
    ("outro.Archive", "The backup copies are fine, says the archive. They were kept in the same drawer.", "As cópias de segurança estão bem, diz o arquivo. Ficavam na mesma gaveta.", "Las copias de seguridad están bien, dice el archivo. Estaban en el mismo cajón.", "Le copie di riserva stanno bene, dice l'archivio. Erano nello stesso cassetto.", "Den Sicherungskopien geht es gut, sagt das Archiv. Sie lagen in derselben Schublade."),
    ("outro.Palace", "The country gets a budget hole and a bill. The prosecutor kept one last copy, and she never drinks decaf.", "O país fica com um rombo e a conta. A promotora guardou uma última cópia, e ela nunca toma descafeinado.", "El país se queda con un agujero y la factura. La fiscal guardó una última copia, y nunca toma descafeinado.", "Al Paese restano un buco e il conto. La procuratrice ha tenuto un'ultima copia, e non beve mai decaffeinato.", "Dem Land bleiben ein Loch im Haushalt und die Rechnung. Die Staatsanwältin behielt eine letzte Kopie, und sie trinkt nie koffeinfrei."),
    ("news.arrested.Investigator", "CAUGHT WITH HIS HANDS IN THE SAFE", "PEGO COM A MÃO NO COFRE", "CON LAS MANOS EN LA CAJA", "CON LE MANI NELLA CASSAFORTE", "MIT DEN HÄNDEN IM TRESOR"),
    ("news.arrested.Prosecutor", "PROSECUTOR WAS ONE STEP AHEAD", "PROMOTORA ESTAVA UM PASSO À FRENTE", "LA FISCAL IBA UN PASO POR DELANTE", "LA PROCURATRICE ERA UN PASSO AVANTI", "STAATSANWÄLTIN WAR SCHNELLER"),
    ("news.arrested.Auditor", "THE NUMBERS DID NOT ADD UP", "AS CONTAS NÃO FECHARAM", "LAS CUENTAS NO CUADRABAN", "I CONTI NON TORNAVANO", "DIE ZAHLEN GINGEN NICHT AUF"),
    ("news.arrested.PatrolCar", "END OF THE ROAD FOR SEIJI-MAN", "FIM DA LINHA PARA SEIJI-MAN", "FIN DEL CAMINO PARA SEIJI-MAN", "CAPOLINEA PER SEIJI-MAN", "ENDSTATION FÜR SEIJI-MAN"),
    ("result.arrested.Investigator", "The investigator followed the trail of coins all the way to the briefcase.", "O investigador seguiu o rastro de moedas até a maleta.", "El investigador siguió el rastro de monedas hasta el maletín.", "L'investigatore ha seguito la scia di monete fino alla valigetta.", "Der Ermittler folgte der Münzspur bis zum Koffer."),
    ("result.arrested.Prosecutor", "She was already waiting around the corner, with the paperwork filled in.", "Ela já esperava na esquina, com a papelada preenchida.", "Ya esperaba a la vuelta de la esquina, con los papeles rellenados.", "Lo aspettava già dietro l'angolo, con i moduli compilati.", "Sie wartete schon um die Ecke, mit ausgefüllten Formularen."),
    ("result.arrested.Auditor", "The auditor checked the sum three times. It was wrong three times.", "O auditor refez a soma três vezes. Deu errado três vezes.", "El auditor revisó la suma tres veces. Estaba mal las tres.", "Il revisore ha rifatto la somma tre volte. Era sbagliata tre volte.", "Der Prüfer rechnete dreimal nach. Dreimal stimmte es nicht."),
    ("result.arrested.PatrolCar", "He asked if he could at least ride in the front.", "Ele perguntou se podia ao menos ir no banco da frente.", "Preguntó si al menos podía ir en el asiento delantero.", "Ha chiesto se poteva almeno sedersi davanti.", "Er fragte, ob er wenigstens vorne sitzen dürfe."),
    ("result.money", "Money: {0}", "Dinheiro: {0}", "Dinero: {0}", "Denaro: {0}", "Geld: {0}"),
    ("result.fine", "Evidence left: {0}  ·  Fine: {1}", "Provas deixadas: {0}  ·  Multa: {1}", "Pruebas olvidadas: {0}  ·  Multa: {1}", "Prove rimaste: {0}  ·  Multa: {1}", "Beweise übrig: {0}  ·  Strafe: {1}"),
    ("result.noFine", "No evidence left", "Nenhuma prova restou", "No quedan pruebas", "Nessuna prova rimasta", "Keine Beweise übrig"),
    ("result.time", "Time: {0}", "Tempo: {0}", "Tiempo: {0}", "Tempo: {0}", "Zeit: {0}"),
    ("result.score", "Score: {0}", "Pontos: {0}", "Puntos: {0}", "Punti: {0}", "Punkte: {0}"),
    ("result.star.clear", "Cleared", "Completa", "Completa", "Completo", "Geschafft"),
    ("result.star.speedy", "Speedy", "Rápido", "Rápido", "Veloce", "Schnell"),
    ("result.star.clean", "Clean", "Ficha limpa", "Sin rastro", "Pulito", "Sauber"),
    ("result.newBest", "New best score!", "Novo recorde!", "¡Nuevo récord!", "Nuovo record!", "Neuer Rekord!"),
    ("result.unlocked", "Unlocked: {0}", "Liberada: {0}", "Desbloqueada: {0}", "Sbloccato: {0}", "Freigeschaltet: {0}"),
    ("result.quickPlayNote", "Quick play earns favors, not stars.", "O jogo rápido dá favores, não estrelas.", "La partida rápida da favores, no estrellas.", "La partita veloce dà favori, non stelle.", "Schnelles Spiel gibt Gefallen, keine Sterne."),
    ("result.next", "Next: {0}", "Próxima: {0}", "Siguiente: {0}", "Avanti: {0}", "Weiter: {0}"),
    ("result.retry", "Try again", "Tentar de novo", "Reintentar", "Riprova", "Nochmal"),
    ("result.shop", "Shop", "Loja", "Tienda", "Negozio", "Laden"),
    ("result.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),

    // During a run.
    ("hud.career", "Career", "Carreira", "Carrera", "Carriera", "Karriere"),
    ("hud.quickPlay", "Quick play", "Jogo rápido", "Partida rápida", "Partita veloce", "Schnelles Spiel"),
    ("hud.par", "par {0}", "alvo {0}", "objetivo {0}", "obiettivo {0}", "Ziel {0}"),
    ("hud.evidence", "Evidence", "Provas", "Pruebas", "Prove", "Beweise"),
    ("hud.lives", "Habeas corpus", "Habeas corpus", "Habeas corpus", "Habeas corpus", "Habeas Corpus"),
    ("hud.immunity", "Parliamentary Immunity", "Imunidade Parlamentar", "Inmunidad Parlamentaria", "Immunità Parlamentare", "Parlamentarische Immunität"),
    ("run.cleared", "CLEANED OUT!", "LIMPOU TUDO!", "¡TODO LIMPIO!", "RIPULITO!", "ABGERÄUMT!"),
    ("run.arrested", "ARRESTED!", "PRESO!", "¡ARRESTADO!", "ARRESTATO!", "VERHAFTET!"),
    ("run.immunity", "Parliamentary Immunity! Now they run.", "Imunidade Parlamentar! Agora eles correm.", "¡Inmunidad Parlamentaria! Ahora corren ellos.", "Immunità Parlamentare! Ora scappano loro.", "Immunität! Jetzt rennen sie."),
    ("run.shredded", "Evidence destroyed!", "Prova apagada!", "¡Prueba destruida!", "Prova distrutta!", "Beweis vernichtet!"),
    ("run.cleanRecord", "No evidence left: a spotless record!", "Nenhuma prova restante: ficha limpa!", "No quedan pruebas: ¡historial impecable!", "Nessuna prova rimasta: fedina pulita!", "Keine Beweise mehr: weiße Weste!"),
    ("run.evidenceDenied", "You need immunity to destroy evidence.", "Você precisa de imunidade para apagar provas.", "Necesitas inmunidad para destruir pruebas.", "Serve l'immunità per distruggere le prove.", "Beweise vernichten geht nur mit Immunität."),
    ("run.coffee", "Coffee break! They stop chasing for a moment.", "Pausa para o café! Eles dão uma trégua.", "¡Pausa para el café! Te dan un respiro.", "Pausa caffè! Ti danno tregua.", "Kaffeepause! Sie lassen kurz von dir ab."),
    ("run.habeasCorpus", "Released on habeas corpus!", "Solto por habeas corpus!", "¡Libre por habeas corpus!", "Rilasciato con habeas corpus!", "Dank Habeas Corpus wieder frei!"),
    ("run.transferred.Investigator", "Investigator transferred to a desk job!", "Investigador transferido para o arquivo morto!", "¡Investigador trasladado a una oficina!", "Investigatore trasferito in ufficio!", "Ermittler in den Innendienst versetzt!"),
    ("run.transferred.Prosecutor", "Prosecutor moved to another case!", "Promotora afastada do caso!", "¡Fiscal apartada del caso!", "Procuratrice rimossa dal caso!", "Staatsanwältin vom Fall abgezogen!"),
    ("run.transferred.Auditor", "Auditor sent to count paper clips!", "Auditor enviado para contar clipes!", "¡Auditor enviado a contar clips!", "Revisore mandato a contare graffette!", "Prüfer zählt jetzt Büroklammern!"),

    // Quick play.
    ("quick.title", "Quick play", "Jogo rápido", "Partida rápida", "Partita veloce", "Schnelles Spiel"),
    ("quick.stage", "Stage", "Fase", "Fase", "Livello", "Stufe"),
    ("quick.speed", "Speed", "Velocidade", "Velocidad", "Velocità", "Tempo"),
    ("quick.chasers", "Chasers", "Perseguidores", "Perseguidores", "Inseguitori", "Verfolger"),
    ("quick.immunity", "Immunity", "Imunidade", "Inmunidad", "Immunità", "Immunität"),
    ("quick.lives", "Habeas corpus", "Habeas corpus", "Habeas corpus", "Habeas corpus", "Habeas Corpus"),
    ("quick.bags", "Cash bags", "Malas de dinheiro", "Bolsas de dinero", "Borse di soldi", "Geldsäcke"),
    ("quick.start", "Start!", "Começar!", "¡Empezar!", "Via!", "Los!"),
    ("quick.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("quick.stage.help", "Only stages opened in the career can be picked.", "Só as fases abertas na carreira podem ser escolhidas.", "Solo se pueden elegir las fases abiertas en la carrera.", "Si possono scegliere solo i livelli aperti nella carriera.", "Nur in der Karriere geöffnete Stufen sind wählbar."),
    ("quick.speed.help", "Changes everybody: Seiji-Man and the chasers.", "Muda para todos: Seiji-Man e os perseguidores.", "Cambia para todos: Seiji-Man y los perseguidores.", "Vale per tutti: Seiji-Man e gli inseguitori.", "Gilt für alle: Seiji-Man und die Verfolger."),
    ("quick.chasers.help", "Calm: slower and distracted. Relentless: faster and almost never wrong.", "Calmos: mais lentos e distraídos. Implacáveis: mais rápidos e quase nunca erram.", "Tranquilos: más lentos y distraídos. Implacables: más rápidos y casi nunca fallan.", "Calmi: più lenti e distratti. Implacabili: più veloci e quasi infallibili.", "Ruhig: langsamer und abgelenkt. Gnadenlos: schneller und fast fehlerfrei."),
    ("quick.immunity.help", "How long each decree lasts: 60%, 100% or 160% of the stage's time.", "Quanto dura cada decreto: 60%, 100% ou 160% do tempo da fase.", "Cuánto dura cada decreto: 60%, 100% o 160% del tiempo de la fase.", "Quanto dura ogni decreto: 60%, 100% o 160% del tempo del livello.", "Wie lange ein Dekret gilt: 60%, 100% oder 160% der Zeit der Stufe."),
    ("quick.lives.help", "Arrests you can take: each one costs a habeas corpus.", "Prisões que você aguenta: cada uma custa um habeas corpus.", "Arrestos que aguantas: cada uno cuesta un habeas corpus.", "Arresti che puoi subire: ognuno costa un habeas corpus.", "So oft darfst du verhaftet werden: jedes Mal kostet ein Habeas Corpus."),
    ("quick.bags.help", "Bags of $300 that appear for a few seconds.", "Malas de $300 que aparecem por alguns segundos.", "Bolsas de $300 que aparecen unos segundos.", "Borse da $300 che appaiono per pochi secondi.", "Säcke mit 300 $, die kurz auftauchen."),
    ("quick.start.help", "Quick play earns favors but no stars.", "O jogo rápido dá favores, mas não estrelas.", "La partida rápida da favores, pero no estrellas.", "La partita veloce dà favori ma non stelle.", "Schnelles Spiel gibt Gefallen, aber keine Sterne."),
    ("quick.back.help", "Your choices are saved.", "Suas escolhas ficam salvas.", "Tus elecciones se guardan.", "Le tue scelte vengono salvate.", "Deine Auswahl wird gespeichert."),
    ("speed.Slow", "Slow", "Lenta", "Lenta", "Lenta", "Langsam"),
    ("speed.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("speed.Fast", "Fast", "Rápida", "Rápida", "Veloce", "Schnell"),
    ("chasers.Calm", "Calm", "Calmos", "Tranquilos", "Calmi", "Ruhig"),
    ("chasers.Normal", "Normal", "Normais", "Normales", "Normali", "Normal"),
    ("chasers.Relentless", "Relentless", "Implacáveis", "Implacables", "Implacabili", "Gnadenlos"),
    ("immunity.Short", "Short", "Curta", "Corta", "Breve", "Kurz"),
    ("immunity.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("immunity.Long", "Long", "Longa", "Larga", "Lunga", "Lang"),

    // Shop.
    ("shop.title", "Shop", "Loja", "Tienda", "Negozio", "Laden"),
    ("shop.shelf", "Shelf", "Prateleira", "Estante", "Scaffale", "Regal"),
    ("shop.wearing", "Wearing", "Usando", "Puesto", "Indossato", "Angezogen"),
    ("shop.owned", "Owned", "Comprado", "Comprado", "Posseduto", "Gekauft"),
    ("shop.price", "{0} favors", "{0} favores", "{0} favores", "{0} favori", "{0} Gefallen"),
    ("shop.bought", "Bought: {0}", "Comprado: {0}", "Comprado: {0}", "Acquistato: {0}", "Gekauft: {0}"),
    ("shop.missing", "{0} favors short", "Faltam {0} favores", "Faltan {0} favores", "Mancano {0} favori", "Es fehlen {0} Gefallen"),
    ("shop.progress", "{0}/{1} items  ·  {2} favors earned", "{0}/{1} itens  ·  {2} favores ganhos", "{0}/{1} objetos  ·  {2} favores ganados", "{0}/{1} oggetti  ·  {2} favori guadagnati", "{0}/{1} Items  ·  {2} Gefallen verdient"),
    ("shop.hint", "Cosmetics only: they never change the rules.", "Só visual: nunca muda as regras.", "Solo estética: nunca cambia las reglas.", "Solo estetica: non cambia mai le regole.", "Nur Optik: ändert nie die Regeln."),
    ("shop.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("shelf.Suit", "Suits", "Ternos", "Trajes", "Abiti", "Anzüge"),
    ("shelf.Tie", "Ties", "Gravatas", "Corbatas", "Cravatte", "Krawatten"),
    ("shelf.Hat", "Hats", "Chapéus", "Sombreros", "Cappelli", "Hüte"),
    ("shelf.Face", "Faces", "Rostos", "Rostros", "Volti", "Gesichter"),
    ("shelf.Trail", "Trail", "Rastro", "Estela", "Scia", "Spur"),
    ("item.Suit.Navy", "Navy", "Azul-marinho", "Azul marino", "Blu navy", "Marineblau"),
    ("item.Suit.Charcoal", "Charcoal", "Grafite", "Gris carbón", "Antracite", "Anthrazit"),
    ("item.Suit.Burgundy", "Burgundy", "Vinho", "Burdeos", "Bordeaux", "Weinrot"),
    ("item.Suit.Cream", "Cream linen", "Linho creme", "Lino crema", "Lino crema", "Cremeleinen"),
    ("item.Suit.Emerald", "Emerald", "Esmeralda", "Esmeralda", "Smeraldo", "Smaragd"),
    ("item.Suit.Purple", "Purple", "Roxo", "Morado", "Viola", "Violett"),
    ("item.Suit.Pinstripe", "Pinstripe", "Risca de giz", "Raya diplomática", "Gessato", "Nadelstreifen"),
    ("item.Suit.Gold", "Solid gold", "Ouro maciço", "Oro macizo", "Oro massiccio", "Massivgold"),
    ("item.Tie.Red", "Red", "Vermelha", "Roja", "Rossa", "Rot"),
    ("item.Tie.Blue", "Blue", "Azul", "Azul", "Blu", "Blau"),
    ("item.Tie.Stripes", "Stripes", "Listras", "Rayas", "Strisce", "Streifen"),
    ("item.Tie.Dots", "Dots", "Bolinhas", "Lunares", "Pois", "Punkte"),
    ("item.Tie.BowTie", "Bow tie", "Borboleta", "Pajarita", "Papillon", "Fliege"),
    ("item.Tie.Banknote", "Banknote", "Cédula", "Billete", "Banconota", "Geldschein"),
    ("item.Hat.None", "No hat", "Sem chapéu", "Sin sombrero", "Senza cappello", "Kein Hut"),
    ("item.Hat.Cap", "Campaign cap", "Boné de campanha", "Gorra de campaña", "Berretto elettorale", "Wahlkampfkappe"),
    ("item.Hat.Panama", "Panama", "Panamá", "Panamá", "Panama", "Panamahut"),
    ("item.Hat.PartyHat", "Party hat", "Chapéu de festa", "Gorro de fiesta", "Cappellino da festa", "Partyhut"),
    ("item.Hat.TopHat", "Top hat", "Cartola", "Chistera", "Cilindro", "Zylinder"),
    ("item.Hat.Halo", "Halo", "Auréola", "Aureola", "Aureola", "Heiligenschein"),
    ("item.Hat.Crown", "Crown", "Coroa", "Corona", "Corona", "Krone"),
    ("item.Face.Smile", "Official smile", "Sorriso oficial", "Sonrisa oficial", "Sorriso ufficiale", "Offizielles Lächeln"),
    ("item.Face.Mustache", "Mustache", "Bigode", "Bigote", "Baffi", "Schnurrbart"),
    ("item.Face.Glasses", "Glasses", "Óculos", "Gafas", "Occhiali", "Brille"),
    ("item.Face.Monocle", "Monocle", "Monóculo", "Monóculo", "Monocolo", "Monokel"),
    ("item.Face.Sunglasses", "Sunglasses", "Óculos escuros", "Gafas de sol", "Occhiali da sole", "Sonnenbrille"),
    ("item.Face.Mask", "Bandit mask", "Máscara de bandido", "Antifaz", "Maschera da ladro", "Räubermaske"),
    ("item.Trail.None", "No trail", "Sem rastro", "Sin estela", "Nessuna scia", "Keine Spur"),
    ("item.Trail.Papers", "Loose papers", "Papéis soltos", "Papeles sueltos", "Fogli sparsi", "Lose Papiere"),
    ("item.Trail.Coins", "Coins", "Moedas", "Monedas", "Monete", "Münzen"),
    ("item.Trail.Confetti", "Confetti", "Confete", "Confeti", "Coriandoli", "Konfetti"),
    ("item.Trail.Banknotes", "Banknotes", "Cédulas", "Billetes", "Banconote", "Geldscheine"),
};

var root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
var folder = Path.Combine(root, "src", "SeijiMan", "Content", "Lang");
Directory.CreateDirectory(folder);

var seen = new HashSet<string>();
foreach (var entry in texts)
{
    if (!seen.Add(entry.Key))
    {
        throw new InvalidOperationException($"Duplicate key: {entry.Key}");
    }
}

// Keep accents readable in the files instead of \u00e9 escapes.
var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
for (var language = 0; language < codes.Length; language++)
{
    var table = new Dictionary<string, string>();
    foreach (var entry in texts)
    {
        table[entry.Key] = language switch
        {
            0 => entry.En,
            1 => entry.Pt,
            2 => entry.Es,
            3 => entry.It,
            _ => entry.De,
        };
    }

    var path = Path.Combine(folder, $"{codes[language]}.json");
    File.WriteAllText(path, JsonSerializer.Serialize(table, options) + "\n");
    Console.WriteLine($"{path}: {table.Count} texts");
}
