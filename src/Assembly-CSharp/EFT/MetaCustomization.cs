// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002027")]
public static class MetaCustomization
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002028")]
    [CompilerGenerated]
    private struct _003CTrySelectAsync_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400BACB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BACC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400BACD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x400BACE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x400BACF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ECustomizationType type;

        [Token(Token = "0x400BAD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public MongoID itemId;

        [Token(Token = "0x400BAD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CFA4")]
        [Address(RVA = "0xB07E00", Offset = "0xB06800", VA = "0x180B07E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFA4 token=0x600CFA4 RVA=0xB07E00");
        }

        [Token(Token = "0x600CFA5")]
        [Address(RVA = "0xB08340", Offset = "0xB06D40", VA = "0x180B08340", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFA5 token=0x600CFA5 RVA=0xB08340");
        }
    }

    [Token(Token = "0x600CFA2")]
    [Address(RVA = "0xB07AF0", Offset = "0xB064F0", VA = "0x180B07AF0")]
    public static bool TryGetSelected(Profile profile, ECustomizationType type, out MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFA2 token=0x600CFA2 RVA=0xB07AF0");
    }

    [Token(Token = "0x600CFA3")]
    [Address(RVA = "0xB07B70", Offset = "0xB06570", VA = "0x180B07B70")]
    [AsyncStateMachine(typeof(_003CTrySelectAsync_003Ed__1))]
    public static Task<bool> TrySelectAsync(IEftSession session, Profile profile, ECustomizationType type, MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFA3 token=0x600CFA3 RVA=0xB07B70");
    }
}
