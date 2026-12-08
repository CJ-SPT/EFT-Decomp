// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200066A")]
public class BotGlobasHearingSettings
{
    [Token(Token = "0x40025D1")]
    [FieldOffset(Offset = "0x10")]
    [Comment("Если вытрелить рядом с ботом когда он ничем не обеспокоен с дистанции меньше Х то он начнет паниковать")]
    public float BOT_CLOSE_PANIC_DIST;

    [Token(Token = "0x40025D2")]
    [FieldOffset(Offset = "0x14")]
    [Comment("Шанс услышать простой звук")]
    public float CHANCE_TO_HEAR_SIMPLE_SOUND_0_1;

    [Token(Token = "0x40025D3")]
    [FieldOffset(Offset = "0x18")]
    [Comment("Коэфицент точности восприятия звука от не опасных звуков - больше - точнее")]
    public float DISPERSION_COEF;

    [Token(Token = "0x40025D4")]
    [FieldOffset(Offset = "0x1C")]
    [Comment("Коэфицент точности восприятия звука от опасных звуков - больше - точнее")]
    public float DISPERSION_COEF_GUN;

    [Token(Token = "0x40025D5")]
    [FieldOffset(Offset = "0x20")]
    [Comment("Множитель дистанции, на которой слышен выстрел. 1 — без изменений. На шаги не влияет.")]
    public float GUNSHOT_HEARING_COEF;

    [Token(Token = "0x40025D6")]
    [FieldOffset(Offset = "0x24")]
    [Comment("Ближе этой дистанции простой звук слышен всегда")]
    public float CLOSE_DIST;

    [Token(Token = "0x40025D7")]
    [FieldOffset(Offset = "0x28")]
    [Comment("Дальше эой дистанции простой звук не слышен всегда")]
    public float FAR_DIST;

    [Token(Token = "0x40025D8")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("Угл При котором выстрел считается произведенным в бота")]
    public float SOUND_DIR_DEEFREE;

    [Token(Token = "0x40025D9")]
    [FieldOffset(Offset = "0x30")]
    [Comment("")]
    public float DIST_PLACE_TO_FIND_POINT;

    [Token(Token = "0x40025DA")]
    [FieldOffset(Offset = "0x34")]
    [Comment("")]
    public float DEAD_BODY_SOUND_RAD;

    [Token(Token = "0x40025DB")]
    [FieldOffset(Offset = "0x38")]
    [Comment("Когда юот смотрит на слух. Он убдет оборачиватся только на \"опасные\" точки.")]
    public bool LOOK_ONLY_DANGER;

    [Token(Token = "0x40025DC")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("")]
    public float RESET_TIMER_DIST;

    [Token(Token = "0x40025DD")]
    [FieldOffset(Offset = "0x40")]
    [Comment("Задержка для слуха когда бот в мирном режиме.")]
    public float HEAR_DELAY_WHEN_PEACE;

    [Token(Token = "0x40025DE")]
    [FieldOffset(Offset = "0x44")]
    [Comment("Задержка для слуха когда бот в режиме подозрения.")]
    public float HEAR_DELAY_WHEN_HAVE_SMT;

    [Token(Token = "0x40025DF")]
    [FieldOffset(Offset = "0x48")]
    [Comment("Через сколько секунд после пропадния врага из вида бот входит в режим карауливания")]
    public float LOOK_ONLY_DANGER_DELTA;

    [Token(Token = "0x40025E0")]
    [FieldOffset(Offset = "0x4C")]
    [Comment("Если бот почуствовал выстрел с дистанции боле Х то бот скажет \"снайпер\"")]
    public float ENEMY_SNIPER_SHOOT_DIST;

    [Token(Token = "0x60030B7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B7 token=0x60030B7 RVA=0x6C2000");
    }

    [Token(Token = "0x60030B8")]
    [Address(RVA = "0x1BBFC80", Offset = "0x1BBE680", VA = "0x181BBFC80")]
    public BotGlobasHearingSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030B8 token=0x60030B8 RVA=0x1BBFC80");
    }
}
