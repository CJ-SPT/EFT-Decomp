// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001660")]
public class CharItemEffectController : MonoBehaviour
{
    [Token(Token = "0x4008632")]
    [FieldOffset(Offset = "0x20")]
    private List<ChartItemEffect> mEffects;

    [Token(Token = "0x4008633")]
    [FieldOffset(Offset = "0x28")]
    private Transform mParent;

    [Token(Token = "0x4008634")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool WorkOnParent__BackingField;

    [Token(Token = "0x4008635")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool InitialScale__BackingField;

    [Token(Token = "0x4008636")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 mInitialScale;

    [Token(Token = "0x17001520")]
    internal bool WorkOnParent
    {
        [Token(Token = "0x600902B")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600902B nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WorkOnParent__BackingField;
        }
        [Token(Token = "0x600902C")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600902C nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WorkOnParent__BackingField = value;
        }
    }

    [Token(Token = "0x17001521")]
    internal bool InitialScale
    {
        [Token(Token = "0x600902D")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600902D nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialScale__BackingField;
        }
        [Token(Token = "0x600902E")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600902E nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InitialScale__BackingField = value;
        }
    }

    [Token(Token = "0x17001522")]
    protected Transform Parent
    {
        [Token(Token = "0x600902F")]
        [Address(RVA = "0x249F060", Offset = "0x249DA60", VA = "0x18249F060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600902F token=0x600902F RVA=0x249F060"); }
    }

    [Token(Token = "0x6009030")]
    [Address(RVA = "0x249F1A0", Offset = "0x249DBA0", VA = "0x18249F1A0")]
    public CharItemEffectController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009030 token=0x6009030 RVA=0x249F1A0");
    }

    [Token(Token = "0x6009031")]
    [Address(RVA = "0x249F2A0", Offset = "0x249DCA0", VA = "0x18249F2A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009031 token=0x6009031 RVA=0x249F2A0");
    }

    [Token(Token = "0x6009032")]
    [Address(RVA = "0x249F2A0", Offset = "0x249DCA0", VA = "0x18249F2A0")]
    private void OnTransformParentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009032 token=0x6009032 RVA=0x249F2A0");
    }

    [Token(Token = "0x6009033")]
    [Address(RVA = "0x249F380", Offset = "0x249DD80", VA = "0x18249F380")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009033 token=0x6009033 RVA=0x249F380");
    }

    [Token(Token = "0x6009034")]
    [Address(RVA = "0x249FA10", Offset = "0x249E410", VA = "0x18249FA10")]
    public void Unregister(ChartItemEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009034 token=0x6009034 RVA=0x249FA10");
    }

    [Token(Token = "0x6009035")]
    [Address(RVA = "0x249FAA0", Offset = "0x249E4A0", VA = "0x18249FAA0")]
    public void Register(ChartItemEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009035 token=0x6009035 RVA=0x249FAA0");
    }
}
