# ASHFALL — Unity Mobile MMORPG

Original fantasy MMORPG inspired by classic third-person mobile MMORPG controls and presentation. No proprietary Knight Online code, branding, maps, models, or music are used.

## Current foundation
- Unity project skeleton and package manifest
- Mobile virtual joystick input bridge
- Camera-relative third-person character motor
- Follow camera
- Health/mana state model

## Planned vertical slices
1. Character controller, camera, mobile HUD and touch controls
2. Humanoid character, locomotion/combat animations and equipment
3. Fortified starter town, fields, monsters and dungeon
4. Targeting, attacks, skills, cooldowns, potions and combat feedback
5. Character sheet, inventory, quests, drops, NPCs and progression
6. Authoritative multiplayer server, accounts, persistence, parties, clans, trading and PvP
7. Android performance pass and device testing

## Honest status
This is a source foundation, not a finished game or running online server. Production 3D art, login backend, persistent database and multiplayer server are not included yet.

## Scene wiring
Create a player GameObject with CharacterController and ThirdPersonMotor. Add a Camera with ThirdPersonCamera, assign the player as its target, and assign the camera transform to the motor. For mobile, create a Canvas joystick with area and knob RectTransforms, then attach VirtualJoystick. Connect UI buttons to MobileInput.Attack, MobileInput.Skill and MobileInput.Potion.
