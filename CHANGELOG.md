# Changelog / Список изменений

## 4.1.0
- RU: итоги игры в чате: когда хост возвращается в лобби, мод пишет, кто какую роль играл, жив ли он и сколько у него убийств. Включается в настройках игры («Итоги игры в чате», по умолчанию включено).
- EN: game summary in chat: when the host returns to the lobby the mod lists who played which role, whether they survived and their kill count. Toggle it in the game settings ("Game summary in chat", on by default).
- RU: новая роль предателя Ключ: питомцем убивает ближайшего не-предателя и выбрасывает его тело в космос, о теле нельзя доложить.
- EN: new impostor role Key: with the pet it kills the nearest non-impostor and ejects the body into space, so it cannot be reported.
- RU: вкладка «Мини-игры» вернулась в ноутбук. В ней режим «Туман»: у всех игроков обзор равен нулю на всю игру, не видно ни игроков, ни тел. Включается в настройках, по умолчанию выключен. Кнопки вкладок в ноутбуке стали меньше и больше не налезают друг на друга.
- EN: the Mini-games tab is back in the laptop. It has the Fog mode: everyone's vision is zero for the whole game, players and bodies cannot be seen. Toggle it in the settings, off by default. The laptop tab buttons are smaller and no longer overlap.
- RU: новая роль призрака Кричащий ангел (мирный призрак): командой /curse ID или кнопкой проклинает живого игрока, предателя или мирного. На 5 секунд он теряет зрение и ничего не видит. Использований 3, перезарядка 30 с. Хоста проклясть нельзя.
- EN: new ghost role Screaming Angel (crewmate ghost): with /curse ID or the button it curses a living player, an impostor or a crewmate. For 5 seconds he loses his sight and sees nothing. Uses 3, cooldown 30 s. The host cannot be cursed.
- RU: призраки: у каждой роли призрака появился «Шанс (%)» на вкладке «Призраки», как у обычных ролей (по умолчанию 100). Выдача роли теперь по шансу: роли по очереди в случайном порядке, кому выпало, тот и достаётся; если не выпало никому, работает обычный призрак. Хост, если погибнет, тоже получает роль призрака.
- EN: ghosts: every ghost role now has a "Chance (%)" on the Ghosts tab, like regular roles (100 by default). Roles are rolled one by one in random order and the first that hits is given; if none hits, the plain ghost applies. The host also gets a ghost role after dying.
- RU: автопроверка расширена: сверяет страницы и номера вкладок ноутбука, каждую настройку (название на двух языках, значение, диапазон, повтор ключей), роли призраков и их команды, список ролей с питомцем и мини-игры. В практике дополнительно проверяет, что «Туман» реально ставит обзор в ноль и возвращает прежний, и показывает пример итогов игры. Итог пишется в AshesOfDisaster_selftest.log.
- EN: the self-test is extended: it checks the laptop pages and tab numbers, every setting (names in both languages, value, range, duplicate keys), ghost roles and their commands, the pet role list and mini-games. In practice mode it also checks that Fog really sets vision to zero and restores it, and prints a game summary preview. The result goes to AshesOfDisaster_selftest.log.
- RU: по логу автопроверки исправлено: у Охотника шанс роли и шанс попасть делили один ключ в конфиге и менялись вместе (шанс попасть теперь отдельная настройка и сбросится к 60); у Строителя, Психолога, Сварщика и Облака в статусе игрока теперь первое предложение описания роли вместо пустоты; из списка ролей с питомцем убраны несуществующие роли; автопроверка больше не ругается на скрытые настройки.
- EN: fixed after the self-test log: the Hunter role chance and hit chance shared one config key and changed together (the hit chance is now its own setting and resets to 60); Builder, Psychologist, Welder and Cloud now show the first sentence of their description as the status instead of nothing; roles that do not exist were removed from the pet role list; the self-test no longer complains about hidden settings.
- RU: порядок в коде: исходники разложены по папкам (Roles, Gamemodes, Patches, Modules), классы с номерами в названии переименованы по смыслу (Extra33 → ExtraRoles, Roles30 → ClassicRoles, Roles75 → ExpansionRoles, NR → RoleHub, Psy → Psychologist), у десяти новых ролей названия переменных стали обычными. Поведение мода не менялось.
- EN: code tidy-up: the sources are split into folders (Roles, Gamemodes, Patches, Modules), classes with numbers in their names are renamed by meaning (Extra33 → ExtraRoles, Roles30 → ClassicRoles, Roles75 → ExpansionRoles, NR → RoleHub, Psy → Psychologist), and the ten new roles use ordinary variable names. The mod behaves the same.

