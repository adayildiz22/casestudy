
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastVFX : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float duration = 0.4f;

    [Header("Movement")]
    [SerializeField] private float moveDistance = 8f;

    [Header("Rotation")]
    [SerializeField] private float minRotationSpeed = -360f; // derece/s
    [SerializeField] private float maxRotationSpeed = 360f;

    private readonly List<Transform> _pieces = new();
    private readonly List<SpriteRenderer> _renderers = new();
    private readonly List<Vector3> _startPositions = new();
    private readonly List<Vector3> _targetPositions = new();
    private readonly List<float> _rotationSpeeds = new();

    private Sprite _pieceSprite;

    private void Awake()
    {
        foreach (SpriteRenderer r in _renderers)
        {
            r.sortingLayerName = "VFX";
        }
        _pieces.Clear();
        _renderers.Clear();
        _startPositions.Clear();
        _targetPositions.Clear();
        _rotationSpeeds.Clear();

        foreach (Transform child in transform)
        {
            _pieces.Add(child);

            //starting local pos
            _startPositions.Add(child.localPosition);

            // random dirs
            Vector2 dir = Random.insideUnitCircle.normalized;
            Vector3 target = child.localPosition + new Vector3(dir.x, dir.y, 0f) * moveDistance;
            _targetPositions.Add(target);

            // random rotation speed
            float rotSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);
            _rotationSpeeds.Add(rotSpeed);

            var sr = child.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                _renderers.Add(sr);
            }
        }
    }


    public void Play(Sprite pieceSprite)
    {
        _pieceSprite = pieceSprite;
        StopAllCoroutines();
        ResetPieces();
        StartCoroutine(PlayRoutine());
    }

    private void ResetPieces()
    {
        for (int i = 0; i < _pieces.Count; i++)
        {
            _pieces[i].localPosition = _startPositions[i];
            _pieces[i].localRotation = Quaternion.identity;
        }

        foreach (var sr in _renderers)
        {
            sr.sprite = _pieceSprite;   
            var c = sr.color;
            c.a = 1f;
            sr.color = c;
        }
    }

    private IEnumerator PlayRoutine()
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float normalized = Mathf.Clamp01(t / duration);

            // Ease-out
            float eased = 1f - Mathf.Pow(1f - normalized, 3f);

            for (int i = 0; i < _pieces.Count; i++)
            {
                _pieces[i].localPosition = Vector3.Lerp(
                    _startPositions[i],
                    _targetPositions[i],
                    eased
                );

                float angle = _rotationSpeeds[i] * Time.deltaTime;
                _pieces[i].Rotate(0f, 0f, angle);
            }

            // Fade out
            foreach (var sr in _renderers)
            {
                Color c = sr.color;
                c.a = 1f - normalized;
                sr.color = c;
            }

            yield return null;
        }

        Destroy(gameObject); // sonra burayý pool'a çevireceðim
    }

    public float Duration => duration;
}
