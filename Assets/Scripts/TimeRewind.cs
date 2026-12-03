using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Modification: hold Q to rewind the ball along the path it just travelled.
// The recorded path is also the energy: rewinding uses it up, playing refills it.
[RequireComponent(typeof(Rigidbody))]
public class TimeRewind : MonoBehaviour
{
    private struct Moment
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 velocity;
        public Vector3 angularVelocity;
    }

    public float maxSeconds = 4f;
    public int rewindSpeed = 2;
    public TextMeshProUGUI rewindText;
    public TrailRenderer trail;
    public Color rewindColor = new Color(1f, 0.3f, 0.9f);

    private readonly List<Moment> history = new List<Moment>();
    private Rigidbody rb;
    private Material ballMaterial;
    private Color normalColor;
    private Moment current;
    private bool rewinding;
    private bool holding;
    private bool mustRelease; // after running out of energy, Q has to be let go first

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballMaterial = GetComponent<Renderer>().material;
        normalColor = ballMaterial.color;
        trail.time = maxSeconds;
    }

    void Update()
    {
        holding = Keyboard.current != null && Keyboard.current.qKey.isPressed;
        if (!holding)
        {
            mustRelease = false;
        }
        float energy = Mathf.Clamp01(history.Count * Time.fixedDeltaTime / maxSeconds);
        rewindText.text = (rewinding ? "<< REWIND: " : "Rewind (hold Q): ") + Mathf.RoundToInt(energy * 100) + "%";
    }

    void FixedUpdate()
    {
        if (rewinding)
        {
            if (holding && history.Count > 0)
            {
                StepBack();
            }
            else
            {
                StopRewind();
            }
        }
        else if (holding && !mustRelease && history.Count > 0.25f / Time.fixedDeltaTime)
        {
            StartRewind();
        }
        else
        {
            Record();
        }
    }

    void Record()
    {
        if (history.Count >= Mathf.RoundToInt(maxSeconds / Time.fixedDeltaTime))
        {
            history.RemoveAt(0);
        }
        history.Add(new Moment
        {
            position = rb.position,
            rotation = rb.rotation,
            velocity = rb.linearVelocity,
            angularVelocity = rb.angularVelocity
        });
    }

    void StartRewind()
    {
        rewinding = true;
        rb.isKinematic = true;
        ballMaterial.color = rewindColor;
        trail.emitting = false;
        StepBack();
    }

    void StepBack()
    {
        for (int i = 0; i < rewindSpeed && history.Count > 0; i++)
        {
            current = history[history.Count - 1];
            history.RemoveAt(history.Count - 1);
        }
        rb.MovePosition(current.position);
        rb.MoveRotation(current.rotation);
    }

    void StopRewind()
    {
        rewinding = false;
        mustRelease = holding;
        rb.isKinematic = false;
        rb.linearVelocity = current.velocity;
        rb.angularVelocity = current.angularVelocity;
        ballMaterial.color = normalColor;
        trail.Clear();
        trail.emitting = true;
    }

    void OnDestroy()
    {
        Destroy(ballMaterial);
    }
}
