// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E5B")]
public sealed class RaidPlayer : GroupPlayer, IUpdatable<RaidPlayer>
{
    [NonSerialized]
    [Token(Token = "0x401421C")]
    [FieldOffset(Offset = "0x40")]
    public readonly BindableEvent InfoChanged;

    [NonSerialized]
    [Token(Token = "0x401421D")]
    [FieldOffset(Offset = "0x48")]
    public readonly BindableEvent VisualChanged;

    [NonSerialized]
    [Token(Token = "0x401421E")]
    [FieldOffset(Offset = "0x50")]
    public readonly BindableEvent StatusChanged;

    [Token(Token = "0x17003BE3")]
    public bool HasAccessToCoop
    {
        [Token(Token = "0x6017B50")]
        [Address(RVA = "0x17FED30", Offset = "0x17FD730", VA = "0x1817FED30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B50 token=0x6017B50 RVA=0x17FED30"); }
    }

    [Token(Token = "0x6017B51")]
    [Address(RVA = "0x17FEDF0", Offset = "0x17FD7F0", VA = "0x1817FEDF0")]
    public RaidPlayer(GroupPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B51 token=0x6017B51 RVA=0x17FEDF0");
    }

    [Token(Token = "0x6017B52")]
    [Address(RVA = "0x17FEF70", Offset = "0x17FD970", VA = "0x1817FEF70", Slot = "8")]
    public bool Compare(RaidPlayer other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B52 token=0x6017B52 RVA=0x17FEF70");
    }

    [Token(Token = "0x6017B53")]
    [Address(RVA = "0x17FEFD0", Offset = "0x17FD9D0", VA = "0x1817FEFD0", Slot = "9")]
    public void UpdateFromAnotherItem(RaidPlayer other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B53 token=0x6017B53 RVA=0x17FEFD0");
    }

    [Token(Token = "0x6017B54")]
    [Address(RVA = "0x17FEFE0", Offset = "0x17FD9E0", VA = "0x1817FEFE0")]
    public void UpdateReadyStatus(bool ready, bool removeVisual = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B54 token=0x6017B54 RVA=0x17FEFE0");
    }

    [Token(Token = "0x6017B55")]
    [Address(RVA = "0x17FF030", Offset = "0x17FDA30", VA = "0x1817FF030")]
    private void UpdateVisualRepresentation(PlayerVisualRepresentation playerVisualRepresentation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B55 token=0x6017B55 RVA=0x17FF030");
    }

    [Token(Token = "0x6017B56")]
    [Address(RVA = "0x17FF0B0", Offset = "0x17FDAB0", VA = "0x1817FF0B0")]
    public void UpdateFromAnotherItem(GroupPlayer other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B56 token=0x6017B56 RVA=0x17FF0B0");
    }

    [Token(Token = "0x6017B57")]
    [Address(RVA = "0x17FF260", Offset = "0x17FDC60", VA = "0x1817FF260")]
    public RaidPlayer Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B57 token=0x6017B57 RVA=0x17FF260");
    }
}
