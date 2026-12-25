# General
* Wrap up project with focus on the math - patterns -> fractions -> clustering -> lcm families/keyboards -> placements -> melodies and scales.
  * Add empirical commentary to eah page noting where the math is in agreement/disagreement with empirical results.    

* Note that there is a high severity vulnerability in serialize-javascript <=7.0.4 which is a false alarm because the only input which could be rce is on build side. Just wait for docusaurus to patch it out. Do not npm audit fix --force, which would attempt a breaking major upgrade.

* chord-melody could perhaps be used with a programmable LED keyboard to show which scales are available from pressed keys. 
As a POC we could have a virtual programmable LED keyboard which shows a piano roll on the screen, reads midi input and lights up keys, so the player can watch the screen while playing if there is no physical LED keyboard.

* check Cm -> Ebm -> Bb progression mechanics.

* Redo narrative in preference and principles chapters:
 * Start from the harshness problem of lcm 15/20 in naive listening to lcms. Formulate percepts and features and how to pinpoint what features we are perceiving
 * go into primes as colors and virtual roots as pull
 * explore mechanisms for deciding placement - bass, perfect fifth, cheap lcm.
 * this then leads into progression principles - on one hand frequency invariance, on the other there might also be invariance of placement root and primes
 * finish up with the complex composite placements
 * lastly onto implementations with chord melody and tiling of songs for finding placement patterns

* Rhythmpatternplayer, allow negative numbers in chord script props
* is defaultInstrument="piano" for InstrumentToggle really the best way? Why not e.g. InstrumentToggle="piano"? How do other props do it (there is value in being coherent)?
* Sequence player, allow defaultInstrument

* dig into composite scales:
* what exactly is ambiguity? moste key sets have several full matches. 
There seems to be something special about the subset placements joining two larger placements, but also resolution under preference - i.e. we remove collapsing keys which would provide tonic and fifth.
Perhaps it is about key sets resolving iff they have a prime-5-free parse that contains the 1/1 fraction (no virtual placement roots).
* preference might answer ambiguity - perhaps having a 5 in the wpl causes the minor feel, and having a virtual fundamental causes a pull. Perfect fifth > bass > expectation establishes fundamental (compare 15/24 collapse, bebop/blues, major/minor triads).
* There might lie an answer in bebop and blues as to why it seems harder to go from min@0 to maj@0 rather than the reverse, since the distinguishing key between the constituent lcm 24s and lcm 18 is the minor/major third.

* section on pragmatic music i.e. 
 * chord melody - what keys imply what perceptions based on current chord?
 * Tiling and recreation - can we find the patterns of a song and then randomly draw from that pattern to produce a similar feel?
 * Preference and improv - e.g. running chord-melody for 0 4 7 there are multiple options for parsing key 3 but it seems to be the bebop@5 (24@5,10) which dominates with its blues subset?
 * Theory should indicate how min@0 is quite similar to 4@8 - i.e. doing 4@8 -> min@8 pre-cadence to 4@3 is same feel as min@0 -> min@8 -> 4@3

* What does escalation mean in the progression command? I.e.
dotnet run -- table progression --origin-keys 0 3 7 --target-shape 0 4 7 --min-subset-notes 6 --collapse-isomorphic --pool-maximal --drop-collapsed target
gives  "9    │ ↑15@6" - escalation normally is just a way to show that a placement progression does not exist but a composite placement progression does exist.
* Why doesn't min@0 -> 4@0 progress through hm@4? Apparently table progression does not search for "a scale that contains both chords." It searches for a progression: a placement holding the origin chord, bridged to a placement holding the target chord. If the constituents of a composite scale do not individually carry target and origin chord there can be no bridge.
* the converse progression 4@0 -> min@0 seems much easier/natural, as if there is an assymetry of progression. Why is this? Something to do with preference perhaps?
* progression min@0 -> 4@0 shows hm@5 despite it lacking key 3 since it is 24@8 · 18@10 · 15@7 and 24@8 has key 3.

## Related Research - Consonance (related-research/consonance.mdx)
TODO: Triad experiment from ""Timbral effects on consonance disentangle psychoacoustic mechanisms and suggest perceptual origins for musical scales"" with a slider for overtone stretch and a two-dimensional surface where the user can move a mouse to adjust intervals (as in their study 5). This way a user can listen to triad chord consonance.

## CLI Reference (cli/reference.mdx)
Mostly slop docs, needs a human touch to be truly understandable

# Claude
Claude MD probably needs an update