# VRP A1: Job Simulator Interaction Moments
Student: Miroslava Mikhaylova, 20240139

Unity version: 6.3.7

Video: [link or Video/filename.mp4]

Video chapters: M1 00:00 · M2 mm:ss · M3 mm:ss

## How to test
1. Open UnityProject/ in Unity 6.3.7
2. Open (to test Moment 1)Assets/_Project/Scenes/M1_Coffee.unity, (to test Moment 2)Assets/_Project/Scenes/M2_Cake.unity, (to test Moment 3)Assets/_Project/Scenes/M2_CashRegister.unity

To test on laptop in Unity:
3. Press Play (XR Device Simulator is in the scene)
4. Controls: [keys or controller buttons needed]

To test with VR glasses in Unity:
3. Press Play (XR Device Simulator is in the scene)
5. Controls: [keys or controller buttons needed]

6. Reset: [how to restart the moment]

## M1: <Moment name> (<Job>)
- Goal / end state:
- Moment timestamp in reference video: mm:ss–mm:ss
| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | ------|-----------|------------------|--------------|----------|----------|
- Flow diagram:

- 
- Wrong actions handled:
- Implementation (sequence controller + scripts):
- Differences from Job Simulator / known issues:

- ## M2: Make a cake (Gourmet chef)
- Goal / end state:

- Moment timestamp in reference video: mm:ss–mm:ss

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|---|---|---|---|---|---|
| 1 | Open fridge door | | Hinged or sliding parts | Open the fridge door to be able to take out the ingredients | None | The door is opened, opening sound is playing |
| 2 | Open microwave door | | Hinged or sliding parts | Open the microwave door to be able to put the ingredients | None | The door is opened, opening sound is playing |
| 3 | Put items in microwave | | Grab & throw | Grab Cookies, Butter and an extra item and put them inside | 1&2 | Items rest inside the microwave (when the door is closed, preparing sound, when not inside-error sound) |
| 4 | Close the microwave door | | Hinged or sliding parts | Grab the door handle and push the door closed | None | Door gets closed, closing sound plays |
| 5 | Press the button | | Press / push button | Push the microwave button with the hand | 3&4 | Button moves, door locks, door material changes, microwave sound. Door open or nothing inside: error sound |
| 6 | Wait for cooking | | Combine / transform | Wait 3 seconds for the items to disappear and the cake to be made | 3&5 | Material returns after 3s, prepared sound plays after 3 seconds. While waiting, microwave door cannot be opened. If correct ingredients were used - Good Cake spawns. If the wrong ingredients were used or at least one ingredient is missing - Bad Cake spawns. |
| 7 | Open microwave door | | Hinged or sliding parts | Open the microwave door to be able to get the Cake | 6 | The door is opened, opening sound is playing. |
| 8 | Put an object on plate | | Grab & throw | Take the cake out and put it on the plate. Other items can also be put on the plate at any time | 6 for the Good Cake but any object can be put at any time | Item rests on the plate |
| 9 | Ring the bell | | Press / push button | Touch the bell with the hand | 8 | Bell moves down, ring sound plays. If there is no item that is Good Cake, or there is NOT ONLY Good Cake Item - error sound. If the item on a plate is ONLY Good Cake - complete sound, UI shows "Complete". The Good Cake gets served (disappears from the plate) |
| 10 | Repeat | | Automatic | Put new items in the microwave | 2&7 | If there is an object in a microwave that has just been cooked, you cannot press button to cook again. the previously cooked object needs to be taken out |
| 11 | Reset | | Button press | Touch the reset button | None (any time) | Button moves, click sound, whole scene returns to the start state |

