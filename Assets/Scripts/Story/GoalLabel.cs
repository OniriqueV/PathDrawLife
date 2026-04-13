using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshPro))]
public class GoalLabel : MonoBehaviour
{
    private TextMeshPro _tmp;
    private Transform _parent;

    void Awake()
    {
        _tmp = GetComponent<TextMeshPro>();
        _tmp.alignment = TextAlignmentOptions.Center;
        _tmp.fontSize  = 8f;

        _parent = transform.parent;
    }

    void Start()
    {
        GoalPoint goal = GetComponentInParent<GoalPoint>();
        if (goal != null && _tmp != null)
            _tmp.text = $"{goal.emoji}\n<size=2>{goal.label}</size>";
    }

    void LateUpdate()
    {
        if (_parent == null) return;

        // Lấy scale của parent
        Vector3 parentScale = _parent.lossyScale;
        float scaleMultiplier = 2f;

        transform.localScale = Vector3.one * (scaleMultiplier / parentScale.x);
    }
}