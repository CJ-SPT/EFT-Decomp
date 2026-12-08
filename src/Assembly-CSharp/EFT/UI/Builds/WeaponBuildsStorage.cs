// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HandBook;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT.UI.Builds;

[Token(Token = "0x20040B1")]
public sealed class WeaponBuildsStorage
{
    [Token(Token = "0x20040B2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40150B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x6018AF4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF4 token=0x6018AF4 RVA=0x6C2000");
        }

        [Token(Token = "0x6018AF5")]
        [Address(RVA = "0x19844C0", Offset = "0x1982EC0", VA = "0x1819844C0")]
        internal bool _003CFindByName_003Eb__0(KeyValuePair<MongoID, WeaponBuild> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF5 token=0x6018AF5 RVA=0x19844C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040B3")]
    [CompilerGenerated]
    private struct _003CRemoveBuild_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x40150B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40150B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40150B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WeaponBuildsStorage _003C_003E4__this;

        [Token(Token = "0x40150B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID buildId;

        [Token(Token = "0x40150B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6018AF6")]
        [Address(RVA = "0x1984560", Offset = "0x1982F60", VA = "0x181984560", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF6 token=0x6018AF6 RVA=0x1984560");
        }

        [Token(Token = "0x6018AF7")]
        [Address(RVA = "0x1984B60", Offset = "0x1983560", VA = "0x181984B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF7 token=0x6018AF7 RVA=0x1984B60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20040B4")]
    [CompilerGenerated]
    private struct _003CSaveBuild_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x40150BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40150BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40150BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WeaponBuild build;

        [Token(Token = "0x40150BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public WeaponBuildsStorage _003C_003E4__this;

        [Token(Token = "0x40150BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6018AF8")]
        [Address(RVA = "0x1984BD0", Offset = "0x19835D0", VA = "0x181984BD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF8 token=0x6018AF8 RVA=0x1984BD0");
        }

        [Token(Token = "0x6018AF9")]
        [Address(RVA = "0x19851C0", Offset = "0x1983BC0", VA = "0x1819851C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF9 token=0x6018AF9 RVA=0x19851C0");
        }
    }

    [Token(Token = "0x40150B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly Dictionary<MongoID, WeaponBuild> WeaponBuilds__BackingField;

    [Token(Token = "0x40150B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IEftSession _session;

    [Token(Token = "0x17003D9D")]
    private Dictionary<MongoID, WeaponBuild> WeaponBuilds
    {
        [Token(Token = "0x6018AE4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018AE4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponBuilds__BackingField;
        }
    }

    [Token(Token = "0x17003D9E")]
    public IReadOnlyCollection<WeaponBuild> Builds
    {
        [Token(Token = "0x6018AE5")]
        [Address(RVA = "0x1982560", Offset = "0x1980F60", VA = "0x181982560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE5 token=0x6018AE5 RVA=0x1982560"); }
    }

    [Token(Token = "0x17003D9F")]
    private Handbook Handbook
    {
        [Token(Token = "0x6018AE6")]
        [Address(RVA = "0x19825B0", Offset = "0x1980FB0", VA = "0x1819825B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE6 token=0x6018AE6 RVA=0x19825B0"); }
    }

    [Token(Token = "0x17003DA0")]
    [CanBeNull]
    public WeaponBuild this[MongoID id]
    {
        [Token(Token = "0x6018AE7")]
        [Address(RVA = "0x1982610", Offset = "0x1981010", VA = "0x181982610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE7 token=0x6018AE7 RVA=0x1982610"); }
    }

    [Token(Token = "0x6018AE8")]
    [Address(RVA = "0x1982680", Offset = "0x1981080", VA = "0x181982680")]
    [CanBeNull]
    public WeaponBuild FindByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE8 token=0x6018AE8 RVA=0x1982680");
    }

    [Token(Token = "0x6018AE9")]
    [Address(RVA = "0x19827C0", Offset = "0x19811C0", VA = "0x1819827C0")]
    public WeaponBuildsStorage(IEftSession session, Dictionary<MongoID, WeaponBuild> builds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE9 token=0x6018AE9 RVA=0x19827C0");
    }

    [Token(Token = "0x6018AEA")]
    [Address(RVA = "0x1982880", Offset = "0x1981280", VA = "0x181982880")]
    public void AddItemPresets(ItemPreset[] itemPresets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AEA token=0x6018AEA RVA=0x1982880");
    }

    [Token(Token = "0x6018AEB")]
    [Address(RVA = "0x1982BC0", Offset = "0x19815C0", VA = "0x181982BC0")]
    public void ReinsertAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AEB token=0x6018AEB RVA=0x1982BC0");
    }

    [Token(Token = "0x6018AEC")]
    [Address(RVA = "0x1982EC0", Offset = "0x19818C0", VA = "0x181982EC0")]
    [CanBeNull]
    public WeaponBuild FindBuild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AEC token=0x6018AEC RVA=0x1982EC0");
    }

    [Token(Token = "0x6018AED")]
    [Address(RVA = "0x19831C0", Offset = "0x1981BC0", VA = "0x1819831C0")]
    private WeaponBuild BuildFromPreset(ItemPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AED token=0x6018AED RVA=0x19831C0");
    }

    [Token(Token = "0x6018AEE")]
    [Address(RVA = "0x1983400", Offset = "0x1981E00", VA = "0x181983400")]
    [CanBeNull]
    private HandbookNode NodeFromBuild(WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AEE token=0x6018AEE RVA=0x1983400");
    }

    [Token(Token = "0x6018AEF")]
    [Address(RVA = "0x1983890", Offset = "0x1982290", VA = "0x181983890")]
    [AsyncStateMachine(typeof(_003CSaveBuild_003Ed__17))]
    public Task<IResult> SaveBuild(WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AEF token=0x6018AEF RVA=0x1983890");
    }

    [Token(Token = "0x6018AF0")]
    [Address(RVA = "0x1983A70", Offset = "0x1982470", VA = "0x181983A70")]
    private void OverrideWeaponBuild(WeaponBuild weaponBuild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF0 token=0x6018AF0 RVA=0x1983A70");
    }

    [Token(Token = "0x6018AF1")]
    [Address(RVA = "0x1983C10", Offset = "0x1982610", VA = "0x181983C10")]
    [AsyncStateMachine(typeof(_003CRemoveBuild_003Ed__19))]
    public Task<IResult> RemoveBuild(MongoID buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF1 token=0x6018AF1 RVA=0x1983C10");
    }

    [Token(Token = "0x6018AF2")]
    [Address(RVA = "0x1983E10", Offset = "0x1982810", VA = "0x181983E10")]
    private void RemoveBuildFromHandbook(MongoID buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF2 token=0x6018AF2 RVA=0x1983E10");
    }

    [Token(Token = "0x6018AF3")]
    [Address(RVA = "0x1984220", Offset = "0x1982C20", VA = "0x181984220")]
    private void InsertBuild(WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AF3 token=0x6018AF3 RVA=0x1984220");
    }
}
