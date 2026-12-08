// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CF9")]
public class HealthValue
{
    [Token(Token = "0x400F317")]
    [FieldOffset(Offset = "0x10")]
    protected ValueStruct Value;

    [Token(Token = "0x400F318")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float LastDiff__BackingField;

    [Token(Token = "0x400F319")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float DownMult__BackingField;

    [Token(Token = "0x17002AC1")]
    public virtual float Current
    {
        [Token(Token = "0x6011636")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011636 token=0x6011636 RVA=0x7262B0"); }
        [Token(Token = "0x6011637")]
        [Address(RVA = "0x103E1A0", Offset = "0x103CBA0", VA = "0x18103E1A0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011637 token=0x6011637 RVA=0x103E1A0"); }
    }

    [Token(Token = "0x17002AC2")]
    public float Minimum
    {
        [Token(Token = "0x6011638")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011638 token=0x6011638 RVA=0x8B9A90"); }
    }

    [Token(Token = "0x17002AC3")]
    public float Maximum
    {
        [Token(Token = "0x6011639")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011639 token=0x6011639 RVA=0xA52A40"); }
    }

    [Token(Token = "0x17002AC4")]
    public ValueStruct CurrentAndMaximum
    {
        [Token(Token = "0x601163A")]
        [Address(RVA = "0x8E64C0", Offset = "0x8E4EC0", VA = "0x1808E64C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601163A token=0x601163A RVA=0x8E64C0"); }
    }

    [Token(Token = "0x17002AC5")]
    public float Normalized
    {
        [Token(Token = "0x601163B")]
        [Address(RVA = "0x103E1F0", Offset = "0x103CBF0", VA = "0x18103E1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601163B token=0x601163B RVA=0x103E1F0"); }
    }

    [Token(Token = "0x17002AC6")]
    public float LastDiff
    {
        [Token(Token = "0x601163C")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601163C nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDiff__BackingField;
        }
        [Token(Token = "0x601163D")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0601163D nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDiff__BackingField = value;
        }
    }

    [Token(Token = "0x17002AC7")]
    public float DownMult
    {
        [Token(Token = "0x601163E")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601163E nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DownMult__BackingField;
        }
        [Token(Token = "0x601163F")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601163F nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DownMult__BackingField = value;
        }
    }

    [Token(Token = "0x17002AC8")]
    public bool AtMinimum
    {
        [Token(Token = "0x6011640")]
        [Address(RVA = "0x103E200", Offset = "0x103CC00", VA = "0x18103E200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011640 token=0x6011640 RVA=0x103E200"); }
    }

    [Token(Token = "0x17002AC9")]
    public bool AtMaximum
    {
        [Token(Token = "0x6011641")]
        [Address(RVA = "0x103E210", Offset = "0x103CC10", VA = "0x18103E210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011641 token=0x6011641 RVA=0x103E210"); }
    }

    [Token(Token = "0x6011642")]
    [Address(RVA = "0x103E220", Offset = "0x103CC20", VA = "0x18103E220")]
    public HealthValue(Profile.HealthInfo.ValueInfo valueInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011642 token=0x6011642 RVA=0x103E220");
    }

    [Token(Token = "0x6011643")]
    [Address(RVA = "0x103E260", Offset = "0x103CC60", VA = "0x18103E260")]
    public HealthValue(float cur, float max, float min = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011643 token=0x6011643 RVA=0x103E260");
    }

    [Token(Token = "0x6011644")]
    [Address(RVA = "0x103E280", Offset = "0x103CC80", VA = "0x18103E280")]
    private void Init(float cur, float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011644 token=0x6011644 RVA=0x103E280");
    }
}
