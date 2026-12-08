using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " log=" + string.Join(",", Probe.Log));
    }

    private static void Call(object value, string name)
    {
        Type owner = value is RenderStackVolumeZone ? typeof(RenderStackVolumeZone) : typeof(RenderStackVolume);
        try
        {
            owner.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(value, null);
        }
        catch (TargetInvocationException e)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
        }
    }

    private static void Throws(Action action, string label)
    {
        try
        {
            action();
        }
        catch (ApplicationException)
        {
            Check(true, label);
            return;
        }
        throw new Exception("missing failure " + label);
    }

    private static RenderStackVolumeZone Child(RenderStackVolume volume)
    {
        var parent = new Transform();
        parent.GameObject.Volume = volume;
        return new RenderStackVolumeZone { Transform = new Transform { Parent = parent } };
    }

    private static RenderStackVolumeSystem Registered(RenderStackVolume volume) =>
        (RenderStackVolumeSystem)
            typeof(RenderStackVolume).GetField("_registeredSystem", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(volume);

    private static void Main()
    {
        var system = new RenderStackVolumeSystem();
        RenderStackInstance.VolumeSystem = system;
        var local = new RenderStackVolume();
        var zone = Child(local);
        local.Children = new[] { zone };
        local.ConfigurationChanged += () =>
        {
            Check(local.Zones.Contains(zone), "actual Add before configuration callback");
            Probe.Log.Add("attached");
        };
        system.Adding = v =>
            Check(ReferenceEquals(zone.Volume, local) && local.Zones.Contains(zone), "enable attaches zones before system registration");
        Action enabled = () => Probe.Log.Add("enabled");
        RenderStackVolume.EnabledChanged += enabled;
        Probe.Log.Clear();
        Call(local, "OnEnable");
        Check(
            ReferenceEquals(zone.Volume, local) && local.Zones.Count == 1 && ReferenceEquals(Registered(local), system),
            "actual lifecycle attachment and registration"
        );
        Check(
            Probe.Log.IndexOf("attached") < Probe.Log.IndexOf("systemAdd") && Probe.Log.IndexOf("systemAdd") < Probe.Log.IndexOf("enabled"),
            "enable callback order"
        );
        int count = local.Zones.Count;
        zone.Bind(null);
        Check(local.Zones.Count == count, "no duplicate attachment on same target");
        Probe.Log.Clear();
        Call(local, "OnDisable");
        Check(Registered(local) is null && Probe.Log.SequenceEqual(new[] { "systemRemove", "enabled" }), "disable unregister then event");
        Check(ReferenceEquals(zone.Volume, local) && local.Zones.Count == 1, "volume disable does not unbind zone");
        RenderStackVolume.EnabledChanged -= enabled;

        var old = new RenderStackVolume();
        var next = new RenderStackVolume();
        var moved = Child(old);
        moved.Bind(null);
        Action removeFailure = () =>
        {
            Check(
                old.Zones.Count == 0 && ReferenceEquals(moved.Volume, old),
                "Remove mutates actual list before callback with old pointer"
            );
            throw new ApplicationException();
        };
        old.ConfigurationChanged += removeFailure;
        moved.Transform.Parent.GameObject.Volume = next;
        Throws(() => moved.Bind(null), "actual remove event failure");
        Check(ReferenceEquals(moved.Volume, old) && next.Zones.Count == 0, "failed remove retains zone pointer and skips add");
        old.ConfigurationChanged -= removeFailure;
        Action addFailure = () =>
        {
            Check(
                ReferenceEquals(moved.Volume, next) && next.Zones.Contains(moved),
                "actual Add publishes pointer and list before callback"
            );
            throw new ApplicationException();
        };
        next.ConfigurationChanged += addFailure;
        Throws(() => moved.Bind(null), "actual add event failure");
        Check(ReferenceEquals(moved.Volume, next) && next.Zones.Contains(moved), "failed add retains new attachment");
        next.ConfigurationChanged -= addFailure;
        Call(moved, "OnDisable");
        Check(moved.Volume is null && next.Zones.Count == 0, "zone disable actual Remove");

        var grand = new RenderStackVolume();
        var nested = new RenderStackVolume();
        var reparented = Child(nested);
        var grandTransform = new Transform();
        grandTransform.GameObject.Volume = grand;
        reparented.Transform.Parent.Parent = grandTransform;
        reparented.Bind(null);
        nested.Children = new[] { reparented };
        Call(nested, "OnDestroy");
        Check(
            ReferenceEquals(reparented.Volume, grand) && grand.Zones.Contains(reparented) && nested.Zones.Count == 0,
            "destroy excludes current ancestor then attaches grandparent and clears old zones"
        );
        var newParent = new RenderStackVolume();
        var newTransform = new Transform();
        newTransform.GameObject.Volume = newParent;
        reparented.Transform.Parent = newTransform;
        reparented.Children = new[] { reparented };
        int geometry = 0;
        reparented.GeometryChanged += (_, _) => geometry++;
        Call(reparented, "OnTransformParentChanged");
        Check(
            ReferenceEquals(reparented.Volume, newParent)
                && grand.Zones.Count == 0
                && newParent.Zones.Contains(reparented)
                && geometry == 1,
            "parent change moves actual lists then notifies geometry"
        );
        reparented.Active = false;
        Call(reparented, "OnTransformParentChanged");
        Check(reparented.Volume is null && newParent.Zones.Count == 0 && geometry == 1, "inactive parent change detaches without geometry");

        var player = new RenderStackPlayerVolume();
        var global = new RenderStackGlobalVolume();
        Check(
            player.Weight == 1 && !player.IsLocal && !player.IsGlobal && global.IsGlobal && !global.IsLocal,
            "derived defaults with actual base"
        );
        system.Adding = null;
        player.Register(system);
        Check(Registered(player) is null, "player category skips registration");
        global.Register(system);
        Check(ReferenceEquals(Registered(global), system), "global registers through actual base");
        var underGlobal = Child(global);
        underGlobal.Transform.Parent.Parent = grandTransform;
        underGlobal.Bind(null);
        Check(underGlobal.Volume is null, "global ancestor blocks local search");
        var underPlayer = Child(player);
        underPlayer.Transform.Parent.Parent = grandTransform;
        underPlayer.Bind(null);
        Check(underPlayer.Volume is null, "player ancestor blocks local search");
        var own = Child(grand);
        own.GameObject.Volume = global;
        own.Bind(null);
        Check(own.Volume is null, "own volume boundary with actual derived instance");
        Console.WriteLine($"RENDERSTACK_VOLUME_COMPONENTS_INTEGRATION_OK checks={checks}");
    }
}
