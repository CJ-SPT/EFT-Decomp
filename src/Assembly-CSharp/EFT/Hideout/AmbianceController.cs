// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024A2")]
public sealed class AmbianceController : SerializedMonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024A3")]
    [CompilerGenerated]
    private struct _003CChangeLightStatus_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CF38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AmbianceController _003C_003E4__this;

        [Token(Token = "0x400CF39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CF3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E6E9")]
        [Address(RVA = "0xCDC1D0", Offset = "0xCDABD0", VA = "0x180CDC1D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E9 token=0x600E6E9 RVA=0xCDC1D0");
        }

        [Token(Token = "0x600E6EA")]
        [Address(RVA = "0xCDC3D0", Offset = "0xCDADD0", VA = "0x180CDC3D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6EA token=0x600E6EA RVA=0xCDC3D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024A4")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CF3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AmbianceController _003C_003E4__this;

        [Token(Token = "0x400CF3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool[]> _003C_003Eu__1;

        [Token(Token = "0x600E6EB")]
        [Address(RVA = "0xCDC430", Offset = "0xCDAE30", VA = "0x180CDC430", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6EB token=0x600E6EB RVA=0xCDC430");
        }

        [Token(Token = "0x600E6EC")]
        [Address(RVA = "0xCDC9B0", Offset = "0xCDB3B0", VA = "0x180CDC9B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6EC token=0x600E6EC RVA=0xCDC9B0");
        }
    }

    [Token(Token = "0x400CF32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private List<IAmbianceObject> _ambianceObjects;

    [Token(Token = "0x400CF33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private HideoutAudioBackground _audioBackground;

    [Token(Token = "0x400CF34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private IEnumerable<AreaData> _datas;

    [Token(Token = "0x400CF35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private ELightStatus GlobalLightStatus__BackingField;

    [Token(Token = "0x1700215E")]
    public ELightStatus GlobalLightStatus
    {
        [Token(Token = "0x600E6E1")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E6E1 nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GlobalLightStatus__BackingField;
        }
        [Token(Token = "0x600E6E2")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E6E2 nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GlobalLightStatus__BackingField = value;
        }
    }

    [Token(Token = "0x600E6E3")]
    [Address(RVA = "0xCDB5F0", Offset = "0xCD9FF0", VA = "0x180CDB5F0")]
    public void Show(IEnumerable<AreaData> datas, bool isEnergyOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E3 token=0x600E6E3 RVA=0xCDB5F0");
    }

    [Token(Token = "0x600E6E4")]
    [Address(RVA = "0xCDBB30", Offset = "0xCDA530", VA = "0x180CDBB30")]
    public void EnergySupplyChanged(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E4 token=0x600E6E4 RVA=0xCDBB30");
    }

    [Token(Token = "0x600E6E5")]
    [Address(RVA = "0xCDBD90", Offset = "0xCDA790", VA = "0x180CDBD90")]
    public void ReplayCurrentStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E5 token=0x600E6E5 RVA=0xCDBD90");
    }

    [Token(Token = "0x600E6E6")]
    [Address(RVA = "0xCDBE60", Offset = "0xCDA860", VA = "0x180CDBE60")]
    [AsyncStateMachine(typeof(_003CChangeLightStatus_003Ed__10))]
    private Task ChangeLightStatus(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E6 token=0x600E6E6 RVA=0xCDBE60");
    }

    [Token(Token = "0x600E6E7")]
    [Address(RVA = "0xCDC020", Offset = "0xCDAA20", VA = "0x180CDC020")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__11))]
    private Task PerformInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E7 token=0x600E6E7 RVA=0xCDC020");
    }

    [Token(Token = "0x600E6E8")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AmbianceController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6E8 token=0x600E6E8 RVA=0x6C3700");
    }
}
