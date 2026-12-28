# Changelog

## _Unreleased_
- Fix hornet's cocoon missing after loading a save at a bench in the same room

## 0.8.0
- Fix hornet moving out of bounds when entering water
- Fix hornet transitioning back into the previous room after falling into a down transition
- Add option to toggle the mod in mod options
- Add mod option to play with the Cursed or Cloakless crest
- Fix the tools menu breaking after selecting Grimmchild charm
- Fix hornet taking no damage on Silksong 1.0
- 1.5.78: Fix the knight dying instantly from hazards with QoL installed

## 0.7.1
- Support using silksong 1.0.33339+ (Sea of Sorrow)
  - fixes hornet being invisible as well as other inconsistencies
  - New collectables aren't yet incorporated into the progression rules
- Improve error logging

## 0.7.0
- Add mod options for unlocking all tools or crests
- Add mod options to disable shrinking to the knight's height
- Add mod option for "Lore accurate" mode, currently double damage but might be expanded to dialogue changes etc. in the future
- Show rewards for hornet in shops when she is active
- Fix camera moving weirdly on hazard respawns
- Fix softlock when buying your first tool in a shop
- Fix only one lifeblood mask from several lifeblood enemies killed at once
- Fix sting shards and other silk skills blocking crystal lasers
- Fix freeze when entering a pantheon as the knight
- Fix the knight getting stuck after a Hall of Gods fight when hornet was not used since loading
- Fix benches not being sittable aber toggling to hornet in the wrong moment
- Fix compatibility with MapWarp "Unlock Entire Map"
- 1.5.78: Fix doors, benches, shops and NPCs not reacting to hornet
- 1.5.78: Fix the inventory map zooming/panning being broken
- 1.5.78: Fix broken scene transitions when WeaverCore is installed
- 1.5.78: Fix the pause menu opening over hornet's inventory when DebugMod enables the cursor
- 1.5.78: Fix inventory looking faded
- 1.5.78: Fix softlock when dying to dream platforms

## v0.6.0
- Apply HUD Scale setting to hornet
- Pick look up animation based on NPC height
- Fix projectiles like baldur spits breaking on nail hit
- Fix camera shake getting stuck as hornet
- Don't distribute any game files, regenerate necessary things on first boot
- Fix compatibility issues with other mods
- Fix sly not doing his basement sequence after getting nail arts
- Fix hornet violently flashing when in hot spring
- Respect camera shake setting for hornet
- Make Hornet walk slowly in dirtmouth, like the knight
- Allow doing a silk soar through up transitions
- Fix cocoons in radiance and colloseum
- Fix reaper downslahes not giving enough height on shrooms
- Fix hornet being tinted green in greenpath
- Fix softlock on last mask shard pickup
- Fix compatibility with MapWarp scene teleports
- Fix beast crest not giving silk while focused
- Give a proper error when mixing proton and native versions of the games
- Fix knockback from hitting walls
- Prevent hero switch during dialog and cutscenes
- Fix rosary counter being shown during dialogue

## v0.5.0

- Start as hornet by default in new saves. Can be turned off in the config options.
- Fix kings's pass fall animation looking wrong for hornet
- Fix a new game showing tools and items Hornet had in the game played before it
- Fix a down attack carried through a room transition staying armed and pogoing off the first thing Hornet touches
- Fix Hornet's masks never appearing in a new game
- Make Hornet's Compass show her on the map and her Magnetite Brooch pull in geo, in place of the Knight's Wayward
  Compass and Gathering Swarm
- Show Hornet's own head for the map compass while playing as her, and mark her cocoon's room on the map
- Fix the quick map not opening after Hornet's death until she sat on a bench or left the room
- Fix Hornet's cocoon spawning inside a wall when she dies right next to it
- Make Sylphsong restore Hornet's silk while she rests at a bench, at the pace of Silksong's benches
- Add Beastling Call (Needolin holding up), unlocked with the Dream Gate: it takes Hornet to the stag station the Stag
  waits at, wherever HK would let her set a Dream Gate
- Show Hornet's Silksong UI in the language picked in HK instead of always in English
- Fix Hornet's sprint bonking off the City of Tears lifts, and her stopping at other walls only the Knight could pass
- Fix soul totems filling Hornet's whole silk spool: soul from totems, Grubsong and Dream Nail hits turns into silk at
  the rate of a nail hit
