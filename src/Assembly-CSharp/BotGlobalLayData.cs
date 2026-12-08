// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000662")]
public class BotGlobalLayData
{
    [Token(Token = "0x4002418")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Главный ограничитель на тайминги попытки проверки лечь")]
    public float DELTA_LAY_CHECK;

    [Token(Token = "0x4002419")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Бот может встать только через Х после того как лег")]
    public float DELTA_GETUP;

    [Token(Token = "0x400241A")]
    [FieldOffset(Offset = "0x18")]
    [Comment("После того как встал опять лечь можно только через Х")]
    public float DELTA_AFTER_GETUP;

    [Token(Token = "0x400241B")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("если бот пролежит Х сек то все точки страха обнулятся")]
    public float CLEAR_POINTS_OF_SCARE_SEC;

    [Token(Token = "0x400241C")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Если бот лежит больше Х то он встанет")]
    public float MAX_LAY_TIME;

    [Token(Token = "0x400241D")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Дельта проверки во время атаки: стоит ли ложится")]
    public float DELTA_WANT_LAY_CHECL_SEC;

    [Token(Token = "0x400241E")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Шанс лечь если все уловия выполнены")]
    public float ATTACK_LAY_CHANCE;

    [Token(Token = "0x400241F")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("если до укрытия больше Х. одно из необходимых условий что бы лечь")]
    public float DIST_TO_COVER_TO_LAY;

    [Token(Token = "0x4002420")]
    [FieldOffset(Offset = "0x30")]
    [Comment("если между землей и травой меньше Х то можно лечь")]
    public float DIST_TO_COVER_TO_LAY_SQRT;

    [Token(Token = "0x4002421")]
    [FieldOffset(Offset = "0x34")]
    [Comment("если между землей и травой меньше Х то можно лечь")]
    public float DIST_GRASS_TERRAIN_SQRT;

    [Token(Token = "0x4002422")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Если враг подошел ближе чем Х то обнуляем все точки страха")]
    public float DIST_ENEMY_NULL_DANGER_LAY;

    [Token(Token = "0x4002423")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("")]
    public float DIST_ENEMY_NULL_DANGER_LAY_SQRT;

    [Token(Token = "0x4002424")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Если враг ближе чем Х то пора вставать")]
    public float DIST_ENEMY_GETUP_LAY;

    [Token(Token = "0x4002425")]
    [FieldOffset(Offset = "0x44")]
    [Comment("")]
    public float DIST_ENEMY_GETUP_LAY_SQRT;

    [Token(Token = "0x4002426")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Если враг ближе чем Х то запрещает ложится если есть видимый врга ближе чем Х")]
    public float DIST_ENEMY_CAN_LAY;

    [Token(Token = "0x4002427")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("")]
    public float DIST_ENEMY_CAN_LAY_SQRT;

    [Token(Token = "0x4002428")]
    [FieldOffset(Offset = "0x50")]
    [Comment("На Х умножается коэфициент разлета при прицеливание когда бот лежит.")]
    public float LAY_AIM;

    [Token(Token = "0x4002429")]
    [FieldOffset(Offset = "0x54")]
    [Comment("")]
    public float MIN_CAN_LAY_DIST_SQRT;

    [Token(Token = "0x400242A")]
    [FieldOffset(Offset = "0x58")]
    [Comment("Если точка напугания была дальше чем Х то бот может попытаться лечь")]
    public float MIN_CAN_LAY_DIST;

    [Token(Token = "0x400242B")]
    [FieldOffset(Offset = "0x5C")]
    [Comment("")]
    public float MAX_CAN_LAY_DIST_SQRT;

    [Token(Token = "0x400242C")]
    [FieldOffset(Offset = "0x60")]
    [Comment("Если точка напугания была ближе чем Х то бот может попытаться лечь")]
    public float MAX_CAN_LAY_DIST;

    [Token(Token = "0x400242D")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Шанс лечь вместо того что бы убежать (0..100)")]
    public float LAY_CHANCE_DANGER;

    [Token(Token = "0x400242E")]
    [FieldOffset(Offset = "0x68")]
    [Comment("")]
    public int DAMAGE_TIME_TO_GETUP;

    [Token(Token = "0x400242F")]
    [FieldOffset(Offset = "0x6C")]
    [Comment("Будет ли бот вставать когда ему мешает повернуться рельеф")]
    public bool SHALL_GETUP_ON_ROTATE;

    [Token(Token = "0x4002430")]
    [FieldOffset(Offset = "0x6D")]
    [Comment("Может ли бот ложится без проверки")]
    public bool SHALL_LAY_WITHOUT_CHECK;

    [Token(Token = "0x4002431")]
    [FieldOffset(Offset = "0x6E")]
    [Comment("Запрещено ли ложится без наличия врага")]
    public bool IF_NO_ENEMY;

    [Token(Token = "0x4002432")]
    [FieldOffset(Offset = "0x70")]
    [Comment("Вероятность того, что бот решит лечь, если находится в зоне поражения артиллерии")]
    public int SHALL_LAY_PROBABILTY_WHEN_ARTILLERY;

    [Token(Token = "0x4002433")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Можно ли ложиться в ноде ShootFromPlace")]
    public bool CAN_LAY_AT_SHOOTFROMPLACE;

    [Token(Token = "0x17000833")]
    public float DIST_LAY_CHECK
    {
        [Token(Token = "0x60030A6")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030A6 token=0x60030A6 RVA=0x6C37D0"); }
    }

    [Token(Token = "0x60030A7")]
    [Address(RVA = "0x1BBEDD0", Offset = "0x1BBD7D0", VA = "0x181BBEDD0")]
    public BotGlobalLayData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030A7 token=0x60030A7 RVA=0x1BBEDD0");
    }

    [Token(Token = "0x60030A8")]
    [Address(RVA = "0x1BBEE80", Offset = "0x1BBD880", VA = "0x181BBEE80")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030A8 token=0x60030A8 RVA=0x1BBEE80");
    }
}
