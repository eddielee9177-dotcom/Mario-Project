using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [System.Serializable]
    public struct CameraZone
    {
        public Vector2 min;
        public Vector2 max;
    }

    public Transform target;
    public float cameraSpeed = 30f;

    public CameraZone[] zones =
    {
        new CameraZone { min = new Vector2(-80.95f, -8.83f), max = new Vector2(79.05f, 7.17f) },
        new CameraZone { min = new Vector2(63.05f, -24.83f), max = new Vector2(79.05f, -8.83f) },
        new CameraZone { min = new Vector2(63.05f, -40.83f), max = new Vector2(159.05f, -24.83f) },
        new CameraZone { min = new Vector2(143.05f, -56.83f), max = new Vector2(159.05f, -40.83f) },
        new CameraZone { min = new Vector2(143.05f, -72.83f), max = new Vector2(239.05f, -56.83f) },
    };

    private Camera cam;
    private int currentZone = 0;
    private bool snapped = false;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("CameraFollow: no target set and no object tagged Player was found.");
                return;
            }
            target = player.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        for (int i = 0; i < zones.Length; i++)
        {
            if (InZone(zones[i], target.position))
            {
                currentZone = i;
                break;
            }
        }

        CameraZone zone = zones[currentZone];
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        Vector3 newPos = transform.position;
        newPos.x = ClampToZone(target.position.x, zone.min.x + halfWidth, zone.max.x - halfWidth);
        newPos.y = ClampToZone(target.position.y, zone.min.y + halfHeight, zone.max.y - halfHeight);

        if (!snapped)
        {
            transform.position = newPos;
            snapped = true;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, newPos, cameraSpeed * Time.deltaTime);
    }

    bool InZone(CameraZone zone, Vector3 pos)
    {
        return pos.x >= zone.min.x && pos.x <= zone.max.x && pos.y >= zone.min.y && pos.y <= zone.max.y;
    }

    float ClampToZone(float value, float min, float max)
    {
        if (min > max) return (min + max) * 0.5f;
        return Mathf.Clamp(value, min, max);
    }
}
