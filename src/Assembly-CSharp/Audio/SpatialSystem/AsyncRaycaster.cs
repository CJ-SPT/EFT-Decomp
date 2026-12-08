// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RaycastJobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001159")]
public class AsyncRaycaster
{
    [Token(Token = "0x4006A5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly int _maxRaysCount;

    [Token(Token = "0x4006A5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly int _maxHitsCount;

    [Token(Token = "0x4006A5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private NativeArray<RaycastCommand> _raycastCommands;

    [Token(Token = "0x4006A60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private NativeArray<RaycastHit> _raycastResults;

    [Token(Token = "0x4006A61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private RaycastAllCommand _raycastAllCommand;

    [Token(Token = "0x4006A62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private JobHandle _rayCastJobHandle;

    [Token(Token = "0x4006A63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly Dictionary<int, RaycastHit[]> HitsData__BackingField;

    [Token(Token = "0x4006A64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _dataStored;

    [Token(Token = "0x4006A65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    private bool _multiHit;

    [Token(Token = "0x4006A66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private readonly QueryParameters _queryParameters;

    [Token(Token = "0x17001159")]
    public Dictionary<int, RaycastHit[]> HitsData
    {
        [Token(Token = "0x6007278")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007278 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HitsData__BackingField;
        }
    }

    [Token(Token = "0x1700115A")]
    public bool IsCompleted
    {
        [Token(Token = "0x6007279")]
        [Address(RVA = "0x21E3CC0", Offset = "0x21E26C0", VA = "0x1821E3CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007279 token=0x6007279 RVA=0x21E3CC0"); }
    }

    [Token(Token = "0x600727A")]
    [Address(RVA = "0x21E3D20", Offset = "0x21E2720", VA = "0x1821E3D20")]
    public AsyncRaycaster(int maxBufferSize, [Optional] [DefaultParameterValue(1)] int maxHits, [Optional] QueryParameters queryParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727A token=0x600727A RVA=0x21E3D20");
    }

    [Token(Token = "0x600727B")]
    [Address(RVA = "0x21E4070", Offset = "0x21E2A70", VA = "0x1821E4070")]
    public void AddRaycastCommand(Vector3 startPoint, Vector3 direction, float distance, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727B token=0x600727B RVA=0x21E4070");
    }

    [Token(Token = "0x600727C")]
    [Address(RVA = "0x21E4190", Offset = "0x21E2B90", VA = "0x1821E4190")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727C token=0x600727C RVA=0x21E4190");
    }

    [Token(Token = "0x600727D")]
    [Address(RVA = "0x21E4360", Offset = "0x21E2D60", VA = "0x1821E4360")]
    public void StoreResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727D token=0x600727D RVA=0x21E4360");
    }

    [Token(Token = "0x600727E")]
    [Address(RVA = "0x21E4530", Offset = "0x21E2F30", VA = "0x1821E4530")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727E token=0x600727E RVA=0x21E4530");
    }

    [Token(Token = "0x600727F")]
    [Address(RVA = "0x21E4630", Offset = "0x21E3030", VA = "0x1821E4630")]
    public void ClearHitData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600727F token=0x600727F RVA=0x21E4630");
    }

    [Token(Token = "0x6007280")]
    [Address(RVA = "0x21E4680", Offset = "0x21E3080", VA = "0x1821E4680", Slot = "1")]
    ~AsyncRaycaster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007280 token=0x6007280 RVA=0x21E4680");
    }
}
