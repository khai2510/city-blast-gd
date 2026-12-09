# City Blast! art theme (08/12, from the art Khai has approved)

Source: the 07/12 "keep" set (panel, pills, bars, btn-green / cream / round, tab bar, tag-hard,
node-open / cur / lock, ic-lock, tab-home, tab-map) and the v4 art Khai picked on 07/12 (ic-sky, gear, back,
hand, close, net, tab-on, btn-blast, brick / steel / concrete / keep cards). Sheet: `docs/art-theme-1208.png`.

**Rule 0.** Approved art is never redrawn. A state of an approved asset (pressed, off, Hard, Boss) is made
from it in code (`fix_r2.py`, `fix_r4.py`), not drawn again.

## What the approved art has in common
1. **No outer navy outline (Khai 09/12: "T ko thích viền navy").** The silhouette ends on its own material edge.
   Buttons keep a gold, tan or light rim (btn-green, btn-blast, tab-on). Navy is a colour for panel rims and plates, not a sticker line.
   New Gemini prompts must say "no outline" instead of "navy outline". prep_v5.py strips the navy ring from the v5 set.
2. **2–3 colours per asset**, all from one palette: navy #1E2A6E / #1F3A8A, cream #F6E9CC,
   grass green #3FAE49, orange #F2802E, gold #F6C33A, red #E5452E. Grey and steel are used only for metal or locked.
3. **Satin or matte paint with one soft broad highlight.** No chrome, no mirror shine, no pearl,
   candy, jelly or plastic look.
4. **Chunky, simple, rounded shapes**, front or 3/4 view, readable at 40 px.
5. **Real materials, simplified**: brick, steel, concrete, rope and wood. The look is a miniature model, not a toy.

## Off theme (queued as Gemini v5 rows in TASKS, 08/12)
| Asset | Why it is off theme |
|---|---|
| btn-blue | no rim |
| ribbon | glossy |
| tog-on / tog-off | white chrome frame, glossy pearl knob |
| ic-coin / ic-star | candy gold |
| ic-tnt | candy plastic |
| bubble | glossy white |
| ic-ball | chrome mirror ball |
| tab-upg | plastic arrow |

These were also flagged earlier and are still waiting: node-boss (photoreal tower; crown question for Khai)
and hm-avatar (H09).
