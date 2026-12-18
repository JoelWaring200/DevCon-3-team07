# Space Traveler "DevCon#3" GDD
## TABLE OF CONTENTS

1. GAMEPLAY
    1. GAME STRUCTURE
    2. GAME OBJECTIVE
    3. PLAYERS
    4. OBJECT TYPES
    5. CONTROLS
    6. GAMEPLAY LOOP
    7. SCORE SYSTEM
    8. GAME/SYSTEM FORMAT
2. OBJECTIVE STATEMENT
3. DESIGN RATIONAL
	1. DESIGN STRUCTURE
	2. PROTOTYPING GOALS
	3. TARGET AUDIENCE
4. LEVEL RATIONAL
	1. LEVEL STRUCTURE
	2. UI INTERFACE
5. METRIC RESEARCH AND REFERENCES
	1. SHIPS
	2. ASTEROIDS
	3. SPACE STATIONS
	4. TORQUE AND THRUST
	5. ADDITIONAL INFO
6. PLAYTEST NOTES AND ITTERATION
7. STORY
8. RESOURCES
	1. METRIC RESOURCES
	2. ASSET RESOURCES
9. TEAM

## 1. GAMEPLAY
### 1.1 GAME STRUCTURE

Our game is an outer space experience in Unity Physics. The player will use torque and thrust to navigate their ship through rings while also avoiding asteroids. The overall objective of the game is to get the highest score you can in each level.
### 1.2 GAME OBJECTIVE

The player will race against time to quickly navigate the rings while facing the challenge of controlling their ship under physics. The player will want to activate as many rings as they can, but does not have to pass through all of them, only the final checkpoint. Missing rings will overall affect their score, but sometimes skipping a ring over spending too much time trying to navigate back to it is smarter for a higher score.
### 1.3 PLAYERS

This game is currently a single player experience, but players are encouraged to compare and compete over who can get the highest score on their playthroughs.
### 1.4 OBJECT TYPES

Player Objects:

- Space Shuttle

Target Objects:

- Floating Rings
- Space Station Goal point

Hazard Objects:

- Asteroids
### 1.5 CONTROLS

WASD to move your player forward, backward, and strafe left and right 
Q and E to rotate your ship on the x axis
Arrow keys to rotate on the y and z axis
### 1.6 GAMEPLAY LOOP

The player will start the level navigating towards their first ring. After this asteroids will start to spawn creating a greater level of challenge whilst the player navigates rings. Overall the player will move in the direction of a Space Station goal point while trying to go through as many rings as possible, as quick as possible.
### 1.7 SCORE SYSTEM

The scoring system will be based on how many rings the player passes through calculated against the time it took to complete the level. More rings at a faster time will result in a higher score.
### 1.8 GAME/SYSTEM FORMAT

This game is being designed for Windows based systems at current moment.
## 2. OBJECTIVE STATEMENT

Players should feel panicked by the asteroids while trying to accurately navigate rings quickly.

Game play should feel:

- Challenging
- Pressured
- And have room for Mastery

The player should feel enticed to repeat levels in order to refine their mechanics, and achieve a higher score.
## 3. DESIGN RATIONAL
### 3.1 DESIGN STRUCTURE

The player is meant to follow a straight forward path through rings they can see, towards a space station as their goal. The design is meant to be straight forward without any hidden elements or rings since the players main goal is to master movement through rings and avoid asteroids.
### 3.2 PROTOTYPING GOALS

The goal of this prototype is to introduce the mechanics of asteroids. We want to gauge if the player is able to quickly and effectively avoid asteroids while also meeting their goalpoint of hitting as many rings as possible. While the asteroids should add an additional layer of challenge, they should not make the player unable to meet the initial game goal of navigating rings under physics. This prototype should both help us measure the gamification of the asteroids against physics and balance the spawn/speed of its challenge.
### 3.3 TARGET AUDIENCE

The Target audience for this game is Anyone, as its mechanics follow mainly around movement. Any player should feel enticed to master this base mechanic.
## 4. LEVEL RATIONAL
### 4.1 LEVEL STRUCTURE

This level will follow a similar structure to the first for passing through rings. Where this level will however differ is the added goalpost of the Space Station that the player is heading towards for safety. The second difference is the addition of asteroids to add an extra level of difficulty for the player in this level. The rings will maintain a similar format to give the player a sense of familiarity with the mechanics they just learned. Since the asteroids are changing up how the player will experience the game, this level will not vary the formation of the rings. Since this will be the second level this should provide the player the ability to further tighten their base mechanics without adding any new movement variants; ex. Speed boosts.
### 4.2 UI INTERFACE

