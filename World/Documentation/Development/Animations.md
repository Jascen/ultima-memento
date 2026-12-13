# Mobile Animations

How to make a mobile play an animation (salute, cast, swing) from a script, and what changes or interrupts it. For graphics played on the map, see [Effects](Effects.md).

## Mobile.Animate

```csharp
Animate( int action, int frameCount, int repeatCount, bool forward, bool repeat, int delay )
```

Defined in `World/Source/System/Mobile.cs`. It remaps the action for the mobile's body (see [Action remapping](#action-remapping)), then sends packet `0x6E` to every client in range that can see the mobile.

| Parameter | Meaning | Typical value |
|---|---|---|
| `action` | Which action to play, numbered as in UOFiddler for that body | `17` cast, `33` salute |
| `frameCount` | How many frames of the action to play; too low cuts it short | `7` for combat and casting, `5` for the bow and salute emotes |
| `repeatCount` | How many times to play it. **`0` loops until something interrupts it** | `1` |
| `forward` | `true` plays normally, `false` plays it backwards | `true` |
| `repeat` | Whether to repeat `repeatCount` times | `false` |
| `delay` | Pause between frames; higher is slower | `0` |

The standard one-shot call:

```csharp
Animate( 33, 5, 1, true, false, 0 ); // salute once
```

Packet `0xE2` (`NewMobileAnimation`) is defined in `Packets.cs` but not used; `Animate` always sends `0x6E`.

## Finding action numbers

In UOFiddler, open the **Animations** tab (labelled **Mobiles** in some versions), find the body and expand it. Each child entry is an action, numbered from 0, and selecting it plays a preview. The preview shows the bare body only: held and worn items are separate animations.

Player bodies:

| Body | Meaning |
|---|---|
| `400` / `0x190` | Human male |
| `401` / `0x191` | Human female |
| `605` / `606` | Elf male / female |

Human bodies have 35 actions (0–34). The commonly used ones are below. These labels are from memory; check them against the Fiddler preview.

| Action | Meaning |
|---|---|
| 9 / 10 / 11 | 1H slash / pierce / bash (overhead) |
| 12 / 13 / 14 | 2H bash / slash / pierce |
| 16 / 17 | Cast directed / cast area |
| 18 / 19 | Shoot bow / crossbow |
| 31 | Punch (wrestling) |
| 32 / 33 | Bow / salute (the player emotes) |

Mounted humans use their own actions (roughly 23–29). A standing action sent to a mounted mobile looks wrong, which is why the emote handler in `Scripts/System/Misc/Animations.cs` refuses to bow or salute while mounted.

## Action remapping

Before sending, `Animate` passes the action through `Mobile.AnimateMod( action, body, raceID )`, which rewrites it for bodies that lack some actions:

- A list of monster bodies, for example punch (31) becomes 9 and anything above 25 becomes 18.
- Several individual bodies with their own corrections (277, 278, 451, 826, 976 and others).
- Players with a race (`raceID > 0`): 12 and 13 become 4, 32 becomes 16, 31 becomes a random 4–6, and anything above 25 becomes 18.

Plain human bodies (400 and 401) with no race are not remapped, so they get exactly the action you pass. If an animation looks wrong on a monster or a raced player, check `AnimateMod` first.

## What interrupts an animation

The client plays one action at a time per mobile, so a new `Animate` call replaces the one that is playing. This is the usual reason a looping or repeated animation stops early.

**NPC AI turns idle mobiles.** `BaseAI.DoActionWander` makes idle creatures take random steps, and `DoMoveImpl` sets `Direction` *before* attempting the step. `CantWalk = true` does not stop this: in `Paths.cs`, `CantWalk` means "may only move on water", so the step fails but the mobile has already turned. For an NPC that must stand still facing one way (and not have its animations disturbed by the turning), override:

```csharp
public override bool DisallowAllMoves { get { return true; } }
```

`WalkRandomInHome` and `DoMoveImpl` both return early when it is set. Setting `Direction` directly from your own code still works. `PlayerBarkeeper` and `DungeonMaster` use this.

## Sequencing

Chain steps with `Timer.DelayCall` and check `Deleted` in each callback, since the mobile can be deleted between steps:

```csharp
Timer.DelayCall( TimeSpan.FromSeconds( 0.5 ), delegate
{
	if ( Deleted )
		return;

	Animate( 17, 7, 1, true, false, 0 );
} );
```
