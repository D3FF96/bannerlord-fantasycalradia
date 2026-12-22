TROOPS = {}


def names(text):
    for line in text.strip().splitlines():
        unit, russian = line.split("|")
        TROOPS[unit] = russian


names("""
aserai_tribeswoman|Асерайская соплеменница
aserai_footwoman|Асерайская пехотница
aserai_female_skirmisher|Асерайская лёгкая лучница
aserai_archeress|Асерайская лучница
aserai_master_archeress|Асерайская лучница-мастер
aserai_female_infantry|Асерайская обученная пехотница
aserai_female_veteran_infantry|Асерайская бывалая пехотница
aserai_female_mameluke_soldier|Асерайская мамелюкская воительница
aserai_female_mameluke_regular|Асерайская мамелюкская ратница
aserai_female_mameluke_cavalry|Асерайская мамелюкская всадница
aserai_female_mameluke_heavy_cavalry|Асерайская тяжёлая мамелюкская всадница
aserai_mameluke_axewoman|Асерайская мамелюкская секирница
aserai_female_mameluke_guard|Асерайская мамелюкская стражница
mamluke_female_palace_guard|Асерайская дворцовая стражница мамелюков
aserai_tribal_horsewoman|Асерайская племенная всадница
aserai_female_faris|Асерайская фариса
aserai_female_veteran_faris|Асерайская бывалая фариса
aserai_female_vanguard_faris|Асерайская фариса авангарда
battanian_female_clanwarrior|Баттанская воительница клана
battanian_female_trained_warrior|Баттанская обученная воительница
battanian_female_picked_warrior|Баттанская отборная воительница
battanian_female_oathsworn|Баттанская клятвенная воительница
battanian_female_scout|Баттанская разведчица
battanian_female_mounted_skirmisher|Баттанская конная застрельщица
battanian_horsewoman|Баттанская всадница
battanian_female_woodrunner|Баттанская лесная бегунья
battanian_female_raider|Баттанская налётчица
battanian_female_skirmisher|Баттанская застрельщица
battanian_female_wildling|Баттанская дикарка
battanian_falxwoman|Баттанская фальксница
battanian_female_veteran_skirmisher|Баттанская бывалая застрельщица
battanian_veteran_falxwoman|Баттанская бывалая фальксница
battanian_female_highborn_warrior|Баттанская знатная воительница
battanian_female_hero|Баттанская героиня
battanian_female_fian|Баттанская фианка
battanian_female_fian_champion|Баттанская фианка-чемпионка
imperial_infantrywoman|Имперская пехотница
imperial_female_equite|Имперская эквитка
imperial_heavy_horsewoman|Имперская тяжёлая всадница
imperial_female_cataphract|Имперская катафрактария
imperial_female_elite_cataphract|Имперская отборная катафрактария
imperial_trained_infantrywoman|Имперская обученная пехотница
imperial_veteran_infantrywoman|Имперская бывалая пехотница
imperial_female_legionary|Имперская легионерка
imperial_archeress|Имперская лучница
female_bucellarii|Имперская буцеллария
imperial_trained_archeress|Имперская обученная лучница
imperial_veteran_archeress|Имперская бывалая лучница
imperial_female_palatine_guard|Имперская палатинская стражница
imperial_female_menavliaton|Имперская менавлиатка
imperial_female_elite_menavliaton|Имперская отборная менавлиатка
imperial_crossbowwoman|Имперская арбалетчица
imperial_sergeant_crossbowwoman|Имперская арбалетчица-сержант
khuzait_footwoman|Хузаитская пехотница
khuzait_female_tribal_warrior|Хузаитская племенная воительница
khuzait_noble_daughter|Дочь хузаитского вельможи
khuzait_hunteress|Хузаитская охотница
khuzait_spearwoman|Хузаитская копейщица
khuzait_female_raider|Хузаитская налётчица
khuzait_horsewoman|Хузаитская всадница
khuzait_female_qanqli|Хузаитская канглы
khuzait_archeress|Хузаитская лучница
khuzait_female_spear_infantry|Хузаитская обученная копейщица
khuzait_horse_archeress|Хузаитская конная лучница
khuzait_female_lancer|Хузаитская конная копейщица
khuzait_female_torguud|Хузаитская торгудка
khuzait_markswoman|Хузаитская меткая лучница
khuzait_female_darkhan|Хузаитская дарханка
khuzait_heavy_horse_archeress|Хузаитская тяжёлая конная лучница
khuzait_female_heavy_lancer|Хузаитская тяжёлая конная копейщица
khuzait_female_kheshig|Хузаитская кэшиктенка
khuzait_female_khans_guard|Стражница хузаитского хана
sturgian_warrioress|Стургийская воительница
sturgian_female_soldier|Стургийская ратница
sturgian_female_shock_troop|Стургийская тяжёлая копейщица
sturgian_female_veteran_warrior|Стургийская тяжёлая секирница
sturgian_warrior_daughter|Стургийская дочь дружинника
female_varyag|Стургийская варяжка
varyag_female_veteran|Стургийская бывалая варяжка
female_druzhinnik|Стургийская дружинница
female_druzhinnik_champion|Стургийская отборная дружинница
sturgian_woodswoman|Стургийская лесовица
sturgian_hunteress|Стургийская охотница
sturgian_archeress|Стургийская лучница
sturgian_veteran_bowwoman|Стургийская бывалая лучница
sturgian_female_brigand|Стургийская разбойница
sturgian_female_hardened_brigand|Стургийская матёрая разбойница
sturgian_female_horse_raider|Стургийская конная застрельщица
sturgian_female_berzerker|Стургийская волчья воительница
sturgian_spearwoman|Стургийская копейщица
sturgian_female_ulfhednar|Стургийская яростная волчья воительница
vlandian_footwoman|Вландийская пешая ратница
vlandian_spearwoman|Вландийская копейщица
vlandian_billwoman|Вландийская алебардщица
vlandian_female_voulgier|Вландийская воительница с вульжем
vlandian_pikewoman|Вландийская пикинёрка
vlandian_female_infantry|Вландийская пехотница
vlandian_swordswoman|Вландийская мечница
vlandian_female_sergeant|Вландийская сержантка
vlandian_female_light_cavalry|Вландийская конная разведчица
vlandian_female_vanguard|Вландийская всадница авангарда
vlandian_levy_crossbowwoman|Вландийская арбалетчица ополчения
vlandian_crossbowwoman|Вландийская арбалетчица
vlandian_hardened_crossbowwoman|Вландийская закалённая арбалетчица
vlandian_female_sharpshooter|Вландийская меткая арбалетчица
vlandian_female_gallant|Вландийская соратница
vlandian_female_knight|Вландийская рыцарка
vlandian_female_champion|Вландийская рыцарка-чемпионка
vlandian_female_banner_knight|Вландийская рыцарка-знаменосец
ghilwoman_tier_2|Гулямка
ghilwoman_tier_3|Отборная гулямка
female_legion_of_the_betrayed_tier_2|Принцип Преданного легиона
female_legion_of_the_betrayed_tier_3|Триария Преданного легиона
female_skolderbrotva_tier_2|Воительница братства Скёльдер
female_skolderbrotva_tier_3|Бывалая воительница братства Скёльдер
female_company_of_the_boar_tier_2|Бывалая воительница Золотого Кабана
female_company_of_the_boar_tier_3|Чемпионка Золотого Кабана
female_beni_zilal_tier_2|Дева Бени Зилал
female_beni_zilal_tier_3|Царская стражница Бени Зилал
female_wolfskins_tier_2|Бывалая волчица
female_wolfskins_tier_3|Избранная волчица
female_hidden_hand_tier_2|Коготь Скрытой Руки
female_hidden_hand_tier_3|Кукловодка Скрытой Руки
female_lakepike_tier_2|Бывалая воительница Озёрных Крыс
female_lakepike_tier_3|Громила Озёрных Крыс
female_brotherhood_of_woods_tier_2|Лесная нимфа
female_brotherhood_of_woods_tier_3|Лесная дриада
female_embers_of_flame_tier_2|Уголёк Сынов Пламени
female_embers_of_flame_tier_3|Пожар Сынов Пламени
female_jawwal_tier_2|Верблюжья застрельщица Джаввал
female_jawwal_tier_3|Бывалая наездница Джаввал
female_karakhuzaits_tier_2|Карахузаитская застрельщица
female_karakhuzaits_tier_3|Карахузаитская матриархиня
female_forest_people_tier_2|Опытная лесница
female_forest_people_tier_3|Бывалая лесница
female_eleftheroi_tier_1|Новобранка Элефтероев
female_eleftheroi_tier_2|Опытная наездница Элефтероев
female_eleftheroi_tier_3|Бывалая наездница Элефтероев
female_gangster_2|Опытная головорезка
female_gangster_3|Матёрая головорезка
ftr_aserai_recruit|Асерайская новобранка
ftr_aserai_youth|Юная асерайская всадница
ftr_battanian_volunteer|Баттанская доброволица
ftr_battanian_highborn_youth|Юная баттанская дворянка
ftr_imperial_recruit|Имперская новобранка
ftr_imperial_vigla_recruit|Имперская новобранка виглы
ftr_khuzait_nomad|Хузаитская кочевница
ftr_sturgian_recruit|Стургийская новобранка
ftr_vlandian_recruit|Вландийская новобранка
ftr_vlandian_squire|Вландийская оруженосица
ftr_ghilman_tier_1|Новобранка гулямов
ftr_legion_of_the_betrayed_tier_1|Гастата Преданного легиона
ftr_skolderbrotva_tier_1|Новобранка братства Скёльдер
ftr_company_of_the_boar_tier_1|Послушница Золотого Кабана
ftr_beni_zilal_tier_1|Новобранка Бени Зилал
ftr_wolfskins_tier_1|Молодая волчица
ftr_hidden_hand_tier_1|Пешка Скрытой Руки
ftr_lakepike_tier_1|Новобранка Озёрных Крыс
ftr_brotherhood_of_woods_tier_1|Росток Лесного Братства
ftr_embers_of_flame_tier_1|Искра Сынов Пламени
ftr_jawwal_tier_1|Новобранка Джаввал
ftr_karakhuzaits_tier_1|Карахузаитская кочевница
ftr_forest_people_tier_1|Новобранка лесного народа
ftr_gangster_1|Головорезка
ftr_looter|Мародёрка
ftr_conspiracy_wilder|Дикарка заговорщиков
ftr_conspiracy_warmonger|Воительница заговорщиков
ftr_conspiracy_trained_bowman|Обученная лучница заговорщиков
ftr_conspiracy_longbowman|Лучница с длинным луком заговорщиков
ftr_conspiracy_kern|Керна заговорщиков
ftr_conspiracy_battlerider|Боевая всадница заговорщиков
ftr_conspiracy_horse_archer|Конная лучница заговорщиков
ftr_conspiracy_fighter|Ратница заговорщиков
ftr_conspiracy_veteran_fighter|Бывалая ратница заговорщиков
ftr_conspiracy_warworn_crossbowman|Бывалая арбалетчица заговорщиков
ftr_conspiracy_trained_huntsman|Обученная охотница заговорщиков
ftr_conspiracy_noble_horseman|Знатная всадница заговорщиков
ftr_conspiracy_mounted_fighter|Конная ратница заговорщиков
ftr_conspiracy_knight|Рыцарка заговорщиков
ftr_mounted_pillager|Конная грабительница
ftr_mounted_ransacker|Конная разорительница
ftr_camel_cavalry_aserai_camel_rider|Асерайская верблюжья наездница
ftr_camel_cavalry_aserai_camel_lancer|Асерайская верблюжья копейщица
ftr_camel_cavalry_aserai_camel_archer|Асерайская верблюжья лучница
ftr_camel_cavalry_khuzait_camel_torguud|Хузаитская торгудка на верблюде
ftr_camel_cavalry_khuzait_camel_kheshig|Хузаитская кэшиктенка на верблюде
ftr_camel_cavalry_khuzait_heavy_camel_archer|Хузаитская тяжёлая верблюжья лучница
ftr_eastern_mercenary|Наёмница с мечом
ftr_eastern_mercenary_t4|Наёмница с булавой
ftr_eastern_mercenary_t5|Отборная наёмница с булавой
ftr_eastern_mounted_mercenary_t4|Наёмная конная разведчица
ftr_eastern_mounted_mercenary_t5|Бывалая наёмная конная разведчица
ftr_western_mercenary|Наёмная копейщица
ftr_western_mercenary_t4|Наёмная пикинёрка
ftr_western_mercenary_t5|Отборная наёмная пикинёрка
ftr_western_crossbow_t4|Наёмная арбалетчица
ftr_western_crossbow_t5|Отборная наёмная арбалетчица
ftr_horse_bandits_mounted_huntsman|Конная охотница
ftr_horse_bandits_mounted_packmaster|Конная предводительница стаи
ftr_horse_bandits_imperial_bandit_horseman|Имперская конная разбойница
ftr_horse_bandits_imperial_elite_bandit_horseman|Отборная имперская конная разбойница
ftr_horse_bandits_chief|Атаманша конных разбойников
ftr_horse_bandits_boss|Вожачка конных разбойников
ftr_horse_bandits_vlandian_brigand_champion|Вландийская разбойница-чемпионка
ftr_horse_bandits_vlandian_brigand_banner_knight|Вландийская разбойница-знаменосец
ftr_sister_mounted_heavy_crossbow|Тяжёлый конный арбалет Сестёр Меча
ftr_sister_heavy_quarrels|Тяжёлые болты Сестёр Меча
ftr_poacher|Браконьерка
ftr_sword_sisters_veteran_t6|Отборная бывалая сестра меча
ftr_sword_sisters_gallant_t6|Доблестная сестра меча
ftr_southern_pirates_bandit|Корсарка мелей
ftr_southern_pirates_raider|Абордажница Крюка
ftr_southern_pirates_chief|Капитанша Солёного Ветра
ftr_empire_marine_t3|Имперская мореходка
ftr_empire_marine_t4|Имперская береговая стражница
ftr_empire_marine_t5|Имперская навта
ftr_sturgia_marine_t3|Стургийская корабельщица
ftr_sturgia_marine_t4|Стургийская бывалая корабельщица
ftr_sturgia_marine_t5|Стургийская морская налётчица
ftr_aserai_marine_t4|Асерайская бывалая мореходка
ftr_aserai_marine_t5|Асерайская бахрийя
ftr_battanian_marine_t4|Баттанская речная налётчица
ftr_battanian_marine_t5|Баттанская скипари
ftr_vlandian_marine_t4|Вландийская опытная мореходка
ftr_vlandian_marine_t5|Вландийская наута
ftr_nord_youngling|Нордская юная воительница
ftr_nord_drengr|Нордская дренг
ftr_nord_axe_warrior|Нордская секирница
ftr_nord_spear_warrior|Нордская копейщица
ftr_nord_boandi|Нордская щитогрызка
ftr_nord_berserkr|Нордская берсерка
ftr_nord_ungmann|Нордская наследница
ftr_nord_thegn|Нордская закалённая воительница
ftr_nord_jarlsmann|Стражница очага ярла
ftr_nord_hirdmann|Нордская дружинница
ftr_nord_huscarl|Нордская хускарла
ftr_nord_huntsman|Нордская охотница
ftr_nord_freeman_archer|Нордская вольная лучница
ftr_nord_marksman|Нордская меткая лучница
ftr_nord_skathi|Нордская избранница неба
ftr_nord_hew-bearer|Нордская налётчица
ftr_nord_vargr|Нордская волчья охотница
ftr_nord_skjaldbrestir|Нордская раскалывательница щитов
ftr_nord_ulfhednar|Нордская ульфхедна
""")

