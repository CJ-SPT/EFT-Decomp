// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200066C")]
public class BotGlobalsScatteringSettings
{
    [Token(Token = "0x4002679")]
    [FieldOffset(Offset = "0x10")]
    [Comment(" [метры на расстояние]\tМинимальный угол разброса")]
    public float MinScatter;

    [Token(Token = "0x400267A")]
    [FieldOffset(Offset = "0x14")]
    [Comment(" [метры на расстояние]\tРабочий угол разброса")]
    public float WorkingScatter;

    [Token(Token = "0x400267B")]
    [FieldOffset(Offset = "0x18")]
    [Comment("[метры на расстояние]\tМаксимальный угол разброса")]
    public float MaxScatter;

    [Token(Token = "0x400267C")]
    [FieldOffset(Offset = "0x1C")]
    [Comment(" [метры на расстояние]/сек\tСкорость схождения угла разброса")]
    public float SpeedUp;

    [Token(Token = "0x400267D")]
    [FieldOffset(Offset = "0x20")]
    [Comment("  Float\tКоэффициент на который умножается скорость схождения угла разброса при прицеливании. Больше лучше")]
    public float SpeedUpAim;

    [Token(Token = "0x400267E")]
    [FieldOffset(Offset = "0x24")]
    [Comment("   Попугаи/сек\tСкорость расхождения угла разброса. Больше лучше")]
    public float SpeedDown;

    [Token(Token = "0x400267F")]
    [FieldOffset(Offset = "0x28")]
    [Comment("   Попугаи/сек\tСкорость бота после которой начинается замедление схождения угла разброса")]
    public float ToSlowBotSpeed;

    [Token(Token = "0x4002680")]
    [FieldOffset(Offset = "0x2C")]
    [Comment("   Попугаи/сек\tСкорость бота после которой начинается останавливается схождение угла разброса")]
    public float ToLowBotSpeed;

    [Token(Token = "0x4002681")]
    [FieldOffset(Offset = "0x30")]
    [Comment(" Попугаи/сек Скорость бота после которой начинается расхождение угла разброса")]
    public float ToUpBotSpeed;

    [Token(Token = "0x4002682")]
    [FieldOffset(Offset = "0x34")]
    [Comment(
        "Коэфициент. Больше хуже. Насколько изменится скорсоть сведения если удельная скорость (ToSlowBotSpeed,ToLowBotSpeed) в этом промежутке"
    )]
    public float MovingSlowCoef;

    [Token(Token = "0x4002683")]
    [FieldOffset(Offset = "0x38")]
    [Comment("  Градусы/сек\tСкорость поворота бота после которой начинается расхождение угла разброса")]
    public float ToLowBotAngularSpeed;

    [Token(Token = "0x4002684")]
    [FieldOffset(Offset = "0x3C")]
    [Comment("")]
    public float ToStopBotAngularSpeed;

    [Token(Token = "0x4002685")]
    [FieldOffset(Offset = "0x40")]
    [Comment("   Градусы\tНа сколько расходится угол разброса бота при попадании по нему умноженное на урон.")]
    public float FromShot;

    [Token(Token = "0x4002686")]
    [FieldOffset(Offset = "0x44")]
    [Comment(" Float\tМножитель на сколько быстрей будет сходиться значение ScatterSpeed при использовании трассирующих пуль")]
    public float TracerCoef;

    [Token(Token = "0x4002687")]
    [FieldOffset(Offset = "0x48")]
    [Comment(" Float\tКоэффициент изменения минимального круга точности  при выбитой руке")]
    public float HandDamageScatteringMinMax;

    [Token(Token = "0x4002688")]
    [FieldOffset(Offset = "0x4C")]
    [Comment(" Float kоэффициент скорости схождения угла прицеливания при выбитой руке")]
    public float HandDamageAccuracySpeed;

    [Token(Token = "0x4002689")]
    [FieldOffset(Offset = "0x50")]
    [Comment("   Float\tКоэффициент изменения рабочего круга точности при кровотечении")]
    public float BloodFall;

