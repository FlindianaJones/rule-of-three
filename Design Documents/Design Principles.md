# Design Document for Bob

## Level Design
Some basic principles for designing levels, collected here so I don't forget later.

Clasically, can only jump up one "unit" which in our case is 1m, according to Godot; this weirdly is 0.5m in Blender? Whatever. The max horizontal jump is about 4m; ascertained via 2x2x2 cubes placed 6m apart.

Now, expect we'll gain traversal abilities; Maybe even have them tie to the different chapter gimmicks? So, chapter 1 you don't gain anything, as you're kind of establishing the setting and tone; chapter 2, you can mutate your shape to a limited extend. This allows you to go through specially shaped cutouts, so have a few of those sprinkled throughout even chapter 1. Yay backtracking! Chapter 3 you gain the ability to stack you and your companions on top of one another, in order to reach higher spots; maybe other abilities related to joining together? Regardless, make sure to sprinkle some spots with a two high vertical reach throughout the first 3 chapters. Chapter 4 you gain the ability to combine the two; you can change your shape and combine with your companions, to form a...glider? Maybe also form plot dependent shapes or something, but in order to give new platforming options, glider seems good. (As I've said before, if you've got a glider, you need to make sure you design every level with it in mind; just be really mindful of any high place, and where it could give access to.) Chapter 5, the final chapter, gives you the ability to...air dash? Wall run? Grappling hook? Something to make all the previous areas really fun to traverse. Whatever it is, make sure the whole game has areas you can access with it.

In order to contain areas; some of them will be indoors, or underground, but when above ground try to use relatively natural borders to the world; things like dense underbrush, rocks, cliffs...fences/walls when appropriate. Currently, not feeling the distant skybox vibe.

Set dressing (such as rocks, trees, etc) should be placed in bespoke locations, but (pending review) can be randomized in appearance; deterministically of course, using level's id or name as a seed, and with ability to override. So, maybe each level contains an array of set dressing coordinates, with an array or map of overrides to the visual elements? (These pieces of set dressing should largely be present either to break up the levels a bit visually, or provide navigation constraints; anything "plot significant" should be bespoke.)

## Art Style
Still going for something cartoony looking, though due to the cubular nature of our avatar, can't go for full billboarded sprites the classic Paper Mario way; instead, we'll be aiming for the minimal 3D translation of billboarded sprites, that is, cubes with textures containing transparencies to mimic the billboarded sprites look in multiple dimensions.

For level set dressing that will come up many times (Trees, rocks, ruins, the like) assemble them modularly with **at least** 64 variants; so, 8 tops x 8 bottoms, or 8 tops x 4 middles x 2 tops; whatever it takes. If more are feasible, great! Otherwise...meh. 