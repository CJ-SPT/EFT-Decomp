// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EC8")]
public class InteractionAgent
{
    [Serializable]
    [Token(Token = "0x2000EC9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005BC8")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005BC9")]
        [FieldOffset(Offset = "0x8")]
        public static Action<bool> _003C_003E9__12_0;

        [Token(Token = "0x600645A")]
        [Address(RVA = "0x2082400", Offset = "0x2080E00", VA = "0x182082400")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645A token=0x600645A RVA=0x2082400");
        }

        [Token(Token = "0x600645B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645B token=0x600645B RVA=0x6C2000");
        }

        [Token(Token = "0x600645C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__12_0(bool b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600645C token=0x600645C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4005BC1")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool SomethingClosely__BackingField;

    [Token(Token = "0x4005BC2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<bool> m_OnChangeCloseness;

    [Token(Token = "0x4005BC3")]
    [FieldOffset(Offset = "0x20")]
    private Transform _transform;

    [Token(Token = "0x4005BC4")]
    [FieldOffset(Offset = "0x28")]
    private int _lastHash;

    [Token(Token = "0x4005BC5")]
    [FieldOffset(Offset = "0x2C")]
    private float _radius;

    [Token(Token = "0x4005BC6")]
    [FieldOffset(Offset = "0x30")]
    private IntVec2[] _shifts;

    [Token(Token = "0x4005BC7")]
    [FieldOffset(Offset = "0x38")]
    private LinkedList<InteractionReciver> _recivers;

    [Token(Token = "0x17000F78")]
    public bool SomethingClosely
    {
        [Token(Token = "0x6006453")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006453 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SomethingClosely__BackingField;
        }
        [Token(Token = "0x6006454")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006454 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SomethingClosely__BackingField = value;
        }
    }

    [Token(Token = "0x1400011B")]
    public event Action<bool> OnChangeCloseness
    {
        [Token(Token = "0x6006455")]
        [Address(RVA = "0x20815E0", Offset = "0x207FFE0", VA = "0x1820815E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006455 token=0x6006455 RVA=0x20815E0"); }
        [Token(Token = "0x6006456")]
        [Address(RVA = "0x20816F0", Offset = "0x20800F0", VA = "0x1820816F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006456 token=0x6006456 RVA=0x20816F0"); }
    }

    [Token(Token = "0x6006457")]
    [Address(RVA = "0x2081800", Offset = "0x2080200", VA = "0x182081800")]
    public InteractionAgent(Transform transform, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006457 token=0x6006457 RVA=0x2081800");
    }

    [Token(Token = "0x6006458")]
    [Address(RVA = "0x2081C60", Offset = "0x2080660", VA = "0x182081C60")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006458 token=0x6006458 RVA=0x2081C60");
    }

    [Token(Token = "0x6006459")]
    [Address(RVA = "0x2082280", Offset = "0x2080C80", VA = "0x182082280")]
    private IntVec2[] GetShifts(float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006459 token=0x6006459 RVA=0x2082280");
    }
}