The level will not contain UI until the player finishes the level, at which point a final score UI will pop up center screen for the player.
## 5. METRIC RESEARCH AND REFERENCES
### 5.1 SHIPS

#### Space shuttle Orbiter (International Space Station Facts and figures, 2024)  

Size
- 37.24 meters long (122ft)
- 17.86 meters height (57ft)
- 23.79 meters wingspan (78ft)

Weight
- 110,000 kg   

Speed
- 17,321 mph velocity   

Engines/ Thrusters (Thrusters and spinning wheels | how things fly) 
- Has 3 main engines  
- thrust of 1.2 million lb (544,310kg) that can be varied over a range of 65-109% their rated power level  
- 38 main thrusters providing 3870 newtons (394.6kg) of thrust with a specific impulse of 289s)
- 6 smaller vernier thrusters as 111newtons (11.31kg)
### 5.2 ASTEROIDS

#### Approx. Small Asteroid (Kennewell, Space Weather Services website)  
- 10.05 meters diameter (33ft)
-  650,000 kg  
  
#### Hygiea (Miller, 2024)  
- 8.7 x 1019  kg (87 x 1018 kg) {87 quintillion kg}
- 433km diameter (433000 meters, 1420603 ft)
### 5.3 SPACE STATIONS

#### International Space Station (International Space Station Facts and figures 2024) 

Size
- 109 meters long (357ft)
- 73 meters wide (239ft)

Weight
- 419,725 kg 

#### China’s Tiangong SS (Jones & Dobrijevic, 2023) 

Size
- 55.6 metres long (182ft)
 - 39 meters wide (127ft)

Weight
- 70,000 kg
### 5.4 TORQUE AND THRUST

Thrust {Info is specific to the Space Orbiter} (Space Shuttle launch to Orbit Study Notes - Physics - Studley AI) 

In the forward RCS pod there are 12 main thrusters; each of the left and right rear pods also has 12, for a total of 38 main thrusters. Each main thruster produces 3870 newtons of thrust with a specific impulse of 289 seconds.

For finer control during delicate docking procedures, the orbiter has 6 smaller vernier thrusters capable of producing as little as 111 newtons — equivalent to the force needed to lift an 11-kilogram weight on Earth.

Total: 44 reaction control thrusters scattered around the orbiter.

Info on how to calculate Thrust {Generic Info} (Hall, 2021) 

