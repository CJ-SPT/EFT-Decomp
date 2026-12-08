// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000669")]
public class BotGlobalPatrolSettings
{
    [Token(Token = "0x400258D")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Время которое бот проводит на точке для осмотра на обычном пути")]
    public float LOOK_TIME_BASE;

    [Token(Token = "0x400258E")]
    [FieldOffset(Offset = "0x14")]
    [Comment(" Время которое бот проводит на точки Резервного пути")]
    public float RESERVE_TIME_STAY;

    [Token(Token = "0x400258F")]
    [FieldOffset(Offset = "0x18")]
    [Comment(" Время которое бот проводит на точке лута Резервного пути")]
    public float RESERVE_LOOT_TIME_STAY;

    [Token(Token = "0x4002590")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Дельта поиска длуга на резервном пути для душевной беседы")]
    public float FRIEND_SEARCH_SEC;

    [Token(Token = "0x4002591")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Дельта фразы в беседе")]
    public float TALK_DELAY;

    [Token(Token = "0x4002592")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Дельта на говорливость")]
    public float MIN_TALK_DELAY;

    [Token(Token = "0x4002593")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Если друзей нет то будем говорить с такой дельтой")]
    public float TALK_DELAY_BIG;

    [Token(Token = "0x4002594")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("базовое время когда бот может решить сменить пути")]
    public float CHANGE_WAY_TIME;

    [Token(Token = "0x4002595")]
    [FieldOffset(Offset = "0x30")]
    [Comment("")]
    public float MIN_DIST_TO_CLOSE_TALK;

    [Token(Token = "0x4002596")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Коэфициент на который режется дистанция в \"мирном\" режиме")]
    public float VISION_DIST_COEF_PEACE;

    [Token(Token = "0x4002597")]
    [FieldOffset(Offset = "0x38")]
    [Comment("")]
    public float MIN_DIST_TO_CLOSE_TALK_SQR;

    [Token(Token = "0x4002598")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Шанс срезать путь при патрулировании")]
    public float CHANCE_TO_CUT_WAY_0_100;

    [Token(Token = "0x4002599")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Минимальный процент на который дистанци пути при патруле мб срезанна")]
    public float CUT_WAY_MIN_0_1;

    [Token(Token = "0x400259A")]
    [FieldOffset(Offset = "0x44")]
    [Comment("Максимальный")]
    public float CUT_WAY_MAX_0_1;

    [Token(Token = "0x400259B")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Шанс сменить путь патрулирования")]
    public float CHANCE_TO_CHANGE_WAY_0_100;

    [Token(Token = "0x400259C")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("Вероятность того что бот попытается сделать контрольный выстрел в тело врага")]
    public int CHANCE_TO_SHOOT_DEADBODY;

    [Token(Token = "0x400259D")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Время жизни подозрительной точки.")]
    public float SUSPETION_PLACE_LIFETIME;

    [Token(Token = "0x400259E")]
    [FieldOffset(Offset = "0x54")]
    [Comment("Через сколько времени если бот встал на резервный маршрут он попробует найти новый.")]
    public float RESERVE_OUT_TIME;

    [Token(Token = "0x400259F")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Дистанция до срединной точки пути для резервных путей что бы путь можно было выбрать.")]
    public float CLOSE_TO_SELECT_RESERV_WAY;

    [Token(Token = "0x40025A0")]
    [FieldOffset(Offset = "0x5C")]
    [Comment(
        "Если бот захочет выполнить запрос на предупреждение он должен быть ближе чем Х к цели по ОСИ Y - это для этажности, но если земля кривая то лучше ставить побольше."
    )]
    public float MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER;

    [Token(Token = "0x40025A1")]
    [FieldOffset(Offset = "0x60")]
    [Comment(
        "Если бот захочет выполнить запрос на предупреждение он должен быть ближе чем Х к цели по ОСИ Y - это для этажности, но если земля кривая то лучше ставить побольше. Только для друзей отряда"
    )]
    public float MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER_ALLY;

    [Token(Token = "0x40025A2")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Может ли вставать на альтернативные пути")]
    public bool CAN_CHOOSE_RESERV;

    [Token(Token = "0x40025A3")]
    [FieldOffset(Offset = "0x65")]
    [Comment("использует ли ТОЛЬКО на альтернативные пути")]
    public bool USE_ONLY_RESERV;

    [Token(Token = "0x40025A4")]
    [FieldOffset(Offset = "0x66")]
    [Comment("всегда выбирают одинаковый с боссом патрульный маршрут")]
    public bool SAME_WITH_BOSS_WAY;

    [Token(Token = "0x40025A5")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Переодичность смены направления взгляда головы.")]
    public float HEAD_TURN_PERIOD_TIME;

    [Token(Token = "0x40025A6")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Переодичность смены направления взгляда головы.")]
    public float HEAD_FRONT_PERIOD_TIME;

    [Token(Token = "0x40025A7")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Шанс проиграть жест при встречи")]
    public float CHANCE_TO_PLAY_GESTURE_WHEN_CLOSE;

    [Token(Token = "0x40025A8")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Скорость поворота головы")]
    public float HEAD_TURN_SPEED;

    [Token(Token = "0x40025A9")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Угл поворота")]
    public float HEAD_ANG_ROTATE;

    [Token(Token = "0x40025AA")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Количество точек скопления лута, из которых бот выбирает случайную")]
    public int LOOT_PATROL_POTENTIAL_CLUSTERS_AMOUNT;

    [Token(Token = "0x40025AB")]
    [FieldOffset(Offset = "0x80")]
    [Comment("шанс сказать фразу во время приветствия")]
    public float CHANCE_TO_PLAY_VOICE_WHEN_CLOSE;

    [Token(Token = "0x40025AC")]
    [FieldOffset(Offset = "0x84")]
    [Comment("")]
    public float GO_TO_NEXT_POINT_DELTA;

    [Token(Token = "0x40025AD")]
    [FieldOffset(Offset = "0x88")]
    [Comment("")]
    public float GO_TO_NEXT_POINT_DELTA_RESERV_WAY;

    [Token(Token = "0x40025AE")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("С какого расстояния ощущают труп")]
    public float DEAD_BODY_SEE_DIST;

    [Token(Token = "0x40025AF")]
    [FieldOffset(Offset = "0x90")]
    [Comment("Если бот оказался дальше чем Х метров то он забудет о теле")]
    public float DEAD_BODY_LEAVE_DIST;

    [Token(Token = "0x40025B0")]
    [FieldOffset(Offset = "0x94")]
    [Comment("Может ли бот смотреть на трупы в мирном режиме")]
    public bool CAN_LOOK_TO_DEADBODIES;

    [Token(Token = "0x40025B1")]
    [FieldOffset(Offset = "0x98")]
    [Comment("Сколько бот будет делать PeacefulAction")]
    public float GESTURE_LENGTH;

    [Token(Token = "0x40025B2")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Надо ли остановиться для PeacefulAction")]
    public bool SHALL_STOP_IN_PEACEFUL_ACTION;

    [Token(Token = "0x40025B3")]
    [FieldOffset(Offset = "0x9D")]
    [Comment("Зафорсить ли оппонента на акшен")]
    public bool FORCE_OPPONENT_TO_PEAEFUL;

    [Token(Token = "0x40025B4")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Сколько секунд бот будет стоять на точке применения набора хирурга")]
    public float RESERVE_USE_SURGE_TIME_STAY;

    [Token(Token = "0x40025B5")]
    [FieldOffset(Offset = "0xA4")]
    [Comment("")]
    public bool RESERV_CAN_USE_MEDS;

    [Token(Token = "0x40025B6")]
    [FieldOffset(Offset = "0xA5")]
    [Comment("Надо ли остановиться для PeacefulAction")]
    public bool USE_PATROL_POINT_ACTION_MOVE_BY_RESERVE_WAY;

    [Token(Token = "0x40025B7")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("Шанс начать использовать хир набор если бот смотрит на тело.")]
    public float USE_SURGIAL_KIT_OVER_THE_BODY_CAHNCE_100;

    [Token(Token = "0x40025B8")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("Шанс начать использовать хир набор второй раз если бот смотрит на тело.")]
    public float USE_SURGIAL_KIT_OVER_THE_BODY_SECOND_CAHNCE_100;

    [Token(Token = "0x40025B9")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("Если у фолловера стоит режим изди вместе с боссом то он задержится на Х")]
    public float FOLLOWER_START_MOVE_DELAY;

    [Token(Token = "0x40025BA")]
    [FieldOffset(Offset = "0xB4")]
    [Comment("Использование закешированных путей для патруля")]
    public bool USE_CHACHE_WAYS;

    [Token(Token = "0x40025BB")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("Список вещей доступных для дропа")]
    public string ITEMS_TO_DROP;

    [Token(Token = "0x40025BC")]
    [FieldOffset(Offset = "0xC0")]
    [Comment(
        "Шанс что бот побежит между точками на патруле если это предусмотрено другими условиями и бот использует кешированные маршруты"
    )]
    public float SPRINT_BETWEEN_CACHED_POINTS;

    [Token(Token = "0x40025BD")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("Базовая Переодичность проверки магазина")]
    public float CHECK_MAGAZIN_PERIOD;

    [Token(Token = "0x40025BE")]
    [FieldOffset(Offset = "0xC8")]
    [Comment("Переодичность с которой бот может есть/пить")]
    public float EAT_DRINK_PERIOD;

    [Token(Token = "0x40025BF")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("")]
    public float WATCH_SECOND_WEAPON_PERIOD;

    [Token(Token = "0x40025C0")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("")]
    public bool CAN_WATCH_SECOND_WEAPON;

    [Token(Token = "0x40025C1")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Базовое время осмотра трупа")]
    public float DEAD_BODY_LOOK_PERIOD;

    [Token(Token = "0x40025C2")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("")]
    public bool CAN_HARD_AIM;

    [Token(Token = "0x40025C3")]
    [FieldOffset(Offset = "0xD9")]
    [Comment("")]
    public bool CAN_PEACEFUL_LOOK;

    [Token(Token = "0x40025C4")]
    [FieldOffset(Offset = "0xDA")]
    [Comment("")]
    public bool CAN_FRIENDLY_TILT;

    [Token(Token = "0x40025C5")]
    [FieldOffset(Offset = "0xDB")]
    [Comment("может ли бот жестикулировать")]
    public bool CAN_GESTUS;

    [Token(Token = "0x40025C6")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("При рождении будет пытаться выбрать резервный путь")]
    public bool TRY_CHOOSE_RESERV_WAY_ON_START;

    [Token(Token = "0x40025C7")]
    [FieldOffset(Offset = "0xDD")]
    [Comment("")]
    public bool CAN_CHECK_MAGAZINE;

    [Token(Token = "0x40025C8")]
    [FieldOffset(Offset = "0xDE")]
    [Comment(" При поднятии предмета всегда отправлять в рюкзак или контейнер")]
    public bool PICKUP_ITEMS_TO_BACKPACK_OR_CONTAINER;

    [Token(Token = "0x40025C9")]
    [FieldOffset(Offset = "0xDF")]
    public bool DO_RANDOM_DROP_ITEM;

    [Token(Token = "0x40025CA")]
    [FieldOffset(Offset = "0xE0")]
    [Comment("Диапазон времени, которое должно пройти после лутания для возможности лутаться в соледующий раз")]
    public float STAY_AFTER_LOOT_TIME_MIN;

    [Token(Token = "0x40025CB")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("Диапазон времени, которое должно пройти после лутания для возможности лутаться в соледующий раз")]
    public float STAY_AFTER_LOOT_TIME_MAX;

    [Token(Token = "0x40025CC")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("Боты используют реальный лутинг или его симуляцию")]
    public bool USE_REAL_LOOTING;

    [Token(Token = "0x40025CD")]
    [FieldOffset(Offset = "0xEC")]
    [Comment("Вероятность в процентах того, что бот дропнет вещь, которую он не стал брать из трупа. Больше = вероятнее.")]
    public float DEAD_BODY_DROP_ITEM_PROBABILITY;

    [Token(Token = "0x40025CE")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("рандом скорости с которйо боыт ходят патролят в слое патроллинга")]
    public float MIN_SPEED_ON_PATROL;

    [Token(Token = "0x40025CF")]
    [FieldOffset(Offset = "0xF4")]
    [Comment("рандом скорости с которйо боыт ходят патролят в слое патроллинга")]
    public float MAX_SPEED_ON_PATROL;

    [Token(Token = "0x40025D0")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("Может ли бот в целом искать места для лута и соответственно их использовать")]
    public bool CAN_FIND_LOOT;

    [Token(Token = "0x60030B5")]
    [Address(RVA = "0x1BBFA30", Offset = "0x1BBE430", VA = "0x181BBFA30")]
    public BotGlobalPatrolSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B5 token=0x60030B5 RVA=0x1BBFA30");
    }

    [Token(Token = "0x60030B6")]
    [Address(RVA = "0x1BBFC70", Offset = "0x1BBE670", VA = "0x181BBFC70")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B6 token=0x60030B6 RVA=0x1BBFC70");
    }
}