- Fix bounce shrooms launching Hornet lower than the Knight when she pogos off them, short of ledges she needs
- Fix Hornet slipping out of bounds by vaulting or clambering at a wall whose top meets a low ceiling
- Fix the Dream Nail cutscene lifting a Knight sprite instead of Hornet, leaving her half-turned during the dreamers'
  dialogue and invisible in the dream
- Hornet now wakes lying down after leaving a dream and gets up on input like the Knight, and the white flash of later
  dreamer visions shows again
- Show Hornet instead of a Knight sprite when taking a spell, the Dream Nail or Monarch Wings, and in the dreamers'
  visions
- Fix Hornet playing her pickup animation again after the message for a big item, such as the Mantis Claw, and getting
  up twice after the Crystal Heart's
- Fix Hornet walking off while HK's Hornet rescues the Knight from the King's Brand avalanche next to her, and her HUD
  staying hidden afterwards: she now lies there and gets up on input
- Fix Hornet dropping flat and getting up from the floor in the Shade Soul cutscene: she now kneels, floats while
  taking the spell and lands
- Show Hornet instead of the Knight absorbing the Abyss Shriek, once her Thread Storm that called it finishes
- Fix Hornet looking up and away from the King at the end of the Path of Pain: she now stands facing him
- Fix Hornet crouching in front of Elderbug instead of holding out the Delicate Flower to him, and for the Collector's
  Map lying at her height
- Fix Hornet snapping up from a kneel after dropping out of the Distant Village web trap: she now lands hard and rises
- Show Silksong's action names and Hornet's buttons in HK's control reminders, such as her silk skill button after
  Vengeful Spirit and up + Clawline for the Crystal Heart
- Fix spikes not hurting Hornet in rooms whose spikes are one object spread over several areas, such as Crystal Peak's
- Fix geo rocks, levers and breakable walls ignoring Hornet's slashes once her Crystal Heart has hit them
- Fix the Crystal Heart's charge glow staying under Hornet after she flies with it
- Fix Hornet flashing white forever after absorbing a dream warrior
- Fix Hornet being flung sideways after a short jump out of acid
- Fix the lantern's light and Hornet's map icon staying behind for a moment after she enters a room
- Fix the camera sometimes no longer following Hornet once she enters a room
- Fix the Crystal Heart and Clawline no longer working after a room change interrupted a Crystal Heart flight
- Show down beside the Needolin button in HK's Dream Nail reminder, such as at Whispering Roots, since Hornet's Dream
  Nail is Elegy of the Deep
- Fix a save made with the mod turned off getting Hornet's data from the save played before it
- Fix Hornet keeping the tools, crests and items of the save played before after loading another one in the same
  session, and her part of the save file growing with every load
- Fix a save made before installing the mod giving Hornet the tools, crests and items of the save played before it
- Fix Hornet's death in Steel Soul mode leaving a black screen and reviving her instead of ending the game
- Fix Hornet's charged slash giving no silk on HK enemies, and her hits there ignoring Silksong's rules for which hits
  give silk
- Fix breakable floors giving way under Hornet, and her next down-dash breaking none, after a down-dash cut short by
  an attack or a hit
- Fix the Kingsoul staying equipped for good after saving in the Abyss room where Hornet opens the Birthplace floor
- Fix the pause menu opening while Hornet dies, which let the game quit to the menu in the middle of her death
- Fix the Knight showing in Hornet's place when quitting to the menu, and staying in her place if the save failed
- Make Hornet's tool and nail statuses, such as the Pollip Pouch's poison and Flintslate's fire, work on HK enemies
- Fix Hornet's tool counters showing the old amounts after her HUD comes back, such as refilled tools after losing a
  pantheon
- Make hot springs heal Hornet's masks, one per second, besides refilling her silk
- Let Hornet open the Abyss door to the Lifeblood Core in her lifeblood state, since her blue masks never reach the
  Knight's 15
- Fix thorns that only reach above the Knight's height hurting Hornet, such as on the way to the Lifeblood Core
- Fix a completed mask leaving Hornet's lost masks shown empty and the new mask missing from her HUD: like in
  Silksong, her masks now refill one by one and the new one appears full
