// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C4D")]
[RequireComponent(typeof(LineRenderer))]
public class SightingCartridge : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C4E")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x40049A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40049A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40049A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SightingCartridge _003C_003E4__this;

        [Token(Token = "0x40049A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__1;

        [Token(Token = "0x600563B")]
        [Address(RVA = "0x1EFCFF0", Offset = "0x1EFB9F0", VA = "0x181EFCFF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563B token=0x600563B RVA=0x1EFCFF0");
        }

        [Token(Token = "0x600563C")]
        [Address(RVA = "0x1EFD6E0", Offset = "0x1EFC0E0", VA = "0x181EFD6E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563C token=0x600563C RVA=0x1EFD6E0");
        }
    }

    [Token(Token = "0x400499B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Transform WeaponHierarchy;

    [Token(Token = "0x400499C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Transform _muzzle;

    [Token(Token = "0x400499D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Vector3 hitPoint;

    [Token(Token = "0x400499E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private LineRenderer _lr;

    [Token(Token = "0x400499F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public float GizmoSize;

    [Token(Token = "0x40049A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private GameObject _sphere;

    [Token(Token = "0x40049A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _color;

    [Token(Token = "0x6005636")]
    [Address(RVA = "0x1EFC420", Offset = "0x1EFAE20", VA = "0x181EFC420")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__7))]
    private Task Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005636 token=0x6005636 RVA=0x1EFC420");
    }

    [Token(Token = "0x6005637")]
    [Address(RVA = "0x1EFC5D0", Offset = "0x1EFAFD0", VA = "0x181EFC5D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005637 token=0x6005637 RVA=0x1EFC5D0");
    }

    [Token(Token = "0x6005638")]
    [Address(RVA = "0x1EFCEA0", Offset = "0x1EFB8A0", VA = "0x181EFCEA0")]
    private void UpdateLineRenderer(Transform hier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005638 token=0x6005638 RVA=0x1EFCEA0");
    }

    [Token(Token = "0x6005639")]
    [Address(RVA = "0x1EFCF40", Offset = "0x1EFB940", VA = "0x181EFCF40")]
    public SightingCartridge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005639 token=0x6005639 RVA=0x1EFCF40");
    }

    [Token(Token = "0x600563A")]
    [Address(RVA = "0x1EFCF90", Offset = "0x1EFB990", VA = "0x181EFCF90")]
    static SightingCartridge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563A token=0x600563A RVA=0x1EFCF90");
    }
}
