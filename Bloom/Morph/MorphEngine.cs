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

// Bloom Protocol — Layer 3: Morph Engine
//
// Polymorphic traffic obfuscation: HTTPS/HTTP2/DNS/WebSocket/raw disguises,
// metamorphic mutation (magic bytes, encoding rotation, padding),
// and timing jitter.

using System.Security.Cryptography;

namespace BloomPoC.Bloom.Morph;

#region Disguise registry

public interface IDisguise
{
    string Name { get; }
    string Description { get; }
    byte[] Encode(byte[] frame, MorphContext ctx);
    byte[] Decode(byte[] data, MorphContext ctx);
    Dictionary<string, object> Inspect();
}

public class HttpsDisguise : IDisguise
{
    public string Name => "https-mimic";
    public string Description => "Wraps frames in TLS 1.3 Application Data record headers";

    public byte[] Encode(byte[] frame, MorphContext ctx)
    {
        var result = new byte[5 + frame.Length];
        result[0] = 0x17; result[1] = 0x03; result[2] = 0x03;
        result[3] = (byte)((frame.Length >> 8) & 0xFF);
        result[4] = (byte)(frame.Length & 0xFF);
        Buffer.BlockCopy(frame, 0, result, 5, frame.Length);
        return result;
    }

    public byte[] Decode(byte[] data, MorphContext ctx)
    {
        var len = (data[3] << 8) | data[4];
        return data[5..(5 + len)];
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["wire_prefix"] = "17 03 03", ["mimics"] = "TLS 1.3 Application Data",
    };
}

public class Http2Disguise : IDisguise
{
    public string Name => "http2-mimic";
    public string Description => "Encodes frames as HTTP/2 DATA frames";

    public byte[] Encode(byte[] frame, MorphContext ctx)
    {
        var streamId = Random.Shared.Next(1, 0x7FFFFFFF) | 1;
        var result = new byte[9 + frame.Length];
        result[0] = (byte)((frame.Length >> 16) & 0xFF);
        result[1] = (byte)((frame.Length >> 8) & 0xFF);
        result[2] = (byte)(frame.Length & 0xFF);
        result[3] = 0x00; result[4] = 0x00;
        result[5] = (byte)((streamId >> 24) & 0x7F);
        result[6] = (byte)((streamId >> 16) & 0xFF);
        result[7] = (byte)((streamId >> 8) & 0xFF);
        result[8] = (byte)(streamId & 0xFF);
        Buffer.BlockCopy(frame, 0, result, 9, frame.Length);
        return result;
    }

    public byte[] Decode(byte[] data, MorphContext ctx)
    {
        var len = (data[0] << 16) | (data[1] << 8) | data[2];
        return data[9..(9 + len)];
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["wire_prefix"] = "00 00 XX 00 00", ["mimics"] = "HTTP/2 DATA frame",
    };
}

public class DnsDisguise : IDisguise
{
    public string Name => "dns-tunnel";
    public string Description => "Encodes data as DNS TXT query/response pairs";

    public byte[] Encode(byte[] frame, MorphContext ctx)
    {
        var txnId = RandomNumberGenerator.GetBytes(2);
        var domain = System.Text.Encoding.UTF8.GetBytes(ctx.DnsDomain);
        var txtLen = Math.Min(frame.Length, 255);
        var header = new byte[2 + 10 + 1 + domain.Length + 5 + 1];
        Buffer.BlockCopy(txnId, 0, header, 0, 2);
        header[2] = 0x81; header[3] = 0x80;
        header[12] = (byte)domain.Length;
        Buffer.BlockCopy(domain, 0, header, 13, domain.Length);
        var off = 13 + domain.Length;
        header[off] = 0x00; header[off + 1] = 0x00; header[off + 2] = 0x10;
        header[off + 3] = 0x00; header[off + 4] = 0x01;
        header[off + 5] = (byte)txtLen;
        var result = new byte[header.Length + txtLen];
        Buffer.BlockCopy(header, 0, result, 0, header.Length);
        Buffer.BlockCopy(frame, 0, result, header.Length, txtLen);
        return result;
    }

    public byte[] Decode(byte[] data, MorphContext ctx)
    {
        var labelLen = data[12];
        var txtOff = 12 + 1 + labelLen + 5;
        var txtLen = data[txtOff];
        return data[(txtOff + 1)..(txtOff + 1 + txtLen)];
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["wire_prefix"] = "XX XX 81 80", ["mimics"] = "DNS TXT Response",
    };
}

