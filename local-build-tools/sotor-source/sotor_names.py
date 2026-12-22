import re


INGREDIENTS = {
    "arcane_scroll": ("Inscribed Parchment", "Исписанный пергамент", 320),
    "blessed_water": ("Consecrated Springwater", "Освящённая родниковая вода", 120),
    "dragonblood": ("Dragon's Ichor", "Драконий ихор", 3500),
    "amber_crystal": ("Resonant Amber", "Звонкий янтарь", 1250),
    "warpstone_dust": ("Veilstone Dust", "Пыль камня Завесы", 1700),
    "gemstone": ("Facet Stone", "Огранённый самоцвет", 520),
}

# (English, Russian, value, existing mesh)
RELICS = {
    "ward_scrap": ("Scrap of a Ward", "Обрывок оберега", 180, "tor_arcane_scroll"),
    "glimmer_chip": ("Glimmerstone Chip", "Осколок мерцающего камня", 360, "tor_tradegood_gemstone"),
    "etched_amber": ("Rune-Etched Amber", "Янтарь с вырезанной руной", 900, "tor_amber_crystal"),
    "dawn_ink": ("Ink of the Dawn Banners", "Чернила Знамён Рассвета", 1450, "tor_potion_blessedwater"),
    "polar_ember": ("Ember of the Polar Flame", "Уголёк Полярного Пламени", 3200, "tor_potion_dragonblood"),
    "oathstone_heart": ("Heart of the Oath Stone", "Сердце Камня Клятв", 5500, "tor_tradegood_gemstone"),
}

BOOK_VALUES = {
    1500: 1200, 2250: 1800, 3000: 2350, 3750: 2850, 4500: 3400,
    5250: 3950, 5400: 4100, 6000: 4450, 6750: 4900, 7500: 5500,
    8250: 6000, 18150: 8500, 38400: 13000, 60000: 18000,
}

RARITY = {
    "sotor_loot_item_name": ("{ITEM} · {MODIFIER}", "{ITEM} · {MODIFIER}"),
    "sotor_enchanted_default_name": ("{ITEM} · {MODIFIER}", "{ITEM} · {MODIFIER}"),
    "sotor_loot_rarity_1": ("Minor Enchantment", "Слабые чары"),
    "sotor_loot_rarity_2": ("Greater Enchantment", "Сильные чары"),
    "sotor_loot_rarity_3": ("Master Enchantment", "Чары мастера"),
    "sotor_loot_rarity_4": ("Exalted Enchantment", "Высшие чары"),
}

RELIC_GEAR = {
    "Grave Guard Helm": ("Crypt Watch Helm", "Шлем Склеповой стражи"),
    "Grave Guard Armor": ("Crypt Watch Armor", "Доспех Склеповой стражи"),
    "Grave Guard Shoulder": ("Crypt Watch Pauldrons", "Наплечники Склеповой стражи"),
    "Grave Guard Sword": ("Crypt Watch Sword", "Меч Склеповой стражи"),
    "Grave Guard Greatsword": ("Crypt Watch Greatsword", "Двуручный меч Склеповой стражи"),
    "Grave Guard Greataxe": ("Crypt Watch Greataxe", "Двуручная секира Склеповой стражи"),
    "Grave Guard Shield": ("Crypt Watch Shield", "Щит Склеповой стражи"),
    "Hell Knight Helm": ("Ashbound Knight Helm", "Шлем рыцаря Пепла"),
    "Hell Knight Armor": ("Ashbound Knight Armor", "Доспех рыцаря Пепла"),
    "Hell Knight Gauntlet": ("Ashbound Knight Gauntlets", "Латные рукавицы рыцаря Пепла"),
    "Hell Knight Boots": ("Ashbound Knight Boots", "Сапоги рыцаря Пепла"),
    "Hell Knight Pauldron": ("Ashbound Knight Pauldrons", "Наплечники рыцаря Пепла"),
    "Black Knight Horse Harness": ("Night Rider Horse Harness", "Конская сбруя Ночного всадника"),
    "Black Knight Lance": ("Night Rider Lance", "Копьё Ночного всадника"),
    "Vampire Sword": ("Hollow Court Sword", "Меч Пустого Двора"),
    "Vampire Shield": ("Hollow Court Shield", "Щит Пустого Двора"),
}

