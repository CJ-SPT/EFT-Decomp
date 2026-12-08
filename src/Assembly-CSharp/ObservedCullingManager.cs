// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

[Token(Token = "0x2000EE0")]
public class ObservedCullingManager : MonoBehaviour
{
    [Token(Token = "0x2000EE1")]
    private struct ObservedCullingJob : IJob
    {
        [Token(Token = "0x4005C5C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly CameraParameters JobParameters;

        [Token(Token = "0x4005C5D")]
        [FieldOffset(Offset = "0x8")]
        public static ObservedCullingManager Instance;

        [Token(Token = "0x6006544")]
        [Address(RVA = "0x208E940", Offset = "0x208D340", VA = "0x18208E940", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006544 token=0x6006544 RVA=0x208E940");
        }

        [Token(Token = "0x6006545")]
        [Address(RVA = "0x208EED0", Offset = "0x208D8D0", VA = "0x18208EED0")]
        static ObservedCullingJob()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006545 token=0x6006545 RVA=0x208EED0");
        }
    }

    [Token(Token = "0x2000EE2")]
    private sealed class CameraParameters
    {
        [Token(Token = "0x4005C5E")]
        [FieldOffset(Offset = "0x10")]
        public readonly BoundingFrustum CameraFrustrum;

        [Token(Token = "0x4005C5F")]
        [FieldOffset(Offset = "0x18")]
        public Camera CameraInstance;

        [Token(Token = "0x4005C60")]
        [FieldOffset(Offset = "0x20")]
        public bool IsCameraEnabled;

        [Token(Token = "0x4005C61")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 CameraPosition;

        [Token(Token = "0x4005C62")]
        [FieldOffset(Offset = "0x30")]
        public float FovMultiplicator;

        [Token(Token = "0x6006546")]
        [Address(RVA = "0x208F030", Offset = "0x208DA30", VA = "0x18208F030")]
        public bool UpdateParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006546 token=0x6006546 RVA=0x208F030");
        }

        [Token(Token = "0x6006547")]
        [Address(RVA = "0x208F3D0", Offset = "0x208DDD0", VA = "0x18208F3D0")]
        public CameraParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006547 token=0x6006547 RVA=0x208F3D0");
        }
    }

    [Token(Token = "0x2000EE3")]
    private struct CullingItem
    {
        [Token(Token = "0x4005C63")]
        [FieldOffset(Offset = "0x0")]
        public BoundingSphere Sphere;

        [Token(Token = "0x4005C64")]
        [FieldOffset(Offset = "0x10")]
        public ObservedCullingObject CullingObject;

        [Token(Token = "0x4005C65")]
        [FieldOffset(Offset = "0x18")]
        public float CullingDistanceSqr;

        [Token(Token = "0x4005C66")]
        [FieldOffset(Offset = "0x1C")]
        public bool IsInFrustum;

        [Token(Token = "0x4005C67")]
        [FieldOffset(Offset = "0x1D")]
        public bool IsVisible;
    }

    [Token(Token = "0x4005C57")]
    [FieldOffset(Offset = "0x20")]
    private Camera _currentPlayerCamera;

    [Token(Token = "0x4005C58")]
    [FieldOffset(Offset = "0x28")]
    private IndexedList<CullingItem> _spheres;

    [Token(Token = "0x4005C59")]
    [FieldOffset(Offset = "0x30")]
    private JobHandle _cullingJob;

    [Token(Token = "0x4005C5A")]
    [FieldOffset(Offset = "0x40")]
    private List<ObservedCullingObject> _observedCullingObjects;

    [Token(Token = "0x4005C5B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsUsingGrid__BackingField;

    [Token(Token = "0x17000F9F")]
    public bool IsUsingGrid
    {
        [Token(Token = "0x6006533")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006533 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsUsingGrid__BackingField;
        }
        [Token(Token = "0x6006534")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006534 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsUsingGrid__BackingField = value;
        }
    }

    [Token(Token = "0x6006535")]
    [Address(RVA = "0x208CBF0", Offset = "0x208B5F0", VA = "0x18208CBF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006535 token=0x6006535 RVA=0x208CBF0");
    }

    [Token(Token = "0x6006536")]
    [Address(RVA = "0x208D070", Offset = "0x208BA70", VA = "0x18208D070")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006536 token=0x6006536 RVA=0x208D070");
    }

    [Token(Token = "0x6006537")]
    [Address(RVA = "0x208D1D0", Offset = "0x208BBD0", VA = "0x18208D1D0")]
    public int Register(ObservedCullingObject o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006537 token=0x6006537 RVA=0x208D1D0");
    }

    [Token(Token = "0x6006538")]
    [Address(RVA = "0x208D3F0", Offset = "0x208BDF0", VA = "0x18208D3F0")]
    public void Unregister(ObservedCullingObject o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006538 token=0x6006538 RVA=0x208D3F0");
    }

    [Token(Token = "0x6006539")]
    [Address(RVA = "0x208D660", Offset = "0x208C060", VA = "0x18208D660")]
    private void SyncShapes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006539 token=0x6006539 RVA=0x208D660");
    }

    [Token(Token = "0x600653A")]
    [Address(RVA = "0x208D760", Offset = "0x208C160", VA = "0x18208D760")]
    private void OnCullingGridCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653A token=0x600653A RVA=0x208D760");
    }

    [Token(Token = "0x600653B")]
    [Address(RVA = "0x208D9F0", Offset = "0x208C3F0", VA = "0x18208D9F0")]
    private void ScheduleCullingJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653B token=0x600653B RVA=0x208D9F0");
    }

    [Token(Token = "0x600653C")]
    [Address(RVA = "0x208DBE0", Offset = "0x208C5E0", VA = "0x18208DBE0")]
    private void FinishCullingJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653C token=0x600653C RVA=0x208DBE0");
    }

    [Token(Token = "0x600653D")]
    [Address(RVA = "0x208DC40", Offset = "0x208C640", VA = "0x18208DC40")]
    private void ApplyCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653D token=0x600653D RVA=0x208DC40");
    }

    [Token(Token = "0x600653E")]
    [Address(RVA = "0x208DDE0", Offset = "0x208C7E0", VA = "0x18208DDE0")]
    private void OnCheckCamRegistered(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653E token=0x600653E RVA=0x208DDE0");
    }

    [Token(Token = "0x600653F")]
    [Address(RVA = "0x208E040", Offset = "0x208CA40", VA = "0x18208E040")]
    public void UpdateSphere(ObservedCullingObject o)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600653F token=0x600653F RVA=0x208E040");
    }

    [Token(Token = "0x6006540")]
    [Address(RVA = "0x208E190", Offset = "0x208CB90", VA = "0x18208E190")]
    public void UpdateSphere(ObservedCullingObject o, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006540 token=0x6006540 RVA=0x208E190");
    }

    [Token(Token = "0x6006541")]
    [Address(RVA = "0x208E2E0", Offset = "0x208CCE0", VA = "0x18208E2E0")]
    private void ChangeCullingCamera(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006541 token=0x6006541 RVA=0x208E2E0");
    }

    [Token(Token = "0x6006542")]
    [Address(RVA = "0x208E400", Offset = "0x208CE00", VA = "0x18208E400")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006542 token=0x6006542 RVA=0x208E400");
    }

    [Token(Token = "0x6006543")]
    [Address(RVA = "0x208E840", Offset = "0x208D240", VA = "0x18208E840")]
    public ObservedCullingManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006543 token=0x6006543 RVA=0x208E840");
    }
}
