// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200066D")]
public class BotGlobalsBossSettings
{
    [Token(Token = "0x4002698")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Дистанция ближе которой босс будет предупреждать")]
    public float BOSS_DIST_TO_WARNING;

    [Token(Token = "0x4002699")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Дистанция ближе которой босс будет предупреждать. Только для друзей отряда")]
    public float BOSS_DIST_TO_WARNING_ALLY;

    [Token(Token = "0x400269A")]
    [FieldOffset(Offset = "0x18")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT;

    [Token(Token = "0x400269B")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT_ALLY;

    [Token(Token = "0x400269C")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Дистанция ближе которой босс будет предупреждать игроков фракции юсек")]
    public float BOSS_DIST_TO_WARNING_USEC;

    [Token(Token = "0x400269D")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Дистанция ближе которой босс будет предупреждать игроков фракции юсек. Только для друзей отряда")]
    public float BOSS_DIST_TO_WARNING_USEC_ALLY;

    [Token(Token = "0x400269E")]
    [FieldOffset(Offset = "0x28")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT_USEC;

    [Token(Token = "0x400269F")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT_USEC_ALLY;

    [Token(Token = "0x40026A0")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Дистанция ближе которой босс будет предупреждать игроков фракции bear")]
    public float BOSS_DIST_TO_WARNING_BEAR;

    [Token(Token = "0x40026A1")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Дистанция ближе которой босс будет предупреждать игроков фракции bear. Только для друзей отряда")]
    public float BOSS_DIST_TO_WARNING_BEAR_ALLY;

    [Token(Token = "0x40026A2")]
    [FieldOffset(Offset = "0x38")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT_BEAR;

    [Token(Token = "0x40026A3")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_SQRT_BEAR_ALLY;

    [Token(Token = "0x40026A4")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Дистанция выйдя за которую босс перестает обращать внимание на дикого")]
    public float BOSS_DIST_TO_WARNING_OUT;

    [Token(Token = "0x40026A5")]
    [FieldOffset(Offset = "0x44")]
    [Comment("Дистанция выйдя за которую босс перестает обращать внимание на дикого. Только для друзей отряда")]
    public float BOSS_DIST_TO_WARNING_OUT_ALLY;

    [Token(Token = "0x40026A6")]
    [FieldOffset(Offset = "0x48")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_OUT_SQRT;

    [Token(Token = "0x40026A7")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("")]
    public float BOSS_DIST_TO_WARNING_OUT_SQRT_ALLY;

    [Token(Token = "0x40026A8")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Дистанция ближе которой босс будет стрелять.")]
    public float BOSS_DIST_TO_SHOOT;

    [Token(Token = "0x40026A9")]
    [FieldOffset(Offset = "0x54")]
    [Comment("Дистанция ближе которой босс будет стрелять. Только для друзей отряда")]
    public float BOSS_DIST_TO_SHOOT_ALLY;

    [Token(Token = "0x40026AA")]
    [FieldOffset(Offset = "0x58")]
    [Comment("")]
    public float BOSS_DIST_TO_SHOOT_SQRT;

    [Token(Token = "0x40026AB")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("")]
    public float BOSS_DIST_TO_SHOOT_SQRT_ALLY;

    [Token(Token = "0x40026AC")]
    [FieldOffset(Offset = "0x60")]
    [Comment("")]
    public float CHANCE_TO_SEND_GRENADE_100;

    [Token(Token = "0x40026AD")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Дистанция до босса, если до от потенциального укрытия больше чем Х то боты будут не будут занимать его.")]
    public float MAX_DIST_COVER_BOSS;

    [Token(Token = "0x40026AE")]
    [FieldOffset(Offset = "0x68")]
    [Comment("")]
    public float MAX_DIST_COVER_BOSS_SQRT;

    [Token(Token = "0x40026AF")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Дистанция если враг ближе Х то будет отправленна проверка или запрошен бросок грены")]
    public float MAX_DIST_DECIDER_TO_SEND;

    [Token(Token = "0x40026B0")]
    [FieldOffset(Offset = "0x70")]
    [Comment("")]
    public float MAX_DIST_DECIDER_TO_SEND_SQRT;

    [Token(Token = "0x40026B1")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Через столько после потери из видения босс решала будет отправлять челов на проверку")]
    public float TIME_AFTER_LOSE;

    [Token(Token = "0x40026B2")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Но не больше чем Х")]
    public float TIME_AFTER_LOSE_DELTA;

    [Token(Token = "0x40026B3")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Столько он попробудет отправить")]
    public int PERSONS_SEND;

    [Token(Token = "0x40026B4")]
    [FieldOffset(Offset = "0x80")]
    [Comment("Через столько он попробует отправить еще раз")]
    public float DELTA_SEARCH_TIME;

    [Token(Token = "0x40026B5")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Является ли нахождение всех в укрытиях необходимым условием что бы отправлять на проверку")]
    public bool COVER_TO_SEND;

    [Token(Token = "0x40026B6")]
    [FieldOffset(Offset = "0x88")]
    [Comment("Столько босс не будет стрелять во врага дикого пока с ним разбирается свита если этот дикий не стреляет в самого босса")]
    public float WAIT_NO_ATTACK_SAVAGE;

    [Token(Token = "0x40026B7")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Шанс что при выборе пути для патрулирования босс выберет Маршрут Отдыха а не основной")]
    public float CHANCE_USE_RESERVE_PATROL_100;

    [Token(Token = "0x40026B8")]
    [FieldOffset(Offset = "0x90")]
    [Comment("время, через которое предупреждение будет считаться завершённым")]
    public float WARN_PLAYER_PERIOD;

    [Token(Token = "0x40026B9")]
    [FieldOffset(Offset = "0x94")]
    [Comment("объём регенерации хп в бою за минуту (применяется раз в 3 секунды)")]
    public float EFFECT_REGENERATION_PER_MIN;

    [Token(Token = "0x40026BA")]
    [FieldOffset(Offset = "0x98")]
    [Comment("использовать ли обезболивающие на старте")]
    public bool EFFECT_PAINKILLER;

    [Token(Token = "0x40026BB")]
    [FieldOffset(Offset = "0x99")]
    [Comment("Игнорировать голод и жажду")]
    public bool DISABLE_METABOLISM;

    [Token(Token = "0x40026BC")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Дистанция по высоте в рамках которой игрок считается врагом киллы")]
    public float KILLA_Y_DELTA_TO_BE_ENEMY_BOSS;

    [Token(Token = "0x40026BD")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Дистанция в рамках которой игрок считается врагом киллы")]
    public float KILLA_DITANCE_TO_BE_ENEMY_BOSS;

    [Token(Token = "0x40026BE")]
    [FieldOffset(Offset = "0xA4")]
    [Comment("Через сколько секунд босс пойдет искать")]
    public float KILLA_START_SEARCH_SEC;

    [Token(Token = "0x40026BF")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("Сколько длиться контузия.")]
    public float KILLA_CONTUTION_TIME;

    [Token(Token = "0x40026C0")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("ближняя дистанция")]
    public float KILLA_CLOSE_ATTACK_DIST;

    [Token(Token = "0x40026C1")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("средняя дистанция")]
    public float KILLA_MIDDLE_ATTACK_DIST;

    [Token(Token = "0x40026C2")]
    [FieldOffset(Offset = "0xB4")]
    [Comment("дальняя дистанция")]
    public float KILLA_LARGE_ATTACK_DIST;

    [Token(Token = "0x40026C3")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("для остановки и ожидания поиска дистанция")]
    public float KILLA_SEARCH_METERS;

    [Token(Token = "0x40026C4")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("Дистанция для поиска укрытий в режиме защиты")]
    public float KILLA_DEF_DIST_SQRT;

    [Token(Token = "0x40026C5")]
    [FieldOffset(Offset = "0xC0")]
    [Comment("Если бот в течении этой дельты никого не нашел и побывал ближе чем KILLA_SEARCH_METERS то он пойдет посидит отдохнет.")]
    public float KILLA_SEARCH_SEC_STOP_AFTER_COMING;

    [Token(Token = "0x40026C6")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("Если место с которого надо сапресить дальше чем Х то он не будет сапресить.")]
    public float KILLA_DIST_TO_GO_TO_SUPPRESS;

    [Token(Token = "0x40026C7")]
    [FieldOffset(Offset = "0xC8")]
    [Comment("Сколько ждать и не бежать после подавления гранатой")]
    public float KILLA_AFTER_GRENADE_SUPPRESS_DELAY;

    [Token(Token = "0x40026C8")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("После скольки штурмов долен настать перерыв")]
    public int KILLA_CLOSEATTACK_TIMES;

    [Token(Token = "0x40026C9")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("Длительность перерыва")]
    public float KILLA_CLOSEATTACK_DELAY;

    [Token(Token = "0x40026CA")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Килла базовое время ожидания в укрытии.")]
    public float KILLA_HOLD_DELAY;

    [Token(Token = "0x40026CB")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("Если перед набегом на врага пуль меньше чем Х то килла перезарядится")]
    public int KILLA_BULLET_TO_RELOAD;

    [Token(Token = "0x40026CC")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("Если перед набегом на врага пуль меньше чем Х то килла перезарядится")]
    public float PERCENT_BULLET_TO_RELOAD;

    [Token(Token = "0x40026CD")]
    [FieldOffset(Offset = "0xE0")]
    [Comment("Будет ли босс предупреждать (с учетом дистанции)")]
    public bool SHALL_WARN;

    [Token(Token = "0x40026CE")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("")]
    public int KILLA_ENEMIES_TO_ATTACK;

    [Token(Token = "0x40026CF")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("Если враги оказываются на короткой дистанции (менее 30м) босс штурмует их.")]
    public float KILLA_ONE_IS_CLOSE;

    [Token(Token = "0x40026D0")]
    [FieldOffset(Offset = "0xEC")]
    [Comment("НАсколько дольше килла зажимает от пролетающих мима пуль")]
    public float KILLA_TRIGGER_DOWN_DELAY;

    [Token(Token = "0x40026D1")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("НАсколько дольше килла выглядывает из укрытия")]
    public float KILLA_WAIT_IN_COVER_COEF;

    [Token(Token = "0x40026D2")]
    [FieldOffset(Offset = "0xF4")]
    [Comment("Дистанция по высоте в рамках которой игрок считается врагом тагиллы")]
    public float TAGILLA_Y_DELTA_TO_BE_ENEMY_BOSS;

    [Token(Token = "0x40026D3")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("квадрат дистанции, с которой тагилле на помощь будут приходить дикие.")]
    public float TAGILLA_SAVAGE_HELP_SQR_DIST;

    [Token(Token = "0x40026D4")]
    [FieldOffset(Offset = "0xFC")]
    [Comment("ближняя дистанция с игнорированием безопасности")]
    public float TAGILLA_FORCED_CLOSE_ATTACK_DIST;

    [Token(Token = "0x40026D5")]
    [FieldOffset(Offset = "0x100")]
    [Comment(
        "Если враги оказываются на короткой дистанции (менее 15м) босс штурмует их с бОльшим шансом при срабатывании триггера. Расстояние считается по навмешу!"
    )]
    public float TAGILLA_FIRST_ASSAULT_RADIUS;

    [Token(Token = "0x40026D6")]
    [FieldOffset(Offset = "0x104")]
    [Comment("шанс штурма при успешном срабатывании триггера на меньшем радиусе.")]
    public float TAGILLA_FIRST_ASSAULT_CHANCE;

    [Token(Token = "0x40026D7")]
    [FieldOffset(Offset = "0x108")]
    [Comment(
        "Если враги оказываются на короткой дистанции (менее 30м) босс штурмует их с меньшим шансом при срабатывании триггера. Расстояние считается по навмешу!"
    )]
    public float TAGILLA_SECOND_ASSAULT_RADIUS;

    [Token(Token = "0x40026D8")]
    [FieldOffset(Offset = "0x10C")]
    [Comment("шанс штурма при успешном срабатывании триггера на большем радиусе.")]
    public float TAGILLA_SECOND_ASSAULT_CHANCE;

    [Token(Token = "0x40026D9")]
    [FieldOffset(Offset = "0x110")]
    [Comment(
        "квадрат дистанции, начиная с которой Тагилла будет считать врага замеченным, даже если не видел его. В идеале - TAGILLA_CLOSE_ATTACK_DIST"
    )]
    public float TAGILLA_FEEL_ENEMY_DIST_SQR;

    [Token(Token = "0x40026DA")]
    [FieldOffset(Offset = "0x114")]
    [Comment("прекратить преследование, если не нанёс удар в течение такого количества секунд")]
    public float TAGILLA_TIME_TO_PURSUIT_WITHOUT_HITS;

    [Token(Token = "0x40026DB")]
    [FieldOffset(Offset = "0x118")]
    [Comment("не принимать решение преследовать чаще чем раз в X секунд")]
    public float TAGILLA_MELEE_ATTACK_NEXT_DECISION_PERIOD;

    [Token(Token = "0x40026DC")]
    [FieldOffset(Offset = "0x11C")]
    [Comment("шанс штурма при перезарядке")]
    public float TAGILLA_MELEE_CHANCE_RELOAD;

    [Token(Token = "0x40026DD")]
    [FieldOffset(Offset = "0x120")]
    [Comment("шанс штурма при использовании предмета")]
    public float TAGILLA_MELEE_CHANCE_INTERACTION;

    [Token(Token = "0x40026DE")]
    [FieldOffset(Offset = "0x124")]
    [Comment("шанс штурма при использовании инвентаря")]
    public float TAGILLA_MELEE_CHANCE_INVENTORY;

    [Token(Token = "0x40026DF")]
    [FieldOffset(Offset = "0x128")]
    [Comment("шанс штурма при использовании аптечки")]
    public float TAGILLA_MELEE_CHANCE_MEDS;

    [Token(Token = "0x40026E0")]
    [FieldOffset(Offset = "0x12C")]
    [Comment("шанс штурма при близком приближении")]
    public float TAGILLA_MELEE_CHANCE_FORCED;

    [Token(Token = "0x40026E1")]
    [FieldOffset(Offset = "0x130")]
    [Comment("минимальное время между окончанием предыдущего штурма и началом следующего")]
    public float TAGILLA_MIN_TIME_TO_REPEAT_MELEE_ASSAULT;

    [Token(Token = "0x40026E2")]
    [FieldOffset(Offset = "0x134")]
    [Comment("дистанция хотя бы 1 врага до лута меньше чем Х когда все заняли позиции то атаковать")]
    public float KOJANIY_DIST_WHEN_READY;

    [Token(Token = "0x40026E3")]
    [FieldOffset(Offset = "0x138")]
    [Comment("дляу учета количества врагов учитывается этот радиус.")]
    public float KOJANIY_DIST_TO_BE_ENEMY;

    [Token(Token = "0x40026E4")]
    [FieldOffset(Offset = "0x13C")]
    [Comment("Дистанция до лута что бы можно было атаковать")]
    public float KOJANIY_MIN_DIST_TO_LOOT;

    [Token(Token = "0x40026E5")]
    [FieldOffset(Offset = "0x140")]
    [Comment("")]
    public float KOJANIY_MIN_DIST_TO_LOOT_SQRT;

    [Token(Token = "0x40026E6")]
    [FieldOffset(Offset = "0x144")]
    [Comment("Если враг подошел ближе чем Х к свите/боссу то атаковать.")]
    public float KOJANIY_DIST_ENEMY_TOO_CLOSE;

    [Token(Token = "0x40026E7")]
    [FieldOffset(Offset = "0x148")]
    [Comment("Коэфициент допуска к луту по дистанции для врагов больше 1")]
    public float KOJANIY_MANY_ENEMIES_COEF;

    [Token(Token = "0x40026E8")]
    [FieldOffset(Offset = "0x14C")]
    [Comment("Стартовая позиция при драки - true- отсчитывается от бота. false- отсчитывается от Позции для окружения игрока")]
    public bool KOJANIY_FIGHT_CENTER_POS_ME;

    [Token(Token = "0x40026E9")]
    [FieldOffset(Offset = "0x150")]
    [Comment("Дистанция для пересчета. Если последняя точка пересчета больше чем Х относительно новой.")]
    public float KOJANIY_DIST_CORE_SPOS_RECALC;

    [Token(Token = "0x40026EA")]
    [FieldOffset(Offset = "0x154")]
    [Comment("")]
    public float KOJANIY_DIST_CORE_SPOS_RECALC_SQRT;

    [Token(Token = "0x40026EB")]
    [FieldOffset(Offset = "0x158")]
    [Comment("Через сколько кожаный или один из помошников после потери цели из виду дадут выстрелов")]
    public float KOJANIY_START_SUPPERS_SHOOTS_SEC;

    [Token(Token = "0x40026EC")]
    [FieldOffset(Offset = "0x15C")]
    [Comment("Через сколько после первого ложного обстрела можно будет начать второй")]
    public float KOJANIY_START_NEXT_SUPPERS_SHOOTS_SEC;

    [Token(Token = "0x40026ED")]
    [FieldOffset(Offset = "0x160")]
    [Comment("если врагов строго больше чем Х то будет использованна защитная тактика")]
    public int KOJANIY_SAFE_ENEMIES;

    [Token(Token = "0x40026EE")]
    [FieldOffset(Offset = "0x164")]
    [Comment("Через сколько секунд после пропадения из виду боссу/фолловеру становится пох на врага.")]
    public float KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA;

    [Token(Token = "0x40026EF")]
    [FieldOffset(Offset = "0x168")]
    [Comment("Через сколько секунд после пропадения из виду боссу/фолловеру пойдут в ближайшее укрытие")]
    public float KOJANIY_WANNA_GO_TO_CLOSEST_COVER;

    [Token(Token = "0x40026F0")]
    [FieldOffset(Offset = "0x170")]
    [Comment("название желаемого типа пути")]
    public string GLUHAR_FOLLOWER_PATH_NAME;

    [Token(Token = "0x40026F1")]
    [FieldOffset(Offset = "0x178")]
    [Comment("")]
    public float GLUHAR_FOLLOWER_SCOUT_DIST_START_ATTACK;

    [Token(Token = "0x40026F2")]
    [FieldOffset(Offset = "0x17C")]
    [Comment("")]
    public float GLUHAR_FOLLOWER_SCOUT_DIST_END_ATTACK;

    [Token(Token = "0x40026F3")]
    [FieldOffset(Offset = "0x180")]
    [Comment("")]
    public float GLUHAR_BOSS_WANNA_ATTACK_CHANCE_0_100;

    [Token(Token = "0x40026F4")]
    [FieldOffset(Offset = "0x184")]
    [Comment("Дистанция ДО босса с которой можно атаковать ассаутерам.")]
    public float GLUHAR_ASSAULT_ATTACK_DIST;

    [Token(Token = "0x40026F5")]
    [FieldOffset(Offset = "0x188")]
    [Comment("Дистанция если првевысить её то асаутеры перестанут атаковать")]
    public float GLUHAR_STOP_ASSAULT_ATTACK_DIST;

    [Token(Token = "0x40026F6")]
    [FieldOffset(Offset = "0x18C")]
    [Comment("")]
    public float GLUHAR_TIME_TO_ASSAULT;

    [Token(Token = "0x40026F7")]
    [FieldOffset(Offset = "0x190")]
    [Comment("Если бот должен охранять босса, но в текщем укрытии дистанция больше чем Х     то он постарается поменять укртие на поближе")]
    public float DIST_TO_PROTECT_BOSS;

    [Token(Token = "0x40026F8")]
    [FieldOffset(Offset = "0x194")]
    [Comment("Через какое время босс проверит и захочет вызвать подкрепу . Если <0 то не работает")]
    public float GLUHAR_SEC_TO_REINFORSMENTS;

    [Token(Token = "0x40026F9")]
    [FieldOffset(Offset = "0x198")]
    [Comment("Может ли глухать вызывать подкрепу по этим ивентам")]
    public bool GLUHAR_REINFORSMENTS_BY_EXIT;

    [Token(Token = "0x40026FA")]
    [FieldOffset(Offset = "0x199")]
    [Comment("Может ли глухать вызывать подкрепу по этим ивентам")]
    public bool GLUHAR_REINFORSMENTS_BY_EVENT;

    [Token(Token = "0x40026FB")]
    [FieldOffset(Offset = "0x19A")]
    [Comment("Может ли глухать вызывать подкрепу по этим ивентам")]
    public bool GLUHAR_REINFORSMENTS_BY_PLAYER_COME_TO_ZONE;

    [Token(Token = "0x40026FC")]
    [FieldOffset(Offset = "0x19C")]
    [Comment("Если фоловеров меньше чем Х то можно вызывать подкрепу   . Если <0 то не работает")]
    public int GLUHAR_FOLLOWERS_TO_REINFORSMENTS;

    [Token(Token = "0x40026FD")]
    [FieldOffset(Offset = "0x1A0")]
    [Comment("Целевое кол-во по роли")]
    public int GLUHAR_FOLLOWERS_SECURITY;

    [Token(Token = "0x40026FE")]
    [FieldOffset(Offset = "0x1A4")]
    [Comment("Целевое кол-во по роли")]
    public int GLUHAR_FOLLOWERS_ASSAULT;

    [Token(Token = "0x40026FF")]
    [FieldOffset(Offset = "0x1A8")]
    [Comment("Целевое кол-во по роли")]
    public int GLUHAR_FOLLOWERS_SCOUT;

    [Token(Token = "0x4002700")]
    [FieldOffset(Offset = "0x1AC")]
    [Comment("Целевое кол-во по роли")]
    public int GLUHAR_FOLLOWERS_SNIPE;

    [Token(Token = "0x4002701")]
    [FieldOffset(Offset = "0x1B0")]
    [Comment("Дистанция до босса когда он начинает хотеть идти убивать если штурмовики дереться")]
    public float GLUHAR_BOSS_DIST_TO_ENEMY_WANT_KILL;

    [Token(Token = "0x4002702")]
    [FieldOffset(Offset = "0x1B4")]
    [Comment("Сколько секунд отходить в укрытия если тебя концули и враг не виден   ")]
    public float IF_I_HITTED_GO_AWAY_SEC_HIT;

    [Token(Token = "0x4002703")]
    [FieldOffset(Offset = "0x1B8")]
    [Comment("На сколько бот должен отстать от боса что бы перейти на бег если он использует передвижение с остановками.")]
    public float DIST_TO_START_RUN_FOR_COVER_WITH_STOP;

    [Token(Token = "0x4002704")]
    [FieldOffset(Offset = "0x1BC")]
    [Comment(
        "На сколько оставшаяся дистанция пути бота должна отличаться от оставшийся дистанции босса что бы он мог перейти на бег если он использует передвижение с остановками."
    )]
    public float DELTA_DIST_DEST_BOSS_START_RUN_FOR_COVER_WITH_STOP;

    [Token(Token = "0x4002705")]
    [FieldOffset(Offset = "0x1C0")]
    [Comment("Использовать только точки со стрельбой")]
    public bool SANITAR_ONLY_FIGHT_COVERS;

    [Token(Token = "0x4002706")]
    [FieldOffset(Offset = "0x1C1")]
    [Comment("Тактика 2 укрытий")]
    public bool SANITAR_TWO_COVER_TACTIC;

    [Token(Token = "0x4002707")]
    [FieldOffset(Offset = "0x1C4")]
    [Comment("Если фоловров меньше чем Х то предупреждать не будут")]
    public int COUNT_FOLLOWERS_TO_WARN;

    [Token(Token = "0x4002708")]
    [FieldOffset(Offset = "0x1C8")]
    [Comment("Может ли босс при тактике укрытий использовать кусты")]
    public bool RUN_HIDE_CAN_USE_TREE_COVRES;

    [Token(Token = "0x4002709")]
    [FieldOffset(Offset = "0x1CC")]
    [Comment("Если расстояния меньше Х то будет игнорироваться видимость врага для атаки ножом")]
    public float SECTANT_INDOOR_DIST_NOT_TO_ATTACK;

    [Token(Token = "0x400270A")]
    [FieldOffset(Offset = "0x1D0")]
    [Comment("При добавлении бота во враги из-за пересечения радиуса босса, даёт читерную видимость на кадр")]
    public bool SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY;

    [Token(Token = "0x400270B")]
    [FieldOffset(Offset = "0x1D4")]
    [Comment("Сколько надо прстоять в круге что бы стать врагом")]
    public float TOTAL_TIME_KILL;

    [Token(Token = "0x400270C")]
    [FieldOffset(Offset = "0x1D8")]
    [Comment("Через столько после предупрежедния станет врагом     ")]
    public float TOTAL_TIME_KILL_AFTER_WARN;

    [Token(Token = "0x400270D")]
    [FieldOffset(Offset = "0x1DC")]
    [Comment("После скольки пересечений границы круга чел будет атакован")]
    public int COME_INSIDE_TIMES;

    [Token(Token = "0x400270E")]
    [FieldOffset(Offset = "0x1E0")]
    [Comment("Насколько метров надо отойти от начала предупреждания ботов что бы он прекратил предупреждать")]
    public float BOSS_DIST_TO_WARNING_OUT_DELTA;

    [Token(Token = "0x400270F")]
    [FieldOffset(Offset = "0x1E4")]
    [Comment("Насколько метров надо отойти от начала предупреждания ботов что бы он прекратил предупреждать. Только для друзей")]
    public float BOSS_DIST_TO_WARNING_OUT_DELTA_ALLY;

    [Token(Token = "0x4002710")]
    [FieldOffset(Offset = "0x1E8")]
    [Comment("ЧЕрез сколько сек после первого дейтсивя педупреждения будет становится враго")]
    public float TOTAL_TIME_KILL_AFTER_START_WARN;

    [Token(Token = "0x4002711")]
    [FieldOffset(Offset = "0x1EC")]
    [Comment("Сколько врагов видно что бы попытатья поливать гранатометом")]
    public int BIG_PIPE_ARTILLERY_COUNT;

    [Token(Token = "0x4002712")]
    [FieldOffset(Offset = "0x1F0")]
    [Comment("Шанс что босс вместо перемещения лежа будет телепортироваться")]
    public float BOSS_ZRYACHIY_TELEPORT_CHANCE;

    [Token(Token = "0x4002713")]
    [FieldOffset(Offset = "0x1F4")]
    [Comment("минимальная дистанция до фрага что бы можно было телепортироватся")]
    public float BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT;

    [Token(Token = "0x4002714")]
    [FieldOffset(Offset = "0x1F8")]
    [Comment("сколько секунд проходит с рождения бота что бы можно было телепортироватся")]
    public float BOSS_ZRYACHIY_TELEPORT_CAN_SECONDS_FROM_START;

    [Token(Token = "0x4002715")]
    [FieldOffset(Offset = "0x1FC")]
    [Comment("минимальная дистанция для выбора следущего укрытия")]
    public float BOSS_ZRYACHIY_MIN_DIST_TO_NEXT_COVER;

    [Token(Token = "0x4002716")]
    [FieldOffset(Offset = "0x200")]
    [Comment("минимальный уровень тумана что бы можно было перепортиться")]
    public float BOSS_ZRYACHIY_POSSIBLE_FOG;

    [Token(Token = "0x4002717")]
    [FieldOffset(Offset = "0x204")]
    [Comment("если стоит в тру то не будет добавлять во врагов при убийстве других ботов")]
    public bool NOT_ADD_TO_ENEMY_ON_KILLS;

    [Token(Token = "0x4002718")]
    [FieldOffset(Offset = "0x205")]
    [Comment("Босс может отправлять реквесты самому себе и исполнять их. На случай, если боссу нужна логика из реквестов")]
    public bool ALLOW_REQUEST_SELF;

    [Token(Token = "0x4002719")]
    [FieldOffset(Offset = "0x208")]
    [Comment("Если враг стрелял более чем Х сек давно то тагилла может атаковать в мили")]
    public float TAGILLA_MELEE_ATTACK_IF_NO_SHOOT;

    [Token(Token = "0x400271A")]
    [FieldOffset(Offset = "0x20C")]
    [Comment("Для БД шанс перейти в ассаул, или во подавление")]
    public float BLACK_DIVISION_CHANCE_ASSAULT;

    [Token(Token = "0x60030BD")]
    [Address(RVA = "0x1BC04A0", Offset = "0x1BBEEA0", VA = "0x181BC04A0")]
    public BotGlobalsBossSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030BD token=0x60030BD RVA=0x1BC04A0");
    }

    [Token(Token = "0x60030BE")]
    [Address(RVA = "0x1BC0970", Offset = "0x1BBF370", VA = "0x181BC0970")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030BE token=0x60030BE RVA=0x1BC0970");
    }
}
