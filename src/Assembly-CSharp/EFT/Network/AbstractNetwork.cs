// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D00")]
public abstract class AbstractNetwork
{
    [Token(Token = "0x400F327")]
    [FieldOffset(Offset = "0x10")]
    protected int _hostIndex;

    [Token(Token = "0x400F328")]
    [FieldOffset(Offset = "0x18")]
    protected NetworkConnectConfiguration _configuration;

    [Token(Token = "0x400F329")]
    [FieldOffset(Offset = "0x20")]
    private NetworkMessageHandlers _handlers;

    [Token(Token = "0x400F32A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool Active__BackingField;

    [Token(Token = "0x17002ACD")]
    public bool Active
    {
        [Token(Token = "0x6011664")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011664 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Active__BackingField;
        }
        [Token(Token = "0x6011665")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06011665 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Active__BackingField = value;
        }
    }

    [Token(Token = "0x6011666")]
    [Address(RVA = "0x1040E90", Offset = "0x103F890", VA = "0x181040E90")]
    public void AddMessageListener(short messageType, Action<NetworkMessage> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011666 token=0x6011666 RVA=0x1040E90");
    }

    [Token(Token = "0x6011667")]
    [Address(RVA = "0x1040EB0", Offset = "0x103F8B0", VA = "0x181040EB0")]
    public void RemoveMessageListener(short messageType, Action<NetworkMessage> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011667 token=0x6011667 RVA=0x1040EB0");
    }

    [Token(Token = "0x6011668")]
    [Address(RVA = "0x1041020", Offset = "0x103FA20", VA = "0x181041020")]
    public void RemoveMessageListener(short messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011668 token=0x6011668 RVA=0x1041020");
    }

    [Token(Token = "0x6011669")]
    [Address(RVA = "0x10410D0", Offset = "0x103FAD0", VA = "0x1810410D0")]
    public void RemoveMessageListener()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011669 token=0x6011669 RVA=0x10410D0");
    }

    [Token(Token = "0x601166A")]
    [Address(RVA = "0x1041120", Offset = "0x103FB20", VA = "0x181041120")]
    private void InvokeMessageListener(
        NetworkConnection connection,
        NetworkChannel channel,
        short messageType,
        byte[] buffer,
        int bufferCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601166A token=0x601166A RVA=0x1041120");
    }

    [Token(Token = "0x601166B")]
    [Address(RVA = "0x10411E0", Offset = "0x103FBE0", VA = "0x1810411E0")]
    private void InvokeMessageListener(
        NetworkConnection connection,
        NetworkChannel channel,
        short messageType,
        byte[] buffer,
        int bufferOffset,
        int bufferCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601166B token=0x601166B RVA=0x10411E0");
    }

    [Token(Token = "0x601166C")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void Configure(NetworkConnectConfiguration configuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601166C token=0x601166C RVA=0x759C30");
    }

    [Token(Token = "0x601166D")]
    [Address(RVA = "0x10412A0", Offset = "0x103FCA0", VA = "0x1810412A0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601166D token=0x601166D RVA=0x10412A0");
    }

    [Token(Token = "0x601166E")]
    protected abstract void OnConnect(int connectionIndex);

    [Token(Token = "0x601166F")]
    protected abstract void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferOffset, int bufferCount);

    [Token(Token = "0x6011670")]
    protected abstract void OnDisconnect(int connectionIndex);

    [Token(Token = "0x6011671")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    protected virtual void OnPacketProcessingError(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011671 token=0x6011671 RVA=0x6C2000");
    }

    [Token(Token = "0x6011672")]
    [Address(RVA = "0x1041800", Offset = "0x1040200", VA = "0x181041800")]
    protected void HandleConnect(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011672 token=0x6011672 RVA=0x1041800");
    }

    [Token(Token = "0x6011673")]
    [Address(RVA = "0x1041900", Offset = "0x1040300", VA = "0x181041900")]
    protected void HandleData(NetworkConnection connection, NetworkChannel channel, byte[] buffer, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011673 token=0x6011673 RVA=0x1041900");
    }

    [Token(Token = "0x6011674")]
    [Address(RVA = "0x1041930", Offset = "0x1040330", VA = "0x181041930")]
    protected void HandleData(NetworkConnection connection, NetworkChannel channel, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011674 token=0x6011674 RVA=0x1041930");
    }

    [Token(Token = "0x6011675")]
    [Address(RVA = "0x1041A30", Offset = "0x1040430", VA = "0x181041A30")]
    protected void HandleDisconnect(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011675 token=0x6011675 RVA=0x1041A30");
    }

    [Token(Token = "0x6011676")]
    [Address(RVA = "0x1041B20", Offset = "0x1040520", VA = "0x181041B20")]
    protected AbstractNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011676 token=0x6011676 RVA=0x1041B20");
    }
}