LORE_NAMES = (
    ("Ghur", "Гура", "the Wild", "Дебрей"),
    ("Hysh", "Хиша", "the Inner Light", "Внутреннего Света"),
    ("Ghyran", "Гирана", "the Green", "Живой Земли"),
    ("Aqshy", "Акши", "the Everflame", "Вечного Пламени"),
    ("Chamon", "Хамона", "the Deep Forge", "Подгорной Кузни"),
    ("Azyr", "Азира", "the Star Vault", "Звёздного Свода"),
    ("Shyish", "Шииша", "the Last Breath", "Последнего Вздоха"),
    ("Shallya", "Шалльи", "the Well of Mercy", "Колодца Милосердия"),
    ("Sigmar", "Зигмара", "the Sworn", "Хранителя Клятв"),
    ("Ulric", "Ульрика", "the Sky-Father", "Небесного Отца"),
)

TITLE_OVERRIDES = {
    "vc_enchant_bulwark_blood_keep": ("Bulwark of the Sable Citadel", "Оплот Чёрной Цитадели"),
    "vc_enchant_legacy_arkhan": ("Legacy of the Hollow King", "Наследие Пустого Короля"),
    "vc_enchant_secrets_wsoran": ("Secrets of the Last Crypt", "Тайны Последней Усыпальницы"),
    "we_enchant_blackbriar_kiss": ("Kiss of the Thorn Hedge", "Поцелуй терновой изгороди"),
    "we_enchant_emissaries_mirai": ("Messengers of the Rootways", "Посланники корневых троп"),
    "we_enchant_trickery_loec": ("Trick of the Gloaming", "Уловка сумерек"),
    "we_enchant_tranquillity_cadai": ("Quiet of the Green Court", "Тишина Зелёного Двора"),
    "we_enchant_touch_lileath": ("Touch of the New Moon", "Прикосновение молодой луны"),
    "asrai_enchant_tree_lord": ("Pact of the Old Groves", "Договор старых рощ"),
    "asrai_enchant_quake_hukon": ("Tremor of the Deep Roots", "Дрожь глубинных корней"),
    "asrai_enchant_morai_heg": ("Web of the Thread-Seer", "Паутина пряхи-прорицательницы"),
    "asrai_enchant_oakhart_blessing": ("Blessing of the Elder Oak", "Благословение Старого Дуба"),
    "asrai_enchant_vengeance_khaine": ("Vengeance of the Thorn Crown", "Возмездие Терновой Короны"),
    "asrai_enchant_anath_raema": ("Hunter of the Silent Grove", "Охотница Тихой Рощи"),
    "asrai_enchant_trance_loec": ("Gloaming Trance", "Сумеречный транс"),
    "asrai_enchant_embrace_isha": ("Embrace of the Root-Mother", "Объятия Матери Корней"),
    "asrai_enchant_ferocity_kurnous": ("Fury of the Green Hunt", "Ярость Зелёной Охоты"),
    "neo_enchant_wisdom_hoeth": ("Wisdom of the Ivory Spire", "Мудрость Башни Слоновой Кости"),
    "neo_enchant_storms_mathlann": ("Storms of the Tidewarden", "Бури Хранителя Приливов"),
    "neo_enchant_flames_asuryan": ("Flames of the Dawn Court", "Пламя Двора Рассвета"),
    "neo_enchant_legacy_caledor": ("Legacy of the Drakespire", "Наследие Драконьего Шпиля"),
    "neo_enchant_sanctuary_saphery": ("Sanctuary of the Silver Coast", "Убежище Серебряного Берега"),
    "bret_blessing_grail_legacy": ("Legacy of the Four Banners", "Наследие Четырёх Знамён"),
    "bret_blessing_lady_ward": ("Ward of the Dawn Mare", "Оберег Кобылицы Рассвета"),
    "bret_blessing_mists_sacred_lake": ("Mists of the Lantern Mere", "Туманы озера Фонаря"),
    "dw_master_rune_alaric": ("Master Rune of the Wayward Smith", "Мастер-руна Странствующего Кузнеца"),
    "dw_master_rune_gromril": ("Master Rune of Star-Iron", "Мастер-руна звёздного железа"),
    "dw_master_rune_skaldour": ("Master Rune of the Oath Stone", "Мастер-руна Камня Клятв"),
    "dw_master_rune_skalf": ("Master Rune of the First Forge", "Мастер-руна Первого Горна"),
    "emp_blessing_ulric_winterfather_gift": ("Gift of the First Winter Star", "Дар Первой Зимней Звезды"),
    "emp_blessing_ulric_wolf-god_bite": ("Fang of the White Wolf", "Клык Белого Волка"),
}


def enchant_title(trait_id, english, russian):
    if trait_id in TITLE_OVERRIDES:
        return TITLE_OVERRIDES[trait_id]
    for old_en, old_ru, new_en, new_ru in LORE_NAMES:
        english = re.sub(rf"\b{old_en}\b", new_en, english)
        russian = re.sub(rf"\b{old_ru}\b", new_ru, russian)
    if not russian:
        raise ValueError(f"No Russian name for {trait_id}")
    return english, russian
