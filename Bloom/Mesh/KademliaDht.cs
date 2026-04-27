/*
===============================================================================
                                Author: cRash
                            Date: April 25th, 2026
                Comments: Special thanks to Kate and everyone 
                who's ever believed in me -- you're the best!
===============================================================================
                                                               :
                                                              ::
                                                             ::
                                                             ::
                                                            ::
                                                            ::
                                              __           ::
                   _..-'/-¯¯--/_          ,.--. ''.     |`\=,..
                -:--.---''-..  /_         |\\_\..  \    `-.=._/
                .-|¯         '.  \         \_ \-`/\ |    ::`
                  /  @  \      \  -_   _..--|-\¯¯``'--.-/_\
                  |   .-'|      \  \\-'\_/     ¯/-.|-.\_\_/
                  \_./` /        \_//-''/    .-'
                       |           '-/'@====/              _.--.
                   __.'             /¯¯'-. \-'.          _/   /¯'
                .''____|   /       |'--\__\/-._        .'    |
                 \ \_. \  |       _| -/        \-.__  /     /
                  \___\ '/   _.  ('-..| /       '_  ''   _.'
                        /  .'     ¯¯¯¯ /        | ``'--''
                       (  / ¯```¯¯¯¯¯|-|        |
                        \ \_.         \ \      /
                         \___\         '.'.   /
                                         /    |
                                        /   .'
                                       /  .' |
                                     .'  / \  \
                                    /___| /___'
===============================================================================
"
                               ==Phrack Inc.==

                    Volume One, Issue 7, Phile 3 of 10

=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
The following was written shortly after my arrest...

                       \/\The Conscience of a Hacker/\/

                                      by

                               +++The Mentor+++

                          Written on January 8, 1986
=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

        Another one got caught today, it's all over the papers.  "Teenager
Arrested in Computer Crime Scandal", "Hacker Arrested after Bank Tampering"...
        Damn kids.  They're all alike.

        But did you, in your three-piece psychology and 1950's technobrain,
ever take a look behind the eyes of the hacker?  Did you ever wonder what
made him tick, what forces shaped him, what may have molded him?
        I am a hacker, enter my world...
        Mine is a world that begins with school... I'm smarter than most of
the other kids, this crap they teach us bores me...
        Damn underachiever.  They're all alike.

        I'm in junior high or high school.  I've listened to teachers explain
for the fifteenth time how to reduce a fraction.  I understand it.  "No, Ms.
Smith, I didn't show my work.  I did it in my head..."
        Damn kid.  Probably copied it.  They're all alike.

        I made a discovery today.  I found a computer.  Wait a second, this is
cool.  It does what I want it to.  If it makes a mistake, it's because I
screwed it up.  Not because it doesn't like me...
                Or feels threatened by me...
                Or thinks I'm a smart ass...
                Or doesn't like teaching and shouldn't be here...
        Damn kid.  All he does is play games.  They're all alike.

        And then it happened... a door opened to a world... rushing through
the phone line like heroin through an addict's veins, an electronic pulse is
sent out, a refuge from the day-to-day incompetencies is sought... a board is
found.
        "This is it... this is where I belong..."
        I know everyone here... even if I've never met them, never talked to
them, may never hear from them again... I know you all...
        Damn kid.  Tying up the phone line again.  They're all alike...

        You bet your ass we're all alike... we've been spoon-fed baby food at
school when we hungered for steak... the bits of meat that you did let slip
through were pre-chewed and tasteless.  We've been dominated by sadists, or
ignored by the apathetic.  The few that had something to teach found us will-
ing pupils, but those few are like drops of water in the desert.

        This is our world now... the world of the electron and the switch, the
beauty of the baud.  We make use of a service already existing without paying
for what could be dirt-cheap if it wasn't run by profiteering gluttons, and
you call us criminals.  We explore... and you call us criminals.  We seek
after knowledge... and you call us criminals.  We exist without skin color,
without nationality, without religious bias... and you call us criminals.
You build atomic bombs, you wage wars, you murder, cheat, and lie to us
and try to make us believe it's for our own good, yet we're the criminals.

        Yes, I am a criminal.  My crime is that of curiosity.  My crime is
that of judging people by what they say and think, not what they look like.
My crime is that of outsmarting you, something that you will never forgive me
for.

        I am a hacker, and this is my manifesto.  You may stop this individual,
but you can't stop us all... after all, we're all alike.

                               +++The Mentor+++
"
===============================================================================
                                 .,ad88888ba,.    
                             .,ad8888888888888a,  
                            d8P"""98888P"""98888b,
                            9b    d8888,    `9888B
                          ,d88aaa8888888b,,,d888P'
                         d8888888888888888888888b 
                        d888888P""98888888888888P 
                        88888P'    9888888888888  
                        `98P'       9888888888P'  
                                     `"9888P"'    
                                        `"'
===============================================================================
*/

// Bloom Protocol — Layer 2: Kademlia DHT, Routing Table, Gossip, Router, Topology

using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using BloomPoC.Bloom.Crypto;

namespace BloomPoC.Bloom.Mesh;

