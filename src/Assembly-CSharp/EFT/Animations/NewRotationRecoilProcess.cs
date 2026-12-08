// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x2002990")]
public class NewRotationRecoilProcess : RotationRecoilProcessBase
{
    [Token(Token = "0x2002991")]
    private enum ReturnTrajectorySideType
    {
        [Token(Token = "0x400E529")]
        Left,

        [Token(Token = "0x400E52A")]
        Right,

        [Token(Token = "0x400E52B")]
        None,
    }

    [Token(Token = "0x400E505")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Диапазон вертикального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
    public Vector2 AfterRecoilOffsetVerticalRange;

    [Token(Token = "0x400E506")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Диапазон горизонтального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
    public Vector2 AfterRecoilOffsetHorizontalRange;

    [Token(Token = "0x400E507")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Диапазон допустимых значений для добавляемого во время стабилизации к основному углу разброса, прилетает с бэка")]
    public Vector2 ProgressRecoilAngleOnStable;

    [Token(Token = "0x400E508")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("Диапазон вертикального смещения ствола в состоянии покоя после отдачи")]
    public float ToNextStablePointDistanceLimit;

    [Token(Token = "0x400E509")]
    [FieldOffset(Offset = "0x7C")]
    [Tooltip("Диапазон рандомной дистанции следующией точки отдачи по расчитанному направлению из точки стабилизации")]
    public Vector2 NextStablePointDistanceRange;

    [Token(Token = "0x400E50A")]
    [FieldOffset(Offset = "0x84")]
    [Tooltip("Сила с которой ствол будет отклоняться в сторону во время расчет траектории возврата оружия, прилетает с бэка")]
    public float RecoilReturnTrajectoryOffset;

    [Token(Token = "0x400E50B")]
    [FieldOffset(Offset = "0x88")]
    [Tooltip("Величина, добавляемая к общему углу разброса отдачи за каждый выстрел во время стабилизации огня, прилетает с бэка")]
    public float StableAngleIncreaseStep;

    [Token(Token = "0x400E50C")]
    [FieldOffset(Offset = "0x8C")]
    [Tooltip("Величина затухания импульса силы смещения траектории возвращения ствола, прилетает с бэка")]
    public float ReturnTrajectoryDumping;

    [Token(Token = "0x400E50D")]
    [FieldOffset(Offset = "0x90")]
    [Tooltip("Множитель силы вращения ствола для категории оружия, прилетает с бэка")]
    public float CategoryIntensityMultiplier;

    [Token(Token = "0x400E50E")]
    [FieldOffset(Offset = "0x94")]
    [Tooltip("Скорость смещения ствола к следующей точке потенциального выстрела во время стабилизации огня")]
    public float ToNextCurrentSpeed;

    [Token(Token = "0x400E50F")]
    [FieldOffset(Offset = "0x98")]
    [Tooltip("Дополнительный модификатор отдачи, работающий при вертикальном упоре оружия")]
    public float MountVerticalRecoilMultiplier;

    [Token(Token = "0x400E510")]
    [FieldOffset(Offset = "0x9C")]
    [Tooltip("Дополнительный модификатор отдачи, работающий при горизонтальном упоре оружия")]
    public float MountHorizontalRecoilMultiplier;

    [Token(Token = "0x400E511")]
    [FieldOffset(Offset = "0xA0")]
    [Tooltip("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия")]
    public float MountingReturnHandSpeedMultiplier;

    [Token(Token = "0x400E512")]
    [FieldOffset(Offset = "0xA4")]
    [Tooltip("Дополнительный модификатор отдачи, работающий при упоре оружия на сошки")]
    public float BipodRecoilMultiplier;

    [Token(Token = "0x400E513")]
    [FieldOffset(Offset = "0xA8")]
    [Tooltip("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия на сошки")]
    public float BipodReturnHandSpeedMultiplier;

    [Token(Token = "0x400E514")]
    [FieldOffset(Offset = "0xAC")]
    [Tooltip("Параметр указывающий на сброс данных отдачи после выстрела в дефолтное состояние")]
    public bool ResetAfterShot;

    [Token(Token = "0x400E515")]
    [FieldOffset(Offset = "0xB0")]
    [Tooltip("Множитель скорости возврата вращения ствола в зависимости от времени автоматического огня")]
    public AnimationCurve ReturnSpeedCurve;

    [Token(Token = "0x400E516")]
    [FieldOffset(Offset = "0xB8")]
    [HideInInspector]
    public bool AutoFireOn;

    [Token(Token = "0x400E517")]
    [FieldOffset(Offset = "0xBC")]
    [HideInInspector]
    public float MultiplayerByShotIndex;

    [Token(Token = "0x400E518")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspector]
    public float CurrentAngleAdd;

    [Token(Token = "0x400E519")]
    [FieldOffset(Offset = "0xC4")]
    private Vector3 _previousCurrent;

    [Token(Token = "0x400E51A")]
    [FieldOffset(Offset = "0xD0")]
    private Vector2 _afterRecoilDefaultPosition;

    [Token(Token = "0x400E51B")]
    [FieldOffset(Offset = "0xD8")]
    private Vector3 _stableCurrent;

    [Token(Token = "0x400E51C")]
    [FieldOffset(Offset = "0xE4")]
    private Vector3 _nextCurrent;

    [Token(Token = "0x400E51D")]
    [FieldOffset(Offset = "0xF0")]
    private Vector3 _nextCurrentDirection;

    [Token(Token = "0x400E51E")]
    [FieldOffset(Offset = "0xFC")]
    private float _curveTime;

    [Token(Token = "0x400E51F")]
    [FieldOffset(Offset = "0x100")]
    private float _autoFireSpeed;

    [Token(Token = "0x400E520")]
    [FieldOffset(Offset = "0x104")]
    private float _toOffsetPosSpeed;

    [Token(Token = "0x400E521")]
    [FieldOffset(Offset = "0x108")]
    private float _recoilOffsetImpulse;

    [Token(Token = "0x400E522")]
    [FieldOffset(Offset = "0x10C")]
    private float _afterOffsetCalculateCurrentX;

    [Token(Token = "0x400E523")]
    [FieldOffset(Offset = "0x110")]
    private bool _returnTrajectoryOn;

    [Token(Token = "0x400E524")]
    [FieldOffset(Offset = "0x111")]
    private bool _mountedMode;

    [Token(Token = "0x400E525")]
    [FieldOffset(Offset = "0x112")]
    private bool _verticalMount;

    [Token(Token = "0x400E526")]
    [FieldOffset(Offset = "0x113")]
    private bool _bipodMode;

    [Token(Token = "0x400E527")]
    [FieldOffset(Offset = "0x114")]
    private ReturnTrajectorySideType ReturnTrajectorySide;

    [Token(Token = "0x6010289")]
    [Address(RVA = "0xEE2DD0", Offset = "0xEE17D0", VA = "0x180EE2DD0", Slot = "4")]
    public override void CalculateRecoil(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010289 token=0x6010289 RVA=0xEE2DD0");
    }

    [Token(Token = "0x601028A")]
    [Address(RVA = "0xEE35F0", Offset = "0xEE1FF0", VA = "0x180EE35F0")]
    private void CalculateReturnTrajectory(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028A token=0x601028A RVA=0xEE35F0");
    }

    [Token(Token = "0x601028B")]
    [Address(RVA = "0xEE37B0", Offset = "0xEE21B0", VA = "0x180EE37B0")]
    private void CalculateReturnTrajectoryParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028B token=0x601028B RVA=0xEE37B0");
    }

    [Token(Token = "0x601028C")]
    [Address(RVA = "0xEE3870", Offset = "0xEE2270", VA = "0x180EE3870", Slot = "5")]
    public override void AddAccelerationLimitless(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028C token=0x601028C RVA=0xEE3870");
    }

    [Token(Token = "0x601028D")]
    [Address(RVA = "0xEE3960", Offset = "0xEE2360", VA = "0x180EE3960")]
    public void SetStableMode(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028D token=0x601028D RVA=0xEE3960");
    }

    [Token(Token = "0x601028E")]
    [Address(RVA = "0xEE39A0", Offset = "0xEE23A0", VA = "0x180EE39A0")]
    public void SetAutoFireMode(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028E token=0x601028E RVA=0xEE39A0");
    }

    [Token(Token = "0x601028F")]
    [Address(RVA = "0xEE3A00", Offset = "0xEE2400", VA = "0x180EE3A00")]
    public void SetMountedMode(bool enable, bool isVerticalMounting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601028F token=0x601028F RVA=0xEE3A00");
    }

    [Token(Token = "0x6010290")]
    [Address(RVA = "0xEE3A10", Offset = "0xEE2410", VA = "0x180EE3A10")]
    public void SetBipodMode(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010290 token=0x6010290 RVA=0xEE3A10");
    }

    [Token(Token = "0x6010291")]
    [Address(RVA = "0xEE3A20", Offset = "0xEE2420", VA = "0x180EE3A20")]
    private Vector3 GetLerpCurrentWithAfterRecoilOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010291 token=0x6010291 RVA=0xEE3A20");
    }

    [Token(Token = "0x6010292")]
    [Address(RVA = "0xEE3AA0", Offset = "0xEE24A0", VA = "0x180EE3AA0")]
    private void CalculateAfterRecoilWeaponOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010292 token=0x6010292 RVA=0xEE3AA0");
    }

    [Token(Token = "0x6010293")]
    [Address(RVA = "0xEE3B20", Offset = "0xEE2520", VA = "0x180EE3B20")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010293 token=0x6010293 RVA=0xEE3B20");
    }

    [Token(Token = "0x6010294")]
    [Address(RVA = "0xEE3DB0", Offset = "0xEE27B0", VA = "0x180EE3DB0")]
    public NewRotationRecoilProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010294 token=0x6010294 RVA=0xEE3DB0");
    }
}
