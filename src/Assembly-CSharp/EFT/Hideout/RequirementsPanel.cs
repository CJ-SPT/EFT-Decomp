// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200265E")]
public sealed class RequirementsPanel : AbstractPanel<List<Requirement>>
{
    [Serializable]
    [Token(Token = "0x200265F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D71D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D71E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Requirement, ERequirementType> _003C_003E9__13_0;

        [Token(Token = "0x600F08C")]
        [Address(RVA = "0xDBC210", Offset = "0xDBAC10", VA = "0x180DBC210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08C token=0x600F08C RVA=0xDBC210");
        }

        [Token(Token = "0x600F08D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08D token=0x600F08D RVA=0x6C2000");
        }

        [Token(Token = "0x600F08E")]
        [Address(RVA = "0xDBC2B0", Offset = "0xDBACB0", VA = "0x180DBC2B0")]
        internal ERequirementType _003CShowContents_003Eb__13_0(Requirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08E token=0x600F08E RVA=0xDBC2B0");
        }
    }

    [Token(Token = "0x2002660")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x400D71F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RequirementsPanel _003C_003E4__this;

        [Token(Token = "0x400D720")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext itemUiContext;

        [Token(Token = "0x600F08F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08F token=0x600F08F RVA=0x6C2000");
        }

        [Token(Token = "0x600F090")]
        [Address(RVA = "0xDBC2E0", Offset = "0xDBACE0", VA = "0x180DBC2E0")]
        internal bool _003CShowContents_003Eg__IgnoreFulfillment_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F090 token=0x600F090 RVA=0xDBC2E0");
        }

        [Token(Token = "0x600F091")]
        [Address(RVA = "0xDBC380", Offset = "0xDBAD80", VA = "0x180DBC380")]
        internal void _003CShowContents_003Eb__2(Requirement requirement, IRequirementPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F091 token=0x600F091 RVA=0xDBC380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002661")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400D721")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D722")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D723")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RequirementsPanel _003C_003E4__this;

        [Token(Token = "0x400D724")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F092")]
        [Address(RVA = "0xDBC550", Offset = "0xDBAF50", VA = "0x180DBC550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F092 token=0x600F092 RVA=0xDBC550");
        }

        [Token(Token = "0x600F093")]
        [Address(RVA = "0xDBCDF0", Offset = "0xDBB7F0", VA = "0x180DBCDF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F093 token=0x600F093 RVA=0xDBCDF0");
        }
    }

    [Token(Token = "0x400D710")]
    private const string LEVEL_NUM_UPGRADE_REQUIREMENTS_TEXT = "LEVEL {0} UPGRADE REQUIREMENTS";

    [Token(Token = "0x400D711")]
    private const string LEVEL_NEXT_UPGRADE_REQUIREMENTS_TEXT = "NEXT LEVEL UPGRADE REQUIREMENTS";

    [Token(Token = "0x400D712")]
    private const string CONSTRUCT_REQUIREMENTS_TEXT = "CONSTRUCT REQUIREMENTS";

    [Token(Token = "0x400D713")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _requirementsLabel;

    [Token(Token = "0x400D714")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private AreaRequirementPanel _areaRequirementPanel;

    [Token(Token = "0x400D715")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ItemRequirementPanel _itemRequirementPanel;

    [Token(Token = "0x400D716")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TraderRequirementPanel _traderRequirementPanel;

    [Token(Token = "0x400D717")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SkillRequirementPanel _skillRequirementPanel;

    [Token(Token = "0x400D718")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RectTransform _areaContainer;

    [Token(Token = "0x400D719")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RectTransform _itemContainer;

    [Token(Token = "0x400D71A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private RectTransform _traderContainer;

    [Token(Token = "0x400D71B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private RectTransform _skillContainer;

    [Token(Token = "0x400D71C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private AsyncViewList<Requirement, IRequirementPanel> _viewList;

    [Token(Token = "0x600F087")]
    [Address(RVA = "0xDBBDC0", Offset = "0xDBA7C0", VA = "0x180DBBDC0", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__13))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F087 token=0x600F087 RVA=0xDBBDC0");
    }

    [Token(Token = "0x600F088")]
    [Address(RVA = "0xDBBF70", Offset = "0xDBA970", VA = "0x180DBBF70", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F088 token=0x600F088 RVA=0xDBBF70");
    }

    [Token(Token = "0x600F089")]
    [Address(RVA = "0xDBBFA0", Offset = "0xDBA9A0", VA = "0x180DBBFA0")]
    private IRequirementPanel ViewByRequirement(Requirement requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F089 token=0x600F089 RVA=0xDBBFA0");
    }

    [Token(Token = "0x600F08A")]
    [Address(RVA = "0xDBC060", Offset = "0xDBAA60", VA = "0x180DBC060")]
    private Transform ContainerByRequirement(Requirement requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08A token=0x600F08A RVA=0xDBC060");
    }

    [Token(Token = "0x600F08B")]
    [Address(RVA = "0xDBC1D0", Offset = "0xDBABD0", VA = "0x180DBC1D0")]
    public RequirementsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F08B token=0x600F08B RVA=0xDBC1D0");
    }
}
