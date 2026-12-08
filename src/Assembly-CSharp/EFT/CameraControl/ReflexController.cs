// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using NVIDIA;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034CB")]
public class ReflexController : IDisposable, IReflexController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034CC")]
    [CompilerGenerated]
    private struct _003C_003COnOffReflexIfCan_003Eg__Toggle_007C11_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4010E2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010E30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010E31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Reflex reflex;

        [Token(Token = "0x4010E32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003Cboost_003E5__2;

        [Token(Token = "0x4010E33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010E34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6014158")]
        [Address(RVA = "0x12EF060", Offset = "0x12EDA60", VA = "0x1812EF060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014158 token=0x6014158 RVA=0x12EF060");
        }

        [Token(Token = "0x6014159")]
        [Address(RVA = "0x12EF4A0", Offset = "0x12EDEA0", VA = "0x1812EF4A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014159 token=0x6014159 RVA=0x12EF4A0");
        }
    }

    [Token(Token = "0x20034CD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4010E35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int i;

        [Token(Token = "0x4010E36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ReflexController _003C_003E4__this;

        [Token(Token = "0x601415A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415A token=0x601415A RVA=0x6C2000");
        }

        [Token(Token = "0x601415B")]
        [Address(RVA = "0x12EF500", Offset = "0x12EDF00", VA = "0x1812EF500")]
        internal bool _003CRefreshReflexCmdBuffers_003Eb__1(Tuple<Camera, Reflex> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415B token=0x601415B RVA=0x12EF500");
        }
    }

    [Token(Token = "0x20034CE")]
    [CompilerGenerated]
    private sealed class _003CInitNvidiaReflex_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010E37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010E38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010E39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ENvidiaReflexMode nvidiaReflexMode;

        [Token(Token = "0x4010E3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ReflexController _003C_003E4__this;

        [Token(Token = "0x170034C0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601415F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415F token=0x601415F RVA=0x765DD0"); }
        }

        [Token(Token = "0x170034C1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014161")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014161 token=0x6014161 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601415C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitNvidiaReflex_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415C token=0x601415C RVA=0x6C2010");
        }

        [Token(Token = "0x601415D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415D token=0x601415D RVA=0x6C2000");
        }

        [Token(Token = "0x601415E")]
        [Address(RVA = "0x12EF6D0", Offset = "0x12EE0D0", VA = "0x1812EF6D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601415E token=0x601415E RVA=0x12EF6D0");
        }

        [Token(Token = "0x6014160")]
        [Address(RVA = "0x12EF850", Offset = "0x12EE250", VA = "0x1812EF850", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014160 token=0x6014160 RVA=0x12EF850");
        }
    }

    [Token(Token = "0x4010E2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<Tuple<Camera, Reflex>> _camerasWithReflex;

    [Token(Token = "0x4010E2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<Camera> _activeCamerasBuffer;

    [Token(Token = "0x4010E2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static bool _isReflexDLLError;

    [Token(Token = "0x170034BE")]
    private Camera OpticCamera
    {
        [Token(Token = "0x6014148")]
        [Address(RVA = "0x12EDE30", Offset = "0x12EC830", VA = "0x1812EDE30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014148 token=0x6014148 RVA=0x12EDE30"); }
    }

    [Token(Token = "0x170034BF")]
    private Camera MainCamera
    {
        [Token(Token = "0x6014149")]
        [Address(RVA = "0x12EDEB0", Offset = "0x12EC8B0", VA = "0x1812EDEB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014149 token=0x6014149 RVA=0x12EDEB0"); }
    }

    [Token(Token = "0x601414A")]
    [Address(RVA = "0x12EDF00", Offset = "0x12EC900", VA = "0x1812EDF00")]
    public static bool IsReflexAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414A token=0x601414A RVA=0x12EDF00");
    }

    [Token(Token = "0x601414B")]
    [Address(RVA = "0x12EDF90", Offset = "0x12EC990", VA = "0x1812EDF90")]
    public static bool IsReflexAvailable(out Reflex.NvReflex_Status reflexStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414B token=0x601414B RVA=0x12EDF90");
    }

    [Token(Token = "0x601414C")]
    [Address(RVA = "0x12EDFA0", Offset = "0x12EC9A0", VA = "0x1812EDFA0")]
    public static bool IsAutomaticReflexAnalyzerSupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414C token=0x601414C RVA=0x12EDFA0");
    }

    [Token(Token = "0x601414D")]
    [Address(RVA = "0x12EDFF0", Offset = "0x12EC9F0", VA = "0x1812EDFF0", Slot = "7")]
    public void SetNvidiaReflexModeInstant(ENvidiaReflexMode nvidiaReflexMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414D token=0x601414D RVA=0x12EDFF0");
    }

    [Token(Token = "0x601414E")]
    [Address(RVA = "0x12EE190", Offset = "0x12ECB90", VA = "0x1812EE190", Slot = "6")]
    public void OnOffReflexIfCan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414E token=0x601414E RVA=0x12EE190");
    }

    [Token(Token = "0x601414F")]
    [Address(RVA = "0x12EE3B0", Offset = "0x12ECDB0", VA = "0x1812EE3B0", Slot = "5")]
    public void DoReflexTriggerFlash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601414F token=0x601414F RVA=0x12EE3B0");
    }

    [Token(Token = "0x6014150")]
    [Address(RVA = "0x12EE4B0", Offset = "0x12ECEB0", VA = "0x1812EE4B0")]
    public void RefreshReflexCmdBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014150 token=0x6014150 RVA=0x12EE4B0");
    }

    [Token(Token = "0x6014151")]
    [Address(RVA = "0x12EE830", Offset = "0x12ED230", VA = "0x1812EE830")]
    private static void UpdateCamReflexState(Reflex reflex, bool isFirstCamera, bool isLastCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014151 token=0x6014151 RVA=0x12EE830");
    }

    [Token(Token = "0x6014152")]
    [Address(RVA = "0x12EE850", Offset = "0x12ED250", VA = "0x1812EE850")]
    [IteratorStateMachine(typeof(_003CInitNvidiaReflex_003Ed__15))]
    public IEnumerator InitNvidiaReflex(ENvidiaReflexMode nvidiaReflexMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014152 token=0x6014152 RVA=0x12EE850");
    }

    [Token(Token = "0x6014153")]
    [Address(RVA = "0x12EE900", Offset = "0x12ED300", VA = "0x1812EE900")]
    private void CreateReflex(Camera cam, ENvidiaReflexMode nvidiaReflexMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014153 token=0x6014153 RVA=0x12EE900");
    }

    [Token(Token = "0x6014154")]
    [Address(RVA = "0x12EEA70", Offset = "0x12ED470", VA = "0x1812EEA70", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014154 token=0x6014154 RVA=0x12EEA70");
    }

    [Token(Token = "0x6014155")]
    [Address(RVA = "0x12EEB30", Offset = "0x12ED530", VA = "0x1812EEB30")]
    public ReflexController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014155 token=0x6014155 RVA=0x12EEB30");
    }

    [Token(Token = "0x6014156")]
    [Address(RVA = "0x12EED50", Offset = "0x12ED750", VA = "0x1812EED50")]
    [AsyncStateMachine(typeof(_003C_003COnOffReflexIfCan_003Eg__Toggle_007C11_0_003Ed))]
    [CompilerGenerated]
    internal static Task _003COnOffReflexIfCan_003Eg__Toggle_007C11_0(Reflex reflex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014156 token=0x6014156 RVA=0x12EED50");
    }

    [Token(Token = "0x6014157")]
    [Address(RVA = "0x12EEF00", Offset = "0x12ED900", VA = "0x1812EEF00")]
    [CompilerGenerated]
    private bool _003CRefreshReflexCmdBuffers_003Eb__13_0(Tuple<Camera, Reflex> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014157 token=0x6014157 RVA=0x12EEF00");
    }
}
