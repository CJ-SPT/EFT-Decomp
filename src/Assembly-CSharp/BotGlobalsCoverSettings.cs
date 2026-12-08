// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000668")]
public class BotGlobalsCoverSettings
{
    [Token(Token = "0x4002549")]
    [FieldOffset(Offset = "0x10")]
    [Comment("min Время после которогобог убежавший в засаду может вернутся в режим атаки")]
    public float RETURN_TO_ATTACK_AFTER_AMBUSH_MIN;

    [Token(Token = "0x400254A")]
    [FieldOffset(Offset = "0x14")]
    [Comment("max")]
    public float RETURN_TO_ATTACK_AFTER_AMBUSH_MAX;

    [Token(Token = "0x400254B")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Дистанция на которой бот пугается выстрела и перестает считать свое укрытие надежным")]
    public float SOUND_TO_GET_SPOTTED;

    [Token(Token = "0x400254C")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Время которое после послейдней перестрелки бот будет сидеть в укрытии (При атакующем состоянии) по любому")]
    public float TIME_TO_MOVE_TO_COVER;

    [Token(Token = "0x400254D")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Максимальная дистанция при которйо бот считается в укрытии, после перепоиска точки укрытия")]
    public float MAX_DIST_OF_COVER;

    [Token(Token = "0x400254E")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Дельта для перерасчета поиска укрытия во время бега.")]
    public float CHANGE_RUN_TO_COVER_SEC;

    [Token(Token = "0x400254F")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Дельта для перерасчета поиска укрытия во время бега от гранаты.")]
    public float CHANGE_RUN_TO_COVER_SEC_GREANDE;

    [Token(Token = "0x4002550")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("")]
    public float MIN_DIST_TO_ENEMY;

    [Token(Token = "0x4002551")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Если мы уже приблизились к нашей точке на Х м. То она не может быть сменена")]
    public float DIST_CANT_CHANGE_WAY;

    [Token(Token = "0x4002552")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Если игрок смотрит на меня и ближе чем Х то укрытия считается ненадежным и будет покинуто")]
    public float DIST_CHECK_SFETY;

    [Token(Token = "0x4002553")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Как часто крытие проверяется на сохранность")]
    public float TIME_CHECK_SAFE;

    [Token(Token = "0x4002554")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Время за которое бот выглядывает и прячется за укрытиям")]
    public float HIDE_TO_COVER_TIME;

    [Token(Token = "0x4002555")]
    [FieldOffset(Offset = "0x40")]
    [Comment("")]
    public float MAX_DIST_OF_COVER_SQR;

    [Token(Token = "0x4002556")]
    [FieldOffset(Offset = "0x44")]
    [Comment("")]
    public float DIST_CANT_CHANGE_WAY_SQR;

    [Token(Token = "0x4002557")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Если бот был обнаружет то все точки укрытий в этом радиусе будут помеченны как обнаруженные")]
    public float SPOTTED_COVERS_RADIUS;

    [Token(Token = "0x4002558")]
    [FieldOffset(Offset = "0x4C")]
    [Comment(
        "Если последний увиденный враг был меньше стольки секунд назад, то бот не в укрытии позиции будет смотреть на последнюю узвестную точку"
    )]
    public float LOOK_LAST_ENEMY_POS_MOVING;

    [Token(Token = "0x4002559")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Если последний увиденный враг был меньше стольки секунд назад, и LOOK_LAST_ENEMY_POS_DIST то бот смотр на него ")]
    public float LOOK_LAST_ENEMY_POS_LONG;

    [Token(Token = "0x400255A")]
    [FieldOffset(Offset = "0x54")]
    [Comment(
        "Если последний увиденный враг был меньше стольки секунд назад, то бот не в укрытии позиции будет смотреть на последнюю узвестную точку"
    )]
    public float LOOK_LAST_ENEMY_POS_DIST;

    [Token(Token = "0x400255B")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Если последний увиденный враг был меньше больше X секунд назад, и по боту попали недавно то бот взглянет в сторону урона")]
    public float LOOK_TO_HIT_POINT_IF_LAST_ENEMY;

    [Token(Token = "0x400255C")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("Время если последняя увиденная точка была меньше стольки сек. Юот при осмотре места подозрительного места.")]
    public float LOOK_LAST_ENEMY_POS_LOOKAROUND;

    [Token(Token = "0x400255D")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Максимальный угл отклонения когда бот сидит в укрытии и смотри вдоль стены")]
    public int OFFSET_LOOK_ALONG_WALL_ANG;

    [Token(Token = "0x400255E")]
    [FieldOffset(Offset = "0x64")]
    [Comment("При замечании гранаты все укрытия в этом радиусе будут помеченны как ненадежные.")]
    public float SPOTTED_GRENADE_RADIUS;

    [Token(Token = "0x400255F")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Столько сек укрытия будет оставаться ненадежным.")]
    public float MAX_SPOTTED_TIME_SEC;

    [Token(Token = "0x4002560")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Столько бот сидит в укрытиях передвигаясь перебежками ко врагу который потерялся из виду")]
    public float WAIT_INT_COVER_FINDING_ENEMY;

    [Token(Token = "0x4002561")]
    [FieldOffset(Offset = "0x70")]
    [Comment("")]
    public float CLOSE_DIST_POINT_SQRT;

    [Token(Token = "0x4002562")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Через сколько секунд для выглядывания из за угрытия позция точно будет считаться непростреливаемой.")]
    public float DELTA_SEEN_FROM_COVE_LAST_POS;

    [Token(Token = "0x4002563")]
    [FieldOffset(Offset = "0x78")]
    [Comment("При")]
    public bool MOVE_TO_COVER_WHEN_TARGET;

    [Token(Token = "0x4002564")]
    [FieldOffset(Offset = "0x79")]
    [Comment("")]
    public bool RUN_COVER_IF_CAN_AND_NO_ENEMIES;

    [Token(Token = "0x4002565")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Столько укрытие будет ненадежным после броска гранаты рядом.")]
    public float SPOTTED_GRENADE_TIME;

    [Token(Token = "0x4002566")]
    [FieldOffset(Offset = "0x80")]
    [Comment("При поске точек на максимальную близость к бот будет учитываться дельта по У")]
    public bool DEPENDS_Y_DIST_TO_BOT;

    [Token(Token = "0x4002567")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Бот будет убегать в укрытие если оно ближе чем Х")]
    public float RUN_IF_FAR;

    [Token(Token = "0x4002568")]
    [FieldOffset(Offset = "0x88")]
    [Comment("")]
    public float RUN_IF_FAR_SQRT;

    [Token(Token = "0x4002569")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Бот будет идти отстреливаясь в укрытие если оно ближе чем Х но больше чем RUN_IF_FAR")]
    public float STAY_IF_FAR;

    [Token(Token = "0x400256A")]
    [FieldOffset(Offset = "0x90")]
    [Comment("")]
    public float STAY_IF_FAR_SQRT;

    [Token(Token = "0x400256B")]
    [FieldOffset(Offset = "0x94")]
    [Comment("проверять безопастность укрытия по тому смотрит ли на него враг.")]
    public bool CHECK_COVER_ENEMY_LOOK;

    [Token(Token = "0x400256C")]
    [FieldOffset(Offset = "0x98")]
    [Comment("Если рядом с ботом который сидит в укрытии сделанно больше чем Х выстрелов то он посчитает это укрытие невалидным")]
    public int SHOOT_NEAR_TO_LEAVE;

    [Token(Token = "0x400256D")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Если рядом с ботом который сидит в укрытии был сделан выстрел то он будет считать не чаще чем раз в Х сек")]
    public float SHOOT_NEAR_SEC_PERIOD;

    [Token(Token = "0x400256E")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Если вражины в бот попали больше чем Х то он посчитает укрытие невалидным")]
    public int HITS_TO_LEAVE_COVER;

    [Token(Token = "0x400256F")]
    [FieldOffset(Offset = "0xA4")]
    [Comment("Если не вражины в бота попали больше чем Х то он посчитает укрытие невалидным")]
    public int HITS_TO_LEAVE_COVER_UNKNOWN;

    [Token(Token = "0x4002570")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("Столько времени посл того как бота выкинут из укрытия он будет в догфайте")]
    public float DOG_FIGHT_AFTER_LEAVE;

    [Token(Token = "0x4002571")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("Игноировать стены при сидении в укртии при реакции на выстрелы.")]
    public bool NOT_LOOK_AT_WALL_IS_DANGER;

    [Token(Token = "0x4002572")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("Если указано число больше чем 0 то бот будет стараться выбирать укрытия с уровнем защиты более Х")]
    public float MIN_DEFENCE_LEVEL;

    [Token(Token = "0x4002573")]
    [FieldOffset(Offset = "0xB4")]
    [Comment(
        "Если в результате поика в ближайшем радиусе укрытий откуда можно стрелять нет то след итерация будет без обязательной стрельбы"
    )]
    public bool REWORK_NOT_TO_SHOOT;

    [Token(Token = "0x4002574")]
    [FieldOffset(Offset = "0xB5")]
    [Comment("Удалять ли точки ЗА точками угрозы")]
    public bool DELETE_POINTS_BEHIND_ENEMIES;

    [Token(Token = "0x4002575")]
    [FieldOffset(Offset = "0xB8")]
    [Comment("Если блиэе к точке чем GOOD_DIST_TO_POINT*Х - то точка хорошая")]
    public float GOOD_DIST_TO_POINT_COEF;

    [Token(Token = "0x4002576")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("Если враг подошел ближе чем Х и враг был виден то бот покинет укрытие")]
    public float ENEMY_DIST_TO_GO_OUT;

    [Token(Token = "0x4002577")]
    [FieldOffset(Offset = "0xC0")]
    [Comment("Проверка при поиске укрытий на наличие рядом ближайшего друга")]
    public bool CHECK_CLOSEST_FRIEND;

    [Token(Token = "0x4002578")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("")]
    public float MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT;

    [Token(Token = "0x4002579")]
    [FieldOffset(Offset = "0xC8")]
    [Comment("Если враг ближе чем Х к этой точке то бот будет считать что там нельзя спрятаться")]
    public float MIN_TO_ENEMY_TO_BE_NOT_SAFE;

    [Token(Token = "0x400257A")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("Если нельзя выглядывать, то надо ли сидеть")]
    public bool SIT_DOWN_WHEN_HOLDING;

    [Token(Token = "0x400257B")]
    [FieldOffset(Offset = "0xD0")]
    [Comment("Если врага не видно больше чем Х сек , то бот покинет стационарку")]
    public float STATIONARY_WEAPON_NO_ENEMY_GETUP;

    [Token(Token = "0x400257C")]
    [FieldOffset(Offset = "0xD4")]
    [Comment("Если стационарка дальше чем Х то бот точно не будет сипользовать эту стационарку")]
    public float STATIONARY_WEAPON_MAX_DIST_TO_USE;

    [Token(Token = "0x400257D")]
    [FieldOffset(Offset = "0xD8")]
    [Comment("Сколько раз бот должен почуствовать пулю что бы покинуть стационарку")]
    public int STATIONARY_SPOTTED_TIMES_TO_LEAVE;

    [Token(Token = "0x400257E")]
    [FieldOffset(Offset = "0xDC")]
    [Comment("Глобальный переключатель возможности использования стационарки")]
    public bool STATIONARY_CAN_USE;

    [Token(Token = "0x400257F")]
    [FieldOffset(Offset = "0xDD")]
    [Comment("Может ли бот находять в хорошем укрытии решить перейти на стационарку")]
    public bool CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY;

    [Token(Token = "0x4002580")]
    [FieldOffset(Offset = "0xE0")]
    [Comment("Дельта проверки желания пойти к стационарки")]
    public float CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_DELTA;

    [Token(Token = "0x4002581")]
    [FieldOffset(Offset = "0xE4")]
    [Comment("Радиус проверки желания пойти к стационарки")]
    public float CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_RADIUS;

    [Token(Token = "0x4002582")]
    [FieldOffset(Offset = "0xE8")]
    [Comment("Если врга виден (не мы подвластен обстрелу) и ближе чем Х метров то кончаем холдить. ")]
    public float END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE;

    [Token(Token = "0x4002583")]
    [FieldOffset(Offset = "0xEC")]
    [Comment("Если враг дальше чем X то  прекращать поиск укрытий откуда можно стрелять")]
    public float DIST_MAX_REWORK_NOT_TO_SHOOT;

    [Token(Token = "0x4002584")]
    [FieldOffset(Offset = "0xF0")]
    [Comment("Если враг дальше чем X то  прекращать поиск укрытий откуда можно стрелять")]
    public float SDIST_MAX_REWORK_NOT_TO_SHOOT;

    [Token(Token = "0x4002585")]
    [FieldOffset(Offset = "0xF4")]
    [Comment("Использовать опасные зоны и замечать их")]
    public bool USE_DANGER_AREAS;

    [Token(Token = "0x4002586")]
    [FieldOffset(Offset = "0xF8")]
    [Comment("")]
    public int MAX_ITERATIONS;

    [Token(Token = "0x4002587")]
    [FieldOffset(Offset = "0xFC")]
    [Comment("Через сколько секунд бот покинет укрытия если цель видна а стрелять не может.")]
    public float CHANGE_COVER_IF_CANT_SHOOT_SEC;

    [Token(Token = "0x4002588")]
    [FieldOffset(Offset = "0x100")]
    [Comment("")]
    public bool SHALL_CHANGE_COVER_IF_CAN_SHOOT;

    [Token(Token = "0x4002589")]
    [FieldOffset(Offset = "0x104")]
    [Comment("дистанция до ближайшего друга что бы укрытие считалось не оч хорошим.")]
    public float CHECK_CLOSEST_FRIEND_DIST;

    [Token(Token = "0x400258A")]
    [FieldOffset(Offset = "0x108")]
    [Comment("дистанция до врага когда нельзя вертеться если лежишь в холд позишен")]
    public float CAN_LAY_TO_COVER_DIST_LOOK_TO_ENEMY;

    [Token(Token = "0x400258B")]
    [FieldOffset(Offset = "0x10C")]
    [Comment("Может ли ложиться в укрытия если оно лежачего типа")]
    public bool CAN_LAY_TO_COVER;

    [Token(Token = "0x400258C")]
    [FieldOffset(Offset = "0x110")]
    [Comment("Порог времени с того момента как цель была видима последний раз, для оценки продолжать убегать от арты или вести бой")]
    public float MAX_ENEMY_SEEN_TIMEOUT_UNDER_ARTILLERY;

    [Token(Token = "0x60030B3")]
    [Address(RVA = "0x1BBF7D0", Offset = "0x1BBE1D0", VA = "0x181BBF7D0")]
    public BotGlobalsCoverSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B3 token=0x60030B3 RVA=0x1BBF7D0");
    }

    [Token(Token = "0x60030B4")]
    [Address(RVA = "0x1BBF9C0", Offset = "0x1BBE3C0", VA = "0x181BBF9C0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B4 token=0x60030B4 RVA=0x1BBF9C0");
    }
}
