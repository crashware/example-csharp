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

using BloomPoC.Bloom.Crypto;
using BloomPoC.Bloom.Mesh;
using BloomPoC.Bloom.Morph;
using BloomPoC.Bloom.Protocol;
using BloomPoC.Bloom.Greenhouse;

namespace BloomPoC.Bloom.Sdk;

/// <summary>Top-level client wrapping all protocol layers.</summary>
public class BloomClient : IDisposable
{
    public BloomIdentity? Identity { get; private set; }
    public KademliaDht? Dht { get; private set; }
    public GossipEngine? Gossip { get; private set; }
    public MeshRouter? Router { get; private set; }
    public TopologyManager? Topology { get; private set; }
    public MorphEngine? Morph { get; private set; }
    public ProtocolEngine? Protocol { get; private set; }
    public CapabilitySet? Capabilities { get; private set; }
    public ExtensionRegistry? Extensions { get; private set; }
    public GreenhouseService? Greenhouse { get; private set; }

    public bool IsStarted { get; private set; }
    private readonly Dictionary<string, PeerInfo> _peers = new();
    private readonly List<PeerInfo> _virtualNodes = new();
    private readonly Dictionary<string, List<Action<object?>>> _eventHandlers = new();

    public void On(string eventName, Action<object?> handler)
    {
        if (!_eventHandlers.TryGetValue(eventName, out var handlers))
        {
            handlers = new List<Action<object?>>();
            _eventHandlers[eventName] = handlers;
        }
        handlers.Add(handler);
    }

    private void Emit(string eventName, object? data = null)
    {
        if (_eventHandlers.TryGetValue(eventName, out var handlers))
            foreach (var h in handlers)
                try { h(data); } catch { }
    }

    public BloomClient Start(string disguise = "raw", bool metamorphic = true)
    {
        Identity = BloomIdentity.Generate();
        Dht = new KademliaDht(Identity);
        Gossip = new GossipEngine();
        Router = new MeshRouter(Dht);
        Topology = new TopologyManager();
        Morph = new MorphEngine(disguise, metamorphic: metamorphic);
        Protocol = new ProtocolEngine(Identity);
        Capabilities = new CapabilitySet
        {
            Transports = new() { "ws", "tcp" },
            MorphModes = new() { "https-mimic", "http2-mimic", "dns-tunnel", "ws-mimic", "raw" },
            Media = new() { "audio/opus", "video/vp9", "video/av1" },
            Features = new() { "relay", "greenhouse" },
        };
        Extensions = new ExtensionRegistry();
        IsStarted = true;
        Emit("started");
        return this;
    }

    // -- Identity --
    public Dictionary<string, object>? GetIdentityInfo()
    {
        if (Identity == null) return null;
        var bundle = Identity.ToPublicBundle();
        return new Dictionary<string, object>
        {
            ["fingerprint_hex"] = Identity.FingerprintHex,
            ["fingerprint_short"] = Identity.FingerprintHex[..16] + "…",
            ["bundle_size"] = Identity.BundleSize,
            ["keys"] = bundle["keys"],
            ["slh_dsa_backup_available"] = bundle.GetValueOrDefault("slh_dsa_backup_available", false),
        };
    }

    // -- Mesh --
    public void AddPeer(PeerInfo peer)
    {
        Dht!.AddPeer(peer);
        Topology!.ScorePeer(peer.Id,
            latencyMs: 50 + Random.Shared.NextDouble() * 200,
            bandwidth: 0.5 + Random.Shared.NextDouble() * 0.5,
            reliability: 0.7 + Random.Shared.NextDouble() * 0.3);
        _peers[peer.Id] = peer;
        Emit("peer:added", peer);
    }

    public PeerInfo AddVirtualNode()
    {
        var node = BloomIdentity.Generate();
        var peer = new PeerInfo(node.FingerprintHex, node.Fingerprint, $"node-{_virtualNodes.Count + 1}");
        AddPeer(peer);
        _virtualNodes.Add(peer);
        return peer;
    }

    public List<PeerInfo> PopulateMesh(int count = 8)
    {
        var nodes = Enumerable.Range(0, count).Select(_ => AddVirtualNode()).ToList();
        Topology!.SetNetworkSize(count + 1);
        return nodes;
    }

    public void SetRoutingMode(string mode)
    {
        Router!.Mode = Enum.Parse<RoutingMode>(mode, ignoreCase: true);
    }

    // -- Morph --
    public void SetDisguise(string name) => Morph!.SetDisguise(name);

    public byte[] MorphEncode(byte[] data) => Morph!.Encode(data);

    public byte[] MorphDecode(byte[] data) => Morph!.Decode(data);

    // -- Gossip --
    public Dictionary<string, object> PublishGossip(string topic, object payload)
        => Gossip!.CreateMessage(topic, payload, Identity!.FingerprintHex);

    // -- Gardens --
    public Garden CreateGarden(string name, GardenType type = GardenType.Public)
        => Protocol!.CreateGarden(name, type);

    public Garden? JoinGarden(string gardenId) => Protocol!.Subscribe(gardenId);

    public void LeaveGarden(string gardenId) => Protocol!.Unsubscribe(gardenId);

    public Dictionary<string, object>? SendMessage(string gardenId, string content)
        => Protocol!.SendMessage(gardenId, content);

    public List<Dictionary<string, object>> DiscoverGardens()
        => Protocol!.Discover();

    public void SetAlias(string name) => Protocol!.SetAlias(name);

    // -- Greenhouse --
    public GreenhouseService StartGreenhouse(GreenhouseType type = GreenhouseType.Persistent)
    {
        Greenhouse = new GreenhouseService(Identity!, type);
        Greenhouse.Start(Dht!);
        Emit("greenhouse:started");
        return Greenhouse;
    }

    public Dictionary<string, object>? SimulateGreenhouseConnection()
        => Greenhouse?.SimulateClientConnection(Dht!);

    // -- State --
    public Dictionary<string, object> GetState() => new()
    {
        ["started"] = IsStarted,
        ["identity"] = GetIdentityInfo()!,
        ["mesh"] = new Dictionary<string, object>
        {
            ["dht"] = Dht?.Stats()!,
            ["gossip"] = Gossip?.Stats()!,
            ["routing"] = new Dictionary<string, object> { ["mode"] = Router?.Mode.ToString().ToLowerInvariant()! },
            ["topology"] = Topology?.Stats()!,
        },
        ["morph"] = Morph?.Inspect()!,
        ["protocol"] = Protocol?.Stats()!,
        ["capabilities"] = Capabilities?.ToDict()!,
        ["extensions"] = Extensions?.ListExtensions()!,
        ["greenhouse"] = (object?)Greenhouse?.ToDict()!,
        ["peers"] = _peers.Values.Select(p => new Dictionary<string, object>
        {
            ["id"] = p.Id[..Math.Min(16, p.Id.Length)] + "…",
            ["alias"] = p.Alias,
            ["transport"] = p.Transport,
        }).ToList(),
    };

    public void Dispose()
    {
        IsStarted = false;
        Emit("stopped", null);
    }
}
