// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.StreamingAnimatorSystem;

[Token(Token = "0x2002803")]
[RequireComponent(typeof(Animator))]
public class StreamingAnimator : MonoBehaviour, IStreamingAnimator
{
    [Token(Token = "0x400E00C")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public List<string> StreamingParameters;

    [Token(Token = "0x400E00D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Animator _recipientAnimator;

    [Token(Token = "0x400E00E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private IAnimator _donorAnimator;

    [Token(Token = "0x400E00F")]
    [FieldOffset(Offset = "0x38")]
    private float _cachedTime;

    [Token(Token = "0x400E010")]
    [FieldOffset(Offset = "0x3C")]
    private AnimatorStateInfo? _cachedStateInfo;

    [Token(Token = "0x400E011")]
    [FieldOffset(Offset = "0x68")]
    private HashSet<int> _streamingParamsHashset;

    [Token(Token = "0x17002480")]
    public AnimatorControllerParameter[] RecipientParameters
    {
        [Token(Token = "0x600F9F1")]
        [Address(RVA = "0xE74C90", Offset = "0xE73690", VA = "0x180E74C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F1 token=0x600F9F1 RVA=0xE74C90"); }
    }

    [Token(Token = "0x17002481")]
    public RuntimeAnimatorController RecipientController
    {
        [Token(Token = "0x600F9F2")]
        [Address(RVA = "0xE74D30", Offset = "0xE73730", VA = "0x180E74D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F2 token=0x600F9F2 RVA=0xE74D30"); }
    }

    [Token(Token = "0x17002482")]
    public IEventBehaviour[] EventBehaviours
    {
        [Token(Token = "0x600F9F3")]
        [Address(RVA = "0xE74D50", Offset = "0xE73750", VA = "0x180E74D50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F3 token=0x600F9F3 RVA=0xE74D50"); }
    }

    [Token(Token = "0x600F9F4")]
    [Address(RVA = "0xE74E60", Offset = "0xE73860", VA = "0x180E74E60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F4 token=0x600F9F4 RVA=0xE74E60");
    }

    [Token(Token = "0x600F9F5")]
    [Address(RVA = "0xE74F50", Offset = "0xE73950", VA = "0x180E74F50")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F5 token=0x600F9F5 RVA=0xE74F50");
    }

    [Token(Token = "0x600F9F6")]
    [Address(RVA = "0xE750E0", Offset = "0xE73AE0", VA = "0x180E750E0", Slot = "5")]
    public void SetDonorAnimator(IAnimator weaponAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F6 token=0x600F9F6 RVA=0xE750E0");
    }

    [Token(Token = "0x600F9F7")]
    [Address(RVA = "0xE75160", Offset = "0xE73B60", VA = "0x180E75160", Slot = "6")]
    public void ClearData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F7 token=0x600F9F7 RVA=0xE75160");
    }

    [Token(Token = "0x600F9F8")]
    [Address(RVA = "0xE75250", Offset = "0xE73C50", VA = "0x180E75250")]
    private void InitHashSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F8 token=0x600F9F8 RVA=0xE75250");
    }

    [Token(Token = "0x600F9F9")]
    [Address(RVA = "0xE75460", Offset = "0xE73E60", VA = "0x180E75460")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9F9 token=0x600F9F9 RVA=0xE75460");
    }

    [Token(Token = "0x600F9FA")]
    [Address(RVA = "0xE75620", Offset = "0xE74020", VA = "0x180E75620")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FA token=0x600F9FA RVA=0xE75620");
    }

    [Token(Token = "0x600F9FB")]
    [Address(RVA = "0xE757E0", Offset = "0xE741E0", VA = "0x180E757E0")]
    private bool CanSetParam(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FB token=0x600F9FB RVA=0xE757E0");
    }

    [Token(Token = "0x600F9FC")]
    [Address(RVA = "0xE75840", Offset = "0xE74240", VA = "0x180E75840")]
    private void SetBool(int hash, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FC token=0x600F9FC RVA=0xE75840");
    }

    [Token(Token = "0x600F9FD")]
    [Address(RVA = "0xE758D0", Offset = "0xE742D0", VA = "0x180E758D0")]
    private void SetInteger(int hash, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FD token=0x600F9FD RVA=0xE758D0");
    }

    [Token(Token = "0x600F9FE")]
    [Address(RVA = "0xE75950", Offset = "0xE74350", VA = "0x180E75950")]
    private void SetFloat(int hash, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FE token=0x600F9FE RVA=0xE75950");
    }

    [Token(Token = "0x600F9FF")]
    [Address(RVA = "0xE759D0", Offset = "0xE743D0", VA = "0x180E759D0")]
    private void SetTrigger(int hash, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9FF token=0x600F9FF RVA=0xE759D0");
    }

    [Token(Token = "0x600FA00")]
    [Address(RVA = "0xE75A70", Offset = "0xE74470", VA = "0x180E75A70")]
    public StreamingAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA00 token=0x600FA00 RVA=0xE75A70");
    }
}
