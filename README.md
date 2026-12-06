# VRP A1: Job Simulator Interaction Moments
Student: Miroslava Mikhaylova, 20240139

Unity version: 6.3.7

Video: https://youtu.be/MQEmbT0U-4g

Video chapters: M1 00:00 · M2 03:58 · M3 07:46

Link to GitHub project: https://github.com/caskazz/vrFINALassignment/tree/main

## How to test

1. Open `VRP_A1_20240139_Mikhaylova_UnityProject/` in Unity 6.3.7.
2. Open the scene you want to test:
   - Moment 1: `Assets/_Project/Scenes/M1_Coffee.unity`
   - Moment 2: `Assets/_Project/Scenes/M2_Cake.unity`
   - Moment 3: `Assets/_Project/Scenes/M3_CashRegister.unity`

### Test on a laptop (no headset)

3. Press Play. The XR Interaction Simulator is already in the scene.
4. Controls: [fill in from the simulator, see the note below]
   - Move around: WASD (forward, left, back, right); Q (down); E (up)
   - Look around: Right click mouse, hold and rotate/move
   - Switch to/from moving hands (not the whole body) - Tab
   - Switch to using just right hand: ]
   - Switch to using just left hand: [
   - Switch to using both hands: [ and ]
   - Grab: G (for the right hand); Shift and G (for the left hand)
   - Press a button: move the hand so it touches the button

### Test with VR glasses in Unity

3. Connect the headset through Quest Link / Air Link using Meta Quest Link app and start OpenXR.
4. Disable the `XR Interaction Simulator` object in the scene, so it does not fight with the real controllers.
5. Press Play.
6. Controls: move with the left stick, turn with the right stick, grab with the grip button. Press the buttons with your hand.

### How to RESET: 

In every scene, there is a BIG METALLIC RED BUTTON. touching it returns it to the start.


## M1: Make and drink coffee (Office worker)
### - Goal / end state: 
Make and drink coffee. The game recognises the end state when the plug has been put into the socket, the machine has filled the cup with coffee, and the player has drunk it by bringing it close to head and tilting it. Then it plays the completion sound and shows 'Complete' on UI. 

### - Moment timestamp in reference video: 

00:02:38 - 00:02:58

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|---|---|---|---|---|---|
| 1 | Plug in the coffee machine | 00:02 | Socket / place | Grab the plug and bring it to the socket | None | The plug snaps into the socket, plug sound plays |
| 2 | Put the cup on the platform | 00:11 | Grab & throw | Grab a cup and put it on the coffee machine platform | None | The cup is held in place, place sound plays. Any other object can be placed, but an error sound will play |
| 3 | Press the coffee button | 00:14 | Press / push button | Push the coffee button with the hand | 1&2 | Button moves, click sound, light turns green, liquid pours, pour sound plays. Plug not connected: error sound. Pressing again while pouring stops the pour |
| 4 | Wait for pouring | 00:16 | Combine / transform | Wait 3 seconds for the coffee to be made | 3 | Light turns grey, liquid stops. Cup: coffee appears in the cup, complete sound. Any other object: error sound, no coffee |
| 5 | Take the cup | 00:17 | Grab & throw | Grab the cup with the coffee, it is released from the platform | 4 | The cup moves with the hand, the coffee stays in it |
| 6 | Drink the coffee | 00:18 | Bring to body  | Bring the cup to the mouth and tilt it | 5 | Coffee sound, after 2 seconds complete sound, UI shows "Complete". Tilted away from the mouth: Coffee sound, then error sound, the coffee is gone, nothing completes |
| 7 | Repeat | - | Automatic | Put a cup on the platform and press the button again | 6 | After 2 seconds the UI hides and the sequence starts again. The plug stays connected |
| 8 | Reset | 00:24 | Press / push button | Touch the reset button | None (any time) | Button moves, click sound, whole scene returns to the start state, the platform is empty |

### - Flow diagram:
```mermaid
flowchart TD
    S1["1. Plug in the machine<br/>Plug sound"] --> S3
    S2["2. Put cup on platform<br/>Place sound"] --> S3
    S3["3. Press the coffee button<br/>Button moves, click sound"] --> D3{"Plug<br/>connected?"}
    D3 -->|No| E3["Error sound"]
    E3 -.->|Try again| S3
    D3 -->|Yes| S4["4. Wait for pouring 3s<br/>Green light, liquid, sound"]
    S4 --> D4{"Is the object<br/>a cup?"}
    D4 -->|No| E4["Error sound<br/>No coffee"]
    E4 -.->|Use a cup| S2
    D4 -->|Yes| C["Coffee in the cup<br/>Complete sound"]
    C --> S5["5. Take the cup<br/>Released from platform"]
    S5 --> S6["6. Drink: tilt the cup"]
    S6 --> D6{"Cup near<br/>the mouth?"}
    D6 -->|No| E6["Drink sound, then error<br/>Coffee is gone"]
    E6 -.->|Make new coffee| S3
    D6 -->|Yes| CMP["Drink sound<br/>UI shows Complete"]
    CMP --> S7["7. Repeat<br/>New cup, press button"]
    S7 -.->|Next round| S2

    R["8. Reset button<br/>Back to the start state"] -.->|Any time| S1

    classDef step fill:#E1F5EE,stroke:#0F6E56,color:#085041
    classDef decision fill:#F1EFE8,stroke:#5F5E5A,color:#444441
    classDef wrong fill:#FAECE7,stroke:#993C1D,color:#712B13
    classDef done fill:#EAF3DE,stroke:#3B6D11,color:#27500A
    class S1,S2,S3,S4,S5,S6,S7,C step
    class D3,D4,D6,R decision
    class E3,E4,E6 wrong
    class CMP done
```

### - Wrong actions handled:

| Action | What happens |
|---|---|
| Coffee button pressed while the plug is not connected | Button moves, error sound, nothing pours. |
| Coffee button pressed again while pouring | The pour stops (liquid off, light grey). |
| An object that is not a cup is put on the platform | The platform holds it, error sound plays. It can be grabbed again. |
| Coffee is made with an object that is not a cup on the platform | The liquid pours, no coffee is added, error sound plays at the end. |
| Cup with coffee is tilted away from the mouth | Pouring sound, then error sound. The coffee is gone and the task is not completed. |
| Hands (tag Player) are put on the platform | Are not held by the platform. |
| Anything except the hand touches the coffee button or the reset button | Ignored, nothing happens. |
| Reset button touched at any time | Whole scene returns to the start state and the platform is emptied. The hand is read only once. |

### - Implementation (sequence controller + scripts):

| Script | Starts when | What it triggers |
|---|---|---|
| `M1_PlugConnection` | The plug enters the socket collider | The plug snaps to the connection point, plug sound, `IsPlugged` becomes true and the `onPlugged` event is called. When it is grabbed again, it is unplugged |
| `M1_CupPlatform` | An object (with a Rigidbody and XR Grab Interactable, not Player) enters the platform | Holds the object at the cup point. A cup: place sound and `onCupPlaced` event. Any other object: error sound. Releases it when grabbed. Is paused during a reset |
| `M1_CoffeeButton` | A hand (tag Player) touches the button | Button moves. No plug: error sound. Otherwise click sound and the pour starts or stops (green light, liquid, pour sound). After 3 seconds: a cup gets coffee, complete sound and the `onCoffeeMade` event. Any other object: error sound |
| `M1_CupDrink` | The cup with coffee is tilted past the Tilt Angle | The coffee is removed. Near the head: drink sound, then after the Complete Delay the complete sound and the `onCompleted` event. Away from the head: drink sound, then error sound and the `onPouredOut` event |
| `M1_SequenceController` | `onPlugged`, `onCupPlaced`, `onCoffeeMade`, `onCompleted` and `onPouredOut` events | Changes the step (Set up, Make coffee, Drink, Complete), shows the Complete UI, then after the Restart Delay hides it and starts again. A spill sends it back to Make coffee |
| `M1_ResetButton` | A hand touches the button (read once) | Click sound and `controller.ResetAll()`, which empties the platform, unplugs the plug, stops the pour, removes the coffee and returns every grabbable object to its start position |

### - XR Interaction Toolkit setup (M1_Coffee)

Unity 6, XR Interaction Toolkit 3.5.1

- **Rig:** `XR Interaction Manager` and `XR Origin (VR)` (Main Camera, `LeftHand`, `RightHand`, `Locomotion` with Move and Turn). `XR Interaction Simulator` is for testing without a headset.
- **Hands:** `LeftHand` and `RightHand` have XR Direct Interactor and a collider with tag `Player`. The models have `AnimationHandController` script with assigned `XRI Left/Right Interaction/Activate Value` and `XRI Left/Right Interaction/Select Value`
- **Plug:** XR Grab Interactable, a Rigidbody, a collider and `M1_PlugConnection`. The socket collider and the connection point are assigned.
- **Platform:** a trigger collider and `M1_CupPlatform`, with an empty child as the Cup Point. The place and error sounds are assigned. Tag `Player` is ignored.
- **Coffee button:** a trigger collider, a kinematic Rigidbody and `M1_CoffeeButton`. The plug, the platform, the liquid object, the coffee prefab, the light renderer (grey and green materials) and the four audio sources (click, pour, error, complete) are assigned.
- **Cups:** each cup has XR Grab Interactable, a Rigidbody, a collider, the tag `Cup` and `M1_CupDrink`. The Head is the Main Camera. The drink, error and complete audio sources are assigned. The coffee is added as a child named `CoffeeInCup`.
- **Complete UI:** a UI object that is hidden at the start. The sequence controller shows it when the task is completed.
- **Reset:** `M1_ResetButton` has a trigger collider, a kinematic Rigidbody and the controller assigned.
- **Sequence:** `M1_SequenceController` has the plug, platform, button and all cups assigned. It connects itself to the events. Every object with XR Grab Interactable is returned to its start position by the reset.

### - Differences from Job Simulator / known issues:
- Differences
1. The coffee appears in the cup at once after 3 seconds. The cup does not fill gradually. The cup also doesn't have a proper hole.
2. The coffee machine needs a plug to be connected first. In Job Simulator the machine is already connected.
3. I have added that you can put all grabbable objects on the coffee machine. When the object is cup - correct sound. When the object is not cup - error sound. In Job Simulator there is no sound feedback when the object is put.
4. The put object snaps into exact place. In Job Simulator it is just put without being snapped.
5. No drinking animation. The coffee prefab just disappears instantly.

- Known Issues:
1. The coffee is only added to objects with the tag Cup, and hands need the tag Player. A wrong tag breaks the interaction.
2. Drinking is measured from the cup's pivot point to the Head. If the pivot is far from the cup opening, the Mouth Distance needs a larger value.

- ## M2: Make a cake (Gourmet chef)
### - Goal / end state: 
Make a Good Cake by combining two prescribed ingredients and a random one. Then, put ONLY a Good Cake on the plate and ring a bell to deliver it. If everything is done correctly - complete sound plays and the UI shows 'Complete'.

### - Moment timestamp in reference video: 
00:52:05–00:53:04

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|---|---|---|---|---|---|
| 1 | Open fridge door | 04:00| Hinged or sliding parts | Open the fridge door to be able to take out the ingredients | None | The door is opened, opening sound is playing |
| 2 | Open microwave door | 04:02 | Hinged or sliding parts | Open the microwave door to be able to put the ingredients | None | The door is opened, opening sound is playing |
| 3 | Put items in microwave | 04:06 | Grab & throw | Grab Cookies, Butter and an extra item and put them inside | 1&2 | Items rest inside the microwave (when the door is closed, preparing sound, when not inside-error sound) |
| 4 | Close the microwave door | 04:23 | Hinged or sliding parts | Grab the door handle and push the door closed | None | Door gets closed, closing sound plays |
| 5 | Press the button | 04:25 | Press / push button | Push the microwave button with the hand | 3&4 | Button moves, door locks, door material changes, microwave sound. Door open or nothing inside: error sound |
| 6 | Wait for cooking | 04:27 | Combine / transform | Wait 3 seconds for the items to disappear and the cake to be made | 3&5 | Material returns after 3s, prepared sound plays after 3 seconds. While waiting, microwave door cannot be opened. If correct ingredients were used - Good Cake spawns. If the wrong ingredients were used or at least one ingredient is missing - Bad Cake spawns. |
| 7 | Open microwave door | 04:29 | Hinged or sliding parts | Open the microwave door to be able to get the Cake | 6 | The door is opened, opening sound is playing. |
| 8 | Put an object on plate | 04:31 | Grab & throw | Take the cake out and put it on the plate. Other items can also be put on the plate at any time | 6 for the Good Cake but any object can be put at any time | Item rests on the plate |
| 9 | Ring the bell | 04:35 | Press / push button | Touch the bell with the hand | 8 | Bell moves down, ring sound plays. If there is no item that is Good Cake, or there is NOT ONLY Good Cake Item - error sound. If the item on a plate is ONLY Good Cake - complete sound, UI shows "Complete". The Good Cake gets served (disappears from the plate)|
| 10 | Repeat | 04:39 | Automatic | Put new items in the microwave | 2&7 | If there is an object in a microwave that has just been cooked (Good Cake or Bad Cake), you cannot press button to cook again. the previously cooked object needs to be taken out (Good Cake and Bad Cake are not counted as ingredients) |
| 11 | Reset | 05:02 | Button press | Touch the reset button | None (any time) | Button moves, click sound, whole scene returns to the start state |

### - Flow diagram:
```mermaid

flowchart TD
    S1["1. Open fridge door<br/>Opening sound"] --> S3
    S2["2. Open microwave door<br/>Opening sound"] --> S3
    S3["3. Put items in microwave<br/>Each item entering plays ingredient sound<br/>Items rest inside"] --> S4
    S4["4. Close microwave door<br/>Closing sound"] --> S5
    S5["5. Press the button<br/>Button moves, door locks"] --> D5{"Door closed,<br/>items inside,<br/>no old cake?"}
    D5 -->|No| E5["Error sound"]
    E5 -.->|Try again| S5
    D5 -->|Yes| S6["6. Wait for cooking 3s<br/>Material, sound, door locked"]
    S6 --> D6{"Correct<br/>ingredients?"}
    D6 -->|Yes| GC["Good Cake spawns<br/>Prepared sound"]
    D6 -->|No or missing| BC["Bad Cake spawns<br/>Prepared sound"]
    GC --> S7
    BC --> S7
    S7["7. Open microwave door<br/>Opening sound"] --> S8
    S8["8. Put object on plate<br/>Any item, any time"] --> D8{"Which object<br/>entered the plate?"}
    D8 -->|Good Cake| CS["Correct sound"]
    D8 -->|Anything else| ES["Error sound"]
    CS --> S9
    ES --> S9
    S9["9. Ring the bell<br/>Bell moves, ring sound"] --> D9{"ONLY Good Cake<br/>on the plate?"}
    D9 -->|No| E9["Error sound"]
    E9 -.->|Change the plate content| S8
    D9 -->|Yes| CMP["Complete sound<br/>UI shows Complete<br/>Good Cake served"]
    CMP --> S10["10. Repeat<br/>Take out old cake, new items"]
    S10 -.->|Next customer| S3

    R["11. Reset button<br/>Back to the start state"] -.->|Any time| S1

    classDef step fill:#E1F5EE,stroke:#0F6E56,color:#085041
    classDef decision fill:#F1EFE8,stroke:#5F5E5A,color:#444441
    classDef wrong fill:#FAECE7,stroke:#993C1D,color:#712B13
    classDef done fill:#EAF3DE,stroke:#3B6D11,color:#27500A
    class S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,GC,CS step
    class D5,D6,D8,D9,R decision
    class E5,E9,BC,ES wrong
    class CMP done

```

### - Wrong actions handled:

| Action | What happens |
|---|---|
| Button pressed with the microwave door open | Button moves, error sound, cooking does not start. |
| Button pressed with nothing inside the microwave | Button moves, error sound, cooking does not start. |
| Button pressed again while the microwave is working | Ignored, nothing changes. |
| Door grabbed while the microwave is working | The door is locked and cannot be opened until cooking is finished. |
| Ingredient missing (only Cookies and Butter, only one type, or no extra item) | The items disappear and a Bad Cake spawns. |
| Hands (tag Player) and cakes inside the microwave zone | Are not counted as ingredients. |
| Anything except the hand touches the microwave button, bell or reset button | Ignored, nothing happens. |
| NOT Good Cake is put on the plate | error sound (tag Player is ignored) |
| Bell rung with an empty plate | Ring sound, error sound, task not completed. |
| Bell rung with a Bad Cake, or Good Cake together with other items | Ring sound, error sound, task not completed. |
| Reset button touched at any time | Whole scene returns to the start state. The hand is read only once. |


### - Implementation (sequence controller + scripts):

| Script | Starts when | What it triggers |
|---|---|---|
| `M2_DoorHandle` | The handle is grabbed | Door rotates around the hinge. `Lock()` and `Unlock()` come from the microwave controller. The button reads `IsClosed` |
| `M2_MicrowaveContents` | An object enters or leaves the microwave zone (not Player) | Tracks the items and plays sounds. `Cook()` hides them and spawns a Good Cake (Cookies + Butter + extra) or a Bad Cake |
| `M2_MicrowaveButton` | A hand (tag Player) touches the button | Button moves. Door open or empty microwave: error sound. Otherwise the `onPressed` event |
| `M2_MicrowaveController` | The button's `onPressed` event | Locks the door, `contents.Cook()`, door material and microwave sound for 3s, prepared sound after 3s more, unlocks the door, `onCookingFinished` event |
| `M2_Plate` | An object enters or leaves the plate zone | Tracks the objects and plays sounds. `HasOnlyGoodCake()` is read by the bell |
| `M2_ServeBell` | A hand touches the bell | Bell moves, ring sound. Only a Good Cake: complete sound and `onServed` event. Otherwise: error sound and `onWrongServe` event |
| `M2_SequenceController` | `onPressed`, `onCookingFinished` and `onServed` events | Changes the step, calls `onTaskComplete`, then after the Restart Delay removes the cakes, clears the plate and goes back to the first step |
| `M2_ResetButton` | A hand touches the button (read once) | Click sound and `controller.ResetAll()`, which resets the door, button, microwave, items, plate and bell |

### - XR Interaction Toolkit setup (M2_Cake)

Unity 6, XR Interaction Toolkit 3.5.1

- **Rig:** `XR Interaction Manager` and `XR Origin (VR)` (Main Camera, `LeftHand`, `RightHand`, `Locomotion` with Move and Turn). `XR Interaction Simulator` is for testing without a headset.
- **Hands:** `LeftHand` and `RightHand` have XR Direct Interactor and a collider with tag `Player`. The models have `AnimationHandController` script with assigned `XRI Left/Right Interaction/Activate Value` and `XRI Left/Right Interaction/Select Value`
- **Microwave door:** `M2_DoorHandle` on `Door`. `HandleLogic` is the XR Grab Interactable, `HandleGuide` is the anchor it follows, `HandleVisuals` is only the model. Open and close sounds are set on the script.
- **Fridge door:** same `M2_DoorHandle` script on the fridge door, with angles -90 to 0 and its own sounds.
- **Microwave:** `Inside` has a trigger Box Collider and `M2_MicrowaveContents` (`CakeSpawn` is the cake spawn point). `Button` has a trigger collider, a kinematic Rigidbody and `M2_MicrowaveButton`. `M2_MicrowaveController` sits on the `Microwave` root.
- **Plate and bell:** `Plate` has a trigger collider and `M2_Plate`. `Bell` has a trigger collider, a kinematic Rigidbody and `M2_ServeBell`.
- **Food:** every object in `FoodObjects` has XR Grab Interactable, a Rigidbody, a collider, and sometimes tag (`Cookies`, `Butter` or any other). Throw on detach is ticked.
- **Cakes:** the cakes have XR Grab Interactable with Throw on detach unticked, a Rigidbody, and a collider Good Cake prefab has the tag `GoodCake`. Bad Cake prefab has no tag.
- **Reset:** `M2_ResetButton` has a trigger collider, a kinematic Rigidbody and the controller assigned.
- **Sequence:** `M2_SequenceController` has all references assigned. It connects itself to the events.
  
### - Differences from Job Simulator / known issues:
- Differences
1. The fridge has only one door instead of two.
2. There is no UI that shows which ingredients have to be put.
3. There is no waiter that would take away the plate. Instead, the cake disappears after the task has been completed.
4. You can only serve a good dish. In Job Simulator any dish can be served.
5. Bell always sits on the table but in Job Simulator it appears when there is something on the plate.

- Known Issues:
1. If the cake is served before the prepared sound, the bell still plays its sound, but the sequence only completes after cooking has finished.
2. The Good Cake prefab must have the tag GoodCake, and hands the tag Player. A wrong tag breaks the interaction.
3. Cooked items are hidden, not destroyed. Reset brings back only the items listed in the controller.

## M3: Cash register (StoreClerk)
###- Goal / end state: 
Scan the items, apply discount if needed, do checkout and receive money. End state is recognized when the money is put into the register and the drawer is pushed to be closed. Money spawns when product(s) are scanned and the lever is pulled.

### - Moment timestamp in reference video: 
1:21:56 - 1:22:48

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|---|---|---|---|---|---|
| 1 | Scan items | 7:47 | Grab & throw; Use a tool on an object | Grab a product and pass it through the scanner. Drop it in a bag | None | Beep sound, scanner turns red, name and price show on the register |
| 2 | Pick discount (optional step) | 8:13 | Press / push button; UI / screen in world | Touch a discount button with the hand by pushing it | 1 | Button moves, click sound, discount name shows. Before a scan: error sound |
| 3 | Pull the lever | 8:23 | Lever, knob & dial | Grab the lever and pull it down a little | 1 | Lever drops to 90° and then snaps back, pull sound, final total shows, cash drawer opens |
| 4 | Put money in drawer | 8:29 | Grab & throw; Socket / place | Grab the received money and drop it in the cash drawer | 3 | Money snaps into place, money sound |
| 5 | Push drawer closed | 8:34 | Hinged or sliding parts | Push the drawer front with the hand | 4 | Drawer snaps back, close sound. Without new money: error sound, drawer stays open |
| 6 | Task complete | 8:34 | UI / screen in world | None | 5 | Complete sound, register UI clears |
| 7 | Repeat | - | - | Continue scanning a new product | 6 | Register is empty and ready, the sequence goes back to step 1 |
| 8 | Reset | 8:45 | Press / push button | Touch the reset button | None (any time) | Button moves, click sound, whole scene returns to the start state |

### - Flow diagram:

```mermaid
flowchart TD
    A[Scan items<br/>Beep, red material, price] --> B[Pick discount - optional<br/>Click sound, discount shows]
    B --> C[Pull the lever<br/>Total shows, drawer opens]
    C --> D[Put money in drawer<br/>Money spawns, snaps, sound]
    D --> E[Push drawer closed<br/>Needs new money inside]
    E --> F[Task complete<br/>Sound, register clears]
    F -.->|Next order| A

    A -.- W1[Scan after discount<br/>Discount clears]
    B -.- W2[Discount before scan<br/>Error sound]
    C -.- W3[Lever without scan<br/>Drawer opens, no money]
    E -.- W4[Close without money<br/>Error sound, stays open]

    R[Reset button<br/>Back to the start state] -.-> A

    classDef step fill:#E1F5EE,stroke:#0F6E56,color:#085041
    classDef wrong fill:#FAECE7,stroke:#993C1D,color:#712B13
    classDef reset fill:#F1EFE8,stroke:#5F5E5A,color:#444441
    class A,B,C,D,E,F step
    class W1,W2,W3,W4 wrong
    class R reset
```
  
### - Wrong actions handled:

  | Action | What happens |
  |---|---|
  |  Discount button pressed before anything is scanned (or after checkout) | Button moves, error sound, nothing changes. |
  |  Scanning after a discount was chosen: the discount clears, so the UI never overlaps. | The player picks it again. |
  |  Money and hands (tags Money, Player) pass through the scanner | Are not getting scanned |
  |  Lever pulled with nothing scanned | The drawer opens, but no checkout and no money. |
  |  Drawer pushed closed while an order is waiting for money | Error sound, drawer stays open. |
  |  Old money left in the drawer does not count | Each order needs new money. |

### - Implementation (sequence controller + scripts):

| Script | Starts when | What it triggers |
|---|---|---|
| `M3_Scanner` | An object with a Rigidbody enters the scan zone (not Money or Player) | `register.AddItem()`, beep sound, indicator material for 0.5s |
| `M3_CashRegister` | Called by the scanner, buttons, lever and drawer | `onItemScanned` event (the sequence controller listens), `onDiscountSelected` event, updates the UI texts |
| `M3_DiscountButton` | A hand (tag Player) touches the button | `register.SelectDiscount()`, then click sound if accepted or error sound if not |
| `M3_Lever` | Pulled past the Trigger Angle | Pull sound. With scanned items: `register.Checkout()` and the `onCheckout` event. Every time: the `onPulledDown` event |
| `M3_MoneySpawner` | The lever's `onCheckout` event (set in the Inspector) | Spawns the money, receive sound |
| `M3_CashDrawer` | `Open()` from the lever's `onPulledDown`, `TryCloseByHand()` from the push zone | Open sound and `onOpened`. On close: close sound, then if the task is done, complete sound, `register.ResetRegister()` and `onClosedWithMoney`. If no new money: error sound |
| `M3_DrawerPushZone` | A hand touches the zone | `drawer.TryCloseByHand()` |
| `M3_DrawerMoneyZone` | Money is inside the zone and let go | Money snaps in, money sound, `onMoneyPut` event |
| `M3_SequenceController` | The 4 events: `onItemScanned`, `onCheckout`, `onMoneyPut`, `onClosedWithMoney` | Changes the step, calls `onTaskComplete`, then goes back to the first step after the Restart Delay |
| `M3_ResetButton` | A hand touches the button | Click sound and `controller.ResetAll()`, which resets the lever, drawer, money, register and products |
| `M3_Product` | Nothing, it only holds data | The register reads its name and price |

Every step has visual + audio feedback. The tunable values (angles, distances, times, discount percent) are serialized fields.

### - XR Interaction Toolkit setup (M3)

Unity 6, XR Interaction Toolkit 3.5.1

- **Rig:** `XR Interaction Manager` and `XR Origin (VR)` (Main Camera, `LeftHand`, `RightHand`, `Locomotion` with Move and Turn). `XR Interaction Simulator` is for testing without a headset.
- **Hands:** `LeftHand` and `RightHand` have XR Direct Interactor and a collider with tag `Player`. The models have `AnimationHandController` script with assigned `XRI Left/Right Interaction/Activate Value` and `XRI Left/Right Interaction/Select Value`.
- **Products:** every scannable object has XR Grab Interactable, a Rigidbody and a collider. Throw on detach is ticked. `M3_Product` is optional, for a custom name and price. Without it the register gives a random price per tag or name.
- **Scanner:** `ScanZone` has a trigger Box Collider and `M3_Scanner`. The register, the indicator parts, the scan material and the beep sound are assigned. Objects with tag `Money` or `Player` are not scanned.
- **Register:** `M3_CashRegister` has three TextMeshPro texts assigned (item, discount, total).
- **Discount buttons:** each of the 4 buttons has a trigger collider, a kinematic Rigidbody and `M3_DiscountButton`, with its own percent and name. A negative percent is a bad discount.
- **Lever:** `M3_Lever` on the lever object, with the pivot set by Hinge Local and the Rotation Axis. The handle is an XR Grab Interactable that is not a child of the lever. The `HandleAnchor` is an empty child of the lever. **On Pulled Down** calls the drawer's `Open()`. **On Checkout** calls the money spawner's `Spawn()`.
- **Cash drawer:** `M3_CashDrawer` on the moving part, which is a child of the register. `MoneyZone` has a trigger Box Collider and `M3_DrawerMoneyZone`, with a `SnapPoint` where the money lies. `PushZone` has a trigger collider, a kinematic Rigidbody and `M3_DrawerPushZone`.
- **Money:** the prefab has the tag `Money`, XR Grab Interactable, a Rigidbody and a collider.
- **Money spawner:** `M3_MoneySpawner` on an empty object, with a spawn point outside the drawer.
- **Reset:** `M3_ResetButton` has a trigger collider, a kinematic Rigidbody and the controller assigned.
- **Sequence:** `M3_SequenceController` has all references assigned and the products added to its list. It connects itself to the events.
- **Tags:** `Player`, `Money`.

- Differences from Job Simulator / known issues:

Differences:
1. Prices are random per tag or object name, not fixed per product. I assume that every object in Job simulator was assigned a price but I have considered it too time consuming to assign prices for all RigidBody objects. The items of the same category get the same price. For the Items where i wanted a specific price - there is an optional script M3_Product.
2. There is no customer to give the objects to. The bag is not being taken away either.
3. Money is spawned by the lever, since there is no customer that gives the money after receiving the bag.
The sequence controller only tracks the steps. It does not block the interactions, so each script enforces its own rules (for example, the drawer checks for new money itself).
Reset destroys every object with the tag Money, and only the products listed in the controller go back to their start position.
Hand detection depends on the Player tag, and money on the Money tag. A wrong tag breaks the interaction.

Known Issues:
1. Prices may seem too random or not balanced since they are assigned randomly
2. There is no tracking zone of what objects are put in the bag. So when the action is reset, the objects are still in the bag. They don't get destroyed. It is done like this since there is no action for the bag to be picked up by the customer (since there is no customer).

## Interaction types used
M1: [5] · M2: [4] · M3: [7] · Total distinct: [10]

## Third-party assets and AI use
-Unity XR Interaction Toolkit 3.5.1 samples (Starter Assets, Hands Interaction Demo) 

-Refrigerator model: https://assetstore.unity.com/packages/3d/props/interior/lowpoly-kitchen-starter-pack-407614 

-Sound Effects: https://pixabay.com 

-Cookies Box Texture: https://www.drawingskill.com/art/137329

-Animated Hands.unitypackage: provided during VR Development class (was not able to find the original asset)

-All other object, environment, objects, prefabs, etc were made using Unity's default assets and primitives

AI use: Claude (Anthropic) was used as a coding assistant. It was used in all of the scripts (clean ups, debugging, writing), gave step-by-step Unity setup guidance, made Flow diagrams as a mermaid block, and assisted with README writing format. Guthub Copilot was automatically giving comments when pushing to the main branch.
