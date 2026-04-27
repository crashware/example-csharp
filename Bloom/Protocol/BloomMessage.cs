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

// Bloom Protocol — Layer 4: Protocol Semantics
//
// IRC-inspired message types, flags, and binary message format.

namespace BloomPoC.Bloom.Protocol;

public static class MessageTypes
{
    public const ushort Alias       = 0x0001;
    public const ushort Lookup      = 0x0002;
    public const ushort Announce    = 0x0003;
    public const ushort Subscribe   = 0x0010;
    public const ushort Unsubscribe = 0x0011;
    public const ushort Msg         = 0x0012;
    public const ushort Permit      = 0x0013;
    public const ushort Revoke      = 0x0014;
    public const ushort Meta        = 0x0015;
    public const ushort Discover    = 0x0016;
    public const ushort Ping        = 0x0020;
    public const ushort Pong        = 0x0021;
    public const ushort FindNode    = 0x0022;
    public const ushort FindValue   = 0x0023;
    public const ushort Store       = 0x0024;
    public const ushort Handshake1  = 0x0030;
    public const ushort Handshake2  = 0x0031;
    public const ushort Handshake3  = 0x0032;
    public const ushort Gossip      = 0x0050;
    public const ushort GhDescriptor      = 0x0040;
    public const ushort GhIntroduce       = 0x0041;
    public const ushort GhRendezvousEst   = 0x0042;
    public const ushort GhRendezvousJoin  = 0x0043;
    public const ushort GhRendezvousConn  = 0x0044;

    private static readonly Dictionary<ushort, string> Names = new()
    {
        [Alias] = "ALIAS", [Lookup] = "LOOKUP", [Announce] = "ANNOUNCE",
        [Subscribe] = "SUBSCRIBE", [Unsubscribe] = "UNSUBSCRIBE", [Msg] = "MSG",
        [Permit] = "PERMIT", [Revoke] = "REVOKE", [Meta] = "META", [Discover] = "DISCOVER",
        [Ping] = "PING", [Pong] = "PONG",
        [FindNode] = "FIND_NODE", [FindValue] = "FIND_VALUE", [Store] = "STORE",
        [Handshake1] = "HANDSHAKE_1", [Handshake2] = "HANDSHAKE_2", [Handshake3] = "HANDSHAKE_3",
        [Gossip] = "GOSSIP",
        [GhDescriptor] = "GH_DESCRIPTOR", [GhIntroduce] = "GH_INTRODUCE",
        [GhRendezvousEst] = "GH_RENDEZVOUS_EST", [GhRendezvousJoin] = "GH_RENDEZVOUS_JOIN",
        [GhRendezvousConn] = "GH_RENDEZVOUS_CONN",
    };

    public static string GetName(ushort type) => Names.GetValueOrDefault(type, $"0x{type:x4}");
}

[Flags]
public enum BloomFlags : byte
{
    None       = 0,
    Encrypted  = 0x01,
    Compressed = 0x02,
    Urgent     = 0x04,
    Relayed    = 0x08,
}

public class BloomMessage
{
    public byte Version { get; set; } = 1;
    public ushort Type { get; set; }
    public BloomFlags Flags { get; set; }
    public ulong Sequence { get; set; }
    public ulong Timestamp { get; set; } = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    public byte[] Source { get; set; } = new byte[32];
    public byte[] Target { get; set; } = new byte[32];
    public byte[] Payload { get; set; } = Array.Empty<byte>();
    public byte[] Signature { get; set; } = Array.Empty<byte>(); // Hybrid Ed25519 + ML-DSA