## 4.0.0
- RU: большое обновление, 10 новых ролей, все работают от питомца. Мирные: Магнит (притягивает игроков вокруг), Радар (сколько игроков рядом и в какой комнате ближайший), Страж (щит ближайшему игроку), Снеговик (замораживает ближайшего). Предатели: Крюк (подтягивает жертву к себе), Толкач (отбрасывает ближайшего), Оглушитель (замораживает игроков рядом на 2 с). Мистики: Меняла (меняет тебя местами с ближайшим), Тасовщик (меняет местами двух игроков), Искривитель (отправляет тебя и ближайшего к случайным дверям). Игроков никогда не сдвигает сквозь стены и не трогает тех, кто в люке.
- RU: вкладка «Мини-игр» убрана из ноутбука, мини-игры в лобби теперь всегда включены.
- EN: big update, 10 new roles, all use the pet. Crew: Magnet (pulls players around you), Radar (how many players are near and which room the closest one is in), Guardian (a shield for the nearest player), Snowman (freezes the nearest player). Impostors: Hook (drags a victim to you), Shover (shoves the nearest player away), Stunner (freezes nearby players for 2 s). Mystics: Exchanger (swaps you with the nearest player), Shuffler (swaps two players), Warper (sends you and the nearest player to random doors). Players are never moved through walls and players inside a vent are left alone.
- EN: the Mini-games tab is removed from the laptop, lobby mini-games are now always on.
- RU: обновлена ссылка на Discord-сервер.
- EN: the Discord server link is updated.
- RU: в README доля ИИ в проекте указана как 35%.
- EN: the README now states the share of AI in the project as 35%.

## 3.69
- RU: исправления. Вентилятор: если проверка стены даёт сбой, игрока больше не телепортирует сквозь стену, а сдутые игроки получают подсказку. Вымогатель: пассивка тоже соблюдает лимит в 2 взлома. Чумной доктор: вылеченный от взлома Вымогателя игрок больше не ждёт выкуп, ему приходит сообщение. Поправлены отступы в коде.
- EN: fixes. Fan: if the wall check fails a player is no longer teleported through a wall, and blown players get a hint. Ransom: the passive now respects the limit of 2 hacks. Plague Doctor: a player cured of a Ransom hack no longer waits for the ransom demand and is told about it. Code indentation fixed.

## 3.68
- RU: новая роль Вентилятор (мирный). Питомец сдувает всех игроков в радиусе 3 м: они отлетают от него на 4 м, стена останавливает раньше. Радиус и силу можно менять в настройках.
- EN: new role Fan (crew). The pet blows away every player within 3 m: they fly 4 m away from it, a wall stops them earlier. Radius and force can be changed in the options.

## 3.67
- RU: новые роли. Чумной доктор (мирный): питомец лечит ближайшего заражённого (вирус и чуму). Без вируса в игре шанс его появления ниже (настройка «Шанс без вируса», по умолчанию 40% от обычного), с вирусом обычный. Патоген (команда вирусов): питомец сразу заражает ближайшего, его штамм устойчив к лечению доктора, а заражённые передают вирус за 4 секунды. Исправлено: Мутант теперь настоящий предатель-нейтрал (иначе убийство не работало) и не использует несуществующую константу.
- EN: new roles. Plague Doctor (crew): the pet cures the nearest infected player (virus and plague). Without a virus in the game its spawn chance is lower (option "Chance without a virus", default 40% of normal), with a virus it is normal. Pathogen (virus team): the pet infects the nearest player at once, its strain resists the doctor's cure, and infected players spread it in 4 seconds. Fixed: the Mutant is now a real impostor-neutral (its kill did not work otherwise) and no longer uses an undefined constant.