public class WebSocketDisguise : IDisguise
{
    public string Name => "ws-mimic";
    public string Description => "Wraps frames as WebSocket binary data frames";

    public byte[] Encode(byte[] frame, MorphContext ctx)
    {
        if (frame.Length < 126)
        {
            var result = new byte[2 + frame.Length];
            result[0] = 0x82; result[1] = (byte)frame.Length;
            Buffer.BlockCopy(frame, 0, result, 2, frame.Length);
            return result;
        }
        if (frame.Length <= 0xFFFF)
        {
            var result = new byte[4 + frame.Length];
            result[0] = 0x82; result[1] = 126;
            result[2] = (byte)((frame.Length >> 8) & 0xFF);
            result[3] = (byte)(frame.Length & 0xFF);
            Buffer.BlockCopy(frame, 0, result, 4, frame.Length);
            return result;
        }
        {
            var result = new byte[10 + frame.Length];
            result[0] = 0x82; result[1] = 127;
            result[6] = (byte)((frame.Length >> 24) & 0xFF);
            result[7] = (byte)((frame.Length >> 16) & 0xFF);
            result[8] = (byte)((frame.Length >> 8) & 0xFF);
            result[9] = (byte)(frame.Length & 0xFF);
            Buffer.BlockCopy(frame, 0, result, 10, frame.Length);
            return result;
        }
    }

    public byte[] Decode(byte[] data, MorphContext ctx)
    {
        var len = data[1] & 0x7F;
        var off = 2;
        if (len == 126)
        {
            len = (data[2] << 8) | data[3];
            off = 4;
        }
        else if (len == 127)
        {
            len = (data[6] << 24) | (data[7] << 16) | (data[8] << 8) | data[9];
            off = 10;
        }
        return data[off..(off + len)];
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["wire_prefix"] = "82 XX",
        ["mimics"] = "WebSocket binary frame (FIN + opcode 0x2)",
        ["fields"] = new[] { "fin_opcode (0x82)", "payload_length", "payload" },
    };
}

public class RawDisguise : IDisguise
{
    public string Name => "raw";
    public string Description => "No disguise — pure Bloom framing";

    public byte[] Encode(byte[] frame, MorphContext ctx)
    {
        var result = new byte[4 + frame.Length];
        result[0] = (byte)((frame.Length >> 24) & 0xFF);
        result[1] = (byte)((frame.Length >> 16) & 0xFF);
        result[2] = (byte)((frame.Length >> 8) & 0xFF);
        result[3] = (byte)(frame.Length & 0xFF);
        Buffer.BlockCopy(frame, 0, result, 4, frame.Length);
        return result;
    }

    public byte[] Decode(byte[] data, MorphContext ctx)
    {
        var len = (data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3];
        return data[4..(4 + len)];
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["wire_prefix"] = "XX XX XX XX", ["mimics"] = "None (raw)",
    };
}

// ---------------------------------------------------------------------------
#endregion

public class MorphContext
{
    private static readonly string[] Hosts = { "cdn.cloudflare.com", "ajax.googleapis.com", "static.example.com", "assets.cdn.net", "media.content.io", "api.service.dev" };
    private static readonly string[] Domains = { "ns1.example.com", "resolver.cdn.net", "dns.service.io" };
    private static readonly string[] Encodings = { "msgpack", "cbor", "protobuf", "custom" };

    public byte[] Seed { get; }
    public byte[] MagicBytes { get; }
    public string Sni { get; }
    public string DnsDomain { get; }
    public int PaddingTarget { get; }
    public int CurrentEncoding { get; private set; }

    public MorphContext(byte[]? seed = null)
    {
        Seed = seed ?? RandomNumberGenerator.GetBytes(32);
        var prefix = System.Text.Encoding.UTF8.GetBytes("bloom-morph-magic");
        var combined = new byte[prefix.Length + Seed.Length];
        Buffer.BlockCopy(prefix, 0, combined, 0, prefix.Length);
        Buffer.BlockCopy(Seed, 0, combined, prefix.Length, Seed.Length);
        MagicBytes = Shake256.HashData(combined, 4);
        Sni = Hosts[Seed[5] % Hosts.Length];
        DnsDomain = Domains[Seed[6] % Domains.Length];
        PaddingTarget = 128 + (Seed[4] % 128);
    }

