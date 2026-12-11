using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// my change
public class MultiDisplayInputManager : MonoBehaviour
{
    [Header("Debug")]
    public bool logInput = false;


    private Dictionary<int, Camera> camByDisplay = new Dictionary<int, Camera>();

    private Dictionary<int, DragHandler3D> heldByTouch = new Dictionary<int, DragHandler3D>();

    private DragHandler3D heldByMouse;

    private static MultiDisplayInputManager instance;


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCreate()
    {
        if (instance != null) return;

        var go = new GameObject("MultiDisplayInputManager");
        go.AddComponent<MultiDisplayInputManager>();
        DontDestroyOnLoad(go);
    }


    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    void Start()
    {
        BuildCameraMap();
    }


    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        heldByTouch.Clear();
        heldByMouse = null;
        BuildCameraMap();
    }


    void BuildCameraMap()
    {
        var binders = FindObjectsByType<StationDisplayBinder>(FindObjectsSortMode.None);

        foreach (var b in binders)
        {
            if (b.stationCamera == null) continue;

            if (!camByDisplay.TryGetValue(b.targetDisplay, out var known) || known != b.stationCamera)
                Debug.Log($"[InputManager] display {b.targetDisplay} -> {b.stationCamera.name}");

            camByDisplay[b.targetDisplay] = b.stationCamera;
        }

        if (camByDisplay.Count == 0)
            Debug.LogWarning("[InputManager] No StationDisplayBinder with a camera was found.");
    }


    void Update()
    {
        HandleTouches();
        HandleMouse();
    }


    void HandleTouches()
    {
        var screen = Touchscreen.current;
        if (screen == null) return;

        foreach (var touch in screen.touches)
        {
            int id = touch.touchId.ReadValue();
            Vector2 pos = touch.position.ReadValue();
            int display = touch.displayIndex.ReadValue();

            if (touch.press.wasPressedThisFrame)
            {
                if (logInput) Debug.Log($"[InputManager] touch down  id={id}  pos={pos}  display={display}");

                Camera cam;
                Vector3 hitPoint;
                var item = PickItem(pos, display, out cam, out hitPoint);

                if (item != null && item.BeginDrag(cam, hitPoint))
                    heldByTouch[id] = item;
            }

            if (heldByTouch.TryGetValue(id, out var held))
            {
                if (held == null)
                {
                    heldByTouch.Remove(id);
                }
                else if (touch.press.isPressed)
                {
                    held.UpdateDrag(pos);
                }
                else
                {
                    held.EndDrag();
                    heldByTouch.Remove(id);
                }
            }
        }
    }


    void HandleMouse()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 pos = mouse.position.ReadValue();
        int display = mouse.displayIndex.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (logInput) Debug.Log($"[InputManager] mouse down  pos={pos}  display={display}");

            Camera cam;
            Vector3 hitPoint;
            var item = PickItem(pos, display, out cam, out hitPoint);

            if (item != null && item.BeginDrag(cam, hitPoint))
                heldByMouse = item;
        }

        if (heldByMouse != null)
        {
            if (mouse.leftButton.isPressed)
            {
                heldByMouse.UpdateDrag(pos);
            }
            else
            {
                heldByMouse.EndDrag();
                heldByMouse = null;
            }
        }
    }


    DragHandler3D PickItem(Vector2 screenPos, int display, out Camera cam, out Vector3 hitPoint)
    {
        hitPoint = Vector3.zero;

        if (!camByDisplay.TryGetValue(display, out cam) || cam == null || !cam.isActiveAndEnabled)
        {
            BuildCameraMap();
            camByDisplay.TryGetValue(display, out cam);
        }

        if (cam == null)
        {
            if (logInput) Debug.Log($"[InputManager] no camera for display {display}");
            return null;
        }

        Ray ray = cam.ScreenPointToRay(screenPos);

        int mask = cam.cullingMask & cam.eventMask & Physics.DefaultRaycastLayers;

        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, 1000f, mask, QueryTriggerInteraction.UseGlobal))
            return null;

        hitPoint = hit.point;
        return hit.collider.GetComponentInParent<DragHandler3D>();
    }
}
