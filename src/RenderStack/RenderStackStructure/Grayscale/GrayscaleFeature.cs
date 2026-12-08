// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Grayscale;

[Token(Token = "0x200027B")]
public class GrayscaleFeature : IGrayscale, IFeature
{
    [Token(Token = "0x40010F1")]
    [FieldOffset(Offset = "0x10")]
    private readonly GrayscaleProfile _profile;

    [Token(Token = "0x40010F2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Color Color__BackingField;

    [Token(Token = "0x40010F3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float ChangeSpeed__BackingField;

    [Token(Token = "0x40010F4")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private GrayscaleSettings ActiveSettings__BackingField;

    [Token(Token = "0x40010F5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_QualityChanged;

    [Token(Token = "0x1700069E")]
    public Color Color
    {
        [Token(Token = "0x60010B6")]
        [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B6 token=0x60010B6 RVA=0x76CF50"); }
        [Token(Token = "0x60010B7")]
        [Address(RVA = "0x16FE910", Offset = "0x16FD310", VA = "0x1816FE910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B7 token=0x60010B7 RVA=0x16FE910"); }
    }

    [Token(Token = "0x1700069F")]
    public float ChangeSpeed
    {
        [Token(Token = "0x60010B8")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060010B8 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ChangeSpeed__BackingField;
        }
        [Token(Token = "0x60010B9")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060010B9 nativeRVA=0x8BCB60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.ChangeSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x170006A0")]
    public GrayscaleSettings ActiveSettings
    {
        [Token(Token = "0x60010BA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060010BA nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ActiveSettings__BackingField;
        }
        [Token(Token = "0x60010BB")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BB token=0x60010BB RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170006A1")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60010BC")]
        [Address(RVA = "0x277D120", Offset = "0x277BB20", VA = "0x18277D120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BC token=0x60010BC RVA=0x277D120"); }
    }

    [Token(Token = "0x1400001C")]
    public event Action QualityChanged
    {
        [Token(Token = "0x60010BD")]
        [Address(RVA = "0x4B5C4A0", Offset = "0x4B5AEA0", VA = "0x184B5C4A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BD token=0x60010BD RVA=0x4B5C4A0"); }
        [Token(Token = "0x60010BE")]
        [Address(RVA = "0x4B5C590", Offset = "0x4B5AF90", VA = "0x184B5C590")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BE token=0x60010BE RVA=0x4B5C590"); }
    }

    [Token(Token = "0x60010BF")]
    [Address(RVA = "0x4B5C680", Offset = "0x4B5B080", VA = "0x184B5C680")]
    public GrayscaleFeature(GrayscaleProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BF token=0x60010BF RVA=0x4B5C680");
    }

    [Token(Token = "0x60010C0")]
    [Address(RVA = "0x4B5C8C0", Offset = "0x4B5B2C0", VA = "0x184B5C8C0")]
    public void ChangeQuality(GrayscaleQuality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C0 token=0x60010C0 RVA=0x4B5C8C0");
    }

    [Token(Token = "0x60010C1")]
    [Address(RVA = "0x4B5C990", Offset = "0x4B5B390", VA = "0x184B5C990", Slot = "6")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C1 token=0x60010C1 RVA=0x4B5C990");
    }

    [Token(Token = "0x60010C2")]
    [Address(RVA = "0x4B5CA00", Offset = "0x4B5B400", VA = "0x184B5CA00", Slot = "8")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C2 token=0x60010C2 RVA=0x4B5CA00");
    }

    [Token(Token = "0x60010C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C3 token=0x60010C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60010C4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010C4 token=0x60010C4 RVA=0x6C2000");
    }
}
