// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20007F6")]
public class BotSpawnParams
{
    [Token(Token = "0x4002EB7")]
    [FieldOffset(Offset = "0x10")]
    public string Id_spawn;

    [Token(Token = "0x4002EB8")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private SpawnTriggerType TriggerType__BackingField;

    [Token(Token = "0x4002EB9")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ShallBeGroupParams ShallBeGroup__BackingField;

    [Token(Token = "0x17000947")]
    public SpawnTriggerType TriggerType
    {
        [Token(Token = "0x6003860")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003860 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerType__BackingField;
        }
        [Token(Token = "0x6003861")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003861 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TriggerType__BackingField = value;
        }
    }

    [Token(Token = "0x17000948")]
    public ShallBeGroupParams ShallBeGroup
    {
        [Token(Token = "0x6003862")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003862 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallBeGroup__BackingField;
        }
        [Token(Token = "0x6003863")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003863 token=0x6003863 RVA=0x710A20"); }
    }

    [Token(Token = "0x6003864")]
    [Address(RVA = "0x1C82C70", Offset = "0x1C81670", VA = "0x181C82C70")]
    public string DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003864 token=0x6003864 RVA=0x1C82C70");
    }

    [Token(Token = "0x6003865")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BotSpawnParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003865 token=0x6003865 RVA=0x6C2000");
    }
}
