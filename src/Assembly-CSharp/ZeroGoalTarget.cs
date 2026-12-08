// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000335")]
public class ZeroGoalTarget
{
    [Token(Token = "0x40010B7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float CreatedTime__BackingField;

    [Token(Token = "0x40010B8")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float ExpireTime__BackingField;

    [Token(Token = "0x170004C0")]
    public float CreatedTime
    {
        [Token(Token = "0x60014AF")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014AF nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CreatedTime__BackingField;
        }
        [Token(Token = "0x60014B0")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014B0 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CreatedTime__BackingField = value;
        }
    }

    [Token(Token = "0x170004C1")]
    public float ExpireTime
    {
        [Token(Token = "0x60014B1")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014B1 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExpireTime__BackingField;
        }
        [Token(Token = "0x60014B2")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014B2 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExpireTime__BackingField = value;
        }
    }

    [Token(Token = "0x60014B3")]
    [Address(RVA = "0xA52A60", Offset = "0xA51460", VA = "0x180A52A60")]
    public ZeroGoalTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B3 token=0x60014B3 RVA=0xA52A60");
    }

    [Token(Token = "0x60014B4")]
    [Address(RVA = "0xA52B00", Offset = "0xA51500", VA = "0x180A52B00")]
    public bool IsExpire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B4 token=0x60014B4 RVA=0xA52B00");
    }
}
