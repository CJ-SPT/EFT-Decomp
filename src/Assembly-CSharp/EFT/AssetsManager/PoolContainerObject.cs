// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x20040F3")]
public class PoolContainerObject : MonoBehaviour
{
    [Token(Token = "0x401522E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _originGameObject;

    [Token(Token = "0x401522F")]
    [FieldOffset(Offset = "0x28")]
    public List<AssetPoolObject> PoolObjects;

    [Token(Token = "0x17003DBB")]
    public GameObject OriginGameObject
    {
        [Token(Token = "0x6018C4D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06018C4D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._originGameObject;
        }
        [Token(Token = "0x6018C4E")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C4E token=0x6018C4E RVA=0x710A20"); }
    }

    [Token(Token = "0x6018C4F")]
    [Address(RVA = "0x19A47D0", Offset = "0x19A31D0", VA = "0x1819A47D0")]
    public void AddToContainer(AssetPoolObject poolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C4F token=0x6018C4F RVA=0x19A47D0");
    }

    [Token(Token = "0x6018C50")]
    [Address(RVA = "0x19A4940", Offset = "0x19A3340", VA = "0x1819A4940")]
    public void RemoveFromContainer(AssetPoolObject poolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C50 token=0x6018C50 RVA=0x19A4940");
    }

    [Token(Token = "0x6018C51")]
    [Address(RVA = "0x19A49A0", Offset = "0x19A33A0", VA = "0x1819A49A0")]
    public PoolContainerObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C51 token=0x6018C51 RVA=0x19A49A0");
    }
}
