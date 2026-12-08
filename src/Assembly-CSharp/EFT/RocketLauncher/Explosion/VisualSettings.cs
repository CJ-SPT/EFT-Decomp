// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004162")]
public class VisualSettings : IVisualSettings
{
    [Token(Token = "0x4015433")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Duration__BackingField;

    [Token(Token = "0x4015434")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float ParticleSize__BackingField;

    [Token(Token = "0x4015435")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int Capacity__BackingField;

    [Token(Token = "0x17003E22")]
    public float Duration
    {
        [Token(Token = "0x6018EB1")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EB1 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Duration__BackingField;
        }
        [Token(Token = "0x6018EB2")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EB2 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Duration__BackingField = value;
        }
    }

    [Token(Token = "0x17003E23")]
    public float ParticleSize
    {
        [Token(Token = "0x6018EB3")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EB3 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParticleSize__BackingField;
        }
        [Token(Token = "0x6018EB4")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EB4 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ParticleSize__BackingField = value;
        }
    }

    [Token(Token = "0x17003E24")]
    public int Capacity
    {
        [Token(Token = "0x6018EB5")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EB5 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Capacity__BackingField;
        }
        [Token(Token = "0x6018EB6")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EB6 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Capacity__BackingField = value;
        }
    }

    [Token(Token = "0x6018EB7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VisualSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EB7 token=0x6018EB7 RVA=0x6C2000");
    }
}
