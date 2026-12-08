// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C87")]
public static class UICanvasScalerController
{
    [Token(Token = "0x2003C88")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40138EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__ResolutionObserverTick;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C89")]
    [CompilerGenerated]
    private struct _003CResolutionChangedHandler_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40138EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40138EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40138ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x601705D")]
        [Address(RVA = "0x1754370", Offset = "0x1752D70", VA = "0x181754370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705D token=0x601705D RVA=0x1754370");
        }

        [Token(Token = "0x601705E")]
        [Address(RVA = "0x1754840", Offset = "0x1753240", VA = "0x181754840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705E token=0x601705E RVA=0x1754840");
        }
    }

    [Token(Token = "0x40138E2")]
    private const int REFERENCE_RESOLUTION_X = 1920;

    [Token(Token = "0x40138E3")]
    private const int REFERENCE_RESOLUTION_Y = 1080;

    [Token(Token = "0x40138E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_OnResolutionChanged;

    [Token(Token = "0x40138E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static int _currentScreenWidth;

    [Token(Token = "0x40138E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static int _currentScreenHeight;

    [Token(Token = "0x40138E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static float _scaleFactor;

    [Token(Token = "0x40138E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly HashSet<CanvasScaler> _canvasScalers;

    [Token(Token = "0x40138E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static bool _running;

    [Token(Token = "0x17003A82")]
    private static float ReferenceScaleFactor
    {
        [Token(Token = "0x6017056")]
        [Address(RVA = "0x1753BC0", Offset = "0x17525C0", VA = "0x181753BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017056 token=0x6017056 RVA=0x1753BC0"); }
    }

    [Token(Token = "0x1400049E")]
    public static event Action OnResolutionChanged
    {
        [Token(Token = "0x6017051")]
        [Address(RVA = "0x17531C0", Offset = "0x1751BC0", VA = "0x1817531C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017051 token=0x6017051 RVA=0x17531C0"); }
        [Token(Token = "0x6017052")]
        [Address(RVA = "0x1753310", Offset = "0x1751D10", VA = "0x181753310")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017052 token=0x6017052 RVA=0x1753310"); }
    }

    [Token(Token = "0x6017053")]
    [Address(RVA = "0x1753460", Offset = "0x1751E60", VA = "0x181753460")]
    public static void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017053 token=0x6017053 RVA=0x1753460");
    }

    [Token(Token = "0x6017054")]
    [Address(RVA = "0x1753710", Offset = "0x1752110", VA = "0x181753710")]
    public static void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017054 token=0x6017054 RVA=0x1753710");
    }

    [Token(Token = "0x6017055")]
    [Address(RVA = "0x1753840", Offset = "0x1752240", VA = "0x181753840")]
    private static void ResolutionObserverTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017055 token=0x6017055 RVA=0x1753840");
    }

    [Token(Token = "0x6017057")]
    [Address(RVA = "0x1753CC0", Offset = "0x17526C0", VA = "0x181753CC0")]
    [AsyncStateMachine(typeof(_003CResolutionChangedHandler_003Ed__15))]
    private static Task ResolutionChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017057 token=0x6017057 RVA=0x1753CC0");
    }

    [Token(Token = "0x6017058")]
    [Address(RVA = "0x1753E00", Offset = "0x1752800", VA = "0x181753E00")]
    public static void Register(CanvasScaler scaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017058 token=0x6017058 RVA=0x1753E00");
    }

    [Token(Token = "0x6017059")]
    [Address(RVA = "0x1753F10", Offset = "0x1752910", VA = "0x181753F10")]
    public static Vector2 ScaledPosition(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017059 token=0x6017059 RVA=0x1753F10");
    }

    [Token(Token = "0x601705A")]
    [Address(RVA = "0x1754070", Offset = "0x1752A70", VA = "0x181754070")]
    public static void Unregister(CanvasScaler scaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705A token=0x601705A RVA=0x1754070");
    }

    [Token(Token = "0x601705B")]
    [Address(RVA = "0x1754100", Offset = "0x1752B00", VA = "0x181754100")]
    private static void ChangeCanvasScalerRestriction(CanvasScaler scaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705B token=0x601705B RVA=0x1754100");
    }

    [Token(Token = "0x601705C")]
    [Address(RVA = "0x1754260", Offset = "0x1752C60", VA = "0x181754260")]
    static UICanvasScalerController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705C token=0x601705C RVA=0x1754260");
    }
}