- Refill the tool uses Shell Satchel adds when Hornet equips it on a bench, without sitting down again
- Make dreams work like Silksong's memories: Hornet enters at full health, and her cogflies don't follow her in or out
- Drain Hornet's silk at the start of a Hall of Gods fight or a pantheon, where the Knight loses his soul
- Give Hornet back the masks, silk and tools she spent in a dream boss's, Grey Prince Zote's or the Radiance's dream, a
  Hall of Gods fight or a pantheon, whether she wins or dies there
- List the Knight's keys, Isma's Tear, Lumafly Lantern, Crystal Heart, Shade Cloak, Desolate Dive, map and quill, relics,
  Rancid Eggs, Pale Ore and Dream Nail essence among Hornet's inventory items
- Give Hornet her Hunter's Journal with the Knight's, and fill it with HK's entries and his kills
- Fix Hornet's jump being cut short when a hit, such as a Cogfly's, lands on an HK enemy's armor
- Show HK's inventory map in Hornet's map pane, with its area overview, zoom, markers and map key
- Fix Hornet's pogo passing through the rising Garpedes in Deepnest instead of bouncing off them
- Give Hornet the Grimmchild as a blue tool: worn, it follows her, collects the Troupe's flames and grows with the
  ritual
- Fix the screen staying black after Hornet defeats the Nightmare King and wakes up in Dirtmouth
- Enter HK dreams with Elegy of the Deep like Silksong's memories: next to a dream's entrance the song costs no silk, then
  holds Hornet playing while the camera closes in and the memory's effect plays, until she collapses into the dream
- Give Hornet plain Needolin from the start; the Dream Nail unlocks Elegy of the Deep (Needolin holding down), which
  stands in for the Dream Nail on dream entrances and dream bosses, while any song still drains a dreamer from inside
  its dream
- Fix the Knight's sprite showing instead of Hornet's wake-up when she arrives in some dreams, and her run being cut
  short right after she gets up in a dream
- Fix Hornet walking around invisible in the Abyss's dream, and let her get up from the bone pile in place of the
  Knight's sprite
- Fix Hornet freezing mid-sprint or mid-Clawline, or getting her control back after a Crystal Heart dash, when a boss
  arena or a cutscene, such as the Black Egg Temple's door, stops her
- Show HK's completion rate in Hornet's inventory once it's unlocked
- Show the Delicate Flower in Hornet's inventory and break it when she takes damage, like the Knight's
- Fix the rest bench in the middle of a pantheon not refilling Hornet's tools
- Let Hornet's shade dash pass through the Pure Vessel's dagger fan, like the Knight's
- Let Confessor Jiji summon Hornet's cocoon to her hut for a Rancid Egg, like the Knight's shade
- Fix Hornet's silk spool staying broken after she recovers her cocoon with no extra silk and then grows the spool
- Fix the controller never vibrating for Hornet's own moves, such as her sprint, dashes and landings
- Give Hornet the Crystal Heart: up + Clawline on the ground, in the air (once per jump) or on a wall launches her like
  her Sharpdart, with its animations, after a short wind-up; jump or Clawline stops her, and a wall she flies into she
  clings to
- Fix the controller not vibrating through the Crystal Heart's charge and flight, and its charge streaks staying behind
  Hornet after a flight
- Make Elegy of the Deep wake Whispering Roots and other dream-reactive objects after as long a song as a dream's
  entrance takes, instead of at its first silk drain
- Show Hornet's Dream Nail essence on her HUD, under her rosaries, when she collects it
- Fix Hornet's Crystal Heart flight carrying on along the floor after a side room change, where any bump stopped it:
  she flies on at the height of a launch from the ground
- Play Silksong's failed call when Hornet's Beastling Call can't reach the Stag, instead of a song that plays on with no
  answer
- Let Hornet pick up Isma's Tear standing instead of crouching
- Make Hornet kneel to lay the Delicate Flower on the Traitor Lord's child's grave instead of playing her hurt pose
- Hornet earns her tools, crests, silk skills, crest slots and Eva's upgrades through Hallownest's charms, bosses and
  spells instead of having them all from the start