    /// <summary>Rotates encoding label. Real re-encoding (MsgPack/CBOR/etc.) is not implemented.</summary>
    public string RotateEncoding()
    {
        CurrentEncoding = (CurrentEncoding + 1) % Encodings.Length;
        return Encodings[CurrentEncoding];
    }

    public Dictionary<string, object> ToDict() => new()
    {
        ["magic_bytes"] = Convert.ToHexString(MagicBytes).ToLowerInvariant(),
        ["sni"] = Sni, ["dns_domain"] = DnsDomain,
        ["padding_target"] = PaddingTarget,
        ["encoding"] = Encodings[CurrentEncoding],
    };
}

// ---------------------------------------------------------------------------
// Morph Engine
// ---------------------------------------------------------------------------

// ---------------------------------------------------------------------------
// Burst masking (§7.3) — fragment large messages into irregular chunks
// ---------------------------------------------------------------------------

public class BurstMasker
{
    private readonly int _minChunk;
    private readonly int _maxChunk;

    public BurstMasker(int minChunk = 64, int maxChunk = 512)
    {
        _minChunk = minChunk;
        _maxChunk = maxChunk;
    }

    public List<byte[]> Fragment(byte[] data)
    {
        var chunks = new List<byte[]>();
        var off = 0;
        while (off < data.Length)
        {
            var size = Random.Shared.Next(_minChunk, _maxChunk + 1);
            size = Math.Min(size, data.Length - off);
            chunks.Add(data[off..(off + size)]);
            off += size;
        }
        return chunks;
    }

    public byte[] Reassemble(List<byte[]> chunks)
    {
        var total = chunks.Sum(c => c.Length);
        var result = new byte[total];
        var off = 0;
        foreach (var c in chunks) { Buffer.BlockCopy(c, 0, result, off, c.Length); off += c.Length; }
        return result;
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["min_chunk"] = _minChunk, ["max_chunk"] = _maxChunk,
    };
}

// ---------------------------------------------------------------------------
// Frame format rotation (§7.2) — per-session header field ordering/sizes
// ---------------------------------------------------------------------------

public class FrameFormatRotation
{
    private int _formatIndex;

    public FrameFormatRotation(byte[]? seed = null)
    {
        var s = seed ?? RandomNumberGenerator.GetBytes(32);
        _formatIndex = s[7] % 4;
    }

    public int FormatIndex => _formatIndex;

    public int Rotate()
    {
        _formatIndex = (_formatIndex + 1) % 4;
        return _formatIndex;
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["format_index"] = _formatIndex, ["note"] = "stub — production derives from session key",
    };
}

// ---------------------------------------------------------------------------
// Timing Controller — jitter and cover traffic (Section 7.3)
// ---------------------------------------------------------------------------

public class TimingController
{
    private readonly int _minJitterMs;
    private readonly int _maxJitterMs;
    private readonly int _coverMin;
    private readonly int _coverMax;

    public TimingController(int minJitterMs = 5, int maxJitterMs = 50, int coverMin = 64, int coverMax = 256)
    {
        _minJitterMs = minJitterMs;
        _maxJitterMs = maxJitterMs;
        _coverMin = coverMin;
        _coverMax = coverMax;
    }

    public int JitteredDelay() => Random.Shared.Next(_minJitterMs, _maxJitterMs + 1);

    /// <summary>Match timing of mimicked protocol (§7.3).</summary>
    public int ProtocolSpecificDelay(string disguiseName)
    {
        var (low, high) = disguiseName switch
        {
            "https-mimic" => (20, 200),
            "http2-mimic" => (5, 100),
            "dns-tunnel" => (50, 500),
            "ws-mimic" => (10, 150),
            "raw" => (0, 10),
            _ => (_minJitterMs, _maxJitterMs),
        };
        return Random.Shared.Next(low, high + 1);
    }

    /// <summary>Cover traffic is generated but not transmitted in this demo.
    /// Production must send cover packets at configurable intervals to resist
    /// traffic analysis (§7.3).</summary>
    public byte[] GenerateCoverTraffic()
    {
        var len = Random.Shared.Next(_coverMin, _coverMax + 1);
        return RandomNumberGenerator.GetBytes(len);
    }

    public Dictionary<string, object> Inspect() => new()
    {
        ["jitter_range_ms"] = $"{_minJitterMs}–{_maxJitterMs}",
        ["cover_traffic_range"] = $"{_coverMin}–{_coverMax} bytes",
    };
}

