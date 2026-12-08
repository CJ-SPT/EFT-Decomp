// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E50")]
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Renderer))]
public class HotObject : MonoBehaviour
{
    [Token(Token = "0x40057B3")]
    [FieldOffset(Offset = "0x20")]
    [Header("Выставляет температуру конкретному объекту")]
    [Tooltip("Применить ко всем материалам на Renderer")]
    [SerializeField]
    public bool IsApplyAllMaterials;

    [Token(Token = "0x40057B4")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("(min, max, factor)")]
    [SerializeField]
    public Vector3 Temperature;

    [Token(Token = "0x40057B5")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Множитель Temperature.z для управления температуры из скрипта")]
    [SerializeField]
    public float TemperatureCelsio;

    [Token(Token = "0x40057B6")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Порядковый номер материала в Renderer к которым необходимо применить температуру")]
    [SerializeField]
    private List<int> materialsId;

    [Token(Token = "0x40057B7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public Bounds HeatBounds;

    [Token(Token = "0x40057B8")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    public float VisibleHeatAlpha;

    [Token(Token = "0x40057B9")]
    [FieldOffset(Offset = "0x5C")]
    [Space]
    [Header("Эффект HeatHaze")]
    [SerializeField]
    public bool UseHeatHaze;

    [Token(Token = "0x40057BA")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public Bounds HeatHazeBounds;

    [Token(Token = "0x40057BB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Vector2 HeatParticleLifetimeDelta;

    [Token(Token = "0x40057BC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AnimationCurve HeatParticleCountByTemp;

    [Token(Token = "0x40057BD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AnimationCurve HeatParticleLifeTimeByTemp;

    [Token(Token = "0x40057BE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AnimationCurve HeatParticleSizeByTemp;

    [Token(Token = "0x40057BF")]
    private const float HeatHazeVelocityFactor = 0.5f;

    [Token(Token = "0x40057C0")]
    private const float HeatHazeCullDistance = 5f;

    [Token(Token = "0x40057C1")]
    private const float MinHeatParticleCount = 4f;

    [Token(Token = "0x40057C2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _HeatSizeId;

    [Token(Token = "0x40057C3")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _HeatTempId;

    [Token(Token = "0x40057C4")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _HeatCenterId;

    [Token(Token = "0x40057C5")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _temperatureId;

    [Token(Token = "0x40057C6")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _temperatureId2;

    [Token(Token = "0x40057C7")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _HeatVisibleFactorId;

    [Token(Token = "0x40057C8")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _HeatThermalFactorId;

    [Token(Token = "0x40057C9")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _HeatVisibleId;

    [Token(Token = "0x40057CA")]
    [FieldOffset(Offset = "0x20")]
    private static readonly string USEHEAT;

    [Token(Token = "0x40057CB")]
    [FieldOffset(Offset = "0x98")]
    private MaterialPropertyBlock _materialPropertyBlock;

    [Token(Token = "0x40057CC")]
    [FieldOffset(Offset = "0xA0")]
    private Renderer _renderer;

    [Token(Token = "0x40057CD")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _prevPos;

    [Token(Token = "0x40057CE")]
    [FieldOffset(Offset = "0xB4")]
    private int _prevPosAgo;

    [Token(Token = "0x40057CF")]
    [FieldOffset(Offset = "0xB8")]
    private float _lastEmitTime;

    [Token(Token = "0x40057D0")]
    [FieldOffset(Offset = "0xBC")]
    private int _materialsCount;

    [Token(Token = "0x40057D1")]
    [FieldOffset(Offset = "0xC0")]
    private Transform _objectTransform;

    [Token(Token = "0x40057D2")]
    [FieldOffset(Offset = "0xC8")]
    private float _currentHeat;

    [Token(Token = "0x40057D3")]
    [FieldOffset(Offset = "0xCC")]
    private float _currentHeatParticleCount;

    [Token(Token = "0x40057D4")]
    [FieldOffset(Offset = "0xD0")]
    private float _currentHeatParticleLifetime;

    [Token(Token = "0x40057D5")]
    [FieldOffset(Offset = "0xD4")]
    private float _currentHeatParticleStartSize;

    [Token(Token = "0x40057D6")]
    [FieldOffset(Offset = "0xD8")]
    private bool _isInited;

    [Token(Token = "0x40057D7")]
    [FieldOffset(Offset = "0xD9")]
    private bool _staticHeatPropertiesApplied;

    [Token(Token = "0x40057D8")]
    [FieldOffset(Offset = "0xDC")]
    private float _appliedHeatVisibleFactor;

    [Token(Token = "0x40057D9")]
    [FieldOffset(Offset = "0xE0")]
    private float _appliedHeatThermalFactor;

    [Token(Token = "0x17000EFB")]
    private float HeatVisibleFactor
    {
        [Token(Token = "0x6006130")]
        [Address(RVA = "0x202D100", Offset = "0x202BB00", VA = "0x18202D100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006130 token=0x6006130 RVA=0x202D100"); }
    }

    [Token(Token = "0x17000EFC")]
    private float HeatThermalFactor
    {
        [Token(Token = "0x6006131")]
        [Address(RVA = "0x202D190", Offset = "0x202BB90", VA = "0x18202D190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006131 token=0x6006131 RVA=0x202D190"); }
    }

    [Token(Token = "0x6006132")]
    [Address(RVA = "0x202D220", Offset = "0x202BC20", VA = "0x18202D220")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006132 token=0x6006132 RVA=0x202D220");
    }

    [Token(Token = "0x6006133")]
    [Address(RVA = "0x202D470", Offset = "0x202BE70", VA = "0x18202D470")]
    private void TryInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006133 token=0x6006133 RVA=0x202D470");
    }

    [Token(Token = "0x6006134")]
    [Address(RVA = "0x202D7A0", Offset = "0x202C1A0", VA = "0x18202D7A0")]
    public static float ConvertHeat2Celsio(float heatTemp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006134 token=0x6006134 RVA=0x202D7A0");
    }

    [Token(Token = "0x6006135")]
    [Address(RVA = "0x202D7C0", Offset = "0x202C1C0", VA = "0x18202D7C0")]
    private float ConvertCelsioTemp(float celcio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006135 token=0x6006135 RVA=0x202D7C0");
    }

    [Token(Token = "0x6006136")]
    [Address(RVA = "0x202D7E0", Offset = "0x202C1E0", VA = "0x18202D7E0")]
    private float ConvertCelsioHeatHaze(float celcio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006136 token=0x6006136 RVA=0x202D7E0");
    }

    [Token(Token = "0x6006137")]
    [Address(RVA = "0x202D800", Offset = "0x202C200", VA = "0x18202D800")]
    [ContextMenu("SetTemperatureToRenderer")]
    public void DebugSetTemperatureToRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006137 token=0x6006137 RVA=0x202D800");
    }

    [Token(Token = "0x6006138")]
    [Address(RVA = "0x202D800", Offset = "0x202C200", VA = "0x18202D800")]
    public void SetTemperatureToRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006138 token=0x6006138 RVA=0x202D800");
    }

    [Token(Token = "0x6006139")]
    [Address(RVA = "0x202D810", Offset = "0x202C210", VA = "0x18202D810")]
    public void SetTemperatureToRenderer(float temperatureCelsio, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006139 token=0x6006139 RVA=0x202D810");
    }

    [Token(Token = "0x600613A")]
    [Address(RVA = "0x202E3F0", Offset = "0x202CDF0", VA = "0x18202E3F0")]
    public static bool NeedProcessEffects(Vector3 camPos, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613A token=0x600613A RVA=0x202E3F0");
    }

    [Token(Token = "0x600613B")]
    [Address(RVA = "0x202E440", Offset = "0x202CE40", VA = "0x18202E440")]
    public void ManualSyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613B token=0x600613B RVA=0x202E440");
    }

    [Token(Token = "0x600613C")]
    [Address(RVA = "0x202EB10", Offset = "0x202D510", VA = "0x18202EB10")]
    public void SyncPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613C token=0x600613C RVA=0x202EB10");
    }

    [Token(Token = "0x600613D")]
    [Address(RVA = "0x202ECF0", Offset = "0x202D6F0", VA = "0x18202ECF0")]
    public void PrepareForEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613D token=0x600613D RVA=0x202ECF0");
    }

    [Token(Token = "0x600613E")]
    [Address(RVA = "0x202ED60", Offset = "0x202D760", VA = "0x18202ED60")]
    public HotObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613E token=0x600613E RVA=0x202ED60");
    }

    [Token(Token = "0x600613F")]
    [Address(RVA = "0x202F230", Offset = "0x202DC30", VA = "0x18202F230")]
    static HotObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600613F token=0x600613F RVA=0x202F230");
    }
}
