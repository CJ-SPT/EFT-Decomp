// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003510")]
public class ExfiltrationRequirement : IExfiltrationRequirement
{
    [Token(Token = "0x4010F90")]
    [FieldOffset(Offset = "0x10")]
    public ERequirementState Requirement;

    [Token(Token = "0x4010F91")]
    [FieldOffset(Offset = "0x18")]
    public string Id;

    [Token(Token = "0x4010F92")]
    [FieldOffset(Offset = "0x20")]
    public int Count;

    [Token(Token = "0x4010F93")]
    [FieldOffset(Offset = "0x24")]
    public EquipmentSlot RequiredSlot;

    [Token(Token = "0x4010F94")]
    [FieldOffset(Offset = "0x28")]
    public string RequirementTip;

    [Token(Token = "0x17003510")]
    public string ShortName
    {
        [Token(Token = "0x601453A")]
        [Address(RVA = "0x135D4E0", Offset = "0x135BEE0", VA = "0x18135D4E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453A token=0x601453A RVA=0x135D4E0"); }
    }

    [Token(Token = "0x6014539")]
    [Address(RVA = "0x135D290", Offset = "0x135BC90", VA = "0x18135D290")]
    [CanBeNull]
    public static IExfiltrationRequirement CreateRequirement(ERequirementState requirementState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014539 token=0x6014539 RVA=0x135D290");
    }

    [Token(Token = "0x601453B")]
    [Address(RVA = "0x135D530", Offset = "0x135BF30", VA = "0x18135D530", Slot = "9")]
    public virtual string GetLocalizedTip(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453B token=0x601453B RVA=0x135D530");
    }

    [Token(Token = "0x601453C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
    public virtual bool Met(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453C token=0x601453C RVA=0x746A10");
    }

    [Token(Token = "0x601453D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public virtual void Enter(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453D token=0x601453D RVA=0x6C2000");
    }

    [Token(Token = "0x601453E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public virtual void Exit(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453E token=0x601453E RVA=0x6C2000");
    }

    [Token(Token = "0x601453F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public virtual void Start(ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601453F token=0x601453F RVA=0x6C2000");
    }

    [Token(Token = "0x6014540")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014540 token=0x6014540 RVA=0x6C2000");
    }

    [Token(Token = "0x6014541")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExfiltrationRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014541 token=0x6014541 RVA=0x6C2000");
    }
}
