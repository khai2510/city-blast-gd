#!/usr/bin/env node
/* ws-feel preview ONLY (never a STEPS entry, never in a release build): wraps a DEV_PICKER=1 build with a small "FX" button
 * that toggles each fix flag (?fxNNNN=0) without query params (the artifact viewer may drop them). Choice is kept in
 * localStorage / window.name and applied by wrapping URLSearchParams before any game script runs.
 *   DEV_PICKER=1 node tools/build-main.js /tmp/x.html && node tools/ws-feel-preview.js /tmp/x.html out.html
 * Edit FLAGS below when a new fix lands on ws-feel. */
'use strict';
const fs = require('fs');
const [IN, OUT] = process.argv.slice(2);
const FLAGS = [
  ['fx1290', 'FIX-1290 giới hạn zoom xa: tối đa 1,12× góc mở màn (tắt = xa tới ~1,45×)'],
  ['fx1253', 'FIX-1253 L1 sau bài học: chạm 2 lần vào TNT = nổ, không đặt chồng'],
  ['fx1254', 'FIX-1254 quả cầu: chạm trượt → vòng đỏ tại chỗ chạm + chữ nháy; chữ dời lên dưới ô tên màn'],
  ['fx1255', 'FIX-1255 khoảnh khắc thắng giữ 3 s (trước 2 s)'],
  ['fx1256', 'FIX-1256 booster mở theo màn (không kẹt khoá khi thiếu dấu đã xem)'],
  ['fx1257', 'FIX-1257 TNT đã đặt to hơn trên camera xa (trần x8)'],
  ['fx1258', 'FIX-1258 ẩn ô booster khoá tới 1 màn trước khi mở'],
  ['fx1259', 'FIX-1259 tự thắng lúc đặt bom: hiện CLEARED! + nhạc rồi 0,6 s mới ra thẻ'],
  ['fx1261', 'FIX-1261 màn bóng: bước bắt dùng bóng bắt đầu ngay khi camera yên; chạm bị chặn có phản hồi từ lần 1'],
  ['fx1262', 'FIX-1262 chạm < 350 ms sau khi bật bóng không vung (không phí cú vung)'],
  ['fx1264', 'FIX-1264 Sky Strike: hết chặn chạm 0,5 s sau khi nổ; chạm vào mảnh nào cũng nhắm được'],
  ['fx1269', 'FIX-1269 nhãn "N swing" về 0 ở cú vung cuối'],
  ['fx1273', 'FIX-1273 chạm 2 lần chỉ giữ khi đúng toà có TNT'],
  ['fx1258z', 'FIX-1258z không hiện ô khoá trước màn mở booster'],
  ['fx1278', 'FIX-1278 nút thẻ thua: HOLD TO SEE THE SITE'],
  ['fx1279', 'FIX-1279 chạm gạch vụn: chữ "Tap the building"'],
  ['fx1280', 'FIX-1280 nút tua nhanh ghi ×3'],
  ['fx1282', 'FIX-1282 chạm lúc bóng đang vung: thành TNT khi bóng xong'],
  ['fx1284', 'FIX-1284 chạm lúc màn đang dựng (lần đầu): đặt TNT khi vào lượt'],
  ['fx1275', 'FIX-1275 chân toà vỡ mà toà còn đứng: bụi + vết cháy to hơn'],
  ['fx1276', 'FIX-1276 bấm BLAST lúc bóng đang bay: giữ lại, nổ khi bóng xong'],

  ['fx1252', 'FIX-1252 chạm lúc toà đổ: "Wait until it stops moving" 1 lần/lượt'],
  ['fx1251', 'FIX-1251 sau cú vung: tip ghi "1 swing"'],
  ['fx1250', 'FIX-1250 hết TNT mà chạm toà: hiện "Tap BLAST!"'],
  ['fx1249', 'FIX-1249 chữ gợi ý L1: Tap twice fast to BLAST'],
  ['fx1248', 'FIX-1248 xoay mở màn 0,6 s; chạm trúng toà lúc xoay vẫn đặt TNT'],
  ['fx1247', 'FIX-1247 chạm chip bóng = huỷ bóng đang ngắm'],
  ['fx1246', 'FIX-1246 chạm tâm ngắm lúc camera còn lướt = vung'],
  ['fx1245', 'FIX-1245 vung xong giữ mức zoom người chơi chọn'],
  ['fx1244', 'FIX-1244 hết màn thì không nổi chữ / tiếng COMBO đè thẻ kết quả'],
  ['fx1243', 'FIX-1243 đạt mục tiêu lúc lên kế hoạch = thắng ngay'],
  ['fx1242', 'FIX-1242 chạm lúc màn khó dựng lại: 1 TNT, không tự nổ'],
  ['fx1241', 'FIX-1241 par = số TNT của màn (dữ liệu kết quả)'],
  ['fx1240', 'FIX-1240 thua lặp lại: giữ một giọng gợi ý của màn, không chen câu chung'],
  ['fx1239', 'FIX-1239 hết TNT không tự nổ, chờ bấm BLAST'],
  ['fx1238', 'FIX-1238 dấu TNT trên toà to hơn (≥46 px, tối đa x4)'],
  ['fx1237', 'FIX-1237 khung mở màn theo các toà được tính (canh giữa cụm)'],
  ['fx1236', 'FIX-1236 chạm 2 lần lên TNT đã đặt = BLAST (không đặt thêm); cửa sổ 0,6 s'],
  ['fx1231', 'FIX-1231 bóng phá: hết chặn chạm khi bóng đã va (tắt = chờ bóng dừng hẳn)'],
  ['fx1230', 'FIX-1230 câu gợi ý thua không lặp quá 2 lần'],
  ['fx1229', 'FIX-1229 chơi lại về góc camera mở màn'],
  ['fx1228', 'FIX-1228 Home/Map phủ kín bề ngang trên SE (không viền mờ)'],
  ['fx1227', 'FIX-1227 không tự kết thúc màn (kẹt) khi đang vuốt / còn chỗ đặt'],
  ['fx1225', 'FIX-1225 chạm lúc màn dựng lại sau TRY AGAIN được giữ và đặt TNT'],
  ['fx1223', 'FIX-1223 Net bật có viền vàng + nút × như Wreck/Sky'],
  ['fx1222', 'FIX-1222 thông báo chia đều 2 dòng (không rớt 1 chữ)'],
  ['fx1221', 'FIX-1221 thanh kết quả 0–4% không thành cục tròn'],
  ['fx1220', 'FIX-1220 ô TNT nảy 1 lần khi đặt bom (tắt = 2 lần)'],
  ['fx1207', 'FIX-1207 góc nhìn 20,6° (tắt = 14,9°)'],
  ['fx1206', 'FIX-1206 mọi màn quay cùng chiều (+45°)'],
  ['fx1205', 'FIX-1205 canh khung sau nổ: lướt 1 nhịp (không khựng)'],
  ['fx1204jit', 'FIX-1204 sửa rung (J1+J2, tắt luôn 1205)'],
  ['fx1204cam', 'FIX-1204 camera chung 3/4'],
  ['fx1203a', 'FIX-1203a chạm lúc mở màn không giật'],
];
let h = fs.readFileSync(IN, 'utf8');
const pre = `<script>/* ws-feel preview flags */(function(){var K='wsfeelFx',s='';try{s=localStorage.getItem(K)||''}catch(e){}
if(!s&&/^wsfeel:/.test(window.name||''))s=window.name.slice(7);window.__wsfeelFx=s;if(!s)return;
var U=window.URLSearchParams;function W(i){var o=new U(i);if(typeof i==='string'&&i===location.search){new U(s).forEach(function(v,k){if(!o.has(k))o.set(k,v)})}return o}
W.prototype=U.prototype;window.URLSearchParams=W;})();</script>`;
const ui = `<div id="wsfx" style="position:fixed;left:6px;top:170px;z-index:2147483647;font:12px/1.3 system-ui,sans-serif">
<button id="wsfxB" style="padding:4px 8px;border-radius:10px;border:0;background:#222c;color:#fff">FX</button>
<div id="wsfxP" style="display:none;background:#111e;color:#fff;padding:8px;border-radius:8px;margin-bottom:4px;max-width:260px"></div></div>
<script>(function(){var F=${JSON.stringify(FLAGS)},P=document.getElementById('wsfxP'),B=document.getElementById('wsfxB'),
cur=new URLSearchParams((window.__wsfeelFx||'')),off=0,CAMS=[['B','B (mặc định): gần hơn, góc chính vẫn đủ toà'],['A','A: gần hơn đủ 20% (có màn cắt toà ở mép)'],['old','Xa như cũ']],camCur=cur.get('camguard')==='off'?'A':cur.get('camnear')==='0'?'old':'B';
P.innerHTML='<b>Bật/tắt bản sửa (ws-feel)</b><br>'+F.map(function(f){var on=cur.get(f[0])!=='0';if(!on)off++;
return '<label style="display:block;margin:4px 0"><input type="checkbox" data-k="'+f[0]+'"'+(on?' checked':'')+'> '+f[1]+'</label>'}).join('')+
'<div style="margin:8px 0 4px"><b>Camera gần (Khai 08/12)</b>'+CAMS.map(function(c){return '<label style="display:block;margin:4px 0"><input type="radio" name="camnear" value="'+c[0]+'"'+(camCur===c[0]?' checked':'')+'> '+c[1]+'</label>'}).join('')+'</div>'+
'<button id="wsfxA" style="margin-top:4px">Áp dụng (tải lại)</button>';
if(off)B.textContent='FX ('+off+' tắt)';if(camCur!=='B')B.textContent+=' cam '+camCur;B.onclick=function(){P.style.display=P.style.display==='none'?'block':'none'};
document.getElementById('wsfxA').onclick=function(){var o=[];P.querySelectorAll('input[type=checkbox]').forEach(function(i){if(!i.checked)o.push(i.dataset.k+'=0')});var cn=P.querySelector('input[name=camnear]:checked');if(cn&&cn.value==='A'){o.push('camnear=0.8');o.push('camguard=off');}if(cn&&cn.value==='old')o.push('camnear=0');
var s=o.join('&');try{localStorage.setItem('wsfeelFx',s)}catch(e){}window.name='wsfeel:'+s;location.reload()};})();</script>`;
if (!/<head[^>]*>/i.test(h)) throw new Error('no <head>');
h = h.replace(/<title>[^<]*<\/title>/i, '<title>City Blast · Feel WS</title>');
h = h.replace(/<head[^>]*>/i, m => m + pre);
h = h.replace(/<\/body>(?![\s\S]*<\/body>)/i, ui + '</body>');
fs.writeFileSync(OUT, h);
console.log('ws-feel preview ->', OUT, (h.length / 1e6).toFixed(2) + ' MB');
