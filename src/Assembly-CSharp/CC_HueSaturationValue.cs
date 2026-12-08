// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000086")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Hue, Saturation, Value")]
public class CC_HueSaturationValue : CC_Base
{
    [Token(Token = "0x4000215")]
    [FieldOffset(Offset = "0x38")]
    [Range(-180f, 180f)]
    public float masterHue;

    [Token(Token = "0x4000216")]
    [FieldOffset(Offset = "0x3C")]
    [Range(-100f, 100f)]
    public float masterSaturation;

    [Token(Token = "0x4000217")]
    [FieldOffset(Offset = "0x40")]
    [Range(-100f, 100f)]
    public float masterValue;

    [Token(Token = "0x4000218")]
    [FieldOffset(Offset = "0x44")]
    [Range(-180f, 180f)]
    public float redsHue;

    [Token(Token = "0x4000219")]
    [FieldOffset(Offset = "0x48")]
    [Range(-100f, 100f)]
    public float redsSaturation;

    [Token(Token = "0x400021A")]
    [FieldOffset(Offset = "0x4C")]
    [Range(-100f, 100f)]
    public float redsValue;

    [Token(Token = "0x400021B")]
    [FieldOffset(Offset = "0x50")]
    [Range(-180f, 180f)]
    public float yellowsHue;

    [Token(Token = "0x400021C")]
    [FieldOffset(Offset = "0x54")]
    [Range(-100f, 100f)]
    public float yellowsSaturation;

    [Token(Token = "0x400021D")]
    [FieldOffset(Offset = "0x58")]
    [Range(-100f, 100f)]
    public float yellowsValue;

    [Token(Token = "0x400021E")]
    [FieldOffset(Offset = "0x5C")]
    [Range(-180f, 180f)]
    public float greensHue;

    [Token(Token = "0x400021F")]
    [FieldOffset(Offset = "0x60")]
    [Range(-100f, 100f)]
    public float greensSaturation;

    [Token(Token = "0x4000220")]
    [FieldOffset(Offset = "0x64")]
    [Range(-100f, 100f)]
    public float greensValue;

    [Token(Token = "0x4000221")]
    [FieldOffset(Offset = "0x68")]
    [Range(-180f, 180f)]
    public float cyansHue;

    [Token(Token = "0x4000222")]
    [FieldOffset(Offset = "0x6C")]
    [Range(-100f, 100f)]
    public float cyansSaturation;

    [Token(Token = "0x4000223")]
    [FieldOffset(Offset = "0x70")]
    [Range(-100f, 100f)]
    public float cyansValue;

    [Token(Token = "0x4000224")]
    [FieldOffset(Offset = "0x74")]
    [Range(-180f, 180f)]
    public float bluesHue;

    [Token(Token = "0x4000225")]
    [FieldOffset(Offset = "0x78")]
    [Range(-100f, 100f)]
    public float bluesSaturation;

    [Token(Token = "0x4000226")]
    [FieldOffset(Offset = "0x7C")]
    [Range(-100f, 100f)]
    public float bluesValue;

    [Token(Token = "0x4000227")]
    [FieldOffset(Offset = "0x80")]
    [Range(-180f, 180f)]
    public float magentasHue;

    [Token(Token = "0x4000228")]
    [FieldOffset(Offset = "0x84")]
    [Range(-100f, 100f)]
    public float magentasSaturation;

    [Token(Token = "0x4000229")]
    [FieldOffset(Offset = "0x88")]
    [Range(-100f, 100f)]
    public float magentasValue;

    [Token(Token = "0x400022A")]
    [FieldOffset(Offset = "0x8C")]
    public bool advanced;

    [Token(Token = "0x400022B")]
    [FieldOffset(Offset = "0x90")]
    public int currentChannel;

    [Token(Token = "0x400022C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _master;

    [Token(Token = "0x400022D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _reds;

    [Token(Token = "0x400022E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _yellows;

    [Token(Token = "0x400022F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _greens;

    [Token(Token = "0x4000230")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _cyans;

    [Token(Token = "0x4000231")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _blues;

    [Token(Token = "0x4000232")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _magentas;

    [Token(Token = "0x17000129")]
    public float hue
    {
        [Token(Token = "0x6000361")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000361 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.masterHue;
        }
        [Token(Token = "0x6000362")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        set
        {
            // Reimplemented token=0x06000362 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.masterHue = value;
        }
    }

    [Token(Token = "0x1700012A")]
    public float saturation
    {
        [Token(Token = "0x6000363")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000363 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.masterSaturation;
        }
        [Token(Token = "0x6000364")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
        set
        {
            // Reimplemented token=0x06000364 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.masterSaturation = value;
        }
    }

    [Token(Token = "0x1700012B")]
    public float value
    {
        [Token(Token = "0x6000365")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000365 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.masterValue;
        }
        [Token(Token = "0x6000366")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        set
        {
            // Reimplemented token=0x06000366 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.masterValue = value;
        }
    }

    [Token(Token = "0x6000367")]
    [Address(RVA = "0x715F60", Offset = "0x714960", VA = "0x180715F60", Slot = "7")]
    [ImageEffectTransformsToLDR]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000367 token=0x6000367 RVA=0x715F60");
    }

    [Token(Token = "0x6000368")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CC_HueSaturationValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000368 token=0x6000368 RVA=0x6C3700");
    }

    [Token(Token = "0x6000369")]
    [Address(RVA = "0x716390", Offset = "0x714D90", VA = "0x180716390")]
    static CC_HueSaturationValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000369 token=0x6000369 RVA=0x716390");
    }
}