public record PeerInfo(string Id, byte[] Fingerprint, string Alias = "", string Transport = "virtual");

// ---------------------------------------------------------------------------
// XOR distance utilities
// ---------------------------------------------------------------------------

public static class XorDistance
{
    public static byte[] Compute(byte[] a, byte[] b)
    {
        var dist = new byte[a.Length];
        for (var i = 0; i < a.Length; i++) dist[i] = (byte)(a[i] ^ b[i]);
        return dist;
    }

    public static int Compare(byte[] a, byte[] b)
    {
        for (var i = 0; i < a.Length; i++)
        {
            if (a[i] < b[i]) return -1;
            if (a[i] > b[i]) return 1;
        }
        return 0;
    }

    public static int BucketIndex(byte[] nodeId, byte[] targetId)
    {
        var dist = Compute(nodeId, targetId);
        for (var i = 0; i < dist.Length; i++)
        {
            if (dist[i] == 0) continue;
            var bits = 8 - int.Log2(dist[i]) - 1;
            return i * 8 + (7 - bits);
        }
        return dist.Length * 8 - 1;
    }
}

// ---------------------------------------------------------------------------
// Routing Table
// ---------------------------------------------------------------------------

public class RoutingTable
{
    private const int K = 20;
    private readonly byte[] _localId;
    private readonly List<PeerInfo>[] _buckets;

    public RoutingTable(byte[] localFingerprint)
    {
        _localId = localFingerprint;
        _buckets = new List<PeerInfo>[256];
        for (var i = 0; i < 256; i++) _buckets[i] = new List<PeerInfo>();
    }

    public bool AddPeer(PeerInfo peer)
    {
        var idx = XorDistance.BucketIndex(_localId, peer.Fingerprint);
        var bucket = _buckets[idx];
        bucket.RemoveAll(p => p.Id == peer.Id);
        if (bucket.Count < K) { bucket.Add(peer); return true; }
        return false;
    }

    public List<PeerInfo> Closest(byte[] target, int count = K)
    {
        return _buckets.SelectMany(b => b)
            .OrderBy(p => XorDistance.Compute(p.Fingerprint, target), Comparer<byte[]>.Create(XorDistance.Compare))
            .Take(count).ToList();
    }

    public int TotalPeers => _buckets.Sum(b => b.Count);

    public List<Dictionary<string, object>> BucketStats()
        => _buckets.Select((b, i) => new { i, b.Count }).Where(x => x.Count > 0)
            .Select(x => new Dictionary<string, object> { ["bucket"] = x.i, ["size"] = x.Count }).ToList();
}

// ---------------------------------------------------------------------------
// Kademlia DHT
// ---------------------------------------------------------------------------

public class KademliaDht
{
    public string NodeId { get; }
    public byte[] Fingerprint { get; }
    private readonly BloomIdentity _identity;
    private readonly RoutingTable _table;
    private readonly ConcurrentDictionary<string, object> _store = new();

    public KademliaDht(BloomIdentity identity)
    {
        _identity = identity;
        NodeId = identity.FingerprintHex;
        Fingerprint = identity.Fingerprint;
        _table = new RoutingTable(identity.Fingerprint);
    }

    public void AddPeer(PeerInfo peer) => _table.AddPeer(peer);
    public List<PeerInfo> ClosestPeers(byte[] target, int count = 20) => _table.Closest(target, count);

    public void Store(string key, object value) => _store[key] = value;
    public object? FindLocal(string key) => _store.GetValueOrDefault(key);

    /// <summary>Sign RPC response with real Ed25519 (classical component).
    /// Production adds ML-DSA-87 (4627 bytes) via identity.Sign().</summary>
    private byte[] SignRpc(string rpcType, string detail)
    {
        var payload = Encoding.UTF8.GetBytes(rpcType + ":" + detail + ":" + NodeId);
        return _identity.Sign(payload);
    }

    public Dictionary<string, object> HandlePing(PeerInfo fromPeer)
    {
        _table.AddPeer(fromPeer);
        return new() { ["type"] = "PONG", ["node_id"] = NodeId, ["signature"] = SignRpc("PONG", NodeId) };
    }

    public Dictionary<string, object> HandleStore(string key, object value, PeerInfo fromPeer)
    {
        _table.AddPeer(fromPeer);
        _store[key] = value;
        return new() { ["type"] = "STORE_ACK", ["key"] = key, ["signature"] = SignRpc("STORE_ACK", key) };
    }

    public Dictionary<string, object> HandleFindNode(byte[] target, PeerInfo fromPeer)
    {
        _table.AddPeer(fromPeer);
        var closest = _table.Closest(target);
        return new() { ["type"] = "FIND_NODE_RESULT", ["closest"] = closest, ["signature"] = SignRpc("FIND_NODE_RESULT", Convert.ToHexString(target).ToLowerInvariant()) };
    }

