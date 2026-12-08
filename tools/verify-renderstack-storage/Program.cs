// Actual recovered Storage<T> runs against the host's managed BCL; no engine or original native code executes.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RenderStackStructure.Core.Collections;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label);
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            Check(true, label);
            return error;
        }
        throw new InvalidOperationException(label);
    }

    private sealed class Key : IEquatable<Key>
    {
        public readonly int Id;
        public Action Hashing;

        public Key(int id)
        {
            Id = id;
        }

        public override int GetHashCode()
        {
            Hashing?.Invoke();
            return Id;
        }

        public bool Equals(Key other) => other is not null && Id == other.Id;

        public override bool Equals(object other) => other is Key key && Equals(key);
    }

    private static void BasicContracts()
    {
        Storage<Key> storage = new Storage<Key>();
        Storage<Key>.ReadOnly access = storage.GetAccess(),
            copy = access;
        Check(
            storage.Count == 0 && access.Count == 0 && access.Data.Count == 0 && access.Indices.Count == 0,
            "empty storage and live access"
        );
        Check(
            ReferenceEquals(access.Data, copy.Data) && ReferenceEquals(access.Indices, copy.Indices),
            "read-only copies share original collections"
        );
        Key a = new Key(1),
            b = new Key(2),
            c = new Key(3),
            equalA = new Key(1);
        List<string> events = new List<string>();
        access.OnAdd += item =>
        {
            Check(access.Indices[item] == access.Count - 1, "Add callback observes list and index committed");
            events.Add("add" + item.Id);
        };
        access.OnRemove += (index, item) =>
        {
            Check(!access.Indices.ContainsKey(item), "Remove callback after index deletion");
            events.Add("remove" + index + ":" + item.Id);
        };
        access.OnChanged += (index, item) => events.Add("change" + index + ":" + item.Id);
        Check(storage.Add(a) && storage.Add(b) && storage.Add(c), "first insertions succeed");
        Check(!storage.Add(equalA) && storage.Count == 3, "default equality deduplication");
        Check(
            storage.TryGetIndex(equalA, out int index) && index == 0 && copy.TryGetIndex(c, out index) && index == 2,
            "live lookup and equal object"
        );
        Check(!storage.TryGetIndex(new Key(99), out index) && index == 0, "missing lookup writes default index");
        Key callbackItem = null;
        Action<int, Key> capture = (_, item) => callbackItem = item;
        access.OnChanged += capture;
        Check(
            storage.Changed(equalA) && ReferenceEquals(callbackItem, equalA),
            "Changed reports caller item rather than stored representative"
        );
        access.OnChanged -= capture;
        Check(!storage.Changed(new Key(99)), "missing Changed returns false");
        events.Clear();
        Check(storage.Remove(equalA), "remove equal representative");
        Check(
            access.Count == 2 && ReferenceEquals(access.Data[0], c) && ReferenceEquals(access.Data[1], b) && access.Indices[c] == 0,
            "swap last and reindex"
        );
        Check(events.SequenceEqual(new[] { "remove0:1" }), "move does not notify Changed and Remove uses requested object");
        Check(storage.Remove(b) && storage.Remove(c) && !storage.Remove(a), "last removal and missing return");
        Throws<ArgumentNullException>(() => storage.Add(null), "null Add follows dictionary rejection");
        Throws<ArgumentNullException>(() => storage.Remove(null), "null Remove follows dictionary rejection");
        Throws<ArgumentNullException>(() => storage.Changed(null), "null Changed follows dictionary rejection");
        Throws<ArgumentNullException>(() => copy.TryGetIndex(null, out _), "null lookup follows dictionary rejection");
        Check(access.Count == 0, "null operations do not mutate list");
        events.Clear();
        storage.Clear();
        storage.Add(a);
        storage.Changed(a);
        storage.Remove(a);
        Check(events.Count == 0, "Clear removes all event subscriptions");
        Check(storage.RemoveAll(null) == 0, "empty RemoveAll ignores null predicate");
        storage.Add(a);
        Throws<NullReferenceException>(() => storage.RemoveAll(null), "nonempty RemoveAll invokes null predicate");
        Check(storage.Count == 1, "null predicate preserves members");
        Storage<Key>.ReadOnly missing = default;
        Throws<NullReferenceException>(
            () =>
            {
                _ = missing.Indices;
            },
            "default access Indices"
        );
        Throws<NullReferenceException>(
            () =>
            {
                _ = missing.Data;
            },
            "default access Data"
        );
        Throws<NullReferenceException>(
            () =>
            {
                _ = missing.Count;
            },
            "default access Count"
        );
        Throws<NullReferenceException>(() => missing.TryGetIndex(a, out _), "default access lookup");
        Action<Key> add = _ => { };
        Action<int, Key> pair = (_, _) => { };
        Throws<NullReferenceException>(() => missing.OnAdd += add, "default access subscribe Add");
        Throws<NullReferenceException>(() => missing.OnAdd -= null, "default access unsubscribe Add null");
        Throws<NullReferenceException>(() => missing.OnRemove += pair, "default access subscribe Remove");
        Throws<NullReferenceException>(() => missing.OnRemove -= null, "default access unsubscribe Remove null");
        Throws<NullReferenceException>(() => missing.OnChanged += pair, "default access subscribe Changed");
        Throws<NullReferenceException>(() => missing.OnChanged -= null, "default access unsubscribe Changed null");
        Storage<string> strings = new Storage<string>();
        Check(strings.Add("same") && !strings.Add(new string("same".ToCharArray())), "string equality specialization");
        Check(strings.Remove("same") && strings.Count == 0, "string removal");
    }

    private static void ReentrancyAndFailures()
    {
        Storage<Key> storage = new Storage<Key>();
        Storage<Key>.ReadOnly access = storage.GetAccess();
        Key a = new Key(1),
            b = new Key(2),
            c = new Key(3);
        access.OnAdd += _ => throw new ApplicationException();
        Throws<ApplicationException>(() => storage.Add(a), "Add event failure");
        Check(storage.Count == 1 && access.Indices[a] == 0, "Add committed before event failure");
        storage.Clear();
        storage.Add(a);
        storage.Add(b);
        access.OnRemove += (_, _) => throw new ApplicationException();
        Throws<ApplicationException>(() => storage.Remove(a), "Remove event failure");
        Check(
            storage.Count == 1 && ReferenceEquals(access.Data[0], b) && access.Indices[b] == 0 && !access.Indices.ContainsKey(a),
            "Remove fully committed before event failure"
        );
        storage.Clear();
        storage.Add(a);
        access.OnChanged += (_, _) => throw new ApplicationException();
        Throws<ApplicationException>(() => storage.Changed(a), "Changed event failure");
        Check(storage.Count == 1, "Changed no extra mutation");
        storage.Clear();
        storage.Add(a);
        int hashes = 0;
        b.Hashing = () =>
        {
            if (++hashes == 2)
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => storage.Add(b), "dictionary Add failure after list append");
        b.Hashing = null;
        Check(
            storage.Count == 2 && ReferenceEquals(access.Data[1], b) && access.Indices.Count == 1 && !access.Indices.ContainsKey(b),
            "failed second hash leaves list/index divergence"
        );
        storage.Clear();
        storage.Add(a);
        storage.Add(b);
        b.Hashing = () => throw new ApplicationException();
        Throws<ApplicationException>(() => storage.Remove(a), "moved-item index update fails");
        b.Hashing = null;
        Check(
            storage.Count == 2
                && ReferenceEquals(access.Data[0], b)
                && ReferenceEquals(access.Data[1], b)
                && access.Indices[a] == 0
                && access.Indices[b] == 1,
            "swap write survives index-update failure"
        );
        storage.Clear();
        storage.Add(a);
        hashes = 0;
        a.Hashing = () =>
        {
            if (++hashes == 2)
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => storage.Remove(a), "dictionary Remove failure after list removal");
        a.Hashing = null;
        Check(storage.Count == 0 && access.Indices.ContainsKey(a), "failed final dictionary deletion leaves orphan index");
        Check(!storage.Remove(a) && access.Indices.ContainsKey(a), "empty list with orphan dictionary returns false");
        storage.Clear();
        storage.Add(a);
        storage.Add(b);
        storage.Add(c);
        List<int> visited = new List<int>();
        Throws<ApplicationException>(
            () =>
                storage.RemoveAll(item =>
                {
                    visited.Add(item.Id);
                    if (item.Id == 2)
                        throw new ApplicationException();
                    return true;
                }),
            "predicate failure retains prior removal"
        );
        Check(
            visited.SequenceEqual(new[] { 3, 2 }) && storage.Count == 2 && !access.Indices.ContainsKey(c),
            "RemoveAll descends and keeps partial effects"
        );
        storage.Clear();
        storage.Add(a);
        Check(
            storage.RemoveAll(_ =>
            {
                storage.Add(b);
                return false;
            }) == -1
                && storage.Count == 2,
            "RemoveAll returns net count change including predicate additions"
        );
        storage.Clear();
        storage.Add(a);
        Throws<ArgumentOutOfRangeException>(
            () =>
                storage.RemoveAll(item =>
                {
                    storage.Remove(item);
                    return true;
                }),
            "matched item reread after predicate removal"
        );
        Check(storage.Count == 0 && access.Indices.Count == 0, "predicate removal survives reread failure");
        storage.Add(a);
        storage.Add(b);
        visited.Clear();
        int removed = storage.RemoveAll(item =>
        {
            visited.Add(item.Id);
            if (item.Id == 2)
            {
                ((List<Key>)access.Data)[1] = c;
                return true;
            }
            return false;
        });
        Check(
            removed == 0 && visited.SequenceEqual(new[] { 2, 1 }) && ReferenceEquals(access.Data[1], c) && access.Indices.ContainsKey(b),
            "predicate replacement is reread rather than cached"
        );
        storage.Clear();
        List<string> notifications = new List<string>();
        access.OnAdd += item =>
        {
            notifications.Add("first");
            storage.Clear();
        };
        access.OnAdd += _ => notifications.Add("second");
        storage.Add(a);
        Check(
            storage.Count == 0 && notifications.SequenceEqual(new[] { "first", "second" }),
            "Clear during callback retains captured multicast chain"
        );
        storage.Add(b);
        Check(notifications.Count == 2, "cleared subscriptions stay removed");
    }

    private static void AtomicSubscriptions()
    {
        const int n = 256;
        Storage<Key> storage = new Storage<Key>();
        Storage<Key>.ReadOnly access = storage.GetAccess();
        int added = 0,
            removed = 0,
            changed = 0;
        Action<Key>[] additions = Enumerable.Range(0, n).Select(_ => (Action<Key>)(_ => Interlocked.Increment(ref added))).ToArray();
        Action<int, Key>[] removals = Enumerable
            .Range(0, n)
            .Select(_ => (Action<int, Key>)((_, _) => Interlocked.Increment(ref removed)))
            .ToArray();
        Action<int, Key>[] changes = Enumerable
            .Range(0, n)
            .Select(_ => (Action<int, Key>)((_, _) => Interlocked.Increment(ref changed)))
            .ToArray();
        Parallel.For(0, n, i =>
        {
            access.OnAdd += additions[i];
            access.OnRemove += removals[i];
            access.OnChanged += changes[i];
        });
        Key a = new Key(1);
        storage.Add(a);
        storage.Changed(a);
        storage.Remove(a);
        Check(added == n && removed == n && changed == n, "concurrent event additions preserve all handlers");
        Parallel.For(0, n, i =>
        {
            access.OnAdd -= additions[i];
            access.OnRemove -= removals[i];
            access.OnChanged -= changes[i];
        });
        storage.Add(a);
        storage.Changed(a);
        storage.Remove(a);
        Check(added == n && removed == n && changed == n, "concurrent event removals");
        List<int> order = new List<int>();
        Action<Key> one = _ => order.Add(1),
            two = _ => order.Add(2);
        Action<Key> group = one + two;
        access.OnAdd += group;
        access.OnAdd += group;
        access.OnAdd -= group;
        access.OnAdd += null;
        access.OnAdd -= null;
        storage.Add(a);
        Check(order.SequenceEqual(new[] { 1, 2 }), "remove last multicast subsequence");
    }

    private static void MembershipInvariants()
    {
        Random random = new Random(934772);
        Key[] keys = Enumerable.Range(0, 31).Select(i => new Key(i)).ToArray();
        Storage<Key> storage = new Storage<Key>();
        Storage<Key>.ReadOnly access = storage.GetAccess();
        HashSet<Key> members = new HashSet<Key>();
        for (int step = 0; step < 2400; step++)
        {
            Key key = keys[random.Next(keys.Length)];
            switch (random.Next(5))
            {
                case 0:
                    Check(storage.Add(key) == members.Add(key), "membership Add");
                    break;
                case 1:
                    Check(storage.Remove(key) == members.Remove(key), "membership Remove");
                    break;
                case 2:
                    Check(storage.Changed(key) == members.Contains(key), "membership Changed");
                    break;
                case 3:
                    int divisor = random.Next(2, 8);
                    int expected = members.RemoveWhere(item => item.Id % divisor == 0);
                    Check(storage.RemoveAll(item => item.Id % divisor == 0) == expected, "membership RemoveAll");
                    break;
                default:
                    if (random.Next(8) == 0)
                    {
                        storage.Clear();
                        members.Clear();
                    }
                    break;
            }
            Check(
                storage.Count == members.Count && access.Count == members.Count && access.Indices.Count == members.Count,
                "live count invariant"
            );
            Check(new HashSet<Key>(access.Data).SetEquals(members), "live membership invariant");
            foreach (Key present in members)
            {
                Check(
                    storage.TryGetIndex(present, out int index)
                        && index >= 0
                        && index < storage.Count
                        && ReferenceEquals(access.Data[index], present),
                    "index/data bijection"
                );
            }
        }
    }

    private static void Main()
    {
        BasicContracts();
        ReentrancyAndFailures();
        AtomicSubscriptions();
        MembershipInvariants();
        Console.WriteLine("RENDERSTACK_STORAGE_OK checks=" + checks);
    }
}
