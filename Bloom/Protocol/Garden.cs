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

// Bloom Protocol — Layer 4: Garden System & Protocol Engine

using System.Security.Cryptography;
using BloomPoC.Bloom.Crypto;
using BloomPoC.Bloom.Mesh;

namespace BloomPoC.Bloom.Protocol;

public enum GardenType
{
    Public,
    Private,
    Ephemeral,  // "Wildflowers" — auto-destroy when all members leave
    Persistent, // "Perennials" — persist state in DHT
}

public class Garden
{
    public byte[] Id { get; }
    public string IdHex { get; }
    public string Name { get; }
    public GardenType Type { get; }
    public string Owner { get; }
    private readonly Dictionary<string, Dictionary<string, object>> _members = new();
    private readonly Dictionary<string, Dictionary<string, object>> _permissions = new();
    private readonly Dictionary<string, Dictionary<string, object>> _metadata = new();
    private readonly List<Dictionary<string, object>> _messages = new();
    private byte[] _groupKey = RandomNumberGenerator.GetBytes(32);
    private int _treekemEpoch;
    private readonly long _createdAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public Garden(string name, GardenType type, string owner)
    {
        Id = RandomNumberGenerator.GetBytes(32);
        IdHex = Convert.ToHexString(Id).ToLowerInvariant();
        Name = name;
        Type = type;
        Owner = owner;
    }

    public int MemberCount => _members.Count;
    public List<Dictionary<string, object>> Messages => new(_messages);

    public bool HasMember(string fingerprintHex) => _members.ContainsKey(fingerprintHex);

    public void Subscribe(string fingerprintHex)
    {
        _members[fingerprintHex] = new Dictionary<string, object>
        {
            ["joined_at"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ["role"] = fingerprintHex == Owner ? "owner" : "member",
        };
        RotateGroupKey();
    }

    public void Unsubscribe(string fingerprintHex)
    {
        _members.Remove(fingerprintHex);
        RotateGroupKey();
    }

    // TODO: TreeKEM (RFC 9420 MLS) with O(log n) hybrid X25519 + ML-KEM path updates.
    // This PoC regenerates the group key directly.
    private void RotateGroupKey()
    {
        _groupKey = RandomNumberGenerator.GetBytes(32);
        _treekemEpoch++;
    }

    public Dictionary<string, object> PostMessage(string fromFp, string content)
    {
        var plaintext = System.Text.Encoding.UTF8.GetBytes(content);
        var ciphertext = BloomRatchet.AesEncrypt(plaintext, _groupKey);
        var msg = new Dictionary<string, object>
        {
            ["id"] = Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),
            ["from"] = fromFp[..Math.Min(16, fromFp.Length)] + "…",
            ["from_full"] = fromFp,
            ["content"] = Convert.ToHexString(ciphertext).ToLowerInvariant(),
            ["plaintext_preview"] = content.Length > 80 ? content[..80] : content,
            ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ["encrypted"] = true,
        };
        _messages.Add(msg);
        if (_messages.Count > 500) _messages.RemoveAt(0);
        return msg;
    }

