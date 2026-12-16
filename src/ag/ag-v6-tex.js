  // ---- src/ag/ag-v6-tex.js (AG-4, D-blast-AGART3): wires the 4 Playful v6 textures (T-LOT, T-GRASS, T-BRICK, T-SKY)
  // into the 3D level scene. Visual-only: never touches bodies, physics, level data, camera or tap targets.
  // Off flag: ?agtex=0 (also auto-off when ?fx1203e=0 unless ?agtex=1).
  (function(){
    var AG = window.__blast.agTex = { on:!!window.AG_TEX_ON, keys:["lot", "grass", "brick", "sky"], applied:[], err:null };
    if(!AG.on || !window.AG_TEX_DATA) return;
    try{
      // 1. T-LOT: square 1:1 UV tiling (9.5 x 9.5 m) & sunlit-calibrated cream exposure (prevents white blowout under 1.35x sun+hemi)
      if(typeof lot !== "undefined" && lot && lot.material && lot.material.onBeforeCompile){
        var lm = lot.material, lPrev = lm.onBeforeCompile, lPk = lm.customProgramCacheKey;
        lm.onBeforeCompile = function(sh, r){
          if(lPrev) lPrev.call(this, sh, r);
          sh.fragmentShader = sh.fragmentShader
            .replace("vLaW/vec2(7.0, 10.5)", "vLaW/vec2(9.5, 9.5)")
            .replace("texelColor*vec4(0.8, 0.8, 0.8, 1.0)", "texelColor*vec4(0.68, 0.67, 0.63, 1.0)");
        };
        lm.customProgramCacheKey = function(){ return (lPk ? lPk.call(this) : "") + "-aglot"; };
        lm.needsUpdate = true;
        AG.applied.push("lot-uv");
      }
      // 2. T-GRASS: square 1:1 UV tiling & sunlit-calibrated v6 green multiplier (keeps tufts & tiny flowers crisp, no neon clip)
      if(typeof grass !== "undefined" && grass && grass.material && grass.material.onBeforeCompile){
        var gm = grass.material, gPrev = gm.onBeforeCompile, gPk = gm.customProgramCacheKey;
        gm.onBeforeCompile = function(sh, r){
          if(gPrev) gPrev.call(this, sh, r);
          sh.fragmentShader = sh.fragmentShader
            .replace("vec3(0.70, 0.75, 0.62)", "vec3(0.66, 0.72, 0.64)")
            .replace("vGw/vec2(4.60, 6.90)", "vGw/vec2(9.00, 9.00)")
            .replace("vGw/vec2(6.30, 9.45)", "vGw/vec2(12.33, 12.33)");
        };
        gm.customProgramCacheKey = function(){ return (gPk ? gPk.call(this) : "") + "-aggrass"; };
        gm.needsUpdate = true;
        AG.applied.push("grass-uv");
      }
      // 3. Verify loaded texture keys (brick/lot/grass swapped in fdTex hook; sky in #agTexCss)
      if(typeof FD_TEX !== "undefined"){
        if(FD_TEX.la_sand) AG.applied.push("lot");
        if(FD_TEX.grass) AG.applied.push("grass");
        if(FD_TEX.gem_brick) AG.applied.push("brick");
      }
      if(document.documentElement.classList.contains("agtex")) AG.applied.push("sky");
    }catch(e){ AG.err = String(e && e.message || e); }
  })();
  // ---- end src/ag/ag-v6-tex.js
