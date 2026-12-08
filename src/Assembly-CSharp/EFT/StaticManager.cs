// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D5B")]
[ExecuteInEditMode]
public class StaticManager : MonoBehaviour
{
    [Token(Token = "0x400AC03")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_StaticUpdate;

    [Token(Token = "0x400AC04")]
    [FieldOffset(Offset = "0x28")]
    public TimerManager TimerManager;

    [Token(Token = "0x400AC05")]
    [FieldOffset(Offset = "0x0")]
    private static StaticManager _instance;

    [Token(Token = "0x400AC06")]
    [FieldOffset(Offset = "0x8")]
    private static bool _isInitialized;

    [Token(Token = "0x17001CD2")]
    public static StaticManager Instance
    {
        [Token(Token = "0x600C11A")]
        [Address(RVA = "0x96BB00", Offset = "0x96A500", VA = "0x18096BB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11A token=0x600C11A RVA=0x96BB00"); }
    }

    [Token(Token = "0x14000243")]
    public event Action StaticUpdate
    {
        [Token(Token = "0x600C118")]
        [Address(RVA = "0x96B920", Offset = "0x96A320", VA = "0x18096B920")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C118 token=0x600C118 RVA=0x96B920"); }
        [Token(Token = "0x600C119")]
        [Address(RVA = "0x96BA10", Offset = "0x96A410", VA = "0x18096BA10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C119 token=0x600C119 RVA=0x96BA10"); }
    }

    [Token(Token = "0x600C11B")]
    [Address(RVA = "0x96BE80", Offset = "0x96A880", VA = "0x18096BE80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11B token=0x600C11B RVA=0x96BE80");
    }

    [Token(Token = "0x600C11C")]
    [Address(RVA = "0x96C1D0", Offset = "0x96ABD0", VA = "0x18096C1D0")]
    public static Coroutine BeginCoroutine(IEnumerator routine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11C token=0x600C11C RVA=0x96C1D0");
    }

    [Token(Token = "0x600C11D")]
    [Address(RVA = "0x96C200", Offset = "0x96AC00", VA = "0x18096C200")]
    public static void KillCoroutine([CanBeNull] Coroutine routine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11D token=0x600C11D RVA=0x96C200");
    }

    [Token(Token = "0x600C11E")]
    [Address(RVA = "0x96C240", Offset = "0x96AC40", VA = "0x18096C240")]
    public static void KillCoroutine([CanBeNull] ref Coroutine routine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11E token=0x600C11E RVA=0x96C240");
    }

    [Token(Token = "0x600C11F")]
    [Address(RVA = "0x96C2C0", Offset = "0x96ACC0", VA = "0x18096C2C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C11F token=0x600C11F RVA=0x96C2C0");
    }

    [Token(Token = "0x600C120")]
    [Address(RVA = "0x96C440", Offset = "0x96AE40", VA = "0x18096C440")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C120 token=0x600C120 RVA=0x96C440");
    }

    [Token(Token = "0x600C121")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public StaticManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C121 token=0x600C121 RVA=0x6C3700");
    }
}
