// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT.BackEnd;

[Token(Token = "0x200364C")]
internal sealed class ConnectionDiagnostics
{
    [Token(Token = "0x200364D")]
    private abstract class Diagnostics
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200364E")]
        [CompilerGenerated]
        private struct _003CRun_003Ed__10 : IAsyncStateMachine
        {
            [Token(Token = "0x4011643")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011644")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x4011645")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Diagnostics _003C_003E4__this;

            [Token(Token = "0x4011646")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ConnectionDiagnostics context;

            [Token(Token = "0x4011647")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public CancellationToken token;

            [Token(Token = "0x4011648")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<Diagnosis> _003C_003Eu__1;

            [Token(Token = "0x6014D2E")]
            [Address(RVA = "0x1414FE0", Offset = "0x14139E0", VA = "0x181414FE0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D2E token=0x6014D2E RVA=0x1414FE0");
            }

            [Token(Token = "0x6014D2F")]
            [Address(RVA = "0x1415470", Offset = "0x1413E70", VA = "0x181415470", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D2F token=0x6014D2F RVA=0x1415470");
            }
        }

        [Token(Token = "0x4011641")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private EDiagnosisSource Source__BackingField;

        [Token(Token = "0x4011642")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private ConnectionDiagnostics Context__BackingField;

        [Token(Token = "0x1700369B")]
        protected EDiagnosisSource Source
        {
            [Token(Token = "0x6014D26")]
            [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D26 nativeRVA=0x804E20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Source__BackingField;
            }
            [Token(Token = "0x6014D27")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06014D27 nativeRVA=0x6C2010.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Source__BackingField = value;
            }
        }

        [Token(Token = "0x1700369C")]
        protected ConnectionDiagnostics Context
        {
            [Token(Token = "0x6014D28")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D28 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Context__BackingField;
            }
            [Token(Token = "0x6014D29")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D29 token=0x6014D29 RVA=0x759C30"); }
        }

        [Token(Token = "0x1700369D")]
        protected AbstractLogger Logger
        {
            [Token(Token = "0x6014D2A")]
            [Address(RVA = "0xA98AB0", Offset = "0xA974B0", VA = "0x180A98AB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D2A token=0x6014D2A RVA=0xA98AB0"); }
        }

        [Token(Token = "0x6014D2B")]
        [Address(RVA = "0x1414DA0", Offset = "0x14137A0", VA = "0x181414DA0")]
        [AsyncStateMachine(typeof(_003CRun_003Ed__10))]
        internal Task<Diagnosis> Run(ConnectionDiagnostics context, CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D2B token=0x6014D2B RVA=0x1414DA0");
        }

        [Token(Token = "0x6014D2C")]
        protected abstract Task<Diagnosis> Execute(CancellationToken token);

        [Token(Token = "0x6014D2D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Diagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D2D token=0x6014D2D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200364F")]
    private sealed class Logger : AbstractLogger
    {
        [Token(Token = "0x6014D30")]
        [Address(RVA = "0x14154E0", Offset = "0x1413EE0", VA = "0x1814154E0")]
        internal Logger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D30 token=0x6014D30 RVA=0x14154E0");
        }

        [Token(Token = "0x6014D31")]
        [Address(RVA = "0x1415560", Offset = "0x1413F60", VA = "0x181415560")]
        internal void LogDiagnosticsResult(Diagnosis[] results, TimeSpan timeSpan, bool isCancellationRequested)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D31 token=0x6014D31 RVA=0x1415560");
        }
    }

    [Token(Token = "0x2003650")]
    private sealed class PingDiagnostics : Diagnostics
    {
        [Token(Token = "0x2003651")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass10_0
        {
            [Token(Token = "0x401164A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public PingDiagnostics _003C_003E4__this;

            [Token(Token = "0x401164B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public System.Net.NetworkInformation.Ping ping;

            [Token(Token = "0x6014D39")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass10_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D39 token=0x6014D39 RVA=0x6C2000");
            }

            [Token(Token = "0x6014D3A")]
            [Address(RVA = "0x1415C00", Offset = "0x1414600", VA = "0x181415C00")]
            internal void _003CExecute_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3A token=0x6014D3A RVA=0x1415C00");
            }

            [Token(Token = "0x6014D3B")]
            [Address(RVA = "0x1415D40", Offset = "0x1414740", VA = "0x181415D40")]
            internal Task<PingReply> _003CExecute_003Eb__1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3B token=0x6014D3B RVA=0x1415D40");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003652")]
        [CompilerGenerated]
        private struct _003CExecute_003Ed__10 : IAsyncStateMachine
        {
            [Token(Token = "0x401164C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401164D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x401164E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public PingDiagnostics _003C_003E4__this;

            [Token(Token = "0x401164F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken token;

            [Token(Token = "0x4011650")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

            [Token(Token = "0x4011651")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Stopwatch _003CstopWatch_003E5__2;

            [Token(Token = "0x4011652")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private StringBuilder _003CstringBuilder_003E5__3;

            [Token(Token = "0x4011653")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<PingReply> _003C_003Eu__1;

            [Token(Token = "0x6014D3C")]
            [Address(RVA = "0x1415E60", Offset = "0x1414860", VA = "0x181415E60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3C token=0x6014D3C RVA=0x1415E60");
            }

            [Token(Token = "0x6014D3D")]
            [Address(RVA = "0x1416FF0", Offset = "0x14159F0", VA = "0x181416FF0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3D token=0x6014D3D RVA=0x1416FF0");
            }
        }

        [Token(Token = "0x4011649")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string Address__BackingField;

        [Token(Token = "0x1700369E")]
        internal static PingDiagnostics PingProd
        {
            [Token(Token = "0x6014D32")]
            [Address(RVA = "0x1415870", Offset = "0x1414270", VA = "0x181415870")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D32 token=0x6014D32 RVA=0x1415870"); }
        }

        [Token(Token = "0x1700369F")]
        internal static PingDiagnostics Ping8888
        {
            [Token(Token = "0x6014D33")]
            [Address(RVA = "0x1415930", Offset = "0x1414330", VA = "0x181415930")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D33 token=0x6014D33 RVA=0x1415930"); }
        }

        [Token(Token = "0x170036A0")]
        private string Address
        {
            [Token(Token = "0x6014D34")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D34 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Address__BackingField;
            }
            [Token(Token = "0x6014D35")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D35 token=0x6014D35 RVA=0x710A20"); }
        }

        [Token(Token = "0x170036A1")]
        private static int TimeOut
        {
            [Token(Token = "0x6014D36")]
            [Address(RVA = "0x14159F0", Offset = "0x14143F0", VA = "0x1814159F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D36 token=0x6014D36 RVA=0x14159F0"); }
        }

        [Token(Token = "0x6014D37")]
        [Address(RVA = "0x1415A00", Offset = "0x1414400", VA = "0x181415A00", Slot = "4")]
        [AsyncStateMachine(typeof(_003CExecute_003Ed__10))]
        protected override Task<Diagnosis> Execute(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D37 token=0x6014D37 RVA=0x1415A00");
        }

        [Token(Token = "0x6014D38")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PingDiagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D38 token=0x6014D38 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003653")]
    private sealed class ProcessDiagnostics : Diagnostics
    {
        [Token(Token = "0x2003654")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass12_0
        {
            [Token(Token = "0x4011656")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Process process;

            [Token(Token = "0x6014D47")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass12_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D47 token=0x6014D47 RVA=0x6C2000");
            }

            [Token(Token = "0x6014D48")]
            [Address(RVA = "0x1417700", Offset = "0x1416100", VA = "0x181417700")]
            internal void _003CExecute_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D48 token=0x6014D48 RVA=0x1417700");
            }
        }

        [Token(Token = "0x2003655")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass13_0
        {
            [Token(Token = "0x4011657")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public StringBuilder stringBuilder;

            [Token(Token = "0x4011658")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Process process;

            [Token(Token = "0x4011659")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public bool succeed;

            [Token(Token = "0x401165A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public TaskCompletionSource<bool> completionSource;

            [Token(Token = "0x6014D49")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass13_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D49 token=0x6014D49 RVA=0x6C2000");
            }

            [Token(Token = "0x6014D4A")]
            [Address(RVA = "0x1417730", Offset = "0x1416130", VA = "0x181417730")]
            internal void _003CRun_003Eb__0(object sender, DataReceivedEventArgs args)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4A token=0x6014D4A RVA=0x1417730");
            }

            [Token(Token = "0x6014D4B")]
            [Address(RVA = "0x1417730", Offset = "0x1416130", VA = "0x181417730")]
            internal void _003CRun_003Eb__1(object sender, DataReceivedEventArgs args)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4B token=0x6014D4B RVA=0x1417730");
            }

            [Token(Token = "0x6014D4C")]
            [Address(RVA = "0x1417790", Offset = "0x1416190", VA = "0x181417790")]
            internal void _003CRun_003Eb__2(object sender, EventArgs args)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4C token=0x6014D4C RVA=0x1417790");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003656")]
        [CompilerGenerated]
        private struct _003CExecute_003Ed__12 : IAsyncStateMachine
        {
            [Token(Token = "0x401165B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401165C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x401165D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ProcessDiagnostics _003C_003E4__this;

            [Token(Token = "0x401165E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken token;

            [Token(Token = "0x401165F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

            [Token(Token = "0x4011660")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<Diagnosis> _003C_003Eu__1;

            [Token(Token = "0x6014D4D")]
            [Address(RVA = "0x14178E0", Offset = "0x14162E0", VA = "0x1814178E0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4D token=0x6014D4D RVA=0x14178E0");
            }

            [Token(Token = "0x6014D4E")]
            [Address(RVA = "0x1418150", Offset = "0x1416B50", VA = "0x181418150", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4E token=0x6014D4E RVA=0x1418150");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003657")]
        [CompilerGenerated]
        private struct _003CRun_003Ed__13 : IAsyncStateMachine
        {
            [Token(Token = "0x4011661")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011662")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x4011663")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Process process;

            [Token(Token = "0x4011664")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

            [Token(Token = "0x4011665")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public ProcessDiagnostics _003C_003E4__this;

            [Token(Token = "0x4011666")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Stopwatch _003CstopWatch_003E5__2;

            [Token(Token = "0x4011667")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6014D4F")]
            [Address(RVA = "0x14181C0", Offset = "0x1416BC0", VA = "0x1814181C0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D4F token=0x6014D4F RVA=0x14181C0");
            }

            [Token(Token = "0x6014D50")]
            [Address(RVA = "0x1419150", Offset = "0x1417B50", VA = "0x181419150", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D50 token=0x6014D50 RVA=0x1419150");
            }
        }

        [Token(Token = "0x4011654")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string FileName__BackingField;

        [Token(Token = "0x4011655")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private string Arguments__BackingField;

        [Token(Token = "0x170036A2")]
        internal static ProcessDiagnostics NSLookup
        {
            [Token(Token = "0x6014D3E")]
            [Address(RVA = "0x1417060", Offset = "0x1415A60", VA = "0x181417060")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3E token=0x6014D3E RVA=0x1417060"); }
        }

        [Token(Token = "0x170036A3")]
        internal static ProcessDiagnostics Tracert
        {
            [Token(Token = "0x6014D3F")]
            [Address(RVA = "0x14171C0", Offset = "0x1415BC0", VA = "0x1814171C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D3F token=0x6014D3F RVA=0x14171C0"); }
        }

        [Token(Token = "0x170036A4")]
        private string FileName
        {
            [Token(Token = "0x6014D40")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D40 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.FileName__BackingField;
            }
            [Token(Token = "0x6014D41")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D41 token=0x6014D41 RVA=0x710A20"); }
        }

        [Token(Token = "0x170036A5")]
        private string Arguments
        {
            [Token(Token = "0x6014D42")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D42 nativeRVA=0x7246A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Arguments__BackingField;
            }
            [Token(Token = "0x6014D43")]
            [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D43 token=0x6014D43 RVA=0x7246B0"); }
        }

        [Token(Token = "0x6014D44")]
        [Address(RVA = "0x1417320", Offset = "0x1415D20", VA = "0x181417320", Slot = "4")]
        [AsyncStateMachine(typeof(_003CExecute_003Ed__12))]
        protected override Task<Diagnosis> Execute(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D44 token=0x6014D44 RVA=0x1417320");
        }

        [Token(Token = "0x6014D45")]
        [Address(RVA = "0x1417510", Offset = "0x1415F10", VA = "0x181417510")]
        [AsyncStateMachine(typeof(_003CRun_003Ed__13))]
        private Task<Diagnosis> Run(Process process)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D45 token=0x6014D45 RVA=0x1417510");
        }

        [Token(Token = "0x6014D46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProcessDiagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D46 token=0x6014D46 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003658")]
    private sealed class UnityPingDiagnostics : Diagnostics
    {
        [Serializable]
        [Token(Token = "0x2003659")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x401166A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x401166B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<IPAddress, bool> _003C_003E9__14_0;

            [Token(Token = "0x6014D5A")]
            [Address(RVA = "0x14195F0", Offset = "0x1417FF0", VA = "0x1814195F0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5A token=0x6014D5A RVA=0x14195F0");
            }

            [Token(Token = "0x6014D5B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5B token=0x6014D5B RVA=0x6C2000");
            }

            [Token(Token = "0x6014D5C")]
            [Address(RVA = "0x1419690", Offset = "0x1418090", VA = "0x181419690")]
            internal bool _003CExecute_003Eb__14_0(IPAddress ip)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5C token=0x6014D5C RVA=0x1419690");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200365A")]
        [CompilerGenerated]
        private struct _003CExecute_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x401166C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401166D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x401166E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public UnityPingDiagnostics _003C_003E4__this;

            [Token(Token = "0x401166F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken token;

            [Token(Token = "0x4011670")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private Stopwatch _003CstopWatch_003E5__2;

            [Token(Token = "0x4011671")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private StringBuilder _003CstringBuilder_003E5__3;

            [Token(Token = "0x4011672")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private string _003Caddress_003E5__4;

            [Token(Token = "0x4011673")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private UnityEngine.Ping _003Cping_003E5__5;

            [Token(Token = "0x4011674")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter<IPAddress[]> _003C_003Eu__1;

            [Token(Token = "0x4011675")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

            [Token(Token = "0x6014D5D")]
            [Address(RVA = "0x14196B0", Offset = "0x14180B0", VA = "0x1814196B0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5D token=0x6014D5D RVA=0x14196B0");
            }

            [Token(Token = "0x6014D5E")]
            [Address(RVA = "0x141A7C0", Offset = "0x14191C0", VA = "0x18141A7C0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5E token=0x6014D5E RVA=0x141A7C0");
            }
        }

        [Token(Token = "0x4011668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string Address__BackingField;

        [Token(Token = "0x4011669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private bool ResolveAddress__BackingField;

        [Token(Token = "0x170036A6")]
        internal static UnityPingDiagnostics PingProd
        {
            [Token(Token = "0x6014D51")]
            [Address(RVA = "0x14191C0", Offset = "0x1417BC0", VA = "0x1814191C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D51 token=0x6014D51 RVA=0x14191C0"); }
        }

        [Token(Token = "0x170036A7")]
        internal static UnityPingDiagnostics Ping8888
        {
            [Token(Token = "0x6014D52")]
            [Address(RVA = "0x14192A0", Offset = "0x1417CA0", VA = "0x1814192A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D52 token=0x6014D52 RVA=0x14192A0"); }
        }

        [Token(Token = "0x170036A8")]
        private string Address
        {
            [Token(Token = "0x6014D53")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D53 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Address__BackingField;
            }
            [Token(Token = "0x6014D54")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D54 token=0x6014D54 RVA=0x710A20"); }
        }

        [Token(Token = "0x170036A9")]
        private bool ResolveAddress
        {
            [Token(Token = "0x6014D55")]
            [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D55 nativeRVA=0x90B210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResolveAddress__BackingField;
            }
            [Token(Token = "0x6014D56")]
            [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06014D56 nativeRVA=0x90B200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResolveAddress__BackingField = value;
            }
        }

        [Token(Token = "0x170036AA")]
        private static TimeSpan Timeout
        {
            [Token(Token = "0x6014D57")]
            [Address(RVA = "0x1419360", Offset = "0x1417D60", VA = "0x181419360")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D57 token=0x6014D57 RVA=0x1419360"); }
        }

        [Token(Token = "0x6014D58")]
        [Address(RVA = "0x14193F0", Offset = "0x1417DF0", VA = "0x1814193F0", Slot = "4")]
        [AsyncStateMachine(typeof(_003CExecute_003Ed__14))]
        protected override Task<Diagnosis> Execute(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D58 token=0x6014D58 RVA=0x14193F0");
        }

        [Token(Token = "0x6014D59")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UnityPingDiagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D59 token=0x6014D59 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200365B")]
    private sealed class UnityWebDiagnostics : Diagnostics
    {
        [Token(Token = "0x200365C")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass10_0
        {
            [Token(Token = "0x4011677")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public StringBuilder stringBuilder;

            [Token(Token = "0x4011678")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public UnityWebRequest request;

            [Token(Token = "0x6014D66")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass10_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D66 token=0x6014D66 RVA=0x6C2000");
            }

            [Token(Token = "0x6014D67")]
            [Address(RVA = "0x141ABB0", Offset = "0x14195B0", VA = "0x18141ABB0")]
            internal void _003CExecute_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D67 token=0x6014D67 RVA=0x141ABB0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200365D")]
        [CompilerGenerated]
        private struct _003CExecute_003Ed__10 : IAsyncStateMachine
        {
            [Token(Token = "0x4011679")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401167A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x401167B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public UnityWebDiagnostics _003C_003E4__this;

            [Token(Token = "0x401167C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken token;

            [Token(Token = "0x401167D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

            [Token(Token = "0x401167E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Stopwatch _003CstopWatch_003E5__2;

            [Token(Token = "0x401167F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private UnityWebRequestAsyncOperation _003Coperation_003E5__3;

            [Token(Token = "0x4011680")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

            [Token(Token = "0x6014D68")]
            [Address(RVA = "0x141AC90", Offset = "0x1419690", VA = "0x18141AC90", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D68 token=0x6014D68 RVA=0x141AC90");
            }

            [Token(Token = "0x6014D69")]
            [Address(RVA = "0x141C0A0", Offset = "0x141AAA0", VA = "0x18141C0A0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D69 token=0x6014D69 RVA=0x141C0A0");
            }
        }

        [Token(Token = "0x4011676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string Url__BackingField;

        [Token(Token = "0x170036AB")]
        internal static UnityWebDiagnostics Https
        {
            [Token(Token = "0x6014D5F")]
            [Address(RVA = "0x141A830", Offset = "0x1419230", VA = "0x18141A830")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D5F token=0x6014D5F RVA=0x141A830"); }
        }

        [Token(Token = "0x170036AC")]
        internal static UnityWebDiagnostics Http
        {
            [Token(Token = "0x6014D60")]
            [Address(RVA = "0x141A8F0", Offset = "0x14192F0", VA = "0x18141A8F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D60 token=0x6014D60 RVA=0x141A8F0"); }
        }

        [Token(Token = "0x170036AD")]
        private string Url
        {
            [Token(Token = "0x6014D61")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D61 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Url__BackingField;
            }
            [Token(Token = "0x6014D62")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D62 token=0x6014D62 RVA=0x710A20"); }
        }

        [Token(Token = "0x170036AE")]
        private static int TimeOut
        {
            [Token(Token = "0x6014D63")]
            [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D63 token=0x6014D63 RVA=0xDBF4E0"); }
        }

        [Token(Token = "0x6014D64")]
        [Address(RVA = "0x141A9B0", Offset = "0x14193B0", VA = "0x18141A9B0", Slot = "4")]
        [AsyncStateMachine(typeof(_003CExecute_003Ed__10))]
        protected override Task<Diagnosis> Execute(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D64 token=0x6014D64 RVA=0x141A9B0");
        }

        [Token(Token = "0x6014D65")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UnityWebDiagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D65 token=0x6014D65 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200365E")]
    private sealed class WebDiagnostics : Diagnostics
    {
        [Token(Token = "0x200365F")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass8_0
        {
            [Token(Token = "0x4011682")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public StringBuilder stringBuilder;

            [Token(Token = "0x4011683")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public HttpWebRequest request;

            [Token(Token = "0x6014D70")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass8_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D70 token=0x6014D70 RVA=0x6C2000");
            }

            [Token(Token = "0x6014D71")]
            [Address(RVA = "0x141C490", Offset = "0x141AE90", VA = "0x18141C490")]
            internal void _003CExecute_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D71 token=0x6014D71 RVA=0x141C490");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003660")]
        [CompilerGenerated]
        private struct _003CExecute_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x4011684")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011685")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<Diagnosis> _003C_003Et__builder;

            [Token(Token = "0x4011686")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public WebDiagnostics _003C_003E4__this;

            [Token(Token = "0x4011687")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken token;

            [Token(Token = "0x4011688")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

            [Token(Token = "0x4011689")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Stopwatch _003CstopWatch_003E5__2;

            [Token(Token = "0x401168A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private bool _003Csucceed_003E5__3;

            [Token(Token = "0x401168B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private HttpWebResponse _003Cresponse_003E5__4;

            [Token(Token = "0x401168C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter<WebResponse> _003C_003Eu__1;

            [Token(Token = "0x401168D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private Stream _003Cstream_003E5__5;

            [Token(Token = "0x401168E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private StreamReader _003Creader_003E5__6;

            [Token(Token = "0x401168F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private TaskAwaiter<string> _003C_003Eu__2;

            [Token(Token = "0x6014D72")]
            [Address(RVA = "0x141C530", Offset = "0x141AF30", VA = "0x18141C530", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D72 token=0x6014D72 RVA=0x141C530");
            }

            [Token(Token = "0x6014D73")]
            [Address(RVA = "0x141DD40", Offset = "0x141C740", VA = "0x18141DD40", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D73 token=0x6014D73 RVA=0x141DD40");
            }
        }

        [Token(Token = "0x4011681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private string Url__BackingField;

        [Token(Token = "0x170036AF")]
        internal static WebDiagnostics Https
        {
            [Token(Token = "0x6014D6A")]
            [Address(RVA = "0x141C110", Offset = "0x141AB10", VA = "0x18141C110")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D6A token=0x6014D6A RVA=0x141C110"); }
        }

        [Token(Token = "0x170036B0")]
        internal static WebDiagnostics Http
        {
            [Token(Token = "0x6014D6B")]
            [Address(RVA = "0x141C1D0", Offset = "0x141ABD0", VA = "0x18141C1D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D6B token=0x6014D6B RVA=0x141C1D0"); }
        }

        [Token(Token = "0x170036B1")]
        private string Url
        {
            [Token(Token = "0x6014D6C")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06014D6C nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Url__BackingField;
            }
            [Token(Token = "0x6014D6D")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D6D token=0x6014D6D RVA=0x710A20"); }
        }

        [Token(Token = "0x6014D6E")]
        [Address(RVA = "0x141C290", Offset = "0x141AC90", VA = "0x18141C290", Slot = "4")]
        [AsyncStateMachine(typeof(_003CExecute_003Ed__8))]
        protected override Task<Diagnosis> Execute(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D6E token=0x6014D6E RVA=0x141C290");
        }

        [Token(Token = "0x6014D6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WebDiagnostics()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D6F token=0x6014D6F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003661")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4011690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationTokenSource cancellationSource;

        [Token(Token = "0x6014D74")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D74 token=0x6014D74 RVA=0x6C2000");
        }

        [Token(Token = "0x6014D75")]
        [Address(RVA = "0x823A50", Offset = "0x822450", VA = "0x180823A50")]
        internal void _003CRun_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D75 token=0x6014D75 RVA=0x823A50");
        }

        [Token(Token = "0x6014D76")]
        [Address(RVA = "0x823A50", Offset = "0x822450", VA = "0x180823A50")]
        internal void _003CRun_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D76 token=0x6014D76 RVA=0x823A50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003662")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4011691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Diagnosis[]> _003C_003Et__builder;

        [Token(Token = "0x4011693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionDiagnostics _003C_003E4__this;

        [Token(Token = "0x4011694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4011695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskCompletionSource<Diagnosis[]> _003CcompletionSource_003E5__2;

        [Token(Token = "0x4011696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Stopwatch _003CstopWatch_003E5__3;

        [Token(Token = "0x4011697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Diagnosis[]> _003C_003Eu__1;

        [Token(Token = "0x6014D77")]
        [Address(RVA = "0x141DDB0", Offset = "0x141C7B0", VA = "0x18141DDB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D77 token=0x6014D77 RVA=0x141DDB0");
        }

        [Token(Token = "0x6014D78")]
        [Address(RVA = "0x141EAD0", Offset = "0x141D4D0", VA = "0x18141EAD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D78 token=0x6014D78 RVA=0x141EAD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003663")]
    [CompilerGenerated]
    private struct _003CRunDiagnostics_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x4011698")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011699")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Diagnosis[]> _003C_003Et__builder;

        [Token(Token = "0x401169A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionDiagnostics _003C_003E4__this;

        [Token(Token = "0x401169B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x401169C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Diagnosis[]> _003C_003Eu__1;

        [Token(Token = "0x6014D79")]
        [Address(RVA = "0x141EB40", Offset = "0x141D540", VA = "0x18141EB40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D79 token=0x6014D79 RVA=0x141EB40");
        }

        [Token(Token = "0x6014D7A")]
        [Address(RVA = "0x141FA10", Offset = "0x141E410", VA = "0x18141FA10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D7A token=0x6014D7A RVA=0x141FA10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003664")]
    [CompilerGenerated]
    private struct _003CStop_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x401169D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401169E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401169F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionDiagnostics _003C_003E4__this;

        [Token(Token = "0x40116A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Diagnosis[]> _003C_003Eu__1;

        [Token(Token = "0x6014D7B")]
        [Address(RVA = "0x141FA80", Offset = "0x141E480", VA = "0x18141FA80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D7B token=0x6014D7B RVA=0x141FA80");
        }

        [Token(Token = "0x6014D7C")]
        [Address(RVA = "0x141FEB0", Offset = "0x141E8B0", VA = "0x18141FEB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D7C token=0x6014D7C RVA=0x141FEB0");
        }
    }

    [Token(Token = "0x401163E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Logger _logger;

    [Token(Token = "0x401163F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CancellationTokenSource _cancellationSource;

    [Token(Token = "0x4011640")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private TaskCompletionSource<Diagnosis[]> _completionSource;

    [Token(Token = "0x17003695")]
    private static string GetMeHttpsUrl
    {
        [Token(Token = "0x6014D1B")]
        [Address(RVA = "0x1414590", Offset = "0x1412F90", VA = "0x181414590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D1B token=0x6014D1B RVA=0x1414590"); }
    }

    [Token(Token = "0x17003696")]
    private static string GetMeHttpUrl
    {
        [Token(Token = "0x6014D1C")]
        [Address(RVA = "0x14145D0", Offset = "0x1412FD0", VA = "0x1814145D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D1C token=0x6014D1C RVA=0x14145D0"); }
    }

    [Token(Token = "0x17003697")]
    private static string AddressProd
    {
        [Token(Token = "0x6014D1D")]
        [Address(RVA = "0x1414610", Offset = "0x1413010", VA = "0x181414610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D1D token=0x6014D1D RVA=0x1414610"); }
    }

    [Token(Token = "0x17003698")]
    private static string Address8888
    {
        [Token(Token = "0x6014D1E")]
        [Address(RVA = "0x1414650", Offset = "0x1413050", VA = "0x181414650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D1E token=0x6014D1E RVA=0x1414650"); }
    }

    [Token(Token = "0x17003699")]
    private static string ProcessNSLookup
    {
        [Token(Token = "0x6014D1F")]
        [Address(RVA = "0x1414690", Offset = "0x1413090", VA = "0x181414690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D1F token=0x6014D1F RVA=0x1414690"); }
    }

    [Token(Token = "0x1700369A")]
    private static string ProcessTracert
    {
        [Token(Token = "0x6014D20")]
        [Address(RVA = "0x14146D0", Offset = "0x14130D0", VA = "0x1814146D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D20 token=0x6014D20 RVA=0x14146D0"); }
    }

    [Token(Token = "0x6014D21")]
    [Address(RVA = "0x1414710", Offset = "0x1413110", VA = "0x181414710")]
    internal static ConnectionDiagnostics Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D21 token=0x6014D21 RVA=0x1414710");
    }

    [Token(Token = "0x6014D22")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    private ConnectionDiagnostics(Logger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D22 token=0x6014D22 RVA=0x700780");
    }

    [Token(Token = "0x6014D23")]
    [Address(RVA = "0x1414820", Offset = "0x1413220", VA = "0x181414820")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__24))]
    internal Task<Diagnosis[]> Run(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D23 token=0x6014D23 RVA=0x1414820");
    }

    [Token(Token = "0x6014D24")]
    [Address(RVA = "0x1414A10", Offset = "0x1413410", VA = "0x181414A10")]
    [AsyncStateMachine(typeof(_003CRunDiagnostics_003Ed__25))]
    private Task<Diagnosis[]> RunDiagnostics(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D24 token=0x6014D24 RVA=0x1414A10");
    }

    [Token(Token = "0x6014D25")]
    [Address(RVA = "0x1414BF0", Offset = "0x14135F0", VA = "0x181414BF0")]
    [AsyncStateMachine(typeof(_003CStop_003Ed__26))]
    internal Task Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D25 token=0x6014D25 RVA=0x1414BF0");
    }
}