- Hornet gets the Drifter's Cloak together with double jump (Monarch Wings) instead of from the start
- Hornet earns Memory Lockets from charm notches, Grubfather, relics and the Seer, and opens the crest slots she picks
  with them, like in Silksong
- Announce the tools, crests and Memory Lockets Hornet earns with Silksong's own item and crest messages
- Fix Hornet's inventory still showing the Memory Lockets of a save loaded earlier in the session
- Leave out HK's charm message when Hornet picks up a charm, so it doesn't overlap the message for her reward
- Announce Sylphsong with Silksong's full-screen skill message when Hornet earns it
- Fix the Hunter Crest's evolution message showing a raw text key as its title
- Give Hornet only one Silkshot, from the first dreamer she defeats, like Silksong's one-of-three choice
- Announce Eva's extra blue and yellow tool slots with Silksong's full-screen message when Hornet earns them
- Announce the silk skills Hornet earns with Silksong's full-screen skill message, in place of HK's spell screen
- Show only HK's screens for the Knight's pickups, and leave out HK's screen when Hornet's own message announces the
  same reward
- Announce Swift Step, Cling Grip, Clawline and Silk Soar with Silksong's full-screen message when Hornet earns them
  from the Mothwing Cloak, Mantis Claw, Crystal Heart and King's Brand, in place of HK's screen
- Fix Hornet's message for a spell or ability from a pickup cutscene, such as Desolate Dive, showing before the
  cutscene and HK's screen after it, and the arena staying locked once it's closed
- Let Hornet's down-dash break Desolate Dive floors only once Desolate Dive is earned
- Announce the Faydown Cloak, Elegy of the Deep and Beastling Call with Silksong's own screen in place of HK's when
  Hornet gets Monarch Wings, the Dream Nail or Dreamgate
- Show Silksong's first-tool tutorial in place of HK's first-charm tutorial, and leave out HK's charm reminder at
  benches for Hornet
- Fix the silk skill message never closing when Hornet's crest has nothing equipped yet, such as on a new save
- Fix Hornet's masks and silk spool staying hidden after the message for Swift Step, Cling Grip, Clawline, Silk Soar
  or Sylphsong
- Fix Hornet's item messages drawing over HK's relic and journal messages: they now stack above them
- Give Hornet her whole kit in Godseeker mode: Silk Soar, every crest, tool and Silkshot, all Memory Lockets and
  Sylphsong
- Give Hornet the Hunter Crest's third form for 80 completed Hunter's Journal entries instead of the Hunter's Mark, the
  Shaman Crest for all three spells upgraded instead of learned, and the Cogfly for Grimmchild's third form
- Fix Hornet's inventory ignoring the arrows after a scene change cut off a reward's message, such as the Witch
  Crest's in the Lifeblood Core's room: the scene now waits until the message is dismissed
- Fix the Witch Crest's message showing a missing-text placeholder above its name
- Show Hornet's reward messages one after another instead of over each other, each holding her still, and her Memory
  Locket pop-up after them
- Hold Hornet's rewards until a conversation or cutscene she's in ends, and until she leaves a Colosseum trial
- Remind Hornet after she earns Desolate Dive that her dash while holding down breaks the floors it breaks
- Announce Needle Strike and each Silk Heart Hornet earns with Silksong's own messages: the first nail art's in place of
  HK's nail art screen, then a Silk Heart for the second and third nail art and the Shade Cloak
- Announce Hornet's Hunter's Journal with Silksong's journal message when she gets it

## v0.4.0

- Fix camera sticking to Hornet, jerking on ledges and not looking up/down
- Fix masks and soul vessels picked up as Hornet not counting (missing silk spools)
- Fix softlock when picking up the Crystal Heart as Hornet
- Fix softlock in the City of Tears fountain cutscene with Hornet
- Hide Hornet's HUD during cutscenes and dialogue, like the Knight's
- Play Hornet's own wake-up animation when arriving in a dream, or kneel and stand up for Hall of Gods fights, instead of
  her walking around invisible