- Flow diagram:
```mermaid
flowchart TD
    S1["1. Open fridge door<br/>Opening sound"] --> S3
    S2["2. Open microwave door<br/>Opening sound"] --> S3
    S3["3. Put items in microwave<br/>Items rest inside"] --> S4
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
    S8["8. Put object on plate<br/>Any item, any time"] --> S9
    S9["9. Ring the bell<br/>Bell moves, ring sound"] --> D9{"ONLY Good Cake<br/>on the plate?"}
    D9 -->|No| E9["Error sound"]
    E9 -.->|Fix the plate| S8
    D9 -->|Yes| CMP["Complete sound<br/>UI shows Complete<br/>Good Cake served"]
    CMP --> S10["10. Repeat<br/>Take out old cake, new items"]
    S10 -.->|Next customer| S3

    R["11. Reset button<br/>Back to the start state"] -.->|Any time| S1

    classDef step fill:#E1F5EE,stroke:#0F6E56,color:#085041
    classDef decision fill:#F1EFE8,stroke:#5F5E5A,color:#444441
    classDef wrong fill:#FAECE7,stroke:#993C1D,color:#712B13
    classDef done fill:#EAF3DE,stroke:#3B6D11,color:#27500A
    class S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,GC step
    class D5,D6,D9,R decision
    class E5,E9,BC wrong
    class CMP done
```

- Wrong actions handled:
- Implementation (sequence controller + scripts):
- Differences from Job Simulator / known issues:

## M3: Scanning Items (StoreClerk)
- Goal / end state: Scan the items, apply discount if needed, do checkout and receive money. End state is recognized when the money is put into the register and the drawer is pushed to be closed. Money spawns when product(s) are scanned and the lever is pulled.

- Moment timestamp in reference video: 1:21:56 - 1:22:48

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|---|---|---|---|---|---|
| 1 | Scan items | | Grab & throw; Use a tool on an object | Grab a product and pass it through the scanner. Drop it in a bag | None | Beep sound, scanner turns red, name and price show on the register |
| 2 | Pick discount (optional step) | | Press / push button; UI / screen in world | Touch a discount button with the hand by pushing it | 1 | Button moves, click sound, discount name shows. Before a scan: error sound |
| 3 | Pull the lever | | Lever, knob & dial | Grab the lever and pull it down a little | 1 | Lever drops to 90° and then snaps back, pull sound, final total shows, cash drawer opens |
| 4 | Put money in drawer | | Grab & throw; Socket / place | Grab the received money and drop it in the cash drawer | 3 | Money snaps into place, money sound |
| 5 | Push drawer closed | | Hinged or sliding parts | Push the drawer front with the hand | 4 | Drawer snaps back, close sound. Without new money: error sound, drawer stays open |
| 6 | Task complete | | UI / screen in world | None | 5 | Complete sound, register UI clears |
| 7 | Repeat | | - | Continue scanning a new product | 6 | Register is empty and ready, the sequence goes back to step 1 |
| 8 | Reset | | Press / push button | Touch the reset button | None (any time) | Button moves, click sound, whole scene returns to the start state |

- Flow diagram:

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
  
- Wrong actions handled:

  | Action | What happens |
  |---|---|
  |  Discount button pressed before anything is scanned (or after checkout) | Button moves, error sound, nothing changes. |
  |  Scanning after a discount was chosen: the discount clears, so the UI never overlaps. | The player picks it again. |
  |  Money and hands (tags Money, Player) pass through the scanner | Are not getting scanned |
  |  Lever pulled with nothing scanned | The drawer opens, but no checkout and no money. |
  |  Drawer pushed closed while an order is waiting for money | Error sound, drawer stays open. |
  |  Old money left in the drawer does not count | Each order needs new money. |

- Implementation (sequence controller + scripts):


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
M1: [...] · M2: [4] · M3: [7] · Total distinct: [10]

## Third-party assets and AI use
-Unity XR Interaction Toolkit 3.5.1 samples (Starter Assets, Hands Interaction Demo) 

-Refrigerator model: https://assetstore.unity.com/packages/3d/props/interior/lowpoly-kitchen-starter-pack-407614 

-Sound Effects: https://pixabay.com 

-Cookies Box Texture: https://www.drawingskill.com/art/137329

-Animated Hands.unitypackage: provided during VR Development class (was not able to find the original asset)

-All other object, environment, objects, prefabs, etc were made using Unity's default assets and primitives

AI use: Claude (Anthropic) was used as a coding assistant. It was used in all of the scripts (clean ups, debugging, writing), gave step-by-step Unity setup guidance, made Flow diagrams as a mermaid block, and assisted with README writing format.
