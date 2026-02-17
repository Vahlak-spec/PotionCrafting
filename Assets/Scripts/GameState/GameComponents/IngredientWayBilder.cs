using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static IngredientWayData;

public class IngredientWayBilder : MonoBehaviour
{
    [SerializeField] private IngredientWayData _ingredientWayData;
    [SerializeField] private WayBilderCurve[] _wayBilderCurve;

    [Header("Visualization")]
    [SerializeField] private Color _curveColor = Color.green;
    [SerializeField] private int _curveResolution = 30;
    [SerializeField] private bool _showPoints = true;
    [SerializeField] private float _pointSize = 0.1f;

    public void Bild()
    {
        for (int i = 0; i < _wayBilderCurve.Length; i++)
        {
            _ingredientWayData.Bind(i, _wayBilderCurve[i].p1, _wayBilderCurve[i].p2, _wayBilderCurve[i].p3);
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(_ingredientWayData);
#endif
    }

    private void OnDrawGizmos()
    {
        if (_wayBilderCurve == null || _wayBilderCurve.Length == 0)
            return;

        foreach (var curve in _wayBilderCurve)
        {
            if (curve.p1 == null || curve.p2 == null || curve.p3 == null)
                continue;

            Gizmos.color = _curveColor;
            Vector3 previousPoint = curve.p1.position;

            for (int i = 1; i <= _curveResolution; i++)
            {
                float t = i / (float)_curveResolution;
                Vector3 point = CalculateBezierPoint(t, curve.p1.position, curve.p2.position, curve.p3.position);
                Gizmos.DrawLine(previousPoint, point);
                previousPoint = point;
            }

            if (_showPoints)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(curve.p1.position, _pointSize);

                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(curve.p2.position, _pointSize);

                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(curve.p3.position, _pointSize);

                Gizmos.color = Color.gray;
                Gizmos.DrawLine(curve.p1.position, curve.p2.position);
                Gizmos.DrawLine(curve.p2.position, curve.p3.position);
            }
        }
    }

    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float oneMinusT = 1f - t;
        return oneMinusT * oneMinusT * p0 +
               2f * oneMinusT * t * p1 +
               t * t * p2;
    }

    [System.Serializable]
    public class WayBilderCurve
    {
        [field: SerializeField] public Transform p1 { get; private set; }
        [field: SerializeField] public Transform p2 { get; private set; }
        [field: SerializeField] public Transform p3 { get; private set; }
    }
}
