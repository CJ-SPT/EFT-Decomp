// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D08")]
public class NetworkClient : AbstractNetwork
{
    [Token(Token = "0x400F33D")]
    [FieldOffset(Offset = "0x0")]
    private static NetworkClient _defaultInstance;

    [Token(Token = "0x400F33E")]
    [FieldOffset(Offset = "0x30")]
    private NetworkConnection _connection;

    [Token(Token = "0x17002AD0")]
    public static NetworkClient Default
    {
        [Token(Token = "0x601169A")]
        [Address(RVA = "0x10433D0", Offset = "0x1041DD0", VA = "0x1810433D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601169A token=0x601169A RVA=0x10433D0"); }
    }

    [Token(Token = "0x17002AD1")]
    public NetworkConnection Connection
    {
        [Token(Token = "0x601169B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0601169B nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._connection;
        }
    }

    [Token(Token = "0x601169C")]
    [Address(RVA = "0x10434B0", Offset = "0x1041EB0", VA = "0x1810434B0")]
    public void Connect(string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601169C token=0x601169C RVA=0x10434B0");
    }

    [Token(Token = "0x601169D")]
    [Address(RVA = "0x1043630", Offset = "0x1042030", VA = "0x181043630")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601169D token=0x601169D RVA=0x1043630");
    }

    [Token(Token = "0x601169E")]
    [Address(RVA = "0x1043660", Offset = "0x1042060", VA = "0x181043660", Slot = "4")]
    protected override void OnConnect(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601169E token=0x601169E RVA=0x1043660");
    }

    [Token(Token = "0x601169F")]
    [Address(RVA = "0x1043670", Offset = "0x1042070", VA = "0x181043670", Slot = "5")]
    protected override void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601169F token=0x601169F RVA=0x1043670");
    }

    [Token(Token = "0x60116A0")]
    [Address(RVA = "0x10436B0", Offset = "0x10420B0", VA = "0x1810436B0", Slot = "6")]
    protected override void OnDisconnect(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116A0 token=0x60116A0 RVA=0x10436B0");
    }

    [Token(Token = "0x60116A1")]
    [Address(RVA = "0x1043730", Offset = "0x1042130", VA = "0x181043730")]
    public NetworkClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116A1 token=0x60116A1 RVA=0x1043730");
    }
}