    public Dictionary<string, object> HandleFindValue(string key, PeerInfo fromPeer)
    {
        _table.AddPeer(fromPeer);
        var val = _store.GetValueOrDefault(key);
        if (val != null)
            return new() { ["type"] = "FIND_VALUE_RESULT", ["found"] = true, ["value"] = val, ["signature"] = SignRpc("FIND_VALUE_RESULT", key) };
        var target = key.Length == 64 ? Convert.FromHexString(key) : Shake256.HashData(Encoding.UTF8.GetBytes(key), 32);
        var closest = _table.Closest(target);
        return new() { ["type"] = "FIND_VALUE_RESULT", ["found"] = false, ["closest"] = closest, ["signature"] = SignRpc("FIND_VALUE_RESULT", key) };
    }

    public Dictionary<string, object> Stats() => new()
    {
        ["node_id"] = NodeId[..16] + "…",
        ["total_peers"] = _table.TotalPeers,
        ["store_entries"] = _store.Count,
        ["buckets"] = _table.BucketStats(),
    };
}

// ---------------------------------------------------------------------------
// Gossip Engine ("Pollination")
// ---------------------------------------------------------------------------

public class GossipEngine
{
    private readonly int _fanOut;
    private readonly int _ttlMs;
    private readonly HashSet<string> _seen = new();
    private readonly List<Action<Dictionary<string, object>>> _listeners = new();

    public GossipEngine(int fanOut = 6, int ttlMs = 30000)
    {
        _fanOut = fanOut;
        _ttlMs = ttlMs;
    }

    public void OnMessage(Action<Dictionary<string, object>> handler) => _listeners.Add(handler);

    public Dictionary<string, object> CreateMessage(string topic, object payload, string originId, BloomIdentity? identity = null)
    {
        var content = System.Text.Encoding.UTF8.GetBytes(topic + System.Text.Json.JsonSerializer.Serialize(payload));
        var id = Convert.ToHexString(Shake256.HashData(content, 32)).ToLowerInvariant();
        var signature = identity != null ? identity.Sign(content) : RandomNumberGenerator.GetBytes(64);
        return new()
        {
            ["id"] = id,
            ["topic"] = topic,
            ["payload"] = payload,
            ["origin"] = originId,
            ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ["ttl"] = _ttlMs,
            ["signature"] = signature,
        };
    }

    public Dictionary<string, object>? Receive(Dictionary<string, object> msg)
    {
        var id = msg["id"].ToString()!;
        if (_seen.Contains(id)) return null;
        _seen.Add(id);
        foreach (var h in _listeners) h(msg);
        return msg;
    }

    public Dictionary<string, object> Stats() => new()
    {
        ["fan_out"] = _fanOut,
        ["ttl"] = _ttlMs,
        ["seen_count"] = _seen.Count,
    };
}

// ---------------------------------------------------------------------------
// Mesh Router
// ---------------------------------------------------------------------------

public enum RoutingMode { Direct, Relay, Multipath, Onion }

public class MeshRouter
{
    private readonly KademliaDht _dht;
    public RoutingMode Mode { get; set; }

    public MeshRouter(KademliaDht dht, RoutingMode mode = RoutingMode.Direct)
    {
        _dht = dht;
        Mode = mode;
    }

    public Dictionary<string, object> Route(byte[] targetFp, byte[] payload)
    {
        var peers = _dht.ClosestPeers(targetFp, Mode == RoutingMode.Multipath ? 6 : 3);
        return new Dictionary<string, object>
        {
            ["mode"] = Mode.ToString().ToLowerInvariant(),
            ["hop_count"] = peers.Count,
            ["hops"] = peers.Select((p, i) => new { node = p.Id[..16] + "…", role = i == peers.Count - 1 ? "destination" : "relay" }).ToList(),
            ["payload_size"] = payload.Length,
        };
    }
}

// ---------------------------------------------------------------------------
// Topology Manager
// ---------------------------------------------------------------------------

public class TopologyManager
{
    private readonly Dictionary<string, Dictionary<string, object>> _scores = new();
    public int TargetNeighbours { get; private set; } = 10;
    public int HeartbeatMs { get; set; } = 5000;

    public void ScorePeer(string peerId, double latencyMs = 100, double bandwidth = 0.5, double reliability = 0.8)
    {
        var score = (1000 - latencyMs) / 1000 * 0.4 + bandwidth * 0.3 + reliability * 0.3;
        _scores[peerId] = new Dictionary<string, object>
        {
            ["score"] = score, ["latency_ms"] = latencyMs,
            ["bandwidth"] = bandwidth, ["reliability"] = reliability,
            ["last_seen"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        };
    }

    public List<Dictionary<string, object>> BestPeers(int count = 5)
    {
        return _scores
            .OrderByDescending(kv => (double)kv.Value["score"])
            .Take(count)
            .Select(kv =>
            {
                var entry = new Dictionary<string, object>(kv.Value) { ["id"] = kv.Key };
                return entry;
            })
            .ToList();
    }

    public void SetNetworkSize(int n) => TargetNeighbours = Math.Max(4, (int)Math.Sqrt(n));

    public Dictionary<string, object> Stats() => new()
    {
        ["tracked_peers"] = _scores.Count,
        ["target_neighbours"] = TargetNeighbours,
        ["top_peers"] = BestPeers(5),
    };
}