    public byte[] Serialize()
    {
        var headerLen = 1 + 2 + 1 + 8 + 8 + 32 + 32; // 84 bytes
        var totalLen = headerLen + 4 + Payload.Length + Signature.Length;
        var result = new byte[totalLen];
        var off = 0;

        result[off++] = Version;
        result[off++] = (byte)((Type >> 8) & 0xFF);
        result[off++] = (byte)(Type & 0xFF);
        result[off++] = (byte)Flags;

        var seqHi = (uint)(Sequence >> 32);
        var seqLo = (uint)(Sequence & 0xFFFFFFFF);
        result[off++] = (byte)((seqHi >> 24) & 0xFF); result[off++] = (byte)((seqHi >> 16) & 0xFF);
        result[off++] = (byte)((seqHi >> 8) & 0xFF);  result[off++] = (byte)(seqHi & 0xFF);
        result[off++] = (byte)((seqLo >> 24) & 0xFF); result[off++] = (byte)((seqLo >> 16) & 0xFF);
        result[off++] = (byte)((seqLo >> 8) & 0xFF);  result[off++] = (byte)(seqLo & 0xFF);

        var tsHi = (uint)(Timestamp >> 32);
        var tsLo = (uint)(Timestamp & 0xFFFFFFFF);
        result[off++] = (byte)((tsHi >> 24) & 0xFF); result[off++] = (byte)((tsHi >> 16) & 0xFF);
        result[off++] = (byte)((tsHi >> 8) & 0xFF);  result[off++] = (byte)(tsHi & 0xFF);
        result[off++] = (byte)((tsLo >> 24) & 0xFF); result[off++] = (byte)((tsLo >> 16) & 0xFF);
        result[off++] = (byte)((tsLo >> 8) & 0xFF);  result[off++] = (byte)(tsLo & 0xFF);

        Buffer.BlockCopy(Source, 0, result, off, Math.Min(Source.Length, 32)); off += 32;
        Buffer.BlockCopy(Target, 0, result, off, Math.Min(Target.Length, 32)); off += 32;

        result[off++] = (byte)((Payload.Length >> 24) & 0xFF); result[off++] = (byte)((Payload.Length >> 16) & 0xFF);
        result[off++] = (byte)((Payload.Length >> 8) & 0xFF);  result[off++] = (byte)(Payload.Length & 0xFF);
        Buffer.BlockCopy(Payload, 0, result, off, Payload.Length); off += Payload.Length;

        Buffer.BlockCopy(Signature, 0, result, off, Signature.Length);

        return result;
    }

    public static BloomMessage Deserialize(byte[] data)
    {
        var off = 0;
        var version = data[off++];
        var type = (ushort)((data[off++] << 8) | data[off++]);
        var flags = (BloomFlags)data[off++];

        uint seqHi = (uint)((data[off++] << 24) | (data[off++] << 16) | (data[off++] << 8) | data[off++]);
        uint seqLo = (uint)((data[off++] << 24) | (data[off++] << 16) | (data[off++] << 8) | data[off++]);
        var sequence = ((ulong)seqHi << 32) | seqLo;

        uint tsHi = (uint)((data[off++] << 24) | (data[off++] << 16) | (data[off++] << 8) | data[off++]);
        uint tsLo = (uint)((data[off++] << 24) | (data[off++] << 16) | (data[off++] << 8) | data[off++]);
        var timestamp = ((ulong)tsHi << 32) | tsLo;

        var source = data[off..(off + 32)]; off += 32;
        var target = data[off..(off + 32)]; off += 32;

        var payloadLen = (data[off++] << 24) | (data[off++] << 16) | (data[off++] << 8) | data[off++];
        var payload = data[off..(off + payloadLen)]; off += payloadLen;

        var signature = off < data.Length ? data[off..] : Array.Empty<byte>();

        return new BloomMessage
        {
            Version = version, Type = type, Flags = flags,
            Sequence = sequence, Timestamp = timestamp,
            Source = source, Target = target,
            Payload = payload, Signature = signature,
        };
    }

    public Dictionary<string, object> ToDict()
    {
        var activeFlags = new List<string>();
        if (Flags.HasFlag(BloomFlags.Encrypted))  activeFlags.Add("ENCRYPTED");
        if (Flags.HasFlag(BloomFlags.Compressed)) activeFlags.Add("COMPRESSED");
        if (Flags.HasFlag(BloomFlags.Urgent))     activeFlags.Add("URGENT");
        if (Flags.HasFlag(BloomFlags.Relayed))    activeFlags.Add("RELAYED");

        return new Dictionary<string, object>
        {
            ["version"] = Version,
            ["type"] = MessageTypes.GetName(Type),
            ["type_hex"] = $"0x{Type:x4}",
            ["flags"] = activeFlags,
            ["sequence"] = Sequence,
            ["timestamp"] = Timestamp,
            ["source"] = Convert.ToHexString(Source[..8]).ToLowerInvariant() + "…",
            ["target"] = Convert.ToHexString(Target[..8]).ToLowerInvariant() + "…",
            ["payload_size"] = Payload.Length,
            ["signature_size"] = Signature.Length,
            ["signed"] = Signature.Length > 0,
        };
    }
}
