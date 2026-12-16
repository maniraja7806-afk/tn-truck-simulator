// Lightweight UnityEngine / UnityEditor stub definitions used ONLY by Tests/ to verify
// that all Assets/Scripts/**/*.cs files parse and type-check cleanly under Roslyn csc.exe.
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object { public string name; public static void Destroy(Object o) {} public static T Instantiate<T>(T p, Vector3 pos, Quaternion rot, Transform parent) where T : Object => p; public static GameObject Instantiate(GameObject p, Vector3 pos, Quaternion rot, Transform parent) => p; public static T FindFirstObjectByType<T>() where T : Object => null; }
    public class Component : Object { public GameObject gameObject; public Transform transform; public string tag; public T GetComponent<T>() where T : class => default; public bool CompareTag(string t) => false; }
    public class Behaviour : Component { public bool enabled; }
    public class MonoBehaviour : Behaviour { public Coroutine StartCoroutine(IEnumerator r) => null; public Coroutine StartCoroutine(string m) => null; public void StopCoroutine(string m) {} public static void DontDestroyOnLoad(Object o) {} }
    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject => default; }
    public class CreateAssetMenuAttribute : Attribute { public string fileName; public string menuName; }
    public class HeaderAttribute : Attribute { public HeaderAttribute(string h) {} }
    public class SerializeFieldAttribute : Attribute {}
    public class RangeAttribute : Attribute { public RangeAttribute(float a, float b) {} }
    public class RequireComponentAttribute : Attribute { public RequireComponentAttribute(Type t) {} }
    public class Coroutine {}
    public enum PrimitiveType { Cube, Cylinder, Sphere }
    public enum Space { Self, World }
    public enum KeyCode { None, W, S, A, D, UpArrow, DownArrow, LeftArrow, RightArrow, Space, R, E, H, L, Q, F, C, N, M, P, Escape, LeftShift, LeftControl, V, K }
    public enum AudioType { WAV, MPEG, OGGVORBIS }
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } }
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => new Vector3();
        public static Vector3 up => new Vector3(0, 1, 0);
        public static Vector3 forward => new Vector3(0, 0, 1);
        public static Vector3 back => new Vector3(0, 0, -1);
        public float magnitude => 1f;
        public float sqrMagnitude => 1f;
        public Vector3 normalized => this;
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static Vector3 operator *(Vector3 a, float s) => new Vector3(a.x * s, a.y * s, a.z * s);
        public static bool operator ==(Vector3 a, Vector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;
        public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
        public override bool Equals(object o) => false;
        public override int GetHashCode() => 0;
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a;
        public static Vector3 Cross(Vector3 a, Vector3 b) => a;
        public static float Distance(Vector3 a, Vector3 b) => 1f;
    }
    public struct Quaternion
    {
        public static Quaternion identity => new Quaternion();
        public static Quaternion Euler(float x, float y, float z) => new Quaternion();
        public static Quaternion LookRotation(Vector3 f, Vector3 u = default) => new Quaternion();
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) => a;
        public static Quaternion operator *(Quaternion a, Quaternion b) => a;
        public static Vector3 operator *(Quaternion q, Vector3 v) => v;
    }
    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color black => new Color(0, 0, 0);
        public static Color yellow => new Color(1, 1, 0);
        public static Color red => new Color(1, 0, 0);
        public static Color operator *(Color c, float s) => c;
        public static Color Lerp(Color a, Color b, float t) => a;
    }
    public class Transform : Component { public Vector3 position, localPosition, localScale, eulerAngles, forward; public Quaternion rotation, localRotation; public void SetParent(Transform p) {} public Vector3 TransformPoint(Vector3 p) => p; public Vector3 InverseTransformDirection(Vector3 d) => d; public void Translate(Vector3 t, Space s) {} }
    public class GameObject : Object { public string tag; public Transform transform; public GameObject(string n = "") {} public T AddComponent<T>() where T : Component => default; public T GetComponent<T>() where T : class => default; public void SetActive(bool a) {} public bool activeSelf => true; public static GameObject CreatePrimitive(PrimitiveType p) => new GameObject(); }
    public class Rigidbody : Component { public float mass; public Vector3 centerOfMass, linearVelocity; }
    public class Collider : Component { public bool isTrigger; }
    public class BoxCollider : Collider { public Vector3 center, size; }
    public struct WheelFrictionCurve { public float stiffness; }
    public class WheelCollider : Component { public float steerAngle, motorTorque, brakeTorque; public WheelFrictionCurve forwardFriction, sidewaysFriction; public void GetWorldPose(out Vector3 p, out Quaternion r) { p = Vector3.zero; r = Quaternion.identity; } }
    public class Collision { public Vector3 relativeVelocity; }
    public struct RaycastHit { public float distance; }
    public static class Physics { public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float dist) { h = new RaycastHit(); return false; } }
    public class Material : Object { public Color color; public void SetColor(string n, Color c) {} }
    public class Renderer : Component { public Material material, sharedMaterial; }
    public class Light : Component { public bool enabled; public float intensity; public Color color; }
    public class ParticleSystem : Component { public bool isPlaying; public void Play() {} public void Stop() {} }
    public class TextMesh : Component { public string text; }
    public class Camera : Component { public static Camera main; }
    public class AudioClip : Object {}
    public class AudioSource : Component { public AudioClip clip; public bool loop, isPlaying; public float pitch, volume, time; public void Play() {} public void Pause() {} public void UnPause() {} public void PlayOneShot(AudioClip c, float v) {} }
    public static class RenderSettings { public static bool fog; public static float fogDensity; }
    public static class Application { public static bool runInBackground; public static string persistentDataPath => "."; public static int targetFrameRate; public static void Quit() {} }
    public static class Time { public static float deltaTime => 0.016f; public static float fixedDeltaTime => 0.02f; public static float unscaledDeltaTime => 0.016f; public static float timeScale; }
    public static class Screen { public static int width => 1280; public static int height => 720; }
    public static class QualitySettings { public static int vSyncCount; public static float shadowDistance, lodBias; public static void SetQualityLevel(int l, bool a) {} }
    public static class Input { public static float GetAxis(string n) => 0f; public static bool GetKey(KeyCode k) => false; public static bool GetKeyDown(KeyCode k) => false; public static bool GetMouseButton(int b) => false; }
    public static class Debug { public static void Log(object m) {} public static void LogWarning(object m) {} public static void LogError(object m) {} }
    public static class JsonUtility { public static string ToJson(object o, bool p = false) => "{}"; public static T FromJson<T>(string s) => default; }
    public class WaitForSecondsRealtime : IEnumerator { public WaitForSecondsRealtime(float s) {} public object Current => null; public bool MoveNext() => false; public void Reset() {} }
    public static class Mathf { public const float PI = 3.1415927f; public static float Max(float a, float b) => a > b ? a : b; public static int Max(int a, int b) => a > b ? a : b; public static float Min(float a, float b) => a < b ? a : b; public static float Abs(float a) => Math.Abs(a); public static float Clamp(float v, float a, float b) => v < a ? a : (v > b ? b : v); public static int Clamp(int v, int a, int b) => v < a ? a : (v > b ? b : v); public static float Clamp01(float v) => Clamp(v, 0f, 1f); public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static float MoveTowards(float a, float b, float m) => b; public static float InverseLerp(float a, float b, float v) => 0.5f; public static float Sin(float f) => (float)Math.Sin(f); public static float PingPong(float t, float l) => t % l; public static float Sign(float f) => f >= 0 ? 1f : -1f; public static int RoundToInt(float f) => (int)Math.Round(f); public static int FloorToInt(float f) => (int)Math.Floor(f); }
    public struct Rect { public Rect(float x, float y, float w, float h) {} }
    public class GUISkin { public object box; }
    public static class GUI { public static GUISkin skin = new GUISkin(); public static void Box(Rect r, string t) {} }
    public static class GUILayout { public static void BeginArea(Rect r, object s = null) {} public static void EndArea() {} public static void BeginHorizontal() {} public static void EndHorizontal() {} public static void Label(string t) {} public static bool Button(string t) => false; }
    namespace SceneManagement { public struct Scene {} public static class SceneManager { public static void LoadScene(string n) {} } }
    namespace Networking { public class UnityWebRequest : IDisposable { public enum Result { Success } public Result result; public object SendWebRequest() => null; public void Dispose() {} } public static class UnityWebRequestMultimedia { public static UnityWebRequest GetAudioClip(string u, AudioType t) => new UnityWebRequest(); } public static class DownloadHandlerAudioClip { public static AudioClip GetContent(UnityWebRequest r) => null; } }
}
