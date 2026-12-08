// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000666")]
public class BotGlobalsGrenadeSettings
{
    [Token(Token = "0x4002502")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Частота попыток проверить можно ли бросить гранату из за укрытия")]
    public float DELTA_NEXT_ATTEMPT_FROM_COVER;

    [Token(Token = "0x4002503")]
    [FieldOffset(Offset = "0x14")]
    [Comment("")]
    public float DELTA_NEXT_ATTEMPT;

    [Token(Token = "0x4002504")]
    [FieldOffset(Offset = "0x18")]
    [Comment("дистанция проверки нет ли рядом с точкой броска друзей или автора броска")]
    public float MIN_DIST_NOT_TO_THROW;

    [Token(Token = "0x4002505")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Время когда считается что недавно бот бросал гранату (Нужно что бы знать что пора возвращатся в укрытие)")]
    public float NEAR_DELTA_THROW_TIME_SEC;

    [Token(Token = "0x4002506")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Мин дистанция броска гранаты")]
    public float MIN_THROW_GRENADE_DIST;

    [Token(Token = "0x4002507")]
    [FieldOffset(Offset = "0x24")]
    [Comment("    public float MAX_THROW_GRENADE_DIST_SQRT;")]
    public float MIN_THROW_GRENADE_DIST_SQRT;

    [Token(Token = "0x4002508")]
    [FieldOffset(Offset = "0x28")]
    [Comment("")]
    public float MIN_DIST_NOT_TO_THROW_SQR;

    [Token(Token = "0x4002509")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Дистанция если бот биже нее к предполагаемому месту  попадания гранаты то он запишет точку в опастность")]
    public float RUN_AWAY;

    [Token(Token = "0x400250A")]
    [FieldOffset(Offset = "0x30")]
    [Comment("")]
    public float RUN_AWAY_SQR;

    [Token(Token = "0x400250B")]
    [FieldOffset(Offset = "0x34")]
    [Comment("Дистанция если бот биже нее к предполагаемому месту  попадания гранаты то он запишет точку в опастность")]
    public float ADD_GRENADE_AS_DANGER;

    [Token(Token = "0x400250C")]
    [FieldOffset(Offset = "0x38")]
    [Comment("")]
    public float ADD_GRENADE_AS_DANGER_SQR;

    [Token(Token = "0x400250D")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Шанс увидеть летящую в бота гранату")]
    public float CHANCE_TO_NOTIFY_ENEMY_GR_100;

    [Token(Token = "0x400250E")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Уровень разлета броска гранаты (Меньше == точнее)")]
    public float GrenadePerMeter;

    [Token(Token = "0x400250F")]
    [FieldOffset(Offset = "0x44")]
    [Comment("")]
    public float REQUEST_DIST_MUST_THROW_SQRT;

    [Token(Token = "0x4002510")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Если дистанция меньше чем Х метров до точки броска и враг виден то реквест не прервется.")]
    public float REQUEST_DIST_MUST_THROW;

    [Token(Token = "0x4002511")]
    [FieldOffset(Offset = "0x4C")]
    [Comment(
        "2 - Убегает от точного места гранаты   .  3 - убегает от предположительного места гранаты. остальное - убегает от средней точки."
    )]
    public int BEWARE_TYPE;

    [Token(Token = "0x4002512")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Вероятность желания пострелять в дым.")]
    public float SHOOT_TO_SMOKE_CHANCE_100;

    [Token(Token = "0x4002513")]
    [FieldOffset(Offset = "0x54")]
    [Comment("Шанс что будет будет убегать будучи зафлешенным, а не стрелять по точке если может.")]
    public float CHANCE_RUN_FLASHED_100;

    [Token(Token = "0x4002514")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Если точка последней опастности ближе чем Х и бот в блайнде то он может по ней посрелять")]
    public float MAX_FLASHED_DIST_TO_SHOOT;

    [Token(Token = "0x4002515")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("")]
    public float MAX_FLASHED_DIST_TO_SHOOT_SQRT;

    [Token(Token = "0x4002516")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Коэфицие на которое умножается время которое бот получит после расчетов слеповой грены")]
    public float FLASH_GRENADE_TIME_COEF;

    [Token(Token = "0x4002517")]
    [FieldOffset(Offset = "0x64")]
    [Comment("дымовой гранаты. Насколько бльше считается радиус для точек которые бот не будет занимать пока идет дым чем коллайдер дыма")]
    public float SIZE_SPOTTED_COEF;

    [Token(Token = "0x4002518")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Коэфициент бота для привлечение внимания гранатой дымовой")]
    public float BE_ATTENTION_COEF;

    [Token(Token = "0x4002519")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Сколько секунд бот будет стрелять будучи зафлешеным")]
    public float TIME_SHOOT_TO_FLASH;

    [Token(Token = "0x400251A")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Как близко к источнику дыма должна быть подозрительность что бы туда начать стрелять.")]
    public float CLOSE_TO_SMOKE_TO_SHOOT;

    [Token(Token = "0x400251B")]
    [FieldOffset(Offset = "0x74")]
    [Comment("")]
    public float CLOSE_TO_SMOKE_TO_SHOOT_SQRT;

    [Token(Token = "0x400251C")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Как давно в смоках должен был быть шум что бы туда пострелять")]
    public float CLOSE_TO_SMOKE_TIME_DELTA;

    [Token(Token = "0x400251D")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Частота проверки смоков.")]
    public float SMOKE_CHECK_DELTA;

    [Token(Token = "0x400251E")]
    [FieldOffset(Offset = "0x80")]
    [Comment(
        "Через стлько сек после броска точка опастности станет активной (бот будет на нее реагировать => убегать если надо) (раньше было в глобалсах)"
    )]
    public float DELTA_GRENADE_START_TIME;

    [Token(Token = "0x400251F")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Бот перейдет в состояние Ambush если в его зоне кинули смока")]
    public float AMBUSH_IF_SMOKE_IN_ZONE_100;

    [Token(Token = "0x4002520")]
    [FieldOffset(Offset = "0x88")]
    [Comment("Через сколько секунд бот переейдет в свое прежнее состояние после смоков.")]
    public float AMBUSH_IF_SMOKE_RETURN_TO_ATTACK_SEC;

    [Token(Token = "0x4002521")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Бот НЕ будет убегать от гранат кинутых другими ботами")]
    public bool NO_RUN_FROM_AI_GRENADES;

    [Token(Token = "0x4002522")]
    [FieldOffset(Offset = "0x90")]
    [Comment("")]
    public float MAX_THROW_POWER;

    [Token(Token = "0x4002523")]
    [FieldOffset(Offset = "0x94")]
    [Comment("точность броска гранаты . меньше-точнее")]
    public float GrenadePrecision;

    [Token(Token = "0x4002524")]
    [FieldOffset(Offset = "0x98")]
    [Comment("точность броска гранаты в порталы . меньше-точнее")]
    public float GRENADE_PRECISION_PORTALS;

    [Token(Token = "0x4002525")]
    [FieldOffset(Offset = "0x9C")]
    [Comment("Остановится ли бот для броска гранаты. Если остановится бросит точнее, если нет - может кинуть не совсем туда куда хочет.")]
    public bool STOP_WHEN_THROW_GRENADE;

    [Token(Token = "0x4002526")]
    [FieldOffset(Offset = "0xA0")]
    [Comment("Сколько секунд ождать посл броска своей световой гранаты что бы отвернуться")]
    public float WAIT_TIME_TURN_AWAY;

    [Token(Token = "0x4002527")]
    [FieldOffset(Offset = "0xA4")]
    [Comment("На сколько оказывает подавление дымовая граната")]
    public float SMOKE_SUPPRESS_DELTA;

    [Token(Token = "0x4002528")]
    [FieldOffset(Offset = "0xA8")]
    [Comment("На сколько оказывает подавление дамажащая граната")]
    public float DAMAGE_GRENADE_SUPPRESS_DELTA;

    [Token(Token = "0x4002529")]
    [FieldOffset(Offset = "0xAC")]
    [Comment("На сколько оказывает подавление светошумовая граната")]
    public float STUN_SUPPRESS_DELTA;

    [Token(Token = "0x400252A")]
    [FieldOffset(Offset = "0xB0")]
    [Comment("Если включено то граната будет вылетать не из руки а оттуда откуда бот предпосчитал что её надо броситть")]
    public bool CHEAT_START_GRENADE_PLACE;

    [Token(Token = "0x400252B")]
    [FieldOffset(Offset = "0xB1")]
    [Comment("Может ли бот кидать гранаты при прямом контакте с врагом")]
    public bool CAN_THROW_STRAIGHT_CONTACT;

    [Token(Token = "0x400252C")]
    [FieldOffset(Offset = "0xB4")]
    [Comment("Делей для прямого броска гранаты после первого контакта")]
    public float STRAIGHT_CONTACT_DELTA_SEC;

    [Token(Token = "0x400252D")]
    [FieldOffset(Offset = "0xB8")]
    [Comment(
        "Базовый угл для расчета броска гранаты   ,1 - 45 градусов ,  2 - 25 градусов ,   3 - 65 градусов  , 4 - 15 градусов, 5 - 35, 6 - 55"
    )]
    public int ANG_TYPE;

    [Token(Token = "0x400252E")]
    [FieldOffset(Offset = "0xBC")]
    [Comment("Если цель находится на проценте пути дальше чем Х то бросок будет")]
    public float MIN_THROW_DIST_PERCENT_0_1;

    [Token(Token = "0x400252F")]
    [FieldOffset(Offset = "0xC0")]
    [Comment("Насколько умножится длительность ослепления если бот был в найтвижене")]
    public float FLASH_MODIF_IS_NIGHTVISION;

    [Token(Token = "0x4002530")]
    [FieldOffset(Offset = "0xC4")]
    [Comment("Через сколько сек после первого контакта можно кидать гранату?")]
    public float FIRST_TIME_SEEN_DELTA_CAN_THROW;

    [Token(Token = "0x4002531")]
    [FieldOffset(Offset = "0xC8")]
    [Comment("Должен ли бот вставать когда кидает грену")]
    public bool SHALL_GETUP;

    [Token(Token = "0x4002532")]
    [FieldOffset(Offset = "0xC9")]
    [Comment("Может ли бот кидать грену лежа")]
    public bool CAN_LAY;

    [Token(Token = "0x4002533")]
    [FieldOffset(Offset = "0xCA")]
    [Comment("бот не будет убегать от дымовой гранаты")]
    public bool IGNORE_SMOKE_GRENADE;

    [Token(Token = "0x4002534")]
    [FieldOffset(Offset = "0xCB")]
    [Comment("Может ли кидать бот гранату из ShootFromPlace")]
    public bool CAN_THROW_FROM_ANY_PLACE;

    [Token(Token = "0x4002535")]
    [FieldOffset(Offset = "0xCC")]
    [Comment("Может ли кидать бот в звуковой портал (окно дверь дыра в стене и т.п.)")]
    public bool THROW_GRENADE_TO_PORTALS;

    [Token(Token = "0x4002536")]
    [FieldOffset(Offset = "0xCD")]
    [Comment("Может ли ли бот использовать обычные броски гранат на подавление")]
    public bool THROW_GRENADE_SUPPRESS;

    [Token(Token = "0x4002537")]
    [FieldOffset(Offset = "0xCE")]
    [Comment("Использует ли бот быстрый бросок грены")]
    public bool DO_QUICK_THROW;

    [Token(Token = "0x4002538")]
    [FieldOffset(Offset = "0xCF")]
    [Comment("Убегают ли боты от газовой гранаты")]
    public bool NO_RUN_FROM_GAS_GRENADES;

    [Token(Token = "0x60030AF")]
    [Address(RVA = "0x1BBF570", Offset = "0x1BBDF70", VA = "0x181BBF570")]
    public BotGlobalsGrenadeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030AF token=0x60030AF RVA=0x1BBF570");
    }

    [Token(Token = "0x60030B0")]
    [Address(RVA = "0x1BBF6F0", Offset = "0x1BBE0F0", VA = "0x181BBF6F0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B0 token=0x60030B0 RVA=0x1BBF6F0");
    }
}
