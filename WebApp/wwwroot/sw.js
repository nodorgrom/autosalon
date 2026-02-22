self.addEventListener('install', (e) => {
  console.log('[Service Worker] Install');
});

self.addEventListener('fetch', (e) => {
  // Просто пропускаем запросы, этого достаточно для валидации PWA
  e.respondWith(fetch(e.request));
});

