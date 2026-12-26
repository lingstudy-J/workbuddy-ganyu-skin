(function (css, art, prefs) {
 'use strict';
 const key = '__cloudNapV1';
 const prior = window[key];
 if (prior) prior.stop();



 const root = document.documentElement;
 // 官方皮肤经 document.adoptedStyleSheets 注入且排在文档样式之后，会盖住普通 <style>；实时样式同样走 adoptedStyleSheets 并保持在最末位。
 const canAdopt = typeof CSSStyleSheet === 'function' && Array.isArray(document.adoptedStyleSheets);
 function makeSheet(){
   if(canAdopt)try{
     const s = new CSSStyleSheet(), box = {sheet:s, text:'', set(t){ if(box.text!==t){ box.text=t; s.replaceSync(t); } }, remove(){ document.adoptedStyleSheets = document.adoptedStyleSheets.filter(x => x !== s); }};
     return box;
   }catch(e){}
   const el = document.createElement('style'); document.head.appendChild(el);
   const box = {sheet:null, text:'', set(t){ if(box.text!==t){ box.text=t; el.textContent=t; } }, remove(){ el.remove(); }};
   return box;
 }
 const styles = makeSheet(), vars = makeSheet(), asset = makeSheet();
 function sync(){
   if(!canAdopt)return;
   const cur = document.adoptedStyleSheets, ours = [asset.sheet, styles.sheet, vars.sheet];
   const rest = cur.filter(s => ours.indexOf(s) < 0), want = rest.concat(ours);
   if(cur.length !== want.length || want.some((s, i) => cur[i] !== s)) document.adoptedStyleSheets = want;
 }
 const media = matchMedia('(prefers-color-scheme:dark)');
 const host = document.createElement('div');
 host.id='cloudnap-switch';
 host.style.cssText='display:inline-flex;flex:none;align-items:center;-webkit-app-region:no-drag;margin:0 4px';
 const dom = host.attachShadow({mode:'open'});
 dom.innerHTML=`<style>
 :host{all:initial;-webkit-app-region:no-drag;font:13px "Microsoft YaHei UI",sans-serif;--ink:#453c5a;--muted:#706780;--pane:#fffdfb;--tint:#f0edf7;--edge:#e5deeb;--accent:#5966ad;--accentText:#fff}
 :host([night]){--pane:#28263a;--ink:#fcf5ff;--muted:#c6bdd9;--edge:#49455e;--accent:#b8bcfc;--accentText:#24203c;--tint:#36334b;color-scheme:dark}
 *{box-sizing:border-box;-webkit-app-region:no-drag}button,input{font:inherit;cursor:pointer;accent-color:var(--accent)}
 button{border:1px solid transparent;color:var(--ink);background:transparent;border-radius:10px;padding:6px 10px;white-space:nowrap;display:flex;gap:6px;align-items:center;justify-content:center}
 button:hover{background:var(--tint)}button:focus-visible,input:focus-visible{outline:2px solid var(--accent);outline-offset:1px}
 #toggle{background:var(--pane);border-color:var(--edge);font-size:12px;font-weight:600;height:29px;border-radius:16px;padding:0 10px;box-shadow:0 2px 6px #33204d0d}
 #toggle:hover{border-color:var(--accent)}svg{width:17px;height:17px}
 #panel{position:fixed;inset:auto;margin:0;padding:15px;color:var(--ink);background:var(--pane);width:min(318px,96vw);border:1px solid var(--edge);border-radius:21px;box-shadow:0 15px 50px #1b123032;max-height:85vh;overflow:auto;font:13px "Microsoft YaHei UI",sans-serif}
 header{display:flex;align-items:center;gap:10px;margin-bottom:13px}
 #avatar{width:46px;height:46px;background-size:340% auto;background-position:50% 90%;border-radius:15px;box-shadow:inset 0 0 0 1px #35295618}
 header div{flex:1}h1{font-size:15px;line-height:24px;font-weight:650;margin:0}small{color:var(--muted);font-size:11px}
 #close{font-size:18px;padding:2px 8px}
 nav{display:flex;background:var(--tint);padding:3px;border-radius:12px}nav button{flex:1;padding:6px 3px;font-size:12px}
 nav [aria-pressed=true]{background:var(--pane);box-shadow:0 2px 4px #34275215;color:var(--accent);font-weight:bold}
 .controls{padding:6px 4px 2px}label{display:grid;grid-template-columns:72px minmax(60px,1fr) 40px;align-items:center;min-height:37px;gap:6px}
 input[type=range]{width:100%;margin:0;height:4px}output{text-align:right;color:var(--muted);font-size:12px;font-variant-numeric:tabular-nums}
 .check{grid-template-columns:1fr auto}input[type=checkbox]{width:17px;height:17px}
 footer{display:flex;gap:6px;border-top:1px solid var(--edge);padding-top:12px}
 #picture{background:var(--accent);color:var(--accentText);flex:1}#picture:hover{filter:brightness(1.08)}
 #tips{padding:16px 8px;line-height:1.8;color:var(--muted)}[hidden]{display:none!important}
 @media(max-width:850px){#toggle span{display:none}#toggle{padding:0 6px}}
 </style><button id="toggle" title="甘雨 · 绵云外观" aria-label="绵云外观" aria-haspopup="dialog" popovertarget="panel">
 <svg viewBox="0 0 22 22" fill="#f7cfdd" stroke="#996784" stroke-width="1.1"><path d="M11 6C6-1 1 6 6 9C-2 9 2 18 8 15C6 23 17 22 14 15C21 19 24 9 16 9C21 4 13 0 11 6Z"/><circle cx="11" cy="11" r="2.7" fill="#ffe6a0"/></svg><span>绵云</span></button>
 <section popover id="panel" role="dialog" aria-label="绵云外观">
 <header><i id="avatar"></i><div><h1>甘雨 · 绵云</h1><small>CloudNap &nbsp; / &nbsp; WorkBuddy</small></div><button id="close" aria-label="关闭">×</button></header>
 <nav><button data-mode="0">原生</button><button data-mode="1">午后</button><button data-mode="2">星夜</button><button data-mode="3">随系统</button></nav>
 <div id="tips" hidden>已暂停皮肤，选择「午后」或「星夜」重新开启。</div>
 <div id="options"><div class="controls">
 <label>壁纸浓度<input id="opacity" type="range" min="0" max="100"><output></output></label>
 <label>对话浓度<input id="chat" type="range" min="0" max="100"><output></output></label>
 <label>背景模糊<input id="blur" type="range" min="0" max="18"><output></output></label>
 <label>左右位置<input id="x" type="range" min="0" max="100"><output></output></label>
 <label>上下位置<input id="y" type="range" min="0" max="100"><output></output></label>
 <label class="check">飘动花瓣<input id="petals" type="checkbox"></label>
 </div><footer><button id="picture">选择壁纸</button><button id="default">原图</button><button id="reset">重置</button></footer></div>
 </section>`;
 const $ = id => dom.getElementById(id), panel=$('panel');
 let action='',lastSeen=Date.now(),observer,expiry,stopped=false;
 function paint(){
   const dark=prefs.mode===2||(prefs.mode===3&&media.matches);
   host.toggleAttribute('night',dark || (prefs.mode===0&&root.classList.contains('dark')));
   const off=prefs.mode===0;
   $('options').hidden=off;$('tips').hidden=!off;
   for(const el of dom.querySelectorAll('[data-mode]'))el.setAttribute('aria-pressed',+el.dataset.mode===prefs.mode);
   for(const el of dom.querySelectorAll('input[type=range]')){
      el.value=prefs[el.id];el.nextElementSibling.value=el.value+(el.id==='blur'?' px':'%');
   }
   $('petals').checked=prefs.petals;
   const next=off?'':css.replace('@NIGHT_OPEN@',dark?'':'@media not all {').replace('@NIGHT_CLOSE@',dark?'':'}');
   styles.set(next);
   vars.set(off?'':':root{--cn-opacity:'+prefs.opacity+'%;--cn-chat:'+prefs.chat+'%;--cn-blur:'+prefs.blur+'px;--cn-x:'+prefs.x+'%;--cn-offset:'+(prefs.y*.50-8)+'%;--cn-petals:'+(prefs.petals?'""':'none')+'}');
   asset.set(off||!current?'':':root{--cn-art:url("'+current+'")}');
   sync();
 }
 function position(){
   const r=host.getBoundingClientRect();
   panel.style.right=Math.max(8,Math.min(innerWidth-panel.offsetWidth-8,innerWidth-r.right))+'px';
   panel.style.top=Math.max(6,Math.min(innerHeight-panel.offsetHeight-8,r.bottom+8))+'px';
 }
 panel.addEventListener('toggle',position);
 $('close').onclick=()=>panel.hidePopover();
 for(const b of dom.querySelectorAll('[data-mode]'))b.onclick=()=>{prefs.mode=+b.dataset.mode;paint();position()};
 for(const el of dom.querySelectorAll('input'))el.oninput=()=>{prefs[el.id]=el.type==='checkbox'?el.checked:+el.value;paint()};
 $('picture').onclick=e=>{if(e.isTrusted)action='pick'};
 $('default').onclick=()=>action='default';
 $('reset').onclick=()=>{Object.assign(prefs,{mode:1,opacity:100,chat:35,blur:0,x:50,y:50,petals:true});paint();action='default'};
 function attach(){
   const bar=document.querySelector('.titlebar-row:not(.titlebar-row--preview-fullscreen) .titlebar-row__actions')||document.querySelector('.workbuddy-topbar-actions');
   if(bar&&host.parentElement!==bar)bar.prepend(host);
   if(!bar&&!host.isConnected){document.body.append(host);host.style.position='fixed';host.style.top='40px';host.style.right='16px';host.style.zIndex=500}
   if(bar&&host.style.position){host.style.removeProperty('position');host.style.removeProperty('right');host.style.removeProperty('top');host.style.removeProperty('z-index')}
 }
 function stop(){
   if(stopped)return; stopped=true;
   clearInterval(expiry);observer?.disconnect();media.removeEventListener('change',paint);window.removeEventListener('resize',position);
   host.remove();styles.remove();vars.remove();asset.remove();if(current)URL.revokeObjectURL(current);if(window[key]?.stop===stop)delete window[key];
 }
 let current;
 function picture(data){
   const cut=data.indexOf(','),type=data.slice(5,data.indexOf(';'));
   const bin=data.slice(cut+1);
   const bytes=Uint8Array.fromBase64?Uint8Array.fromBase64(bin):Uint8Array.from(atob(bin),c=>c.charCodeAt(0));
   const url=URL.createObjectURL(new Blob([bytes],{type}));
   if(current)URL.revokeObjectURL(current);
   current=url;
   const watch=new Image();watch.onerror=()=>{if(!stopped)dom.querySelector('small').textContent='壁纸加载失败，请更换图片'};watch.src=url;asset.set(':root{--cn-art:url("'+url+'")}');sync();$('avatar').style.backgroundImage='url("'+url+'")'}
 try{
   picture(art);paint();attach();
   observer=new MutationObserver(()=>{if(stopped)return;if(!host.isConnected||host.parentElement===document.body)attach();sync()});
   observer.observe(document.body,{subtree:true,childList:true});
   media.addEventListener('change',paint);window.addEventListener('resize',position);
   expiry=setInterval(()=>{if(Date.now()-lastSeen>30000&&!document.hidden)stop()},5000);
   window[key]={stop,picture(url){picture(url);return true},
     poll(){lastSeen=Date.now();sync();const a=action;if(a==='pick')lastSeen+=300000;action='';return JSON.stringify({prefs,action:a})},
     open(){if(!panel.matches(':popover-open'))panel.showPopover();position()}};
   return host.isConnected?'ready':'failed';
 }catch(e){stop();throw e}
})



