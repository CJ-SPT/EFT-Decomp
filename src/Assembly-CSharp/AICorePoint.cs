// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000252")]
public class AICorePoint : MonoBehaviour, INetPoint, IPositionPoint, IAICorePointLink
{
    [Token(Token = "0x2000253")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4000BFF")]
        [FieldOffset(Offset = "0x10")]
        public int i;

        [Token(Token = "0x6000D3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3C token=0x6000D3C RVA=0x6C2000");
        }

        [Token(Token = "0x6000D3D")]
        [Address(RVA = "0xD16740", Offset = "0xD15140", VA = "0x180D16740")]
        internal bool _003CRestore_003Eb__0(AICorePoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3D token=0x6000D3D RVA=0xD16740");
        }
    }

    [Token(Token = "0x4000BF9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _id;

    [Token(Token = "0x4000BFA")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _connectionGroupId;

    [Token(Token = "0x4000BFB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<int> _connectionsAtNetId;

    [Token(Token = "0x4000BFC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public List<AICorePoint> ConnectionsAtNet;

    [NonSerialized]
    [Token(Token = "0x4000BFD")]
    [FieldOffset(Offset = "0x38")]
    private bool _isRestored;

    [Token(Token = "0x4000BFE")]
    [FieldOffset(Offset = "0x40")]
    public AICorePointPathStruct ForPath;

    [Token(Token = "0x17000387")]
    public int Id
    {
        [Token(Token = "0x6000D30")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06000D30 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x17000388")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x6000D31")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06000D31 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._connectionGroupId;
        }
    }

    [Token(Token = "0x17000389")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000D32")]
        [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D32 token=0x6000D32 RVA=0xCE87D0"); }
    }

    [Token(Token = "0x1700038A")]
    public Vector3 Position
    {
        [Token(Token = "0x6000D33")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D33 token=0x6000D33 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x6000D34")]
    [Address(RVA = "0x214AF60", Offset = "0x2149960", VA = "0x18214AF60", Slot = "6")]
    public void AddWay(int id, INetPoint wayTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D34 token=0x6000D34 RVA=0x214AF60");
    }

    [Token(Token = "0x6000D35")]
    [Address(RVA = "0x214B0E0", Offset = "0x2149AE0", VA = "0x18214B0E0", Slot = "7")]
    public void ClearConnections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D35 token=0x6000D35 RVA=0x214B0E0");
    }

    [Token(Token = "0x6000D36")]
    [Address(RVA = "0x214B240", Offset = "0x2149C40", VA = "0x18214B240")]
    public void SetIds(int id, int connectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D36 token=0x6000D36 RVA=0x214B240");
    }

    [Token(Token = "0x6000D37")]
    [Address(RVA = "0x214B340", Offset = "0x2149D40", VA = "0x18214B340")]
    public void AddToName(string addName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D37 token=0x6000D37 RVA=0x214B340");
    }

    [Token(Token = "0x6000D38")]
    [Address(RVA = "0x214B450", Offset = "0x2149E50", VA = "0x18214B450")]
    public void GizmosDrawWays(float h)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D38 token=0x6000D38 RVA=0x214B450");
    }

    [Token(Token = "0x6000D39")]
    [Address(RVA = "0x214BC20", Offset = "0x214A620", VA = "0x18214BC20")]
    public void Restore(List<AICorePoint> corePoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D39 token=0x6000D39 RVA=0x214BC20");
    }

    [Token(Token = "0x6000D3A")]
    [Address(RVA = "0x214C050", Offset = "0x214AA50", VA = "0x18214C050")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3A token=0x6000D3A RVA=0x214C050");
    }

    [Token(Token = "0x6000D3B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AICorePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3B token=0x6000D3B RVA=0x6C3700");
    }
}
