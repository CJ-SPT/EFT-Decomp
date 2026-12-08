// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare;

[Serializable]
[Token(Token = "0x2000F3D")]
public class Flare
{
    [Token(Token = "0x4005F08")]
    public const float MinValue = 0.01f;

    [Token(Token = "0x4005F09")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Размер выбранной флары - ширина и высота")]
    [SerializeField]
    [FormerlySerializedAs("Scale")]
    [Min(0.01f)]
    private Vector2 _scale;

    [Token(Token = "0x4005F0A")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Прозрачность выбранной флары")]
    [SerializeField]
    [FormerlySerializedAs("Alpha")]
    [Range(0.01f, 1f)]
    private float _alpha;

    [Token(Token = "0x4005F0B")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Цвет выбранной флары")]
    [SerializeField]
    [FormerlySerializedAs("Color")]
    private Color _color;

    [Token(Token = "0x4005F0C")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip(
        "Тип выбранной флары. В зависимости от типа, флары могут иметь специфическую логику отображения или материал. Общие настройки каждого типа можно найти в FlareSceneSettings внутри скриптовой сцены. Более опдробно о типах флар можно узнать из документации"
    )]
    [SerializeField]
    [FormerlySerializedAs("Type")]
    private FlareType _flareType;

    [Token(Token = "0x4005F0D")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "Расстояние, которое определяет размер и прозрачность флары. Когда расстояние от камеры до флары больше или равно End, ее размер(Scale) будет умножен на MaxScale. Когда расстояние от камеры до флары меньше или равно Start, ее размер(Scale) будет умножен на MinScale. Промежуточные значения будут линейно интерполированные между этими граничными значениями. Аналогично будет вычислена прозрачность."
    )]
    [SerializeField]
    [FormerlySerializedAs("MinDist")]
    private float _minDist;

    [Token(Token = "0x4005F0E")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [FormerlySerializedAs("MaxDist")]
    private float _maxDist;

    [Token(Token = "0x4005F0F")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Диапазон изменения размера флары в зависимости от знвчения DistanceRange")]
    [SerializeField]
    [FormerlySerializedAs("MinScale")]
    private float _minScale;

    [Token(Token = "0x4005F10")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [FormerlySerializedAs("MaxScale")]
    private float _maxScale;

    [Token(Token = "0x4005F11")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Диапазон изменения прозрачности флары в зависимости от знвчения DistanceRange")]
    [SerializeField]
    [FormerlySerializedAs("MinAlpha")]
    private float _minAlpha;

    [Token(Token = "0x4005F12")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [FormerlySerializedAs("MaxAlpha")]
    private float _maxAlpha;

    [Token(Token = "0x4005F13")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Текстура флары. Все текстуры собранны в атлас. Значения атласа можно найти в FlareSceneSettings")]
    [SerializeField]
    [FormerlySerializedAs("TextureId")]
    private int _texId;

    [Token(Token = "0x17000FD1")]
    public static string ScalePropertyName
    {
        [Token(Token = "0x600670C")]
        [Address(RVA = "0x20D4830", Offset = "0x20D3230", VA = "0x1820D4830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670C token=0x600670C RVA=0x20D4830"); }
    }

    [Token(Token = "0x17000FD2")]
    public static string AlphaPropertyName
    {
        [Token(Token = "0x600670D")]
        [Address(RVA = "0x20D4870", Offset = "0x20D3270", VA = "0x1820D4870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670D token=0x600670D RVA=0x20D4870"); }
    }

    [Token(Token = "0x17000FD3")]
    public static string MinDistPropertyName
    {
        [Token(Token = "0x600670E")]
        [Address(RVA = "0x20D48B0", Offset = "0x20D32B0", VA = "0x1820D48B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670E token=0x600670E RVA=0x20D48B0"); }
    }

    [Token(Token = "0x17000FD4")]
    public static string MaxDistPropertyName
    {
        [Token(Token = "0x600670F")]
        [Address(RVA = "0x20D48F0", Offset = "0x20D32F0", VA = "0x1820D48F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670F token=0x600670F RVA=0x20D48F0"); }
    }

    [Token(Token = "0x17000FD5")]
    public static string MinScalePropertyName
    {
        [Token(Token = "0x6006710")]
        [Address(RVA = "0x20D4930", Offset = "0x20D3330", VA = "0x1820D4930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006710 token=0x6006710 RVA=0x20D4930"); }
    }

    [Token(Token = "0x17000FD6")]
    public static string MaxScalePropertyName
    {
        [Token(Token = "0x6006711")]
        [Address(RVA = "0x20D4970", Offset = "0x20D3370", VA = "0x1820D4970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006711 token=0x6006711 RVA=0x20D4970"); }
    }

    [Token(Token = "0x17000FD7")]
    public static string MinAlphaPropertyName
    {
        [Token(Token = "0x6006712")]
        [Address(RVA = "0x20D49B0", Offset = "0x20D33B0", VA = "0x1820D49B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006712 token=0x6006712 RVA=0x20D49B0"); }
    }

    [Token(Token = "0x17000FD8")]
    public static string MaxAlphaPropertyName
    {
        [Token(Token = "0x6006713")]
        [Address(RVA = "0x20D49F0", Offset = "0x20D33F0", VA = "0x1820D49F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006713 token=0x6006713 RVA=0x20D49F0"); }
    }

    [Token(Token = "0x17000FD9")]
    public static string ColorPropertyName
    {
        [Token(Token = "0x6006714")]
        [Address(RVA = "0x20D4A30", Offset = "0x20D3430", VA = "0x1820D4A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006714 token=0x6006714 RVA=0x20D4A30"); }
    }

    [Token(Token = "0x17000FDA")]
    public static string TexIdPropertyName
    {
        [Token(Token = "0x6006715")]
        [Address(RVA = "0x20D4A70", Offset = "0x20D3470", VA = "0x1820D4A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006715 token=0x6006715 RVA=0x20D4A70"); }
    }

    [Token(Token = "0x17000FDB")]
    public static string FlareTypePropertyName
    {
        [Token(Token = "0x6006716")]
        [Address(RVA = "0x20D4AB0", Offset = "0x20D34B0", VA = "0x1820D4AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006716 token=0x6006716 RVA=0x20D4AB0"); }
    }

    [Token(Token = "0x17000FDC")]
    public Vector2 Scale
    {
        [Token(Token = "0x6006717")]
        [Address(RVA = "0x20D4AF0", Offset = "0x20D34F0", VA = "0x1820D4AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006717 token=0x6006717 RVA=0x20D4AF0"); }
    }

    [Token(Token = "0x17000FDD")]
    public float Alpha
    {
        [Token(Token = "0x6006718")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06006718 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._alpha;
        }
    }

    [Token(Token = "0x17000FDE")]
    public float MinDist
    {
        [Token(Token = "0x6006719")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06006719 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minDist;
        }
    }

    [Token(Token = "0x17000FDF")]
    public float MaxDist
    {
        [Token(Token = "0x600671A")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x0600671A nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxDist;
        }
    }

    [Token(Token = "0x17000FE0")]
    public float MinScale
    {
        [Token(Token = "0x600671B")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600671B nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minScale;
        }
    }

    [Token(Token = "0x17000FE1")]
    public float MaxScale
    {
        [Token(Token = "0x600671C")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x0600671C nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxScale;
        }
    }

    [Token(Token = "0x17000FE2")]
    public float MinAlpha
    {
        [Token(Token = "0x600671D")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x0600671D nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minAlpha;
        }
    }

    [Token(Token = "0x17000FE3")]
    public float MaxAlpha
    {
        [Token(Token = "0x600671E")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x0600671E nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxAlpha;
        }
    }

    [Token(Token = "0x17000FE4")]
    public Color Color
    {
        [Token(Token = "0x600671F")]
        [Address(RVA = "0x1C6D7F0", Offset = "0x1C6C1F0", VA = "0x181C6D7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600671F token=0x600671F RVA=0x1C6D7F0"); }
    }

    [Token(Token = "0x17000FE5")]
    public FlareType FlareType
    {
        [Token(Token = "0x6006720")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x06006720 nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareType;
        }
    }

    [Token(Token = "0x17000FE6")]
    public int TexId
    {
        [Token(Token = "0x6006721")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x06006721 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texId;
        }
    }

    [Token(Token = "0x6006722")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Flare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006722 token=0x6006722 RVA=0x6C2000");
    }
}
