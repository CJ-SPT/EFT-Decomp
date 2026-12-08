// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Hideout;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035EE")]
public sealed class GarlandSwitcher : InteractiveAmbianceObject<GarlandSwitcher.GarlandPattern>, ILightSwitcher
{
    [Token(Token = "0x20035EF")]
    public enum ELightType
    {
        [Token(Token = "0x401144D")]
        None = 0,

        [Token(Token = "0x401144E")]
        Green = 1,

        [Token(Token = "0x401144F")]
        Blue = 2,

        [Token(Token = "0x4011450")]
        Red = 3,

        [Token(Token = "0x4011451")]
        Any = 100,
    }

    [Token(Token = "0x20035F0")]
    public enum EPatternType
    {
        [Token(Token = "0x4011453")]
        Linear,

        [Token(Token = "0x4011454")]
        Random,

        [Token(Token = "0x4011455")]
        OnOff,
    }

    [Token(Token = "0x20035F1")]
    private sealed class Timer
    {
        [Token(Token = "0x20035F2")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass1_0
        {
            [Token(Token = "0x4011457")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Action callback;

            [Token(Token = "0x6014B37")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass1_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B37 token=0x6014B37 RVA=0x6C2000");
            }

            [Token(Token = "0x6014B38")]
            [Address(RVA = "0x7732C0", Offset = "0x771CC0", VA = "0x1807732C0")]
            internal void _003CRun_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B38 token=0x6014B38 RVA=0x7732C0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20035F3")]
        [CompilerGenerated]
        private struct _003CRun_003Ed__3 : IAsyncStateMachine
        {
            [Token(Token = "0x4011458")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011459")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x401145A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Timer _003C_003E4__this;

            [Token(Token = "0x401145B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public float time;

            [Token(Token = "0x401145C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private Action _003Ccallback_003E5__2;

            [Token(Token = "0x401145D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x6014B39")]
            [Address(RVA = "0x13CC8E0", Offset = "0x13CB2E0", VA = "0x1813CC8E0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B39 token=0x6014B39 RVA=0x13CC8E0");
            }

            [Token(Token = "0x6014B3A")]
            [Address(RVA = "0x13CCD20", Offset = "0x13CB720", VA = "0x1813CCD20", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3A token=0x6014B3A RVA=0x13CCD20");
            }
        }

        [Token(Token = "0x4011456")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private Action _callback;

        [Token(Token = "0x6014B33")]
        [Address(RVA = "0x13CC380", Offset = "0x13CAD80", VA = "0x1813CC380")]
        public void Run(float time, Action callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B33 token=0x6014B33 RVA=0x13CC380");
        }

        [Token(Token = "0x6014B34")]
        [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B34 token=0x6014B34 RVA=0xDFA340");
        }

        [Token(Token = "0x6014B35")]
        [Address(RVA = "0x13CC710", Offset = "0x13CB110", VA = "0x1813CC710")]
        [AsyncStateMachine(typeof(_003CRun_003Ed__3))]
        private Task Run(float time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B35 token=0x6014B35 RVA=0x13CC710");
        }

        [Token(Token = "0x6014B36")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Timer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B36 token=0x6014B36 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20035F4")]
    public sealed class GarlandPattern
    {
        [Token(Token = "0x401145E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool Active;

        [Token(Token = "0x401145F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float Speed;

        [Token(Token = "0x6014B3B")]
        [Address(RVA = "0x13CCD80", Offset = "0x13CB780", VA = "0x1813CCD80")]
        public GarlandPattern()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3B token=0x6014B3B RVA=0x13CCD80");
        }
    }

    [Token(Token = "0x20035F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4011460")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GarlandSwitcher _003C_003E4__this;

        [Token(Token = "0x4011461")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int index;

        [Token(Token = "0x6014B3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3C token=0x6014B3C RVA=0x6C2000");
        }

        [Token(Token = "0x6014B3D")]
        [Address(RVA = "0x13CCD90", Offset = "0x13CB790", VA = "0x1813CCD90")]
        internal void _003CPlayLinearPattern_003Eg__NextColor_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3D token=0x6014B3D RVA=0x13CCD90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20035F6")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4011462")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011463")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4011464")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GarlandSwitcher _003C_003E4__this;

        [Token(Token = "0x4011465")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x4011466")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6014B3E")]
        [Address(RVA = "0x13CCFB0", Offset = "0x13CB9B0", VA = "0x1813CCFB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3E token=0x6014B3E RVA=0x13CCFB0");
        }

        [Token(Token = "0x6014B3F")]
        [Address(RVA = "0x13CD350", Offset = "0x13CBD50", VA = "0x1813CD350", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B3F token=0x6014B3F RVA=0x13CD350");
        }
    }

    [Token(Token = "0x4011440")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Dictionary<ELightType, List<Light>> _lights;

    [Token(Token = "0x4011441")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Dictionary<ELightType, int> _materialIndexes;

    [Token(Token = "0x4011442")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _garland;

    [Token(Token = "0x4011443")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private List<ELightType> _order;

    [Token(Token = "0x4011444")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public float Intensity;

    [Token(Token = "0x4011445")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    public float EmissionPower;

    [Token(Token = "0x4011446")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Dictionary<ELightType, Material> _materials;

    [Token(Token = "0x4011447")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _enabled;

    [Token(Token = "0x4011448")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private float _speed;

    [Token(Token = "0x4011449")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private EPatternType _currentPattern;

    [Token(Token = "0x401144A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private Turnable.EState _ambianceState;

    [Token(Token = "0x401144B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Timer _timer;

    [Token(Token = "0x1700363E")]
    public new bool Enabled
    {
        [Token(Token = "0x6014B26")]
        [Address(RVA = "0x13CAEC0", Offset = "0x13C98C0", VA = "0x1813CAEC0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B26 token=0x6014B26 RVA=0x13CAEC0"); }
        [Token(Token = "0x6014B27")]
        [Address(RVA = "0x13CAF10", Offset = "0x13C9910", VA = "0x1813CAF10", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B27 token=0x6014B27 RVA=0x13CAF10"); }
    }

    [Token(Token = "0x6014B28")]
    [Address(RVA = "0x13CAFA0", Offset = "0x13C99A0", VA = "0x1813CAFA0", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__19))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B28 token=0x6014B28 RVA=0x13CAFA0");
    }

    [Token(Token = "0x6014B29")]
    [Address(RVA = "0x13CB130", Offset = "0x13C9B30", VA = "0x1813CB130", Slot = "23")]
    public void Switch(Turnable.EState switchTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B29 token=0x6014B29 RVA=0x13CB130");
    }

    [Token(Token = "0x6014B2A")]
    [Address(RVA = "0x13CB760", Offset = "0x13CA160", VA = "0x1813CB760", Slot = "21")]
    public void TurnOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2A token=0x6014B2A RVA=0x13CB760");
    }

    [Token(Token = "0x6014B2B")]
    [Address(RVA = "0x13CB7A0", Offset = "0x13CA1A0", VA = "0x1813CB7A0", Slot = "22")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2B token=0x6014B2B RVA=0x13CB7A0");
    }

    [Token(Token = "0x6014B2C")]
    [Address(RVA = "0x13CB820", Offset = "0x13CA220", VA = "0x1813CB820")]
    private void SetPattern(EPatternType pattern, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2C token=0x6014B2C RVA=0x13CB820");
    }

    [Token(Token = "0x6014B2D")]
    [Address(RVA = "0x13CB920", Offset = "0x13CA320", VA = "0x1813CB920")]
    private void PlayLinearPattern()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2D token=0x6014B2D RVA=0x13CB920");
    }

    [Token(Token = "0x6014B2E")]
    [Address(RVA = "0x13CB9D0", Offset = "0x13CA3D0", VA = "0x1813CB9D0")]
    private void SwitchColor(ELightType color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2E token=0x6014B2E RVA=0x13CB9D0");
    }

    [Token(Token = "0x6014B2F")]
    [Address(RVA = "0x13CBFE0", Offset = "0x13CA9E0", VA = "0x1813CBFE0")]
    private void SwitchLight(Light light, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B2F token=0x6014B2F RVA=0x13CBFE0");
    }

    [Token(Token = "0x6014B30")]
    [Address(RVA = "0x13CC0F0", Offset = "0x13CAAF0", VA = "0x1813CC0F0")]
    private void SwitchMaterial(Material material, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B30 token=0x6014B30 RVA=0x13CC0F0");
    }

    [Token(Token = "0x6014B31")]
    [Address(RVA = "0x13CC230", Offset = "0x13CAC30", VA = "0x1813CC230")]
    public GarlandSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B31 token=0x6014B31 RVA=0x13CC230");
    }

    [Token(Token = "0x6014B32")]
    [Address(RVA = "0x13CC330", Offset = "0x13CAD30", VA = "0x1813CC330")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B32 token=0x6014B32 RVA=0x13CC330");
    }
}
