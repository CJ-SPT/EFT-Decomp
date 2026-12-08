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

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004153")]
public class ExplosionPropagationModel : IExplosionPropagationModel
{
    [Token(Token = "0x2004154")]
    public delegate bool OnColliderDetected(Collider collider, ComputableUnit unit);

    [Token(Token = "0x2004155")]
    [CompilerGenerated]
    private sealed class _003CStartPropagation_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401541A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401541B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401541C")]
        [FieldOffset(Offset = "0x20")]
        public ExplosionPropagationModel _003C_003E4__this;

        [Token(Token = "0x401541D")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 epicenter;

        [Token(Token = "0x401541E")]
        [FieldOffset(Offset = "0x34")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x17003E03")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018E71")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E71 token=0x6018E71 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003E04")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018E73")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E73 token=0x6018E73 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018E6E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStartPropagation_003Ed__43(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E6E token=0x6018E6E RVA=0x6C2010");
        }

        [Token(Token = "0x6018E6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E6F token=0x6018E6F RVA=0x6C2000");
        }

        [Token(Token = "0x6018E70")]
        [Address(RVA = "0x19CBBB0", Offset = "0x19CA5B0", VA = "0x1819CBBB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E70 token=0x6018E70 RVA=0x19CBBB0");
        }

        [Token(Token = "0x6018E72")]
        [Address(RVA = "0x19CC430", Offset = "0x19CAE30", VA = "0x1819CC430", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E72 token=0x6018E72 RVA=0x19CC430");
        }
    }

