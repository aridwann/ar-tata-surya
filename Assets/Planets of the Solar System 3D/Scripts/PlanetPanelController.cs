using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class PlanetPanelController : MonoBehaviour
{
    public Transform panelTransform;
    public Camera cam;
    public float extraOffset = 0.05f;
    public bool keepUpright = true;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (panelTransform == null)
        {
            var t = transform.Find("ObjectInfoPanel");
            if (t != null) panelTransform = t;
        }

        // Force all ancestor scales to be positive (avoid mirroring)
        MakeAncestorsPositiveScale(transform);
    }

    void Start()
    {
        PositionPanelAbovePlanet();
    }

    void PositionPanelAbovePlanet()
    {
        var rend = GetComponent<Renderer>();
        if (rend == null || panelTransform == null) return;

        float radius = Mathf.Max(rend.bounds.extents.x, rend.bounds.extents.y, rend.bounds.extents.z);
        panelTransform.localPosition = new Vector3(0f, radius + extraOffset, 0f);
        panelTransform.localRotation = Quaternion.identity;
        panelTransform.localScale = Vector3.one;
    }

    void LateUpdate()
    {
        if (panelTransform == null || cam == null) return;

        Vector3 toCam = cam.transform.position - panelTransform.position;

        if (keepUpright)
            toCam.y = 0f;

        if (toCam.sqrMagnitude < 0.0001f) return;

        Quaternion targetRot = Quaternion.LookRotation(toCam, Vector3.up);
        panelTransform.rotation = targetRot;

        // Balikkan supaya teks tidak mirror
        panelTransform.Rotate(0, 180, 0, Space.Self);
    }

    // Walk up the parent chain and set absolute value of scale to prevent mirroring
    void MakeAncestorsPositiveScale(Transform start)
    {
        Transform t = start;
        while (t != null)
        {
            var s = t.localScale;
            if (s.x < 0f || s.y < 0f || s.z < 0f)
                t.localScale = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            t = t.parent;
        }
    }
}
