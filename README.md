# Dönerci Usta

A top-down 2D game about running a döner shop. Prepare the orders, keep the tables clean, stop the thief from reaching the cash register, deal with a hungry cat, and hit the money goal on all six days.

**CSE 4213 Game Programming – Final Project** · **Track: 2D** · Unity 6.3 LTS (6000.3.30f1) · Okay Sezer

- **[Download the Windows build](https://github.com/OkaySezer/DonerciUsta/releases/download/v1.0/DonerciUsta-Windows.zip)**: unzip it and run `DonerciUsta.exe`
- **[Watch the gameplay video](https://github.com/OkaySezer/DonerciUsta/releases/download/v1.0/DonerciUsta-Gameplay.mp4)** (3:08). Some scenes were recorded before the extra ingredient counters were added.

The in-game text is in Turkish.

![Main menu](docs/menu.png)

| Service | Collecting tips |
|---|---|
| ![Customers and the waiter](docs/servis.png) | ![The player collecting a tip](docs/bahsis.png) |

**The cat coming to the player for a piece of meat:**

![The cat walking to the player, next to the lettuce, tomato and onion counters](docs/kedi.png)

## How to play

1. A customer comes in, sits on a free seat and orders. The order is shown above the customer and on the strip at the top of the screen.
2. Pick up the flatbread, the meat and whatever else is on the order: ayran, lettuce, tomato or onion. Hold the button to cut the döner.
3. Bring the order to the customer. Faster service means a bigger tip. Walk up to the table to collect it.
4. Nobody can sit at a dirty table. You can clean it yourself, and the waiter helps.
5. From day 2 on, a cat sits down next to a table, and the customers there lose patience twice as fast. Shoo it away for free, or call it over and give it a piece of meat so it stays away for the rest of the day.
6. From day 3 on, a thief shows up. Catch him before he empties the register.
7. The door closes at 22:00. Serve the remaining customers, end the day and spend your savings on upgrades.

**Win:** reach the money goal on all six days.
**Lose:** every customer who leaves angry costs one star, and the shop closes when all five are gone. If the goal is missed at the end of a day, that day is played again.

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | WASD / arrow keys | Left stick |
| Pick up, serve, cut, clean, hit the thief, shoo the cat | E (hold to cut and clean) | Y |
| Call and feed the cat | E in an open spot, carrying only meat | Y |
| Dash | Space | X |
| Pause | ESC | Start |

## Opening the project

1. Open the project with Unity **6000.3.30f1**.
2. Open the scene `Assets/Scenes/MainMenu` and press Play.

## Features mapped to the rubric

### NPC and enemy AI (25)

There are four NPC types, each with its own state machine.

| NPC | States | Code |
|---|---|---|
| Customer | WalkingToSeat, Seated, Eating, Leaving | [Customer.cs](Assets/Scripts/AI/Customer/Customer.cs) |
| Waiter | Patrolling, Waiting, GoingToTable, Cleaning, ChasingCat | [Waiter.cs](Assets/Scripts/AI/Waiter/Waiter.cs) |
| Thief | Sneaking, Stealing, Fleeing, Stunned, Fainted, Leaving | [Thief.cs](Assets/Scripts/AI/Thief/Thief.cs) |
| Cat | GoingToTable, Annoying, Coming, Leaving | [Cat.cs](Assets/Scripts/AI/Cat/Cat.cs) |

- **Pathfinding:** A* on a grid built from the Tilemap. [GridManager.cs](Assets/Scripts/AI/GridManager.cs), [AStarPathfinder.cs](Assets/Scripts/AI/AStarPathfinder.cs), [PathFollower.cs](Assets/Scripts/AI/PathFollower.cs)
- **Detection:** range plus line of sight with `Physics2D.LinecastAll`. The waiter notices a dirty table or the cat, and the thief notices the player, only when nothing blocks the view. [Perception2D.cs](Assets/Scripts/AI/Perception2D.cs)
- **NPCs affect each other:** the cat makes the customers at its table impatient, and the waiter walks over and shoos it when he sees it. The cat does not come in while a thief is inside.
- **Tuning:** speeds, sight range and timings are set in the Inspector. Customer, thief and cat frequency come from the day cards (ScriptableObjects).

### Player control and game feel (15)

- New Input System with keyboard and gamepad support
- Acceleration and stopping driven by an AnimationCurve: [PlayerMovement.cs](Assets/Scripts/Player/PlayerMovement.cs)
- Dash with stamina and input buffering: [PlayerDash.cs](Assets/Scripts/Player/PlayerDash.cs)
- Screen shake and hit-stop: [CameraShake.cs](Assets/Scripts/Feel/CameraShake.cs), [HitStop.cs](Assets/Scripts/Feel/HitStop.cs)
- Control hints that teach the buttons on the first day: [ControlHints.cs](Assets/Scripts/UI/ControlHints.cs)

### Core loop and game state (10)

- One manager controls every transition: Playing, Closing, Paused, DayComplete, DayFailed, GameOver. [GameStateManager.cs](Assets/Scripts/Core/GameStateManager.cs)
- Main menu, pause, game over, restart, and continuing from a save

### Level design (10)

The shop is built with Tilemap and grows as the days go by. Areas that are not open yet are closed off with barrier tape.

| Day | Goal | Open area | Tables | New ingredient | Thief | Cat |
|---|---|---|---|---|---|---|
| 1 | 500 | Main room | 3 | – | No | No |
| 2 | 600 | Main room | 3 | Lettuce | No | Yes |
| 3 | 700 | + Back room | 5 | Tomato | Every 55 s | Yes |
| 4 | 800 | + Back room | 5 | Onion | Every 50 s | Yes |
| 5 | 950 | + Garden | 8 | – | Every 45 s | Yes |
| 6 | 1100 | + Garden | 8 | – | Every 40 s | Yes |

Each customer picks the extra ingredients at random, so orders differ: [Order.cs](Assets/Scripts/Gameplay/Order.cs). A counter that is not open yet is covered with a cloth that shows its opening day.

The settings of each day are in `Assets/Data/Days`: [DayConfig.cs](Assets/Scripts/Core/DayConfig.cs), [ShopSection.cs](Assets/Scripts/Core/ShopSection.cs)

### 2D physics and interaction (8)

- Rigidbody2D movement, colliders on walls and counters, trigger areas
- Sliding door that opens through a trigger: [AutoDoor.cs](Assets/Scripts/Gameplay/AutoDoor.cs)
- Tips that are picked up by walking close: [TipPickup.cs](Assets/Scripts/Gameplay/TipPickup.cs)
- Counters, tables, the trash bin, customers, the thief and the cat all share one interface: [IInteractable.cs](Assets/Scripts/Stations/IInteractable.cs)

### UI and HUD (8)

- Money and goal, stars, clock, day, stamina, order strip and patience bars
- Money, stars, clock and orders are updated by events: [MoneyText.cs](Assets/Scripts/UI/MoneyText.cs), [OrderBoard.cs](Assets/Scripts/UI/OrderBoard.cs)
- Menus can be navigated with keyboard and gamepad

### Visuals and animation (7)

- All characters share one Animator: idle, walk, run, carry, work, sit, hit and faint. [CharacterAnimator.cs](Assets/Scripts/Gameplay/CharacterAnimator.cs)
- Hit stars, money sparkles, döner steam and a dash trail

### Audio (5)

- Menu and shop music, 31 sound effect files
- Separate music and effects volume in the main menu and the pause screen: [GameAudio.cs](Assets/Scripts/Audio/GameAudio.cs), [SoundBank.cs](Assets/Scripts/Audio/SoundBank.cs)

### Code architecture (7)

- Small scripts, each with a single job
- Days, recipes, ingredients, upgrades, character looks and sounds are ScriptableObjects in `Assets/Data`
- Systems are connected through events. For example, the wallet knows nothing about sound; `GameAudio` listens to the wallet.
- The commit history follows the project feature by feature

### Build, stability and performance (5)

- Standalone Windows build, linked at the top of this page
- An automated, sped-up run through all six days of the build finished with no errors or warnings in the log. Day 6 averaged about 900 FPS with the frame limit off (1280×720, RTX 3050 Ti Laptop).

## Credits

| Asset | Used for | License |
|---|---|---|
| [Kenney – Mini Characters](https://kenney.nl/assets/mini-characters) | Character models and animations | CC0 |
| [KayKit – Restaurant Bits](https://kaylousberg.itch.io/restaurant-bits) | Shop furniture and food | CC0 |
| [cat meow](https://freesound.org/people/tuberatanka/sounds/110011/) by tuberatanka | Cat meow | CC0 |
| [psst.wav](https://freesound.org/people/BlueSiren/sounds/377744/) by BlueSiren | Shooing the cat | CC0 |
| [Pspsps](https://freesound.org/people/qubodup/sounds/848679/) by qubodup | Calling the cat | CC0 |
| Liberation Sans (ships with TextMesh Pro) | Text | SIL Open Font License |

The 3D models were turned into 2D sprites with an Editor tool in this project. The clothes of the player and the thief were also added with these tools. The cat was modelled with code for this project. The music and the other sound effects were generated with code; only the three cat sounds listed above are recordings, trimmed and adjusted for the game. No complete game template or kit was used.

## Use of AI

I used Claude Code (Anthropic) to assist with code generation, including gameplay and NPC logic, as well as sound effects and some visual assets.

I personally reviewed the generated code, studied how it works, and tested its behavior within the game.

The game concept, design decisions, difficulty balancing, and playtesting are my own.