    [Token(Token = "0x400268A")]
    [FieldOffset(Offset = "0x54")]
    [Comment(" В процентах\tКоличество оставшихся патронов для перехода в состояние экономии патронов 0_1")]
    public float Caution;

    [Token(Token = "0x400268B")]
    [FieldOffset(Offset = "0x58")]
    [Comment("  Float\tКоэффициент изменения предпочтительного круга точности в режиме экономии патронов")]
    public float ToCaution;

    [Token(Token = "0x400268C")]
    [FieldOffset(Offset = "0x5C")]
    [Comment(
        "  Float\tКоэффициент контроля отдачи зависящий от отдачи оружия. Увеличивает текущий круг при вылете пули из ствола. Для одиночных выстрелов."
    )]
    public float RecoilControlCoefShootDone;

    [Token(Token = "0x400268D")]
    [FieldOffset(Offset = "0x60")]
    [Comment(
        "  Float\tКоэффициент контроля отдачи зависящий от отдачи оружия. Увеличивает текущий круг при вылете пули из ствола. для автоматического огня"
    )]
    public float RecoilControlCoefShootDoneAuto;

    [Token(Token = "0x400268E")]
    [FieldOffset(Offset = "0x64")]
    [Comment("Попугаи. Как высоко подскакивает при амплитуде прицел")]
    public float AMPLITUDE_FACTOR;

    [Token(Token = "0x400268F")]
    [FieldOffset(Offset = "0x68")]
    [Comment("Попугаи. Скорость амплитуды прицеливания")]
    public float AMPLITUDE_SPEED;

    [Token(Token = "0x4002690")]
    [FieldOffset(Offset = "0x6C")]
    [Comment(
        "Метры. Дистанция от новой точки прицеливая до старой, если больше чем Х то бот автоматически считает что он неприцелился независимо не от чего остального."
    )]
    public float DIST_FROM_OLD_POINT_TO_NOT_AIM;

    [Token(Token = "0x4002691")]
    [FieldOffset(Offset = "0x70")]
    [Comment("")]
    public float DIST_FROM_OLD_POINT_TO_NOT_AIM_SQRT;

    [Token(Token = "0x4002692")]
    [FieldOffset(Offset = "0x74")]
    [Comment("Метры. Если точка прицеливания ближе чем Х то бот не будет стрелять")]
    public float DIST_NOT_TO_SHOOT;

    [Token(Token = "0x4002693")]
    [FieldOffset(Offset = "0x78")]
    [Comment("В момент смены положения текущий круг сведения увеличится на Х*степень смены положения")]
    public float PoseChnageCoef;

    [Token(Token = "0x4002694")]
    [FieldOffset(Offset = "0x7C")]
    [Comment(" В момент смены положения на лежа/нележа текущий круг сведения увеличится на Х")]
    public float LayFactor;

    [Token(Token = "0x4002695")]
    [FieldOffset(Offset = "0x80")]
    [Comment("насколько вверх подбрасывает ствол. Коэфициент от отдачи оружия.")]
    public float RecoilYCoef;

    [Token(Token = "0x4002696")]
    [FieldOffset(Offset = "0x84")]
    [Comment("Скорость снижения отдачи вверх")]
    public float RecoilYCoefSppedDown;

    [Token(Token = "0x4002697")]
    [FieldOffset(Offset = "0x88")]
    [Comment("насколько максимально может подняться отдача.")]
    public float RecoilYMax;

    [Token(Token = "0x60030BB")]
    [Address(RVA = "0x1BC03A0", Offset = "0x1BBEDA0", VA = "0x181BC03A0")]
    public BotGlobalsScatteringSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030BB token=0x60030BB RVA=0x1BC03A0");
    }

    [Token(Token = "0x60030BC")]
    [Address(RVA = "0x1BC0490", Offset = "0x1BBEE90", VA = "0x181BC0490")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030BC token=0x60030BC RVA=0x1BC0490");
    }
}