CULTURES = {
    "aserai": "Асерайская", "battania": "Баттанская", "empire": "Имперская",
    "khuzait": "Хузаитская", "sturgia": "Стургийская", "vlandia": "Вландийская",
    "nord": "Нордская",
}

for culture, adjective in CULTURES.items():
    militia = {"empire": "imperial", "battania": "battanian", "sturgia": "sturgian",
               "vlandia": "vlandian"}.get(culture, culture)
    archer = "арбалетчица" if culture == "vlandia" else "лучница"
    for job, russian in {
        "archer": f"{archer} ополчения", "veteran_archer": f"бывалая {archer} ополчения",
        "spearman": "копейщица ополчения", "veteran_spearman": "бывалая копейщица ополчения",
    }.items():
        TROOPS[f"ftr_{militia}_militia_{job}"] = f"{adjective} {russian}"
    for job, russian in {
        "armed_trader": "вооружённая торговка", "caravan_guard": "стражница каравана",
        "veteran_caravan_guard": "бывалая стражница каравана",
        "naval_armed_trader": "вооружённая морская торговка",
        "naval_caravan_guard": "стражница морского каравана",
        "naval_veteran_caravan_guard": "бывалая стражница морского каравана",
    }.items():
        TROOPS[f"ftr_{job}_{culture}"] = f"{adjective} {russian}"

