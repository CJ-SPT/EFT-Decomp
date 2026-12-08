// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200188B")]
public class SpawnDelaysService : IDisposable
{
    [Token(Token = "0x200188C")]
    public enum ERemoveDelayReason
    {
        [Token(Token = "0x4009215")]
        noData,

        [Token(Token = "0x4009216")]
        NoOneToSpawn,

        [Token(Token = "0x4009217")]
        CantBeRemoved,

        [Token(Token = "0x4009218")]
        Timeout,

        [Token(Token = "0x4009219")]
        CheckSpawnAfterDelay,

        [Token(Token = "0x400921A")]
        CheckSpawnOnFreeAfterDelay,
    }

    [Serializable]
    [Token(Token = "0x200188D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400921B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400921C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ISpawnDelayModel, int> _003C_003E9__8_0;

        [Token(Token = "0x400921D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ISpawnDelayModel, string> _003C_003E9__12_0;

        [Token(Token = "0x6009C9A")]
        [Address(RVA = "0x2562720", Offset = "0x2561120", VA = "0x182562720")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9A token=0x6009C9A RVA=0x2562720");
        }

        [Token(Token = "0x6009C9B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9B token=0x6009C9B RVA=0x6C2000");
        }

        [Token(Token = "0x6009C9C")]
        [Address(RVA = "0x25627C0", Offset = "0x25611C0", VA = "0x1825627C0")]
        internal int _003Cget_WaitCount_003Eb__8_0(ISpawnDelayModel delayedParams)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9C token=0x6009C9C RVA=0x25627C0");
        }

        [Token(Token = "0x6009C9D")]
        [Address(RVA = "0x2562810", Offset = "0x2561210", VA = "0x182562810")]
        internal string _003CCheckDelays_003Eb__12_0(ISpawnDelayModel delayModel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9D token=0x6009C9D RVA=0x2562810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200188E")]
    [CompilerGenerated]
    private struct _003CCheckDelays_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400921E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400921F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009220")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpawnDelaysService _003C_003E4__this;

        [Token(Token = "0x4009221")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4009222")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<ISpawnDelayModel>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4009223")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ISpawnDelayModel _003CdelayedParams_003E5__3;

        [Token(Token = "0x4009224")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009C9E")]
        [Address(RVA = "0x25628E0", Offset = "0x25612E0", VA = "0x1825628E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9E token=0x6009C9E RVA=0x25628E0");
        }

        [Token(Token = "0x6009C9F")]
        [Address(RVA = "0x25639A0", Offset = "0x25623A0", VA = "0x1825639A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C9F token=0x6009C9F RVA=0x25639A0");
        }
    }

    [Token(Token = "0x4009210")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<ISpawnDelayModel> _possibleSpawn;

    [Token(Token = "0x4009211")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<ISpawnDelayModel> _toRemove;

    [Token(Token = "0x4009212")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly CancellationTokenSource _tokenSource;

    [Token(Token = "0x4009213")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly List<ISpawnDelayModel> DelaysModels__BackingField;

    [Token(Token = "0x17001804")]
    public List<ISpawnDelayModel> DelaysModels
    {
        [Token(Token = "0x6009C8F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009C8F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DelaysModels__BackingField;
        }
    }

    [Token(Token = "0x17001805")]
    public int WaitCount
    {
        [Token(Token = "0x6009C90")]
        [Address(RVA = "0x25612B0", Offset = "0x255FCB0", VA = "0x1825612B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C90 token=0x6009C90 RVA=0x25612B0"); }
    }

    [Token(Token = "0x6009C91")]
    [Address(RVA = "0x2561440", Offset = "0x255FE40", VA = "0x182561440")]
    public SpawnDelaysService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C91 token=0x6009C91 RVA=0x2561440");
    }

    [Token(Token = "0x6009C92")]
    [Address(RVA = "0x25619B0", Offset = "0x25603B0", VA = "0x1825619B0")]
    public void Add(ISpawnDelayModel simpleBotSpawnSpawnDelayResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C92 token=0x6009C92 RVA=0x25619B0");
    }

    [Token(Token = "0x6009C93")]
    [Address(RVA = "0x2561C20", Offset = "0x2560620", VA = "0x182561C20")]
    public void Remove(ISpawnDelayModel delayedBotsInfo, ERemoveDelayReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C93 token=0x6009C93 RVA=0x2561C20");
    }

    [Token(Token = "0x6009C94")]
    [Address(RVA = "0x2561CB0", Offset = "0x25606B0", VA = "0x182561CB0")]
    [AsyncStateMachine(typeof(_003CCheckDelays_003Ed__12))]
    private Task CheckDelays(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C94 token=0x6009C94 RVA=0x2561CB0");
    }

    [Token(Token = "0x6009C95")]
    [Address(RVA = "0x2561ED0", Offset = "0x25608D0", VA = "0x182561ED0")]
    private static bool CanCheckSpawnByTime(ISpawnDelayModel delayModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C95 token=0x6009C95 RVA=0x2561ED0");
    }

    [Token(Token = "0x6009C96")]
    [Address(RVA = "0x2562140", Offset = "0x2560B40", VA = "0x182562140")]
    private static bool ShallRemove(ISpawnDelayModel delayModel, out ERemoveDelayReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C96 token=0x6009C96 RVA=0x2562140");
    }

    [Token(Token = "0x6009C97")]
    [Address(RVA = "0x25622C0", Offset = "0x2560CC0", VA = "0x1825622C0")]
    private void ClearDelays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C97 token=0x6009C97 RVA=0x25622C0");
    }

    [Token(Token = "0x6009C98")]
    [Address(RVA = "0x2562330", Offset = "0x2560D30", VA = "0x182562330")]
    private void RemoveDelays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C98 token=0x6009C98 RVA=0x2562330");
    }

    [Token(Token = "0x6009C99")]
    [Address(RVA = "0x25626B0", Offset = "0x25610B0", VA = "0x1825626B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C99 token=0x6009C99 RVA=0x25626B0");
    }
}
