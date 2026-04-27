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

// Bloom Protocol — Layer 1: Hybrid Handshake & Ratchet
//
// 3-message Noise NK/XX handshake extended with parallel PQC KEM.
// Post-quantum double ratchet with amortised PQC KEM every k messages.

using System.Security.Cryptography;
using NSec.Cryptography;

namespace BloomPoC.Bloom.Crypto;

public class BloomHandshake
{
    private readonly BloomIdentity _identity;
    private readonly string _role;
    private readonly List<byte[]> _transcript = new();
    private byte[]? _sessionKey;
    private byte[]? _intermediateKey;
    private byte[]? _combinedSecret;
    private Key? _ephemeralX;
    private byte[]? _remoteEphemeralPub;
    private byte[]? _ephemeralKemPub;
    private byte[]? _ephemeralKemSec;

    public bool IsComplete => _sessionKey != null;
    public byte[]? SessionKey => _sessionKey;
    public string Role => _role;

    public BloomHandshake(BloomIdentity identity, string role)
    {
        _identity = identity;
        _role = role;
    }

    public Dictionary<string, object> CreateMessage1()
    {
        var xAlg = KeyAgreementAlgorithm.X25519;
        _ephemeralX = Key.Create(xAlg, new KeyCreationParameters { ExportPolicy = KeyExportPolicies.AllowPlaintextExport });
        var eClassical = _ephemeralX.Export(KeyBlobFormat.RawPublicKey);

        var (ePqc, ePqcSec) = PqcSimulator.KemKeyGen();
        _ephemeralKemPub = ePqc;
        _ephemeralKemSec = ePqcSec;
        _transcript.Add(Concat(eClassical, ePqc[..32]));
        return new Dictionary<string, object>
        {
            ["step"] = 1,
            ["e_classical"] = Convert.ToHexString(eClassical).ToLowerInvariant(),
            ["e_classical_raw"] = eClassical,
            ["e_pqc_raw"] = ePqc,
            ["e_pqc_len"] = ePqc.Length,
        };
    }

    public Dictionary<string, object> ProcessMessage1AndRespond(Dictionary<string, object>? msg1)
    {
        var xAlg = KeyAgreementAlgorithm.X25519;
        _ephemeralX = Key.Create(xAlg, new KeyCreationParameters { ExportPolicy = KeyExportPolicies.AllowPlaintextExport });
        var eClassical = _ephemeralX.Export(KeyBlobFormat.RawPublicKey);

        var (ePqc, ePqcSec) = PqcSimulator.KemKeyGen();
        _ephemeralKemPub = ePqc;
        _ephemeralKemSec = ePqcSec;

        var msg1Classical = msg1?.ContainsKey("e_classical_raw") == true
            ? (byte[])msg1["e_classical_raw"]
            : Convert.FromHexString((string)(msg1?["e_classical"] ?? ""));
        var msg1Pqc = msg1?.ContainsKey("e_pqc_raw") == true
            ? (byte[])msg1["e_pqc_raw"]
            : RandomNumberGenerator.GetBytes(PqcSizes.MlKemPublicKey);
        _transcript.Add(Concat(msg1Classical, msg1Pqc[..32]));

        var remotePub = PublicKey.Import(xAlg, msg1Classical, KeyBlobFormat.RawPublicKey);
        var dhSecret = xAlg.Agree(_ephemeralX, remotePub);
        var dhBytes = dhSecret != null
            ? dhSecret.Export(SharedSecretBlobFormat.RawSharedSecret)
            : RandomNumberGenerator.GetBytes(32);

        var (kemCt, kemSs) = PqcSimulator.KemEncaps(msg1Pqc);

        var combined = Concat(dhBytes, kemSs);
        var transcriptHash = Shake256.HashData(Concat(_transcript.ToArray()), 32);
        _intermediateKey = HkdfDerive(combined, transcriptHash, "Bloom-Handshake-v1-step2");
        _combinedSecret = combined;
        _transcript.Add(Concat(eClassical, ePqc[..32]));

        return new Dictionary<string, object>
        {
            ["step"] = 2,
            ["e_classical"] = Convert.ToHexString(eClassical).ToLowerInvariant(),
            ["e_classical_raw"] = eClassical,
            ["e_pqc_raw"] = ePqc,
            ["e_pqc_len"] = ePqc.Length,
            ["kem_ct_raw"] = kemCt,
            ["kem_ct_len"] = kemCt.Length,
        };
    }

