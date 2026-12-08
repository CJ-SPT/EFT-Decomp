// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038CD")]
public sealed class SelectTapeContextInteractions : ContextInteractions<SelectTapeContextInteractions.ESelectTapeInteraction>
{
    [Token(Token = "0x20038CE")]
    public enum ESelectTapeInteraction
    {
        [Token(Token = "0x4012432")]
        Default,

        [Token(Token = "0x4012433")]
        PlayTapeInRecorder,
    }

    [Token(Token = "0x20038CF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4012434")]
        [FieldOffset(Offset = "0x10")]
        public ItemUiContext uiContext;

        [Token(Token = "0x4012435")]
        [FieldOffset(Offset = "0x18")]
        public RecorderItem recorder;

        [Token(Token = "0x6015BC8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC8 token=0x6015BC8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20038D0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_1
    {
        [Token(Token = "0x4012436")]
        [FieldOffset(Offset = "0x10")]
        public TapeItem tape;

        [Token(Token = "0x4012437")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015BC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC9 token=0x6015BC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6015BCA")]
        [Address(RVA = "0x1540300", Offset = "0x153ED00", VA = "0x181540300")]
        internal void _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCA token=0x6015BCA RVA=0x1540300");
        }
    }

    [Token(Token = "0x17003877")]
    public override bool HasIcons
    {
        [Token(Token = "0x6015BC3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x06015BC3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6015BC4")]
    [Address(RVA = "0x153FA90", Offset = "0x153E490", VA = "0x18153FA90", Slot = "10")]
    protected override void ExecuteInteractionInternal(ESelectTapeInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC4 token=0x6015BC4 RVA=0x153FA90");
    }

    [Token(Token = "0x6015BC5")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
    public override bool IsActive(ESelectTapeInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC5 token=0x6015BC5 RVA=0x6C3680");
    }

    [Token(Token = "0x6015BC6")]
    [Address(RVA = "0x153FAD0", Offset = "0x153E4D0", VA = "0x18153FAD0", Slot = "12")]
    public override IResult IsInteractive(ESelectTapeInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC6 token=0x6015BC6 RVA=0x153FAD0");
    }

    [Token(Token = "0x6015BC7")]
    [Address(RVA = "0x153FB30", Offset = "0x153E530", VA = "0x18153FB30")]
    public SelectTapeContextInteractions(RecorderItem recorder, ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BC7 token=0x6015BC7 RVA=0x153FB30");
    }
}