You can calculate thrust using the [NASA Rocket Thrust Equation](https://www.grc.nasa.gov/www/k-12/airplane/rockth.html):

F = mVe + (Pe-Po) Ae

- m (mass flow rate): How much propellant mass leaves the nozzle per second.

- Ve (exit velocity): How fast the exhaust gas shoots out.

- pe and p0: Exhaust pressure at the nozzle exit minus outside ambient air pressure (which drops to zero in space).

- Ae: Cross-sectional area of the nozzle exit

Torque (Thrusters and spinning wheels | how things fly) 

To change orientation, a spacecraft applies torque by firing small rockets or by spinning internal wheels. Furthermore, to rotate spacecrafts, pairs of rocket thrusters on opposite sides of the spacecraft are fired in opposite directions. To stop rotation a second pair of thrusters are fired to create an opposing force. The space shuttles reaction control system provides thrust for altitude maneuvers (ex. Roll, yaw) as well as small velocity changes along the longitudinal axis (front to back).

Additionally some satellites use a system of reaction wheels, or gyroscopes, to change altitude. The rapidly spinning wheels carry rotational momentum that the spacecraft can access to change its own orientation. To do this in the 3 dimensions of space the craft must use three rotating wheels, positioned at right angles to one another.
### 5.5 ADDITIONAL INFO

Gravity (What is microgravity? 2012) 

Space is a vacuum and In a vacuum, gravity causes all objects to fall at the same rate. The mass of the object does not matter. While gravity exists in space the vacuum creates an effect called Microgravity. This is the condition in which people or objects appear to be weightless. 

This can also be found on earth, NASA uses airplanes to create microgravity for short periods of time. The airplane does this by flying in up-and-down parabolas. At the top of the parabola, people and objects inside the airplane are in free fall for about 20-30 seconds at a time. 

Since everything is falling at the same rate, the use of thrusters and torque is how ships both navigate and pass other environmental structures (such as asteroids) in space.

## 6. PLAYTEST NOTES AND ITTERATION

No playtest to record at the current date.
## 7. STORY

You are Nicola Scepterfield, head of a team of astronauts tasked with testing out the newest space craft “The Asfalís”. You start off your adventure running routine drills testing the ships functionality and looking for any maintenance errors. While your initial journey starts off as expected you soon find yourself flung into unexpected fields of asteroids, odd cargo jobs and a mysterious cultural exchange that has Nicola questioning her company's true intentions. Is this really just any other set of orders, or has Nicola and her team fallen into some deeper secret?

## 8. RESOURCES
### 8.1 METRIC RESOURCES

Hall, N. (2021, May 13). Rocket thrust equation. NASA.
	 https://www.grc.nasa.gov/www/k-12/airplane/rockth.html

Jones, A., & Dobrijevic, D. (2023, August 15). China’s Space Station, Tiangong: A complete 
	guide. Space. https://www.space.com/tiangong-space-station

Kennewell, J. (n.d.). Space Weather Services website. Australian Government - Bureau of 
	Meteorology, Australian Space Weather Forecasting Centre. https://www.sws.bom.gov.au/Educational/4/3/1

Miller, J. (2024, March 22). Asteroid Facts: Hygiea. Structure, Size, & Location. 
	https://www.astronomytrek.com/asteroid-facts-hygiea/

NASA. (2012, February 15). What is microgravity?. NASA. 
	https://www.nasa.gov/learning-resources/for-kids-and-students/what-is-microgravity-2/

NASA. (2024, July 16). International Space Station Facts and figures. NASA.
	 https://www.nasa.gov/international-space-station/space-station-facts-and-figures/

Space Shuttle launch to Orbit Study Notes - Physics - Studley AI. Study Notes - Physics - 
	Studley AI. (n.d.). https://www.studley.ai/study-sets/physics/space-shuttle-launch-to-orbit/notes

Thrusters and spinning wheels | how things fly. National Air and Space Museum. (n.d.).
	 https://howthingsfly.si.edu/flight-dynamics/thrusters-and-spinning-wheels
### 8.2 ASSET RESOURCES

Amint3D. (n.d.). Space shuttle: 3d space: Unity asset store. 3D Space | Unity Asset Store.
	 https://assetstore.unity.com/packages/3d/vehicles/space/space-shuttle-34972

Black Rose Developers. (n.d.). Free lowpoly scifi objects: 3d sci-fi: Unity Asset Store. 3D Sci-
	Fi | Unity Asset Store. https://assetstore.unity.com/packages/3d/environments/sci-fi/free-lowpoly-scifi-objects-339074

Dogmatic. (n.d.). *free* skyboxes - space: 2d sky: Unity Asset Store. 2D Sky | Unity Asset 
	Store. https://assetstore.unity.com/packages/2d/textures-materials/sky/free-skyboxes-space-178953

Ebal Studios. (n.d.-a). Hi-rez spaceships creator free sample: 3d space: Unity asset store. 3D 
	Space | Unity Asset Store. https://assetstore.unity.com/packages/3d/vehicles/space/hi-rez-spaceships-creator-free-sample-153363

Ebal Studios. (n.d.-b). Star Sparrow Modular Spaceship: 3d space: Unity asset store. 3D 
	Space | Unity Asset Store. https://assetstore.unity.com/packages/3d/vehicles/space/star-sparrow-modular-spaceship-73167

Entian-Astea. (n.d.-a). 3D asteroid pack: 3D sci-fi: Unity Asset Store. 3D Sci-Fi | Unity Asset 
	Store. https://assetstore.unity.com/packages/3d/environments/sci-fi/3d-asteroid-pack-263841

Entian-Astea. (n.d.-b). 3D sci-fi radio station: 3D Props: Unity Asset Store. 3D Props | Unity 
	Asset Store. https://assetstore.unity.com/packages/3d/props/3d-sci-fi-radio-station-264724

Parallel Cascades. (n.d.). Vibrant 4K starfield skybox pack: 2d sky: Unity Asset Store. 2D Sky 
	| Unity Asset Store. https://assetstore.unity.com/packages/2d/textures-materials/sky/vibrant-4k-starfield-skybox-pack-292597

Verenko, O. (n.d.). Detailed high-poly asteroid – free 3D model: 3D props: Unity asset 
	store. 3D Props | Unity Asset Store. https://assetstore.unity.com/packages/3d/props/detailed-high-poly-asteroid-free-3d-model-388560

## 9. TEAM

- Cody Bonnet
- Joel Waring
- Heath McMillan