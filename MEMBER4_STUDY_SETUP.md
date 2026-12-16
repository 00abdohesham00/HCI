# Member 4 — Prototype implementation and experiment coordination

## What this contribution provides
- A Unity dialogue controller for the two scripted conditions.
- A fixed-condition study mode (Version A or Version B is selected in the Inspector; switching is hidden by default to avoid condition contamination).
- Existing two-choice UI is reused: `ChoiceButton1`, `ChoiceButton2`, `RobotSpeechBubble`, `Robot`, and optional `RestartButton`.
- Robot expression sprites are assigned through the Inspector.
- Anonymous local CSV event logging records condition, event, elapsed time, dialogue node, and selected choice. It does not request names, emails, or student IDs.
- Version A remains the deliberately less appropriate baseline; Version B avoids claiming certainty about the participant's emotion, respects refusal, and offers incremental help.

## Unity integration
1. Restore the project folder layout first: scripts belong under `Assets/Scripts/`; scene belongs under `Assets/Scenes/`; package files belong under `Packages/`; settings belong under `ProjectSettings/`.
2. In Unity 2022.3, allow scripts to compile.
3. Open `Assets/Scenes/MainScene.unity`.
4. Select the `GameManager` object. Add `Member4InteractionController` and `StudySessionLogger` (the controller also adds the logger automatically if absent).
5. Assign the neutral, confused, and supportive sprites to the controller fields.
6. Set `Start With Version B` for the improved-condition build. For the baseline build, set it false. Keep `Allow Condition Switching` false for participant sessions.
7. Ensure the Canvas has an EventSystem and the named buttons exist. The controller uses the exact object names above.
8. Add the scene to File > Build Settings > Scenes In Build if a standalone build is required.

## Running a controlled study
- Use between-subjects allocation: each participant sees only one condition. Randomly assign participants to A or B before they start; do not let them switch during a session.
- Keep the scenario, task instructions, device, room, facilitator wording, and time limit identical across conditions.
- Give a neutral instruction: "Imagine you are Lina completing the lab data-analysis assignment. Interact with the assistant as you naturally would."
- Do not coach participants toward a preferred answer. Offer the same help with navigation in both conditions.
- After interaction, administer the approved questionnaires in the same order: IPQ, Social Presence, then UEQ-S (use the exact versions and scoring instructions approved by the course team).
- Store questionnaire responses separately from interaction logs. Use anonymous participant codes only if approved; never put names or student IDs in the CSV.
- Export logs from Unity's persistent data folder: `Application.persistentDataPath/StudyLogs`. In the Editor this is platform-specific; use `Application.persistentDataPath` in a Debug.Log or inspect the Console message at session start.
- Obtain informed consent, explain voluntary participation and withdrawal, and follow the course's ethics/privacy instructions.

## Data interpretation and limitations
- The prototype uses pre-scripted dialogue. It does not perform live emotion recognition and does not call a real AI service.
- CSV interaction logs are descriptive behavioural traces, not proof of emotion or comfort.
- Do not fabricate participant counts, questionnaire results, statistical significance, or conclusions. Report only collected data.
- Do not change the dialogue or study procedure between participants after data collection begins. If a fix is necessary, document it and restart/segment the study as instructed by the supervisor.

## Verification checklist
- [ ] Scene opens without missing script references.
- [ ] GameManager has the controller.
- [ ] All three expression sprites are assigned.
- [ ] Both choice buttons display the correct labels and transitions.
- [ ] Version A can be run from a build configured for A.
- [ ] Version B can be run from a build configured for B.
- [ ] Condition switching is disabled for participant runs.
- [ ] Restart creates a new CSV session file.
- [ ] CSV contains session_started, choice_selected, node_displayed, and session_ended events.
- [ ] End-of-dialogue hides both choice buttons.
- [ ] IPQ, Social Presence, and UEQ-S are administered consistently after the interaction.

## Honest status
These files are committed as source and setup guidance. The complete Unity folder tree, sprite binaries, scene wiring, Unity compilation, and in-Editor play test still need to be verified on the full local project. Do not describe those checks as passed until performed in Unity.