## 3.66
- RU: новая роль команды вирусов Мутант (нейтрал). Сначала Личинка, очень слабая: питомец заражает только вплотную (до 0,9 м), заражённые передают вирус за 14 секунд. После 2-го собрания (настройка «Мутация после собрания №») мутирует: питомец одной кнопкой убивает ближайшего игрока (до 1,6 м, щит спасает). Победа как у всей команды: заражены все живые.
- EN: new virus-team role Mutant (neutral). It starts as a very weak Larva: the pet infects only point-blank (within 0.9 m), infected players spread the virus in 14 seconds. After the 2nd meeting (option "Mutation after meeting #") it mutates: the pet kills the nearest player with one button (within 1.6 m, a shield saves him). Wins like the whole team: every living player is infected.

## 3.65
- RU: новая роль команды вирусов Вымогатель (нейтрал). Питомец взламывает ближайшего игрока: он заражён и получает требование выкупа (простоять рядом 3 с, предатель может вместо этого совершить убийство). Не оплатили за 60 секунд (настройка), Вымогатель убивает. На собраниях время стоит. Пассивка: кто применит способность рядом с Вымогателем (до 4 м), получает взлом, а способность отменяется.
- EN: new virus-team role Ransom (neutral). The pet hacks the nearest player: he is infected and gets a ransom demand (stand next to him for 3 s, an impostor may commit a kill instead). Unpaid in 60 seconds (option), the Ransom kills him. The timer stops during meetings. Passive: anyone who uses an ability within 4 m of a Ransom gets hacked and the ability is cancelled.

## 3.64
- RU: коды комнат и жалобы теперь могут идти через сервис-посредник (папка relay, Cloudflare Worker): мод шлёт данные сервису, а адреса вебхуков Discord хранятся только на сервере и больше не лежат в DLL. Адрес сервиса задаётся в Embedded.cs или строкой relay=... в файле секретов. Без него работает как раньше (свой вебхук в файле секретов).
- EN: room codes and reports can now go through a relay service (relay folder, a Cloudflare Worker): the mod sends data to the service while the Discord webhook addresses stay on the server and are no longer inside the DLL. The service address is set in Embedded.cs or with the line relay=... in the secrets file. Without it everything works as before (your own webhook in the secrets file).

## 3.63
- RU: исправлено: после конца игры статус комнаты в Discord больше не меняется на «Закрыта», пока комната существует (экран итогов и возврат в лобби считаются открытой комнатой).
- EN: fixed: after a game ends the room status in Discord no longer turns to "Closed" while the room exists (the end screen and returning to the lobby count as an open room).

## 3.62
- RU: сообщение о комнате в Discord показывает имя хоста (ждёт, пока имя появится, и больше не пишет «?») и живой статус: «Открыта, лобби», «Идёт игра» или «Закрыта». Сообщение само обновляется раз в 30 секунд и при закрытии комнаты.
- EN: the room message in Discord shows the host name (it waits until the name is known and no longer writes "?") and a live status: "Open, lobby", "In game" or "Closed". The message updates itself every 30 seconds and when the room closes.

## 3.61
- RU: у каждой вкладки ноутбука свой цвет: Система серо-голубая, Игра синяя, Мирные бирюзовые, Предатели красные, Нейтралы оранжевые, Призраки светло-серые, Мини-игры розовые, Мистики фиолетовые, Музыка жёлтая, Вирусы зелёные.
- EN: every tab of the laptop has its own color: System grey-blue, Game blue, Crewmates teal, Impostors red, Neutrals orange, Ghosts light grey, Mini-games pink, Mystics purple, Music yellow, Virus green.
- RU: команда вирусов получила свою вкладку «Вирусы» в ноутбуке настроек (светло-зелёная) и свою группу в /r (/r 6).
- EN: the virus team now has its own "Virus" tab in the settings laptop (light green) and its own group in /r (/r 6).

