// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003592")]
public class SceneFlareLauncher : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003593")]
    [CompilerGenerated]
    private struct _003CLaunchFlareWIthDelay_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x4011245")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011246")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011247")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SceneFlareLauncher _003C_003E4__this;

        [Token(Token = "0x4011248")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector3 worldPosition;

        [Token(Token = "0x4011249")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60148B9")]
        [Address(RVA = "0x139D770", Offset = "0x139C170", VA = "0x18139D770", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B9 token=0x60148B9 RVA=0x139D770");
        }

        [Token(Token = "0x60148BA")]
        [Address(RVA = "0x139E030", Offset = "0x139CA30", VA = "0x18139E030", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148BA token=0x60148BA RVA=0x139E030");
        }
    }

    [Token(Token = "0x4011240")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _flarePrefab;

    [Token(Token = "0x4011241")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _flareSoundPrefab;

    [Token(Token = "0x4011242")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector3 _flareDirection;

    [Token(Token = "0x4011243")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _flareShotDelaySeconds;

    [Token(Token = "0x4011244")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private int _flareShotDelayMilliseconds;

    [Token(Token = "0x60148B4")]
    [Address(RVA = "0x139D0E0", Offset = "0x139BAE0", VA = "0x18139D0E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B4 token=0x60148B4 RVA=0x139D0E0");
    }

    [Token(Token = "0x60148B5")]
    [Address(RVA = "0x139D0F0", Offset = "0x139BAF0", VA = "0x18139D0F0")]
    public void LaunchFlare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B5 token=0x60148B5 RVA=0x139D0F0");
    }

    [Token(Token = "0x60148B6")]
    [Address(RVA = "0x139D1E0", Offset = "0x139BBE0", VA = "0x18139D1E0")]
    public void LaunchFlare(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B6 token=0x60148B6 RVA=0x139D1E0");
    }

    [Token(Token = "0x60148B7")]
    [Address(RVA = "0x139D500", Offset = "0x139BF00", VA = "0x18139D500")]
    [AsyncStateMachine(typeof(_003CLaunchFlareWIthDelay_003Ed__8))]
    private Task LaunchFlareWIthDelay(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B7 token=0x60148B7 RVA=0x139D500");
    }

    [Token(Token = "0x60148B8")]
    [Address(RVA = "0x139D6E0", Offset = "0x139C0E0", VA = "0x18139D6E0")]
    public SceneFlareLauncher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148B8 token=0x60148B8 RVA=0x139D6E0");
    }
}
