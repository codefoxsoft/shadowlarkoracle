import sys

text = """1. CHOWS FLY OP
A presence stirs in the high places, swift and hungry for truth, moving with the instinct of a creature that sees what others overlook.
2. CHOWS FLYP O
It circles the edges of awareness, testing the air, sensing the hidden currents that run beneath ordinary thought.
3. CHOWS OF PLY
Layers of meaning begin to peel back, thin as bark, revealing the grain beneath — the structure that holds the world together.
4. CHOWS POL FY
A force of instinct and judgment awakens, weighing what is seen against what is sensed, choosing the path that cuts through illusion.
5. CHOWS FOP LY
Masks fall away. Pretenses dissolve. Only the raw, unvarnished truth remains, sharp as winter breath.
6. CHOWS FLO PY
A downward drift begins — not a fall, but a descent into the deeper strata of meaning, where symbols grow roots.
7. CHOWS FL OPY
The descent becomes a glide, smooth and deliberate, as the presence slips between layers of perception.
8. COWS FLY HOP
Movement accelerates. The world shifts. Boundaries loosen. What once crawled now leaps.
9. COWS FOP HLY
Hollow things reveal themselves — empty forms, brittle shells, the false structures that crumble under scrutiny.
10. COWS HOLY FP
In their place rises something sacred, rough‑edged but real, a holiness born not of purity but of authenticity.
11. COWS PLY HOF
The presence begins shaping meaning like a craftsman working wood, bending the grain without breaking it.
12. COWS FLO HYP
A surge of energy ripples outward, a howl of intention that disturbs the stillness.
13. COWS FL HOPY
The ripple becomes a wave, carrying insight across the threshold between the seen and unseen.
14. COWS OF PHLY
Old memories lift like dust in sunlight — fragments of forgotten instincts returning to life.
15. COWS PH LOFY
The presence climbs, rising through layers of perception toward clarity.
16. COWS HOP FLY
A leap — sudden, decisive — carrying the seeker from confusion into revelation.
17. COWS HYP FLO
The revelation deepens, swirling like storm‑wind around a mountain peak.
18. COWS HYP FOL
The storm clarifies, stripping away what is unnecessary, leaving only the essential.
19. COWS HYP OFL
The essential becomes luminous, glowing with the weight of meaning.
20. COWS HYP FOLW
The glow becomes a path — wild, winding, instinctive — leading forward.
21. FLOWS CHOP Y
The path cuts through the noise, carving a channel for truth to flow.
22. FLOWS HYP CO
The flow gathers force, becoming a current strong enough to carry insight.
23. FLOWS CHY OP
The current sharpens, slicing through confusion like a blade through cloth.
24. FLOWS CO HYP
Meaning accelerates, pulled toward its destination.
25. FLOWS HOP CY
A final leap — the moment of understanding breaking open.
26. FLOWS Y CHOP
The truth arrives, clean and undeniable, carved from instinct and clarity."""

lines = text.strip().split("\n")

num_summary = "var sbPsychoNum = new StringBuilder();\n"
full_story = "var sbPsychoFull = new StringBuilder();\n"

for line in lines:
    line = line.strip()
    if not line:
        continue
    if line[0].isdigit():
        num_summary += f'sbPsychoNum.AppendLine("{line}");\n'
    else:
        num_summary += f'sbPsychoNum.AppendLine("{line}");\n'
        num_summary += f'sbPsychoNum.AppendLine();\n'
        full_story += f'sbPsychoFull.AppendLine("{line}");\n'

with open("C:/Users/psych/Documents/programming/ShadowLark/ShadowLarkMythos/temp_psycho.txt", "w") as f:
    f.write(num_summary + "\n\n" + full_story)
