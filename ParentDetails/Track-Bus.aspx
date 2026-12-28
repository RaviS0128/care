<%@ Page Title="" Language="VB" MasterPageFile="~/ParentDetails/MasterPage.master" AutoEventWireup="false" CodeFile="Track-Bus.aspx.vb" Inherits="ParentDetails_Track_Bus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Track Bus
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentStudent" runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.css" />
    <style>
        #busMap { height: 62vh; min-height: 360px; border-radius: 12px; }
        .leaflet-tile-pane { filter: invert(1) hue-rotate(180deg) brightness(.95) contrast(.9); }
        .bus-pin { font-size: 26px; line-height: 1; text-shadow: 0 2px 6px rgba(0,0,0,.6); }
        .bus-pin.off { opacity: .45; }
        .stop-dot { width: 12px; height: 12px; border-radius: 50%; background: #60a5fa; border: 2px solid #0f172a; }
        .stop-dot.mine { width: 18px; height: 18px; background: #2dd4a7; border-color: #fff; box-shadow: 0 0 0 4px rgba(45,212,167,.35); }
        .tb-chip { display: inline-block; padding: 4px 14px; border-radius: 99px; font-weight: 700; font-size: 13px; }
        .tb-live { background: rgba(45,212,167,.16); color: #2dd4a7; }
        .tb-wait { background: rgba(251,191,36,.16); color: #fbbf24; }
        .tb-off  { background: rgba(148,163,184,.16); color: #94a3b8; }
        .tb-lost { background: rgba(248,113,113,.16); color: #f87171; }
        .tb-row { display: flex; justify-content: space-between; gap: 12px; padding: 8px 0; border-bottom: 1px solid var(--line); }
        .tb-row:last-child { border: 0; }
        .tb-row span:first-child { color: var(--muted); }
        #tbStops tr.mine td { background: rgba(45,212,167,.12); font-weight: 600; }
    </style>

    <div class="osr-page">
        <div class="osr-card" id="tbEmpty" style="display:none">
            <h3 class="osr-h">No bus found</h3>
            <p class="osr-hint">No school bus is assigned to your child yet. Please contact the school office.</p>
        </div>

        <div class="osr-split" id="tbMain" style="grid-template-columns:minmax(0,2fr) minmax(280px,1fr);display:none">
            <div class="osr-card" style="padding:10px"><div id="busMap"></div></div>
            <div>
                <div class="osr-card">
                    <h3 class="osr-h">Your child's bus</h3>
                    <div class="osr-form" id="tbChildBox" style="grid-template-columns:1fr;margin-bottom:12px;display:none">
                        <div class="osr-f"><label>Child</label><select id="tbChild" class="form-control"></select></div>
                    </div>
                    <div style="margin-bottom:12px"><span id="tbChip" class="tb-chip tb-off">Loading...</span></div>
                    <div class="tb-row"><span>Bus</span><span id="tbBus">-</span></div>
                    <div class="tb-row"><span>Driver</span><span id="tbDriver">-</span></div>
                    <div class="tb-row"><span>Your stop</span><span id="tbStop">-</span></div>
                    <div class="tb-row"><span>Distance</span><span id="tbDist">-</span></div>
                    <div class="tb-row"><span>Approx. arrival</span><span id="tbEta">-</span></div>
                    <div class="tb-row"><span>Speed</span><span id="tbSpeed">-</span></div>
                    <div class="tb-row"><span>Last update</span><span id="tbAgo">-</span></div>
                    <p class="osr-hint" style="margin:10px 0 0">The distance is a straight-line estimate and the arrival time is approximate. Live tracking works only while the bus is on a trip.</p>
                </div>
                <div class="osr-card osr-tw osr-scroll" style="max-height:300px">
                    <table class="table" id="tbStops">
                        <thead><tr><th>No.</th><th>Stop</th><th>Morning</th><th>Afternoon</th></tr></thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.js"></script>
    <script>
        (function () {
            var map = L.map('busMap').setView([20.5937, 78.9629], 5);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap contributors' }).addTo(map);
            var stopLayer = L.layerGroup().addTo(map), busMarker = null, data = null, child = null, fitKey = '', fetchedAt = 0, lastLive = null;

            function $(id) { return document.getElementById(id); }
            function esc(s) { return String(s == null ? '' : s).replace(/[&<>"]/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]; }); }
            function km(a, b, c, d) {
                var R = 6371, t = Math.PI / 180, dl = (c - a) * t, dg = (d - b) * t;
                var x = Math.sin(dl / 2) * Math.sin(dl / 2) + Math.cos(a * t) * Math.cos(c * t) * Math.sin(dg / 2) * Math.sin(dg / 2);
                return 2 * R * Math.atan2(Math.sqrt(x), Math.sqrt(1 - x));
            }
            function chip(cls, text) { var c = $('tbChip'); c.className = 'tb-chip ' + cls; c.textContent = text; }
            function ago(sec) {
                if (sec == null) return '-';
                if (sec < 60) return sec + ' seconds ago';
                var m = Math.round(sec / 60); return m + ' minute' + (m > 1 ? 's' : '') + ' ago';
            }

            function drawRoute(route) {
                stopLayer.clearLayers();
                var tb = $('tbStops').querySelector('tbody'); tb.innerHTML = '';
                var pts = [];
                (route.stops || []).forEach(function (s) {
                    var mine = child && s.no == child.stopNo;
                    var tr = document.createElement('tr'); if (mine) tr.className = 'mine';
                    tr.innerHTML = '<td>' + esc(s.no) + '</td><td>' + esc(s.name) + '</td><td>' + esc(s.morning) + '</td><td>' + esc(s.afternoon) + '</td>';
                    tb.appendChild(tr);
                    if (s.lat != null) {
                        var ll = [s.lat, s.lng]; pts.push(ll);
                        L.marker(ll, { icon: L.divIcon({ className: '', html: '<div class="stop-dot' + (mine ? ' mine' : '') + '"></div>', iconSize: [18, 18], iconAnchor: [9, 9] }) })
                            .bindTooltip(esc(s.no) + '. ' + esc(s.name)).addTo(stopLayer);
                    }
                });
                if (pts.length > 1) L.polyline(pts, { color: '#60a5fa', weight: 3, opacity: .5, dashArray: '6 8' }).addTo(stopLayer);
                return pts;
            }

            function render() {
                if (!data || !child) return;
                var route = data.routes[child.route] || { stops: [], live: [] };
                var key = child.stId + '|' + child.route;
                var pts = drawRoute(route);
                var live = (route.live && route.live.length) ? route.live[0] : null; lastLive = live;
                $('tbStop').textContent = child.stopName ? (child.stopNo + '. ' + child.stopName) : '-';
                $('tbBus').textContent = live ? live.regNo : '-';
                $('tbDriver').textContent = live ? live.driver || '-' : '-';

                var havePos = live && live.tripActive && live.lat != null;
                if (busMarker) { map.removeLayer(busMarker); busMarker = null; }
                if (!live) { chip('tb-off', 'No bus set up for this route'); }
                else if (!live.tripActive) { chip('tb-off', 'Bus is not on a trip'); }
                else if (!havePos) { chip('tb-wait', 'Trip started, waiting for GPS'); }
                else if (live.secondsAgo > 90) { chip('tb-lost', 'Signal lost'); }
                else { chip('tb-live', 'Live'); }

                var all = pts.slice();
                if (havePos) {
                    var ll = [live.lat, live.lng]; all.push(ll);
                    var stale = live.secondsAgo > 90;
                    busMarker = L.marker(ll, { icon: L.divIcon({ className: '', html: '<div class="bus-pin' + (stale ? ' off' : '') + '">🚌</div>', iconSize: [30, 30], iconAnchor: [15, 15] }) }).addTo(map);
                    $('tbSpeed').textContent = live.speed != null ? Math.round(live.speed) + ' km/h' : '-';
                    if (child.lat != null) {
                        var d = km(live.lat, live.lng, child.lat, child.lng);
                        $('tbDist').textContent = d < 0.3 ? 'At or near your stop' : d.toFixed(1) + ' km';
                        var mins = Math.max(1, Math.round(d / 20 * 60));
                        $('tbEta').textContent = d < 0.3 ? 'Now' : '~' + mins + ' min';
                    } else { $('tbDist').textContent = '-'; $('tbEta').textContent = '-'; }
                } else { $('tbSpeed').textContent = '-'; $('tbDist').textContent = '-'; $('tbEta').textContent = '-'; $('tbAgo').textContent = '-'; }

                if (fitKey !== key && all.length) { map.fitBounds(all, { padding: [40, 40], maxZoom: 16 }); fitKey = key; }
            }

            // keep "last update" ticking between refreshes
            setInterval(function () {
                if (lastLive && lastLive.tripActive && lastLive.lat != null) {
                    $('tbAgo').textContent = ago(lastLive.secondsAgo + Math.round((Date.now() - fetchedAt) / 1000));
                }
            }, 1000);

            function pickChild(id) {
                child = null;
                (data.children || []).forEach(function (c) { if (String(c.stId) === String(id)) child = c; });
                if (!child && data.children && data.children.length) child = data.children[0];
                fitKey = ''; render();
            }

            function load() {
                fetch('/Bus/BusLive.ashx?mine=1', { credentials: 'same-origin', cache: 'no-store' })
                    .then(function (r) { if (!r.ok) throw new Error(r.status); return r.json(); })
                    .then(function (d) {
                        data = d; fetchedAt = Date.now();
                        var kids = d.children || [];
                        if (!kids.length) { $('tbEmpty').style.display = ''; $('tbMain').style.display = 'none'; return; }
                        $('tbEmpty').style.display = 'none'; $('tbMain').style.display = '';
                        setTimeout(function () { map.invalidateSize(); }, 50);
                        var sel = $('tbChild');
                        if (!sel.options.length) {
                            kids.forEach(function (k) { var o = document.createElement('option'); o.value = k.stId; o.textContent = k.name; sel.appendChild(o); });
                            $('tbChildBox').style.display = kids.length > 1 ? '' : 'none';
                            sel.onchange = function () { pickChild(sel.value); };
                        }
                        pickChild(child ? child.stId : kids[0].stId);
                    })
                    .catch(function () { chip('tb-lost', 'Could not load. Retrying...'); $('tbMain').style.display = ''; });
            }
            load();
            setInterval(function () { if (!document.hidden) load(); }, 8000);
            document.addEventListener('visibilitychange', function () { if (!document.hidden) load(); });
        })();
    </script>
</asp:Content>
