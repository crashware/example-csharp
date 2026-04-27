# Bloom Protocol — C# Proof of Concept

An ASP.NET Minimal API implementation of the full Bloom Protocol stack using `System.Security.Cryptography` for classical primitives and structurally accurate PQC simulation.

## Quick Start

```bash
dotnet run
```

Open [http://localhost:5002](http://localhost:5002) in your browser. Run additional instances on different ports:

```bash
ASPNETCORE_URLS=http://localhost:5003 dotnet run
```

## Architecture

The protocol stack is implemented as C# classes under `Bloom/`:

| Namespace | Layer | Description |
|-----------|-------|-------------|
| `Bloom.Transport` | 0 | `ITransport` / `IConnection` interfaces, `LoopbackTransport` |
| `Bloom.Crypto` | 1 | `BloomIdentity`, `BloomHandshake`, `BloomRatchet`, `PqcSimulator` — ML-KEM-1024 (FIPS 203), ML-DSA-87 (FIPS 204), SLH-DSA-256s (FIPS 205) |
| `Bloom.Mesh` | 2 | `KademliaDht` (k=20), `GossipEngine` ("Pollination"), `MeshRouter`, `TopologyManager` |
| `Bloom.Morph` | 3 | `MorphEngine`, `IDisguise` (HTTPS/HTTP2/DNS/WebSocket/raw), `MorphContext`, `BurstMasker`, `FrameFormatRotation` |
| `Bloom.Protocol` | 4 | `BloomMessage`, `Garden` (Public/Private/Ephemeral "Wildflowers"/Persistent "Perennials"), `ProtocolEngine` (IRC mapping: ALIAS↔NICK, MSG↔PRIVMSG), `CapabilitySet`, `ExtensionRegistry` |
| `Bloom.Greenhouse` | — | `BloomAddress` (`bloom:<fp>`), `ServiceDescriptor`, `RendezvousProtocol`, `GreenhouseService`, AES-256-GCM onion circuits |
| `Bloom.Sdk` | — | `BloomClient` wrapping all layers |

## API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/state` | GET | Full node state |
| `/api/identity` | GET | Identity key bundle |
| `/api/morph` | GET | Morph engine state |
| `/api/morph/disguise` | POST | Change disguise |
| `/api/gardens` | GET/POST | List or create gardens |
| `/api/gardens/{id}/messages` | GET/POST | Read or send messages |
| `/api/mesh/peer` | POST | Add virtual peer |
| `/api/mesh/routing` | POST | Change routing mode |
| `/api/greenhouse/start` | POST | Start greenhouse |
| `/api/greenhouse/simulate` | POST | Simulate connection flow |

## Extending

```csharp
var registry = new ExtensionRegistry();
registry.Register(0x8001, "myapp:video:offer", msg => HandleVideoOffer(msg));
```

Add new transports by implementing `ITransport` and `IConnection`.
Add new morph disguises by implementing `IDisguise`.
