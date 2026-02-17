using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientWayData", menuName = "SO/IngredientWayData")]
public class IngredientWayData : ScriptableObject
{
    [SerializeField] private CurveData[] _curveData;

    private const int _segmentsPerCurve = 100;
    private const float _pointSpacing = 0.2f;

    public Vector2[] GetWay(float value)
    {
        if (_curveData == null || _curveData.Length == 0)
        {
            Debug.Log("Null");
            return new Vector2[0];
        }

        value = Mathf.Clamp01(value);

        float[] curveLengths = new float[_curveData.Length];
        float totalLength = 0f;

        for (int i = 0; i < _curveData.Length; i++)
        {
            curveLengths[i] = _curveData[i].CalculateLength(_segmentsPerCurve);
            totalLength += curveLengths[i];
        }

        if (totalLength == 0)
            return new Vector2[0];

        float targetLength = totalLength * value;

        List<Vector2> res = new List<Vector2>();
        float currentDistance = 0f;

        while (currentDistance <= targetLength)
        {
            float accumulatedLength = 0f;
            int curveIndex = 0;

            for (int i = 0; i < _curveData.Length; i++)
            {
                if (currentDistance <= accumulatedLength + curveLengths[i])
                {
                    curveIndex = i;
                    break;
                }
                accumulatedLength += curveLengths[i];
            }

            if (curveIndex >= _curveData.Length)
                break;

            float localDistance = currentDistance - accumulatedLength;
            float t = _curveData[curveIndex].GetTAtDistance(localDistance, _segmentsPerCurve);

            res.Add(_curveData[curveIndex].GetPointOnCurve(t));

            currentDistance += _pointSpacing;
        }

        if (value >= 1f && res.Count > 0)
        {
            Vector2 lastPoint = _curveData[_curveData.Length - 1].GetPointOnCurve(1f);
            if (Vector2.Distance(res[res.Count - 1], lastPoint) > 0.01f)
            {
                res.Add(lastPoint);
            }
        }

        return res.ToArray();
    }

    public void Bild(CurveData[] curveDatas)
    {
        _curveData = curveDatas;

        Debug.Log(_curveData.Length);
    }
    public void Bind(int i ,Transform p1, Transform p2, Transform p3)
    {
        _curveData[i].Bind(p1, p2, p3);
    }

    [System.Serializable]
    public class CurveData
    {
        public void Bind(Transform p1, Transform p2, Transform p3)
        {
            _p1 = p1.localPosition;
            _p2 = p2.localPosition;
            _p3 = p3.localPosition;
        }

        [SerializeField] private Vector2 _p1;
        [SerializeField] private Vector2 _p2;
        [SerializeField] private Vector2 _p3;

        public Vector2 GetPointOnCurve(float t)
        {
            t = Mathf.Clamp01(t);
            float oneMinusT = 1f - t;

            return oneMinusT * oneMinusT * _p1 +
                   2f * oneMinusT * t * _p2 +
                   t * t * _p3;
        }

        public float CalculateLength(int segments)
        {
            float length = 0f;
            Vector2 previousPoint = GetPointOnCurve(0);

            for (int i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector2 currentPoint = GetPointOnCurve(t);
                length += Vector2.Distance(previousPoint, currentPoint);
                previousPoint = currentPoint;
            }

            return length;
        }

        public float GetTAtDistance(float targetDistance, int segments)
        {
            if (targetDistance <= 0)
                return 0f;

            float accumulatedLength = 0f;
            Vector2 previousPoint = GetPointOnCurve(0);

            for (int i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector2 currentPoint = GetPointOnCurve(t);
                float segmentLength = Vector2.Distance(previousPoint, currentPoint);

                if (accumulatedLength + segmentLength >= targetDistance)
                {
                    float remainingDistance = targetDistance - accumulatedLength;
                    float segmentRatio = remainingDistance / segmentLength;
                    float previousT = (i - 1) / (float)segments;
                    return Mathf.Lerp(previousT, t, segmentRatio);
                }

                accumulatedLength += segmentLength;
                previousPoint = currentPoint;
            }

            return 1f;
        }
    }
}
