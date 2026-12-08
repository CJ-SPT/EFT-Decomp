// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BB8")]
public class LightKeeperEyesBlinking : MonoBehaviour
{
    [Token(Token = "0x2000BB9")]
    [CompilerGenerated]
    private sealed class _003CBlinkingCoroutine_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400463B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400463C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400463D")]
        [FieldOffset(Offset = "0x20")]
        public LightKeeperEyesBlinking _003C_003E4__this;

        [Token(Token = "0x400463E")]
        [FieldOffset(Offset = "0x28")]
        private float _003CblinkTime_003E5__2;

        [Token(Token = "0x400463F")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CnormalizedTime_003E5__3;

        [Token(Token = "0x4004640")]
        [FieldOffset(Offset = "0x30")]
        private float _003CupLeftBlendShapeStartValue_003E5__4;

        [Token(Token = "0x4004641")]
        [FieldOffset(Offset = "0x34")]
        private float _003CupRightBlendShapeStartValue_003E5__5;

        [Token(Token = "0x4004642")]
        [FieldOffset(Offset = "0x38")]
        private float _003CleftEyeMulti_003E5__6;

        [Token(Token = "0x4004643")]
        [FieldOffset(Offset = "0x3C")]
        private float _003CrightEyeMulti_003E5__7;

        [Token(Token = "0x4004644")]
        [FieldOffset(Offset = "0x40")]
        private float _003CgrowingNormalizedTime_003E5__8;

        [Token(Token = "0x17000CD2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005308")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005308 token=0x6005308 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CD3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600530A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600530A token=0x600530A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005305")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CBlinkingCoroutine_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005305 token=0x6005305 RVA=0x6C2010");
        }

        [Token(Token = "0x6005306")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005306 token=0x6005306 RVA=0x6C2000");
        }

        [Token(Token = "0x6005307")]
        [Address(RVA = "0x1EB3A40", Offset = "0x1EB2440", VA = "0x181EB3A40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005307 token=0x6005307 RVA=0x1EB3A40");
        }

        [Token(Token = "0x6005309")]
        [Address(RVA = "0x1EB4160", Offset = "0x1EB2B60", VA = "0x181EB4160", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005309 token=0x6005309 RVA=0x1EB4160");
        }
    }

    [Token(Token = "0x400462E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SkinnedMeshRenderer _headMesh;

    [Token(Token = "0x400462F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private LightKeeperEyeTargetFollower _eyeTargetFollower;

    [Token(Token = "0x4004630")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float minDelayBetweenBlinking;

    [Token(Token = "0x4004631")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float maxDelayBetweenBlinking;

    [Token(Token = "0x4004632")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float minBlinkTime;

    [Token(Token = "0x4004633")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float maxBlinkTime;

    [Token(Token = "0x4004634")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float minTimeForClosedEyes;

    [Token(Token = "0x4004635")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float maxTimeForClosedEyes;

    [Token(Token = "0x4004636")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private string leftEyeBlinkShape;

    [Token(Token = "0x4004637")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string rightEyeBlinkShape;

    [Token(Token = "0x4004638")]
    [FieldOffset(Offset = "0x58")]
    private Dictionary<string, int> blendShapeNamesWithIDs;

    [Token(Token = "0x4004639")]
    [FieldOffset(Offset = "0x60")]
    private Coroutine _blinkingCoroutine;

    [Token(Token = "0x400463A")]
    [FieldOffset(Offset = "0x68")]
    private WaitForSeconds wfs;

    [Token(Token = "0x6005301")]
    [Address(RVA = "0x1EB3460", Offset = "0x1EB1E60", VA = "0x181EB3460")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005301 token=0x6005301 RVA=0x1EB3460");
    }

    [Token(Token = "0x6005302")]
    [Address(RVA = "0x122F590", Offset = "0x122DF90", VA = "0x18122F590")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005302 token=0x6005302 RVA=0x122F590");
    }

    [Token(Token = "0x6005303")]
    [Address(RVA = "0x1EB3830", Offset = "0x1EB2230", VA = "0x181EB3830")]
    [IteratorStateMachine(typeof(_003CBlinkingCoroutine_003Ed__15))]
    private IEnumerator BlinkingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005303 token=0x6005303 RVA=0x1EB3830");
    }

    [Token(Token = "0x6005304")]
    [Address(RVA = "0x1EB38D0", Offset = "0x1EB22D0", VA = "0x181EB38D0")]
    public LightKeeperEyesBlinking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005304 token=0x6005304 RVA=0x1EB38D0");
    }
}
