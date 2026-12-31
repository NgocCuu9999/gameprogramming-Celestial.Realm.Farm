using UnityEngine;

namespace CelestialFarm
{
    public enum Place { Shop, Orders, Sundial, Stele, Furnace, Spring, Pavilion, Dummy, Rift }

    // A thing in the garden that can be used. The scene decides where it stands, this decides what it is called.
    public sealed class Station : MonoBehaviour
    {
        public Place place;
        [Tooltip("Clickable area, relative to this object")] public Rect area = new Rect(-1, 0, 2, 2);
        [Tooltip("Where the player stops to use it, relative to this object")] public Vector2 stand = new Vector2(0, -.6f);
        [Tooltip("Height of the name tag above this object")] public float label = 2;
        const float Reach = 1.15f;
        float wobble;

        static readonly string[] Names =
        {
            "Dược Các", "Bảng Đơn Hàng", "Hồn Thiên Nghi", "Bia Cảnh Giới", "Lò Luyện Đan", "Linh Tuyền", "Đình Tọa Thiền", "Mộc Nhân", "Khe Yêu Khí"
        };
        static readonly string[] Actions =
        {
            "Mua bán", "Xem đơn", "Xem thiên thời", "Nâng thuộc tính", "Luyện đan", "Uống hồi máu", "Tọa thiền", "Luyện đòn", "Dụ yêu quái"
        };

        public string Name => Names[(int)place];
        public string Action => Actions[(int)place];
        public Vector2 Position => transform.position;
        public Vector2 Spot => Position + stand;
        public Vector2 Top => Position + new Vector2(0, label);
        public bool Contains(Vector2 point) => area.Contains(point - Position);
        public float Distance(Vector2 player) => Vector2.Distance(player, Spot);
        public bool Near(Vector2 player) => Distance(player) < Reach;
        public void Shake() => wobble = .4f;

        void Update()
        {
            if (wobble <= 0) return;
            wobble = Mathf.Max(0, wobble - Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(wobble * 40) * wobble * 22);
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + (Vector3)area.center, area.size);
            Gizmos.DrawWireSphere(Spot, .2f);
        }
#endif
    }
}
