using UnityEngine;

namespace CelestialFarm
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class Spirit : MonoBehaviour
    {
        Rigidbody2D body;
        SpriteRenderer sprite;
        PlayerMotor target;
        GardenController game;
        public Vector2 Position => body.position;
        public bool WithinWard => (Position - target.Position).sqrMagnitude <= 2.35f * 2.35f;

        public void Init(GardenController controller, PlayerMotor player, Vector2 position)
        {
            game = controller;
            target = player;
            body = GetComponent<Rigidbody2D>();
            body.position = position;
            Art.Place(transform, "Violet shadow", Art.Shadow, Vector2.zero, new Vector2(.89f, .25f), 20,
                Ui.Alpha(Art.ColorOf("3B1643"), .55f));
            sprite = Art.Place(transform, "Yêu linh", Art.Item(Icon.Spirit), Vector2.up * .4f, Vector2.one * .98f, 118);
        }

        void FixedUpdate()
        {
            if (!game || game.Paused || !target) return;
            var s = game.State;
            body.MovePosition(Vector2.MoveTowards(Position, target.Position,
                (.70f + .10f * s.Level) * Time.fixedDeltaTime));
            sprite.flipX = Position.x > target.Position.x;
            sprite.transform.localPosition = Vector3.up * (.45f + .08f * Mathf.Sin(s.played * 5.4f));
            s.spiritX = Position.x;
            s.spiritY = Position.y;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (game && !game.Paused && other.attachedRigidbody &&
                other.attachedRigidbody.gameObject == target.gameObject) game.SpiritContact(this);
        }
    }
}
