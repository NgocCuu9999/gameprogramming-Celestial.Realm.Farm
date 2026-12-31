using UnityEngine;

namespace CelestialFarm
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public SpriteRenderer bodyArt;
        public float speed = 4.8f;
        Rigidbody2D body;
        Vector2 input, destination;
        int direction;
        float stepTime, pathTime, actionTime;
        bool paused;
        public bool WalkingTo { get; private set; }
        public Vector2 Position => body.position;
        public bool Arrived => !WalkingTo && Vector2.Distance(Position, destination) < .12f;

        public void Init(FarmState state)
        {
            body = GetComponent<Rigidbody2D>();
            body.position = Limit(new Vector2(state.playerX, state.playerY));
            bodyArt.sprite = Art.Hero(0, 0);
            bodyArt.sortingOrder = 100;
            Art.Place(transform, "Foot shadow", Art.Shadow, Vector2.zero, new Vector2(.72f, .21f),
                18, Ui.Alpha(Ui.Deep, .54f));
        }

        public static Vector2 Limit(Vector2 point)
        {
            point.x = Mathf.Clamp(point.x, -6.14f, 5.44f);
            point.y = Mathf.Clamp(point.y, -3.06f, 2.07f);
            if (point.x < -4.75f) point.y = Mathf.Min(point.y, 1.23f);
            return point;
        }

        public void WalkTo(Vector2 target)
        {
            destination = Limit(target);
            input = Vector2.zero;
            pathTime = 0;
            WalkingTo = true;
        }

        public void SetInput(Vector2 move)
        {
            input = move.normalized;
            if (move.sqrMagnitude > 0) WalkingTo = false;
        }

        public void Stop()
        {
            input = Vector2.zero;
            WalkingTo = false;
            if (body) body.linearVelocity = Vector2.zero;
        }

        public void Pause(bool pause)
        {
            paused = pause;
            if (paused) Stop();
        }

        public void Act() => actionTime = .25f;

        void FixedUpdate()
        {
            if (!body || paused) return;
            Vector2 travel = input * (speed * Time.fixedDeltaTime);
            if (WalkingTo)
            {
                pathTime += Time.fixedDeltaTime;
                Vector2 delta = destination - Position;
                if (delta.magnitude < .055f || pathTime > 3.5f) WalkingTo = false;
                else travel = Vector2.ClampMagnitude(delta, speed * Time.fixedDeltaTime);
            }
            if (travel.sqrMagnitude > 0)
            {
                body.MovePosition(Position + travel);
                if (Mathf.Abs(travel.x) > Mathf.Abs(travel.y)) direction = 1;
                else direction = travel.y > 0 ? 2 : 0;
                bodyArt.flipX = direction == 1 && travel.x < 0;
                stepTime += Time.fixedDeltaTime;
            }
            else
            {
                body.linearVelocity = Vector2.zero;
                stepTime = 0;
            }
            int phase = Mathf.FloorToInt(stepTime * 10) % 4;
            int frame = phase == 0 || phase == 2 ? 0 : phase == 1 ? 1 : 2;
            bodyArt.sprite = Art.Hero(direction, frame);
            if (direction != 1) bodyArt.flipX = frame == 2;
            actionTime = Mathf.Max(0, actionTime - Time.fixedDeltaTime);
            float hop = Mathf.Sin(actionTime * Mathf.PI / .25f);
            float sway = stepTime == 0 ? 0 : Mathf.Sin(stepTime * 16);
            bodyArt.transform.localPosition = Vector3.up * (.04f * Mathf.Abs(sway) + .09f * hop);
            bodyArt.transform.localRotation = Quaternion.Euler(0, 0, 3 * sway - 12 * hop);
        }
    }
}
