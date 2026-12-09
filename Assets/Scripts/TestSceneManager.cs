/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Nintendo Wii Remote Demo
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. C# / Unity Wii Remote API by Adrian Biagioli (Flafla2)) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WiimoteApi;

/// <summary>
/// Singleton manager for the Wiimote test scene.
/// Handles mode switching and UI.
/// 
/// Author: Vasilije Bursac
/// </summary>
public class TestSceneManager : Singleton<TestSceneManager>
{
    public enum TestMode { Button, Acceleration, WMP, Nunchuck, Shake, Twist, Pointer }
    public enum ControllerOrientation { Vertical, Horizontal }

    [Header("Settings")]
    [SerializeField] private TestMode startingTestMode = (TestMode)Enum.GetValues(typeof(TestMode)).GetValue(0);
    [SerializeField] private ControllerOrientation startingControllerOrientation = ControllerOrientation.Vertical;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI wiimoteConnectionStatusText;
    [SerializeField] private TextMeshProUGUI activeTestModeText;
    [SerializeField] private TextMeshProUGUI instructionsText;
    [SerializeField] private UnityEngine.UI.Button previousModeButton;
    [SerializeField] private UnityEngine.UI.Button nextModeButton;

    [Header("Keyboard Controls")]
    [SerializeField] private KeyCode previousModeKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode nextModeKey = KeyCode.RightArrow;

    [Header("Wiimote Controls")]
    [Tooltip("Allow switching test modes using Wiimote buttons.")]
    [SerializeField] private bool enableWiimoteModeSwitching = true;
    [SerializeField] private Button previousModeWiimoteButton = Button.Left;
    [SerializeField] private Button nextModeWiimoteButton = Button.Right;

    private Dictionary<TestMode, string> modeInstructions;

    public TestMode ActiveTestMode { get; private set; }
    public ControllerOrientation CurrentControllerOrientation { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        InitializeInstructions();
        AssignHandlersToUIButtons();

        CurrentControllerOrientation = startingControllerOrientation;
        SetTestMode(startingTestMode);
    }

    private void AssignHandlersToUIButtons()
    {
        if (nextModeButton != null)
            nextModeButton.onClick.AddListener(() => CycleMode(1));

        if (previousModeButton != null)
            previousModeButton.onClick.AddListener(() => CycleMode(-1));
    }

    // Unsubscribe from button events to prevent memory leaks and errors
    // when the object is destroyed but listeners still reference it.
    private void OnDestroy()
    {
        // Note: RemoveAllListeners() removes all listeners, including any added elsewhere (like from Inspector).
        // If that's a concern, store the action reference (e.g., private UnityAction nextModeAction;) and use RemoveListener() instead.
        if (nextModeButton != null)
            nextModeButton.onClick.RemoveAllListeners();

        if (previousModeButton != null)
            previousModeButton.onClick.RemoveAllListeners();
    }

    private void InitializeInstructions()
    {
        modeInstructions = new Dictionary<TestMode, string>
        {
            {
                TestMode.Button,
                "<b>Button Mode</b>\n\n" +
                "Press <b>B</b> to make the cube jump.\n\n" +
                "Simple button input test."
            },
            {
                TestMode.Acceleration,
                "<b>Acceleration Mode</b>\n\n" +
                "Tilt the Wiimote to move the cube.\n\n" +
                "Uses accelerometer data for movement. Default Wiimote orientation is vertical."
            },
            {
                TestMode.WMP,
                "<b>Wii Motion Plus Mode</b>\n\n" +
                "Move the Wiimote to control velocity.\n\n" +
                "Requires Wii Motion Plus attachment."
            },
            {
                TestMode.Nunchuck,
                "<b>Nunchuck Mode</b>\n\n" +
                "Use the <b>analog stick</b> to move the cube.\n\n" +
                "Requires Nunchuck attachment."
            },
            {
                TestMode.Shake,
                "<b>Shake Mode</b>\n\n" +
                "<b>Shake</b> the Wiimote to make the cube jump and spin.\n\n" +
                "Has a short cooldown between shakes."
            },
            {
                TestMode.Twist,
                "<b>Twist Mode</b>\n\n" +
                "<b>Twist</b> the Wiimote to make the cube jump and spin.\n\n" +
                "Has a short cooldown between twists."
            },
            {
                TestMode.Pointer,
                "<b>Pointer Mode</b>\n\n" +
                "Point at the cube and hold <b>A + B</b> to grab it.\n\n" +
                "Drag the cube around with the IR pointer."
            }
        };
    }