## 3.60
- RU: новая слабая роль команды вирусов Спора (нейтрал). Питомец оставляет невидимую спору на 60 секунд (не больше 2), первый, кто пройдёт рядом, заражается. Заражённый передаёт вирус медленно: 6 секунд рядом с другим игроком. Победа: заразить всех живых игроков; метки заражённых видны над твоим именем.
- EN: new weak virus-team role Spore (neutral). The pet leaves an invisible spore for 60 seconds (max 2), the first one to pass nearby gets infected. An infected player spreads the virus slowly: 6 seconds near another player. Win: infect every living player; infected players are marked above your name.

## 3.59
- RU: новая роль команды вирусов Скибиди (нейтрал). Питомец запускает песню на 10 секунд, раз в 30 секунд: кто подошёл ближе 3,5 м, заражается. Заражённый передаёт вирус другим медленно: надо простоять рядом 10 секунд. Победа: заразить всех живых игроков; над твоим именем видно, кто заражён; вирус не снимается собранием и распространяется даже после твоей смерти.
- EN: new virus-team role Skibidi (neutral). The pet starts a song for 10 seconds, once per 30 seconds: anyone within 3.5 m gets infected. An infected player passes the virus slowly: he must stand near another player for 10 seconds. Win: infect every living player; you see who is infected above your name; the virus is not removed by a meeting and keeps spreading even after you die.

## 3.54
- RU: новая роль мистика Таймстоп. Питомец останавливает время: остальные игроки замирают (по умолчанию на 5 секунд, настраивается), таймеры меток и ловушек тоже стоят. 3 использования, перезарядка 90 с.
- EN: new mystic role Time Stop. The pet stops time: the other players freeze (5 seconds by default, adjustable), timers of marks and traps stop too. 3 uses, cooldown 90 s.

## 3.51
- RU: две новые роли мирных. Принтер: питомец печатает метку (Ловушка, Вспышка, Журнал), вид метки меняется входом в люк; Журнал открывается после 2 собраний и на собрании называет, кто проходил рядом. Кнопка: питомец касается игрока рядом, и его способность срабатывает мгновенно.
- EN: two new crewmate roles. Printer: the pet prints a mark (Trap, Flash, Log), the kind is changed by entering a vent; the Log unlocks after 2 meetings and names who passed by at the meeting. Button: the pet touches a nearby player and his ability fires at once.

## 3.50
- RU: 40 новых ролей, по 10 на каждый класс (мирные, предатели, нейтралы, мистики), у каждой своя способность. Все новые нейтралы убийцы со своими условиями. Роли с целью или с поставленной меткой работают от питомца, остальные от кнопок игры.
- RU: Жнец переделан: питомец ставит метку на любого игрока (до 4 м), через 25 секунд метка убивает. Перезарядка 30 с, после 2 убитых 20 с, после 4 убитых 15 с.
- EN: 40 new roles, 10 per class (crewmates, impostors, neutrals, mystics), each with its own ability. All new neutrals are killers with their own conditions. Roles with a target or a placed mark use the pet, the rest use the game buttons.
- EN: Reaper reworked: the pet puts a mark on any player (within 4 m), and the mark kills him after 25 seconds. Cooldown 30 s, 20 s after 2 kills, 15 s after 4 kills.

## 3.49
- RU: вкладка «Музыка» зелёная; пока играет своя музыка, музыка игры выключена.
- EN: the "Music" tab is green; the game music is muted while your own track plays.
- RU: своя музыка. Положи mp4, m4a, mp3, wav или wma в папку BepInEx/AshesMusic, в ноутбуке настроек (хост) открой вкладку «Музыка»: стрелками выбери трек, есть громкость и повтор. Музыку слышит только хост, у остальных игроков мода нет.
- EN: your own music. Put mp4, m4a, mp3, wav or wma files into BepInEx/AshesMusic, open the "Music" tab in the settings laptop (host): pick a track with the arrows, there are volume and repeat options. Only the host hears it, other players have no mod.

