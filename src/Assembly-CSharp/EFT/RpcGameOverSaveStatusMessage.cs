// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F0")]
public sealed class RpcGameOverSaveStatusMessage : ISerializableMessage
{
    [Token(Token = "0x400890E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int ErrorCode__BackingField;

    [Token(Token = "0x400890F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private AggressorStats AggressorStats__BackingField;

    [Token(Token = "0x4008910")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool HasAggressor__BackingField;

    [Token(Token = "0x4008911")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private VictimStats[] Victims__BackingField;

    [Token(Token = "0x4008912")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int Experience__BackingField;

    [Token(Token = "0x4008913")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int GameEditionExpMultiplier__BackingField;

    [Token(Token = "0x4008914")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private string GameEditionExpMultiplierName__BackingField;

    [Token(Token = "0x4008915")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private int ReferralExpMultiplier__BackingField;

    [Token(Token = "0x1700164A")]
    public int ErrorCode
    {
        [Token(Token = "0x600957E")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600957E nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ErrorCode__BackingField;
        }
        [Token(Token = "0x600957F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600957F nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ErrorCode__BackingField = value;
        }
    }

    [Token(Token = "0x1700164B")]
    public AggressorStats AggressorStats
    {
        [Token(Token = "0x6009580")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009580 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AggressorStats__BackingField;
        }
        [Token(Token = "0x6009581")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009581 token=0x6009581 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700164C")]
    public bool HasAggressor
    {
        [Token(Token = "0x6009582")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009582 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasAggressor__BackingField;
        }
        [Token(Token = "0x6009583")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009583 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasAggressor__BackingField = value;
        }
    }

    [Token(Token = "0x1700164D")]
    public VictimStats[] Victims
    {
        [Token(Token = "0x6009584")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009584 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Victims__BackingField;
        }
        [Token(Token = "0x6009585")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009585 token=0x6009585 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700164E")]
    public int Experience
    {
        [Token(Token = "0x6009586")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009586 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Experience__BackingField;
        }
        [Token(Token = "0x6009587")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009587 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Experience__BackingField = value;
        }
    }

    [Token(Token = "0x1700164F")]
    public int GameEditionExpMultiplier
    {
        [Token(Token = "0x6009588")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009588 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameEditionExpMultiplier__BackingField;
        }
        [Token(Token = "0x6009589")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009589 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameEditionExpMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17001650")]
    public string GameEditionExpMultiplierName
    {
        [Token(Token = "0x600958A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600958A nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameEditionExpMultiplierName__BackingField;
        }
        [Token(Token = "0x600958B")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600958B token=0x600958B RVA=0x72C160"); }
    }

    [Token(Token = "0x17001651")]
    public int ReferralExpMultiplier
    {
        [Token(Token = "0x600958C")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600958C nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReferralExpMultiplier__BackingField;
        }
        [Token(Token = "0x600958D")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600958D nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReferralExpMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x600958E")]
    [Address(RVA = "0x24F62E0", Offset = "0x24F4CE0", VA = "0x1824F62E0")]
    public RpcGameOverSaveStatusMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600958E token=0x600958E RVA=0x24F62E0");
    }

    [Token(Token = "0x600958F")]
    [Address(RVA = "0x24F63A0", Offset = "0x24F4DA0", VA = "0x1824F63A0")]
    public RpcGameOverSaveStatusMessage(
        int errorCode,
        AggressorStats aggressorStats,
        VictimStats[] victims,
        int experience,
        int gameEditionExpMultiplier,
        string gameEditionExpMultiplierName,
        int referralExpMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600958F token=0x600958F RVA=0x24F63A0");
    }

    [Token(Token = "0x6009590")]
    [Address(RVA = "0x24F65F0", Offset = "0x24F4FF0", VA = "0x1824F65F0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009590 token=0x6009590 RVA=0x24F65F0");
    }

    [Token(Token = "0x6009591")]
    [Address(RVA = "0x24F6910", Offset = "0x24F5310", VA = "0x1824F6910", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009591 token=0x6009591 RVA=0x24F6910");
    }
}