- Fix Hornet's silk spool showing empty or frozen chunks after loading a save or switching heroes
- Fix bounce shrooms not bouncing Hornet when she lands on them
- Fix Hornet's side and up slashes passing through bounce shrooms instead of knocking her back
- Fix Gruz Mother never waking up and her fight not starting when hit by Hornet
- Fix the City of Tears toll bench room staying dark when Hornet enters it from the left
- Fix the dark room light, Gathering Swarm and the map compass staying where the Knight was instead of following Hornet
- Fix Hornet clinging to and climbing walls the Knight can't, such as dreamer and Godhome blockers
- Fix Knight effects frozen mid-animation, such as Monarch Wings, staying visible while playing as Hornet
- Fix Plasmium Phial and lifeblood cocoons not granting Hornet blue health after a death or hero switch
- Fix invisible contact damage from boss detection zones, such as Paintmaster Sheo's and Failed Champion's
- Fix Hornet's HUD staying hidden after a Hall of Gods fight, and let her lie down and get up at the statue like the Knight
- Fix the dreamer prompt asking Hornet to Focus instead of playing Needolin
- Fix Hornet moving freely while a dreamer is absorbed and during the mask-break cutscene, and let her lie down and get
  up afterwards like the Knight
- Hornet now dies with her death animation, leaves her geo in a cocoon where she fell and breaks her silk spool until it's
  recovered, except in dreams, the White Palace and Godhome
- Fix Hornet's silk spool showing an empty first cell after quitting to the menu and loading again
- Fix Hornet moving freely during the Abyss Shriek cutscene, and the cutscene leaving her in the Knight's appearance
- Fix the Shaman Crest bind halo staying on Hornet after the bind is interrupted by damage
- Fix nail hits on enemies not spawning the Reaper Crest's silk orbs, healing Hornet in the Beast Crest's rage or
  filling the evolved Hunter Crest's combo
- Fix Wanderer Crest critical hits on enemies dealing normal damage without their effect and sound
- Fix the frame around Hornet's silk spool not changing with her crest and not showing the evolved Hunter Crest's combo
  after her HUD was hidden
- Fix the Beast Crest's rage not tinting the screen edges red
- Fix the camera never shaking from Hornet's binds, attacks and other Silksong effects
- Fix Hornet's tool icons piling up in one slot after switching to a crest with more tools equipped
- Make the Architect Crest's quick craft (up + bind) refill Hornet's tools for free, like the bench, since Hallownest has
  no shell shards to pay with
- Fix Hornet falling through the floor when leaving a dream (dream bosses, Lurien)
- Fix repeated white flashes when holding Needolin while it can't be played
- Fix Magnetite Dice block sound ignoring the volume settings
- Fix Hornet's remaining sounds (e.g. Reaper crest mode) ignoring the volume settings
- Fix black screen softlock when entering a room after a collision-ignoring object was unloaded early
- Fix Trial of the Fool respawn platform not appearing after a spike hit as Hornet
- Allow opening the quick map as Hornet outside of benches
- Allow opening the inventory map as Hornet by double-tapping quick map, like the Knight
- Allow reaching the map from Hornet's inventory by paging past the last pane, and paging back from it
- Show the map pane icon in Hornet's inventory once the Knight has a map
- Fix the controller's X/Y menu buttons (e.g. changing crest) doing nothing in Hornet's inventory
- Fix button prompts in Hornet's UI showing "None" or nothing instead of the bound key/button
- Fix the button that closes the pause menu also triggering Hornet's bind

Huge shoutout to @The1fEst who contributed these changes.

## v0.3.0

- Prevent HK iframes eating damage dealt in quick succession
- Fix bind/taunt being broken after dialogue
- Fix not being able to open inventory on controller
- Fix not being able to press R3 for taunt on controller
- Inherit HK controller bindings
- Update inherited bindings when changing them
- Fix soul master activating both phase 1 and 2 in godhome
- Fix mod not loading on upgrade or silksong path change on windows

## v0.2.0

- Fix clawline not bouncing off of spikes
- Fix non-hunters crest not being able to pogo
- Fix unbalanced loud audio for certain sound effects
- Fix having to re-equip tools after restart
- Grant tool pouches and crafting kits for nail upgrades
- Respect Ascended & Radiant difficulties in godhome
- Fix silk regeneration not working after re-entering a save
- Clear active tools on new savefile creation
- Refresh silkspool HUD after gaining an upgrade

## v0.1.0

- Initial release 🎉
