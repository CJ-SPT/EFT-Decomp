// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036D9")]
[UsedImplicitly]
public sealed class BattleUIMalfunctionGlow : UIElement
{
    [Token(Token = "0x20036DA")]
    public enum EGlowType
    {
        [Token(Token = "0x4011908")]
        Examined,

        [Token(Token = "0x4011909")]
        Repaired,

        [Token(Token = "0x401190A")]
        TypeExamined,
    }

    [Serializable]
    [Token(Token = "0x20036DB")]
    public struct GlowParams
    {
        [Token(Token = "0x401190B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EGlowType Type;

        [Token(Token = "0x401190C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Sprite Glow;

        [Token(Token = "0x401190D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;
    }

    [Token(Token = "0x20036DC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x401190E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EGlowType glowType;

        [Token(Token = "0x601500A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601500A token=0x601500A RVA=0x6C2000");
        }

        [Token(Token = "0x601500B")]
        [Address(RVA = "0x145A6A0", Offset = "0x14590A0", VA = "0x18145A6A0")]
        internal bool _003CShowGlow_003Eb__0(GlowParams t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601500B token=0x601500B RVA=0x145A6A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036DD")]
    [CompilerGenerated]
    private struct _003CProcessGlow_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x401190F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011910")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011911")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattleUIMalfunctionGlow _003C_003E4__this;

        [Token(Token = "0x4011912")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Sprite sprite;

        [Token(Token = "0x4011913")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AnimationCurve curve;

        [Token(Token = "0x4011914")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4011915")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private double _003CstartTime_003E5__2;

        [Token(Token = "0x4011916")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private double _003CendTime_003E5__3;

        [Token(Token = "0x4011917")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x601500C")]
        [Address(RVA = "0x145A6B0", Offset = "0x14590B0", VA = "0x18145A6B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601500C token=0x601500C RVA=0x145A6B0");
        }

        [Token(Token = "0x601500D")]
        [Address(RVA = "0x145AC10", Offset = "0x1459610", VA = "0x18145AC10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601500D token=0x601500D RVA=0x145AC10");
        }
    }

    [Token(Token = "0x4011900")]
    private const float GLOW_THRESHOLD = 2f;

    [Token(Token = "0x4011901")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _glow;

    [Token(Token = "0x4011902")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GlowParams[] _glows;

    [Token(Token = "0x4011903")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private float _timeSinceFirstGlowAttempt;

    [Token(Token = "0x4011904")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private int _showGlowAttempts;

    [Token(Token = "0x4011905")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private CancellationTokenSource _cts;

    [Token(Token = "0x4011906")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float _alphaMultiplier;

    [Token(Token = "0x6015006")]
    [Address(RVA = "0x1459F10", Offset = "0x1458910", VA = "0x181459F10")]
    [UsedImplicitly]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015006 token=0x6015006 RVA=0x1459F10");
    }

    [Token(Token = "0x6015007")]
    [Address(RVA = "0x1459F70", Offset = "0x1458970", VA = "0x181459F70")]
    public bool ShowGlow(EGlowType glowType, bool force = false, float alphaMultiplier = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015007 token=0x6015007 RVA=0x1459F70");
    }

    [Token(Token = "0x6015008")]
    [Address(RVA = "0x145A3C0", Offset = "0x1458DC0", VA = "0x18145A3C0")]
    [AsyncStateMachine(typeof(_003CProcessGlow_003Ed__11))]
    private Task ProcessGlow(Sprite sprite, AnimationCurve curve, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015008 token=0x6015008 RVA=0x145A3C0");
    }

    [Token(Token = "0x6015009")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BattleUIMalfunctionGlow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015009 token=0x6015009 RVA=0xBD6320");
    }
}
