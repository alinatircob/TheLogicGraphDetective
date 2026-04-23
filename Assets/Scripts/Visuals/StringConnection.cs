using UnityEngine;

namespace The_Detective.Visuals
{
    [RequireComponent(typeof(LineRenderer))]
    public class StringConnection : MonoBehaviour
    {
        private LineRenderer _lineRenderer;

        [Header("Setări Spline (Curbă)")]
        [Range(3, 20)] public int resolution = 15; 
        public float arcHeight = 0.5f; 

        public Transform StartPin { get; set; }
        public Transform EndPin { get; set; }
        public Vector3 DynamicEndPoint { get; set; } 

        private bool _isAnchored = false; 

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
          
            _lineRenderer.positionCount = 0; 
            _lineRenderer.enabled = false; 
        }

        private void LateUpdate()
        {
            if (_isAnchored || StartPin == null) return;

            if (!_lineRenderer.enabled) 
            {
                _lineRenderer.enabled = true;
                _lineRenderer.positionCount = resolution;
            }

            Vector3 startPos = StartPin.position;
            Vector3 endPos = EndPin != null ? EndPin.position : DynamicEndPoint;

            DrawBezierCurve(startPos, endPos);
        }

        public void AnchorConnection()
        {
            if (StartPin != null && EndPin != null)
            {
                if (!_lineRenderer.enabled)
                {
                    _lineRenderer.enabled = true;
                    _lineRenderer.positionCount = resolution;
                }
                DrawBezierCurve(StartPin.position, EndPin.position);
                _isAnchored = true;
                this.enabled = false; 
            }
        }

        private void DrawBezierCurve(Vector3 p0, Vector3 p2)
        {
            Vector3 midPoint = (p0 + p2) / 2f;
       
            Vector3 p1 = midPoint + (StartPin.up * arcHeight); 

            for (int i = 0; i < resolution; i++)
            {
                float t = i / (float)(resolution - 1);
                Vector3 position = CalculateQuadraticBezierPoint(t, p0, p1, p2);
                _lineRenderer.SetPosition(i, position);
            }
        }

        private Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
        {
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;

            Vector3 p = uu * p0; 
            p += 2 * u * t * p1; 
            p += tt * p2;        
            return p;
        }
    }
}