using UnityEngine;

namespace StackAndBreak.Core
{
    /// <summary>
    /// 파밍 지역 - 플레이어가 상자를 부수는 개인 지역
    /// </summary>
    public class FarmingArea : MonoBehaviour
    {
        [Header("Area Settings")]
        [SerializeField] private Vector2 center;
        [SerializeField] private float width;
        [SerializeField] private float height;
        [SerializeField] private Color borderColor = Color.white;
        [SerializeField] private float borderThickness = 0.1f;

        private string assignedPlayerId;
        private BoxCollider2D boundaryCollider;
        private SpriteRenderer borderRenderer;

        public Vector2 Center => center;
        public float Width => width;
        public float Height => height;
        public string AssignedPlayerId => assignedPlayerId;
        public Rect Bounds => new Rect(center.x - width / 2f, center.y - height / 2f, width, height);

        /// <summary>
        /// 지역 초기화
        /// </summary>
        public void Initialize(Vector2 centerPos, float areaWidth, float areaHeight, Color color, float thickness)
        {
            center = centerPos;
            width = areaWidth;
            height = areaHeight;
            borderColor = color;
            borderThickness = thickness;

            transform.position = center;

            // 경계 콜라이더 생성 (플레이어가 벗어나지 못하도록)
            CreateBoundary();

            // 시각적 경계선 생성 (선택사항)
            CreateBorderVisual();
        }

        /// <summary>
        /// 경계 콜라이더 생성
        /// </summary>
        private void CreateBoundary()
        {
            // 경계 콜라이더는 부모 오브젝트에 추가
            boundaryCollider = gameObject.AddComponent<BoxCollider2D>();
            boundaryCollider.size = new Vector2(width, height);
            boundaryCollider.isTrigger = false;
            boundaryCollider.usedByComposite = false;
        }

        /// <summary>
        /// 시각적 경계선 생성
        /// </summary>
        private void CreateBorderVisual()
        {
            // 경계선을 보여주는 GameObject 생성
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(transform);
            borderObj.transform.localPosition = Vector3.zero;

            // LineRenderer로 경계선 그리기
            LineRenderer lineRenderer = borderObj.AddComponent<LineRenderer>();
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.color = borderColor;
            lineRenderer.startWidth = borderThickness;
            lineRenderer.endWidth = borderThickness;
            lineRenderer.useWorldSpace = false;
            lineRenderer.loop = true;
            lineRenderer.positionCount = 5;

            // 사각형 경계선 좌표
            float halfWidth = width / 2f;
            float halfHeight = height / 2f;
            lineRenderer.SetPosition(0, new Vector3(-halfWidth, -halfHeight, 0));
            lineRenderer.SetPosition(1, new Vector3(halfWidth, -halfHeight, 0));
            lineRenderer.SetPosition(2, new Vector3(halfWidth, halfHeight, 0));
            lineRenderer.SetPosition(3, new Vector3(-halfWidth, halfHeight, 0));
            lineRenderer.SetPosition(4, new Vector3(-halfWidth, -halfHeight, 0));
        }

        /// <summary>
        /// 플레이어 할당
        /// </summary>
        public void AssignPlayer(string playerId)
        {
            assignedPlayerId = playerId;
        }

        /// <summary>
        /// 위치가 지역 내부인지 확인
        /// </summary>
        public bool IsInsideArea(Vector2 position)
        {
            Rect bounds = Bounds;
            return bounds.Contains(position);
        }

        /// <summary>
        /// 위치를 지역 내부로 제한
        /// </summary>
        public Vector2 ClampToArea(Vector2 position)
        {
            Rect bounds = Bounds;
            return new Vector2(
                Mathf.Clamp(position.x, bounds.xMin, bounds.xMax),
                Mathf.Clamp(position.y, bounds.yMin, bounds.yMax)
            );
        }

        private void OnDrawGizmos()
        {
            // 에디터에서 시각적으로 표시
            Gizmos.color = borderColor;
            Gizmos.DrawWireCube(center, new Vector3(width, height, 0));
        }
    }
}


