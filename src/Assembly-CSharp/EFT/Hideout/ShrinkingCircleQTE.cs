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
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20026B6")]
public class ShrinkingCircleQTE : QTEAction
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026B7")]
    [CompilerGenerated]
    private struct _003CFinish_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400D8DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D8DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D8DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShrinkingCircleQTE _003C_003E4__this;

        [Token(Token = "0x400D8DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool success;

        [Token(Token = "0x400D8DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400D8DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F290")]
        [Address(RVA = "0xDDEE30", Offset = "0xDDD830", VA = "0x180DDEE30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F290 token=0x600F290 RVA=0xDDEE30");
        }

        [Token(Token = "0x600F291")]
        [Address(RVA = "0xDDF180", Offset = "0xDDDB80", VA = "0x180DDF180", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F291 token=0x600F291 RVA=0xDDF180");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026B8")]
    [CompilerGenerated]
    private struct _003CProcess_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400D8E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D8E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D8E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400D8E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ShrinkingCircleQTE _003C_003E4__this;

        [Token(Token = "0x400D8E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D8E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600F292")]
        [Address(RVA = "0xDDF1E0", Offset = "0xDDDBE0", VA = "0x180DDF1E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F292 token=0x600F292 RVA=0xDDF1E0");
        }

        [Token(Token = "0x600F293")]
        [Address(RVA = "0xDDF9E0", Offset = "0xDDE3E0", VA = "0x180DDF9E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F293 token=0x600F293 RVA=0xDDF9E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026B9")]
    [CompilerGenerated]
    private struct _003CRunAction_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x400D8E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D8E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D8E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ShrinkingCircleQTE _003C_003E4__this;

        [Token(Token = "0x400D8E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuickTimeEvent quickTimeEvent;

        [Token(Token = "0x400D8EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400D8EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600F294")]
        [Address(RVA = "0xDDFA50", Offset = "0xDDE450", VA = "0x180DDFA50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F294 token=0x600F294 RVA=0xDDFA50");
        }

        [Token(Token = "0x600F295")]
        [Address(RVA = "0xDDFDD0", Offset = "0xDDE7D0", VA = "0x180DDFDD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F295 token=0x600F295 RVA=0xDDFDD0");
        }
    }

    [Token(Token = "0x400D8BE")]
    private const float DURATION = 3f;

    [Token(Token = "0x400D8BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _speed;

    [Token(Token = "0x400D8C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [SerializeField]
    private Vector2 _successRange;

    [Token(Token = "0x400D8C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _minScale;

    [Token(Token = "0x400D8C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private KeyCode _targetInput;

    [Token(Token = "0x400D8C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [Space(10f)]
    [SerializeField]
    private Image _dynamicCircleImage;

    [Token(Token = "0x400D8C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Transform _dynamicCircleInnerBorder;

    [Token(Token = "0x400D8C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Transform _dynamicCircleOuterBorder;

    [Token(Token = "0x400D8C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Space(10f)]
    [SerializeField]
    private Image _staticCircleImage;

    [Token(Token = "0x400D8C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Transform _staticCircleInnerBorder;

    [Token(Token = "0x400D8C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Transform _staticCircleInnerMask;

    [Token(Token = "0x400D8C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [Space(10f)]
    [SerializeField]
    private Image _staticBackgroundImage;

    [Token(Token = "0x400D8CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Sprite _staticBackgroundSpriteBad;

    [Token(Token = "0x400D8CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _staticBackgroundSpriteGood;

    [Token(Token = "0x400D8CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [Space(10f)]
    [SerializeField]
    private Sprite _spriteBad;

    [Token(Token = "0x400D8CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _spriteGood;

    [Token(Token = "0x400D8CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private double _successStartScale;

    [Token(Token = "0x400D8CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private double _successEndScale;

    [Token(Token = "0x400D8D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private bool _isSuccess;

    [Token(Token = "0x400D8D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private int _endDelayMilisec;

    [Token(Token = "0x400D8D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Vector3 _initialDynamicInnerScale;

    [Token(Token = "0x400D8D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private Vector3 _initialDynamicOuterScale;

    [Token(Token = "0x400D8D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Vector3 _initialStaticInnerScale;

    [Token(Token = "0x400D8D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private Vector3 _initialStaticOuterScale;

    [Token(Token = "0x400D8D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Sprite _initialStaticCircleSprite;

    [Token(Token = "0x400D8D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Sprite _initialDynamicCircleSprite;

    [Token(Token = "0x400D8D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Sprite _initialBackgroundSprite;

    [Token(Token = "0x400D8D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _initialStateCached;

    [Token(Token = "0x600F283")]
    [Address(RVA = "0xDDD400", Offset = "0xDDBE00", VA = "0x180DDD400")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F283 token=0x600F283 RVA=0xDDD400");
    }

    [Token(Token = "0x600F284")]
    [Address(RVA = "0xDDD410", Offset = "0xDDBE10", VA = "0x180DDD410", Slot = "4")]
    public override Task<bool> StartAction(QuickTimeEvent quickTimeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F284 token=0x600F284 RVA=0xDDD410");
    }

    [Token(Token = "0x600F285")]
    [Address(RVA = "0xDDD480", Offset = "0xDDBE80", VA = "0x180DDD480")]
    [AsyncStateMachine(typeof(_003CRunAction_003Ed__30))]
    private Task<bool> RunAction(QuickTimeEvent quickTimeEvent, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F285 token=0x600F285 RVA=0xDDD480");
    }

    [Token(Token = "0x600F286")]
    [Address(RVA = "0xDDD6C0", Offset = "0xDDC0C0", VA = "0x180DDD6C0")]
    private void PrepareAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F286 token=0x600F286 RVA=0xDDD6C0");
    }

    [Token(Token = "0x600F287")]
    [Address(RVA = "0xDDDA90", Offset = "0xDDC490", VA = "0x180DDDA90")]
    [AsyncStateMachine(typeof(_003CProcess_003Ed__32))]
    private Task<bool> Process(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F287 token=0x600F287 RVA=0xDDDA90");
    }

    [Token(Token = "0x600F288")]
    [Address(RVA = "0xDDDC80", Offset = "0xDDC680", VA = "0x180DDDC80")]
    private bool IsSuccessInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F288 token=0x600F288 RVA=0xDDDC80");
    }

    [Token(Token = "0x600F289")]
    [Address(RVA = "0xDDDDC0", Offset = "0xDDC7C0", VA = "0x180DDDDC0")]
    private void SetSuccessImages(bool success)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F289 token=0x600F289 RVA=0xDDDDC0");
    }

    [Token(Token = "0x600F28A")]
    [Address(RVA = "0xDDDE60", Offset = "0xDDC860", VA = "0x180DDDE60")]
    [AsyncStateMachine(typeof(_003CFinish_003Ed__35))]
    private Task Finish(bool success, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28A token=0x600F28A RVA=0xDDDE60");
    }

    [Token(Token = "0x600F28B")]
    [Address(RVA = "0xDDE090", Offset = "0xDDCA90", VA = "0x180DDE090")]
    private void CacheInitialVisualState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28B token=0x600F28B RVA=0xDDE090");
    }

    [Token(Token = "0x600F28C")]
    [Address(RVA = "0xDDE7D0", Offset = "0xDDD1D0", VA = "0x180DDE7D0")]
    private void ResetDynamicBordersScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28C token=0x600F28C RVA=0xDDE7D0");
    }

    [Token(Token = "0x600F28D")]
    [Address(RVA = "0xDDEB20", Offset = "0xDDD520", VA = "0x180DDEB20")]
    private void KillDynamicTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28D token=0x600F28D RVA=0xDDEB20");
    }

    [Token(Token = "0x600F28E")]
    [Address(RVA = "0xDDEDC0", Offset = "0xDDD7C0", VA = "0x180DDEDC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28E token=0x600F28E RVA=0xDDEDC0");
    }

    [Token(Token = "0x600F28F")]
    [Address(RVA = "0xDDEDD0", Offset = "0xDDD7D0", VA = "0x180DDEDD0")]
    public ShrinkingCircleQTE()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F28F token=0x600F28F RVA=0xDDEDD0");
    }
}
