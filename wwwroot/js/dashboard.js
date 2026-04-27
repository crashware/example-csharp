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

/**
 * Bloom Protocol PoC — C# Dashboard Controller
 * (Identical API surface as the Python dashboard)
 */

const API = '';
let state = {};
let currentGardenId = null;

async function api(path, opts = {}) {
  const res = await fetch(API + path, {
    headers: { 'Content-Type': 'application/json' },
    ...opts,
    body: opts.body ? JSON.stringify(opts.body) : undefined,
  });
  return res.json();
}

function esc(s) { const d = document.createElement('div'); d.textContent = s; return d.innerHTML; }

function renderIdentity() {
  const info = state.identity;
  const el = document.getElementById('identity-body');
  if (!el || !info) return;
  const keys = info.keys || {};
  el.innerHTML = `
    <div class="kv-grid">
      <span class="kv-label">Fingerprint</span>
      <span class="kv-value accent">${info.fingerprint_hex || info.fingerprintHex || ''}</span>
      <span class="kv-label">Bundle Size</span>
      <span class="kv-value">${(info.bundle_size || info.bundleSize || 0).toLocaleString()} bytes</span>
    </div>
    <div class="section-label">Key Bundle</div>
    <table class="data-table"><thead><tr><th>Algorithm</th><th>Key</th><th>Size</th></tr></thead><tbody>
      ${Object.entries(keys).map(([k, v]) =>
        `<tr><td>${v.algorithm}</td><td>${k}</td><td>${v.size} B</td></tr>`
      ).join('')}
    </tbody></table>`;
}

function renderMesh() {
  const m = state.mesh || {};
  const dht = m.dht || {};
  const peers = state.peers || [];
  const el = document.getElementById('mesh-body');
  if (!el) return;
  el.innerHTML = `
    <div class="kv-grid">
      <span class="kv-label">Node ID</span><span class="kv-value accent">${dht.node_id || dht.nodeId || '—'}</span>
      <span class="kv-label">DHT Peers</span><span class="kv-value green">${dht.total_peers || dht.totalPeers || 0}</span>
      <span class="kv-label">Routing</span><span class="kv-value purple">${m.routing?.mode || 'direct'}</span>
    </div>
    <div class="section-label">Connected Peers</div>
    <div class="peer-list">${peers.map(p => `<span class="peer-chip">${p.alias || p.id}</span>`).join('')}</div>
    <div class="mt-3 btn-group">
      <button class="btn btn-sm" onclick="addPeer()">Add Peer</button>
      <select class="btn btn-sm" onchange="setRouting(this.value)">
        ${['direct','relay','multipath','onion'].map(m =>
          `<option value="${m}">${m}</option>`
        ).join('')}
      </select>
    </div>`;
}

function renderMorph() {
  const info = state.morph;
  const el = document.getElementById('morph-body');
  if (!el || !info) return;
  const ctx = info.context || {};
  el.innerHTML = `
    <div class="kv-grid">
      <span class="kv-label">Disguise</span><span class="kv-value cyan">${info.disguise}</span>
      <span class="kv-label">Metamorphic</span><span class="kv-value ${info.metamorphic ? 'green' : ''}">${info.metamorphic ? 'On' : 'Off'}</span>
      <span class="kv-label">Frames</span><span class="kv-value">${info.frames_processed || info.framesProcessed || 0}</span>
    </div>
    <div class="section-label">Context</div>
    <div class="kv-grid">
      <span class="kv-label">Magic</span><span class="kv-value accent">${ctx.magic_bytes || ctx.magicBytes || ''}</span>
      <span class="kv-label">SNI</span><span class="kv-value">${ctx.sni || ''}</span>
      <span class="kv-label">Padding</span><span class="kv-value">${ctx.padding_target || ctx.paddingTarget || 0} B</span>
    </div>
    <div class="section-label">Wire Sample</div>
    <div class="hex-block">${info.sample_wire_hex || info.sampleWireHex || ''}</div>
    <div class="mt-3 btn-group">
      ${['https-mimic','http2-mimic','dns-tunnel','ws-mimic','raw'].map(d =>
        `<button class="btn btn-sm ${d === info.disguise ? 'btn-primary' : ''}" onclick="setDisguise('${d}')">${d}</button>`
      ).join('')}
    </div>`;
}

function renderProtocol() {
  const gardens = state._gardens || [];
  const el = document.getElementById('protocol-body');
  if (!el) return;
  el.innerHTML = `
    <div class="section-label">Gardens</div>
    <table class="data-table mb-2"><thead><tr><th>Name</th><th>Type</th><th>Members</th><th>Msgs</th><th></th></tr></thead><tbody>
      ${gardens.length === 0 ? '<tr><td colspan="5" class="muted">No gardens</td></tr>' : ''}
      ${gardens.map(g => `<tr><td class="green">${esc(g.name)}</td><td>${g.type}</td><td>${g.members}</td>
        <td>${g.message_count || g.messageCount || 0}</td>
        <td><button class="btn btn-sm" onclick="openGarden('${g.id_full || g.idFull}')">Open</button></td></tr>`).join('')}
    </tbody></table>
    <div class="btn-group mb-2">
      <input type="text" id="garden-name" placeholder="Garden name" style="width:140px">
      <select id="garden-type"><option value="public">PUBLIC</option><option value="private">PRIVATE</option>
        <option value="ephemeral">EPHEMERAL</option><option value="persistent">PERSISTENT</option></select>
      <button class="btn btn-sm btn-primary" onclick="createGarden()">Create</button>
    </div><div id="garden-messages"></div>`;
}

