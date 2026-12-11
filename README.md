# CCT382 — Third-Person Encounter Prototype

A Unity prototype developed individually across three course milestones: character movement, an energy-based spell, and a localized AI encounter. The player uses cover and a temporary stun spell to avoid a guard and reach the exit.

**Engine:** Unity 6 (6000.0.39f1)  
**Software and language:** Unity Editor, C#, GitHub Desktop  
**My role:** Greybox level design, component configuration, adaptation of course starter scripts, gameplay integration, UI setup, and iterative testing. Character models and animation clips are externally sourced.

## Gameplay Overview

- Move through a greybox level with walls, openings, platforms, and stairs.
- Use cover to interrupt the guard's line of sight.
- Spend energy to cast a spell that temporarily stuns the guard.
- Choose a safe casting position: movement and jumping are locked during the cast.
- Reach the exit to win. Losing all health ends the run.
- Use the result panel's restart button to begin again.

## Controls

| Action | Control |
| --- | --- |
| Move | W / A / S / D |
| Sprint | Hold Shift while moving |
| Rotate camera | Mouse movement |
| Jump | Space |
| Crouch | Hold C |
| Cast spell | Q |
| Restart after a result | Click the restart button |

During casting, movement and jumping are blocked. If C is still held when casting finishes, the character crouches and the camera lowers together. Pressing Q while crouched does not consume energy or queue a spell.

## Mechanic Previews


### Character movement and camera

Walking, running, jumping, crouching, stair traversal, and third-person camera control.

![Character movement and camera demonstration](docs/gifs/movement.gif)

### Spell and energy feedback

Casting animation, particles, sound, energy consumption and recovery, and hit feedback. Animation Events synchronize spell release and the end of the casting lock.

![Spell casting and energy feedback](docs/gifs/casting.gif)

### Guard detection and pursuit

Patrol, detection, pursuit, and investigation of the player's last known position. Material colours communicate behavioural changes.

![Guard patrol, detection and pursuit](docs/gifs/guard-ai.gif)

### Stun and recovery

A successful spell hit interrupts the guard. After the stun expires, the guard resumes its state-based behaviour.

![Guard stun and recovery](docs/gifs/stun.gif)

### Dynamic obstacle avoidance

A moving box with a NavMeshObstacle component creates a changing obstruction for the guard to avoid.

![Guard navigating around a moving obstacle](docs/gifs/obstacle.gif)

### Health, results, and restart

The HUD communicates health and energy. Result panels indicate success or failure and provide a restart action.

![Health, result panels and restart](docs/gifs/results.gif)

## Technical Architecture

| System | Main components / scripts | Responsibility |
| --- | --- | --- |
| Input | Input System, PlayerMovementInput | Read movement and action inputs; suppress conflicting actions during casting. |
| Movement | CharacterController, CharacterMovement | Apply camera-relative movement, gravity, jumping, crouch collider adjustments, and camera target height. |
| Animation | Animator, CastAnimationEvents | Blend movement states and forward casting clip events to the spell system. |
| Spell | EnergyCaster | Validate casting, consume and regenerate energy, manage the casting lock, play effects, and raycast for hits. |
| Shared data and events | FloatVariableSO, GameEventSO | Store configurable values and notify listeners about gameplay changes. |
| Navigation and AI | NavMeshSurface, NavMeshAgent, GuardAI | Navigate the level and manage state transitions based on perception, distance, and timers. |
| Dynamic obstruction | MovingObstacle, NavMeshObstacle | Move an obstacle and provide local navigation avoidance. |
| Health and results | DamageTrigger, health UI, WinTrigger, result management | Apply damage, update feedback, display outcomes, and restart the scene. |
| Camera and presentation | Cinemachine, Global Volume | Provide third-person framing, obstacle handling, and post-processing. |

### Casting event flow

1. Q requests a cast.
2. EnergyCaster checks the casting state, crouch state, cooldown, energy, and Animator reference.
3. An accepted cast consumes energy, locks movement, and triggers the casting animation.
4. The clip's `CastRelease` event calls the relay, releasing particles, raising the spell event, and checking the hit raycast.
5. The clip's `CastFinished` event releases the casting lock.

A missing-event timeout provides an emergency unlock; it does not automatically release a spell.

### Guard state machine

| State | Behaviour |
| --- | --- |
| Patrol | Follow assigned waypoints and check for the player. |
| Alert | Pause briefly and face the detected position. |
| Chase | Pursue the visible player. |
| Investigate | Travel toward the last known position, search for a limited time, then return to patrol. |
| Attack | Face the nearby player and enable the attack range. |
| Stunned | Stop movement and attacks until the stun expires. |

Detection uses distance, a field-of-view check, and a line-of-sight raycast. Investigation includes stalled-movement and travel-time checks so an unsuccessful journey does not leave the guard searching indefinitely.

## Running the Project in Unity

1. Clone or download the repository.
2. In Unity Hub, choose **Add project from disk** and select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Open it with **Unity 6000.0.39f1**. Allow package resolution and asset import to finish.
4. In the Project window, open the encounter scene named **SampleScene_Lab11**.
5. Enter Play mode and use the controls above.

Use the project's existing package configuration. The project relies on the Input System, Cinemachine, AI Navigation, ProBuilder, and the Universal Render Pipeline.

## Running a Standalone Build

Download the build archive supplied with the portfolio submission and extract the entire archive before launching it.

- **macOS build:** Open the included `.app` application.
- **Windows build:** Open the included `.exe` and keep its accompanying data folder and support files in the same extracted location.

Use the build matching your operating system. Unity is not required to run a standalone build. Build download and showreel links should be added here if they are hosted separately.

## Development Across the Milestones

- **Milestone 1:** Established third-person movement, animation transitions, camera control, greybox traversal, and movement audio.
- **Milestone 2:** Added energy-based casting, particle and sound feedback, hit feedback, and a casting movement lock.
- **Milestone 3:** Connected the spell to an AI encounter with perception, navigation, investigation, attacks, stun recovery, health, and win/loss conditions.
- **Final revisions:** Replaced fixed casting delays with Animation Events and resolved jump/crouch/casting input conflicts.

The repository's existing commit history records development. Subsequent fixes should be committed to the same repository to preserve that history.

## Scope and Limitations

This is a small course prototype rather than a complete game. The environment is greyboxed and the guard is represented by a capsule. Guard colours provide readable state feedback rather than a complete enemy animation set. Navigation settings and timings are tuned for this encounter; other layouts would require further testing.

## Credits and Development Resources

- **Course materials:** Professor-provided CCT382 lab scripts and slides supplied foundations that were adapted and integrated into this project.
- **Character models and animations:** Sourced from [Adobe Mixamo](https://www.mixamo.com/#/), including the Akai character and movement/casting animation clips. Mixamo uses a shared browsing interface, so this link identifies the asset platform. Model and animation creation are not claimed as my own work.
- **AI assistance:** ChatGPT supported explanations, debugging, and script revisions using supplied screenshots and C# files. Changes were applied and tested manually in Unity; AI assistance did not run the local Unity project.

The accompanying reflective report discusses the development process, resource use, and learning outcomes in more detail.
