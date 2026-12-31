using UnityEngine;

namespace CelestialFarm
{
    // Body of one Foe from the rules: walks to the player, bumps, shakes when hit and fades when beaten.
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class Monster : MonoBehaviour
    {
        const float Notice = 6.5f;
        Rigidbody2D body;
        SpriteRenderer sprite, shadow, aura;
        PlayerMotor target;
        Battlefield field;
        float hurt, fading, age;
        Vector2 push;
        public Foe Foe { get; private set; }
        public bool Beaten => fading > 0;
        public Vector2 Position => body.position;
        public Vector2 Head => (Vector2)transform.position + Vector2.up * (1.14f * Foe.Size);

        public void Init(Battlefield battlefield, PlayerMotor player, Foe foe)
        {
            field = battlefield;
            target = player;
            Foe = foe;
            name = foe.Name;
            body = GetComponent<Rigidbody2D>();
            body.position = new Vector2(foe.x, foe.y);
            transform.position = body.position;
            float size = foe.Size;
            GetComponent<CircleCollider2D>().radius = .30f * size;
            shadow = Art.Place(transform, "Shadow", Art.Shadow, Vector2.zero, new Vector2(.92f, .26f) * size, 20, Ui.Alpha(Art.ColorOf("3B1643"), .55f));
            if (foe.rank > 1) aura = Art.Place(transform, "Aura", Art.Ring, Vector2.zero, new Vector2(1.35f, .62f) * size, 21, Ui.Tone(foe.rank));
            sprite = Art.Place(transform, "Art", Art.Monster(foe.species), Vector2.up * .5f * size, Vector2.one * size * (foe.species == 0 ? 1 : 1.12f), 0);
        }

        public void Hurt(Vector2 from, bool killed)
        {
            hurt = .22f;
            push = (Position - from).normalized * (killed ? 5 : 3.4f / Foe.Size);
            if (!killed) return;
            fading = .45f;
            GetComponent<CircleCollider2D>().enabled = false;
        }

        void FixedUpdate()
        {
            if (!field || field.Paused || !target) return;
            float dt = Time.fixedDeltaTime;
            age += dt;
            hurt = Mathf.Max(0, hurt - dt);
            float size = Foe.Size;
            if (fading > 0)
            {
                fading -= dt;
                body.MovePosition(Position + push * dt);
                sprite.color = Ui.Alpha(Color.white, Mathf.Clamp01(fading / .45f));
                sprite.transform.localRotation = Quaternion.Euler(0, 0, (1 - fading / .45f) * 70);
                shadow.enabled = false;
                if (aura) aura.enabled = false;
                if (fading <= 0) Destroy(gameObject);
                return;
            }
            var goal = target.Position;
            float distance = Vector2.Distance(Position, goal);
            // It strolls towards the garden and runs once the player is near.
            float pace = Foe.Speed * (distance < Notice ? 1 : .6f);
            if (push.sqrMagnitude > .05f)
            {
                body.MovePosition(Position + push * dt);
                push = Vector2.Lerp(push, Vector2.zero, 8 * dt);
            }
            else if (distance > .2f && field.Hunting) body.MovePosition(Vector2.MoveTowards(Position, goal, pace * dt));
            bool faces = Position.x > goal.x;
            sprite.flipX = Foe.species == 10 ? !faces : faces;
            float hop = Mathf.Abs(Mathf.Sin(age * (3.2f + pace)));
            sprite.transform.localPosition = new Vector3(hurt > 0 ? Mathf.Sin(hurt * 90) * .07f : 0, (.48f + .10f * hop) * size, 0);
            sprite.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(age * 4) * 3);
            sprite.color = hurt > .1f ? Art.ColorOf("FF8E7A") : Color.white;
            sprite.sortingOrder = Art.Depth(Position.y);
            if (aura) aura.color = Ui.Alpha(Ui.Tone(Foe.rank), .65f + .3f * Mathf.Sin(age * 5));
            Foe.x = Position.x;
            Foe.y = Position.y;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (field && !field.Paused && fading <= 0 && other.attachedRigidbody &&
                other.attachedRigidbody.gameObject == target.gameObject) field.Bump(this);
        }
    }
}
