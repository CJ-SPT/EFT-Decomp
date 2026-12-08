// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002AF")]
public class NavGraphVoxelCreatorTester : MonoBehaviour
{
    [Token(Token = "0x4000DC3")]
    [FieldOffset(Offset = "0x20")]
    public bool WithLogs;

    [Token(Token = "0x4000DC4")]
    [FieldOffset(Offset = "0x28")]
    private NavGraphContainer _container;

    [Token(Token = "0x4000DC5")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Inited__BackingField;

    [Token(Token = "0x4000DC6")]
    [FieldOffset(Offset = "0x34")]
    public int CurVoxelId;

    [Token(Token = "0x4000DC7")]
    [FieldOffset(Offset = "0x38")]
    private NavGraphVoxel _curVoxel;

    [Token(Token = "0x17000406")]
    public bool Inited
    {
        [Token(Token = "0x6000FD1")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FD1 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inited__BackingField;
        }
        [Token(Token = "0x6000FD2")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000FD2 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Inited__BackingField = value;
        }
    }

    [Token(Token = "0x17000407")]
    public bool HaveVoxel
    {
        [Token(Token = "0x6000FD3")]
        [Address(RVA = "0x22D96A0", Offset = "0x22D80A0", VA = "0x1822D96A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD3 token=0x6000FD3 RVA=0x22D96A0"); }
    }

    [Token(Token = "0x6000FD4")]
    [Address(RVA = "0x22D96B0", Offset = "0x22D80B0", VA = "0x1822D96B0")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD4 token=0x6000FD4 RVA=0x22D96B0");
    }

    [Token(Token = "0x6000FD5")]
    [Address(RVA = "0x926010", Offset = "0x924A10", VA = "0x180926010")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD5 token=0x6000FD5 RVA=0x926010");
    }

    [Token(Token = "0x6000FD6")]
    [Address(RVA = "0x22D9770", Offset = "0x22D8170", VA = "0x1822D9770")]
    public void UpdateTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD6 token=0x6000FD6 RVA=0x22D9770");
    }

    [Token(Token = "0x6000FD7")]
    [Address(RVA = "0x22D9950", Offset = "0x22D8350", VA = "0x1822D9950")]
    public void RefreshPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD7 token=0x6000FD7 RVA=0x22D9950");
    }

    [Token(Token = "0x6000FD8")]
    [Address(RVA = "0x22D9AB0", Offset = "0x22D84B0", VA = "0x1822D9AB0")]
    public void DoTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD8 token=0x6000FD8 RVA=0x22D9AB0");
    }

    [Token(Token = "0x6000FD9")]
    [Address(RVA = "0x22D9AD0", Offset = "0x22D84D0", VA = "0x1822D9AD0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD9 token=0x6000FD9 RVA=0x22D9AD0");
    }

    [Token(Token = "0x6000FDA")]
    [Address(RVA = "0x22D9AE0", Offset = "0x22D84E0", VA = "0x1822D9AE0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDA token=0x6000FDA RVA=0x22D9AE0");
    }

    [Token(Token = "0x6000FDB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NavGraphVoxelCreatorTester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDB token=0x6000FDB RVA=0x6C3700");
    }
}