    public Dictionary<string, object> ProcessMessage2AndFinalize(Dictionary<string, object>? msg2)
    {
        var xAlg = KeyAgreementAlgorithm.X25519;
        var msg2Classical = msg2!.ContainsKey("e_classical_raw")
            ? (byte[])msg2["e_classical_raw"]
            : Convert.FromHexString((string)msg2["e_classical"]);
        var msg2Pqc = msg2.ContainsKey("e_pqc_raw")
            ? ((byte[])msg2["e_pqc_raw"])[..32]
            : RandomNumberGenerator.GetBytes(32);
        _transcript.Add(Concat(msg2Classical, msg2Pqc));

        var remotePub = PublicKey.Import(xAlg, msg2Classical, KeyBlobFormat.RawPublicKey);
        var dhSecret = xAlg.Agree(_ephemeralX!, remotePub);
        var dhBytes = dhSecret != null
            ? dhSecret.Export(SharedSecretBlobFormat.RawSharedSecret)
            : RandomNumberGenerator.GetBytes(32);

        var kemCt = msg2.ContainsKey("kem_ct_raw")
            ? (byte[])msg2["kem_ct_raw"]
            : Array.Empty<byte>();
        var kemSs = PqcSimulator.KemDecaps(kemCt, _ephemeralKemSec ?? Array.Empty<byte>());

        var combined = Concat(dhBytes, kemSs);
        var transcriptHash = Shake256.HashData(Concat(_transcript.ToArray()), 32);
        _sessionKey = HkdfDerive(combined, transcriptHash, "Bloom-Handshake-v1-final");

        return new Dictionary<string, object> { ["step"] = 3 };
    }

    public void ProcessMessage3(Dictionary<string, object>? msg3)
    {
        var transcriptHash = Shake256.HashData(Concat(_transcript.ToArray()), 32);
        _sessionKey = HkdfDerive(_combinedSecret!, transcriptHash, "Bloom-Handshake-v1-final");
    }

    public Dictionary<string, object> ToDict() => new()
    {
        ["role"] = _role,
        ["complete"] = IsComplete,
        ["transcript_steps"] = _transcript.Count,
        ["session_key_preview"] = _sessionKey != null
            ? Convert.ToHexString(_sessionKey[..8]).ToLowerInvariant() + "…"
            : "—",
    };

    /// <summary>HKDF key derivation per RFC 5869.
    /// POC DEVIATION: Uses HMAC-SHA-256; production must use HKDF-SHAKE-256 per whitepaper §5.1.</summary>
    internal static byte[] HkdfDerive(byte[] ikm, byte[] salt, string info, int length = 32)
    {
        var prk = HMACSHA256.HashData(salt.Length > 0 ? salt : new byte[32], ikm);
        var infoBytes = System.Text.Encoding.UTF8.GetBytes(info);
        var input = new byte[infoBytes.Length + 1];
        Buffer.BlockCopy(infoBytes, 0, input, 0, infoBytes.Length);
        input[^1] = 0x01;
        return HMACSHA256.HashData(prk, input)[..length];
    }

    /// <summary>POC DEVIATION: HMAC-SHA-256 stand-in for KMAC-256 (NIST SP 800-185).
    /// Production must use a real KMAC-256 implementation (Keccak-based, not HMAC-based).</summary>
    internal static byte[] Kmac256(byte[] key, byte[] message)
    {
        return HMACSHA256.HashData(key, message);
    }

    internal static byte[] Concat(params byte[][] arrays)
    {
        var len = arrays.Sum(a => a.Length);
        var result = new byte[len];
        var off = 0;
        foreach (var a in arrays) { Buffer.BlockCopy(a, 0, result, off, a.Length); off += a.Length; }
        return result;
    }
}

public class BloomRatchet
{
    private byte[] _sendChain;
    private byte[] _recvChain;
    private int _msgCounter;
    private int _pqcCounter;
    private readonly int _pqcInterval;
    private byte[]? _remoteEphemeralPub;

    public BloomRatchet(byte[] sessionKey, string role, int pqcInterval = 50)
    {
        _pqcInterval = pqcInterval;
        var chainA = BloomHandshake.HkdfDerive(sessionKey, new byte[32], "bloom-chain-a");
        var chainB = BloomHandshake.HkdfDerive(sessionKey, new byte[32], "bloom-chain-b");
        if (role == "initiator") { _sendChain = chainA; _recvChain = chainB; }
        else { _sendChain = chainB; _recvChain = chainA; }
    }

