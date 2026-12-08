using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using RenderStackStructure.Volumes;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception(label + " log=" + string.Join(",", Probe.Log));
    }

    private static void Equal(float actual, float expected, string label) =>
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), label);

    private static object Invoke(object instance, string name, params object[] args)
    {
        try
        {
            MethodInfo method = instance
                .GetType()
                .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
                .Single(m => m.Name == name && m.GetParameters().Length == args.Length);
            return method.Invoke(instance, args);
        }
        catch (TargetInvocationException error)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true, label);
            return;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static RenderStackVolumeZone Zone()
    {
        VolumeZoneGeometry.Reset();
        Probe.Log.Clear();
        return new RenderStackVolumeZone { Transform = new Transform() };
    }

    private static void BindTo(RenderStackVolumeZone zone, RenderStackVolume volume) => Invoke(zone, "BindTo", volume);

    private static void ConstructorsAndWeight()
    {
        MonoBehaviour.Constructed = component =>
        {
            if (component is RenderStackVolumeZone z)
                Check(z.AllOpaque == 1, "zone fields before external base");
            if (component is RenderStackPlayerVolume p)
                Equal(p.Weight, 1f, "player weight before external base");
        };
        RenderStackVolume.Constructed = volume =>
        {
            if (volume is RenderStackPlayerVolume p)
                Equal(p.Weight, 1f, "player fields before volume constructor");
        };
        var zone = Zone();
        var player = new RenderStackPlayerVolume();
        var global = new RenderStackGlobalVolume();
        Check(!player.IsLocal && global.IsGlobal, "existing derived accessors");
        Equal(zone.BlendDistance, 0, "default distance");
        MonoBehaviour.Constructed = null;
        RenderStackVolume.Constructed = null;
        float[] values =
        {
            float.NegativeInfinity,
            -12,
            -0f,
            0f,
            float.Epsilon,
            0.5f,
            1f,
            2f,
            float.PositiveInfinity,
            float.NaN,
            BitConverter.Int32BitsToSingle(unchecked((int)0xFFC01234)),
        };
        foreach (float value in values)
        {
            player.Weight = value;
            float expected =
                value < 0 ? 0
                : value > 1 ? 1
                : value;
            Equal(player.Weight, expected, "weight clamp bits");
        }
    }

    private static void Opacities()
    {
        var zone = Zone();
        int changed = 0;
        zone.BlendChanged += z =>
        {
            Check(ReferenceEquals(z, zone), "blend sender");
            changed++;
        };
        zone.SetOpacity(1);
        Check(changed == 0, "unchanged full opacity");
        float[] values = { -3, -0f, 0f, float.Epsilon, 0.25f, 1f, 3f, float.NegativeInfinity, float.PositiveInfinity, float.NaN };
        foreach (float value in values)
        {
            float expected =
                value < 0 ? 0
                : value > 1 ? 1
                : value;
            zone.SetOpacity(0.75f);
            int before = changed;
            zone.SetOpacity(value);
            Check(changed == before + 1, "broadcast changed exactly once");
            for (int i = 0; i < 8; i++)
                Equal(zone.GetOpacity((RenderStackVolumeZone.Corner)i), expected, "broadcast opacity bits");
            before = changed;
            zone.SetOpacity(value);
            Check(changed == before + (float.IsNaN(value) ? 1 : 0), "NaN changes and ordered equality");
            Check(zone.AllOpaque == (expected == 1 ? 1 : 0), "exact all opaque");
        }
        zone.SetOpacity(0.2f, 0.7f);
        for (int i = 0; i < 8; i++)
            Equal(zone.GetOpacity((RenderStackVolumeZone.Corner)i), i < 4 ? 0.2f : 0.7f, "layer broadcasts");
        for (int i = 0; i < 8; i++)
        {
            zone.SetOpacity((RenderStackVolumeZone.Corner)i, i / 8f);
            Equal(zone.GetOpacity((RenderStackVolumeZone.Corner)i), i / 8f, "corner routing");
        }
        foreach (int i in new[] { int.MinValue, -1, 8, 9, int.MaxValue })
        {
            int before = changed;
            Throws<IndexOutOfRangeException>(() => zone.SetOpacity((RenderStackVolumeZone.Corner)i, 0.5f), "invalid corner setter");
            Throws<IndexOutOfRangeException>(() => zone.GetOpacity((RenderStackVolumeZone.Corner)i), "invalid corner getter");
            Check(changed == before, "invalid corner before event");
        }
        zone.SetOpacity(1f);
        zone.SetOpacity(RenderStackVolumeZone.Corner.TopFrontRight, BitConverter.Int32BitsToSingle(0x3F7FFFFF));
        Check(zone.AllOpaque == 0, "all opaque uses exact equality");
        var copy = zone.BottomOpacity;
        copy.x = 0;
        Equal(zone.BottomOpacity.x, 1, "struct getter copy");
        zone.SetOpacity(0f);
        zone.SetOpacity(-0f);
        Equal(zone.BottomOpacity.x, 0f, "equal signed zero preserves old bits");
        Action<RenderStackVolumeZone> throwing = _ => throw new ApplicationException();
        zone.BlendChanged += throwing;
        Throws<ApplicationException>(() => zone.SetOpacity(0.3f), "blend callback failure");
        Equal(zone.BottomOpacity.x, 0.3f, "both vectors committed before callback failure");
        Equal(zone.TopOpacity.w, 0.3f, "top committed");
    }

    private static void Events()
    {
        var z = Zone();
        var calls = new List<int>();
        Action<RenderStackVolumeZone> a = _ => calls.Add(1),
            b = _ => calls.Add(2);
        z.BlendChanged += a;
        z.BlendChanged += b;
        z.BlendChanged += a;
        z.BlendChanged -= a;
        z.BlendChanged += null;
        z.BlendChanged -= null;
        z.SetOpacity(0.5f);
        Check(calls.SequenceEqual(new[] { 1, 2 }), "remove last matching delegate");
        calls.Clear();
        Action<RenderStackVolumeZone> late = _ => calls.Add(3);
        Action<RenderStackVolumeZone> mutate = _ =>
        {
            calls.Add(4);
            z.BlendChanged -= b;
            z.BlendChanged += late;
        };
        z.BlendChanged += mutate;
        z.SetOpacity(0.4f);
        Check(calls.SequenceEqual(new[] { 1, 2, 4 }), "snapshot multicast during subscription mutation");
        var concurrent = Zone();
        int count = 0;
        Action<RenderStackVolumeZone>[] handlers = Enumerable
            .Range(0, 64)
            .Select(_ => new Action<RenderStackVolumeZone>(x => System.Threading.Interlocked.Increment(ref count)))
            .ToArray();
        Parallel.ForEach(handlers, h => concurrent.BlendChanged += h);
        concurrent.SetOpacity(0.5f);
        Check(count == 64, "CAS concurrent add");
        Parallel.ForEach(handlers, h => concurrent.BlendChanged -= h);
        concurrent.SetOpacity(0.4f);
        Check(count == 64, "CAS concurrent remove");
        int geometry = 0;
        Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> g = (_, _) => geometry++;
        Parallel.For(0, 64, _ => concurrent.GeometryChanged += g);
        concurrent.NotifyTransformChanged();
        Check(geometry == 64, "geometry CAS adds");
        Parallel.For(0, 64, _ => concurrent.GeometryChanged -= g);
        concurrent.NotifyTransformChanged();
        Check(geometry == 64, "geometry CAS removes");
    }

    private static void Preparation()
    {
        var z = Zone();
        int events = 0;
        z.GeometryChanged += (sender, data) =>
        {
            Check(ReferenceEquals(z, sender), "geometry sender");
            Equal(z.BlendDistance, data.Distance, "distance committed before callback");
            events++;
            Probe.Log.Add("geometry");
        };
        z.BlendDistance = 0f;
        Check(VolumeZoneGeometry.Serial == 0, "equal distance avoids preparation");
        Probe.Log.Clear();
        z.BlendDistance = 2f;
        Check(
            Probe.Log.SequenceEqual(new[] { "transform", "local", "transform", "world", "create", "geometry" }),
            "matrix and event order"
        );
        Check(VolumeZoneGeometry.LastLocal.Marker == 11 && VolumeZoneGeometry.LastWorld.Marker == 22, "matrix argument mapping");
        z.BlendDistance = -2;
        Equal(z.BlendDistance, 0, "distance clamps negative");
        z.BlendDistance = -0f;
        Equal(z.BlendDistance, 0, "unchanged zero retains bits");
        z.BlendDistance = float.NaN;
        Check(float.IsNaN(z.BlendDistance), "distance preserves NaN");
        int before = events;
        z.BlendDistance = float.NaN;
        Check(events == before + 1, "NaN distance prepares repeatedly");
        z.BlendDistance = 3;
        VolumeZoneGeometry.Success = false;
        Probe.Log.Clear();
        try
        {
            z.BlendDistance = 4;
            throw new Exception("no geometry failure");
        }
        catch (InvalidOperationException e)
        {
            Check(e.Message == "Volume zone fixture has invalid geometry", "geometry error message");
        }
        Equal(z.BlendDistance, 3, "preparation failure before commit");
        Check(Probe.Log.TakeLast(2).SequenceEqual(new[] { "name", "message" }), "name before error message");
        VolumeZoneGeometry.Success = true;
        Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> fail = (_, _) => throw new ApplicationException();
        z.GeometryChanged += fail;
        Throws<ApplicationException>(() => z.BlendDistance = 5, "geometry callback throws");
        Equal(z.BlendDistance, 5, "callback failure after commit");
        z.GeometryChanged -= fail;
        before = VolumeZoneGeometry.Serial;
        z.NotifyTransformChanged();
        Check(VolumeZoneGeometry.Serial == before + 1, "notify always prepares");
        var noHandlers = Zone();
        noHandlers.NotifyTransformChanged();
        Check(VolumeZoneGeometry.Serial == 1, "prepare even with no handlers");
        noHandlers.Transform.LocalRead = () => throw new ApplicationException();
        Probe.Log.Clear();
        Throws<ApplicationException>(() => noHandlers.BlendDistance = 9, "first matrix failure");
        Equal(noHandlers.BlendDistance, 0, "matrix failure before commit");
        Check(!Probe.Log.Contains("world") && !Probe.Log.Contains("create"), "matrix failure order");
        var first = new Transform { Local = new Matrix4x4(31) };
        var second = new Transform { World = new Matrix4x4(42) };
        int reads = 0;
        noHandlers.TransformRead = () => ++reads == 1 ? first : second;
        noHandlers.NotifyTransformChanged();
        Check(
            reads == 2 && VolumeZoneGeometry.LastLocal.Marker == 31 && VolumeZoneGeometry.LastWorld.Marker == 42,
            "transform independently read twice"
        );
    }

    private static void Binding()
    {
        var z = Zone();
        var a = new RenderStackVolume();
        var b = new RenderStackVolume();
        BindTo(z, a);
        Check(ReferenceEquals(z.Volume, a) && a.Zones.Contains(z), "initial registration");
        a.Removed = _ => Check(ReferenceEquals(z.Volume, a), "old pointer during remove");
        b.Added = _ => Check(ReferenceEquals(z.Volume, b), "new pointer during add");
        Probe.Log.Clear();
        BindTo(z, b);
        Check(Probe.Log.SequenceEqual(new[] { "active", "remove", "add" }), "remove then assign then add");
        Probe.Log.Clear();
        BindTo(z, b);
        Check(Probe.Log.SequenceEqual(new[] { "active" }), "reference same no-op after active read");
        b.Removed = _ => throw new ApplicationException();
        Throws<ApplicationException>(() => BindTo(z, a), "remove callback failure");
        Check(ReferenceEquals(z.Volume, b), "remove failure retains pointer");
        b.Removed = null;
        a.Added = _ => throw new ApplicationException();
        Throws<ApplicationException>(() => BindTo(z, a), "add callback failure");
        Check(ReferenceEquals(z.Volume, a), "add failure retains new pointer");
        a.Added = null;
        a.NativeAlive = false;
        Probe.Log.Clear();
        BindTo(z, b);
        Check(!Probe.Log.Contains("remove") && ReferenceEquals(z.Volume, b), "destroyed old truthiness");
        z.Active = false;
        BindTo(z, a);
        Check(z.Volume is null && !b.Zones.Contains(z), "inactive coerces target null");
        z.Active = true;
        BindTo(z, b);
        var c = new RenderStackVolume();
        b.Removed = _ =>
        {
            b.Removed = null;
            BindTo(z, c);
        };
        BindTo(z, a);
        Check(
            ReferenceEquals(z.Volume, a) && c.Zones.Contains(z),
            "reentrant removal preserves selected candidate and observable prior side effect"
        );
        Invoke(z, "OnDisable");
        Check(z.Volume is null, "disable unbinds");
    }

    private static void ParentSearch()
    {
        var z = Zone();
        var near = new Transform();
        var far = new Transform();
        z.Transform.Parent = near;
        near.Parent = far;
        var a = new RenderStackVolume();
        var b = new RenderStackVolume();
        far.GameObject.Volume = a;
        z.Bind(null);
        Check(ReferenceEquals(z.Volume, a), "walk empty parents");
        near.GameObject.Volume = b;
        z.Bind(null);
        Check(ReferenceEquals(z.Volume, b), "nearest local volume");
        b.Local = false;
        z.Bind(null);
        Check(z.Volume is null, "nonlocal ancestor stops climb");
        z.Bind(b);
        Check(ReferenceEquals(z.Volume, a), "excluded ancestor continues");
        z.GameObject.Volume = b;
        Probe.Log.Clear();
        z.Bind(null);
        Check(z.Volume is null && !Probe.Log.Contains("parent"), "own nonexcluded volume boundary");
        z.Bind(b);
        Check(ReferenceEquals(z.Volume, a), "own excluded volume permits parent traversal");
        z.GameObject.Volume = null;
        near.GameObject.Volume = null;
        near.NativeAlive = false;
        z.Bind(null);
        Check(z.Volume is null, "destroyed parent terminates");
        near.NativeAlive = true;
        Invoke(z, "OnEnable");
        Check(ReferenceEquals(z.Volume, a), "enable binds through hierarchy");
        var first = Zone();
        var second = Zone();
        var third = Zone();
        first.Transform.Parent = far;
        second.Transform.Parent = far;
        second.Active = false;
        third.Transform.Parent = far;
        int notify = 0;
        first.GeometryChanged += (_, _) => notify++;
        second.GeometryChanged += (_, _) => notify += 100;
        third.GeometryChanged += (_, _) => notify++;
        z.Children = new[] { first, second, third };
        Probe.Log.Clear();
        Invoke(z, "OnTransformParentChanged");
        Check(
            notify == 2 && ReferenceEquals(first.Volume, a) && second.Volume is null && ReferenceEquals(third.Volume, a),
            "children bind and active bound notifications"
        );
        first.GeometryChanged += (_, _) => throw new ApplicationException();
        BindTo(third, null);
        Throws<ApplicationException>(() => Invoke(z, "OnTransformParentChanged"), "child callback failure stops loop");
        Check(third.Volume is null, "later child untouched after failure");
    }

    private static void OptionalDefaults()
    {
        var zone = Zone();
        var parent = new Transform();
        var volume = new RenderStackVolume();
        parent.GameObject.Volume = volume;
        zone.Transform.Parent = parent;
        MethodInfo bind = typeof(RenderStackVolumeZone).GetMethod("Bind");
        MethodInfo find = typeof(RenderStackVolumeZone).GetMethod("FindVolume", BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (MethodInfo method in new[] { bind, find })
        {
            ParameterInfo parameter = method.GetParameters()[0];
            Check(
                parameter.IsOptional && parameter.HasDefaultValue && parameter.DefaultValue is null,
                "metadata-backed null reflection default"
            );
        }
        zone.Bind();
        Check(ReferenceEquals(zone.Volume, volume), "omitted public argument uses null");
        Invoke(zone, "OnDisable");
        bind.Invoke(zone, new object[] { Type.Missing });
        Check(ReferenceEquals(zone.Volume, volume), "public default binder resolves null");
        Check(ReferenceEquals(find.Invoke(zone, new object[] { Type.Missing }), volume), "private default binder resolves null");
    }

    private static void Main()
    {
        ConstructorsAndWeight();
        Opacities();
        Events();
        Preparation();
        Binding();
        ParentSearch();
        OptionalDefaults();
        Console.WriteLine($"RENDERSTACK_VOLUME_COMPONENTS_MANAGED_OK checks={checks}");
    }
}
