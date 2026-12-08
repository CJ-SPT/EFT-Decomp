// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000102")]
public class AICoreAgent<T> : AICoreAgentBase
{
    [Token(Token = "0x2000103")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x400066C")]
        [FieldOffset(Offset = "0x0")]
        public AICoreActionResult<T, CoreActionResultParams>? nodeToUse;

        [Token(Token = "0x400066D")]
        [FieldOffset(Offset = "0x0")]
        public AICoreAgent<T> _003C_003E4__this;

        [Token(Token = "0x600067E")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067E token=0x600067E RVA=unavailable");
        }

        [Token(Token = "0x600067F")]
        internal void _003CUpdate_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067F token=0x600067F RVA=unavailable");
        }
    }

    [Token(Token = "0x2000104")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_1
    {
        [Token(Token = "0x400066E")]
        [FieldOffset(Offset = "0x0")]
        public AICoreNode node;

        [Token(Token = "0x400066F")]
        [FieldOffset(Offset = "0x0")]
        public T type;

        [Token(Token = "0x4000670")]
        [FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6000680")]
        public _003C_003Ec__DisplayClass14_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000680 token=0x6000680 RVA=unavailable");
        }

        [Token(Token = "0x6000681")]
        internal void _003CUpdate_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000681 token=0x6000681 RVA=unavailable");
        }

        [Token(Token = "0x6000682")]
        internal void _003CUpdate_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000682 token=0x6000682 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000662")]
    [FieldOffset(Offset = "0x0")]
    private Dictionary<T, AICoreNode> _nodesDictionary;

    [Token(Token = "0x4000663")]
    [FieldOffset(Offset = "0x0")]
    private AICoreStrategy<T> _strategy;

    [Token(Token = "0x4000664")]
    [FieldOffset(Offset = "0x0")]
    private AICoreActionResult<T, CoreActionResultParams> _lastResult;

    [Token(Token = "0x4000665")]
    [FieldOffset(Offset = "0x0")]
    private string _handlerInfo;

    [Token(Token = "0x4000666")]
    [FieldOffset(Offset = "0x0")]
    private readonly GameObject _monoBehObject;

    [Token(Token = "0x4000667")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _haveObject;

    [Token(Token = "0x4000668")]
    [FieldOffset(Offset = "0x0")]
    private AICoreLayer<T> _lastActiveLayer;

    [Token(Token = "0x4000669")]
    [FieldOffset(Offset = "0x0")]
    private readonly AICoreController _aiCoreController;

    [Token(Token = "0x400066A")]
    [FieldOffset(Offset = "0x0")]
    private Func<T, AICoreNode> _lazyGetter;

    [Token(Token = "0x400066B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _stepMeasureSw;

    [Token(Token = "0x600066C")]
    public AICoreAgent(
        AICoreController aiCoreController,
        AICoreStrategy<T> strategy,
        Dictionary<T, AICoreNode> nodesDictionary,
        GameObject monoBehObject,
        string name,
        Func<T, AICoreNode> lazyGetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066C token=0x600066C RVA=unavailable");
    }

    [Token(Token = "0x600066D")]
    private void OnStartCurDecision(AICoreActionResult<T, CoreActionResultParams> obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066D token=0x600066D RVA=unavailable");
    }

    [Token(Token = "0x600066E")]
    public override string GetCustomData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066E token=0x600066E RVA=unavailable");
    }

    [Token(Token = "0x600066F")]
    public AICoreActionResult<T, CoreActionResultParams> LastResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066F token=0x600066F RVA=unavailable");
    }

    [Token(Token = "0x6000670")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000670 token=0x6000670 RVA=unavailable");
    }

    [Token(Token = "0x6000671")]
    private void UpdateCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000671 token=0x6000671 RVA=unavailable");
    }

    [Token(Token = "0x6000672")]
    private void MeasureStep(string stepName, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000672 token=0x6000672 RVA=unavailable");
    }

    [Token(Token = "0x6000673")]
    public override void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000673 token=0x6000673 RVA=unavailable");
    }

    [Token(Token = "0x6000674")]
    public string GetActiveNodeName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000674 token=0x6000674 RVA=unavailable");
    }

    [Token(Token = "0x6000675")]
    public string GetActiveNodeReason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000675 token=0x6000675 RVA=unavailable");
    }

    [Token(Token = "0x6000676")]
    private void OnLayerChangedTo(AICoreLayer<T> obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000676 token=0x6000676 RVA=unavailable");
    }

    [Token(Token = "0x6000677")]
    public void Deactivate(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000677 token=0x6000677 RVA=unavailable");
    }

    [Token(Token = "0x6000678")]
    private void Unsubscribe(AICoreLayer<T> lastActiveLayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000678 token=0x6000678 RVA=unavailable");
    }

    [Token(Token = "0x6000679")]
    private void Subscribe(AICoreLayer<T> lastActiveLayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000679 token=0x6000679 RVA=unavailable");
    }

    [Token(Token = "0x600067A")]
    private void OnEndCurDecision(AICoreActionEnd obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067A token=0x600067A RVA=unavailable");
    }

    [Token(Token = "0x600067B")]
    private void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067B token=0x600067B RVA=unavailable");
    }

    [Token(Token = "0x600067C")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067C token=0x600067C RVA=unavailable");
    }

    [Token(Token = "0x600067D")]
    static AICoreAgent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600067D token=0x600067D RVA=unavailable");
    }
}
