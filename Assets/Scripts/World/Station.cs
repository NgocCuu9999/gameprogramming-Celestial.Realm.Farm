using UnityEngine;

namespace CelestialFarm
{
    // The last two stand beyond the gate, on the ground of the tribulation.
    public enum Place { Shop, Orders, Sundial, Stele, Furnace, Spring, Pavilion, Dummy, Rift, Altar, Gate, Dais, Return }

    // A thing in the garden that can be used. The scene decides where it stands, this decides what it is called.
    public sealed class Station : MonoBehaviour
    {
        public Place place;
        [Tooltip("Clickable area, relative to this object")] public Rect area = new Rect(-1, 0, 2, 2);
        [Tooltip("Where the player stops to use it, relative to this object")] public Vector2 stand = new Vector2(0, -.6f);
        [Tooltip("Height of the name tag above this object")] public float label = 2;
        [Tooltip("Shown instead while the place lies in ruins")] public Sprite ruins;
        const float Reach = 1.15f;
        float wobble;
        Sprite whole;
        public bool Broken { get; private set; }
        // A gate that leads nowhere for now. It can still be asked what is missing.
        public bool Shut { get; set; }

        static readonly string[] Names =
        {
            "Dược Các", "Bảng Đơn Hàng", "Hồn Thiên Nghi", "Bia Cảnh Giới", "Lò Luyện Đan", "Linh Tuyền", "Đình Tọa Thiền", "Mộc Nhân", "Khe Yêu Khí",
            "Tế Đàn Hồi Sinh", "Cổng Độ Kiếp", "Tế Đàn Độ Kiếp", "Cổng Về Vườn"
        };
        static readonly string[] Actions =
        {
            "Mua bán", "Xem đơn", "Xem thiên thời", "Nâng thuộc tính", "Luyện đan", "Uống hồi máu", "Tọa thiền", "Luyện đòn", "Dụ yêu quái", "Xem tế đàn",
            "Bước vào", "Độ kiếp", "Về vườn"
        };

        public string Name => Names[(int)place];
        public string Action => Broken ? "Dựng lại lò" : Shut ? "Xem cổng" : Actions[(int)place];
        public bool Beyond => place >= Place.Dais;
        public Vector2 Position => transform.position;
        public Vector2 Spot => Position + stand;
        public Vector2 Top => Position + new Vector2(0, label);
        public bool Contains(Vector2 point) => area.Contains(point - Position);
        public float Distance(Vector2 player) => Vector2.Distance(player, Spot);
        public bool Near(Vector2 player) => Distance(player) < Reach;
        public void Shake() => wobble = .4f;

        public void Break(bool broken)
        {
            if (broken == Broken || !ruins) return;
            var picture = GetComponent<SpriteRenderer>();
            if (!whole) whole = picture.sprite;
            picture.sprite = broken ? ruins : whole;
            foreach (var light in GetComponentsInChildren<LightSpot>()) light.enabled = !broken;
            Broken = broken;
            Shake();
        }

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
