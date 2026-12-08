// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B26")]
public class SkillContainer<TSkillView> : UIElement
    where TSkillView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003B27")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401314A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401314B")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Skill, int> _003C_003E9__3_4;

        [Token(Token = "0x401314C")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Skill, DateTime> _003C_003E9__3_5;

        [Token(Token = "0x601684A")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684A token=0x601684A RVA=unavailable");
        }

        [Token(Token = "0x601684B")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684B token=0x601684B RVA=unavailable");
        }

        [Token(Token = "0x601684C")]
        internal int _003CShow_003Eb__3_4(Skill skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684C token=0x601684C RVA=unavailable");
        }

        [Token(Token = "0x601684D")]
        internal DateTime _003CShow_003Eb__3_5(Skill skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684D token=0x601684D RVA=unavailable");
        }
    }

    [Token(Token = "0x2003B28")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x401314D")]
        [FieldOffset(Offset = "0x0")]
        public SkillContainer<TSkillView> _003C_003E4__this;

        [Token(Token = "0x401314E")]
        [FieldOffset(Offset = "0x0")]
        public AsyncViewList<Skill, TSkillView> skillPanels;

        [Token(Token = "0x401314F")]
        [FieldOffset(Offset = "0x0")]
        public SkillManager skillManager;

        [Token(Token = "0x4013150")]
        [FieldOffset(Offset = "0x0")]
        public DropDownBox filterMethod;

        [Token(Token = "0x4013151")]
        [FieldOffset(Offset = "0x0")]
        public Func<Skill, bool> _003C_003E9__6;

        [Token(Token = "0x601684E")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684E token=0x601684E RVA=unavailable");
        }

        [Token(Token = "0x601684F")]
        internal TSkillView _003CShow_003Eb__0(Skill _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601684F token=0x601684F RVA=unavailable");
        }

        [Token(Token = "0x6016850")]
        internal Transform _003CShow_003Eb__1(Skill _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016850 token=0x6016850 RVA=unavailable");
        }

        [Token(Token = "0x6016851")]
        internal void _003CShow_003Eb__2(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016851 token=0x6016851 RVA=unavailable");
        }

        [Token(Token = "0x6016852")]
        internal void _003CShow_003Eb__3(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016852 token=0x6016852 RVA=unavailable");
        }

        [Token(Token = "0x6016853")]
        internal bool _003CShow_003Eb__6(Skill skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016853 token=0x6016853 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013147")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Transform _skillsContainer;

    [Token(Token = "0x4013148")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TSkillView _skillViewTemplate;

    [Token(Token = "0x4013149")]
    [FieldOffset(Offset = "0x0")]
    private UiElementPool<TSkillView> _pool;

    [Token(Token = "0x6016848")]
    protected void Show(SkillManager skillManager, DropDownBox sortMethod, DropDownBox filterMethod, Action<Skill, TSkillView> showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016848 token=0x6016848 RVA=unavailable");
    }

    [Token(Token = "0x6016849")]
    public SkillContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016849 token=0x6016849 RVA=unavailable");
    }
}