for region, titles in {
    "sea_raiders": ("Морская налётчица", "Морская разбойница", "Вожачка морских налётчиков",
                    "Предводительница морских налётчиков"),
    "mountain_bandits": ("Горянка-разбойница", "Горная грабительница", "Вожачка горных разбойников",
                         "Предводительница горных разбойников"),
    "forest_bandits": ("Лесная засадница", "Лесная грабительница", "Вожачка лесных разбойников",
                        "Предводительница лесных разбойников"),
    "desert_bandits": ("Бродяжка пустыни", "Пустынная грабительница", "Вожачка пустынных разбойников",
                         "Предводительница пустынных разбойников"),
    "steppe_bandits": ("Степная разбойница", "Степная мародёрка", "Вожачка степных разбойников",
                        "Предводительница степных разбойников"),
}.items():
    for rank, title in zip(("bandit", "raider", "chief", "boss"), titles):
        TROOPS[f"ftr_{region}_{rank}"] = title


ENGLISH_RENAMES = {
    "ftr_southern_pirates_bandit": "Shoal Corsair",
    "ftr_southern_pirates_raider": "Hook Deckhand",
    "ftr_southern_pirates_chief": "Saltwind Captain",
    "battanian_female_wildling": "Battanian Wildling",
    "imperial_female_equite": "Imperial Equite",
    "imperial_female_cataphract": "Imperial Cataphract",
    "imperial_female_elite_cataphract": "Imperial Elite Cataphract",
    "imperial_female_legionary": "Imperial Legionary",
    "female_bucellarii": "Imperial Bucellaria",
    "female_legion_of_the_betrayed_tier_2": "Betrayed Legion Principes",
    "female_legion_of_the_betrayed_tier_3": "Betrayed Legion Triaria",
    "female_wolfskins_tier_2": "Seasoned Wolfskin",
    "female_wolfskins_tier_3": "Chosen Wolfskin",
    "vlandian_female_vanguard": "Vlandian Vanguard",
}

