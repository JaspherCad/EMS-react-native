import React from 'react';

type RouteContextHTMLProps = {
  routeCoordinates: Array<[number, number]>;
  userCoords: { latitude: number; longitude: number; };
  predictedHospitalCoords: { latitude: number; longitude: number; };
};

const RouteContextHTML = ({ routeCoordinates = [], userCoords, predictedHospitalCoords }: RouteContextHTMLProps) => {
  // convert to [lat, lon] and guard against undefined values
  const routeCoordsLatLon = routeCoordinates.map(coord => {
    const lon = coord?.[0] ?? 0;
    const lat = coord?.[1] ?? 0;
    return [lat, lon];
  });
  const routeCoordinatesString = JSON.stringify(routeCoordsLatLon);

  return `
  <!DOCTYPE html>
  <html>
    <head>
      <meta name="viewport" content="width=device-width, initial-scale=1.0">
      <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
      <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
      <style>
        html,body,#map { height:100%; margin:0; padding:0; }
        #map { width:100%; height:100%; }
      </style>
    </head>
    <body>
      <div id="map"></div>
      <script>
        try {
          const userLat = ${userCoords.latitude};
          const userLon = ${userCoords.longitude};
          const hospLat = ${predictedHospitalCoords.latitude};
          const hospLon = ${predictedHospitalCoords.longitude};
          const routeCoords = ${routeCoordinatesString};

          const map = L.map('map', { zoomControl: true }).setView([userLat, userLon], 13);

          L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '© OpenStreetMap contributors'
          }).addTo(map);

          const userMarker = L.marker([userLat, userLon]).addTo(map).bindPopup('Patient location');
          const hospMarker = L.marker([hospLat, hospLon]).addTo(map).bindPopup('Hospital');

          if (Array.isArray(routeCoords) && routeCoords.length > 0) {
            const poly = L.polyline(routeCoords, { color: '#ff0000', weight: 4, opacity: 0.9 }).addTo(map);
            const group = L.featureGroup([userMarker, hospMarker, poly]);
            map.fitBounds(group.getBounds().pad(0.1));
          } else {
            // if no route, at least show both markers
            const group = L.featureGroup([userMarker, hospMarker]);
            map.fitBounds(group.getBounds().pad(0.3));
          }

          // ensure map renders correctly inside WebView
          setTimeout(() => { map.invalidateSize(); }, 100);
        } catch (e) {
          console.error('Map render error:', e);
        }
      </script>
    </body>
  </html>
  `;
};

export default RouteContextHTML;