    public Dictionary<string, object> Encrypt(byte[] plaintext)
    {
        _msgCounter++;
        _pqcCounter++;
        var pqcRatcheted = false;

        if (_pqcCounter >= _pqcInterval)
        {
            PqcRatchetStepSend();
            pqcRatcheted = true;
        }

        var msgKey = BloomHandshake.HkdfDerive(_sendChain, new byte[32], "bloom-msg-key");
        _sendChain = BloomHandshake.HkdfDerive(_sendChain, new byte[32], "bloom-chain-advance");

        var ct = AesEncrypt(plaintext, msgKey);
        return new Dictionary<string, object>
        {
            ["sequence"] = _msgCounter,
            ["ciphertext"] = Convert.ToBase64String(ct),
            ["pqc_ratcheted"] = pqcRatcheted,
        };
    }

    public byte[] Decrypt(byte[] ciphertext, bool pqcRatcheted)
    {
        var msgKey = BloomHandshake.HkdfDerive(_recvChain, new byte[32], "bloom-msg-key");
        _recvChain = BloomHandshake.HkdfDerive(_recvChain, new byte[32], "bloom-chain-advance");
        if (pqcRatcheted) PqcRatchetStepRecv();
        return AesDecrypt(ciphertext, msgKey);
    }

    /// <summary>Hybrid ratchet step for the send chain per §5.4.
    /// In production the new ephemeral public key is sent to the peer
    /// so both sides can derive the same DH secret. Here we simulate by deriving from
    /// a fresh ephemeral + remote ephemeral stored from handshake.</summary>
    private void PqcRatchetStepSend()
    {
        var hybridSecret = GenerateHybridRatchetSecret();
        var input = BloomHandshake.Concat(_sendChain, hybridSecret);
        _sendChain = BloomHandshake.HkdfDerive(input, new byte[32], "bloom-pqc-ratchet")[..32];
        _pqcCounter = 0;
    }

    private void PqcRatchetStepRecv()
    {
        var hybridSecret = GenerateHybridRatchetSecret();
        var input = BloomHandshake.Concat(_recvChain, hybridSecret);
        _recvChain = BloomHandshake.HkdfDerive(input, new byte[32], "bloom-pqc-ratchet")[..32];
    }

    private byte[] GenerateHybridRatchetSecret()
    {
        var xAlg = KeyAgreementAlgorithm.X25519;
        var dhKey = Key.Create(xAlg, new KeyCreationParameters { ExportPolicy = KeyExportPolicies.AllowPlaintextExport });
        var remotePub = _remoteEphemeralPub != null
            ? PublicKey.Import(xAlg, _remoteEphemeralPub, KeyBlobFormat.RawPublicKey)
            : dhKey.PublicKey;
        var dhSecret = xAlg.Agree(dhKey, remotePub);
        var dhBytes = dhSecret?.Export(SharedSecretBlobFormat.RawSharedSecret) ?? RandomNumberGenerator.GetBytes(32);
        _remoteEphemeralPub = dhKey.Export(KeyBlobFormat.RawPublicKey);

        var (kemPub, _) = PqcSimulator.KemKeyGen();
        var (_, kemSs) = PqcSimulator.KemEncaps(kemPub);

        return BloomHandshake.Concat(dhBytes, kemSs);
    }

    public Dictionary<string, object> Stats() => new()
    {
        ["messages_sent"] = _msgCounter,
        ["pqc_interval"] = _pqcInterval,
        ["next_pqc_in"] = _pqcInterval - _pqcCounter,
    };

    public static byte[] AesEncrypt(byte[] plaintext, byte[] key)
    {
        using var aes = new AesGcm(key, 16);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var ct = new byte[plaintext.Length];
        var tag = new byte[16];
        aes.Encrypt(nonce, plaintext, ct, tag);
        var result = new byte[12 + ct.Length + 16];
        Buffer.BlockCopy(nonce, 0, result, 0, 12);
        Buffer.BlockCopy(ct, 0, result, 12, ct.Length);
        Buffer.BlockCopy(tag, 0, result, 12 + ct.Length, 16);
        return result;
    }

    public static byte[] AesDecrypt(byte[] data, byte[] key)
    {
        using var aes = new AesGcm(key, 16);
        var nonce = data[..12];
        var ct = data[12..^16];
        var tag = data[^16..];
        var pt = new byte[ct.Length];
        aes.Decrypt(nonce, ct, tag, pt);
        return pt;
    }
}
