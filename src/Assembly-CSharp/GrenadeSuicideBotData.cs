// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004F5")]
public class GrenadeSuicideBotData : BotData
{
    [Token(Token = "0x4001B3C")]
    [FieldOffset(Offset = "0x18")]
    private AIGreanageThrowData _data;

    [Token(Token = "0x4001B3D")]
    [FieldOffset(Offset = "0x20")]
    private float _lastSetData;

    [Token(Token = "0x4001B3E")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool Stay__BackingField;

    [Token(Token = "0x170005CE")]
    public bool Stay
    {
        [Token(Token = "0x60024B2")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024B2 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stay__BackingField;
        }
        [Token(Token = "0x60024B3")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024B3 nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Stay__BackingField = value;
        }
    }

    [Token(Token = "0x60024B4")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public GrenadeSuicideBotData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024B4 token=0x60024B4 RVA=0x700780");
    }

    [Token(Token = "0x60024B5")]
    [Address(RVA = "0x1AAE520", Offset = "0x1AACF20", VA = "0x181AAE520")]
    public void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024B5 token=0x60024B5 RVA=0x1AAE520");
    }
}
