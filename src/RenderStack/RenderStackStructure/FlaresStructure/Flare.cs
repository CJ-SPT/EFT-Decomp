// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace RenderStackStructure.FlaresStructure;

[Serializable]
[Token(Token = "0x2000288")]
public class Flare
{
    [Token(Token = "0x400112B")]
    public const float MinValue = 0.01f;

    [Token(Token = "0x400112C")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Размер выбранной флары - ширина и высота")]
    [SerializeField]
    [FormerlySerializedAs("Scale")]
    [Min(0.01f)]
    private Vector2 _scale;

    [Token(Token = "0x400112D")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Прозрачность выбранной флары")]
    [SerializeField]
    [FormerlySerializedAs("Alpha")]
    [Range(0.01f, 1f)]
    private float _alpha;

    [Token(Token = "0x400112E")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Цвет выбранной флары")]
    [SerializeField]
    [FormerlySerializedAs("Color")]
    private Color _color;

    [Token(Token = "0x400112F")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip(
        "Тип выбранной флары. В зависимости от типа, флары могут иметь специфическую логику отображения или материал. Общие настройки каждого типа можно найти в FlareSceneSettings внутри скриптовой сцены. Более опдробно о типах флар можно узнать из документации"
    )]
    [SerializeField]
    [FormerlySerializedAs("Type")]
    private FlareType _flareType;

    [Token(Token = "0x4001130")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "Расстояние, которое определяет размер и прозрачность флары. Когда расстояние от камеры до флары больше или равно End, ее размер(Scale) будет умножен на MaxScale. Когда расстояние от камеры до флары меньше или равно Start, ее размер(Scale) будет умножен на MinScale. Промежуточные значения будут линейно интерполированные между этими граничными значениями. Аналогично будет вычислена прозрачность."
    )]
    [SerializeField]
    [FormerlySerializedAs("MinDist")]
    private float _minDist;

    [Token(Token = "0x4001131")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [FormerlySerializedAs("MaxDist")]
    private float _maxDist;

    [Token(Token = "0x4001132")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Диапазон изменения размера флары в зависимости от знвчения DistanceRange")]
    [SerializeField]
    [FormerlySerializedAs("MinScale")]
    private float _minScale;

    [Token(Token = "0x4001133")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [FormerlySerializedAs("MaxScale")]
    private float _maxScale;

    [Token(Token = "0x4001134")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Диапазон изменения прозрачности флары в зависимости от знвчения DistanceRange")]
    [SerializeField]
    [FormerlySerializedAs("MinAlpha")]
    private float _minAlpha;

    [Token(Token = "0x4001135")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [FormerlySerializedAs("MaxAlpha")]
    private float _maxAlpha;

    [Token(Token = "0x4001136")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Текстура флары. Все текстуры собранны в атлас. Значения атласа можно найти в FlareSceneSettings")]
    [SerializeField]
    [FormerlySerializedAs("TextureId")]
    private int _texId;

    [Token(Token = "0x170006BF")]
    public static string ScalePropertyName
    {
        [Token(Token = "0x600110A")]
        [Address(RVA = "0x4B5FD90", Offset = "0x4B5E790", VA = "0x184B5FD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110A token=0x600110A RVA=0x4B5FD90"); }
    }

    [Token(Token = "0x170006C0")]
    public static string AlphaPropertyName
    {
        [Token(Token = "0x600110B")]
        [Address(RVA = "0x4B5FDD0", Offset = "0x4B5E7D0", VA = "0x184B5FDD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110B token=0x600110B RVA=0x4B5FDD0"); }
    }

    [Token(Token = "0x170006C1")]
    public static string MinDistPropertyName
    {
        [Token(Token = "0x600110C")]
        [Address(RVA = "0x4B5FE10", Offset = "0x4B5E810", VA = "0x184B5FE10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110C token=0x600110C RVA=0x4B5FE10"); }
    }

    [Token(Token = "0x170006C2")]
    public static string MaxDistPropertyName
    {
        [Token(Token = "0x600110D")]
        [Address(RVA = "0x4B5FE50", Offset = "0x4B5E850", VA = "0x184B5FE50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110D token=0x600110D RVA=0x4B5FE50"); }
    }

    [Token(Token = "0x170006C3")]
    public static string MinScalePropertyName
    {
        [Token(Token = "0x600110E")]
        [Address(RVA = "0x4B5FE90", Offset = "0x4B5E890", VA = "0x184B5FE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110E token=0x600110E RVA=0x4B5FE90"); }
    }

    [Token(Token = "0x170006C4")]
    public static string MaxScalePropertyName
    {
        [Token(Token = "0x600110F")]
        [Address(RVA = "0x4B5FED0", Offset = "0x4B5E8D0", VA = "0x184B5FED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110F token=0x600110F RVA=0x4B5FED0"); }
    }

    [Token(Token = "0x170006C5")]
    public static string MinAlphaPropertyName
    {
        [Token(Token = "0x6001110")]
        [Address(RVA = "0x4B5FF10", Offset = "0x4B5E910", VA = "0x184B5FF10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001110 token=0x6001110 RVA=0x4B5FF10"); }
    }

    [Token(Token = "0x170006C6")]
    public static string MaxAlphaPropertyName
    {
        [Token(Token = "0x6001111")]
        [Address(RVA = "0x4B5FF50", Offset = "0x4B5E950", VA = "0x184B5FF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001111 token=0x6001111 RVA=0x4B5FF50"); }
    }

    [Token(Token = "0x170006C7")]
    public static string ColorPropertyName
    {
        [Token(Token = "0x6001112")]
        [Address(RVA = "0x4B5FF90", Offset = "0x4B5E990", VA = "0x184B5FF90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001112 token=0x6001112 RVA=0x4B5FF90"); }
    }

    [Token(Token = "0x170006C8")]
    public static string TexIdPropertyName
    {
        [Token(Token = "0x6001113")]
        [Address(RVA = "0x4B5FFD0", Offset = "0x4B5E9D0", VA = "0x184B5FFD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001113 token=0x6001113 RVA=0x4B5FFD0"); }
    }

    [Token(Token = "0x170006C9")]
    public static string FlareTypePropertyName
    {
        [Token(Token = "0x6001114")]
        [Address(RVA = "0x4B60010", Offset = "0x4B5EA10", VA = "0x184B60010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001114 token=0x6001114 RVA=0x4B60010"); }
    }

    [Token(Token = "0x170006CA")]
    public Vector2 Scale
    {
        [Token(Token = "0x6001115")]
        [Address(RVA = "0x20D4AF0", Offset = "0x20D34F0", VA = "0x1820D4AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001115 token=0x6001115 RVA=0x20D4AF0"); }
    }

    [Token(Token = "0x170006CB")]
    public float Alpha
    {
        [Token(Token = "0x6001116")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06001116 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._alpha;
        }
    }

    [Token(Token = "0x170006CC")]
    public float MinDist
    {
        [Token(Token = "0x6001117")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06001117 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minDist;
        }
    }

    [Token(Token = "0x170006CD")]
    public float MaxDist
    {
        [Token(Token = "0x6001118")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06001118 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDist;
        }
    }

    [Token(Token = "0x170006CE")]
    public float MinScale
    {
        [Token(Token = "0x6001119")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06001119 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minScale;
        }
    }

    [Token(Token = "0x170006CF")]
    public float MaxScale
    {
        [Token(Token = "0x600111A")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x0600111A nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxScale;
        }
    }

    [Token(Token = "0x170006D0")]
    public float MinAlpha
    {
        [Token(Token = "0x600111B")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x0600111B nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minAlpha;
        }
    }

    [Token(Token = "0x170006D1")]
    public float MaxAlpha
    {
        [Token(Token = "0x600111C")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x0600111C nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxAlpha;
        }
    }

    [Token(Token = "0x170006D2")]
    public Color Color
    {
        [Token(Token = "0x600111D")]
        [Address(RVA = "0x1C6D7F0", Offset = "0x1C6C1F0", VA = "0x181C6D7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600111D token=0x600111D RVA=0x1C6D7F0"); }
    }

    [Token(Token = "0x170006D3")]
    public FlareType FlareType
    {
        [Token(Token = "0x600111E")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x0600111E nativeRVA=0x871A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._flareType;
        }
    }

    [Token(Token = "0x170006D4")]
    public int TexId
    {
        [Token(Token = "0x600111F")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x0600111F nativeRVA=0xBE6A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texId;
        }
    }

    [Token(Token = "0x6001120")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Flare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001120 token=0x6001120 RVA=0x6C2000");
    }
}
