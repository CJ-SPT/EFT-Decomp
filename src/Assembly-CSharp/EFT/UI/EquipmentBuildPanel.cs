// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003ACA")]
[UsedImplicitly]
public sealed class EquipmentBuildPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2003ACB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012F74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012F75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__12_0;

        [Token(Token = "0x60166D9")]
        [Address(RVA = "0x1655490", Offset = "0x1653E90", VA = "0x181655490")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D9 token=0x60166D9 RVA=0x1655490");
        }

        [Token(Token = "0x60166DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DA token=0x60166DA RVA=0x6C2000");
        }

        [Token(Token = "0x60166DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSavePreset_003Eb__12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DB token=0x60166DB RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003ACC")]
    [CompilerGenerated]
    private struct _003CSavePreset_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4012F76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012F77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012F78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuildPanel _003C_003E4__this;

        [Token(Token = "0x4012F79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012F7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EditBuildNameWindowContext _003CbuildWindowContext_003E5__3;

        [Token(Token = "0x4012F7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private MongoID _003CnextBuildId_003E5__4;

        [Token(Token = "0x4012F7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private string _003CnewBuildName_003E5__5;

        [Token(Token = "0x4012F7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private EquipmentBuild _003CbuildToSave_003E5__6;

        [Token(Token = "0x4012F7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Task<string> _003CacceptResult_003E5__7;

        [Token(Token = "0x4012F7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private EquipmentBuild _003CfoundBuild_003E5__8;

        [Token(Token = "0x4012F80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x4012F81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x4012F82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<IResult> _003C_003Eu__3;

        [Token(Token = "0x60166DC")]
        [Address(RVA = "0x1655530", Offset = "0x1653F30", VA = "0x181655530", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DC token=0x60166DC RVA=0x1655530");
        }

        [Token(Token = "0x60166DD")]
        [Address(RVA = "0x16565E0", Offset = "0x1654FE0", VA = "0x1816565E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166DD token=0x60166DD RVA=0x16565E0");
        }
    }

    [Token(Token = "0x4012F6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Button _presetSaveButton;

    [Token(Token = "0x4012F6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _presetLoadButton;

    [Token(Token = "0x4012F6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _lastPresetName;

    [Token(Token = "0x4012F6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly BindableEvent _onShowEquipmentBuilds;

    [Token(Token = "0x4012F70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private EquipmentBuildsStorage _buildsStorage;

    [Token(Token = "0x4012F71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4012F72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Profile _profile;

    [Token(Token = "0x4012F73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private InventoryEquipment _equipmentToSave;

    [Token(Token = "0x170039A8")]
    public IBindableEvent OnShowEquipmentBuilds
    {
        [Token(Token = "0x60166D2")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D2 token=0x60166D2 RVA=0x7229D0"); }
    }

    [Token(Token = "0x60166D3")]
    [Address(RVA = "0x1654C90", Offset = "0x1653690", VA = "0x181654C90")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D3 token=0x60166D3 RVA=0x1654C90");
    }

    [Token(Token = "0x60166D4")]
    [Address(RVA = "0x1654DA0", Offset = "0x16537A0", VA = "0x181654DA0")]
    public void Show(EquipmentBuildsStorage buildsStorage, InventoryEquipment inventoryEquipment, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D4 token=0x60166D4 RVA=0x1654DA0");
    }

    [Token(Token = "0x60166D5")]
    [Address(RVA = "0x1654FC0", Offset = "0x16539C0", VA = "0x181654FC0")]
    [AsyncStateMachine(typeof(_003CSavePreset_003Ed__12))]
    private Task SavePreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D5 token=0x60166D5 RVA=0x1654FC0");
    }

    [Token(Token = "0x60166D6")]
    [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
    public void SetEquipmentToSave(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D6 token=0x60166D6 RVA=0x722B60");
    }

    [Token(Token = "0x60166D7")]
    [Address(RVA = "0x1655190", Offset = "0x1653B90", VA = "0x181655190")]
    public EquipmentBuildPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D7 token=0x60166D7 RVA=0x1655190");
    }

    [Token(Token = "0x60166D8")]
    [Address(RVA = "0x1655230", Offset = "0x1653C30", VA = "0x181655230")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166D8 token=0x60166D8 RVA=0x1655230");
    }
}
