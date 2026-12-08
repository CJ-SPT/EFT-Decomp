// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000661")]
public class BotUnderbarrelLauncherAimingSettings
{
    [Token(Token = "0x40023F7")]
    [FieldOffset(Offset = "0x10")]
    public float AIMING_ON_WAY;

    [Token(Token = "0x40023F8")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Шанс что бот будет включать фонарик когда целится")]
    public float ANYTIME_LIGHT_WHEN_AIM_100;

    [Token(Token = "0x40023F9")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Базовое кл-во попадаий мимо МИН")]
    public int BAD_SHOOTS_MIN;

    [Token(Token = "0x40023FA")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Базовое кл-во попадаий мимо МАКС")]
    public int BAD_SHOOTS_MAX;

    [Token(Token = "0x40023FB")]
    [FieldOffset(Offset = "0x20")]
    public float START_TIME_COEF;

    [Token(Token = "0x40023FC")]
    [FieldOffset(Offset = "0x24")]
    [Comment("это вероятность того что бот скосит стрельбу при попадании по нему. Альтернатива - ухудшить время прицеливания.")]
    public float DAMAGE_TO_DISCARD_AIM_0_100;

    [Token(Token = "0x40023FD")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Минимальное ухудшение времени прицеливания")]
    public float MIN_TIME_DISCARD_AIM_SEC;

    [Token(Token = "0x40023FE")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Макс ухудшение времени прицеливания")]
    public float MAX_TIME_DISCARD_AIM_SEC;

    [Token(Token = "0x40023FF")]
    [FieldOffset(Offset = "0x30")]
    [Comment("Время для Максимальное улучшение стрельбы в зависимости от того как долго бот целиться")]
    public float MAX_AIM_PRECICING;

    [Token(Token = "0x4002400")]
    [FieldOffset(Offset = "0x34")]
    [Comment("насколько лучше может стать стрельба от пристрелки - 0.15 == 85%.  0.5 == 50%  . 1 == 0%")]
    public float MAX_AIMING_UPGRADE_BY_TIME;

    [Token(Token = "0x4002401")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Бот считается что двигается если он прошел за кадр больше чем Х")]
    public float BOT_MOVE_IF_DELTA;

    [Token(Token = "0x4002402")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("Время паники при обычное")]
    public float PANIC_TIME;

    [Token(Token = "0x4002403")]
    [FieldOffset(Offset = "0x40")]
    [Comment("После скольки попыток доприцелится бот все равно переприцелится даже если было цель очень близко  min max")]
    public int RECALC_MUST_TIME_MIN;

    [Token(Token = "0x4002404")]
    [FieldOffset(Offset = "0x44")]
    [Comment("После скольки попыток доприцелится бот все равно переприцелится даже если было цель очень близко  min max")]
    public int RECALC_MUST_TIME_MAX;

    [Token(Token = "0x4002405")]
    [FieldOffset(Offset = "0x48")]
    [Comment("дистанции при сдвижение на который прицеливание не прерветься по Y")]
    public float RECLC_Y_DIST;

    [Token(Token = "0x4002406")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("    float BASE_ANF_COEF = 7;")]
    public float RECALC_SQR_DIST;

    [Token(Token = "0x4002407")]
    [FieldOffset(Offset = "0x50")]
    [Comment("Настолько дольше будет прицеливание если бот стреляет сходу")]
    public float TIME_COEF_IF_MOVE;

    [Token(Token = "0x4002408")]
    [FieldOffset(Offset = "0x54")]
    [Comment("Время прицеливания умножается на этот коэфициент если чар паникует")]
    public float PANIC_COEF;

    [Token(Token = "0x4002409")]
    [FieldOffset(Offset = "0x58")]
    [Comment("усиленное прицеливание когда выглядываешь за укрытия")]
    public float COEF_FROM_COVER;

    [Token(Token = "0x400240A")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("Базовое время прицеливания. Прибавляетя к результату полученному по формуле")]
    public float BOTTOM_COEF;

    [Token(Token = "0x400240B")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Максимальное время прицеливания")]
    public float MAX_AIM_TIME;

    [Token(Token = "0x400240C")]
    [FieldOffset(Offset = "0x64")]
    [Comment(
        "Модификатор зависимости прицеливанипя от дистанции не линейног (за линейность отвечает др. параметр).   //рекумендуемые знаечни 0.2..1.3.     //Меньше 1 - значит чем дальше тем будет точнее чем лнейная зависимость. Больше - косее."
    )]
    public float SCATTERING_DIST_MODIF;

    [Token(Token = "0x400240D")]
    [FieldOffset(Offset = "0x68")]
    [Comment(
        " Модификатор зависимости прицеливанипя от дистанции не линейног (за линейность отвечает др. параметр).   //рекумендуемые знаечни 0.2..1.3.     //Меньше 1 - значит чем дальше тем будет точнее чем лнейная зависимость. Больше - косее."
    )]
    public float SCATTERING_DIST_MODIF_CLOSE;

    [Token(Token = "0x400240E")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Если враг ближе чем Х то разлета не будет.")]
    public float DIST_TO_SHOOT_NO_OFFSET;

    [Token(Token = "0x400240F")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Коэфициент увеличения разлета при панике")]
    public float PANIC_ACCURATY_COEF;

    [Token(Token = "0x4002410")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Коэфициент улучшенного прицеливания")]
    public float HARD_AIM;

    [Token(Token = "0x4002411")]
    [FieldOffset(Offset = "0x78")]
    [Comment("Настолько больше будет разлет если бот стреляет сходу")]
    public float COEF_IF_MOVE;

    [Token(Token = "0x4002412")]
    [FieldOffset(Offset = "0x7C")]
    [Comment("Уровень сжатия прицельной сферы сверху")]
    public float Y_TOP_OFFSET_COEF;

    [Token(Token = "0x4002413")]
    [FieldOffset(Offset = "0x80")]
    [Comment("Уровень сжатия прицельной сферы снизу")]
    public float Y_BOTTOM_OFFSET_COEF;

    [Token(Token = "0x4002414")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Насколько выше выстрелит бот если захочет стрелять мимо")]
    public float NEXT_SHOT_MISS_Y_OFFSET;

    [Token(Token = "0x4002415")]
    [FieldOffset(Offset = "0x88")]
    [Comment("если мы стреляем мимо, то бот настолько отводит свой прицел от цели в метрах")]
    public float BAD_SHOOTS_OFFSET;

    [Token(Token = "0x4002416")]
    [FieldOffset(Offset = "0x8C")]
    [Comment("Базовый коэфициент из формулы == N        N*ln(x/5+1.2)")]
    public float BAD_SHOOTS_MAIN_COEF;

    [Token(Token = "0x4002417")]
    [FieldOffset(Offset = "0x90")]
    public float OFFSET_RECAL_ANYWAY_TIME;

    [Token(Token = "0x60030A5")]
    [Address(RVA = "0x1BBECE0", Offset = "0x1BBD6E0", VA = "0x181BBECE0")]
    public BotUnderbarrelLauncherAimingSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030A5 token=0x60030A5 RVA=0x1BBECE0");
    }
}
