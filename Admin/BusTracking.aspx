<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="BusTracking.aspx.vb" Inherits="Admin_BusTracking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="header" runat="Server">
    Live Bus Tracking
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.css" />
    <style>
        #busMap { height: 420px; border-radius: 12px; }
        .leaflet-tile-pane { filter: invert(1) hue-rotate(180deg) brightness(.95) contrast(.9); }
        .bus-pin { font-size: 22px; line-height: 1; text-shadow: 0 2px 6px rgba(0,0,0,.6); }
        .bus-pin.off { opacity: .45; }
        .osr-grid { overflow: auto; padding: 0; }
        .osr-grid table { width: 100%; margin: 0; border-collapse: collapse; border: 0; }
        .osr-grid th { padding: 12px 14px; background: var(--card2); font-weight: 600; white-space: nowrap; border-bottom: 1px solid var(--line) !important; }
        .osr-grid td { padding: 11px 14px; border-top: 1px solid var(--line) !important; vertical-align: middle; }
        .osr-grid tr:hover > td { background: rgba(255,255,255,.04); }
        .tok { font-family: Consolas, monospace; font-size: 15px; letter-spacing: .5px; }
    </style>

    <div class="osr-page">

        <div class="osr-card">
            <h3 class="osr-h">All buses on the map <span class="osr-hint" id="busCount" style="margin-left:8px"></span></h3>
            <div id="busMap"></div>
        </div>

        <asp:Panel ID="pnlToken" runat="server" Visible="false" CssClass="osr-card">
            <h3 class="osr-h">Phone token for <asp:Label ID="lblTokenBus" runat="server"></asp:Label></h3>
            <div class="osr-info">Give this token to the driver. <b>It is shown only once</b> and cannot be read again. If it is lost, generate a new one (the old one stops working).</div>
            <div class="osr-form" style="grid-template-columns:1fr">
                <div class="osr-f">
                    <asp:TextBox ID="txtToken" runat="server" ReadOnly="true" CssClass="form-control tok"></asp:TextBox>
                </div>
            </div>
            <div class="osr-actions">
                <button type="button" class="btn btn-default" onclick="var t=document.getElementById('<%= txtToken.ClientID %>'); t.select(); document.execCommand('copy');">Copy token</button>
                <span class="osr-hint">Driver page: <b>/Driver/index.html</b></span>
            </div>
        </asp:Panel>

        <div class="osr-card">
            <h3 class="osr-h">Add a bus</h3>
            <div class="osr-form osr-form-3">
                <div class="osr-f"><label>Registration No.</label><asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" MaxLength="30" placeholder="MH01AB1234"></asp:TextBox></div>
                <div class="osr-f"><label>Bus route</label><asp:DropDownList ID="ddlRoute" runat="server" CssClass="form-control"></asp:DropDownList></div>
                <div class="osr-f"><label>Driver name <span class="osr-hint">(optional)</span></label><asp:TextBox ID="txtDriver" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></div>
                <div class="osr-f"><label>Driver mobile <span class="osr-hint">(optional)</span></label><asp:TextBox ID="txtDriverMob" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox></div>
            </div>
            <div class="osr-actions">
                <asp:Button ID="btnAddBus" runat="server" Text="Add bus" CssClass="btn btn-primary" />
                <asp:Label ID="lblMsg" runat="server" CssClass="osr-msg"></asp:Label>
            </div>
        </div>

        <h3 class="osr-h" style="margin:0 0 8px">Buses and phones</h3>
        <div class="osr-card osr-grid">
            <asp:GridView ID="gvBuses" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="table table-hover" EmptyDataText="No buses added yet.">
                <Columns>
                    <asp:BoundField DataField="RegNo" HeaderText="Bus" />
                    <asp:BoundField DataField="RouteNo" HeaderText="Route" />
                    <asp:BoundField DataField="DriverName" HeaderText="Driver" />
                    <asp:BoundField DataField="DriverMobile" HeaderText="Driver mobile" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="LastSeenAt" HeaderText="Phone last seen" DataFormatString="{0:dd-MMM HH:mm}" NullDisplayText="-" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Phone token">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbToken" runat="server" CommandName="Token" CommandArgument='<%# Eval("BusId") %>' CssClass="osr-btn-sm"
                                OnClientClick="return confirm('Generate a new token? The old token of this bus will stop working.');">New token</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.js"></script>
    <script>
        (function () {
            var map = L.map('busMap').setView([20.5937, 78.9629], 5);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap contributors' }).addTo(map);
            var markers = {}, fitted = false;
            function esc(s) { return String(s == null ? '' : s).replace(/[&<>"]/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]; }); }
            function load() {
                fetch('/Bus/BusLive.ashx?all=1', { credentials: 'same-origin', cache: 'no-store' })
                    .then(function (r) { if (!r.ok) throw new Error(r.status); return r.json(); })
                    .then(function (d) {
                        var buses = d.buses || [], live = 0, pts = [];
                        buses.forEach(function (b) {
                            var m = markers[b.busId];
                            if (b.tripActive && b.lat != null) {
                                live++;
                                var ll = [b.lat, b.lng]; pts.push(ll);
                                var stale = b.secondsAgo > 90;
                                var icon = L.divIcon({ className: '', html: '<div class="bus-pin' + (stale ? ' off' : '') + '">🚌</div>', iconSize: [26, 26], iconAnchor: [13, 13] });
                                var tip = '<b>' + esc(b.regNo) + '</b> · Route ' + esc(b.route) + '<br>' + esc(b.driver) + '<br>' +
                                    (b.speed != null ? Math.round(b.speed) + ' km/h · ' : '') + b.secondsAgo + ' s ago';
                                if (m) { m.setLatLng(ll).setIcon(icon).setPopupContent(tip); }
                                else { markers[b.busId] = L.marker(ll, { icon: icon }).bindPopup(tip).addTo(map); }
                            } else if (m) { map.removeLayer(m); delete markers[b.busId]; }
                        });
                        document.getElementById('busCount').textContent = live + ' of ' + buses.length + ' buses on a trip';
                        if (!fitted && pts.length) { map.fitBounds(pts, { padding: [40, 40], maxZoom: 15 }); fitted = true; }
                    })
                    .catch(function () { document.getElementById('busCount').textContent = 'Could not load live data'; });
            }
            load(); setInterval(function () { if (!document.hidden) load(); }, 10000);
        })();
    </script>
</asp:Content>
