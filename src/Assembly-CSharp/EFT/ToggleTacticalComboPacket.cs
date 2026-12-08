// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B4B")]
public struct ToggleTacticalComboPacket
{
    [Serializable]
    [Token(Token = "0x2001B4C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009EFF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009F00")]
        [FieldOffset(Offset = "0x8")]
        public static Func<TacticalComboStatus, string> _003C_003E9__3_0;

        [Token(Token = "0x600B289")]
        [Address(RVA = "0x832E70", Offset = "0x831870", VA = "0x180832E70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B289 token=0x600B289 RVA=0x832E70");
        }

        [Token(Token = "0x600B28A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B28A token=0x600B28A RVA=0x6C2000");
        }

        [Token(Token = "0x600B28B")]
        [Address(RVA = "0x832F10", Offset = "0x831910", VA = "0x180832F10")]
        internal string _003CToString_003Eb__3_0(TacticalComboStatus x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B28B token=0x600B28B RVA=0x832F10");
        }
    }

    [Token(Token = "0x4009EFD")]
    [FieldOffset(Offset = "0x0")]
    public bool ToggleTacticalCombo;

    [Token(Token = "0x4009EFE")]
    [FieldOffset(Offset = "0x8")]
    public TacticalComboStatus[] TacticalComboStatuses;

    [Token(Token = "0x600B287")]
    [Address(RVA = "0x832930", Offset = "0x831330", VA = "0x180832930")]
    public static void Serialize(IBitStream stream, ref ToggleTacticalComboPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B287 token=0x600B287 RVA=0x832930");
    }

    [Token(Token = "0x600B288")]
    [Address(RVA = "0x832B30", Offset = "0x831530", VA = "0x180832B30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B288 token=0x600B288 RVA=0x832B30");
    }
}
