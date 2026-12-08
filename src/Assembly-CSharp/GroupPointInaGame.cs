// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000156")]
public class GroupPointInaGame : IAICorePointLink
{
    [Token(Token = "0x400080F")]
    [FieldOffset(Offset = "0x10")]
    private float _unSpottedTime;

    [Token(Token = "0x4000810")]
    [FieldOffset(Offset = "0x14")]
    private bool _isSpotted;

    [Token(Token = "0x4000811")]
    [FieldOffset(Offset = "0x15")]
    private bool _block;

    [Token(Token = "0x4000812")]
    [FieldOffset(Offset = "0x18")]
    private int _ownerId;

    [Token(Token = "0x4000813")]
    [FieldOffset(Offset = "0x20")]
    private AICorePoint _corePoint;

    [Token(Token = "0x4000814")]
    [FieldOffset(Offset = "0x28")]
    private GroupPoint _parent;

    [Token(Token = "0x17000266")]
    public int OwnerId
    {
        [Token(Token = "0x60008D0")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060008D0 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ownerId;
        }
    }

    [Token(Token = "0x17000267")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x60008D1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x060008D1 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePoint;
        }
    }

    [Token(Token = "0x17000268")]
    public Vector3 Position
    {
        [Token(Token = "0x60008D2")]
        [Address(RVA = "0x1B66700", Offset = "0x1B65100", VA = "0x181B66700", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D2 token=0x60008D2 RVA=0x1B66700"); }
    }

    [Token(Token = "0x17000269")]
    public bool IsSpotted
    {
        [Token(Token = "0x60008D4")]
        [Address(RVA = "0x1B6CC00", Offset = "0x1B6B600", VA = "0x181B6CC00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D4 token=0x60008D4 RVA=0x1B6CC00"); }
    }

    [Token(Token = "0x60008D3")]
    [Address(RVA = "0x1B6CB50", Offset = "0x1B6B550", VA = "0x181B6CB50")]
    public GroupPointInaGame(AICorePoint corePoint, GroupPoint parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D3 token=0x60008D3 RVA=0x1B6CB50");
    }

    [Token(Token = "0x60008D5")]
    [Address(RVA = "0x1B6CC90", Offset = "0x1B6B690", VA = "0x181B6CC90")]
    public bool IsFreeById(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D5 token=0x60008D5 RVA=0x1B6CC90");
    }

    [Token(Token = "0x60008D6")]
    [Address(RVA = "0x1B6CCA0", Offset = "0x1B6B6A0", VA = "0x181B6CCA0")]
    public void Spotted(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D6 token=0x60008D6 RVA=0x1B6CCA0");
    }

    [Token(Token = "0x60008D7")]
    [Address(RVA = "0x1B6CD60", Offset = "0x1B6B760", VA = "0x181B6CD60")]
    public void Block()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D7 token=0x60008D7 RVA=0x1B6CD60");
    }

    [Token(Token = "0x60008D8")]
    [Address(RVA = "0x1B6CD70", Offset = "0x1B6B770", VA = "0x181B6CD70")]
    public void Unblock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D8 token=0x60008D8 RVA=0x1B6CD70");
    }

    [Token(Token = "0x60008D9")]
    [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
    public void SetOwner(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008D9 token=0x60008D9 RVA=0x7D6760");
    }
}