    [Token(Token = "0x4015403")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private IExplosionPropagationModel.OnColliderDetected m_OnColliderDetectedEvent;

    [Token(Token = "0x4015404")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IEnumerable<ComputableUnit>> m_OnNewCalcalateIterationEvent;

    [Token(Token = "0x4015405")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<IEnumerable<ComputableUnit>> m_CollectionUpdated;

    [Token(Token = "0x4015406")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnExplosionEndedEvent;

    [Token(Token = "0x4015407")]
    [FieldOffset(Offset = "0x30")]
    private readonly bool[,,] _normalizedSpaceGrid;

    [Token(Token = "0x4015408")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<ComputableUnit> _computableUnitsGrid;

    [Token(Token = "0x4015409")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<ComputableUnit> _computableUnitsGridFull;

    [Token(Token = "0x401540A")]
    [FieldOffset(Offset = "0x48")]
    private readonly ComputableUnit[] _randomInnerGrid;

    [Token(Token = "0x401540B")]
    [FieldOffset(Offset = "0x50")]
    private Func<float> _explosionRadiusGetter;

    [Token(Token = "0x401540C")]
    [FieldOffset(Offset = "0x58")]
    private Func<float> _explosionPropagationSpeed;

    [Token(Token = "0x401540D")]
    [FieldOffset(Offset = "0x60")]
    private Func<float> _unitSize;

    [Token(Token = "0x401540E")]
    [FieldOffset(Offset = "0x68")]
    private Func<ComputableUnitType> _unitType;

    [Token(Token = "0x401540F")]
    [FieldOffset(Offset = "0x70")]
    private readonly int _collidersCapacity;

    [Token(Token = "0x4015410")]
    [FieldOffset(Offset = "0x78")]
    private readonly Collider[] _colliders;

    [Token(Token = "0x4015411")]
    [FieldOffset(Offset = "0x80")]
    private int _halfSizeGrid;

    [Token(Token = "0x4015412")]
    [FieldOffset(Offset = "0x84")]
    private int _unitsCount;

    [Token(Token = "0x4015413")]
    [FieldOffset(Offset = "0x88")]
    private int _iterationsCount;

    [Token(Token = "0x4015414")]
    [FieldOffset(Offset = "0x8C")]
    private int _unitsCounter;

    [Token(Token = "0x4015415")]
    [FieldOffset(Offset = "0x90")]
    private int _iterationsCounter;

    [Token(Token = "0x4015416")]
    [FieldOffset(Offset = "0x94")]
    private int _unitsPerFrameCount;

    [Token(Token = "0x4015417")]
    [FieldOffset(Offset = "0x98")]
    private int _unitsPerFrameCounter;

    [Token(Token = "0x4015418")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Vector3Int[] _directions;

    [Token(Token = "0x4015419")]
    [FieldOffset(Offset = "0xA8")]
    private readonly Vector3Int[] _nonVerticalDirections;

    [Token(Token = "0x17003DFF")]
    private float _currenWeight
    {
        [Token(Token = "0x6018E57")]
        [Address(RVA = "0x19C9FA0", Offset = "0x19C89A0", VA = "0x1819C9FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E57 token=0x6018E57 RVA=0x19C9FA0"); }
    }

    [Token(Token = "0x17003E00")]
    public IEnumerable<ComputableUnit> ComputableUnits
    {
        [Token(Token = "0x6018E58")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E58 token=0x6018E58 RVA=0x72C150"); }
    }

    [Token(Token = "0x17003E01")]
    public IEnumerable<ComputableUnit> ComputableUnitsFull
    {
        [Token(Token = "0x6018E59")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E59 token=0x6018E59 RVA=0x7397A0"); }
    }

    [Token(Token = "0x17003E02")]
    public IEnumerable<ComputableUnit> RandomInnerGrid
    {
        [Token(Token = "0x6018E5A")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5A token=0x6018E5A RVA=0x718780"); }
    }

    [Token(Token = "0x14000508")]
    public event IExplosionPropagationModel.OnColliderDetected OnColliderDetectedEvent
    {
        [Token(Token = "0x6018E4F")]
        [Address(RVA = "0x19C97A0", Offset = "0x19C81A0", VA = "0x1819C97A0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E4F token=0x6018E4F RVA=0x19C97A0"); }
        [Token(Token = "0x6018E50")]
        [Address(RVA = "0x19C9890", Offset = "0x19C8290", VA = "0x1819C9890", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E50 token=0x6018E50 RVA=0x19C9890"); }
    }

    [Token(Token = "0x14000509")]
    public event Action<IEnumerable<ComputableUnit>> OnNewCalcalateIterationEvent
    {
        [Token(Token = "0x6018E51")]
        [Address(RVA = "0x19C9980", Offset = "0x19C8380", VA = "0x1819C9980")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E51 token=0x6018E51 RVA=0x19C9980"); }
        [Token(Token = "0x6018E52")]
        [Address(RVA = "0x19C9A90", Offset = "0x19C8490", VA = "0x1819C9A90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E52 token=0x6018E52 RVA=0x19C9A90"); }
    }

    [Token(Token = "0x1400050A")]
    public event Action<IEnumerable<ComputableUnit>> CollectionUpdated
    {
        [Token(Token = "0x6018E53")]
        [Address(RVA = "0x19C9BA0", Offset = "0x19C85A0", VA = "0x1819C9BA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E53 token=0x6018E53 RVA=0x19C9BA0"); }
        [Token(Token = "0x6018E54")]
        [Address(RVA = "0x19C9CB0", Offset = "0x19C86B0", VA = "0x1819C9CB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E54 token=0x6018E54 RVA=0x19C9CB0"); }
    }

    [Token(Token = "0x1400050B")]
    public event Action OnExplosionEndedEvent
    {
        [Token(Token = "0x6018E55")]
        [Address(RVA = "0x19C9DC0", Offset = "0x19C87C0", VA = "0x1819C9DC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E55 token=0x6018E55 RVA=0x19C9DC0"); }
        [Token(Token = "0x6018E56")]
        [Address(RVA = "0x19C9EB0", Offset = "0x19C88B0", VA = "0x1819C9EB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E56 token=0x6018E56 RVA=0x19C9EB0"); }
    }

    [Token(Token = "0x6018E5B")]
    [Address(RVA = "0x19C9FC0", Offset = "0x19C89C0", VA = "0x1819C9FC0")]
    public ExplosionPropagationModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5B token=0x6018E5B RVA=0x19C9FC0");
    }

    [Token(Token = "0x6018E5C")]
    [Address(RVA = "0x19CA980", Offset = "0x19C9380", VA = "0x1819CA980")]
    public void Initialize(
        Func<float> explosionRadiusGetter,
        Func<float> explosionPropagationSpeed,
        Func<float> unitSize,
        Func<ComputableUnitType> unitType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5C token=0x6018E5C RVA=0x19CA980");
    }

    [Token(Token = "0x6018E5D")]
    [Address(RVA = "0x19CAAD0", Offset = "0x19C94D0", VA = "0x1819CAAD0")]
    private void FormFirstGeneration(ComputableUnit epicenterUnit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5D token=0x6018E5D RVA=0x19CAAD0");
    }

    [Token(Token = "0x6018E5E")]
    [Address(RVA = "0x19CAE40", Offset = "0x19C9840", VA = "0x1819CAE40", Slot = "6")]
    [IteratorStateMachine(typeof(_003CStartPropagation_003Ed__43))]
    public IEnumerator StartPropagation(Vector3 epicenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5E token=0x6018E5E RVA=0x19CAE40");
    }

    [Token(Token = "0x6018E5F")]
    [Address(RVA = "0x19CAEF0", Offset = "0x19C98F0", VA = "0x1819CAEF0")]
    private void AddToNormilizeGrid(Vector3Int normalizePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E5F token=0x6018E5F RVA=0x19CAEF0");
    }

    [Token(Token = "0x6018E60")]
    [Address(RVA = "0x19CAF70", Offset = "0x19C9970", VA = "0x1819CAF70")]
    private bool CheckNormalizedGrid(Vector3Int normalizePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E60 token=0x6018E60 RVA=0x19CAF70");
    }

    [Token(Token = "0x6018E61")]
    [Address(RVA = "0x19CAFF0", Offset = "0x19C99F0", VA = "0x1819CAFF0")]
    private bool CheckIterationsCountReached()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E61 token=0x6018E61 RVA=0x19CAFF0");
    }

    [Token(Token = "0x6018E62")]
    [Address(RVA = "0x19CB000", Offset = "0x19C9A00", VA = "0x1819CB000")]
    private bool CheckUnitsPerFrameCountReached()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E62 token=0x6018E62 RVA=0x19CB000");
    }

    [Token(Token = "0x6018E63")]
    [Address(RVA = "0x19CB010", Offset = "0x19C9A10", VA = "0x1819CB010")]
    private bool CheckUnitsCountReached()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E63 token=0x6018E63 RVA=0x19CB010");
    }

    [Token(Token = "0x6018E64")]
    [Address(RVA = "0x19CB020", Offset = "0x19C9A20", VA = "0x1819CB020")]
    private int CalculateComputableUnitsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E64 token=0x6018E64 RVA=0x19CB020");
    }

    [Token(Token = "0x6018E65")]
    [Address(RVA = "0x19CB0B0", Offset = "0x19C9AB0", VA = "0x1819CB0B0")]
    private int CalculateCalculationPerFrameCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E65 token=0x6018E65 RVA=0x19CB0B0");
    }

    [Token(Token = "0x6018E66")]
    [Address(RVA = "0x19CB130", Offset = "0x19C9B30", VA = "0x1819CB130")]
    private bool CheckAbilityToExpand(ref ComputableUnit unit, out Vector3Int direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E66 token=0x6018E66 RVA=0x19CB130");
    }

    [Token(Token = "0x6018E67")]
    [Address(RVA = "0x19CB420", Offset = "0x19C9E20", VA = "0x1819CB420")]
    private void FormRandomInnerGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E67 token=0x6018E67 RVA=0x19CB420");
    }

    [Token(Token = "0x6018E68")]
    [Address(RVA = "0x19CB560", Offset = "0x19C9F60", VA = "0x1819CB560")]
    private void HandleCollisions(ref ComputableUnit unit, out bool? canExpand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E68 token=0x6018E68 RVA=0x19CB560");
    }

    [Token(Token = "0x6018E69")]
    [Address(RVA = "0x19CB970", Offset = "0x19CA370", VA = "0x1819CB970")]
    private void ClearCollidersArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E69 token=0x6018E69 RVA=0x19CB970");
    }
}
