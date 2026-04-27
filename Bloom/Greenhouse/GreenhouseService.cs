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

// Bloom Protocol — Greenhouse System: Location-Hidden Services
//
// .bloom addressing, service descriptors, introduction/rendezvous protocol,
// and onion circuit construction.

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BloomPoC.Bloom.Crypto;
using BloomPoC.Bloom.Mesh;

namespace BloomPoC.Bloom.Greenhouse;

// ---------------------------------------------------------------------------
// .bloom addressing
// ---------------------------------------------------------------------------

public class BloomAddress
{
    private static readonly char[] Base32Alphabet = "abcdefghijklmnopqrstuvwxyz234567".ToCharArray();

    public byte[] Fingerprint { get; }
    public string Base32 { get; }
    public string Uri => $"bloom:{Base32}";
    public string ShortUri => $"bloom:{Base32[..Math.Min(16, Base32.Length)]}…";

    public BloomAddress(byte[] fingerprint)
    {
        Fingerprint = fingerprint;
        Base32 = ToBase32(fingerprint);
    }

    /// <summary>SHAKE-256("bloom-greenhouse-v1" || fingerprint)[:32] per §9.3.</summary>
    public string DescriptorKey()
    {
        var prefix = Encoding.UTF8.GetBytes("bloom-greenhouse-v1");
        var combined = new byte[prefix.Length + Fingerprint.Length];
        Buffer.BlockCopy(prefix, 0, combined, 0, prefix.Length);
        Buffer.BlockCopy(Fingerprint, 0, combined, prefix.Length, Fingerprint.Length);
        return Convert.ToHexString(Shake256.HashData(combined, 32)).ToLowerInvariant();
    }