## 3.48
- RU: /report теперь доступна всем игрокам: жалоба уходит в Discord с именем жалобщика; одна жалоба в минуту от игрока.
- EN: /report is now available to every player: the report goes to Discord with the reporter's name; one report per minute per player.
- RU: отправка кода комнаты в Discord теперь включена по умолчанию (нужен адрес вебхука в AshesOfDisaster.secrets.txt: строка roomcodes=...).
- EN: sending the room code to Discord is now on by default (needs the webhook address in AshesOfDisaster.secrets.txt: line roomcodes=...).

## 3.47
**EN**
- New ghost role for crewmates: **Ghost Artist** (Художник). It puts marks on the map where the ghost stands (/mark or the protect button). All living players see the marks until the next meeting.

**RU**
- Новая роль призраков для мирных: **Художник**. Ставит метки на карте там, где стоит призрак (/mark или кнопка защиты). Все живые игроки видят метки до следующего собрания.

## 3.46
**EN**
- Roles that kill, place objects, work with doors or target a player or body keep the pet. All other abilities are on game buttons: impostor-team roles use the shapeshift button (the look does not change), the rest enter any vent (you are thrown out at once), ghosts use the protect button on a player. Option "ButtonAbilities" in the Game tab turns the buttons off and brings the pet back for everyone.
- Ghost roles are given to every ghost (when the role is on); no more typing commands, the protect button does the job.
- Neutrals can no longer start sabotages. Neutrals and impostors no longer see each other, while impostors still see impostors.
- Texts mention the ability button instead of the pet.

**RU**
- Роли, которые убивают, ставят предметы, работают с дверями или действуют на игрока или тело, остаются на питомце. Остальные способности на кнопках игры: роли предателей используют кнопку смены облика (облик не меняется), прочие входят в любой люк (сразу выкидывает обратно), призраки жмут кнопку защиты на игроке. Настройка «ButtonAbilities» во вкладке «Игра» отключает кнопки и возвращает питомца всем.
- Роли призраков выдаются каждому призраку (если роль включена); вводить команды не нужно, всё делает кнопка защиты.
- Нейтралы больше не могут запускать саботажи. Нейтралы и предатели не видят друг друга, а предатели по-прежнему видят предателей.
- В текстах вместо питомца упоминается кнопка способности.

## 3.45
**EN**
- Removed several roles and everything tied to them.
- Freeman carrying the crystal and Hobbyhorse in a gallop can no longer pass through walls; smoother slowdown for Freeman and a steadier speed boost for Hobbyhorse.
- The host no longer gets pop-up notices about kills.

**RU**
- Убрано несколько ролей и всё, что с ними связано.
- Фримен с кристаллом и Хобихорсер в галопе больше не проходят сквозь стены; Фримен замедляется плавнее, ускорение Хобихорсера стало ровнее.
- Хосту больше не показываются всплывающие сообщения об убийствах.

## 3.44
**EN**
- Auto test now starts in practice mode as soon as the map is loaded (the practice room reports the lobby state, so it never started before) and the mod no longer resets roles while the test runs. It logs why it is waiting every 20 s.

**RU**
- Автотест теперь стартует в практике, как только загрузилась карта (практика сообщает состояние «лобби», поэтому раньше он не запускался), а мод не сбрасывает роли во время теста. Каждые 20 секунд пишет в лог, чего ждёт.

## 3.43
**EN**
- Fixed duplicate role ids found by the self-test: the second Lurer is now **Beguiler** (Заманщик) and the second Alarmist is now **Alarmer** (Тревожник), so each role has its own code and settings.

**RU**
- Исправлены дубли ролей, найденные самопроверкой: второй Приманщик теперь **Заманщик** (Beguiler), а второй Паникёр теперь **Тревожник** (Alarmer), у каждой роли свой код и свои настройки.

## 3.42
**EN**
- Build fix: missing `using` lines in SelfTest, RoomCode and NeutralMask.