public class MorphEngine
{
    private static readonly Dictionary<string, IDisguise> Disguises = new()
    {
        ["https-mimic"] = new HttpsDisguise(),
        ["http2-mimic"] = new Http2Disguise(),
        ["dns-tunnel"] = new DnsDisguise(),
        ["ws-mimic"] = new WebSocketDisguise(),
        ["raw"] = new RawDisguise(),
    };

    private IDisguise _disguise;
    private MorphContext _ctx;
    private readonly TimingController _timing;
    private readonly BurstMasker _burstMasker;
    private FrameFormatRotation _frameRotation;
    private readonly bool _metamorphic;
    private int _frameCount;

    public string DisguiseName => _disguise.Name;

    public MorphEngine(string disguise = "raw", byte[]? seed = null, bool metamorphic = true,
        int minJitterMs = 5, int maxJitterMs = 50, int coverMin = 64, int coverMax = 256)
    {
        _disguise = Disguises.GetValueOrDefault(disguise, Disguises["raw"]);
        _ctx = new MorphContext(seed);
        _timing = new TimingController(minJitterMs, maxJitterMs, coverMin, coverMax);
        _burstMasker = new BurstMasker();
        _frameRotation = new FrameFormatRotation(seed);
        _metamorphic = metamorphic;
    }

    /// <summary>Re-derive morph context from the handshake session key so both peers
    /// share identical magic bytes, SNI, and framing parameters.</summary>
    public void SetSessionKey(byte[] sessionKey)
    {
        _ctx = new MorphContext(sessionKey);
        _frameRotation = new FrameFormatRotation(sessionKey);
    }

    public void SetDisguise(string name)
    {
        if (!Disguises.ContainsKey(name)) throw new ArgumentException($"Unknown disguise: {name}");
        _disguise = Disguises[name];
    }

    public byte[] Encode(byte[] frame)
    {
        _frameCount++;
        var data = frame;
        if (_metamorphic)
        {
            data = Concat(_ctx.MagicBytes, data);
            data = ApplyPadding(data, _ctx.PaddingTarget);
            if (_frameCount % 10 == 0) _ctx.RotateEncoding();
        }
        return _disguise.Encode(data, _ctx);
    }

    public byte[] Decode(byte[] wireData)
    {
        var data = _disguise.Decode(wireData, _ctx);
        if (_metamorphic)
        {
            data = RemovePadding(data);
            data = data[_ctx.MagicBytes.Length..];
        }
        return data;
    }

    public Dictionary<string, object> Inspect()
    {
        var sample = Encode(System.Text.Encoding.UTF8.GetBytes("Hello, Bloom!"));
        return new Dictionary<string, object>
        {
            ["disguise"] = _disguise.Name,
            ["description"] = _disguise.Description,
            ["wire_info"] = _disguise.Inspect(),
            ["metamorphic"] = _metamorphic,
            ["context"] = _ctx.ToDict(),
            ["frames_processed"] = _frameCount,
            ["sample_wire_hex"] = Convert.ToHexString(sample[..Math.Min(60, sample.Length)]).ToLowerInvariant() + "…",
            ["sample_wire_length"] = sample.Length,
            ["timing"] = _timing.Inspect(),
            ["burst_masker"] = _burstMasker.Inspect(),
            ["frame_rotation"] = _frameRotation.Inspect(),
        };
    }

    private static byte[] ApplyPadding(byte[] frame, int target)
    {
        if (frame.Length >= target) return frame;
        var result = new byte[target + 2];
        result[0] = (byte)((frame.Length >> 8) & 0xFF);
        result[1] = (byte)(frame.Length & 0xFF);
        Buffer.BlockCopy(frame, 0, result, 2, frame.Length);
        var padding = RandomNumberGenerator.GetBytes(target - frame.Length);
        Buffer.BlockCopy(padding, 0, result, 2 + frame.Length, padding.Length);
        return result;
    }

    private static byte[] RemovePadding(byte[] data)
    {
        var realLen = (data[0] << 8) | data[1];
        return data[2..(2 + realLen)];
    }

    private static byte[] Concat(byte[] a, byte[] b)
    {
        var result = new byte[a.Length + b.Length];
        Buffer.BlockCopy(a, 0, result, 0, a.Length);
        Buffer.BlockCopy(b, 0, result, a.Length, b.Length);
        return result;
    }
}
