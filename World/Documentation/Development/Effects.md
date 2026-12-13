# Visual Effects

How to play graphics, particles and sounds from a script, and why an effect may not show or may only show one frame. For mobile body animations, see [Animations](Animations.md).

All of these are visual only: no item is created, nothing collides, and nothing is saved. They are defined in `World/Source/System/Effects.cs`, with shortcuts on `Mobile` in `Mobile.cs`.

## Which call to use

| Call | Plays | Follows the target? |
|---|---|---|
| `Effects.SendLocationEffect` | A graphic at a fixed point | No |
| `Effects.SendTargetEffect` / `mobile.FixedEffect` | A graphic on a mobile or item | Yes |
| `Effects.SendMovingEffect` / `mobile.MovingEffect` | A graphic flying from one entity to another | No (see [Moving effects](#moving-effects)) |
| `Effects.SendLocationParticles` | A particle effect at a point | No |
| `Effects.SendTargetParticles` / `mobile.FixedParticles` | A particle effect on a mobile or item | Yes |
| `Effects.SendMovingParticles` / `mobile.MovingParticles` | A flying particle effect | No |
| `Effects.SendBoltEffect` / `mobile.BoltEffect` | A lightning bolt, optionally with its sound | Yes |
| `Effects.PlaySound` / `mobile.PlaySound` | A sound at a point / at a mobile | — |

To play at a point but use an entity-based call, wrap the point:

```csharp
EffectItem.Create( point, map, EffectItem.DefaultDuration )
```

## SendLocationEffect

```csharp
Effects.SendLocationEffect( IPoint3D p, Map map, int itemID, int duration, int speed, int hue, int renderMode )
```

Sends packet `0xC0` as a fixed-position effect to every client in range of `p`. Unlike `Mobile.Animate` and `Mobile.PlaySound`, there is no visibility check.

| Parameter | Meaning | Typical value |
|---|---|---|
| `p` | Where it plays. The z matters: use the surface height, or it floats or is buried | e.g. a floor or dais top |
| `map` | Which map | `Map` |
| `itemID` | The art to show. It must have an animdata entry to animate (see [Why an effect shows one frame](#why-an-effect-shows-one-frame)) | `0x36BD` explosion, `0x3709` fire column |
| `duration` | How long it stays on screen. If longer than one play-through, the animation loops until time runs out; if shorter, it is cut off | `20` for a single burst |
| `speed` | Frame speed. Whether the client honours it for fixed effects is unconfirmed | `10` |
| `hue` | Colour tint; `0` keeps the art's own colours | `0` |
| `renderMode` | How the client blends the graphic; `0` is normal, other values glow or go transparent | `0` |

### Overload trap

The shorter overloads change what the numbers mean. The six-argument form takes **hue**, not speed, in fifth place:

| Call | Meaning |
|---|---|
| `( p, map, itemID, duration )` | speed 10, no hue |
| `( p, map, itemID, duration, speed )` | no hue |
| `( p, map, itemID, duration, hue, renderMode )` | speed 10; **fifth argument is the hue** |
| `( p, map, itemID, duration, speed, hue, renderMode )` | full form |

`SendTargetEffect` has the same trap: `( target, itemID, duration, hue, renderMode )` versus `( target, itemID, speed, duration, hue, renderMode )`. Note too that `SendLocationEffect` takes `duration` before `speed`, while `SendTargetEffect` and `FixedEffect` take `speed` before `duration`. Prefer the full forms.

## Particles

The particle calls (`SendLocationParticles`, `SendTargetParticles`, `FixedParticles`, `SendMovingParticles`) add an `effect` ID (for example `5052`, `5030`) and, for target particles, an `EffectLayer` (`Head`, `RightHand`, `LeftHand`, `Waist`, `LeftFoot`, `RightFoot`, `CenterFeet`).

Which clients get real particles is set by `Effects.ParticleSupportType`. The default is `Detect`, which sends particles only to clients that report themselves as UO:TD (`state.IsUOTDClient`). Every other client gets the plain `itemID` effect instead, and if `itemID` is `0` it gets nothing. So always pass a sensible `itemID` to a particle call: for many players that is the only thing they see.

## Moving effects

```csharp
Effects.SendMovingEffect( IEntity from, IEntity to, int itemID, int speed, int duration, bool fixedDirection, bool explodes, int hue, int renderMode )
```

This shard's `SendMovingEffect` has local changes:

- **Speed is capped.** A `speed` above `7` is set to `7`, and `duration` is then set to `0`.
- **Raised start when moving west.** If `from.X > to.X`, the start point is raised by 10 z, and so is the end point unless `explodes` is `true`.
- **Fixed end points.** Both ends are sent as fixed points, not as the entities, so the missile does not track a target that moves.

`fixedDirection` keeps the art from rotating to the direction of travel. `explodes` makes the client play an explosion on arrival.

## Why an effect shows one frame

> **Caveat:** an item having the **Animation** flag does not mean it has an animation hooked up. The flag is set in `tiledata.mul`, but the frames come from a separate file, `animdata.mul`, and many flagged IDs have no entry there. `0x1AE5` ("moongate") is one: it is flagged, but it only ever shows one frame.

An effect animates only if the client's `animdata.mul` has a frame list for its item ID. The **Animation** flag in `tiledata.mul` only tells the client to look one up. If there is no entry, the client draws the base art for the whole `duration`. Changing `duration` or `speed` does not fix this.

To check an ID, open the **AnimData** tab in UOFiddler (not the Items tab, whose `Animation` field is the worn-item body animation and unrelated). A missing entry or a frame count of 1 means it will not animate. Frames can be added there, but the updated `animdata.mul` must ship with the client.

The server only has `tiledata.mul` and the maps (in `World/Data/Files`). The art and `animdata.mul` live with the client, in `ultima-memento-client/Client/Data Files`.

### Known entries

From the Memento client's `animdata.mul`. Times assume roughly 50 ms per interval tick, which is not confirmed for the TazUO client.

| ID | Art | Frames | Interval | One play-through |
|---|---|---|---|---|
| `0x36BD` | Explosion | 13 | 1 | ~0.6 s |
| `0x1AF3` | Moongate, opening | 9 | 4 | ~1.8 s |
| `0x0F6C` | Blue moongate | 8 | 3 | ~1.2 s |
| `0x1FD4` | Red moongate | 8 | 2 | ~0.8 s |

To make an animation play faster, lower its frame interval (or drop frames) in the AnimData tab and ship the new `animdata.mul`, or pick an ID with a shorter animation. Lowering `duration` only cuts it off.

## Sounds

```csharp
Effects.PlaySound( IPoint3D p, Map map, int soundID ) // at a point; no visibility check
mobile.PlaySound( int soundID )                        // at the mobile; only to clients that can see it
```

A `soundID` of `-1` plays nothing. `Mobile.PlaySound` passes the ID through `RaceSound`, which swaps some hurt and death sounds for raced players.