// wwwroot/js/map.js

// --- Public API --------------------------------------------------------------
export async function initLeafletMap(containerId, lat, lng, zoom, options = {}) {
    await ensureLeafletLoaded();

    const el = document.getElementById(containerId);
    if (!el) return;

    const map = L.map(el).setView([lat, lng], zoom ?? 13);

    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        attribution: "&copy; OpenStreetMap contributors"
    }).addTo(map);

    if (options.marker !== false) {
        L.marker([lat, lng], { title: options.markerTitle ?? "" }).addTo(map);
    }
}

export async function initGoogleMap(containerId, lat, lng, zoom, apiKey, options = {}) {
    await ensureGoogleMapsLoaded(apiKey);

    const el = document.getElementById(containerId);
    if (!el) return;

    const center = { lat: Number(lat), lng: Number(lng) };

    const map = new google.maps.Map(el, {
        center,
        zoom: zoom ?? 13,
        mapId: options.mapId || undefined,
        styles: options.styles || undefined,

        // Controlls on embed
        zoomControl: true,
        streetViewControl: true,
        fullscreenControl: true,

        // This "mini-tile" for Satellite can be generated with DEFAULT style and BOTTOM_LEFT
        mapTypeControl: true,
        mapTypeControlOptions: {
            style: google.maps.MapTypeControlStyle.DEFAULT,
            position: google.maps.ControlPosition.LEFT_BOTTOM,
            mapTypeIds: ['roadmap', 'satellite']
        }
    });

    // Blue pin (AdvancedMarker), if available:
    try {
        if (google.maps.marker?.AdvancedMarkerElement) {
            const pin = new google.maps.marker.PinElement({
                background: '#1a73e8', // Google blue
                borderColor: '#ffffff',
                glyph: options.markerGlyph || '' // can use emoji/gliph
            });
            new google.maps.marker.AdvancedMarkerElement({
                map,
                position: center,
                title: options.markerTitle || '',
                content: pin.element
            });
        } else {
            new google.maps.Marker({ position: center, map, title: options.markerTitle || '' });
        }
    } catch {
        new google.maps.Marker({ position: center, map, title: options.markerTitle || '' });
    }

    if (options.showViewLarger !== false) {
        const q = options.placeQuery
            ? encodeURIComponent(options.placeQuery)
            : `${center.lat},${center.lng}`;
        const mapsUrl = `https://www.google.com/maps?q=${q}&z=${zoom ?? 13}`;

        const div = document.createElement('div');
        div.className = 'gm-view-larger';
        const a = document.createElement('a');
        a.href = mapsUrl;
        a.target = '_blank';
        a.rel = 'noopener';
        a.textContent = 'View larger map';
        div.appendChild(a);

        map.controls[google.maps.ControlPosition.TOP_LEFT].push(div);
    }
}

// --- Internals ---------------------------------------------------------------
let leafletPromise;
async function ensureLeafletLoaded() {
    if (window.L) return;

    if (!leafletPromise) {
        leafletPromise = (async () => {
            await loadCss("https://unpkg.com/leaflet/dist/leaflet.css");
            await loadScript("https://unpkg.com/leaflet/dist/leaflet.js");
        })();
    }
    return leafletPromise;
}

let gmapsPromise;
async function ensureGoogleMapsLoaded(apiKey) {
    if (window.google && window.google.maps) return;

    if (!gmapsPromise) {
        const url = new URL("https://maps.googleapis.com/maps/api/js");
        url.searchParams.set("key", apiKey);
        url.searchParams.set("v", "weekly"); // ili 'quarterly'
        // url.searchParams.set("libraries", "marker"); // po potrebi

        gmapsPromise = loadScript(url.toString());
    }
    return gmapsPromise;
}

function loadScript(src) {
    return new Promise((resolve, reject) => {
        const s = document.createElement("script");
        s.src = src;
        s.defer = true;
        s.async = true;
        s.onload = resolve;
        s.onerror = reject;
        document.head.appendChild(s);
    });
}

function loadCss(href) {
    return new Promise((resolve, reject) => {
        const l = document.createElement("link");
        l.rel = "stylesheet";
        l.href = href;
        l.onload = resolve;
        l.onerror = reject;
        document.head.appendChild(l);
    });
}
