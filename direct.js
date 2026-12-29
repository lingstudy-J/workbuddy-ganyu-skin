(async data=>{
  try {
    const url='https://appearance-cache.workbuddy.invalid/skin/theme-tpbfrv/1796733431000';
    const cache=await caches.open('workbuddy-appearance-zips-v1');
    const safe=await caches.open('cloudnap-original-v1');
    const hash=async b=>Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',b)),v=>v.toString(16).padStart(2,'0')).join('');
    const stock='ba8220c6bf22fec4144fc068f9761e5a9c27f208e63dc83789f82af1a04c01d3';
    const old=await cache.match(url);
    if(!old)return '未找到当前版本同心圆，请先在外观中应用同心圆。';
    const id=await hash(await old.clone().arrayBuffer());
    if(id===stock && data)await safe.put(url,old.clone());
    if(id!==stock && old.headers.get('X-CloudNap')!==id)return '检测到未知主题包，已停止覆盖。';
    const original=await safe.match(url);
    if(id!==stock||data){
      if(!original||await hash(await original.clone().arrayBuffer())!==stock)return '原版备份校验失败';
    }
    const bytes=data?Uint8Array.from(atob(data),c=>c.charCodeAt(0)):null;
    const expected=data?await hash(bytes):stock;
    if(id!==expected){
      const next=data?new Response(bytes,{headers:{'Content-Type':'application/zip','X-CloudNap':expected}}):original;
      await cache.put(url,next);
      try{
        if(await hash(await (await cache.match(url)).arrayBuffer())!==expected)throw Error('回读校验失败');
      }catch(e){await cache.put(url,old);throw e}
    }
    const key='workbuddy.appearance.lastApplied.css';
    if(JSON.parse(localStorage.getItem(key)||'null')?.resourceKey==='theme-tpbfrv')localStorage.removeItem(key);
    return 'ok';
  }catch(e){return String(e)}
})
