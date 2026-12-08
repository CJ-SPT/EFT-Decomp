// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using RenderStackStructure.ImageEffects.EyeBurnStructure;
using RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;
using UnityEngine;

[Token(Token = "0x2000982")]
public sealed class SpectatorBlindnessCameraEffectsController : MonoBehaviour
{
    [Token(Token = "0x2000983")]
    private sealed class Stun
    {
        [Token(Token = "0x40037D7")]
        [FieldOffset(Offset = "0x10")]
        public float Strength;

        [Token(Token = "0x40037D8")]
        [FieldOffset(Offset = "0x14")]
        public float BuildUpTime;

        [Token(Token = "0x40037D9")]
        [FieldOffset(Offset = "0x18")]
        public float WorkTime;

        [Token(Token = "0x40037DA")]
        [FieldOffset(Offset = "0x1C")]
        public float WholeTime;

        [Token(Token = "0x40037DB")]
        [FieldOffset(Offset = "0x20")]
        public bool IsIndoor;

        [Token(Token = "0x60044D1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Stun()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D1 token=0x60044D1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000984")]
    [CompilerGenerated]
    private sealed class _003CApplyRestoreBurnsNextFrame_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40037DC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40037DD")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40037DE")]
        [FieldOffset(Offset = "0x20")]
        public SpectatorBlindnessCameraEffectsController _003C_003E4__this;

        [Token(Token = "0x40037DF")]
        [FieldOffset(Offset = "0x28")]
        public float receivedTime;

        [Token(Token = "0x40037E0")]
        [FieldOffset(Offset = "0x30")]
        public SpectatorBlindnessCommandMessage.BurnEyesEntry[] burns;

        [Token(Token = "0x17000AF7")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60044D5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D5 token=0x60044D5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000AF8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60044D7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D7 token=0x60044D7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60044D2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CApplyRestoreBurnsNextFrame_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D2 token=0x60044D2 RVA=0x6C2010");
        }

        [Token(Token = "0x60044D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D3 token=0x60044D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60044D4")]
        [Address(RVA = "0x1D8F1F0", Offset = "0x1D8DBF0", VA = "0x181D8F1F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D4 token=0x60044D4 RVA=0x1D8F1F0");
        }

        [Token(Token = "0x60044D6")]
        [Address(RVA = "0x1D8F4A0", Offset = "0x1D8DEA0", VA = "0x181D8F4A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D6 token=0x60044D6 RVA=0x1D8F4A0");
        }
    }

    [Token(Token = "0x40037CF")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Stun> _stuns;

    [Token(Token = "0x40037D0")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Vector3> _appliedBurnPositions;

    [Token(Token = "0x40037D1")]
    [FieldOffset(Offset = "0x30")]
    private RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn _eyeBurn;

    [Token(Token = "0x40037D2")]
    [FieldOffset(Offset = "0x38")]
    private RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect _grenadeFlash;

    [Token(Token = "0x40037D3")]
    [FieldOffset(Offset = "0x40")]
    private DoubleVision _doubleVision;

    [Token(Token = "0x40037D4")]
    [FieldOffset(Offset = "0x48")]
    private float _maxDoubleScreen;

    [Token(Token = "0x40037D5")]
    [FieldOffset(Offset = "0x4C")]
    private bool _active;

    [Token(Token = "0x40037D6")]
    [FieldOffset(Offset = "0x50")]
    private Coroutine _deferredBurnsCoroutine;

    [Token(Token = "0x60044C5")]
    [Address(RVA = "0x1D8DC60", Offset = "0x1D8C660", VA = "0x181D8DC60")]
    public void Apply(ObservedPlayerView observedPlayer, SpectatorBlindnessState state, bool isLive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C5 token=0x60044C5 RVA=0x1D8DC60");
    }

    [Token(Token = "0x60044C6")]
    [Address(RVA = "0x1D8DCC0", Offset = "0x1D8C6C0", VA = "0x181D8DCC0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C6 token=0x60044C6 RVA=0x1D8DCC0");
    }

    [Token(Token = "0x60044C7")]
    [Address(RVA = "0x1D8DD40", Offset = "0x1D8C740", VA = "0x181D8DD40")]
    private void ApplyRestore(ObservedPlayerView observedPlayer, SpectatorBlindnessState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C7 token=0x60044C7 RVA=0x1D8DD40");
    }

    [Token(Token = "0x60044C8")]
    [Address(RVA = "0x1D8DF60", Offset = "0x1D8C960", VA = "0x181D8DF60")]
    private void ApplyLive(ObservedPlayerView observedPlayer, SpectatorBlindnessState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C8 token=0x60044C8 RVA=0x1D8DF60");
    }

    [Token(Token = "0x60044C9")]
    [Address(RVA = "0x1D8E290", Offset = "0x1D8CC90", VA = "0x181D8E290")]
    private void ReplaceStuns(ObservedPlayerView observedPlayer, SpectatorBlindnessState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C9 token=0x60044C9 RVA=0x1D8E290");
    }

    [Token(Token = "0x60044CA")]
    [Address(RVA = "0x1D8E500", Offset = "0x1D8CF00", VA = "0x181D8E500")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CA token=0x60044CA RVA=0x1D8E500");
    }

    [Token(Token = "0x60044CB")]
    [Address(RVA = "0x1D8E890", Offset = "0x1D8D290", VA = "0x181D8E890")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CB token=0x60044CB RVA=0x1D8E890");
    }

    [Token(Token = "0x60044CC")]
    [Address(RVA = "0x1D8EC60", Offset = "0x1D8D660", VA = "0x181D8EC60")]
    private void ClearEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CC token=0x60044CC RVA=0x1D8EC60");
    }

    [Token(Token = "0x60044CD")]
    [Address(RVA = "0x1D8EDA0", Offset = "0x1D8D7A0", VA = "0x181D8EDA0")]
    [IteratorStateMachine(typeof(_003CApplyRestoreBurnsNextFrame_003Ed__17))]
    private IEnumerator ApplyRestoreBurnsNextFrame(SpectatorBlindnessCommandMessage.BurnEyesEntry[] burns, float receivedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CD token=0x60044CD RVA=0x1D8EDA0");
    }

    [Token(Token = "0x60044CE")]
    [Address(RVA = "0x1D8EEC0", Offset = "0x1D8D8C0", VA = "0x181D8EEC0")]
    private bool IsBurnAlreadyApplied(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CE token=0x60044CE RVA=0x1D8EEC0");
    }

    [Token(Token = "0x60044CF")]
    [Address(RVA = "0x1D8EFC0", Offset = "0x1D8D9C0", VA = "0x181D8EFC0")]
    private static float CalculateStunStrength(Stun stun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044CF token=0x60044CF RVA=0x1D8EFC0");
    }

    [Token(Token = "0x60044D0")]
    [Address(RVA = "0x1D8F060", Offset = "0x1D8DA60", VA = "0x181D8F060")]
    public SpectatorBlindnessCameraEffectsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044D0 token=0x60044D0 RVA=0x1D8F060");
    }
}
