// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.Builds;

[Token(Token = "0x20040AB")]
public sealed class EquipmentBuildsStorage
{
    [Serializable]
    [Token(Token = "0x20040AC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40150A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40150A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EquipmentBuild, bool> _003C_003E9__10_0;

        [Token(Token = "0x6018AD3")]
        [Address(RVA = "0x1981020", Offset = "0x197FA20", VA = "0x181981020")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD3 token=0x6018AD3 RVA=0x1981020");
        }

        [Token(Token = "0x6018AD4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD4 token=0x6018AD4 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AD5")]
        [Address(RVA = "0x19810C0", Offset = "0x197FAC0", VA = "0x1819810C0")]
        internal bool _003Cget_HasCustomBuilds_003Eb__10_0(EquipmentBuild build)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD5 token=0x6018AD5 RVA=0x19810C0");
        }
    }

    [Token(Token = "0x20040AD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x40150A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x6018AD6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD6 token=0x6018AD6 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AD7")]
        [Address(RVA = "0x19810E0", Offset = "0x197FAE0", VA = "0x1819810E0")]
        internal bool _003CFindCustomBuildByName_003Eb__0(KeyValuePair<MongoID, EquipmentBuild> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD7 token=0x6018AD7 RVA=0x19810E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040AE")]
    [CompilerGenerated]
    private struct _003CRemoveBuild_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x40150A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40150A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40150A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuildsStorage _003C_003E4__this;

        [Token(Token = "0x40150A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID buildId;

        [Token(Token = "0x40150A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6018AD8")]
        [Address(RVA = "0x1981190", Offset = "0x197FB90", VA = "0x181981190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD8 token=0x6018AD8 RVA=0x1981190");
        }

        [Token(Token = "0x6018AD9")]
        [Address(RVA = "0x1981760", Offset = "0x1980160", VA = "0x181981760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD9 token=0x6018AD9 RVA=0x1981760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040AF")]
    [CompilerGenerated]
    private struct _003CSaveBuild_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40150A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40150A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40150AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EquipmentBuild build;

        [Token(Token = "0x40150AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EquipmentBuildsStorage _003C_003E4__this;

        [Token(Token = "0x40150AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6018ADA")]
        [Address(RVA = "0x19817D0", Offset = "0x19801D0", VA = "0x1819817D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ADA token=0x6018ADA RVA=0x19817D0");
        }

        [Token(Token = "0x6018ADB")]
        [Address(RVA = "0x1981D80", Offset = "0x1980780", VA = "0x181981D80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ADB token=0x6018ADB RVA=0x1981D80");
        }
    }

    [Token(Token = "0x401509C")]
    private const string DEFAULT_BUILD_NAME_TEMPLATE = "NEW PRESET {0}";

    [Token(Token = "0x401509D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Dictionary<MongoID, EquipmentBuild> _equipmentBuilds;

    [Token(Token = "0x401509E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IEftSession _session;

    [Token(Token = "0x401509F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private string _lastEquippedPresetName;

    [Token(Token = "0x17003D98")]
    public IReadOnlyDictionary<MongoID, EquipmentBuild> EquipmentBuilds
    {
        [Token(Token = "0x6018AC8")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC8 token=0x6018AC8 RVA=0x747140"); }
    }

    [Token(Token = "0x17003D99")]
    public string LastEquippedPresetName
    {
        [Token(Token = "0x6018AC9")]
        [Address(RVA = "0x19803D0", Offset = "0x197EDD0", VA = "0x1819803D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AC9 token=0x6018AC9 RVA=0x19803D0"); }
        [Token(Token = "0x6018ACA")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACA token=0x6018ACA RVA=0x710A20"); }
    }

    [Token(Token = "0x17003D9A")]
    public bool HasCustomBuilds
    {
        [Token(Token = "0x6018ACB")]
        [Address(RVA = "0x1980570", Offset = "0x197EF70", VA = "0x181980570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACB token=0x6018ACB RVA=0x1980570"); }
    }

    [Token(Token = "0x6018ACC")]
    [Address(RVA = "0xE91C30", Offset = "0xE90630", VA = "0x180E91C30")]
    public EquipmentBuildsStorage(IEftSession session, Dictionary<MongoID, EquipmentBuild> builds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACC token=0x6018ACC RVA=0xE91C30");
    }

    [Token(Token = "0x6018ACD")]
    [Address(RVA = "0x1980710", Offset = "0x197F110", VA = "0x181980710")]
    [CanBeNull]
    public EquipmentBuild FindCustomBuildByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACD token=0x6018ACD RVA=0x1980710");
    }

    [Token(Token = "0x6018ACE")]
    [Address(RVA = "0x1980850", Offset = "0x197F250", VA = "0x181980850")]
    private string GetDefaultName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACE token=0x6018ACE RVA=0x1980850");
    }

    [Token(Token = "0x6018ACF")]
    [Address(RVA = "0x19809E0", Offset = "0x197F3E0", VA = "0x1819809E0")]
    public void SearchBuildOnRagfair(BuildItemSearchValue buildSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ACF token=0x6018ACF RVA=0x19809E0");
    }

    [Token(Token = "0x6018AD0")]
    [Address(RVA = "0x1980B30", Offset = "0x197F530", VA = "0x181980B30")]
    [AsyncStateMachine(typeof(_003CSaveBuild_003Ed__15))]
    public Task<IResult> SaveBuild(EquipmentBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD0 token=0x6018AD0 RVA=0x1980B30");
    }

    [Token(Token = "0x6018AD1")]
    [Address(RVA = "0x1980D10", Offset = "0x197F710", VA = "0x181980D10")]
    private void OverrideEquipmentBuild(EquipmentBuild equipmentBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD1 token=0x6018AD1 RVA=0x1980D10");
    }

    [Token(Token = "0x6018AD2")]
    [Address(RVA = "0x1980E20", Offset = "0x197F820", VA = "0x181980E20")]
    [AsyncStateMachine(typeof(_003CRemoveBuild_003Ed__17))]
    public Task<IResult> RemoveBuild(MongoID buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AD2 token=0x6018AD2 RVA=0x1980E20");
    }
}
