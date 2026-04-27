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

// Bloom Protocol PoC — C# / ASP.NET Minimal API Dashboard
//
// Serves a web dashboard and exposes the Bloom Protocol stack via REST.
//
// Usage:
//   dotnet run                           # default port 5002
//   ASPNETCORE_URLS=http://+:8080 dotnet run  # custom port

using BloomPoC.Bloom.Sdk;
using BloomPoC.Bloom.Protocol;
using BloomPoC.Bloom.Greenhouse;
using BloomPoC.Bloom.Mesh;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(
    Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://localhost:5002"
);

var app = builder.Build();
app.UseStaticFiles();

// -- Global Bloom client (one per process = one node) --
var client = new BloomClient();
client.Start();
client.PopulateMesh(8);
client.SetAlias("csharp-node");

// ---------------------------------------------------------------------------
// API Endpoints
// ---------------------------------------------------------------------------

app.MapGet("/", () => Results.File(
    Path.Combine(app.Environment.WebRootPath, "index.html"), "text/html"));

app.MapGet("/api/state", () => Results.Json(client.GetState()));
app.MapGet("/api/identity", () => Results.Json(client.GetIdentityInfo()));
app.MapGet("/api/morph", () => Results.Json(client.Morph!.Inspect()));

app.MapPost("/api/morph/disguise", (DisguiseRequest req) =>
{
    try { client.SetDisguise(req.Name ?? "raw"); return Results.Json(client.Morph!.Inspect()); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.MapGet("/api/gardens", () => Results.Json(client.DiscoverGardens()));

app.MapPost("/api/gardens", (CreateGardenRequest req) =>
{
    var type = Enum.TryParse<GardenType>(req.Type, true, out var t) ? t : GardenType.Public;
    var garden = client.CreateGarden(req.Name ?? "unnamed", type);
    return Results.Json(garden.ToDict());
});

app.MapGet("/api/gardens/{id}/messages", (string id) =>
{
    var g = client.Protocol!.GetGarden(id);
    return g != null ? Results.Json(g.Messages.TakeLast(50).ToList()) : Results.NotFound();
});

app.MapPost("/api/gardens/{id}/messages", (string id, SendMessageRequest req) =>
{
    var msg = client.SendMessage(id, req.Content ?? "");
    return msg != null ? Results.Json(msg) : Results.NotFound();
});

app.MapPost("/api/mesh/peer", () =>
{
    var peer = client.AddVirtualNode();
    return Results.Json(new { id = peer.Id[..16] + "…", alias = peer.Alias });
});

app.MapPost("/api/mesh/routing", (RoutingRequest req) =>
{
    client.SetRoutingMode(req.Mode ?? "direct");
    return Results.Json(new { mode = req.Mode });
});

app.MapGet("/api/greenhouse", () =>
    client.Greenhouse != null ? Results.Json(client.Greenhouse.ToDict()) : Results.Json((object?)null));

app.MapPost("/api/greenhouse/start", () =>
{
    var gh = client.StartGreenhouse();
    return Results.Json(gh.ToDict());
});

app.MapPost("/api/greenhouse/simulate", () =>
{
    var result = client.SimulateGreenhouseConnection();
    return result != null ? Results.Json(result) : Results.BadRequest(new { error = "No greenhouse" });
});

app.MapPost("/api/gardens/{id}/permit", (string id, PermitRequest req) =>
{
    var ok = client.Protocol!.Permit(id, req.Target ?? "", req.Permission ?? "read");
    return Results.Json(new { ok });
});

app.MapPost("/api/announce", (AnnounceRequest req) =>
{
    client.Protocol!.Announce(req.Payload ?? "", client.Gossip);
    return Results.Json(new { ok = true });
});

app.MapGet("/api/lookup/{fingerprint}", (string fingerprint) =>
{
    var alias = client.Protocol!.Lookup(fingerprint);
    return Results.Json(new { fingerprint, alias });
});

app.MapPost("/api/gossip", (GossipRequest req) =>
{
    var msg = client.PublishGossip(req.Topic ?? "general", req.Payload ?? "");
    return Results.Json(msg);
});

app.MapPost("/api/morph/encode", (MorphDataRequest req) =>
{
    var raw = System.Text.Encoding.UTF8.GetBytes(req.Data ?? "");
    var encoded = client.MorphEncode(raw);
    return Results.Json(new { hex = Convert.ToHexString(encoded).ToLowerInvariant(), length = encoded.Length });
});

app.MapPost("/api/morph/decode", (MorphHexRequest req) =>
{
    var raw = Convert.FromHexString(req.Hex ?? "");
    var decoded = client.MorphDecode(raw);
    return Results.Json(new { data = System.Text.Encoding.UTF8.GetString(decoded), length = decoded.Length });
});

app.MapPost("/api/gardens/{id}/join", (string id) =>
{
    var g = client.JoinGarden(id);
    return g != null ? Results.Json(g.ToDict()) : Results.NotFound(new { error = "Garden not found" });
});

app.MapPost("/api/gardens/{id}/leave", (string id) =>
{
    client.LeaveGarden(id);
    return Results.Json(new { ok = true });
});

// ---------------------------------------------------------------------------
// Start
// ---------------------------------------------------------------------------

var url = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://localhost:5002";
Console.WriteLine();
Console.WriteLine("  Bloom Protocol PoC — C# / ASP.NET");
Console.WriteLine($"  Dashboard:  {url}");
Console.WriteLine($"  API:        {url}/api/state");
Console.WriteLine();

app.Run();

// -- Request DTOs --
record DisguiseRequest(string? Name);
record CreateGardenRequest(string? Name, string? Type);
record SendMessageRequest(string? Content);
record RoutingRequest(string? Mode);
record PermitRequest(string? Target, string? Permission);
record AnnounceRequest(string? Payload);
record GossipRequest(string? Topic, string? Payload);
record MorphDataRequest(string? Data);
record MorphHexRequest(string? Hex);
