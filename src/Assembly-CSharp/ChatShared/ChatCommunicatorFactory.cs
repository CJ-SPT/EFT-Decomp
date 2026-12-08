// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Communication;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x200106A")]
public static class ChatCommunicatorFactory
{
    [Token(Token = "0x200106B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40065C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static InterfaceFactory<IChatHandle> _003C0_003E__Create;

        [Token(Token = "0x40065C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static InterfaceFactory<IChatMember> _003C1_003E__Create;

        [Token(Token = "0x40065C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static InterfaceFactory<IChatsSession> _003C2_003E__Create;
    }

    [Token(Token = "0x6006D75")]
    [Address(RVA = "0x21981B0", Offset = "0x2196BB0", VA = "0x1821981B0")]
    public static CommunicatorFactory Create([Optional] Action<string> errorCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D75 token=0x6006D75 RVA=0x21981B0");
    }
}
