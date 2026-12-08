// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200066B")]
public class BotGlobalsMindSettings
{
    [Token(Token = "0x40025E1")]
    [FieldOffset(Offset = "0x10")]
    [Comment(
        "Сколько секунд стоять в укрытии после звука. 0 — холд длится, пока жива точка поиска. Таймер стартует только в укрытии и новыми звуками не продлевается."
    )]
    public float HEARD_HOLD_SEC;

    [Token(Token = "0x40025E2")]
    [FieldOffset(Offset = "0x14")]
    [Comment("После холда игнорировать звуки, созданные не позже этого окна. Потом бот снова может среагировать на новый звук.")]
    public float HEARD_IGNORE_SEC;

    [Token(Token = "0x40025E3")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Должен ли бот игнорировать получение эффекта слезоточивого газа")]
    public bool IMMUNITY_TEARGAS;

    [Token(Token = "0x40025E4")]
    [FieldOffset(Offset = "0x19")]
    [Comment("Должен ли бот игнорировать эффект слезоточивого газа")]
    public bool CAN_HEAL_TEARGAS;

    [Token(Token = "0x40025E5")]
    [FieldOffset(Offset = "0x1A")]
    [Comment("Должен ли бот игнорировать лояльность при параметрах враждебности")]
    public bool IGNORE_HOSILE_SCAVS;

    [Token(Token = "0x40025E6")]
    [FieldOffset(Offset = "0x1B")]
    [Comment("Должен ли бот игнорировать урон от гранат")]
    public bool GRENADE_DAMAGE_IGNORE;

    [Token(Token = "0x40025E7")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Мин число выстрелов наугад по позиции откуда велся огонь с близкого расстония")]
    public int MIN_SHOOTS_TIME;

    [Token(Token = "0x40025E8")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Маккс число выстрелов наугад по позиции откуда велся огонь с близкого расстония")]
    public int MAX_SHOOTS_TIME;

    [Token(Token = "0x40025E9")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Бот сможет напугатся только через это время после пропадения из поля последнего замеченного врага")]
    public float TIME_TO_RUN_TO_COVER_CAUSE_SHOOT_SEC;

    [Token(Token = "0x40025EA")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Время через которое бот восстановит своих характеристики после получения повреждений")]
    public float DAMAGE_REDUCTION_TIME_SEC;

    [Token(Token = "0x40025EB")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Минимальный урон который должен пулучить бот что бы получить точку опастности")]
    public float MIN_DAMAGE_SCARE;

    [Token(Token = "0x40025EC")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Вероятность того что бот побежит если в него попасть пока он в укрытии и не может/видет стрелять во врага")]
    public float CHANCE_TO_RUN_CAUSE_DAMAGE_0_100;

    [Token(Token = "0x40025ED")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Через Х сек враг перестает выдваться раздачиком задач ботам.")]
    public float TIME_TO_FORGOR_ABOUT_ENEMY_SEC;

    [Token(Token = "0x40025EE")]
    [FieldOffset(Offset = "0x38")]
    [Comment(
        "Через Х сек бот будет искать врага придя на место его последнего видения! должен быть меньше чем TIME_TO_FORGOR_ABOUT_ENEMY_SEC"
    )]
    public float TIME_TO_FIND_ENEMY;

    [Token(Token = "0x40025EF")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("")]
    public float MAX_AGGRO_BOT_DIST;

    [Token(Token = "0x40025F0")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Коэфицент точности восприятия позиции ткуда по игроку попали больше - точнее;")]
    public float HIT_POINT_DETECTION;

    [Token(Token = "0x40025F1")]
    [FieldOffset(Offset = "0x44")]
    [Comment("Коэфициент точки опастности при поиске укрытия. Опасная точка")]
    public float DANGER_POINT_CHOOSE_COEF;

    [Token(Token = "0x40025F2")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Коэфициент точки опастности при поиске укрытия. Простая точка")]
    public float SIMPLE_POINT_CHOOSE_COEF;

    [Token(Token = "0x40025F3")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("Какойто коэфициент при поиске точки укрытия")]
    public float LASTSEEN_POINT_CHOOSE_COEF;

    [Token(Token = "0x40025F4")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Какойто коэфициент при поиске точки укрытия")]
    public float COVER_DIST_COEF;

    [Token(Token = "0x40025F5")]
    [FieldOffset(Offset = "0x54")]
    [Comment("")]
    public float DIST_TO_FOUND_SQRT;

    [Token(Token = "0x40025F6")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Если флаг установлен, то босс может входить в состояние паники")]
    public bool BOSS_CAN_PANIC;

    [Token(Token = "0x40025F7")]
    [FieldOffset(Offset = "0x59")]
    [Comment("Ищет ли игрок противника при наличии GoalTarget")]
    public bool SEARCH_TARGET;

    [Token(Token = "0x40025F8")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("")]
    public float ALWAYS_SEARCH_REFRESH_RND_PERIOD;

    [Token(Token = "0x40025F9")]
    [FieldOffset(Offset = "0x60")]
    [Comment("")]
    public bool ALWAYS_SEARCH_ADVANCED_POINT_CHECKS;

    [Token(Token = "0x40025FA")]
    [FieldOffset(Offset = "0x61")]
    [Comment(
        "если флаг установлен хотя бы у одного бота в ботгруппе, то враждебной становится вся группа, в которой есть один враждебный игрок-ЧВК"
    )]
    public bool ENEMY_BY_GROUPS_PMC_PLAYERS;

    [Token(Token = "0x40025FB")]
    [FieldOffset(Offset = "0x62")]
    [Comment(
        "если флаг установлен хотя бы у одного бота в ботгруппе, то враждебной становится вся группа, в которой есть один враждебный дикий игрок"
    )]
    public bool ENEMY_BY_GROUPS_SAVAGE_PLAYERS;

    [Token(Token = "0x40025FC")]
    [FieldOffset(Offset = "0x63")]
    [Comment("Если true то боссы не меняют своё поведение для игрока с высокой репутаций скупщика")]
    public bool BOSS_IGNORE_LOYALTY;

    [Token(Token = "0x40025FD")]
    [FieldOffset(Offset = "0x64")]
    [Comment("являются ли бировцы (живые игроки) врагами по умолчанию для этого бота")]
    public EWarnBehaviour DEFAULT_BEAR_BEHAVIOUR;

    [Token(Token = "0x40025FE")]
    [FieldOffset(Offset = "0x68")]
    [Comment("являются ли юсеки (живые игроки) врагами по умолчанию для этого бота")]
    public EWarnBehaviour DEFAULT_USEC_BEHAVIOUR;

    [Token(Token = "0x40025FF")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("являются ли дикие (живые игроки) врагами по умолчанию для этого бота")]
    public EWarnBehaviour DEFAULT_SAVAGE_BEHAVIOUR;

    [Token(Token = "0x4002600")]
    [FieldOffset(Offset = "0x70")]
    [Comment("список дружественных типов ботов")]
    public WildSpawnType[] FRIENDLY_BOT_TYPES;

    [Token(Token = "0x4002601")]
    [FieldOffset(Offset = "0x78")]
    [Comment(
        "список нейтральных типов ботов. Если бот не может предупреждать, то все боты из этого списка становятся дружественными или враждебными в зависимости от значения DEFAULT_ENEMY_SAVAGE"
    )]
    public WildSpawnType[] WARN_BOT_TYPES;

    [Token(Token = "0x4002602")]
    [FieldOffset(Offset = "0x80")]
    [Comment("список враждебных типов ботов")]
    public WildSpawnType[] ENEMY_BOT_TYPES;

    [Token(Token = "0x4002603")]
    [FieldOffset(Offset = "0x88")]
    [Comment(
        "список ботов которых будут преслеждовать боты как топористов особенные дистанции. Они должны совпадать со список PERSUIT_BOT_TYPES если дистанция <0 то она учитываться не будет"
    )]
    public int[] PERSUIT_BOT_TYPES_DIST;

    [Token(Token = "0x4002604")]
    [FieldOffset(Offset = "0x90")]
    [Comment("список ботов которых будут преслеждовать боты как топористов")]
    public WildSpawnType[] PERSUIT_BOT_TYPES;

    [Token(Token = "0x4002605")]
    [FieldOffset(Offset = "0x98")]
    [Comment("список ботов, при атаке на которых бот будет считать игрока враждебным")]
    public WildSpawnType[] REVENGE_BOT_TYPES;

    [Token(Token = "0x4002606")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Босс может предупреждать игрока на равных со свитой")]
    public bool FOLLOWER_AND_BOSS_WARN_EQUAL_PRIORITY;

    [Token(Token = "0x4002607")]
    [FieldOffset(Offset = "0xA1")]
    [Comment("Игнорирование дружественного огня для ботов-зомби")]
    public bool MUTUAL_IGNORE_FRIENDLY_FIRE;

    [Token(Token = "0x4002608")]
    [FieldOffset(Offset = "0xA4")]
    public float MAX_AGGRO_BOT_DIST_UPPER_LIMIT;

    [Token(Token = "0x4002609")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("")]
    public float MAX_AGGRO_BOT_DIST_SQR_UPPER_LIMIT;

    [Token(Token = "0x400260A")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("")]
    public float MAX_AGGRO_BOT_DIST_SQR;

    [Token(Token = "0x400260B")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("при беге когда до точки укрытия остается меньше Х то базовые опасные точки обнуляются")]
    public float DIST_TO_STOP_RUN_ENEMY;

    [Token(Token = "0x400260C")]
    [FieldOffset(Offset = "0xB4")]
    [Comment("Угл по которому бот понимает что противник смотриит на него")]
    public float ENEMY_LOOK_AT_ME_ANG;

    [Token(Token = "0x400260D")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("min  Уровень агрессивности. [0....inf] На этот коеф умножается собственная сила => вероятность тактических моделей.")]
    public float MIN_START_AGGRESION_COEF;

    [Token(Token = "0x400260E")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("max")]
    public float MAX_START_AGGRESION_COEF;

    [Token(Token = "0x400260F")]
    [FieldOffset(Offset = "0xC0")]
    [Comment("Расстояние с которого бот может \"ощутить\" пулю")]
    public float BULLET_FEEL_DIST;

    [Token(Token = "0x4002610")]
    [FieldOffset(Offset = "0xC4")]
    [Comment(
        "Квадрат расстояния если ближе которого пуля ударится рядом с ботов то он ее воспримет (и если бы в укрытии то посчитает укрытии плохим)"
    )]
    public float BULLET_FEEL_CLOSE_SDIST;

    [Token(Token = "0x4002611")]
    [FieldOffset(Offset = "0xC8")]
    [Comment(
        "Шанс на то что после потери из виду врага и не имея нового бот пойдет искать врага сразу. Применимо только при атакующей тактики. (дальше идет проверка на свою силу и силу врага.)"
    )]
    public float ATTACK_IMMEDIATLY_CHANCE_0_100;

    [Token(Token = "0x4002612")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("Шанс показать фак в момент когда бот увидит игрока")]
    public float CHANCE_FUCK_YOU_ON_CONTACT_100;

    [Token(Token = "0x4002613")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("Насколько падает агресия бота если убьют когонить в его группе.")]
    public float FRIEND_DEAD_AGR_LOW;

    [Token(Token = "0x4002614")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Насколько растет агресия если кто то умер недалеко от них")]
    public float FRIEND_AGR_KILL;

    [Token(Token = "0x4002615")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("")]
    public float LAST_ENEMY_LOOK_TO;

    [Token(Token = "0x4002616")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("")]
    public bool CAN_RECEIVE_PLAYER_REQUESTS_BEAR;

    [Token(Token = "0x4002617")]
    [FieldOffset(Offset = "0xDD")]
    [Comment("")]
    public bool CAN_RECEIVE_PLAYER_REQUESTS_USEC;

    [Token(Token = "0x4002618")]
    [FieldOffset(Offset = "0xDE")]
    [Comment("")]
    public bool CAN_RECEIVE_PLAYER_REQUESTS_SAVAGE;

    [Token(Token = "0x4002619")]
    [FieldOffset(Offset = "0xDF")]
    [Comment("Добавлять ли во враги при нанесении урона")]
    public bool ADD_TO_ENEMY_BY_HIT;

    [Token(Token = "0x400261A")]
    [FieldOffset(Offset = "0xE0")]
    [Comment(
        "Если бота атакует группа и параметр равен FALSE, то бот в ответ атакует тлько агрессора. Если TRUE - то всю группу агрессора"
    )]
    public bool REVENGE_TO_GROUP;

    [Token(Token = "0x400261B")]
    [FieldOffset(Offset = "0xE1")]
    [Comment("Если флаг установлен, то бот атакует агрессора против игрока-дикого")]
    public bool REVENGE_FOR_SAVAGE_PLAYERS;

    [Token(Token = "0x400261C")]
    [FieldOffset(Offset = "0xE2")]
    [Comment("")]
    public bool CAN_USE_MEDS;

    [Token(Token = "0x400261D")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("")]
    public float SUSPETION_POINT_CHANCE_ADD100;

    [Token(Token = "0x400261E")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("")]
    public bool AMBUSH_WHEN_UNDER_FIRE;

    [Token(Token = "0x400261F")]
    [FieldOffset(Offset = "0xEC")]
    [Comment("Псоле того как чела напугали выстрелами и загнали в амбуш - он будет иметь к такому резист на Х сек")]
    public float AMBUSH_WHEN_UNDER_FIRE_TIME_RESIST;

    [Token(Token = "0x4002620")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("Может ли бот лутать кластер в ботзоне с боссом")]
    public bool CAN_LOOT_BOSS_CLUSTER;

    [Token(Token = "0x4002621")]
    [FieldOffset(Offset = "0xF4")]
    [Comment("Если чел выл виден кем то менее Х сек назад - то мы его идем атаковать")]
    public float ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN;

    [Token(Token = "0x4002622")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("Если чел выл виден кем то менее Х сек назад - и мы вне укрытия и укрытия нет то мы похлдим и подожем его.")]
    public float HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN;

    [Token(Token = "0x4002623")]
    [FieldOffset(Offset = "0xFC")]
    [Comment(
        "Когда бот ищет укрытие (в некоторых случаях) если поселедний видимый враг был виден меньше чем Х времени назад то будет пытаться найти позицию со стрельбой"
    )]
    public float FIND_COVER_TO_GET_POSITION_WITH_SHOOT;

    [Token(Token = "0x4002624")]
    [FieldOffset(Offset = "0x100")]
    [Comment("какой тип времени браться для того что бы решить атаковать или нет. Реальный видимы или \"по ощущениям\"")]
    public bool PROTECT_TIME_REAL;

    [Token(Token = "0x4002625")]
    [FieldOffset(Offset = "0x104")]
    [Comment("Шанс что бот когда предупреждает игрока он посреляет рядом а не говорит")]
    public float CHANCE_SHOOT_WHEN_WARN_PLAYER_100;

    [Token(Token = "0x4002626")]
    [FieldOffset(Offset = "0x108")]
    [Comment("")]
    public bool CAN_PANIC_IS_PROTECT;

    [Token(Token = "0x4002627")]
    [FieldOffset(Offset = "0x109")]
    [Comment("Не убегать для защиты себя")]
    public bool NO_RUN_AWAY_FOR_SAFE;

    [Token(Token = "0x4002628")]
    [FieldOffset(Offset = "0x10C")]
    [Comment("Если в части тела меньше чем Х то она будет подвержена лечению")]
    public float PART_PERCENT_TO_HEAL;

    [Token(Token = "0x4002629")]
    [FieldOffset(Offset = "0x110")]
    [Comment("Когда бот защищает когото и последний врга был виден больше чем Х сек назад то можно попытаться похиляться.")]
    public float PROTECT_DELTA_HEAL_SEC;

    [Token(Token = "0x400262A")]
    [FieldOffset(Offset = "0x114")]
    [Comment("")]
    public bool CAN_STAND_BY;

    [Token(Token = "0x400262B")]
    [FieldOffset(Offset = "0x115")]
    [Comment("Может ли бот кдать реквесты другим ботам.")]
    public bool CAN_THROW_REQUESTS;

    [Token(Token = "0x400262C")]
    [FieldOffset(Offset = "0x118")]
    [Comment(
        "После того как бот скажет фразу следущий бот из этойже группы сможет сказать фразу только через Х. Если Х<0 то задержки нет."
    )]
    public float GROUP_ANY_PHRASE_DELAY;

    [Token(Token = "0x400262D")]
    [FieldOffset(Offset = "0x11C")]
    [Comment("Тоже самое что и GROUP_ANY_PHRASE_DELAY только относится к конкретному типу фразы")]
    public float GROUP_EXACTLY_PHRASE_DELAY;

    [Token(Token = "0x400262E")]
    [FieldOffset(Offset = "0x120")]
    [Comment("Тоже самое что и GROUP_ANY_PHRASE_DELAY только относится к конкретному типу фразы")]
    public float GROUP_EXACTLY_PHRASE_DELAY_MAX;

    [Token(Token = "0x400262F")]
    [FieldOffset(Offset = "0x124")]
    [Comment("При наличие врага что бы бот начал хилится враг должен быть дальше чем Х метров")]
    public float DIST_TO_ENEMY_YO_CAN_HEAL;

    [Token(Token = "0x4002630")]
    [FieldOffset(Offset = "0x128")]
    [Comment("Шанс что после первых 2 действий при предупреждении бот будет стоять и ждать след 4 сек.")]
    public float CHANCE_TO_STAY_WHEN_WARN_PLAYER_100;

    [Token(Token = "0x4002631")]
    [FieldOffset(Offset = "0x12C")]
    [Comment("Выйдет из догфайта")]
    public float DOG_FIGHT_OUT;

    [Token(Token = "0x4002632")]
    [FieldOffset(Offset = "0x130")]
    [Comment("Войдет в догфайт")]
    public float DOG_FIGHT_IN;

    [Token(Token = "0x4002633")]
    [FieldOffset(Offset = "0x134")]
    [Comment("Если бот вошел в догфайт более 2 раз за Х сек он вместо этого будет стрелять с места.")]
    public float SHOOT_INSTEAD_DOG_FIGHT;

    [Token(Token = "0x4002634")]
    [FieldOffset(Offset = "0x138")]
    [Comment("Дистанция для перехода в амбушь для пистолетов и шотганов")]
    public float PISTOL_SHOTGUN_AMBUSH_DIST;

    [Token(Token = "0x4002635")]
    [FieldOffset(Offset = "0x13C")]
    [Comment("Дистанция для перехода в амбушь для остального")]
    public float STANDART_AMBUSH_DIST;

    [Token(Token = "0x4002636")]
    [FieldOffset(Offset = "0x140")]
    [Comment("Коэфициент для пересчета силы игрока в амбуш дистанс")]
    public float AI_POWER_COEF;

    [Token(Token = "0x4002637")]
    [FieldOffset(Offset = "0x144")]
    [Comment("")]
    public float COVER_SECONDS_AFTER_LOSE_VISION;

    [Token(Token = "0x4002638")]
    [FieldOffset(Offset = "0x148")]
    [Comment("При поиске укрытий бот будет всегда ныкаться если он имеет повреждения")]
    public bool COVER_SELF_ALWAYS_IF_DAMAGED;

    [Token(Token = "0x4002639")]
    [FieldOffset(Offset = "0x14C")]
    [Comment("Если врга был виден менее Х сек назад то дист до укрытия для бега будет больше на 1.5")]
    public float SEC_TO_MORE_DIST_TO_RUN;

    [Token(Token = "0x400263A")]
    [FieldOffset(Offset = "0x150")]
    [Comment("Перерыв между лечением.")]
    public float HEAL_DELAY_SEC;

    [Token(Token = "0x400263B")]
    [FieldOffset(Offset = "0x154")]
    [Comment("Задержка для ощущения попадания если бот настороже")]
    public float HIT_DELAY_WHEN_HAVE_SMT;

    [Token(Token = "0x400263C")]
    [FieldOffset(Offset = "0x158")]
    [Comment("Задержка для ощущения попадания если бот в мирном")]
    public float HIT_DELAY_WHEN_PEACE;

    [Token(Token = "0x400263D")]
    [FieldOffset(Offset = "0x15C")]
    [Comment("Бот говорит только через очередь фраз и по приоритетам")]
    public bool TALK_WITH_QUERY;

    [Token(Token = "0x400263E")]
    [FieldOffset(Offset = "0x160")]
    [Comment("Сколько времени бот будет паниковать min")]
    public float DANGER_EXPIRE_TIME_MIN;

    [Token(Token = "0x400263F")]
    [FieldOffset(Offset = "0x164")]
    [Comment("Сколько времени бот будет паниковать max")]
    public float DANGER_EXPIRE_TIME_MAX;

    [Token(Token = "0x4002640")]
    [FieldOffset(Offset = "0x168")]
    [Comment("Вес шанса бега при сильной паники")]
    public float PANIC_RUN_WEIGHT;

    [Token(Token = "0x4002641")]
    [FieldOffset(Offset = "0x16C")]
    [Comment("Вес шанса сесть при сильной паники")]
    public float PANIC_SIT_WEIGHT;

    [Token(Token = "0x4002642")]
    [FieldOffset(Offset = "0x170")]
    [Comment("Вес шанса лечь при сильной паники")]
    public float PANIC_LAY_WEIGHT;

    [Token(Token = "0x4002643")]
    [FieldOffset(Offset = "0x174")]
    [Comment("При панеке в патруле nyByOne боты будут спринтовать")]
    public bool ONE_BY_ONE_PANIC_SPRINT;

    [Token(Token = "0x4002644")]
    [FieldOffset(Offset = "0x178")]
    [Comment("Вес шанса ничего не делать при легкой панике")]
    public float PANIC_NONE_WEIGHT;

    [Token(Token = "0x4002645")]
    [FieldOffset(Offset = "0x17C")]
    [Comment("Шанс сесть если паника была легкой (выстрел не в бота или рядом)")]
    public float PANIC_SIT_WEIGHT_PEACE;

    [Token(Token = "0x4002646")]
    [FieldOffset(Offset = "0x180")]
    [Comment("Может ли бот исполнять реквесты")]
    public bool CAN_EXECUTE_REQUESTS;

    [Token(Token = "0x4002647")]
    [FieldOffset(Offset = "0x181")]
    [Comment("Может ли бот предупреждать игроков")]
    public bool CAN_WARN_SELF;

    [Token(Token = "0x4002648")]
    [FieldOffset(Offset = "0x184")]
    [Comment("Если урон был нанесет с дистанции меньше чем Х то бот этого врага \"заметит\", даже если он к нему спиной.")]
    public float DIST_TO_ENEMY_SPOTTED_ON_HIT;

    [Token(Token = "0x4002649")]
    [FieldOffset(Offset = "0x188")]
    [Comment("Сколько бот находитьcя в режиме \"под огнем\"")]
    public float UNDER_FIRE_PERIOD;

    [Token(Token = "0x400264A")]
    [FieldOffset(Offset = "0x18C")]
    [Comment("Использовать медецину только из СейфКонтейнера")]
    public bool MEDS_ONLY_SAFE_CONTAINER;

    [Token(Token = "0x400264B")]
    [FieldOffset(Offset = "0x18D")]
    [Comment("Может ли бот выкидывать вещи")]
    public bool CAN_DROP_ITEMS;

    [Token(Token = "0x400264C")]
    [FieldOffset(Offset = "0x18E")]
    [Comment("Может ли бот поднимать вещи выброшеные другими игроками")]
    public bool CAN_TAKE_ITEMS;

    [Token(Token = "0x400264D")]
    [FieldOffset(Offset = "0x190")]
    [Comment("Дистанция с которой бот увидит и запомнит брошенный предмет")]
    public float THROW_DIST_TO_SEE;

    [Token(Token = "0x400264E")]
    [FieldOffset(Offset = "0x194")]
    [Comment("")]
    public bool CAN_TAKE_ANY_ITEM;

    [Token(Token = "0x400264F")]
    [FieldOffset(Offset = "0x195")]
    [Comment("Будет ли бот преследовать топористов")]
    public bool WILL_PERSUE_AXEMAN;

    [Token(Token = "0x4002650")]
    [FieldOffset(Offset = "0x198")]
    [Comment("Максимальная дистанция на которой бот бдует преследовать топориста бегом.")]
    public float MAX_DIST_TO_RUN_PERSUE_AXEMAN;

    [Token(Token = "0x4002651")]
    [FieldOffset(Offset = "0x19C")]
    [Comment("Максимальная дистанция на которой бот бдует преследовать топориста в режиме All Persuit")]
    public float MAX_DIST_TO_PERSUE_AXEMAN_FORCE;

    [Token(Token = "0x4002652")]
    [FieldOffset(Offset = "0x1A0")]
    [Comment("Максимальная дистанция на которой бот бдует преследовать топориста")]
    public float MAX_DIST_TO_PERSUE_AXEMAN;

    [Token(Token = "0x4002653")]
    [FieldOffset(Offset = "0x1A4")]
    [Comment("Использование хирург набора только из сейф контейнера")]
    public bool SURGE_KIT_ONLY_SAFE_CONTAINER;

    [Token(Token = "0x4002654")]
    [FieldOffset(Offset = "0x1A5")]
    [Comment("")]
    public bool CAN_USE_LONG_COVER_POINTS;

    [Token(Token = "0x4002655")]
    [FieldOffset(Offset = "0x1A6")]
    [Comment("Можно ли есть-пить")]
    public bool CAN_USE_FOOD_DRINK;

    [Token(Token = "0x4002656")]
    [FieldOffset(Offset = "0x1A8")]
    [Comment("Минимальная переодичность для есть-пить")]
    public float FOOD_DRINK_DELAY_SEC;

    [Token(Token = "0x4002657")]
    [FieldOffset(Offset = "0x1AC")]
    [Comment(
        "Что именно делать когда приходишь к трупу  1 - использовать набор медециню 2 - облутать.  Дефолт - смотреть. public bool CAN_TALK = true;"
    )]
    public int HOW_WORK_OVER_DEAD_BODY;

    [Token(Token = "0x4002658")]
    [FieldOffset(Offset = "0x1B0")]
    [Comment("Стартовая пауза при подходе к трупу (в это время говорится фраза)")]
    public float DEADBODYWORK_INITIAL_DELAY;

    [Token(Token = "0x4002659")]
    [FieldOffset(Offset = "0x1B4")]
    [Comment("Пауза при осмотре предметов на трупе (имитация обыска контейнеров)")]
    public float DEADBODYWORK_CHECK_ITEMS_DELAY;

    [Token(Token = "0x400265A")]
    [FieldOffset(Offset = "0x1B8")]
    [Comment("Пауза после каждого взятия предмета")]
    public float DEADBODYWORK_MOVE_ITEMS_DELAY;

    [Token(Token = "0x400265B")]
    [FieldOffset(Offset = "0x1BC")]
    [Comment("Пауза после каждого выбрасывания предмета")]
    public float DEADBODYWORK_DROP_ITEMS_DELAY;

    [Token(Token = "0x400265C")]
    [FieldOffset(Offset = "0x1C0")]
    [Comment("може ли говорить    ")]
    public bool CAN_TALK;

    [Token(Token = "0x400265D")]
    [FieldOffset(Offset = "0x1C1")]
    public bool ACTIVE_FORCE_ATTACK_EVENTS;

    [Token(Token = "0x400265E")]
    [FieldOffset(Offset = "0x1C2")]
    public bool ACTIVE_FOLLOW_PLAYER_EVENTS;

    [Token(Token = "0x400265F")]
    [FieldOffset(Offset = "0x1C3")]
    [Comment("Бот может быть призван на помощь боссом (Например, Тагиллой или Кабаном)")]
    public bool MAY_BE_CALLED_FOR_HELP;

    [Token(Token = "0x4002660")]
    [FieldOffset(Offset = "0x1C4")]
    [Comment(
        "Босс может быть призывать других ботов на помощь (Например, как Тагилла или Кабан). Для призыва необходим соответствующий слой!"
    )]
    public bool MAY_CALL_ANOTHER_BOTS_FOR_HELP;

    [Token(Token = "0x4002661")]
    [FieldOffset(Offset = "0x1C8")]
    [Comment("Количество дополнительных подарков, которые может бот в слое GifterLayer")]
    public int GIFTER_ADDITIONAL_GIFTS;

    [Token(Token = "0x4002662")]
    [FieldOffset(Offset = "0x1CC")]
    [Comment("Если направление прицеливания отличается от направления на цель больше чем этот угол, то БТР не будет стрелять")]
    public float ANGLE_TO_SHOOT_BTR;

    [Token(Token = "0x4002663")]
    [FieldOffset(Offset = "0x1D0")]
    [Comment("Скорость поворота башни БТРа")]
    public float ROTATION_SPEED_BTR;

    [Token(Token = "0x4002664")]
    [FieldOffset(Offset = "0x1D4")]
    [Comment("Игнорирует попадания по себе от других ботов")]
    public bool IGNORE_ANOTHER_BOTS_BEING_HIT;

    [Token(Token = "0x4002665")]
    [FieldOffset(Offset = "0x1D8")]
    [Comment("Расстояние, на котором боты держатся об БТРа")]
    public float AVOID_BTR_RADIUS_SQR;

    [Token(Token = "0x4002666")]
    [FieldOffset(Offset = "0x1DC")]
    [Comment("Невидимые снайперы не атакуют бота с этим флагом")]
    public bool SNIPER_FIRE_IMMUNE;

    [Token(Token = "0x4002667")]
    [FieldOffset(Offset = "0x1DD")]
    [Comment("Проверяет наличие метки неизвестных. И не добавляет во враги если она есть")]
    public bool CHECK_MARK_OF_UNKNOWS;

    [Token(Token = "0x4002668")]
    [FieldOffset(Offset = "0x1E0")]
    [Comment("В каком радиусе бот сообщит информацию о враге когда заметит его")]
    public float SDIST_TO_DELIVER_INFO_WHEN_ENEMY;

    [Token(Token = "0x4002669")]
    [FieldOffset(Offset = "0x1E4")]
    [Comment("Если флаг установлен, то оповещение о враге не принимается")]
    public bool IGNORE_DELIVER_ENEMY_INFO;

    [Token(Token = "0x400266A")]
    [FieldOffset(Offset = "0x1E8")]
    [Comment("Время на которое бот поставит растяжку")]
    public int TRIPWIRE_INERT_TIME;

    [Token(Token = "0x400266B")]
    [FieldOffset(Offset = "0x1EC")]
    [Comment("Если бот пройдет через ловушку (Это НЕ МИНЫ, это фичи из лабиринта) она не сработает")]
    public bool IGNORE_TRAP;

    [Token(Token = "0x400266C")]
    [FieldOffset(Offset = "0x1F0")]
    [Comment("Шанс что если бот пройдет через растяжку она не сработает")]
    public float CHANCE_TO_IGNORE_TRIPWIRE;

    [Token(Token = "0x400266D")]
    [FieldOffset(Offset = "0x1F4")]
    [Comment("Шанс того что, что боты не обнаружат растяжку, 100 = никогда не обнаружат")]
    public float CHANCE_NOT_FIND_TRIPWIRE;

    [Token(Token = "0x400266E")]
    [FieldOffset(Offset = "0x1F8")]
    [Comment("Шанс на деактивацию растяжки")]
    public float CHACE_TO_DEACTIVATE;

    [Token(Token = "0x400266F")]
    [FieldOffset(Offset = "0x1FC")]
    [Comment("Если плеер становиться Drunk то этот бот будет его слушаться")]
    public bool REACT_ADD_DRUNK_ENEMY;

    [Token(Token = "0x4002670")]
    [FieldOffset(Offset = "0x200")]
    [Comment("Если враг дальше чем Х то асаутеры и марксмены будут прятаться")]
    public float DIST_TO_HIDE_ASSAULT;

    [Token(Token = "0x4002671")]
    [FieldOffset(Offset = "0x204")]
    [Comment("Как долго боты из волнового спавна будут патрулироват зону при включенном параметре KeepZoneOnSpawn")]
    public float KEEP_ZONE_ON_SPAWN_TIME_SEC;

    [Token(Token = "0x4002672")]
    [FieldOffset(Offset = "0x208")]
    [Comment("Бот игнорирует всякие разные точки опастности (ловушки к примеру)")]
    public bool IGNORE_DANGER_PLACES;

    [Token(Token = "0x4002673")]
    [FieldOffset(Offset = "0x20C")]
    [Comment("Для слоя PushAndSuppressLayer дистанция с которой бот НЕ будет пушить")]
    public float PUSH_AND_SUPPRESS_HIDE;

    [Token(Token = "0x4002674")]
    [FieldOffset(Offset = "0x210")]
    [Comment("Для слоя PushAndSuppressLayer дистанция с которой бот будет СИЛЬНО пушить")]
    public float PUSH_AND_SUPPRESS_PUSH;

    [Token(Token = "0x4002675")]
    [FieldOffset(Offset = "0x214")]
    [Comment("Если стоит в тру боты при видимости врага, будут в него стрелять даже под арт обстрелом")]
    public bool PRIORITY_FIGHT_UNDER_ARTILLERY;

    [Token(Token = "0x4002676")]
    [FieldOffset(Offset = "0x218")]
    [Comment("Через сколько времени бот потеряет интерес к топористу когда тот выйдет за пределы радиуса")]
    public float LOST_PERIOD_AXE_TARGET;

    [Token(Token = "0x4002677")]
    [FieldOffset(Offset = "0x21C")]
    [Comment("в ноде GoToEnemy мы разрешаем смотреть только по ходу движения если врага не видно")]
    public bool GO_TO_ENEMY_LOOK_ONLY_STRAIGHT;

    [Token(Token = "0x4002678")]
    [FieldOffset(Offset = "0x21D")]
    [Comment("в ноде GoToEnemy мы будем тильтить в строну врага")]
    public bool GO_TO_ENEMY_USE_TILT;

    [Token(Token = "0x60030B9")]
    [Address(RVA = "0x1BBFCF0", Offset = "0x1BBE6F0", VA = "0x181BBFCF0")]
    public BotGlobalsMindSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B9 token=0x60030B9 RVA=0x1BBFCF0");
    }

    [Token(Token = "0x60030BA")]
    [Address(RVA = "0x1BC0380", Offset = "0x1BBED80", VA = "0x181BC0380")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030BA token=0x60030BA RVA=0x1BC0380");
    }
}
