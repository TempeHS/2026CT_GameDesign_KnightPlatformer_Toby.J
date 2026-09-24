# Unity Game Development Summary

| Field | Detail |
|---|---|
| **Game Title** | Castle Climber |
| **Student Name(s)** | Toby Johnson |
| **Class / Course** | Computer Technology, Game Design |
| **Repository** | https://github.com/TempeHS/2026CT_GameDesign_KnightPlatformer_Toby.J |
| **Unity Version** | 6000.0.58f1 |
| **Document Version** | 1.0 |
| **Date** | 27/8/26  |

---

## Table of Contents
1. [Game Overview](#1-game-overview)
2. [Video Walkthrough](#2-video-walkthrough)
3. [Game Mechanics](#3-game-mechanics)
4. [Visual Features](#4-visual-features)
5. [Audio Design](#5-audio-design)
6. [User Interface & HUD](#6-user-interface--hud)
7. [Scene & Level Design](#7-scene--level-design)
8. [Scripts & Programming](#8-scripts--programming)
9. [Development Techniques & Tutorials Acknowledged](#9-development-techniques--tutorials-acknowledged)
10. [Third-Party Content Acknowledgements](#10-third-party-content-acknowledgements)
11. [Challenges & Solutions](#11-challenges--solutions)
12. [Branch Development Summary](#12-branch-development-summary)

---

## 1. Game Overview

### 1.1 Genre

    Platform-Adventure

### 1.2 Target Audience

    Gamers of all ages!

### 1.3 Game Summary

    Castle Climbers is a platform-adventure game where the player uses a variety of movement techniques to maneouver obstacles and parkour inside both a forest and castle level. The game features advanced levels requiring techniques such as dashing, sprinting, jumping and slamming to reach the end while featuring beautiful environemtns, immersive audio-visual effects and smooth animations. 


### 1.4 Win / Loss Conditions
| Condition | Description |
|---|---|
| Win |  Player reaches the end |
| Loss | Player touches spikes, enemies or falls into the void |

### 1.5 Platform & Build Settings
| Setting | Detail |
|---|---|
| Target Platform | PC (mac/windows)|
| Resolution | 1920 x 1080 |
| Build Type | Release |

---

## 2. Video Walkthrough

### 2.1 Full Gameplay Walkthrough

| Field | Detail |
|---|---|
| **Video Title** | Game |
| **Link / Embed** | https://drive.google.com/file/d/1f5OxVAUpRLOvUKuEOBgKeLaw7bU09ww4/view?usp=drive_link |
| **Duration** | 4:10  |
| **Description** | Whiskers and Steel video|

## 3. Game Mechanics

### 3.1 Core Mechanics
| ID | Mechanic | Description | Implemented In (Script/Object) |
|---|---|---|---|
| M-1 | Walking | The Player can move at a constant velocity left and right, and is affected by collisions on the floor and any walls they run into.| Implemented in playerMovement.cs (Player) |
| M-2 | Jumping | The player can jump a set height when pressing the jump button, no matter the time the jump button is held. Previous velocity is applied to the jump, influencing the direction. | Implemented in playerMovement.cs  (Player) |
| M-3 | Slam | When pressing the slam button while in the air, for example, after jumping, the player moves downards immediately with high velocity until they reach the ground or a platform. If a slammable platform is encountered, the player passes through.  | Implemented in playerMovement.cs  (Player) |
| M-4 | Dash | When the player presses the dash button, velocity is added in the direction of movement, sending them forward at a fast rate, this continues until the cooldown is reached. A trail renders behind them, showing the path of a dash. Gravity is not disabled to create smoother, more satisfying, curving jumps. | Implemented in playerMovement.cs  (Player) |
| M-5 | Wall Sliding | When the player touches a  wall on the left or right of the rigidbody, they stick to the wall with high friction, and slowly slide down at a constant, slower rate. this continues until the ground or another platform is met, where they are then released. | Implemented in playerMovement.cs  (Player) |
| M-6 | Wall Jumping | When the player is in the process of wall sliding, they are able to press the jump button, and are sent at a constant rate in the opposite dirction of the wall, at a slight upwards angle. This allows for continued, satisfying sequences of wall jumps. | Implemented in playerMovement.cs  (Player) |

### 3.2 Player Controls
| Action | Input (Keyboard / Controller) | Description |
|---|---|---|
| Jump | (Space / X) | Allows the player to jump once when pressing this button. |
| Walk | (A/D) / (Joystick left / Joystick Right) | Moves the player left and right while holding these buttons |
| Dash | Lshift / (L3 / LeftThumbStick) | Moves the player quickly in the forward direction once when pressed |
| Slam | Q / (L2 / LeftTrigger) | Moves the player rapidly downwards with high veloity once when pressed, until the ground is met |

### 3.3 Physics & Collision
| Feature | Description |
|---|---|
| Player RigidBody | The player possesses a rigidBody and boxCollider, allowing collision between itself and all other objects. It uses the GroundCheck and WallCheck to disable movement, and is key to keeping the integrity and difficulty of the game. |
| GroundCheck / WallCheck | The player has a constant radial check around them of a constant size. when this circle comes into contact with objects labelled either 'Ground' or 'Wall' they send an announcement, and make a range of things happen, including stopping velocity, not allowing more movement, while also sending announcements allowing wall sliding, jumping, and slamming when toggled on or off. |
| Slammable Platform | When the player is in the process of slamming and GroundCheck is true, the game checks if the platform in contact is 'slammable', if so, it then disables colision of the platform, allowing the player to pass through. |
| Directional Platform | Platforms tagged with 'Directional' have no collision when the player is moving in a certain direction, for example, moving through the bottom of the platform has no collision, but attempting to move throguh from above while have collision. The feature utilises a raycast to detect the position of the player, disabling collision when in certain spots.|
| Player Gravity | The Player has constant gravity on them, at roughly 10 m/s^2, which pulls them downwards constantly if not grounded. When the player is jumping, gravity returns them to the ground. Increased gravity is applied when slamming, pulling the player quickly immediately downwards, while when wall sliding, lower is gravity is applied, overcome by friction.|

### 3.4 Game Loop
| Stage | Description |
|---|---|
| Start / Initialisation | The Player begins the game in a main menu, with options 'Start' and 'Exit', if start is selected, 'Level 1' is loaded, whereas if Exit is elected, the game quits.|
| Core Loop | In each level, the player must use all movement types to reach the end, maneouevering around platforms, walls, jumps and spikes to finish. |
| Win / End State | Lose: If the player falls out of the map, or touches a spike, they 'Die' and respawn at the start of the level no matter the completion level. Win: If the player reaches the end collider, the next level is loaded (Level 2). |
| Restart | If the player touches a spike, or leaves the world boundary, they respawn at the beginning. |

### 3.5 Scoring & Progression
| Element | Description |
|---|---|
| Scoring System | The fast-paced nature of the game encourages speedrunning, allowing for competition of the speed at which levels are completed. |
| Difficulty Progression | The second level is significantly harder than the first, holding a longer map, harder platforms and requires use of all movement features. |
| Unlockables / Levels | Two levels are present, with different maps, layouts and items for each   |

---

## 4. Visual Features

### 4.1 Particle Effects

| Effect Name | Purpose | Screenshot |
|---|---|---|
| Dash Trail | Renders a trail behidn the player for the duration of a dash| ![Dashing](./ReferenceImages/Screenshot%202026-09-23%20095923.png) |
| Background particles | The map features particles floating around, increasing the visual effects and adding more spice to the game | Background particles contained in Unity Asset Background Pack https://assetstore.unity.com/packages/2d/environments/free-parallax-forest-background-hq-158680 | ![Background Particles](./ReferenceImages/Screenshot%202026-09-23%20101605.png) |  

---

### 4.2 Cut Scenes & Cinematics

| Cut Scene | Trigger | Description | Screenshot / Still |
|---|---|---|---|
| N/A | N/A | N/A |N/A |
| N/A | N/A | N/A |N/A |
| N/A | N/A | N/A |N/A |

---

### 4.3 Animations

| Animation | Object / Character | Description | Screenshot | Origin |
|---|---|---|---|---|
| Player Movement | Player | The Player has multiple animations for all movement types, including jumping, running, wall-sliding, slamming, falling, wall jumping and death. The player is controlled by an animation controller, which checks constantly for the correct circumstances to play a specific aniamtion, such as checking the players velocity to enable the falling animation. | <img src="./Assets/Sprites/herokngith1.webp"> | Unity Asset Store (Hero Knight Pack: https://assetstore.unity.com/packages/2d/characters/hero-knight-pixel-art-165188)|
| Parallax Background | Background | This asset features ten individual layers which are used to create a parallax effect when the player moves. | ![Parallax Movement](./ReferenceImages/Recording%202026-09-23%20102156.gif) |Background contained in Unity Asset Background Pack https://assetstore.unity.com/packages/2d/environments/free-parallax-forest-background-hq-158680 

---

### 4.4 Lighting & Post-Processing

| Feature | Description | Screenshot |
|---|---|---|
| Background | The Background of Level 1  features a bloom and god-ray effect, making it more realistic and improving the visual appeal of the game | ![Parallax Background](./ReferenceImages/Screenshot%202026-09-17%20091146.png)  |

---

### 4.5 Shaders & Materials

| Shader / Material | Applied To | Description | Screenshot |
|---|---|---|---|
| Level base | Level 1/2  | The ground layer of the game, where the player moves is a tiling grass layer and dirt, created with a tilemap that was individually painted on. |<img src="./Assets/Sprites/GRASS.png"  width="150" height="150"> <img src="./Assets/Sprites/New Piskel-2.png.png"  width="150" height="150">|
| Main menu | Title Screen | The title screen displays a background of a mountain and clouds, while holding the title 'Whiskers and Steel' and displaying 'start' and 'quit' buttons. Continuous background movement was implemented, but did not work for the final game version. | <img src="./Assets/Sprites/menutext+button.png"> |
| Background | Level 1/2 | Both levels feature a parallax background of a dark forest, created with 10 independent layers that move in accordance to the players velocity. The background also duplicated continuously while moving, making it seamless while moving thoroughly throughout the level. | ![Parallax Background](./ReferenceImages/Screenshot%202026-09-17%20091146.png) |

---

### 4.6 Additional Visual Screenshots

| Description | Screenshot |
|---|---|
|![Player jumping over spikes in intro section of level 1](./ReferenceImages/Screenshot%202026-09-23%20100902.png) |
|![Player jumping up columns in Level 1](./ReferenceImages/Screenshot%202026-09-23%20100914.png) |
|![Player wall jumping in Level 2](./ReferenceImages/Screenshot%202026-09-23%20100945.png) |

---

## 5. Audio Design

### 5.1 Music
| Track | Scene / Trigger | Source / Composer |
|---|---|---|
| Background Game Music (C:\Users\toby.johnson19\Downloads\BGmusic.wav) | Level 1 | Perry Junankar (Multimedia Partner) |


### 5.2 Sound Effects
| Sound Effect | Trigger | Source |
|---|---|---|
| N/A | N/A | N/A |
| N/A | N/A | N/A |

### 5.3 Audio Implementation
| Feature | Description |
|---|---|
| Audio Mixer / Groups | N/A |
| Spatial / 3D Audio | N/A |
| Dynamic Audio | N/A |

---

## 6. User Interface & HUD

### 6.1 HUD Elements
| Element | Purpose | Screenshot |
|---|---|---|
| Main Menu (Start) | Begins the game | ![Start / Quit](./ReferenceImages/Screenshot%202026-09-23%20101036.png) |
| Main Menu (Quit) | Quits the game from the editor |



### 6.2 Menus
| Menu | Purpose | Screenshot |
|---|---|---|
| Main Menu | Allows the player to begin and quit the game |  ![Main menu](./ReferenceImages/Screenshot%202026-09-23%20100420.png)  |



---

## 7. Scene & Level Design

### 7.1 Scene List
| Scene Name | Purpose | Description |
|---|---|---|
| MainMenu | Adds options to start and quit the game | Opens automatically when the game starts, allowing the player to start and quit the game, closes once a button is pressed and will not reopen unless the game is restarted. |
| Level 1 | First level of the game | The intro to the game, provides the player with an intro to the controls, as well as other movement types like jumping, dashing and wall jumping. Ends the level with the player having an overall knowledge of the games movement and how to play. The level features a forest background, acting as a precursor to the games main story in the castle.  |
| Level 2 | Second level of the game | The next level of the game, assumes a knowledge of all movement types and features a harder, more complicated parkour environment. Allows the finishing of the story, set inside a castle with a more unique and different layout, follows the main story of the game. |


### 7.2 Level / Environment Screenshots
| Level / Area | Description | Screenshot |
|---|---|---|
| Level 1 Intro Area | Serves as the introduction to game movement, allowing the fun education of how to play.|  ![Level 1 inro](./ReferenceImages/Screenshot%202026-09-23%20101119.png)  |
| Level 1 Final Area | Serves as the final challenge for the intro level, requiring a mix of all previous movement techniques to progress further - a test of skill.| ![Level 1 inro](./ReferenceImages/Screenshot%202026-09-23%20101134.png) |
| Level 2 | Allows the progression of difficulty, allowing for harder parkour environments and appealing to a different selection of players. | ![Level 2](./ReferenceImages/Screenshot%202026-09-23%20101201.png) |


### 7.3 Scene Management
| Feature | Description |
|---|---|
| Scene Loading Method | SceneManager.LoadSceneAsync(Level); |
| Persistent Data Between Scenes | No persistant data (no customisable settings or control schemes present) |
| Scene Transition Effects | N/A |

---

## 8. Scripts & Programming

### 8.1 Script Summary
| Script Name | Attached To | Responsibility |
|---|---|---|
| PlayerMovement.cs | Player | Responsible for the players core movements, such as movement on all axis, jumping, dashing and slamming. Ensures proper checks to allow different movement types, such as Ground and Wall checks. Ensures correct timing and cooldowns of dashes and slams, while allowing for variabe speed, jump height, slam force and dash duration. Also contains triggers for trail rendering and triggers for particle effects (Not yet implemented).|
| Mainmenu.cs | Main Menu / HUD | Contains code allowing for the beginning and ending of the game, including 'Start' and 'Exit' functionality. Also allows for the pausing of the game while playing (Not fully implemented)  |
| BackgroundController.cs | Background | Controls the parallax effect, based off the players current position and velocity. |
| GameController.cs | Death-Respawn Loop | Responsible for the death of the player when touching a spike, freezing their velocity, disablng the sprite renderer, and returning them to the starting position with a velocity of zero. |

### 8.2 Key Algorithms / Logic
| Feature | Script | Description |
|---|---|---|
| Player Death | | |
| | | |
| | | |

### 8.3 Design Patterns Used
| Pattern | Where Applied | Justification |
|---|---|---|
| | | |
| | | |
| | | |

---

## 9. Development Techniques & Tutorials Acknowledged

> List every tutorial, course, video, or article that informed or guided your implementation. Include what you used it for and what you changed or adapted.

| # | Title | Author / Creator | URL / Source | What You Used It For | What You Changed / Adapted |
|---|---|---|---|---|---|
| 1 | 2D Player Movement in Unity | bendux | https://www.youtube.com/watch?v=K1xZ-rycYY8  | Used to create the base movement of my unity player. | Adapted to match the movement style to my game, through changing gravity magnitude, player speed and jump height, and later adapted to add more complex movement types. |
| 2 | Make Your MAIN MENU Quickly! - Unity UI Tutorial For Beginners | Rehope Games | https://www.youtube.com/watch?v=DX7HyN7oJjE  | Used to create the basic buttons on the canvas of my main menu. | Adapted to change the number of buttons, remove the settings option, change the dimensions and look to match with the given background and change the scene loading method to LoadSceneAsync. |
| 3 | Unity 2D Dash Tutorial – Make Your Dash Feel GREAT | Rehope Games | https://www.youtube.com/watch?v=KQGo-Am1DaA | used to create the player dash. | Adapted to change the dashing speed, timing and cooldown to match my games movement style. |
| 4 | How do you change gravity when button is being input?(similar to super smash fastfall) | Unity Discussions (JBjohnnyboy) | https://discussions.unity.com/t/how-do-you-change-gravity-when-button-is-being-input-similar-to-super-smash-fastfall/736590/7  | Used to implement a player slamming movement type. | This tutorial providd me with the basic code to implement a slam feature, which was expanded upon later to make the slam feel good, apply a groundCheck to stop the gravity change, and make the slam feel smooth with my game. |
| 5 | Making a 2D Platformer In Unity 6 - Episode 40 (WallSliding) | Unity Unlocked | https://www.youtube.com/watch?v=I-pB5zR1lDA | Used to implement wall sliding player movement. | This tutorial proved me with the framework for a player wall-sliding feature, and allowed debugging and setting changes to implement it well. This tutorial also allowed me to build into a wall-jump feature. |
| 6 | Simple 2D Wall Jump Tutorial - Unity2D - 2023 | GameDev Diamond | https://www.youtube.com/watch?v=11YCxqp_oSo | Gave instruction to implement a wall-jump feature. | This tutorial provided me with the framework to implement wall-jumping, which worked, but required fixes to make it match well, such as cooldowns, wallChecks, added upward velocity and lowered friction when wall-jumping. |
| 7 | Infinite Parallax Scrolling Background - Unity 2D Complete Tutorial | Game Code Library | https://www.youtube.com/watch?v=AoRBZh6HvIk | Used to implement an infinitely scrolling, parallax background, for both the main menu and Level 1 and 2. | This tutorial provided the code to make the parallax background, but required thorough debugging and bug-fixing to make work. The final version was edited to work with my specific background (which required 10 layers of parallax), as well as better parallax movement for my unique player. |
| 8 | How to Create Tilemaps in Unity | Wild Cockatiel Games | https://www.youtube.com/watch?v=5s_gcWef4pY | Used to implement a paintable tilemap for level building. | Used to set up the tilemap for painting, did not require much editing apart from the actual painting of the levels, as the tilemap is a very standard tool to use and has a wide range of funtionality. |

---

## 10. Third-Party Content Acknowledgements

> All third-party assets (art, audio, fonts, scripts, packages) must be listed here with their licence. Using an asset without acknowledgement may constitute academic misconduct.

### 10.1 Visual Assets
| Asset Name | Type | Creator / Source | Licence | URL | Used For |
|---|---|---|---|---|---|
| Hero Knight - Pixel Art | Materials / Animations | Sven Thole | Standard Unity Asset Store EULA | https://assetstore.unity.com/packages/2d/characters/hero-knight-pixel-art-165188 | Used for the main character aniamtions and sprite. |
| FREE Parallax Forest Background HQ | Background | Digital Moons | Standard Unity Asset Store EULA | https://assetstore.unity.com/packages/2d/environments/free-parallax-forest-background-hq-158680 | Used for the background in level 1. |

### 10.2 Audio Assets
| Asset Name | Type | Creator / Source | Licence | URL | Used For |
|---|---|---|---|---|---|
| Background Game Music | Music | Perry Junankar (Multimedia Partner) | General Use | Stored Locally | Used for background music in Level 1 of Castle Climbers. | 

### 10.3 Scripts & Code Snippets
| Script / Snippet | Source | Licence | URL | Used For | Changes Made |
|---|---|---|---|---|---|
| [Reference Code for all code sources ](./referenceCode.md) | PlayerMovement.cs (Basic player movement) | bendux | Non-exclusive, worldwide license (Github unlicensed) | Used for basic player movement (jumping, walking) | Edited to change values for various settings, as well as to allow for more complex movment types. |
| [Reference Code for all code sources ](./referenceCode.md)  | PlayerMovement.cs (Dashing) | Rehope Games | Unlicensed | Used for dashing mechanic in my player movement script | Edited to make the dash feel smooth with my game style, as well as edi the appearence of the trail renderer and effects of gravity while dashing. |
| [Reference Code for all code sources ](./referenceCode.md)  | PlayerMovement.cs (Wall Jumping / Sliding) | Unity Unlocked | Unlicensed (YouTube tutorial) | Used to create the wall sliding and jumping movement in my game. | Edited to make the wall sliding / jumping match my games movement style, while allowing editing to allow rapid successions of wall jumping on adjacent walls. |
| [Reference Code for all code sources ](./referenceCode.md)  | PlayerMovement.cs (Slamming) | Unity Discussions (JBjohnnyboy) | Unity EULA (public domain) | Used to create the slamming movement in my game. | Edited to make the slam match my games levels, by configuring the required height, cooldown and speed. |
| [Reference Code for all code sources ](./referenceCode.md)  | PlayerMovement.cs (Various movement configurations) | Unity Discussions (Best movement practices) and Various Unity2D Reddit discussions. | Unlicensed / Free-use | Used to make my player movement feel great. | Edited and mostly written by myself, with some ideas stemming from online discussions, the given scripts only provided a rough outliena dn required rigorous implementation and debugging, which sometimes used the help of a generative AI like Github Copilot.  |



### 10.4 Unity Packages & Plugins
| Package Name | Version | Source | Licence | URL | Purpose |
|---|---|---|---|---|---|
| Universal Render Pipeline | | | | | |
| Input System | | | | | |
| Unity UI | | | | | |

### 10.5 Fonts
| Font Name | Creator / Source | Licence | Image |
|---|---|---|---|
| Custom Font (Main menu) | Perry Junankar | CC-BY-SA  | ![Font](./ReferenceImages/Screenshot%202026-09-23%20101036.png)  |

---

## 11. Challenges & Solutions

| # | Challenge Encountered | How It Was Solved |
|---|---|---|
| 1 | The movement type of wall sliding required very rigorous bug fixing to make it work with my games levels. A common error I experienced was the wall sliding not working entirely. throguh debug logs I uncovered the root o the issue - the wallCheck object was not correctly colliding with walls.| I solved this issue by first determinign when the error occured. I found wall sliding was never called even if the wallCheck was enabled on the character and the gizmo was visible. The fix I used was to move the gizmo over slightly to the right, and create a duplicate that was mirrored on the other side. This way wallCheck could display 'true' no matter what side the player was facing, and the friction effect could be applied. |
| 2 | The wall jump movement style did not work correctly, with the player having zero velocity when pressing space while wall sliding. This meant that the wall jump chaining that I envisioned could not work as ther was no added velocity to allow it. | I first looked at the code, determinign how much velocoty was added, and realised that while it was applied, it would simply be applied to the right, and not the way the player was now facing. I also decided to add velocity both the way the player was facing and above them, to create a diagonally upwards push when wall jumping. |
| 3 | The parallax background that I implemented was both extremely jittery and did not duplicate enough, breaking the seamless efefct I was going for. | I fixed these errors by first moving the parallx background code from FixedUpdate() to Update() which updates much more each second. This allowed for smooth movement and matching with the players velocity. I themn simply duplicated the bavkground three times to make it much longer, so as to reduce the chance of the player moving fast enough to overtake the abckgrounds duplication.|
| 4 | One error that was present throughout the entire creation of my game was the use of rb.velocity(). | This fucntion is deprecated in the version of Unity 2D I am using, and adverse to what many tutorials online told me, rb.linearVelocity() is the correct code, and was a very welcome fix to my code, allowing almost every part of my playerMovement code to work. |
| 5 | Another issue was the implemntation of tiles that could be slammed through from one side, while being solid when simply walking above. Tis was a very hard object to implement, and held many errors throughout its creation, including passthroguh from only one side, while simply ignoring slamming completely. | This was fixed by using a PlatformEffector2D, which cast collision only on 180 degrees of the surface - or the top surface. I then labeleld all slammabl tiles as 'Slammable' and added code which checked whether the object the player slammed onto was laballed with this, or simply a ground piece. If it was slammable, then collision was disabled for the time taken to completely pass through, and no collision was permitted while underneath. |

---

## 12. Branch Development Summary

> One section per feature branch. Add or remove sections to match your repository. Branches should be named for the feature they implement e.g. `feature/player-movement`. Link each branch name directly to the branch in your GitHub repository.

---

### Branch 1 — `main`

| Field | Detail |
|---|---|
| **Branch Name** | `main` |
| **Purpose** | Stable, releasable version of the game |
| **Merged From** | GameTextures, HealthBar, PlayerMovementV2,  |
| **Final Commit** | Final commit of the game (not README.md) was on the 14th september, with the note 'Fixed bugg stopping main menu screen from displaying' |

---

### Branch 2 — `GameTextures`

| Field | Detail |
|---|---|
| **Branch Name** | GameTextures |
| **Feature Developed** | Textures of all levels and main menu |
| **Merged Into** | main |
| **Date Started** | 20th May |
| **Date Merged** | 17th July |

#### What Was Built
This branch was used to both import and add textures to the main menu and Level 1. It was also used to originally add healthbar textures, which were later removed.

#### Key Commits
| Commit Message | What Changed |
|---|---|
| Healthbar + Movement | Images for the healthbar in all states were imported. Player placeholder images were imported |
| Basic Arena Map | This was a small map imported to test the placement of textures using a tilemap. I did this to place platforms in the air and apply the grass texture to the ground layer. the spikes texture wa also imported. |


#### Problems Encountered & Resolved
| Problem | Resolution |
|---|---|
|N/A | N/A |
| N/A | N/A |



| Branch Name |
|---|---|---|---|---|
| `main` | Stable release | 
| `GameTextures/` | 
| `Healthbar/` | 
| `PlayerMovementV2/` | 

---

> **Student Declaration:** All work submitted is my own except where explicitly acknowledged above.