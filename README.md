# VRP A1: Job Simulator Interaction Moments
Student: Miroslava Mikhaylova, 20240139

Unity version: 6.3.7

Video: [link or Video/filename.mp4]

Video chapters: M1 00:00 · M2 mm:ss · M3 mm:ss

## How to test
1. Open UnityProject/ in Unity 6.3.7
2. Open Assets/_Project/Scenes/M1_Coffee.unity
3. Press Play (XR Device Simulator is in the scene) / or build to Quest
4. Controls: [keys or controller buttons needed]
5. Reset: [how to restart the moment]

## M1: <Moment name> (<Job>)
- Goal / end state:
- Moment timestamp in reference video: mm:ss–mm:ss
| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | ------|-----------|------------------|--------------|----------|----------|
- Flow diagram: [image in Docs/ or Mermaid block]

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

Teal is the player steps, coral is the wrong actions, and gray is the reset. You can paste it into any Mermaid viewer, such as mermaid.live, or into a README on GitHub.

Teal is the player steps, coral is the wrong actions, and gray is the reset. You can paste it into any Mermaid viewer, such as mermaid.live, or into a README on GitHub.
- 
- Wrong actions handled:
- Implementation (sequence controller + scripts):
- Differences from Job Simulator / known issues:

- ## M2: <Moment name> (<Job>)
(same fields)

## M3: <Moment name> (<Job>)
(same fields)

## Interaction types used
M1: [...] · M2: [...] · M3: [...] · Total distinct: [n]

## Third-party assets and AI use
- [asset/tool, source, what for]
