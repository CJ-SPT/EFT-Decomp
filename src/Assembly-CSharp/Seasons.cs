// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000970")]
public class Seasons
{
    [Token(Token = "0x2000971")]
    private sealed class SeasonsLogger : AbstractLogger
    {
        [Token(Token = "0x400379F")]
        [FieldOffset(Offset = "0x0")]
        private static SeasonsLogger _instance;

        [Token(Token = "0x17000AF2")]
        public static SeasonsLogger Instance
        {
            [Token(Token = "0x600444C")]
            [Address(RVA = "0x1D85A90", Offset = "0x1D84490", VA = "0x181D85A90")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600444C token=0x600444C RVA=0x1D85A90"); }
        }

        [Token(Token = "0x600444D")]
        [Address(RVA = "0x1D85BD0", Offset = "0x1D845D0", VA = "0x181D85BD0")]
        private SeasonsLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600444D token=0x600444D RVA=0x1D85BD0");
        }
    }

    [Token(Token = "0x400379E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<ISeasonsController> m_OnInitialized;

    [Token(Token = "0x17000AF0")]
    [CanBeNull]
    public static ISeasonsController Controller
    {
        [Token(Token = "0x6004446")]
        [Address(RVA = "0x1D85540", Offset = "0x1D83F40", VA = "0x181D85540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004446 token=0x6004446 RVA=0x1D85540"); }
    }

    [Token(Token = "0x17000AF1")]
    public static AbstractLogger Logger
    {
        [Token(Token = "0x6004449")]
        [Address(RVA = "0x1D858F0", Offset = "0x1D842F0", VA = "0x181D858F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004449 token=0x6004449 RVA=0x1D858F0"); }
    }

    [Token(Token = "0x140000CA")]
    public static event Action<ISeasonsController> OnInitialized
    {
        [Token(Token = "0x6004447")]
        [Address(RVA = "0x1D85690", Offset = "0x1D84090", VA = "0x181D85690")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004447 token=0x6004447 RVA=0x1D85690"); }
        [Token(Token = "0x6004448")]
        [Address(RVA = "0x1D857C0", Offset = "0x1D841C0", VA = "0x181D857C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004448 token=0x6004448 RVA=0x1D857C0"); }
    }

    [Token(Token = "0x600444A")]
    [Address(RVA = "0x1D85A30", Offset = "0x1D84430", VA = "0x181D85A30")]
    protected static void RaiseOnInitializedEvent(ISeasonsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600444A token=0x600444A RVA=0x1D85A30");
    }

    [Token(Token = "0x600444B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Seasons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600444B token=0x600444B RVA=0x6C2000");
    }
}
