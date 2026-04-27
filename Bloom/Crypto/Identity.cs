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

// Bloom Protocol — Layer 1: Identity System
//
// Composite key bundle: Ed25519 + ML-DSA-87 + X25519 + ML-KEM-1024 + SLH-DSA-256s
// Fingerprint: SHAKE-256(canonical_serialize(Identity))[:32] per §5.2

using System.Security.Cryptography;
using NSec.Cryptography;

namespace BloomPoC.Bloom.Crypto;

public class BloomIdentity
{
    public byte[] Ed25519Public { get; init; } = Array.Empty<byte>();
    public byte[] MlDsaPublic { get; init; } = Array.Empty<byte>();
    public byte[] X25519Public { get; init; } = Array.Empty<byte>();
    public byte[] MlKemPublic { get; init; } = Array.Empty<byte>();
    public byte[] SlhDsaPublic { get; init; } = Array.Empty<byte>();
    public byte[] Fingerprint { get; init; } = Array.Empty<byte>();
    public string FingerprintHex { get; init; } = "";

    // Real classical private keys via NSec (libsodium)
    internal Key? Ed25519Key { get; init; }
    internal Key? X25519Key { get; init; }
    // Raw exports for backward compat with handshake
    internal byte[] Ed25519Private { get; init; } = Array.Empty<byte>();
    internal byte[] X25519Private { get; init; } = Array.Empty<byte>();
    // PQC secrets (simulated)
    internal byte[] MlKemSecret { get; init; } = Array.Empty<byte>();
    internal byte[] MlDsaSecret { get; init; } = Array.Empty<byte>();
    internal byte[] SlhDsaSecret { get; init; } = Array.Empty<byte>();

    public static BloomIdentity Generate()
    {
        // Real Ed25519 key pair via NSec/libsodium
        var edAlg = SignatureAlgorithm.Ed25519;
        var edKey = Key.Create(edAlg, new KeyCreationParameters { ExportPolicy = KeyExportPolicies.AllowPlaintextExport });
        var edPub = edKey.Export(KeyBlobFormat.RawPublicKey);
        var edPriv = edKey.Export(KeyBlobFormat.RawPrivateKey);

        // Real X25519 key pair via NSec/libsodium
        var xAlg = KeyAgreementAlgorithm.X25519;
        var xKey = Key.Create(xAlg, new KeyCreationParameters { ExportPolicy = KeyExportPolicies.AllowPlaintextExport });
        var xPub = xKey.Export(KeyBlobFormat.RawPublicKey);
        var xPriv = xKey.Export(KeyBlobFormat.RawPrivateKey);

        // PQC keys (simulated)
        var (kemPub, kemSec) = PqcSimulator.KemKeyGen();
        var (dsaPub, dsaSec) = PqcSimulator.DsaKeyGen();
        var (slhPub, slhSec) = PqcSimulator.SlhKeyGen();

        // Fingerprint = SHAKE-256(Ed25519 || ML-DSA || X25519 || ML-KEM || SLH-DSA)[:32]
        var bundle = new byte[edPub.Length + dsaPub.Length + xPub.Length + kemPub.Length + slhPub.Length];
        var offset = 0;
        Buffer.BlockCopy(edPub, 0, bundle, offset, edPub.Length); offset += edPub.Length;
        Buffer.BlockCopy(dsaPub, 0, bundle, offset, dsaPub.Length); offset += dsaPub.Length;
        Buffer.BlockCopy(xPub, 0, bundle, offset, xPub.Length); offset += xPub.Length;
        Buffer.BlockCopy(kemPub, 0, bundle, offset, kemPub.Length); offset += kemPub.Length;
        Buffer.BlockCopy(slhPub, 0, bundle, offset, slhPub.Length);

        var fp = Shake256.HashData(bundle, 32);

        return new BloomIdentity
        {
            Ed25519Public = edPub,
            MlDsaPublic = dsaPub,
            X25519Public = xPub,
            MlKemPublic = kemPub,
            SlhDsaPublic = slhPub,
            Fingerprint = fp,
            FingerprintHex = Convert.ToHexString(fp).ToLowerInvariant(),
            Ed25519Key = edKey,
            X25519Key = xKey,
            Ed25519Private = edPriv,
            X25519Private = xPriv,
            MlKemSecret = kemSec,
            MlDsaSecret = dsaSec,
            SlhDsaSecret = slhSec,
        };
    }

    /// <summary>Hybrid dual signature: real Ed25519 + simulated ML-DSA-87.</summary>
    public byte[] Sign(byte[] message)
    {
        var edAlg = SignatureAlgorithm.Ed25519;
        var edSig = edAlg.Sign(Ed25519Key!, message);
        var mlSig = PqcSimulator.DsaSign(message, MlDsaSecret);
        var result = new byte[edSig.Length + mlSig.Length];
        Buffer.BlockCopy(edSig, 0, result, 0, edSig.Length);
        Buffer.BlockCopy(mlSig, 0, result, edSig.Length, mlSig.Length);
        return result;
    }

    /// <summary>SLH-DSA-256s backup signature (simulated) for long-term identity assertions.</summary>
    public byte[] BackupSign(byte[] message)
    {
        return PqcSimulator.SlhSign(message, SlhDsaSecret);
    }

    public int BundleSize => Ed25519Public.Length + MlDsaPublic.Length +
                             X25519Public.Length + MlKemPublic.Length + SlhDsaPublic.Length;

    public Dictionary<string, object> ToPublicBundle() => new()
    {
        ["fingerprint"] = FingerprintHex,
        ["bundle_size"] = BundleSize,
        ["keys"] = new Dictionary<string, object>
        {
            ["ed25519"]  = new { size = Ed25519Public.Length,  algorithm = "Ed25519" },
            ["ml_dsa"]   = new { size = MlDsaPublic.Length,   algorithm = "ML-DSA-87 (simulated)" },
            ["x25519"]   = new { size = X25519Public.Length,   algorithm = "X25519" },
            ["ml_kem"]   = new { size = MlKemPublic.Length,    algorithm = "ML-KEM-1024 (simulated)" },
            ["slh_dsa"]  = new { size = SlhDsaPublic.Length,  algorithm = "SLH-DSA-256s (simulated)" },
        },
        ["slh_dsa_backup_available"] = true,
    };
}