MCM = dict(line.split("|", 1) for line in """
title|Женские войска и разбойницы
root_troops|Войска
root_bandits|Разбойники
root_troops_hint|Набор в королевствах, ополчение, малые фракции, наёмники, банды, моряки, караваны и заговорщики. Выключает все группы войск.
root_bandits_hint|Мародёры, морские, горные, лесные, пустынные и степные разбойники, корсары, браконьеры и отряды HorseBandits. Выключает все группы разбойников.
horse_bandits|HorseBandits (поддержка мода)
horse_bandits_hint|Доля женщин среди новых конных грабителей и их предводителей. По умолчанию 25%. Выкл. или 0 оставляет мужчин. Пункт доступен при активном HorseBandits.
group_kingdom|Набор в королевствах
group_militia|Ополчение
group_factions|Малые фракции
group_marines|Моряки War Sails
caravan|Караванные войска
poachers|Отряд браконьеров
empire|Империя
aserai|Асераи
battania|Баттания
khuzait|Хузаиты
sturgia|Стургия
vlandia|Вландия
nord|Норды
ghilman|Гулямы
legion|Преданный легион
skolderbroda|Братство Скёльдер
boar|Компания Золотого Кабана
beni_zilal|Бени Зилал
wolfskins|Волчьи Шкуры
hidden_hand|Скрытая Рука
lake_rats|Озёрные Крысы
brotherhood|Лесное Братство
embers|Сыны Пламени
jawwal|Джаввал
karakhergit|Карахузаиты
forest_people|Лесной народ
eleftheroi|Элефтерои
mercenaries|Наёмники
gangsters|Головорезы
recruit_hint|Доля женщин среди новых обычных и знатных рекрутов этой культуры в городах, сёлах и замках. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
recruit_branch_hint|Доля женщин среди новых обычных и знатных рекрутов этой культуры в городах, сёлах и замках. По умолчанию 25%. Выкл. или 0 оставляет мужчин. После изменения заново откройте энциклопедию.
militia_hint|Доля женщин среди новых ополченцев этой культуры. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
faction_hint|Доля женщин среди новых бойцов этой фракции. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
merc_hint|Доля женщин среди новых наёмных мечников, разведчиков, бойцов с булавами, копейщиков, пикинёров и арбалетчиков. По умолчанию 25%. Выкл. или 0 оставляет мужчин. Ветка Сестёр Меча сохраняет свои правила.
gang_hint|Доля женщин среди новых головорезов. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
marine_hint|Доля женщин среди новых моряков этой культуры и доступность перехода в их ветку из сухопутной. По умолчанию 25%. Выкл. или 0 оставляет мужчин и закрывает переход. После изменения заново откройте энциклопедию.
group_bandits|Разбойники
group_conspiracy|Заговорщики
looters|Мародёры
sea_raiders|Морские налётчики
mountain|Горные разбойники
forest_bandits|Лесные разбойники
desert_bandits|Пустынные разбойники
steppe_bandits|Степные разбойники
corsairs|Корсары
conspiracy_anti|Противники Империи
conspiracy_imperial|Сторонники Империи
bandit_hint|Доля женщин среди новых разбойников этой ветки, включая боссов и логова. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
looters_hint|Доля женщин среди новых мародёров, включая логова. Настройка действует и на дезертиров. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
sea_raiders_hint|Доля женщин среди морских налётчиков, включая вожаков, боссов и логова. Северные пираты используют эти войска. По умолчанию 25%. С War Sails улучшения ведут в нордскую ветку.
corsair_hint|Доля женщин среди новых корсаров. По умолчанию 25%. Выкл. или 0 оставляет мужчин. Требуется War Sails.
poachers_hint|Доля женщин среди новых браконьеров в задании «Отряд браконьеров». По умолчанию 25%. Выкл. или 0 оставляет мужчин.
caravan_hint|Доля женщин среди вооружённых торговцев и караванной охраны. Включает контрабандистов и морские караваны War Sails. По умолчанию 25%. Для нордских и морских караванов требуется War Sails.
conspiracy_hint|Доля женщин среди новых бойцов этих отрядов заговорщиков в сюжетном режиме. По умолчанию 25%. Выкл. или 0 оставляет мужчин.
percent_name|Доля женщин в войсках
percent_hint|От 0 до 100%. По умолчанию 25%. При 0% все новые бойцы группы мужчины, при 100% все женщины.
""".strip().splitlines())
