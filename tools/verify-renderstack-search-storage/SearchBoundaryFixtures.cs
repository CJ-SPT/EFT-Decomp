// Explicit math/Burst/job boundaries for actual recovered search and storage.
using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Unity.Mathematics
{
    public struct float3
    {
        public float x,
            y,
            z;

        public float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    public static class math
    {
        public static int max(int a, int b) => a > b ? a : b;

        public static int min(int a, int b) => a < b ? a : b;
    }
}

namespace Unity.Burst
{
    public enum FloatMode
    {
        Default,
        Strict,
        Deterministic,
        Fast,
    }

    public enum FloatPrecision
    {
        Standard,
        High,
        Medium,
        Low,
    }

    public enum OptimizeFor
    {
        Default,
        Performance,
        Size,
        FastCompilation,
        Balanced,
    }

    public sealed class BurstCompileAttribute : Attribute
    {
        public FloatMode FloatMode { get; set; }
        public FloatPrecision FloatPrecision { get; set; }
        public OptimizeFor OptimizeFor { get; set; }
    }

    public sealed class BurstDiscardAttribute : Attribute { }

    public readonly struct FunctionPointer<T>
    {
        public IntPtr Value { get; }

        public FunctionPointer(IntPtr value)
        {
            Value = value;
        }
    }

    public static class BurstCompiler
    {
        public static bool IsEnabled { get; set; }
        public static Func<Delegate, IntPtr> Compile;

        public static FunctionPointer<T> CompileFunctionPointer<T>(T method)
            where T : class
        {
            FixtureLog.Record("burst.compile:" + ((Delegate)(object)method).Method.Name);
            return new FunctionPointer<T>(Compile?.Invoke((Delegate)(object)method) ?? IntPtr.Zero);
        }
    }
}

namespace Unity.Burst.Intrinsics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct v256
    {
        public float Float0,
            Float1,
            Float2,
            Float3,
            Float4,
            Float5,
            Float6,
            Float7;

        public v256(float value)
        {
            Float0 = Float1 = Float2 = Float3 = Float4 = Float5 = Float6 = Float7 = value;
        }
    }
}

namespace AOT
{
    public sealed class MonoPInvokeCallbackAttribute : Attribute
    {
        public MonoPInvokeCallbackAttribute(Type type) { }
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }

    public interface IJobParallelFor
    {
        void Execute(int index);
    }

    internal sealed class PendingJob
    {
        public Action Work;
        public bool Finished;

        public void Complete()
        {
            if (!Finished)
            {
                Work();
                Finished = true;
            }
        }
    }

    public struct JobHandle
    {
        internal PendingJob Pending;

        public static JobHandle FromAction(Action work) => new JobHandle { Pending = new PendingJob { Work = work } };

        public void Complete() => Pending?.Complete();
    }

    public static class IJobExtensions
    {
        public static JobHandle Schedule<T>(this T job, JobHandle dependency)
            where T : struct, IJob
        {
            FixtureLog.Record("schedule-single:" + typeof(T).Name);
            return JobHandle.FromAction(() =>
            {
                dependency.Complete();
                job.Execute();
            });
        }
    }

    public static class IJobParallelForExtensions
    {
        public static JobHandle Schedule<T>(this T job, int length, int batchSize, JobHandle dependency)
            where T : struct, IJobParallelFor
        {
            FixtureLog.Record("schedule-parallel:" + typeof(T).Name + ":" + length + ":" + batchSize);
            return JobHandle.FromAction(() =>
            {
                dependency.Complete();
                for (int i = 0; i < length; i++)
                {
                    job.Execute(FixtureLog.ReverseChunks ? length - 1 - i : i);
                }
            });
        }
    }
}

namespace RenderStackStructure.Core.Collections
{
    internal unsafe delegate void RenderStackStructure_002ECore_002ECollections_002EWriteAll_00001A0C_0024PostfixBurstDelegate(
        in AabbStreams streams,
        FastBoundingSearch.Aabb* bounds,
        int count
    );
    internal unsafe delegate int RenderStackStructure_002ECore_002ECollections_002EQuery_00001A0D_0024PostfixBurstDelegate(
        in AabbStreams streams,
        in float3 point,
        int inverse,
        int start,
        int end,
        ulong* lanes,
        int* hits
    );
}