    public void SetPermission(string targetFp, string permission)
    {
        _permissions[targetFp] = new()
        {
            ["permission"] = permission,
            ["granted_at"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        };
    }

    public bool SetMetadata(string key, string value, string signerFingerprint)
    {
        if (signerFingerprint != Owner) return false;
        _metadata[key] = new()
        {
            ["value"] = value,
            ["set_at"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        };
        return true;
    }

    public Dictionary<string, object> ToDict() => new()
    {
        ["id"] = IdHex[..16] + "…",
        ["id_full"] = IdHex,
        ["name"] = Name,
        ["type"] = Type.ToString().ToLowerInvariant(),
        ["members"] = MemberCount,
        ["permissions"] = _permissions.Count,
        ["message_count"] = _messages.Count,
        ["group_key_preview"] = Convert.ToHexString(_groupKey[..8]).ToLowerInvariant() + "…",
        ["treekem_epoch"] = _treekemEpoch,
        ["metadata"] = _metadata,
        ["created_at"] = _createdAt,
    };
}

// ---------------------------------------------------------------------------
// Protocol Engine
// ---------------------------------------------------------------------------

public class ProtocolEngine
{
    private readonly Crypto.BloomIdentity _identity;
    private readonly Dictionary<string, Garden> _gardens = new();
    private readonly Dictionary<string, string> _aliases = new();
    private readonly List<Dictionary<string, object>> _log = new();
    private readonly Dictionary<string, List<Action<Dictionary<string, object>>>> _eventHandlers = new();

    public ProtocolEngine(Crypto.BloomIdentity identity) { _identity = identity; }

    public void On(string eventName, Action<Dictionary<string, object>> handler)
    {
        if (!_eventHandlers.TryGetValue(eventName, out var handlers))
        {
            handlers = new List<Action<Dictionary<string, object>>>();
            _eventHandlers[eventName] = handlers;
        }
        handlers.Add(handler);
    }

    private void Emit(string eventName, Dictionary<string, object> data)
    {
        if (_eventHandlers.TryGetValue(eventName, out var handlers))
            foreach (var h in handlers) h(data);
    }

    public string SetAlias(string name)
    {
        _aliases[_identity.FingerprintHex] = name;
        Emit("alias", new() { ["fingerprint"] = _identity.FingerprintHex, ["name"] = name });
        return name;
    }

    public Garden CreateGarden(string name, GardenType type = GardenType.Public)
    {
        var g = new Garden(name, type, _identity.FingerprintHex);
        g.Subscribe(_identity.FingerprintHex);
        _gardens[g.IdHex] = g;
        Emit("garden:created", g.ToDict());
        return g;
    }

    public Garden? GetGarden(string id) => _gardens.GetValueOrDefault(id);

    public List<Garden> Gardens => _gardens.Values.ToList();

    public Garden? Subscribe(string gardenId)
    {
        if (!_gardens.TryGetValue(gardenId, out var g)) return null;
        g.Subscribe(_identity.FingerprintHex);
        Emit("garden:subscribed", new() { ["gardenId"] = gardenId, ["member"] = _identity.FingerprintHex });
        return g;
    }

    public void Unsubscribe(string gardenId)
    {
        if (_gardens.TryGetValue(gardenId, out var g))
        {
            g.Unsubscribe(_identity.FingerprintHex);
            Emit("garden:unsubscribed", new() { ["gardenId"] = gardenId });
        }
    }

    public void Revoke(string gardenId, string targetFp)
    {
        if (_gardens.TryGetValue(gardenId, out var g))
        {
            g.Unsubscribe(targetFp);
            Emit("revoke", new() { ["gardenId"] = gardenId, ["target"] = targetFp });
        }
    }

    public Dictionary<string, object>? SendMessage(string gardenId, string content)
    {
        if (!_gardens.TryGetValue(gardenId, out var g)) return null;
        var msg = g.PostMessage(_identity.FingerprintHex, content);
        _log.Add(new Dictionary<string, object>
        {
            ["command"] = "MSG", ["target"] = gardenId, ["content"] = content,
            ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ["from"] = _identity.FingerprintHex[..16],
        });
        if (_log.Count > 200) _log.RemoveAt(0);
        Emit("message", new() { ["garden_id"] = gardenId, ["content"] = content });
        return msg;
    }

    public bool Permit(string gardenId, string targetFp, string permission)
    {
        if (!_gardens.TryGetValue(gardenId, out var g)) return false;
        g.SetPermission(targetFp, permission);
        Emit("permit", new() { ["garden_id"] = gardenId, ["target"] = targetFp, ["permission"] = permission });
        return true;
    }

    public void Announce(string payload, Mesh.GossipEngine? gossip = null)
    {
        gossip?.CreateMessage("bloom:announce", payload, _identity.FingerprintHex);
    }

    public string? Lookup(string fingerprint)
    {
        return _aliases.GetValueOrDefault(fingerprint);
    }

    public List<Dictionary<string, object>> Discover()
        => _gardens.Values.Select(g => g.ToDict()).ToList();

    public Dictionary<string, object> Stats() => new()
    {
        ["identity"] = _identity.FingerprintHex[..16] + "…",
        ["gardens"] = _gardens.Count,
        ["aliases"] = _aliases.Count,
        ["recent_log"] = _log.TakeLast(20).ToList(),
    };
}

// ---------------------------------------------------------------------------
// Capability Set & Extension Registry
// ---------------------------------------------------------------------------

public class CapabilitySet
{
    public List<string> Transports { get; set; } = new() { "ws" };
    public List<string> MorphModes { get; set; } = new() { "https-mimic", "raw" };
    public List<string> Media { get; set; } = new();
    public List<string> Features { get; set; } = new();
    public List<string> Extensions { get; set; } = new();

    public Dictionary<string, object> ToDict() => new()
    {
        ["transports"] = Transports, ["morph_modes"] = MorphModes,
        ["media"] = Media, ["features"] = Features, ["extensions"] = Extensions,
    };
}

public class ExtensionRegistry
{
    private readonly Dictionary<int, (string Namespace, Func<BloomMessage, object?> Handler)> _exts = new();

    public void Register(int id, string ns, Func<BloomMessage, object?> handler)
    {
        if (id < 0x8000) throw new ArgumentException("Extension IDs must be >= 0x8000");
        _exts[id] = (ns, handler);
    }

    public List<Dictionary<string, object>> ListExtensions()
        => _exts.Select(kv => new Dictionary<string, object>
        {
            ["id"] = $"0x{kv.Key:x4}", ["namespace"] = kv.Value.Namespace,
        }).ToList();
}