**RU**
- Исправление сборки: не хватало строк `using` в SelfTest, RoomCode и NeutralMask.

## 3.41
**EN**
- Hobbyhorse looks like a horse: a picture made of coloured blocks under the nickname, shown to everyone. Config: `HorseCostume`, `HorseCostumeSize`, `HorseCostumeShift` (Experimental).

**RU**
- Хобихорсер выглядит как лошадь: картинка из цветных блоков под ником, её видят все. Настройки: `HorseCostume`, `HorseCostumeSize`, `HorseCostumeShift` (раздел Experimental).

## 3.40
**EN**
- New crew role **Hobbyhorse**: the pet starts a gallop (about twice the speed, stamina drains), knocks down players on the way, winded horse rests. 139 roles now.

**RU**
- Новая мирная роль **Хобихорсер**: питомец включает галоп (скорость примерно вдвое выше, силы тратятся), по пути сбивает игроков, выдохшийся конь отдыхает. Теперь 139 ролей.

## 3.39
**EN**
- New crew role **Newton**: an electric shield inside Electrical, the pet outside switches the mode, the pet inside completes tasks (yours and other crewmates in the room) or freezes everyone in the room and fixes the lights. 138 roles now.

**RU**
- Новая мирная роль **Ньютон**: электрический щит в электрощитовой, питомец снаружи переключает режим, питомец внутри выполняет задания (твои и мирных в комнате) или замораживает всех в комнате и чинит свет. Теперь 138 ролей.

## 3.38
**EN**
- New crew role **Bot**: a bot completes your tasks for you, one about every 50 seconds. 137 roles now.

**RU**
- Новая мирная роль **Бот**: бот сам выполняет твои задания, примерно одно за 50 секунд. Теперь 137 ролей.

## 3.37
**EN**
- Build fix: the self-test log now subscribes to the mod's own log source instead of implementing ILogListener (that interface differs between BepInEx builds). Only the mod's own warnings and errors are logged.

**RU**
- Исправление сборки: лог самопроверки теперь подписывается на собственный источник логов мода, а не реализует ILogListener (этот интерфейс отличается в разных сборках BepInEx). Пишутся только предупреждения и ошибки самого мода.

## 3.36
**EN**
- Room code sharing: the same code cannot be sent twice within an hour, at least 30 s between sends, at most 6 sends per hour. The new `/share` command shows whether sharing is on, whether the webhook address is set, the last sent code and the sends left.

**RU**
- Отправка кода комнаты: один и тот же код нельзя отправить дважды в течение часа, между отправками минимум 30 с, не больше 6 отправок в час. Новая команда `/share` показывает, включена ли отправка, указан ли адрес вебхука, последний отправленный код и сколько отправок осталось.

## 3.35
**EN**
- Room code sharing is now a host choice: the System tab of the notebook has "Send the room code to the mod Discord", off by default. Turn it on at any time and the code is sent at once. Address: `AshesOfDisaster.secrets.txt` or the `RoomShareUrl` config entry.

**RU**
- Отправка кода комнаты теперь выбор хоста: во вкладке «Система» ноутбука есть пункт «Отправить код комнаты в Discord мода», по умолчанию выключен. Включи в любой момент, и код сразу уйдёт. Адрес: `AshesOfDisaster.secrets.txt` или настройка `RoomShareUrl`.

## 3.34
**EN**
- Discord webhooks are no longer in the source code: they are read from `BepInEx/config/AshesOfDisaster.secrets.txt`. Without that file nothing is sent.

**RU**
- Вебхуков Discord больше нет в исходниках: они читаются из файла `BepInEx/config/AshesOfDisaster.secrets.txt`. Без этого файла ничего не отправляется.

## 3.33
**EN**
- Complaints go to the built-in Discord webhook when `DiscordWebhook` is empty. New: when you open an online room the mod posts its code to Discord by itself (`RoomCodeToDiscord`).

