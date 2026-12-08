// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A77")]
public class ObservedPlayerArmorInfoController
{
    [Token(Token = "0x400EA20")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly Dictionary<MongoID, ObservedPlayerArmorInfo> ObservedPlayerArmors__BackingField;

    [Token(Token = "0x1700281D")]
    public Dictionary<MongoID, ObservedPlayerArmorInfo> ObservedPlayerArmors
    {
        [Token(Token = "0x6010941")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010941 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObservedPlayerArmors__BackingField;
        }
    }

    [Token(Token = "0x6010942")]
    [Address(RVA = "0xF64B70", Offset = "0xF63570", VA = "0x180F64B70")]
    public void Initialize(ObservedPlayerSpawnMessage spawnMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010942 token=0x6010942 RVA=0xF64B70");
    }

    [Token(Token = "0x6010943")]
    [Address(RVA = "0xF64DB0", Offset = "0xF637B0", VA = "0x180F64DB0")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010943 token=0x6010943 RVA=0xF64DB0");
    }

    [Token(Token = "0x6010944")]
    [Address(RVA = "0xF64FB0", Offset = "0xF639B0", VA = "0x180F64FB0")]
    private void ApplyChangeArmorCommand(ArmorFullChangeInfoCommandMessage armorInfoCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010944 token=0x6010944 RVA=0xF64FB0");
    }

    [Token(Token = "0x6010945")]
    [Address(RVA = "0xF65400", Offset = "0xF63E00", VA = "0x180F65400")]
    private void ApplyChangeArmorDurabilityCommand(ArmorDurabilityChangedCommandMessage armorDurabilityChangedCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010945 token=0x6010945 RVA=0xF65400");
    }

    [Token(Token = "0x6010946")]
    [Address(RVA = "0xF65510", Offset = "0xF63F10", VA = "0x180F65510")]
    public ObservedPlayerArmorInfoController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010946 token=0x6010946 RVA=0xF65510");
    }
}