    // Update is called once per frame
    void Update()
    {
        UpdateWiimoteConnectionStatus();
        ReadInput();
    }

    private void UpdateWiimoteConnectionStatus()
    {
        if (wiimoteConnectionStatusText == null) 
        {
            return;
        }

        bool connected = WiimoteManager.HasWiimote();
        wiimoteConnectionStatusText.text = connected ? "● Wiimote Connected" : "● Wiimote Not Connected";
        wiimoteConnectionStatusText.color = connected ? Color.green : Color.red;
    }

    /// <summary>
    /// Same as ReadInput() + CycleMode(), but written more explicitly (step-by-step) for clarity.
    /// Kept for student reference to show the logic before refactoring.
    /// </summary>
    private void ReadInput_Unrefactored()
    {
        if (Input.GetKeyDown(nextModeKey))
        {
            //if (testMode == TestMode.Pointer)
            //    testMode = 0;
            //else
            //    testMode++; 

            if (ActiveTestMode == (TestMode)Enum.GetValues(typeof(TestMode)).GetValue(Enum.GetValues(typeof(TestMode)).Length - 1))
                ActiveTestMode = (TestMode)Enum.GetValues(typeof(TestMode)).GetValue(0);
            else
                ActiveTestMode++;

            SetTestMode(ActiveTestMode);
        }
        else if (Input.GetKeyDown(previousModeKey))
        {
            if (ActiveTestMode == (TestMode)Enum.GetValues(typeof(TestMode)).GetValue(0))
                ActiveTestMode = (TestMode)Enum.GetValues(typeof(TestMode)).GetValue(Enum.GetValues(typeof(TestMode)).Length - 1);
            else
                ActiveTestMode--;

            SetTestMode(ActiveTestMode);
        }
    }

    // These Keyboard (and Wiimote) Inputs control the Testing Scene (testing mode, etc.)
    private void ReadInput()
    {
        if (Input.GetKeyDown(nextModeKey))
        {
            CycleMode(1);
        }
        else if (Input.GetKeyDown(previousModeKey))
        {
            CycleMode(-1);
        }

        if (enableWiimoteModeSwitching && InputManager.wiimote != null)
        {
            if (InputManager.inputs.GetWiimoteButtonDown(nextModeWiimoteButton))
            {
                CycleMode(1);
            }
            else if (InputManager.inputs.GetWiimoteButtonDown(previousModeWiimoteButton))
            {
                CycleMode(-1);
            }
        }
    }

    private void CycleMode(int direction)
    {
        int modeCount = Enum.GetValues(typeof(TestMode)).Length;

        // Cycles through enum values and wraps around.
        // Example 1: There is 7 modes (0-6) and current mode is 0:
        /*
        direction = -1 (going back)
        (0 + (-1) + 7) % 7 = 6 % 7 = 6 - wraps to last mode
        */
        // Example 2: There is 7 modes (0-6) and current mode is 6:
        /*
        direction = 1 (going forward)
        (6 + 1 + 7) % 7 = 14 % 7 = 0 - wraps to first mode
        */

        // The + modeCount is there to handle negative numbers, since -1 % 7 in C# gives -1, not 6.
        // Adding modeCount first ensures it's always positive before the modulo.
        int newIndex = ((int)ActiveTestMode + direction + modeCount) % modeCount;

        TestMode newTestMode = (TestMode)newIndex;

        SetTestMode(newTestMode);
    }

    private void SetTestMode(TestMode newMode)
    {
        //if (ActiveTestMode == newMode)
        //    return;

        ActiveTestMode = newMode;
        Debug.Log($"<color=green>Test mode set to:</color> {ActiveTestMode}");
        UpdateModeUI();
    }

    private void UpdateModeUI()
    {
        if (activeTestModeText != null)
        {
            //activeTestModeText.text = $"Active Mode: {ActiveTestMode}";
            activeTestModeText.text = $"{ActiveTestMode}";
        }

        if (instructionsText != null && modeInstructions.TryGetValue(ActiveTestMode, out string instructions))
        {
            instructionsText.text = instructions;
        }
    }
}