**RU**
- Жалобы уходят во встроенный вебхук Discord, если `DiscordWebhook` пуст. Новое: когда ты создаёшь онлайн-комнату, мод сам отправляет её код в Discord (`RoomCodeToDiscord`).

## 3.32
**EN**
- Reports: the Discord request now has a User-Agent and a timeout, and when Discord refuses a report the answer code and text are written to the log as a warning (and to the self-test log).

**RU**
- Жалобы: у запроса в Discord теперь есть User-Agent и таймаут, а если Discord отказал, код и текст ответа пишутся в лог как предупреждение (и в лог самопроверки).

## 3.31
**EN**
- Auto test: in practice mode the mod gives the host every role in turn, uses its ability twice, runs the kill, vent, morph and meeting hooks and every safe command, and writes all hints, warnings and errors to `BepInEx/AshesOfDisaster_selftest.log`. Config: `AutoTestInPractice`.

**RU**
- Автотест: в режиме практики мод по очереди выдаёт хосту каждую роль, дважды применяет её способность, запускает хуки убийства, люка, превращения и собрания и все безопасные команды, и пишет все подсказки, предупреждения и ошибки в `BepInEx/AshesOfDisaster_selftest.log`. Настройка: `AutoTestInPractice`.

## 3.30
**EN**
- Self-test: on every launch the mod checks itself (game API, patches, all role data) and at every game start tests the status of each given role. All warnings and errors plus the test results are written to `BepInEx/AshesOfDisaster_selftest.log`.

**RU**
- Самопроверка: при каждом запуске мод проверяет себя (API игры, патчи, данные всех ролей), а в начале каждой игры проверяет статус каждой выданной роли. Все предупреждения, ошибки и итоги проверки пишутся в `BepInEx/AshesOfDisaster_selftest.log`.

## 3.29
**EN**
- Fat: the size and nickname changes of 3.27 and 3.28 are reverted to the 3.26 values.

**RU**
- Толстяк: изменения размера и ника из 3.27 и 3.28 отменены, значения как в 3.26.

## 3.28
**EN**
- Fat: the nickname text above the head is much larger (up to 450%), it is sent to every player, so everyone sees it even without the model size.

**RU**
- Толстяк: ник над головой стал намного крупнее (до 450%), он отправляется всем игрокам, поэтому его видят все, даже без увеличения модели.

## 3.27
**EN**
- Fat: the model grows about 2.5 times faster with fat and the size limit is now up to 500% (300% by default).

**RU**
- Толстяк: модель растёт примерно в 2,5 раза быстрее от жира, предел размера теперь до 500% (по умолчанию 300%).

## 3.26
**EN**
- Neutral killer kills now look like the victim killing himself, so the killer is not shown. Config: `NeutralKillsLookLikeSuicide` (Experimental), turn it off if the host gets kicked.

**RU**
- Убийства нейтралов-убийц теперь выглядят как самоубийство жертвы, убийцу не видно. Настройка: `NeutralKillsLookLikeSuicide` (раздел Experimental), выключи, если хоста кикает.

## 3.25
**EN**
- New config switch `HideImpostors` (Experimental) to turn the hidden red names off.

**RU**
- Новая настройка `HideImpostors` (раздел Experimental): выключает скрытие красных имён предателей.

## 3.25
**EN**
- Fixed wrong nicknames: the mod kept an old nickname per player slot and put it on other players after players changed. Names are now always taken from the current player and the cache is cleared when the room changes.

**RU**
- Исправлены чужие ники: мод помнил старый ник для каждого номера игрока и подставлял его другим после смены игроков. Теперь имя всегда берётся у текущего игрока, а при смене комнаты память очищается.

## 3.24
**EN**
- Nobody sees who the impostors are: red names are hidden for impostors, neutral killers and the host alike (in the game world; meeting names are not changed).

**RU**
- Теперь никому не видно, кто предатель: красные имена скрыты у предателей, нейтралов-убийц и хоста (в мире игры; имена на собрании не меняются).