    private static string ToBase32(byte[] data)
    {
        var sb = new StringBuilder();
        int bits = 0, value = 0;
        foreach (var b in data)
        {
            value = (value << 8) | b;
            bits += 8;
            while (bits >= 5)
            {
                sb.Append(Base32Alphabet[(value >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }
        if (bits > 0) sb.Append(Base32Alphabet[(value << (5 - bits)) & 31]);
        return sb.ToString();
    }
}

// ---------------------------------------------------------------------------
// Introduction Point & Service Descriptor
// ---------------------------------------------------------------------------

public record IntroductionPoint(byte[] NodeFingerprint, byte[]? OnionKey = null, string[]? AddressHints = null)
{
    public byte[] OnionKey { get; } = OnionKey ?? RandomNumberGenerator.GetBytes(PqcSizes.MlKemPublicKey);
    public string[] AddressHints { get; } = AddressHints ?? Array.Empty<string>();
}

public class ServiceDescriptor
{
    public BloomIdentity ServiceIdentity { get; }
    public List<IntroductionPoint> IntroPoints { get; }
    public Dictionary<string, object> Capabilities { get; }
    public long CreatedAt { get; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    public long ExpiresAt { get; }
    public int ProtocolVersion { get; } = 1;
    public byte[] Signature { get; private set; } = Array.Empty<byte>();
    public bool Signed => Signature.Length > 0;

    public ServiceDescriptor(BloomIdentity identity, List<IntroductionPoint>? introPoints = null, Dictionary<string, object>? capabilities = null)
    {
        ServiceIdentity = identity;
        IntroPoints = introPoints ?? new();
        Capabilities = capabilities ?? new() { ["protocols"] = new[] { "bloom/1" } };
        ExpiresAt = CreatedAt + 3_600_000;
    }

    public void Sign(BloomIdentity? identity = null)
    {
        var content = Encoding.UTF8.GetBytes(Serialize());
        Signature = identity?.Sign(content) ?? RandomNumberGenerator.GetBytes(4691);
    }

    public string Serialize() => JsonSerializer.Serialize(new
    {
        fingerprint = ServiceIdentity.FingerprintHex,
        intro_points = IntroPoints.Select(ip => new
        {
            node_fingerprint = Convert.ToHexString(ip.NodeFingerprint).ToLowerInvariant(),
            onion_key = Convert.ToHexString(ip.OnionKey).ToLowerInvariant(),
            address_hints = ip.AddressHints,
        }).ToList(),
        capabilities = Capabilities,
        protocol_version = ProtocolVersion,
        created_at = CreatedAt,
        expires_at = ExpiresAt,
    });

    public Dictionary<string, object> ToDict() => new()
    {
        ["fingerprint"] = ServiceIdentity.FingerprintHex[..16] + "…",
        ["intro_point_count"] = IntroPoints.Count,
        ["capabilities"] = Capabilities,
        ["expires_in"] = $"{Math.Max(0, (ExpiresAt - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 1000)}s",
        ["signed"] = Signed,
        ["signature_size"] = Signature.Length,
    };
}

// ---------------------------------------------------------------------------
// Onion Circuit
// ---------------------------------------------------------------------------

/// <summary>Onion circuit — shared secrets are random bytes here (no real KEM). Production must
/// perform ML-KEM encapsulation to each relay's public onion key to derive
/// per-hop shared secrets (§9.5).</summary>
public class OnionCircuit
{
    public string CircuitId { get; }
    public int HopCount => _hops.Count;
    private readonly List<Dictionary<string, object>> _hops;

    public OnionCircuit(int relayCount = 3)
    {
        CircuitId = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        _hops = Enumerable.Range(0, relayCount).Select(i => new Dictionary<string, object>
        {
            ["node_id"] = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant(),
            ["role"] = i == relayCount - 1 ? "exit" : "relay",
            ["shared_secret"] = RandomNumberGenerator.GetBytes(32),
            ["kem_ciphertext"] = RandomNumberGenerator.GetBytes(PqcSizes.MlKemCiphertext),
        }).ToList();
    }

    /// <summary>Wrap payload in n layers of AES-256-GCM encryption (innermost first) per §9.5.</summary>
    public byte[] Wrap(byte[] payload)
    {
        var data = payload;
        for (var i = _hops.Count - 1; i >= 0; i--)
        {
            var header = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_hops[i]));
            var len = BitConverter.GetBytes(header.Length);
            if (BitConverter.IsLittleEndian) Array.Reverse(len);
            var inner = new byte[4 + header.Length + data.Length];
            Buffer.BlockCopy(len, 0, inner, 0, 4);
            Buffer.BlockCopy(header, 0, inner, 4, header.Length);
            Buffer.BlockCopy(data, 0, inner, 4 + header.Length, data.Length);
            data = BloomRatchet.AesEncrypt(inner, (byte[])_hops[i]["shared_secret"]);
        }
        return data;
    }

    /// <summary>Peel one onion layer: decrypt with hop's shared secret, extract header.</summary>
    public (Dictionary<string, object>? Hop, byte[] Remaining) Peel(byte[] data)
    {
        if (_hops.Count == 0 || data.Length < 12) return (null, data);
        var decrypted = BloomRatchet.AesDecrypt(data, (byte[])_hops[0]["shared_secret"]);
        if (decrypted.Length < 4) return (null, decrypted);
        var lenBytes = decrypted[..4];
        if (BitConverter.IsLittleEndian) Array.Reverse(lenBytes);
        var headerLen = BitConverter.ToInt32(lenBytes, 0);
        if (decrypted.Length < 4 + headerLen) return (null, decrypted);
        var header = Encoding.UTF8.GetString(decrypted, 4, headerLen);
        var hop = JsonSerializer.Deserialize<Dictionary<string, object>>(header);
        var remaining = decrypted[(4 + headerLen)..];
        return (hop, remaining);
    }

    public Dictionary<string, object> ToDict() => new()
    {
        ["circuit_id"] = CircuitId[..16] + "…",
        ["hops"] = _hops,
    };
}

// ---------------------------------------------------------------------------
// Rendezvous Protocol
// ---------------------------------------------------------------------------

public enum GreenhouseType { Persistent, Ephemeral, Authenticated, Federated }

public class RendezvousProtocol
{
    private readonly Dictionary<string, Dictionary<string, object>> _pending = new();
    private readonly Dictionary<string, Dictionary<string, object>> _active = new();
    private readonly List<Dictionary<string, object>> _log = new();

    public (byte[] Cookie, string CookieHex) Establish()
    {
        var cookie = RandomNumberGenerator.GetBytes(32);
        var hex = Convert.ToHexString(cookie).ToLowerInvariant();
        _pending[hex] = new() { ["state"] = "waiting", ["created_at"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
        Log("RENDEZVOUS_ESTABLISH", hex);
        return (cookie, hex);
    }

    public bool Join(string cookieHex)
    {
        if (!_pending.TryGetValue(cookieHex, out var entry)) return false;
        entry["state"] = "joined";
        Log("RENDEZVOUS_JOIN", cookieHex);
        return true;
    }

    public bool Bridge(string cookieHex)
    {
        if (!_pending.TryGetValue(cookieHex, out var entry) || entry["state"].ToString() != "joined") return false;
        _active[cookieHex] = new() { ["bridged_at"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
        _pending.Remove(cookieHex);
        Log("RENDEZVOUS_CONNECTED", cookieHex);
        return true;
    }

    private void Log(string evt, string detail)
    {
        _log.Add(new() { ["event"] = evt, ["detail"] = detail[..Math.Min(32, detail.Length)], ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
        if (_log.Count > 100) _log.RemoveAt(0);
    }

    public Dictionary<string, object> Stats() => new()
    {
        ["pending"] = _pending.Count, ["active"] = _active.Count,
        ["recent_events"] = _log.TakeLast(10).ToList(),
    };
}

// ---------------------------------------------------------------------------
// Greenhouse Service
// ---------------------------------------------------------------------------

public class GreenhouseService
{
    private readonly BloomIdentity _identity;
    private readonly BloomAddress _address;
    private readonly RendezvousProtocol _rendezvous = new();
    private readonly GreenhouseType _type;
    private ServiceDescriptor? _descriptor;
    private List<IntroductionPoint> _introPoints = new();

    public bool IsRunning { get; private set; }
    public BloomAddress Address => _address;

    public GreenhouseService(BloomIdentity identity, GreenhouseType type = GreenhouseType.Persistent)
    {
        _identity = identity;
        _type = type;
        _address = new BloomAddress(identity.Fingerprint);
    }

    public ServiceDescriptor Start(KademliaDht dht)
    {
        var peers = dht.ClosestPeers(_identity.Fingerprint, 3);
        _introPoints = peers.Select(p => new IntroductionPoint(p.Fingerprint)).ToList();

        _descriptor = new ServiceDescriptor(_identity, _introPoints);
        _descriptor.Sign(_identity);
        dht.Store(_address.DescriptorKey(), _descriptor.Serialize());
        IsRunning = true;
        return _descriptor;
    }

    public Dictionary<string, object> SimulateClientConnection(KademliaDht dht)
    {
        var steps = new List<Dictionary<string, object>>();

        var raw = dht.FindLocal(_address.DescriptorKey());
        steps.Add(new() { ["step"] = 1, ["name"] = "Descriptor Resolution", ["detail"] = raw != null ? "Found in DHT" : "Not found" });

        var (_, cookieHex) = _rendezvous.Establish();
        steps.Add(new() { ["step"] = 2, ["name"] = "Rendezvous Establish", ["detail"] = $"Cookie: {cookieHex[..16]}…", ["circuit"] = new OnionCircuit().ToDict() });
        steps.Add(new() { ["step"] = 3, ["name"] = "Introduction", ["detail"] = "Sent to intro point (separate circuit)", ["circuit"] = new OnionCircuit().ToDict() });
        steps.Add(new() { ["step"] = 4, ["name"] = "Introduction Relay → Service", ["detail"] = "Intro point forwards encrypted payload" });

        _rendezvous.Join(cookieHex);
        steps.Add(new() { ["step"] = 5, ["name"] = "Service Joins Rendezvous", ["detail"] = "Service builds onion circuit", ["circuit"] = new OnionCircuit().ToDict() });

        _rendezvous.Bridge(cookieHex);
        steps.Add(new() { ["step"] = 6, ["name"] = "Rendezvous Connected", ["detail"] = "Circuits bridged" });
        steps.Add(new() { ["step"] = 7, ["name"] = "End-to-End Handshake", ["detail"] = "3-message Bloom handshake through tunnel" });
        steps.Add(new() { ["step"] = 8, ["name"] = "Application Data", ["detail"] = "Encrypted session established" });

        return new()
        {
            ["address"] = _address.Uri,
            ["steps"] = steps,
            ["rendezvous"] = _rendezvous.Stats(),
        };
    }

    public Dictionary<string, object> ToDict() => new()
    {
        ["address"] = _address.Uri,
        ["short_address"] = _address.ShortUri,
        ["type"] = _type.ToString().ToLowerInvariant(),
        ["running"] = IsRunning,
        ["intro_points"] = _introPoints.Count,
        ["descriptor"] = (object?)_descriptor?.ToDict() ?? "none",
        ["rendezvous"] = _rendezvous.Stats(),
    };
}
