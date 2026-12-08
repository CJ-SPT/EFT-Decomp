// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000664")]
public class BotGlobalShootData
{
    [Token(Token = "0x400247A")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Кулдаун очередного переключения на подствольный гранатомёт. В секундах")]
    public float SWITCH_TO_UNDERBARREL_WEAPON_COOLDOWN;

    [Token(Token = "0x400247B")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Минимальное время в секундах для проверки принудительного переключения на подствол во время боя")]
    public float MIN_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER;

    [Token(Token = "0x400247C")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Максимальное время в секундах для проверки принудительного переключения на подствол во время боя")]
    public float MAX_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER;

    [Token(Token = "0x400247D")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Максимальное время в секундах после того как цель вышла из прямой видимости для переключения на подствольный гранатомёт.")]
    public float MAX_TIME_SEEN_TO_SWITCH_TO_GRENADE_LAUNCHER;

    [Token(Token = "0x400247E")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Максимальное количество попыток выстрелов подряд из подствольного гранатамёта.")]
    public uint MAX_SUCCESS_GRENADE_LAUNCHER_SHOOT_ATTEMPTS;

    [Token(Token = "0x400247F")]
    [FieldOffset(Offset = "0x24")]
    [Comment("0-100. Вероятность очередного выстрела из подствольного гранатамёта. ")]
    public float SHOOT_PROBABILITY_GRENADE_LAUNCHER;

    [Token(Token = "0x4002480")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Коэфициент в формуле расчёта минимальной дистанции ведения огня с подствольного гранатамёта")]
    public float LOW_DIST_K_FOR_GRENADE_LAUNCHER;

    [Token(Token = "0x4002481")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Минимальная дистанция до цели в метрах, для переключения на подствольный гранатомёт")]
    public float DEFAULT_LOW_DIST_TO_USE_GRENADE_LAUNCHER;

    [Token(Token = "0x4002482")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Порог дистанции до ещё одной цели рядом с текущей")]
    public float DISTANCE_TO_TARGET_NEAR_ENEMY_TRESHOLD;

    [Token(Token = "0x4002483")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Отклонение гистерезиса дистанции до ещё одной цели рядом с текущей")]
    public float DISTANCE_TO_TARGET_NEAR_ENEMY_DEVIATION;

    [Token(Token = "0x4002484")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Время за которое отдача уйдет")]
    public float RECOIL_TIME_NORMALIZE;

    [Token(Token = "0x4002485")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("НАсколько высоко подскочит отдача вверх в метрах в зависимостии от расстояния")]
    public float RECOIL_PER_METER;

    [Token(Token = "0x4002486")]
    [FieldOffset(Offset = "0x40")]
    [Comment("НАсколько высоко подскочит отдача вверх в метрах в зависимостии от расстояния")]
    public float MAX_RECOIL_PER_METER;

    [Token(Token = "0x4002487")]
    [FieldOffset(Offset = "0x44")]
    [Comment("НАсколько высоко подскочит отдача вбок в зависимостии от вертикальной отдачи")]
    public float HORIZONT_RECOIL_COEF;

    [Token(Token = "0x4002488")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Перерыв между выстрелами.")]
    public float WAIT_NEXT_SINGLE_SHOT;

    [Token(Token = "0x4002489")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("Перерыв между выстрелами стационарка пулевая.")]
    public float WAIT_NEXT_STATIONARY_BULLET;

    [Token(Token = "0x400248A")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Перерыв между выстрелами стационарко гранатомет.")]
    public float WAIT_NEXT_STATIONARY_GRENADE;

    [Token(Token = "0x400248B")]
    [FieldOffset(Offset = "0x54")]
    [Comment("Максимальный перерыв между выстремами для снайперов базовый")]
    public float WAIT_NEXT_SINGLE_SHOT_LONG_MAX;

    [Token(Token = "0x400248C")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Минимальный")]
    public float WAIT_NEXT_SINGLE_SHOT_LONG_MIN;

    [Token(Token = "0x400248D")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("Перерыв между сериями выстрелов для заражённых")]
    public float NEXT_SINGLE_SHOT_PAUSE;

    [Token(Token = "0x400248E")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Минимальная длина серии выстрелов для заражённых")]
    public float SINGLE_SHOT_SERIES_TIME_MIN;

    [Token(Token = "0x400248F")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Максимальная длина серии выстрелов для заражённых")]
    public float SINGLE_SHOT_SERIES_TIME_MAX;

    [Token(Token = "0x4002490")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Использовать серии одиночных выстрелов для заражённых")]
    public bool USE_SINGLE_SHOT_SERIES;

    [Token(Token = "0x4002491")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Коэфициент зависимости частоты выстрелов снайперов (каждые Х метров - примерно сек)")]
    public float MARKSMAN_DIST_SEK_COEF;

    [Token(Token = "0x4002492")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Сколько будет зажат палец курсе при одиночном огне")]
    public float FINGER_HOLD_SINGLE_SHOT;

    [Token(Token = "0x4002493")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Сколько будет зажат палец  курсе при огне стационарке пулемете")]
    public float FINGER_HOLD_STATIONARY_BULLET;

    [Token(Token = "0x4002494")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Сколько будет зажат палец  курсе при огне стационарке гранатомете")]
    public float FINGER_HOLD_STATIONARY_GRENADE;

    [Token(Token = "0x4002495")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Сколько будем зажат палец на курсе при автоматическом огне")]
    public float BASE_AUTOMATIC_TIME;

    [Token(Token = "0x4002496")]
    [FieldOffset(Offset = "0x80")]
    [Comment("Коэфициент разлета при автоматической стрельбе")]
    public float AUTOMATIC_FIRE_SCATTERING_COEF;

    [Token(Token = "0x4002497")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Шанс переключится в автоматический огонь еа старте игры")]
    public float CHANCE_TO_CHANGE_TO_AUTOMATIC_FIRE_100;

    [Token(Token = "0x4002498")]
    [FieldOffset(Offset = "0x88")]
    [Comment("Минимальная дельта по стрельбе оружия для укрытий")]
    public float FAR_DIST_ENEMY;

    [Token(Token = "0x4002499")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Если выстрелов из укрытия было сделно больше чем Х то возвращается в укрытие")]
    public int SHOOT_FROM_COVER;

    [Token(Token = "0x400249A")]
    [FieldOffset(Offset = "0x90")]
    [Comment("")]
    public float FAR_DIST_ENEMY_SQR;

    [Token(Token = "0x400249B")]
    [FieldOffset(Offset = "0x94")]
    [Comment("Коэфициент на каоторы домнажается эффективная дистанция стрельбы что бы получить максимальную дистанцию стельбы.")]
    public float MAX_DIST_COEF;

    [Token(Token = "0x400249C")]
    [FieldOffset(Offset = "0x98")]
    [Comment("типа скорострельность 600 в мин => 10 в сек => 1 в 0.1 сек.")]
    public float RECOIL_DELTA_PRESS;

    [Token(Token = "0x400249D")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Ессли враг дальше чем Х и у бота закончились патроны то он побежит в укрытие и перезарядится там.")]
    public float RUN_DIST_NO_AMMO;

    [Token(Token = "0x400249E")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("")]
    public float RUN_DIST_NO_AMMO_SQRT;

    [Token(Token = "0x400249F")]
    [FieldOffset(Offset = "0xA4")]
    [Comment("Сколько раз надо несмочь выстрелить что бы не пытаться дальше стрелять, а пойти попрятаться.")]
    public int CAN_SHOOTS_TIME_TO_AMBUSH;

    [Token(Token = "0x40024A0")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("Если враг был виден более NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_SEC сек назад и в магазине меньше чем Х патронов то перезарядится")]
    public float NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_PERCENT;

    [Token(Token = "0x40024A1")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("")]
    public float NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_SEC;

    [Token(Token = "0x40024A2")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("Если врагов давно небыло и в магазине меньше чем Х процентов патронов то перезарядится")]
    public float RELOAD_PECNET_NO_ENEMY;

    [Token(Token = "0x40024A3")]
    [FieldOffset(Offset = "0xB4")]
    [Comment("Шанс поменять оружие если кончились патроны.")]
    public float CHANCE_TO_CHANGE_WEAPON;

    [Token(Token = "0x40024A4")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("Шанс поменять оружие если кончились патроны иу врага есть шлем.")]
    public float CHANCE_TO_CHANGE_WEAPON_WITH_HELMET;

    [Token(Token = "0x40024A5")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("бот будет менять оружие только если враг дальше чем Х.")]
    public float LOW_DIST_TO_CHANGE_WEAPON;

    [Token(Token = "0x40024A6")]
    [FieldOffset(Offset = "0xC0")]
    [Comment("бот будет менять оружие только если враг ближе чем Х.")]
    public float FAR_DIST_TO_CHANGE_WEAPON;

    [Token(Token = "0x40024A7")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("Настолько противник будет считаться засапрешеным если его сапрсить пулями")]
    public float SUPPRESS_BY_SHOOT_TIME;

    [Token(Token = "0x40024A8")]
    [FieldOffset(Offset = "0xC8")]
    [Comment("Сколько раз надо нажать на спуск что бы противник стал засапрешеным")]
    public int SUPPRESS_TRIGGERS_DOWN;

    [Token(Token = "0x40024A9")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("Сколько раз надо нажать на спуск что бы противник стал засапрешеным при условии списка точек")]
    public int SUPPRESS_TRIGGERS_DOWN_AS_LIST;

    [Token(Token = "0x40024AA")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("")]
    public float DIST_TO_CHANGE_TO_MAIN;

    [Token(Token = "0x40024AB")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Дистанция от врага при которой бот покинет АГС_17. ")]
    public float AGS_17_DIST_TO_LEAVE;

    [Token(Token = "0x40024AC")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("Дистанция с которой можно бить/начать комбо")]
    public float DIST_TO_HIT_MELEE;

    [Token(Token = "0x40024AD")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("Дистанция с которой можно продолжить комбо")]
    public float DIST_TO_HIT_MELEE_CONTINUE_COMBO;

    [Token(Token = "0x40024AE")]
    [FieldOffset(Offset = "0xE0")]
    [Comment("Дистанция с которой нужно остановить спринт")]
    public float DIST_TO_STOP_SPRINT_MELEE;

    [Token(Token = "0x40024AF")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("Переодичность удара")]
    public float TRY_HIT_PERIOD_MELEE;

    [Token(Token = "0x40024B0")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("насколько блокировать стрельбу когда ложишься")]
    public float BLOCK_PERIOD_WHEN_LAY;

    [Token(Token = "0x40024B1")]
    [FieldOffset(Offset = "0xEC")]
    [Comment("как часто может менять оружие в руках")]
    public float CHANGE_WEAPON_PERIOD;

    [Token(Token = "0x40024B2")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("флаг для комбо атак в OneMeleeAttackNode")]
    public bool USE_MELEE_COMBOS;

    [Token(Token = "0x40024B3")]
    [FieldOffset(Offset = "0xF4")]
    [Comment("Время перезарядки мили удара в ноде OneHitNode")]
    public float MELEE_RESET_HIT_TIME;

    [Token(Token = "0x40024B4")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("Дистанция, ближе которой бот не пытается подойти в мили ноде")]
    public float MELEE_STOP_MOVE_DISTANCE;

    [Token(Token = "0x40024B5")]
    [FieldOffset(Offset = "0xFC")]
    [Comment("100% - оружие ломается как у обычных игроков, 50% - в 2 раза реже, 0 - никогда")]
    public int VALIDATE_MALFUNCTION_CHANCE;

    [Token(Token = "0x40024B6")]
    [FieldOffset(Offset = "0x100")]
    [Comment(
        "шанс чинить оружие сразу в момент поломки, не убегая в укрытие. Если не срабатывает - бот сначала прячется, только потом чинит"
    )]
    public int REPAIR_MALFUNCTION_IMMEDIATE_CHANCE;

    [Token(Token = "0x40024B7")]
    [FieldOffset(Offset = "0x104")]
    [Comment("время в секундах между перехода в ноду малфанкшена и осмотром оружия")]
    public float DELAY_BEFORE_EXAMINE_MALFUNCTION;

    [Token(Token = "0x40024B8")]
    [FieldOffset(Offset = "0x108")]
    [Comment("время в секундах между осмотром оружия и непосредственно починкой")]
    public float DELAY_BEFORE_FIX_MALFUNCTION;

    [Token(Token = "0x40024B9")]
    [FieldOffset(Offset = "0x10C")]
    [Comment("Бот попытается сменить оружие вместо перезарядки в бою")]
    public bool TRY_CHANGE_WEAPON_INSTEAD_RELOAD;

    [Token(Token = "0x40024BA")]
    [FieldOffset(Offset = "0x10D")]
    [Comment("Милишная атака делает зиг заг")]
    public bool MELEE_ATTACK_ZIG_ZAG;

    [Token(Token = "0x40024BB")]
    [FieldOffset(Offset = "0x110")]
    [Comment("Минимальная дистанция до противника когда бот попытается сменить оружие вместо перезарядки в бою")]
    public float MIN_DIST_TO_ENEMY_TO_CHANGE_WEAPON_INSTEAD_RELOAD;

    [Token(Token = "0x40024BC")]
    [FieldOffset(Offset = "0x114")]
    [Comment("Шанс сменить оружие вместо перезарядки в бою")]
    public float CHANCE_TO_CHANGE_WEAPON_INSTEAD_RELOAD;

    [Token(Token = "0x40024BD")]
    [FieldOffset(Offset = "0x118")]
    [Comment("Шанс сменить оружие вместо перезарядки в бою когда у противника нет шлема")]
    public float CHANCE_TO_CHANGE_WEAPON_INSTEAD_RELOAD_ENEMY_WITHOUT_HELM;

    [Token(Token = "0x40024BE")]
    [FieldOffset(Offset = "0x11C")]
    [Comment("дистанция для остановки перед рукопашной атакой (положительная == промежать за спину игрока)")]
    public float MELEE_STOP_DIST;

    [Token(Token = "0x40024BF")]
    [FieldOffset(Offset = "0x120")]
    [Comment("Блокировка стиринга ботгов (создавалась для БТРа)")]
    public bool BLOCK_STEERING;

    [Token(Token = "0x40024C0")]
    [FieldOffset(Offset = "0x121")]
    [Comment("Блокировка стиринга ботгов (создавалась для БТРа)")]
    public bool USE_BTR_CANSHOOT;

    [Token(Token = "0x40024C1")]
    [FieldOffset(Offset = "0x124")]
    [Comment("Дистанция, на которой используется AssaultEnemyFarLayer для всех пушек")]
    public float FAR_DISTANCE_ALL_WEAPONS;

    [Token(Token = "0x40024C2")]
    [FieldOffset(Offset = "0x128")]
    [Comment("Дистанция, на которой используется AssaultEnemyFarLayer для пистолетов")]
    public float FAR_DISTANCE_PISTOLS;

    [Token(Token = "0x40024C3")]
    [FieldOffset(Offset = "0x12C")]
    [Comment("Дистанция, на которой используется AssaultEnemyFarLayer для дробовиков")]
    public float FAR_DISTANCE_SHOTGUNS;

    [Token(Token = "0x40024C4")]
    [FieldOffset(Offset = "0x130")]
    [Comment("Длительность замечения противника, после которой бот в AssaultEnemyFarLayer будет менять позицию")]
    public float FAR_DIST_EYE_CONTACT_TIME_TO_CHANGE_COVER;

    [Token(Token = "0x40024C5")]
    [FieldOffset(Offset = "0x134")]
    [Comment("меняет ли бот оружие на основное во время патруля")]
    public bool CHANGE_TO_MAIN_WEAPON_WHEN_PATROL;

    [Token(Token = "0x40024C6")]
    [FieldOffset(Offset = "0x138")]
    [Comment("")]
    public float SHOOT_IMMEDIATELY_DIST;

    [Token(Token = "0x40024C7")]
    [FieldOffset(Offset = "0x13C")]
    public bool CAN_STOP_SHOOT_CAUSE_ANIMATOR;

    [Token(Token = "0x40024C8")]
    [FieldOffset(Offset = "0x13D")]
    public bool TRY_CHANGE_WEAPON_WHEN_RELOAD;

    [Token(Token = "0x40024C9")]
    [FieldOffset(Offset = "0x13E")]
    public bool CHANGE_TO_MAIN_WHEN_SUPPORT_NO_AMMO;

    [Token(Token = "0x40024CA")]
    [FieldOffset(Offset = "0x140")]
    public float LAST_SEEN_TIME_TO_START_SUPPRESS_STATIONARY_AGS;

    [Token(Token = "0x40024CB")]
    [FieldOffset(Offset = "0x144")]
    public float STATIONARY_GRENADE_MIN_DIST_TO_TAKE;

    [Token(Token = "0x40024CC")]
    [FieldOffset(Offset = "0x148")]
    public double STATIONARY_SIMPLE_MIN_DIST_TO_TAKE;

    [Token(Token = "0x40024CD")]
    [FieldOffset(Offset = "0x150")]
    public bool NO_OFFSET_SHOOTING_FROM_PLAYER;

    [Token(Token = "0x40024CE")]
    [FieldOffset(Offset = "0x151")]
    public bool ALTERNATIVE_KNIFE_KICK;

    [Token(Token = "0x40024CF")]
    [FieldOffset(Offset = "0x154")]
    [Comment("дистанция с которой бот выключает авто огонь")]
    public float DITANCE_TO_OFF_AUTO_FIRE;

    [Token(Token = "0x40024D0")]
    [FieldOffset(Offset = "0x158")]
    [Comment("дистанция с которой бот может включать авто огонь")]
    public float DITANCE_TO_ON_AUTO_FIRE;

    [Token(Token = "0x40024D1")]
    [FieldOffset(Offset = "0x15C")]
    [Comment("дистанция с которой бот не промахиваеться")]
    public float MISS_ON_CRITICAL_DIST;

    [Token(Token = "0x40024D2")]
    [FieldOffset(Offset = "0x160")]
    [Comment("Бот промахиваеться после спринта")]
    public bool MISS_AFTER_SPRINT;

    [Token(Token = "0x40024D3")]
    [FieldOffset(Offset = "0x161")]
    [Comment("Бот промахиваеться если роль совпадает с его ролью")]
    public bool MISS_ON_SAME_BOT;

    [Token(Token = "0x40024D4")]
    [FieldOffset(Offset = "0x162")]
    [Comment("Бот промахиваеться если цель из его группы")]
    public bool MISS_ON_SAME_GROUP;

    [Token(Token = "0x40024D5")]
    [FieldOffset(Offset = "0x163")]
    [Comment("Бот промахиваеться в голову")]
    public bool MISS_TO_HEAD;

    [Token(Token = "0x40024D6")]
    [FieldOffset(Offset = "0x164")]
    [Comment("Бот промахиваеться во время движения")]
    public bool MISS_ON_MOVE;

    [Token(Token = "0x40024D7")]
    [FieldOffset(Offset = "0x165")]
    [Comment("Бот промахиваеться во время анимаций перехода")]
    public bool MISS_ON_TRANSITION;

    [Token(Token = "0x40024D8")]
    [FieldOffset(Offset = "0x168")]
    [Comment("Минимальное время которое бот должен потратить на выход из укрытия")]
    public float MIN_TIME_MOVE_OUT_COVER;

    [Token(Token = "0x60030AB")]
    [Address(RVA = "0x1BBF150", Offset = "0x1BBDB50", VA = "0x181BBF150")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AB token=0x60030AB RVA=0x1BBF150");
    }

    [Token(Token = "0x60030AC")]
    [Address(RVA = "0x1BBF180", Offset = "0x1BBDB80", VA = "0x181BBF180")]
    public BotGlobalShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AC token=0x60030AC RVA=0x1BBF180");
    }
}
