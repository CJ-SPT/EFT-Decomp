// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000301")]
[ExecuteAlways]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-1000)]
[AddComponentMenu("RenderStack/Details Collection Authoring Rs")]
public sealed class DetailsCollectionAuthoringRs : MonoBehaviour
{
    [Token(Token = "0x4001404")]
    [FieldOffset(Offset = "0x0")]
    private static DetailsCollectionAuthoringRs _current;

    [Token(Token = "0x4001405")]
    [FieldOffset(Offset = "0x8")]
    private static bool _duplicateReported;

    [Token(Token = "0x4001406")]
    [FieldOffset(Offset = "0x9")]
    private static bool _resolutionDirty;

    [Token(Token = "0x4001407")]
    [FieldOffset(Offset = "0x10")]
    private static DetailCollection _resolvedCollection;

    [Token(Token = "0x4001408")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DetailCollection _collection;

    [Token(Token = "0x170007AF")]
    public DetailCollection Collection
    {
        [Token(Token = "0x600143B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600143B nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._collection;
        }
    }

    [Token(Token = "0x170007B0")]
    public static DetailsCollectionAuthoringRs CurrentSource
    {
        [Token(Token = "0x600143C")]
        [Address(RVA = "0x4B97A50", Offset = "0x4B96450", VA = "0x184B97A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143C token=0x600143C RVA=0x4B97A50"); }
    }

    [Token(Token = "0x170007B1")]
    public static DetailCollection Current
    {
        [Token(Token = "0x600143D")]
        [Address(RVA = "0x4B97AA0", Offset = "0x4B964A0", VA = "0x184B97AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143D token=0x600143D RVA=0x4B97AA0"); }
    }

    [Token(Token = "0x170007B2")]
    public static bool HasCollection
    {
        [Token(Token = "0x600143E")]
        [Address(RVA = "0x4B97B00", Offset = "0x4B96500", VA = "0x184B97B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143E token=0x600143E RVA=0x4B97B00"); }
    }

    [Token(Token = "0x600143F")]
    [Address(RVA = "0x4B97C40", Offset = "0x4B96640", VA = "0x184B97C40")]
    static DetailsCollectionAuthoringRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143F token=0x600143F RVA=0x4B97C40");
    }

    [Token(Token = "0x6001440")]
    [Address(RVA = "0x4B97D40", Offset = "0x4B96740", VA = "0x184B97D40")]
    private static DetailsCollectionAuthoringRs ResolveCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001440 token=0x6001440 RVA=0x4B97D40");
    }

    [Token(Token = "0x6001441")]
    [Address(RVA = "0x4B97DE0", Offset = "0x4B967E0", VA = "0x184B97DE0")]
    private static void RefreshCurrent(bool notifyEditor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001441 token=0x6001441 RVA=0x4B97DE0");
    }

    [Token(Token = "0x6001442")]
    [Address(RVA = "0x4B982A0", Offset = "0x4B96CA0", VA = "0x184B982A0")]
    private static void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001442 token=0x6001442 RVA=0x4B982A0");
    }

    [Token(Token = "0x6001443")]
    [Address(RVA = "0x4B98300", Offset = "0x4B96D00", VA = "0x184B98300")]
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001443 token=0x6001443 RVA=0x4B98300");
    }

    [Token(Token = "0x6001444")]
    [Address(RVA = "0x4B983A0", Offset = "0x4B96DA0", VA = "0x184B983A0")]
    private static void OnSceneUnloaded(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001444 token=0x6001444 RVA=0x4B983A0");
    }

    [Token(Token = "0x6001445")]
    [Address(RVA = "0x4B98440", Offset = "0x4B96E40", VA = "0x184B98440")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001445 token=0x6001445 RVA=0x4B98440");
    }

    [Token(Token = "0x6001446")]
    [Address(RVA = "0x4B984E0", Offset = "0x4B96EE0", VA = "0x184B984E0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001446 token=0x6001446 RVA=0x4B984E0");
    }

    [Token(Token = "0x6001447")]
    [Address(RVA = "0x4B98580", Offset = "0x4B96F80", VA = "0x184B98580")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001447 token=0x6001447 RVA=0x4B98580");
    }

    [Token(Token = "0x6001448")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DetailsCollectionAuthoringRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001448 token=0x6001448 RVA=0x6C3700");
    }
}
