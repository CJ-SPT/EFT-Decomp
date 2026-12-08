// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000A78")]
public class BulletSimulator : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000A79")]
    [CompilerGenerated]
    private struct _003CCreateAssetsSystem_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4003DC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4003DC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4003DC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__1;

        [Token(Token = "0x6004A3E")]
        [Address(RVA = "0x1DE3180", Offset = "0x1DE1B80", VA = "0x181DE3180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3E token=0x6004A3E RVA=0x1DE3180");
        }

        [Token(Token = "0x6004A3F")]
        [Address(RVA = "0x1DE3480", Offset = "0x1DE1E80", VA = "0x181DE3480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3F token=0x6004A3F RVA=0x1DE3480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000A7A")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4003DCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4003DCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4003DCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BulletSimulator _003C_003E4__this;

        [Token(Token = "0x4003DCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6004A40")]
        [Address(RVA = "0x1DE34E0", Offset = "0x1DE1EE0", VA = "0x181DE34E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A40 token=0x6004A40 RVA=0x1DE34E0");
        }

        [Token(Token = "0x6004A41")]
        [Address(RVA = "0x1DE3AA0", Offset = "0x1DE24A0", VA = "0x181DE3AA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A41 token=0x6004A41 RVA=0x1DE3AA0");
        }
    }

    [Token(Token = "0x4003DBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private BallisticsCalculator _ballisticsCalculator;

    [Token(Token = "0x4003DBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Shot _shot;

    [Token(Token = "0x4003DBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Text _textLabel;

    [Token(Token = "0x4003DBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [Header("Ammo data")]
    public AmmoTemplate AmmoTemplate;

    [Token(Token = "0x4003DBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Ammo Ammo;

    [Token(Token = "0x4003DC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [Header("Aiming data")]
    public float MaxDistance;

    [Token(Token = "0x4003DC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public float CurrentDistance;

    [Token(Token = "0x4003DC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public float DistanceStep;

    [Token(Token = "0x4003DC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [Header("Simulation data")]
    public float SimulationStep;

    [Token(Token = "0x4003DC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public float SimulationTime;

    [Token(Token = "0x4003DC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public float MarkerScaleStep;

    [Token(Token = "0x4003DC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private GameObject TargetMarker;

    [Token(Token = "0x6004A30")]
    [Address(RVA = "0x1DE0C30", Offset = "0x1DDF630", VA = "0x181DE0C30")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__12))]
    private Task Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A30 token=0x6004A30 RVA=0x1DE0C30");
    }

    [Token(Token = "0x6004A31")]
    [Address(RVA = "0x1DE0DE0", Offset = "0x1DDF7E0", VA = "0x181DE0DE0")]
    private void CreateTargetMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A31 token=0x6004A31 RVA=0x1DE0DE0");
    }

    [Token(Token = "0x6004A32")]
    [Address(RVA = "0x1DE1060", Offset = "0x1DDFA60", VA = "0x181DE1060")]
    [AsyncStateMachine(typeof(_003CCreateAssetsSystem_003Ed__14))]
    private static Task CreateAssetsSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A32 token=0x6004A32 RVA=0x1DE1060");
    }

    [Token(Token = "0x6004A33")]
    [Address(RVA = "0x1DE11A0", Offset = "0x1DDFBA0", VA = "0x181DE11A0")]
    private void CreateUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A33 token=0x6004A33 RVA=0x1DE11A0");
    }

    [Token(Token = "0x6004A34")]
    [Address(RVA = "0x1DE1650", Offset = "0x1DE0050", VA = "0x181DE1650")]
    private void CreateBallisticsCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A34 token=0x6004A34 RVA=0x1DE1650");
    }

    [Token(Token = "0x6004A35")]
    [Address(RVA = "0x1DE1740", Offset = "0x1DE0140", VA = "0x181DE1740")]
    public void SimulateShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A35 token=0x6004A35 RVA=0x1DE1740");
    }

    [Token(Token = "0x6004A36")]
    [Address(RVA = "0x1DE1AA0", Offset = "0x1DE04A0", VA = "0x181DE1AA0")]
    public void OnShotFinishedHandler(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A36 token=0x6004A36 RVA=0x1DE1AA0");
    }

    [Token(Token = "0x6004A37")]
    [Address(RVA = "0x1DE1B00", Offset = "0x1DE0500", VA = "0x181DE1B00")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A37 token=0x6004A37 RVA=0x1DE1B00");
    }

    [Token(Token = "0x6004A38")]
    [Address(RVA = "0x1DE1C50", Offset = "0x1DE0650", VA = "0x181DE1C50")]
    private void UpdateTargetMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A38 token=0x6004A38 RVA=0x1DE1C50");
    }

    [Token(Token = "0x6004A39")]
    [Address(RVA = "0x1DE27C0", Offset = "0x1DE11C0", VA = "0x181DE27C0")]
    private void HandleInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A39 token=0x6004A39 RVA=0x1DE27C0");
    }

    [Token(Token = "0x6004A3A")]
    [Address(RVA = "0x1DE2900", Offset = "0x1DE1300", VA = "0x181DE2900")]
    private void SetCurrentDistanse(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3A token=0x6004A3A RVA=0x1DE2900");
    }

    [Token(Token = "0x6004A3B")]
    [Address(RVA = "0x1DE2910", Offset = "0x1DE1310", VA = "0x181DE2910")]
    private void ShowDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3B token=0x6004A3B RVA=0x1DE2910");
    }

    [Token(Token = "0x6004A3C")]
    [Address(RVA = "0x1DE2F20", Offset = "0x1DE1920", VA = "0x181DE2F20")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3C token=0x6004A3C RVA=0x1DE2F20");
    }

    [Token(Token = "0x6004A3D")]
    [Address(RVA = "0x1DE3110", Offset = "0x1DE1B10", VA = "0x181DE3110")]
    public BulletSimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A3D token=0x6004A3D RVA=0x1DE3110");
    }
}
