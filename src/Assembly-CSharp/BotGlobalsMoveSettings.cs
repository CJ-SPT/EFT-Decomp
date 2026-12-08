// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000665")]
public class BotGlobalsMoveSettings
{
    [Token(Token = "0x40024D9")]
    [FieldOffset(Offset = "0x10")]
    [Comment("degree per second")]
    public float BASE_ROTATE_SPEED;

    [Token(Token = "0x40024DA")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Дистанция меньше которой бот считает что он пришел в точку назначения")]
    public float REACH_DIST;

    [Token(Token = "0x40024DB")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Дистанция меньше которой бот считает что он пришел в точку назначения при беге")]
    public float REACH_DIST_RUN;

    [Token(Token = "0x40024DC")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Дистанция на которой бот начинает замедлятся когда приближается к точке конц маршрута")]
    public float START_SLOW_DIST;

    [Token(Token = "0x40024DD")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Если не было указано чо надозамедлятся в конце то коэфиц замедления такой")]
    public float BASESTART_SLOW_DIST;

    [Token(Token = "0x40024DE")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Коэфициент замедления")]
    public float SLOW_COEF;

    [Token(Token = "0x40024DF")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Никогда не останавливаться при патруле One by one")]
    public bool ONE_BY_ONE_NEVER_STOP;

    [Token(Token = "0x40024E0")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Дистанция на которой")]
    public float DIST_TO_CAN_CHANGE_WAY;

    [Token(Token = "0x40024E1")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Дистанция с которой начинаются попытки увидеть точку опастности")]
    public float DIST_TO_START_RAYCAST;

    [Token(Token = "0x40024E2")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Базовый радиус круга поиска точек укрытия для продвижения к точке апостности")]
    public float BASE_START_SERACH;

    [Token(Token = "0x40024E3")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Частота перерасчета пути то точки назначения")]
    public float UPDATE_TIME_RECAL_WAY;

    [Token(Token = "0x40024E4")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Дистанция до точки что бы начать бежать к ней")]
    public float FAR_DIST;

    [Token(Token = "0x40024E5")]
    [FieldOffset(Offset = "0x40")]
    [Comment("    public float NEAR_DIST_SQR;")]
    public float FAR_DIST_SQR;

    [Token(Token = "0x40024E6")]
    [FieldOffset(Offset = "0x44")]
    [Comment("")]
    public float DIST_TO_CAN_CHANGE_WAY_SQR;

    [Token(Token = "0x40024E7")]
    [FieldOffset(Offset = "0x48")]
    [Comment("")]
    public float DIST_TO_START_RAYCAST_SQR;

    [Token(Token = "0x40024E8")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("")]
    public float BASE_SQRT_START_SERACH;

    [Token(Token = "0x40024E9")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Если точка до который идет меьше чем Х по У то она срежется до 0")]
    public float Y_APPROXIMATION;

    [Token(Token = "0x40024EA")]
    [FieldOffset(Offset = "0x54")]
    [Comment("по бот идет и если время видения последнего места врага то меньше Х то он будет смотреть туда")]
    public float DELTA_LAST_SEEN_ENEMY;

    [Token(Token = "0x40024EB")]
    [FieldOffset(Offset = "0x58")]
    [Comment("если новое укрыти которое нашел бот ближе чем Х то бт ужэе счиатет что он в укрытии")]
    public float REACH_DIST_COVER;

    [Token(Token = "0x40024EC")]
    [FieldOffset(Offset = "0x5C")]
    [Comment(" Если бот бежит к точке то если до дистанции было меньше чем Х то бот перейдет на шаг")]
    public float RUN_TO_COVER_MIN;

    [Token(Token = "0x40024ED")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Вероятность того что бот будет бегать когда у него закончатся патроны и он вне укрытия")]
    public float CHANCE_TO_RUN_IF_NO_AMMO_0_100;

    [Token(Token = "0x40024EE")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Если я не вижу врага то я буду убегать если у меня состояние Ambush")]
    public bool RUN_IF_CANT_SHOOT;

    [Token(Token = "0x40024EF")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Бежать можно если враг дальше чем Х метров")]
    public float RUN_IF_GAOL_FAR_THEN;

    [Token(Token = "0x40024F0")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Через сколько секунд после начала движения со стрельбой будет совершена проверка на возможность убежать")]
    public float SEC_TO_CHANGE_TO_RUN;

    [Token(Token = "0x40024F1")]
    [FieldOffset(Offset = "0x70")]
    [Comment("")]
    public bool ETERNITY_STAMINA;

    [Token(Token = "0x40024F2")]
    [FieldOffset(Offset = "0x71")]
    public bool STOP_SPRINT_AT_TREE;

    [Token(Token = "0x40024F3")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Сколько ждать анимации двери")]
    public float WAIT_DOOR_OPEN_SEC;

    [Token(Token = "0x40024F4")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Шанс на открывание двери с ноги    ")]
    public float BREACH_CHANCE_100;

    [Token(Token = "0x40024F5")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Скорость первого поворота при менее 90 градусов")]
    public float FIRST_TURN_SPEED;

    [Token(Token = "0x40024F6")]
    [FieldOffset(Offset = "0x80")]
    [Comment("Скорость первого поворота при более 90 градусов")]
    public float FIRST_TURN_BIG_SPEED;

    [Token(Token = "0x40024F7")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Скорость поворота при спринте")]
    public float TURN_SPEED_ON_SPRINT;

    [Token(Token = "0x40024F8")]
    [FieldOffset(Offset = "0x88")]
    [Comment("Отключает переделку пути в зиг-заг")]
    public bool NO_ZIG_ZAG;

    [Token(Token = "0x40024F9")]
    [FieldOffset(Offset = "0x89")]
    [Comment("может ли спринтовать когда идет в ноде GoToSomepoint")]
    public bool CAN_SPRINT_GO_TO_SOME_POINT;

    [Token(Token = "0x40024FA")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("до какой дистанции может спринтовать")]
    public float DIST_SPRINT_GO_TO_SOME_POINT;

    [Token(Token = "0x40024FB")]
    [FieldOffset(Offset = "0x90")]
    [Comment("Мили атака в зиг заге")]
    public bool MELEE_ATTACK_ZIG_ZAG;

    [Token(Token = "0x40024FC")]
    [FieldOffset(Offset = "0x91")]
    [Comment("Мили атака будт реже пересчитывать путь")]
    public bool MELEE_ATTACK_OPTIMIZE;

    [Token(Token = "0x40024FD")]
    [FieldOffset(Offset = "0x92")]
    [Comment("Отключить локальное расталкивание ботов")]
    public bool DISABLE_LOCAL_AVOIDANCE;

    [Token(Token = "0x40024FE")]
    [FieldOffset(Offset = "0x94")]
    [Comment("Максимальное смещение totalOffset для системы расталкивания ботов")]
    public float LOCAL_AVOIDANCE_LIMIT;

    [Token(Token = "0x40024FF")]
    [FieldOffset(Offset = "0x98")]
    [Comment("Расстояние, с которого боты переходят на спринт при типе патруля OneByOne")]
    public float ONE_BY_ONE_SPRINT_BEGIN_DIST;

    [Token(Token = "0x4002500")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Расстояние, с которого боты выходят из спринта при типе патруля OneByOne")]
    public float ONE_BY_ONE_SPRINT_FINISH_DIST;

    [Token(Token = "0x4002501")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Принудительно устанавливать SetTargetMoveSpeed(1f) в one by one атруле")]
    public bool ONE_BY_ONE_FORCE_MOVE_SPEED;

    [Token(Token = "0x60030AD")]
    [Address(RVA = "0x1BBF430", Offset = "0x1BBDE30", VA = "0x181BBF430")]
    public BotGlobalsMoveSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AD token=0x60030AD RVA=0x1BBF430");
    }

    [Token(Token = "0x60030AE")]
    [Address(RVA = "0x1BBF530", Offset = "0x1BBDF30", VA = "0x181BBF530")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AE token=0x60030AE RVA=0x1BBF530");
    }
}