## 3.23
**EN**
- Neutral killers are no longer shown to impostors (and the other way round): the names of neutral killers are not red for impostors and the red names of impostors are hidden from neutral killers. The host's own screen is not affected.

**RU**
- Нейтралов-убийц больше не видно предателям (и наоборот): имена нейтралов не красные у предателей, а красные имена предателей скрыты у нейтралов-убийц. Экран самого хоста не меняется.

## 3.22
**EN**
- 136 roles now. New neutral killer **God**: faith that grows over time, nine powers reshuffled after every meeting, unknown mode, prayer, faith costs, hubris penalty, mode switched by a vent, targeted powers through the shapeshift button, pet for the rest, own shield that returns.

**RU**
- Теперь 136 ролей. Новый нейтрал-убийца **Бог**: вера растёт со временем, девять сил с перемешиванием после каждого собрания, неизвестный режим, молитва, цены веры, расплата за гордыню, режим переключается люком, силы с целью через кнопку превращения, остальные питомцем, свой щит возвращается.

## 3.21
**EN**
- 135 roles now (+15), five for each team.
- Crew: Switcher, Taskmaster, Mourner, Coroner, Dispatcher.
- Impostors: Tripper, Eraser, Lockpicker, Dazer, Changeling.
- Neutral killers: Digger, Liquidator, Duelist, Arsonist, Mercenary.

**RU**
- Теперь 135 ролей (+15), по пять для каждой команды.
- Мирные: Подменщик, Табельщик, Плакальщик, Коронер, Диспетчер.
- Предатели: Подножник, Стиратель, Взломщик, Дурман, Подменыш.
- Нейтралы-убийцы: Копатель, Ликвидатор, Дуэлянт, Поджигатель, Наёмник.

## 3.20
**EN**
- 120 roles now (+44): crew, impostors, neutral killers, mystics, ghost roles. New vent/trap roles: Ventsleuth, Sealer, Snarer, Ventbomber, Pouncer, Ventecho and more.
- New **Freeman** neutral: crowbar abilities (shield, doors, kill), switched by a vent, used with the pet, crystal quest.
- **Witch** and **Alchemist** reworked, **Doctor** removed.
- Clearer status above the nickname: role, team, goal, current state.
- Role card for every player at game start (goal, how to use, tip) and the `/tip` command.
- Clearer commands: `/h` by groups, Russian aliases (`/роль`, `/роли`, `/совет`).
- Map markers for placed things (snares, mines, runes, bombs, webs, clouds...), visible to everyone. Can be turned off: `MapMarkersEnabled`, `MarkersVisibleToAll`.
- Fixes: vent roles no longer get stuck in a vent, long chat messages are split (host kick fix), notebook buttons shifted left.
- Removed: lobby music, Mafia, mini-games mode, supply crates, in-game Discord updater. Lobby mini-games stay.

**RU**
- Теперь 120 ролей (+44): мирные, предатели, нейтралы-убийцы, мистики, призраки. Новые роли с люками и ловушками: Следопыт люков, Запечатыватель, Силковщик, Люкобомбист, Прыгун, Эхо люков и другие.
- Новый нейтрал **Фримен**: способности лома (щит, двери, убийство), переключается люком, применяется питомцем, квест с кристаллами.
- **Ведьма** и **Алхимик** переделаны, **Доктор** убран.
- Понятный статус над ником: роль, команда, цель, текущее состояние.
- Карточка роли каждому игроку в начале игры (цель, как пользоваться, совет) и команда `/tip`.
- Понятные команды: `/h` по группам, русские алиасы (`/роль`, `/роли`, `/совет`).
- Значки на карте для поставленных предметов (силки, мины, руны, бомбы, тучи...), видны всем. Выключается: `MapMarkersEnabled`, `MarkersVisibleToAll`.
- Исправления: роли с люками больше не застревают в люке, длинные сообщения чата режутся (фикс кика хоста), кнопки в ноутбуке сдвинуты влево.
- Убрано: музыка в лобби, мафия, режим мини-игр, ящики снабжения, обновление через Discord в игре. Мини-игры в лобби остались.
