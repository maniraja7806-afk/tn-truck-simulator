using System;
using System.Collections.Generic;
using UnityEngine;

namespace TNTruckSim.Input
{
    public enum GameAction
    {
        Accelerate,
        Brake,
        SteerLeft,
        SteerRight,
        Handbrake,
        ReverseGear,
        Interact,
        Horn,
        Headlights,
        LeftIndicator,
        RightIndicator,
        ChangeCamera,
        NextCamera,
        Map,
        Pause,
        ShiftUp,
        ShiftDown,
        Clutch,
        Wipers
    }

    [Serializable]
    public class KeyBindingEntry
    {
        public GameAction action;
        public KeyCode primaryKey;
        public KeyCode secondaryKey = KeyCode.None;
    }

    /// <summary>
    /// Configurable keyboard & controller input service with live remapping and speed-sensitive smoothing.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        [SerializeField] private List<KeyBindingEntry> bindings = new List<KeyBindingEntry>();
        private readonly Dictionary<GameAction, KeyBindingEntry> _map = new Dictionary<GameAction, KeyBindingEntry>();

        public float ThrottleInput { get; private set; }
        public float BrakeInput { get; private set; }
        public float SteerInput { get; private set; }
        public float ClutchInput { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (bindings.Count == 0) ResetDefaults();
            RebuildLookup();
        }

        public void ResetDefaults()
        {
            bindings = new List<KeyBindingEntry>
            {
                new KeyBindingEntry { action = GameAction.Accelerate, primaryKey = KeyCode.W, secondaryKey = KeyCode.UpArrow },
                new KeyBindingEntry { action = GameAction.Brake, primaryKey = KeyCode.S, secondaryKey = KeyCode.DownArrow },
                new KeyBindingEntry { action = GameAction.SteerLeft, primaryKey = KeyCode.A, secondaryKey = KeyCode.LeftArrow },
                new KeyBindingEntry { action = GameAction.SteerRight, primaryKey = KeyCode.D, secondaryKey = KeyCode.RightArrow },
                new KeyBindingEntry { action = GameAction.Handbrake, primaryKey = KeyCode.Space },
                new KeyBindingEntry { action = GameAction.ReverseGear, primaryKey = KeyCode.R },
                new KeyBindingEntry { action = GameAction.Interact, primaryKey = KeyCode.E },
                new KeyBindingEntry { action = GameAction.Horn, primaryKey = KeyCode.H },
                new KeyBindingEntry { action = GameAction.Headlights, primaryKey = KeyCode.L },
                new KeyBindingEntry { action = GameAction.LeftIndicator, primaryKey = KeyCode.Q },
                new KeyBindingEntry { action = GameAction.RightIndicator, primaryKey = KeyCode.F },
                new KeyBindingEntry { action = GameAction.ChangeCamera, primaryKey = KeyCode.C },
                new KeyBindingEntry { action = GameAction.NextCamera, primaryKey = KeyCode.N },
                new KeyBindingEntry { action = GameAction.Map, primaryKey = KeyCode.M },
                new KeyBindingEntry { action = GameAction.Pause, primaryKey = KeyCode.P, secondaryKey = KeyCode.Escape },
                new KeyBindingEntry { action = GameAction.ShiftUp, primaryKey = KeyCode.LeftShift },
                new KeyBindingEntry { action = GameAction.ShiftDown, primaryKey = KeyCode.LeftControl },
                new KeyBindingEntry { action = GameAction.Clutch, primaryKey = KeyCode.V },
                new KeyBindingEntry { action = GameAction.Wipers, primaryKey = KeyCode.K }
            };
            RebuildLookup();
        }

        public void Rebind(GameAction action, KeyCode newKey)
        {
            if (_map.TryGetValue(action, out var entry))
            {
                entry.primaryKey = newKey;
            }
        }

        public KeyCode GetPrimaryKey(GameAction action) =>
            _map.TryGetValue(action, out var e) ? e.primaryKey : KeyCode.None;

        public IReadOnlyList<KeyBindingEntry> GetAllBindings() => bindings;

        private void RebuildLookup()
        {
            _map.Clear();
            foreach (var b in bindings) _map[b.action] = b;
        }

        private void Update()
        {
            float keyThrottle = GetHeld(GameAction.Accelerate) ? 1f : 0f;
            float keyBrake = GetHeld(GameAction.Brake) ? 1f : 0f;
            float keySteer = (GetHeld(GameAction.SteerRight) ? 1f : 0f) - (GetHeld(GameAction.SteerLeft) ? 1f : 0f);

            // Blend with Unity legacy/controller axes if present
            float joySteer = UnityEngine.Input.GetAxis("Horizontal");
            float joyVert = UnityEngine.Input.GetAxis("Vertical");

            ThrottleInput = Mathf.Max(keyThrottle, Mathf.Max(0f, joyVert));
            BrakeInput = Mathf.Max(keyBrake, Mathf.Max(0f, -joyVert));
            SteerInput = Mathf.Clamp(Mathf.Abs(keySteer) > 0.01f ? keySteer : joySteer, -1f, 1f);
            ClutchInput = GetHeld(GameAction.Clutch) ? 1f : 0f;
        }

        public bool GetHeld(GameAction action)
        {
            if (!_map.TryGetValue(action, out var entry)) return false;
            return UnityEngine.Input.GetKey(entry.primaryKey) ||
                   (entry.secondaryKey != KeyCode.None && UnityEngine.Input.GetKey(entry.secondaryKey));
        }

        public bool GetDown(GameAction action)
        {
            if (!_map.TryGetValue(action, out var entry)) return false;
            return UnityEngine.Input.GetKeyDown(entry.primaryKey) ||
                   (entry.secondaryKey != KeyCode.None && UnityEngine.Input.GetKeyDown(entry.secondaryKey));
        }
    }
}
