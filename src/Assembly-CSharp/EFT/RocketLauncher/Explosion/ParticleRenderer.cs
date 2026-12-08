// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.RshgExplosionStructure;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004151")]
public class ParticleRenderer
{
    [Token(Token = "0x2004152")]
    [CompilerGenerated]
    private sealed class _003CExecute_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40153FD")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40153FE")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40153FF")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 center;

        [Token(Token = "0x4015400")]
        [FieldOffset(Offset = "0x30")]
        public ParticleRenderer _003C_003E4__this;

        [Token(Token = "0x4015401")]
        [FieldOffset(Offset = "0x38")]
        public IEnumerable<ComputableUnit> edge;

        [Token(Token = "0x4015402")]
        [FieldOffset(Offset = "0x40")]
        public IEnumerable<ComputableUnit> randomGrid;

        [Token(Token = "0x17003DFD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018E4C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4C token=0x6018E4C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DFE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018E4E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4E token=0x6018E4E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018E49")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExecute_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E49 token=0x6018E49 RVA=0x6C2010");
        }

        [Token(Token = "0x6018E4A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4A token=0x6018E4A RVA=0x6C2000");
        }

        [Token(Token = "0x6018E4B")]
        [Address(RVA = "0x19C94A0", Offset = "0x19C7EA0", VA = "0x1819C94A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4B token=0x6018E4B RVA=0x19C94A0");
        }

        [Token(Token = "0x6018E4D")]
        [Address(RVA = "0x19C9760", Offset = "0x19C8160", VA = "0x1819C9760", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4D token=0x6018E4D RVA=0x19C9760");
        }
    }

    [Token(Token = "0x40153FA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<Vector3> _edgeCache;

    [Token(Token = "0x40153FB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<Vector3> _gridCache;

    [Token(Token = "0x40153FC")]
    [FieldOffset(Offset = "0x10")]
    private readonly IRshgExplosion _explosion;

    [Token(Token = "0x6018E42")]
    [Address(RVA = "0x19C8B80", Offset = "0x19C7580", VA = "0x1819C8B80")]
    public ParticleRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E42 token=0x6018E42 RVA=0x19C8B80");
    }

    [Token(Token = "0x6018E43")]
    [Address(RVA = "0x19C8C10", Offset = "0x19C7610", VA = "0x1819C8C10")]
    public void Initialize(IVisualSettings settings, Gradient gradient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E43 token=0x6018E43 RVA=0x19C8C10");
    }

    [Token(Token = "0x6018E44")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E44 token=0x6018E44 RVA=0x6C2000");
    }

    [Token(Token = "0x6018E45")]
    [Address(RVA = "0x19C8D50", Offset = "0x19C7750", VA = "0x1819C8D50")]
    public void DrawEdge(IEnumerable<ComputableUnit> edge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E45 token=0x6018E45 RVA=0x19C8D50");
    }

    [Token(Token = "0x6018E46")]
    [Address(RVA = "0x19C8E10", Offset = "0x19C7810", VA = "0x1819C8E10")]
    [IteratorStateMachine(typeof(_003CExecute_003Ed__7))]
    public IEnumerator Execute(IEnumerable<ComputableUnit> edge, IEnumerable<ComputableUnit> randomGrid, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E46 token=0x6018E46 RVA=0x19C8E10");
    }

    [Token(Token = "0x6018E47")]
    [Address(RVA = "0x19C8F90", Offset = "0x19C7990", VA = "0x1819C8F90")]
    private static void CastCollection(IEnumerable<ComputableUnit> source, List<Vector3> destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E47 token=0x6018E47 RVA=0x19C8F90");
    }

    [Token(Token = "0x6018E48")]
    [Address(RVA = "0x19C9250", Offset = "0x19C7C50", VA = "0x1819C9250")]
    static ParticleRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E48 token=0x6018E48 RVA=0x19C9250");
    }
}
