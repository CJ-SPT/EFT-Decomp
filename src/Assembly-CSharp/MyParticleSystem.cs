// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000E0E")]
public class MyParticleSystem : MonoBehaviour
{
    [Token(Token = "0x40055A3")]
    [FieldOffset(Offset = "0x20")]
    public string Name;

    [Token(Token = "0x40055A4")]
    [FieldOffset(Offset = "0x28")]
    public ParticleSystem System;

    [Token(Token = "0x40055A5")]
    [FieldOffset(Offset = "0x30")]
    private int _initialPoolSize;

    [Token(Token = "0x40055A6")]
    [FieldOffset(Offset = "0x38")]
    private Transform _parent;

    [Token(Token = "0x40055A7")]
    [FieldOffset(Offset = "0x40")]
    private int _maxPoolSize;

    [Token(Token = "0x40055A8")]
    [FieldOffset(Offset = "0x48")]
    private List<ParticlePoolItem> _usedSystems;

    [Token(Token = "0x40055A9")]
    [FieldOffset(Offset = "0x50")]
    private Queue<ParticlePoolItem> _freeSystems;

    [Token(Token = "0x40055AA")]
    [FieldOffset(Offset = "0x58")]
    private int _poolSize;

    [Token(Token = "0x17000ED6")]
    public int InitialPoolSize
    {
        [Token(Token = "0x6005FB6")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06005FB6 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialPoolSize;
        }
        [Token(Token = "0x6005FB7")]
        [Address(RVA = "0x2005BF0", Offset = "0x20045F0", VA = "0x182005BF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB7 token=0x6005FB7 RVA=0x2005BF0"); }
    }

    [Token(Token = "0x17000ED7")]
    public int MaxPoolSize
    {
        [Token(Token = "0x6005FB8")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x06005FB8 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxPoolSize;
        }
        [Token(Token = "0x6005FB9")]
        [Address(RVA = "0x2005C00", Offset = "0x2004600", VA = "0x182005C00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB9 token=0x6005FB9 RVA=0x2005C00"); }
    }

    [Token(Token = "0x6005FBA")]
    [Address(RVA = "0x2005C10", Offset = "0x2004610", VA = "0x182005C10")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FBA token=0x6005FBA RVA=0x2005C10");
    }

    [Token(Token = "0x6005FBB")]
    [Address(RVA = "0x2006020", Offset = "0x2004A20", VA = "0x182006020")]
    private void ReturnItem(ParticlePoolItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FBB token=0x6005FBB RVA=0x2006020");
    }

    [Token(Token = "0x6005FBC")]
    [Address(RVA = "0x20060B0", Offset = "0x2004AB0", VA = "0x1820060B0")]
    public void Play(Vector3 pos, Vector3 rot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FBC token=0x6005FBC RVA=0x20060B0");
    }

    [Token(Token = "0x6005FBD")]
    [Address(RVA = "0x20064B0", Offset = "0x2004EB0", VA = "0x1820064B0")]
    public MyParticleSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FBD token=0x6005FBD RVA=0x20064B0");
    }
}
