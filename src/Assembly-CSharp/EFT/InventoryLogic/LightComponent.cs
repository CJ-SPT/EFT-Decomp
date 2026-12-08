// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D8D")]
public class LightComponent : ItemComponent
{
    [Token(Token = "0x400F513")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public bool IsActive;

    [Token(Token = "0x400F514")]
    [FieldOffset(Offset = "0x20")]
    private readonly ILightComponentTemplate _template;

    [Token(Token = "0x400F515")]
    [FieldOffset(Offset = "0x28")]
    private int _selectedMode;

    [Token(Token = "0x17002B87")]
    [Diffable]
    public int SelectedMode
    {
        [Token(Token = "0x6011976")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06011976 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedMode;
        }
        [Token(Token = "0x6011977")]
        [Address(RVA = "0x106EFD0", Offset = "0x106D9D0", VA = "0x18106EFD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011977 token=0x6011977 RVA=0x106EFD0"); }
    }

    [Token(Token = "0x6011978")]
    [Address(RVA = "0x7DDD40", Offset = "0x7DC740", VA = "0x1807DDD40")]
    public LightComponent(Item item, ILightComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011978 token=0x6011978 RVA=0x7DDD40");
    }

    [Token(Token = "0x6011979")]
    [Address(RVA = "0x106EFF0", Offset = "0x106D9F0", VA = "0x18106EFF0")]
    public LightsState GetLightState(bool toggleActive = false, bool switchMod = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011979 token=0x6011979 RVA=0x106EFF0");
    }

    [Token(Token = "0x601197A")]
    [Address(RVA = "0x106F0B0", Offset = "0x106DAB0", VA = "0x18106F0B0")]
    public bool SetLightState(LightsState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601197A token=0x601197A RVA=0x106F0B0");
    }

    [Token(Token = "0x601197B")]
    [Address(RVA = "0x106F0F0", Offset = "0x106DAF0", VA = "0x18106F0F0")]
    private int ClampSelectedMode(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601197B token=0x601197B RVA=0x106F0F0");
    }
}
