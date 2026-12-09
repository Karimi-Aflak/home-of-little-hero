const CACHE="little-hero-v1-9-studio";const FILES=["./assets/studio-logo.png","./assets/logo-en.png","./assets/splash-en.png","./assets/app-icon-192.png","./assets/app-icon-512.png","./manifest-en.webmanifest","./assets/quilt-crumpled.png","./assets/bedroom-base.png","./assets/bed-quilt.png","./assets/cat-clean.png","./assets/girl-sleep.png","./assets/boy-sleep.png","./", "./index.html", "./style.css?v=1.9.10", "./app.js?v=1.9.10", "./engine.js?v=1.9.10", "./i18n.js?v=1.9.10", "./manifest.webmanifest", "./assets/bathroom.webp", "./assets/bedroom.webp", "./assets/block.png", "./assets/book.png", "./assets/boy-portrait.webp", "./assets/boy.png", "./assets/brush.png", "./assets/cat.png", "./assets/cloth.png", "./assets/girl-portrait.webp", "./assets/girl.png", "./assets/home.png", "./assets/house.webp", "./assets/ice.png", "./assets/icon-512.png", "./assets/icon.png", "./assets/kitchen.webp", "./assets/living.webp", "./assets/logo.png", "./assets/messy-blanket.png", "./assets/moon.png", "./assets/outing.png", "./assets/parent.png", "./assets/pencil.png", "./assets/plate.png", "./assets/reward-book.png", "./assets/rewards.png", "./assets/star.png", "./assets/study.webp", "./assets/tasks.png", "./assets/toy-ball.png", "./assets/toy-bear.png", "./assets/toy-car.png", "./assets/background_playlist.mp3"];
self.addEventListener('install',e=>e.waitUntil(caches.open(CACHE).then(c=>c.addAll(FILES)).then(()=>self.skipWaiting())));
self.addEventListener('activate',e=>e.waitUntil(caches.keys().then(ks=>Promise.all(ks.filter(k=>k.startsWith('little-hero-')&&k!==CACHE).map(k=>caches.delete(k)))).then(()=>self.clients.claim())));
async function serve(request){
  const cache=await caches.open(CACHE);
  const saved=await cache.match(request);
  if(!saved)return fetch(request);
  const range=request.headers.get('range');
  if(!range||!new URL(request.url).pathname.endsWith('/background_playlist.mp3'))return saved;
  const bytes=await saved.arrayBuffer(),size=bytes.byteLength;
  const match=/^bytes=(\d*)-(\d*)$/.exec(range);
  const bad=()=>new Response(null,{status:416,headers:{'Content-Range':`bytes */${size}`}});
  if(!match||(!match[1]&&!match[2]))return bad();
  let start=match[1]?Number(match[1]):Math.max(0,size-Number(match[2]));
  let end=match[1]&&match[2]?Math.min(size-1,Number(match[2])):size-1;
  if(!Number.isSafeInteger(start)||!Number.isSafeInteger(end)||start<0||start>=size||end<start)return bad();
  return new Response(bytes.slice(start,end+1),{status:206,headers:{'Content-Type':'audio/mpeg','Accept-Ranges':'bytes','Content-Range':`bytes ${start}-${end}/${size}`,'Content-Length':String(end-start+1)}});
}
self.addEventListener('fetch',e=>{if(e.request.method!=="GET"||new URL(e.request.url).origin!==location.origin)return;e.respondWith(serve(e.request));});