function renderGreenhouse() {
  const gh = state.greenhouse;
  const el = document.getElementById('greenhouse-body');
  if (!el) return;
  if (!gh) { el.innerHTML = `<p class="muted mb-2">No greenhouse running.</p><button class="btn btn-primary" onclick="startGreenhouse()">Start Greenhouse</button>`; return; }
  el.innerHTML = `
    <div class="kv-grid">
      <span class="kv-label">.bloom Address</span><span class="kv-value accent">${gh.short_address || gh.shortAddress || ''}</span>
      <span class="kv-label">Status</span><span class="kv-value green">${gh.running ? 'Running' : 'Stopped'}</span>
      <span class="kv-label">Intro Points</span><span class="kv-value">${gh.intro_points || gh.introPoints || 0}</span>
    </div>
    <button class="btn btn-primary mt-3" onclick="simConnection()">Simulate Connection</button>
    <div id="gh-result"></div>`;
}

function renderInspector() {
  const caps = state.capabilities || {};
  const log = (state.protocol?.recent_log || state.protocol?.recentLog || []).slice(-10);
  const el = document.getElementById('inspector-body');
  if (!el) return;
  el.innerHTML = `
    <div class="section-label">Capabilities</div>
    <div class="kv-grid">
      <span class="kv-label">Transports</span><span class="kv-value">${(caps.transports || []).join(', ')}</span>
      <span class="kv-label">Morph</span><span class="kv-value">${(caps.morph_modes || caps.morphModes || []).join(', ')}</span>
      <span class="kv-label">Features</span><span class="kv-value">${(caps.features || []).join(', ')}</span>
    </div>
    <div class="section-label">Recent Activity</div>
    <div class="message-list">
      ${log.map(l => `<div class="message-item"><div class="message-item__meta">
        <span class="message-item__from">${l.from || ''}</span> ${l.command || ''}</div>
        <div class="message-item__content">${esc(String(l.content || ''))}</div></div>`).join('')}
    </div>`;
}

function renderAll() { renderIdentity(); renderMesh(); renderMorph(); renderProtocol(); renderGreenhouse(); renderInspector(); }

async function addPeer() { await api('/api/mesh/peer', { method: 'POST' }); await refresh(); }
async function setRouting(mode) { await api('/api/mesh/routing', { method: 'POST', body: { mode } }); await refresh(); }
async function setDisguise(name) { await api('/api/morph/disguise', { method: 'POST', body: { name } }); await refresh(); }
async function createGarden() {
  const name = document.getElementById('garden-name')?.value?.trim();
  const type = document.getElementById('garden-type')?.value;
  if (!name) return;
  await api('/api/gardens', { method: 'POST', body: { name, type } });
  await refresh();
}
async function openGarden(id) {
  currentGardenId = id;
  const msgs = await api(`/api/gardens/${id}/messages`);
  const el = document.getElementById('garden-messages');
  if (!el) return;
  el.innerHTML = `<div class="section-label">Messages</div><div class="message-list">
    ${(Array.isArray(msgs) ? msgs : []).map(m => `<div class="message-item"><div class="message-item__meta">
      <span class="message-item__from">${m.from || ''}</span></div>
      <div class="message-item__content">${esc(m.plaintext_preview || m.content || '')}</div></div>`).join('')}
    </div><div class="flex gap-2 mt-2">
      <input type="text" id="msg-input" placeholder="Type a message…" class="w-full" onkeydown="if(event.key==='Enter')sendMsg()">
      <button class="btn btn-sm btn-primary" onclick="sendMsg()">Send</button></div>`;
}
async function sendMsg() {
  const input = document.getElementById('msg-input');
  if (!input?.value?.trim() || !currentGardenId) return;
  await api(`/api/gardens/${currentGardenId}/messages`, { method: 'POST', body: { content: input.value.trim() } });
  input.value = ''; await openGarden(currentGardenId); await refresh();
}
async function startGreenhouse() { await api('/api/greenhouse/start', { method: 'POST' }); await refresh(); }
async function simConnection() {
  const result = await api('/api/greenhouse/simulate', { method: 'POST' });
  const el = document.getElementById('gh-result');
  if (!el || result.error) return;
  const steps = result.steps || [];
  el.innerHTML = `<div class="section-label mt-3">Connection: ${(result.address || '').slice(0, 30)}…</div>
    <div class="steps">${steps.map(s => `<div class="step"><div class="step__number">${s.step}</div>
      <div class="step__content"><div class="step__title">${s.name}</div>
      <div class="step__detail">${s.detail}</div></div></div>`).join('')}</div>`;
  await refresh();
}

async function refresh() {
  state = await api('/api/state');
  state._gardens = await api('/api/gardens');
  renderAll();
}
document.addEventListener('DOMContentLoaded', () => refresh());
setInterval(refresh, 5000);
