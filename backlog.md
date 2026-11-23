# General
* chord-melody could perhaps be used with a programmable LED keyboard to show which scales are available from pressed keys. 
As a POC we could have a virtual programmable LED keyboard which shows a piano roll on the screen, reads midi input and lights up keys, so the player can watch the screen while playing if there is no physical LED keyboard.

* Note that there is a high severity vulnerability in serialize-javascript <=7.0.4 which is a false alarm because the only input which could be rce is on build side. Just wait for docusaurus to patch it out. Do not npm audit fix --force, which would attempt a breaking major upgrade.

* section on pragmatic music i.e. 
 * chord melody - what keys imply what perceptions based on current chord?
 * Tiling and recreation - can we find the patterns of a song and then randomly draw from that pattern to produce a similar feel?
 * Preference and improv - e.g. running chord-melody for 0 4 7 there are multiple options for parsing key 3 but it seems to be the bebop@5 (24@5,10) which dominates with its blues subset?
 * Theory should indicate how min@0 is quite similar to 4@8 - i.e. doing 4@8 -> min@8 pre-cadence to 4@3 is same feel as min@0 -> min@8 -> 4@3

* progression should have a "--name-composites" option
* What does escalation mean in the progression command? I.e.
dotnet run -- table progression --origin-keys 0 3 7 --target-shape 0 4 7 --min-subset-notes 6 --collapse-isomorphic --pool-maximal --drop-collapsed target
gives  "9    │ ↑15@6" - escalation normally is just a way to show that a placement progression does not exist but a composite placement progression does exist.

## Related Research - Consonance (related-research/consonance.mdx)
TODO: Triad experiment from ""Timbral effects on consonance disentangle psychoacoustic mechanisms and suggest perceptual origins for musical scales"" with a slider for overtone stretch and a two-dimensional surface where the user can move a mouse to adjust intervals (as in their study 5). This way a user can listen to triad chord consonance.

## CLI Reference (cli/reference.mdx)
Mostly slop docs, needs a human touch to be truly understandable

# Claude
Claude MD probably needs an update