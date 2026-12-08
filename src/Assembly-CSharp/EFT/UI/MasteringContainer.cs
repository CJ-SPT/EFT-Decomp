// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI;

[Token(Token = "0x2003AE3")]
public class MasteringContainer<TSkillView> : UIElement
    where TSkillView : IUIView
{
    [Serializable]
    [Token(Token = "0x2003AE4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013015")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013016")]
        [FieldOffset(Offset = "0x0")]
        public static Func<KeyValuePair<string, Mastering>, KeyValuePair<string, Mastering>> _003C_003E9__2_4;

        [Token(Token = "0x4013017")]
        [FieldOffset(Offset = "0x0")]
        public static Func<KeyValuePair<string, Mastering>, DateTime> _003C_003E9__2_5;

        [Token(Token = "0x6016749")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016749 token=0x6016749 RVA=unavailable");
        }

        [Token(Token = "0x601674A")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674A token=0x601674A RVA=unavailable");
        }

        [Token(Token = "0x601674B")]
        internal KeyValuePair<string, Mastering> _003CShow_003Eb__2_4(KeyValuePair<string, Mastering> skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674B token=0x601674B RVA=unavailable");
        }

        [Token(Token = "0x601674C")]
        internal DateTime _003CShow_003Eb__2_5(KeyValuePair<string, Mastering> skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674C token=0x601674C RVA=unavailable");
        }
    }

    [Token(Token = "0x2003AE5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x4013018")]
        [FieldOffset(Offset = "0x0")]
        public AsyncViewList<KeyValuePair<string, Mastering>, TSkillView> skillPanels;

        [Token(Token = "0x4013019")]
        [FieldOffset(Offset = "0x0")]
        public KeyValuePair<string, Mastering>[] skills;

        [Token(Token = "0x401301A")]
        [FieldOffset(Offset = "0x0")]
        public DropDownBox filterMethod;

        [Token(Token = "0x401301B")]
        [FieldOffset(Offset = "0x0")]
        public TMP_InputField inputField;

        [Token(Token = "0x401301C")]
        [FieldOffset(Offset = "0x0")]
        public UnityAction<string> onSearchChanged;

        [Token(Token = "0x601674D")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674D token=0x601674D RVA=unavailable");
        }

        [Token(Token = "0x601674E")]
        internal void _003CShow_003Eb__0(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674E token=0x601674E RVA=unavailable");
        }

        [Token(Token = "0x601674F")]
        internal void _003CShow_003Eg__ApplyFilter_007C1(string weaponName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601674F token=0x601674F RVA=unavailable");
        }

        [Token(Token = "0x6016750")]
        internal void _003CShow_003Eb__2(int _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016750 token=0x6016750 RVA=unavailable");
        }

        [Token(Token = "0x6016751")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016751 token=0x6016751 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003AE6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_1
    {
        [Token(Token = "0x401301D")]
        [FieldOffset(Offset = "0x0")]
        public string weaponType;

        [Token(Token = "0x401301E")]
        [FieldOffset(Offset = "0x0")]
        public string weaponName;

        [Token(Token = "0x6016752")]
        public _003C_003Ec__DisplayClass2_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016752 token=0x6016752 RVA=unavailable");
        }

        [Token(Token = "0x6016753")]
        internal bool _003CShow_003Eb__6(KeyValuePair<string, Mastering> skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016753 token=0x6016753 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013013")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Transform _skillsContainer;

    [Token(Token = "0x4013014")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TSkillView _skillViewTemplate;

    [Token(Token = "0x6016744")]
    protected void Show(
        KeyValuePair<string, Mastering>[] skills,
        DropDownBox sortMethod,
        DropDownBox filterMethod,
        TMP_InputField inputField,
        InventoryController inventoryController,
        Action<KeyValuePair<string, Mastering>, TSkillView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016744 token=0x6016744 RVA=unavailable");
    }

    [Token(Token = "0x6016745")]
    private static bool AcceptableFilter(KeyValuePair<string, Mastering> skill, string weaponType, string weaponName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016745 token=0x6016745 RVA=unavailable");
    }

    [Token(Token = "0x6016746")]
    private static bool AcceptableWeaponType(KeyValuePair<string, Mastering> skill, string weaponType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016746 token=0x6016746 RVA=unavailable");
    }

    [Token(Token = "0x6016747")]
    private static bool AcceptableWeaponName(KeyValuePair<string, Mastering> skill, string weaponName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016747 token=0x6016747 RVA=unavailable");
    }

    [Token(Token = "0x6016748")]
    public MasteringContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016748 token=0x6016748 RVA=unavailable");
    }
}
