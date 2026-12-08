using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

internal static class Program
{
    private static int checks;
    private static readonly Type RegionType = typeof(Texture2DAtlas).GetNestedType("Region", BindingFlags.NonPublic);

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " trace=" + string.Join(",", Trace.Events));
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T e)
        {
            Check(true, label);
            return e;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static object Call(object value, string name, params object[] args)
    {
        Type type = value is Type t ? t : value.GetType();
        try
        {
            return type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                .Invoke(value is Type ? null : value, args);
        }
        catch (TargetInvocationException e)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static T Read<T>(object value, string name) =>
        (T)value.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(value);

    private static void Set(object value, string name, object data) =>
        value.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(value, data);

    private static object Region(int page, int x, int y, int width, int height) =>
        Activator.CreateInstance(RegionType, page, new RectInt(x, y, width, height));

    private static RectInt Rect(object region) => (RectInt)RegionType.GetProperty("Rect").GetValue(region);

    private static int Page(object region) => (int)RegionType.GetProperty("Page").GetValue(region);

    private static IDictionary Regions(Texture2DAtlas atlas) => Read<IDictionary>(atlas, "_regions");

    private static IList Free(Texture2DAtlas atlas) => Read<IList>(atlas, "_free");

    private static Texture2D Tex(int w = 8, int h = 8, int mip = 0) =>
        new()
        {
            Width = w,
            Height = h,
            ActiveMip = mip,
            Mips = 4,
        };

    private static Texture2DAtlas Atlas(int page = 32, int min = 8) =>
        new(
            page,
            min,
            new TextureSamplerState(FilterMode.Trilinear, TextureWrapMode.Clamp, TextureWrapMode.Mirror, TextureWrapMode.Repeat, 7, -0f)
        );

    private static bool SameRect(RectInt a, RectInt b) => a.x == b.x && a.y == b.y && a.width == b.width && a.height == b.height;

    private static void RegionContracts()
    {
        Trace.Reset();
        foreach (int page in new[] { int.MinValue, -1, 0, int.MaxValue })
        foreach (int w in new[] { int.MinValue, -7, -1, 0, 1, 7, 16, int.MaxValue })
        {
            var region = Region(page, int.MaxValue, -3, w, 9);
            Check(
                Page(region) == page && SameRect(Rect(region), new RectInt(int.MaxValue, -3, w, 9)),
                "region constructor and copy accessors"
            );
            foreach (int size in new[] { int.MinValue, -1, 0, 4, int.MaxValue })
                Check((bool)Call(region, "Fits", new Vector2Int(size, 8)) == (w >= size), "inclusive signed region fit");
            foreach (bool width in new[] { false, true })
            {
                var split = (ITuple)Call(region, "Split", width);
                var first = Rect(split[0]);
                var second = Rect(split[1]);
                int halfWidth = width ? w / 2 : w,
                    halfHeight = width ? 9 : 4;
                Check(
                    Page(split[0]) == page
                        && Page(split[1]) == page
                        && first.width == halfWidth
                        && first.height == halfHeight
                        && SameRect(first, new RectInt(int.MaxValue, -3, halfWidth, halfHeight))
                        && SameRect(
                            second,
                            new RectInt(unchecked(int.MaxValue + (width ? halfWidth : 0)), width ? -3 : 1, halfWidth, halfHeight)
                        ),
                    "region split truncation, offset wrap and odd remainder behavior"
                );
            }
        }
        Check((bool)Call(Region(0, 0, 0, 64, 64), "IsBetterThan", Region(1, 0, 0, 4, 4)), "lower page outranks smaller area");
        Check(!(bool)Call(Region(0, 0, 0, 4, 8), "IsBetterThan", Region(0, 99, 99, 8, 4)), "area tie ignores location");
        Check((bool)Call(Region(0, 0, 0, 65536, 65536), "IsBetterThan", Region(0, 0, 0, 4, 4)), "area arithmetic wraps");
    }

    private static void ConstructionAndAllocation()
    {
        Trace.Reset();
        foreach ((int page, int min) in new[] { (0, 4), (3, 4), (16, 0), (16, 2), (16, 3), (16, 32), (-8, 4), (int.MinValue, 4) })
            Throws<ArgumentException>(() => Atlas(page, min), "invalid atlas sizes");
        for (int power = 2; power <= 20; power++)
        {
            int min = 1 << power;
            var atlas = Atlas(min, min);
            Check(
                Read<int>(atlas, "_pageMipCount") == power - 1 && Read<int>(atlas, "_pageCount") == 0 && atlas.Array is null,
                "mip count from block-adjusted logarithm"
            );
            foreach (int size in new[] { -1, 0, 1, min - 1, min, min + 1 })
                Check((bool)Call(atlas, "IsRegionSize", size) == (size == min), "region size domain");
        }
        var a = Atlas(16, 4);
        var free = Free(a);
        free.Add(Region(2, 0, 0, 4, 4));
        free.Add(Region(0, 0, 0, 16, 16));
        free.Add(Region(0, 4, 0, 8, 8));
        free.Add(Region(0, 0, 0, 8, 8));
        Check((int)Call(a, "BestFree", new Vector2Int(4, 4)) == 2, "best lower page then smaller area then first tie");
        var taken = Call(a, "TakeFree", 1);
        Check(Rect(taken).width == 16 && free.Count == 3 && Rect(free[1]).width == 8, "free removal preserves order");
        Throws<ArgumentOutOfRangeException>(() => Call(a, "TakeFree", -1), "invalid free index");
        free.Clear();
        var r = Call(a, "Allocate", new Vector2Int(4, 8));
        Check(Page(r) == 0 && SameRect(Rect(r), new RectInt(0, 0, 4, 8)) && free.Count == 3, "binary splitting result");
        Check(
            SameRect(Rect(free[0]), new RectInt(8, 0, 8, 16))
                && SameRect(Rect(free[1]), new RectInt(4, 0, 4, 16))
                && SameRect(Rect(free[2]), new RectInt(0, 8, 4, 8)),
            "aspect ratio split order and second halves"
        );
        free.Clear();
        free.Add(Region(0, 0, 0, 4, 4));
        free.Add(Region(0, 4, 0, 4, 4));
        r = Call(a, "Allocate", new Vector2Int(8, 4));
        Check(Page(r) == 1, "adjacent freed regions are not coalesced");
        var invalid = Atlas(8, 4);
        Throws<DivideByZeroException>(() => Call(invalid, "Allocate", new Vector2Int(0, 0)), "private zero size division");
        Check(Read<int>(invalid, "_pageCount") == 1, "page increment precedes invalid allocation failure");
        var order = Atlas(8, 4);
        Set(order, "_pageSize", int.MinValue);
        Throws<OverflowException>(() => Call(order, "Allocate", new Vector2Int(0, -1)), "height division occurs before width division");
        Set(order, "_pageCount", int.MaxValue);
        r = Call(order, "AddPage");
        Check(Page(r) == int.MaxValue && Read<int>(order, "_pageCount") == int.MinValue, "wrapping page count");
    }

    private static void ReferencesValidationAndPacking()
    {
        Trace.Reset();
        var atlas = Atlas(32, 4);
        var first = Tex(4, 8);
        atlas.Add(first);
        Check(atlas.Page(first) == 0 && SameRect(Rect(Regions(atlas)[first]), new RectInt(0, 0, 4, 8)), "first texture placement");
        var uv = atlas.ScaleOffset(first);
        Check(uv.x == 0.125f && uv.y == 0.25f && uv.z == 0 && uv.w == 0, "scale then offset ordering");
        first.Width = 3;
        Trace.Events.Clear();
        atlas.Add(first);
        Check(
            Trace.Events.Count == 0 && Read<Dictionary<Texture2D, int>>(atlas, "_refs")[first] == 2,
            "duplicate ref bypasses revalidation"
        );
        first.Width = 4;
        atlas.RemoveRef(first);
        Check(Regions(atlas).Contains(first), "positive refs keep region");
        atlas.RemoveRef(first);
        Check(
            Regions(atlas).Count == 0 && Free(atlas).Count > 0 && Read<int>(atlas, "_pageCount") == 1,
            "final release frees without shrinking page count"
        );
        var second = Tex(4, 8);
        atlas.Add(second);
        Check(atlas.Page(second) == 0 && Rect(Regions(atlas)[second]).x == 0, "freed region reused");
        Throws<KeyNotFoundException>(() => atlas.Page(first), "missing page throws");
        Throws<KeyNotFoundException>(() => atlas.ScaleOffset(first), "missing offset throws");
        Throws<ArgumentNullException>(() => atlas.Invalidate(null), "invalidate null key");
        atlas.Invalidate(first);
        Throws<ArgumentException>(() => atlas.Add(null), "add null validation");
        var dead = Tex();
        dead.NativeAlive = false;
        Throws<ArgumentException>(() => atlas.Add(dead), "add destroyed validation");
        Trace.Events.Clear();
        var invalid = Tex(3, 8);
        var failure = Throws<ArgumentException>(() => atlas.Validate(invalid), "width validation");
        Check(
            failure.ParamName == "texture" && Trace.Events.SequenceEqual(new[] { "width", "name" }),
            "width failure short-circuits height and format"
        );
        var mismatch = Tex();
        mismatch.Format = GraphicsFormat.R8G8B8A8_SRGB;
        Throws<ArgumentException>(() => atlas.Add(mismatch), "format mismatch");
        Check(!Regions(atlas).Contains(mismatch), "mismatch does not allocate");
        second.Format = GraphicsFormat.R8G8B8A8_SRGB;
        atlas.Invalidate(second);
        Check(Regions(atlas).Contains(second), "same-size invalidation does not revalidate format");
        var before = Rect(Regions(atlas)[second]);
        int freeBefore = Free(atlas).Count;
        second.Width = 8;
        Throws<ArgumentException>(() => atlas.Invalidate(second), "resized invalidation validates first");
        Check(
            Free(atlas).Count == freeBefore && SameRect(Rect(Regions(atlas)[second]), before),
            "failed resize validation preserves old region"
        );
        second.Format = GraphicsFormat.R8G8B8A8_UNorm;
        atlas.Invalidate(second);
        Check(Rect(Regions(atlas)[second]).width == 8, "resized texture gets replacement region");
        var sentinel = Atlas();
        var none = Tex();
        none.Format = GraphicsFormat.None;
        sentinel.Validate(none);
        sentinel.Validate(Tex());
        Check(Read<GraphicsFormat>(sentinel, "_format") == GraphicsFormat.R8G8B8A8_UNorm, "None remains unset format sentinel");

        var random = new Random(13);
        var packed = Atlas(64, 4);
        var live = new List<Texture2D>();
        for (int i = 0; i < 180; i++)
        {
            if (live.Count > 0 && random.Next(3) == 0)
            {
                int remove = random.Next(live.Count);
                packed.RemoveRef(live[remove]);
                live.RemoveAt(remove);
            }
            else
            {
                var texture = Tex(1 << random.Next(2, 6), 1 << random.Next(2, 6));
                packed.Add(texture);
                live.Add(texture);
            }
            foreach (var texture in live)
            {
                var region = Regions(packed)[texture];
                var rect = Rect(region);
                Check(
                    rect.x >= 0
                        && rect.y >= 0
                        && rect.x + rect.width <= 64
                        && rect.y + rect.height <= 64
                        && rect.width == texture.Width
                        && rect.height == texture.Height,
                    "packing model bounds and exact requested size"
                );
                foreach (var other in live)
                {
                    if (ReferenceEquals(texture, other) || packed.Page(texture) != packed.Page(other))
                        continue;
                    var rhs = Rect(Regions(packed)[other]);
                    Check(
                        rect.x + rect.width <= rhs.x
                            || rhs.x + rhs.width <= rect.x
                            || rect.y + rect.height <= rhs.y
                            || rhs.y + rhs.height <= rect.y,
                        "packing model disjoint live rectangles"
                    );
                }
            }
        }
    }

    private static void MipsCopiesAndDisposal()
    {
        Trace.Reset();
        var atlas = Atlas(32, 8);
        Check(!atlas.UpdateIfNeeded(out bool changed) && !changed && Texture2DArray.Created.Count == 0, "empty atlas avoids allocation");
        var small = Tex();
        atlas.Add(small);
        Trace.Reset();
        Check(atlas.UpdateIfNeeded(out changed) && changed, "first array creation");
        var original = atlas.Array;
        Check(
            original.Width == 32
                && original.Depth == 1
                && original.Mips == 2
                && (int)original.CreationFlags == 5
                && (int)original.Flags == 61
                && original.Filter == FilterMode.Trilinear
                && original.Aniso == 7
                && !original.UpdateMipmaps
                && original.MadeUnreadable,
            "array construction and actual sampler arguments"
        );
        Check(
            Graphics.RegionCopies.Count == 2
                && Graphics.RegionCopies[0].Width == 8
                && Graphics.RegionCopies[1].Width == 4
                && Graphics.RegionCopies.All(c => c.SourceSlice == 0 && c.SourceX == 0 && c.SourceY == 0 && c.DestinationSlice == 0),
            "source copy mip dimensions"
        );
        Check(!atlas.UpdateIfNeeded(out changed) && !changed, "clean atlas no-op");
        var large = Tex(32, 32);
        atlas.Add(large);
        Trace.Reset();
        atlas.UpdateIfNeeded(out changed);
        Check(
            changed
                && atlas.Array.Depth == 2
                && Graphics.RegionCopies.Count == 4
                && Graphics.RegionCopies.Take(2).All(c => ReferenceEquals(c.Source, original))
                && Graphics.RegionCopies.Skip(2).All(c => ReferenceEquals(c.Source, large)),
            "page growth copies prior pages then new source"
        );
        Check(
            !original.NativeAlive && Trace.Events.IndexOf("destroy") < Trace.Events.LastIndexOf("regionCopy"),
            "old array destroyed before dirty source copies"
        );
        atlas.MinMipLimit = 1;
        Trace.Reset();
        atlas.UpdateIfNeeded(out changed);
        Check(
            changed
                && atlas.Array.Width == 16
                && atlas.Array.Mips == 1
                && Graphics.RegionCopies.Count == 2
                && Graphics.RegionCopies.All(c => c.Source is Texture2DArray && c.SourceMip == 1 && c.Width == 16),
            "coarser array preserves prior pages with mip offset"
        );
        atlas.MinMipLimit = 0;
        Trace.Reset();
        atlas.UpdateIfNeeded(out changed);
        Check(
            changed && Graphics.RegionCopies.Count == 4 && Graphics.RegionCopies.All(c => c.Source is Texture2D),
            "finer array marks every source dirty"
        );
        atlas.Invalidate(small);
        small.NativeAlive = false;
        Trace.Reset();
        Check(
            atlas.UpdateIfNeeded(out changed)
                && !changed
                && Graphics.RegionCopies.Count == 0
                && Read<HashSet<Texture2D>>(atlas, "_dirty").Count == 0,
            "destroyed dirty source skipped but content change returned"
        );
        small.NativeAlive = true;
        var high = Tex(8, 8, 3);
        atlas.Add(high);
        atlas.UpdateIfNeeded(out changed);
        Check(Read<int>(atlas, "_sourceMipLimit") == 3 && Read<int>(atlas, "_mipLimit") == 1, "source limit clamps to array mip range");
        atlas.RemoveRef(high);
        atlas.MinMipLimit = int.MinValue;
        Check((int)Call(atlas, "GetArrayMipLimit") == 1, "removed source leaves sticky source limit");
        small.ActiveMip = 3;
        atlas.Invalidate(small);
        Trace.Reset();
        atlas.UpdateIfNeeded(out changed);
        Check(Graphics.RegionCopies[0].SourceMip == -2, "source copy preserves negative offset after active limit changes");
        atlas.RemoveRef(large);
        atlas.RemoveRef(small);
        var retained = atlas.Array;
        Trace.Reset();
        Check(
            !atlas.UpdateIfNeeded(out changed) && !changed && ReferenceEquals(atlas.Array, retained),
            "empty atlas retains existing array"
        );
        atlas.Add(Tex());
        atlas.Dispose();
        Check(atlas.Array is null && !retained.NativeAlive && Regions(atlas).Count == 1, "dispose destroys only array and retains packing");
        atlas.UpdateIfNeeded(out changed);
        Check(changed && atlas.Array is not null, "atlas can rebuild after disposal");
        Trace.Reset();
        atlas.Dispose();
        atlas.Dispose();
        Check(Trace.Events.SequenceEqual(new[] { "destroy", "destroy" }), "repeated disposal invokes SafeDestroy even on null");
    }

    private static void PartialFailuresAndLiveReads()
    {
        Trace.Reset();
        var atlas = Atlas(16, 8);
        var first = Tex(16, 16);
        atlas.Add(first);
        atlas.UpdateIfNeeded(out _);
        var old = atlas.Array;
        var second = Tex(16, 16);
        atlas.Add(second);
        bool changed = true;
        Trace.Calling = (name, _) =>
        {
            if (name == "regionCopy")
            {
                Check(!ReferenceEquals(atlas.Array, old), "replacement published before page copies");
                throw new ApplicationException();
            }
        };
        Throws<ApplicationException>(() => atlas.UpdateIfNeeded(out changed), "page copy failure");
        var replacement = atlas.Array;
        Check(
            !changed && !ReferenceEquals(replacement, old) && old.NativeAlive && Read<int>(atlas, "_mipLimit") == 0,
            "failed rebuild retains published replacement and old array unfreed"
        );
        Trace.Calling = null;
        Trace.Reset();
        atlas.UpdateIfNeeded(out changed);
        Check(
            !changed
                && ReferenceEquals(atlas.Array, replacement)
                && old.NativeAlive
                && Graphics.RegionCopies.All(c => c.Source is Texture2D),
            "same-limit retry skips prior page copy after partial publication"
        );
        atlas.MinMipLimit = 1;
        var current = atlas.Array;
        Trace.Calling = (name, _) =>
        {
            if (name == "arrayApply")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => atlas.UpdateIfNeeded(out changed), "creation Apply failure");
        Check(
            ReferenceEquals(atlas.Array, current) && current.NativeAlive && Texture2DArray.Created.Last().NativeAlive,
            "creation failure before publication leaves fresh object unowned"
        );
        Trace.Calling = null;
        atlas.UpdateIfNeeded(out changed);
        var beforeDispose = atlas.Array;
        Trace.Calling = (name, _) =>
        {
            if (name == "destroy")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => atlas.Dispose(), "destroy failure");
        Check(ReferenceEquals(atlas.Array, beforeDispose), "failed destroy retains handle for retry");
        Trace.Calling = null;
        atlas.Dispose();
        Check(atlas.Array is null, "dispose retry succeeds");
        var addFailure = Atlas();
        var t = Tex();
        Trace.Calling = (name, _) =>
        {
            if (name == "activeMip")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => addFailure.Add(t), "source mip query after placement");
        Check(
            Regions(addFailure).Contains(t)
                && Read<Dictionary<Texture2D, int>>(addFailure, "_refs")[t] == 1
                && Read<HashSet<Texture2D>>(addFailure, "_dirty").Contains(t),
            "failed mip query retains region ref and dirty mutation"
        );
        Trace.Calling = null;
        Trace.Events.Clear();
        addFailure.Add(t);
        Check(
            Trace.Events.Count == 0 && Read<Dictionary<Texture2D, int>>(addFailure, "_refs")[t] == 2,
            "duplicate add does not retry failed mip query"
        );
        var corrupted = Atlas();
        var c = Tex();
        corrupted.Add(c);
        Regions(corrupted).Clear();
        Throws<KeyNotFoundException>(() => corrupted.RemoveRef(c), "missing region after ref removal");
        Check(Read<Dictionary<Texture2D, int>>(corrupted, "_refs").Count == 0, "reference removal precedes missing region failure");
        var live = Atlas(16, 8);
        var source = Tex();
        live.Add(source);
        live.UpdateIfNeeded(out _);
        var region = Regions(live)[source];
        Trace.Reset();
        int copies = 0;
        Trace.Calling = (name, _) =>
        {
            if (name == "regionCopy" && ++copies == 1)
                Set(live, "_mipLimit", 1);
        };
        Call(live, "CopyToPage", source, region);
        Check(
            Graphics.RegionCopies.Count == 2 && Graphics.RegionCopies[1].Width == 2,
            "copy caches count and rect but rereads atlas mip each iteration"
        );
        Trace.Calling = null;
        var a = new Texture2DArray(16, 16, 2, GraphicsFormat.None, 0, 3, default);
        var b = new Texture2DArray(16, 16, 2, GraphicsFormat.None, 0, 3, default);
        int reads = 0;
        b.MipsRead = () => ++reads == 1 ? 3 : 1;
        Trace.Reset();
        Call(typeof(Texture2DAtlas), "CopyPages", a, b, 2);
        Check(
            Graphics.RegionCopies.Count == 2
                && Graphics.RegionCopies.All(x => x.SourceMip == 2 && x.Width == 16)
                && Trace.Events.Count(x => x == "depth") == 3,
            "page copy rereads source depth and destination mip count"
        );
        var mutation = Atlas(32, 8);
        var x = Tex();
        mutation.Add(x);
        mutation.UpdateIfNeeded(out _);
        mutation.Invalidate(x);
        Trace.Calling = (name, _) =>
        {
            if (name == "regionCopy")
            {
                Trace.Calling = null;
                mutation.Add(Tex());
            }
        };
        Throws<InvalidOperationException>(() => mutation.UpdateIfNeeded(out _), "reentrant dirty mutation invalidates enumerator");
        Check(Read<HashSet<Texture2D>>(mutation, "_dirty").Count == 2, "enumerator failure skips dirty clear");
        Trace.Calling = null;
    }

    private static void Main()
    {
        RegionContracts();
        ConstructionAndAllocation();
        ReferencesValidationAndPacking();
        MipsCopiesAndDisposal();
        PartialFailuresAndLiveReads();
        Console.WriteLine($"RENDERSTACK_TEXTURE_ATLAS_MANAGED_OK checks={checks}");
    }
}
