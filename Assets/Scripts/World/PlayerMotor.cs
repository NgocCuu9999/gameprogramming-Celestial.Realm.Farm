using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public SpriteRenderer bodyArt;
        public float speed = 4.8f;
        Rigidbody2D body;
        Walkway walkway;
        List<Vector2> path;
        Vector2 input, destination, push;
        int direction, corner;
        float stepTime, pathTime, actionTime;
        bool paused;
        SpriteRenderer blade;
        public bool WalkingTo { get; private set; }
        public Vector2 Position => body.position;
        public bool Arrived => !WalkingTo && Vector2.Distance(Position, destination) < .16f;

        public void Init(FarmState state, Walkway ways)
        {
            walkway = ways;
            body = GetComponent<Rigidbody2D>();
            var start = Limit(new Vector2(state.playerX, state.playerY));
            // A saved position may lie inside furniture that was moved in the scene since.
            if (!ways.Free(start)) start = new Vector2(-3.2f, -2.6f);
            body.position = start;
            transform.position = start;
            bodyArt.sprite = Art.Hero(0, 0);
            Art.Place(transform, "Foot shadow", Art.Shadow, Vector2.zero, new Vector2(.72f, .21f), 18, Ui.Alpha(Ui.Deep, .54f));
        }

        public static Vector2 Limit(Vector2 point)
        {
            point.x = Mathf.Clamp(point.x, -12.1f, 13.2f);
            point.y = Mathf.Clamp(point.y, -6.05f, 5.4f);
            return point;
        }

        public void WalkTo(Vector2 target)
        {
            path = walkway.Find(Position, Limit(target));
            input = Vector2.zero;
            corner = 0;
            pathTime = 1;
            WalkingTo = path != null;
            destination = WalkingTo ? path[path.Count - 1] : Limit(target);
            if (!WalkingTo) return;
            var from = Position;
            foreach (var point in path) { pathTime += Vector2.Distance(from, point) / speed * 1.3f; from = point; }
        }

        public void SetInput(Vector2 move)
        {
            input = move.normalized;
            if (move.sqrMagnitude > 0) WalkingTo = false;
        }

        public void Stop()
        {
            input = push = Vector2.zero;
            WalkingTo = false;
            if (body) body.linearVelocity = Vector2.zero;
        }

        public void Pause(bool pause)
        {
            paused = pause;
            if (paused) Stop();
        }

        public void Act() => actionTime = .25f;
        public void Push(Vector2 from) => push = (Position - from).normalized * 7;

        void FixedUpdate()
        {
            if (!body || paused) return;
            float dt = Time.fixedDeltaTime;
            Vector2 travel = input * (speed * dt);
            if (WalkingTo)
            {
                pathTime -= dt;
                Vector2 delta = path[corner] - Position;
                if (delta.magnitude < .07f && ++corner == path.Count || pathTime < 0) WalkingTo = false;
                else travel = Vector2.ClampMagnitude(path[corner] - Position, speed * dt);
            }
            if (push.sqrMagnitude > .1f)
            {
                body.MovePosition(Position + push * dt);
                push = Vector2.Lerp(push, Vector2.zero, 10 * dt);
            }
            else if (travel.sqrMagnitude > 0)
            {
                body.MovePosition(Position + travel);
                if (Mathf.Abs(travel.x) > Mathf.Abs(travel.y)) direction = 1;
                else direction = travel.y > 0 ? 2 : 0;
                bodyArt.flipX = direction == 1 && travel.x < 0;
                stepTime += dt;
            }
            else
            {
                body.linearVelocity = Vector2.zero;
                stepTime = 0;
            }
            int phase = Mathf.FloorToInt(stepTime * 10) % 4;
            int frame = phase == 0 || phase == 2 ? 0 : phase == 1 ? 1 : 2;
            bodyArt.sprite = Art.Hero(direction, frame);
            bodyArt.sortingOrder = Art.Depth(Position.y);
            if (direction != 1) bodyArt.flipX = frame == 2;
            actionTime = Mathf.Max(0, actionTime - dt);
            float hop = Mathf.Sin(actionTime * Mathf.PI / .25f);
            float sway = stepTime == 0 ? 0 : Mathf.Sin(stepTime * 16);
            bodyArt.transform.localPosition = Vector3.up * (.04f * Mathf.Abs(sway) + .09f * hop);
            bodyArt.transform.localRotation = Quaternion.Euler(0, 0, 3 * sway - 12 * hop);
            if (blade) Swing(dt);
        }

        float swing;

        // The sword sweeps once around the player when the ward is cast.
        public void Slash()
        {
            if (!blade)
            {
                blade = Art.Place(transform, "Sword", Art.Symbol(Glyph.Sword), Vector2.zero, Vector2.one * .8f, 1950);
                blade.enabled = false;
            }
            swing = .30f;
            Act();
        }

        void Swing(float dt)
        {
            blade.enabled = swing > 0;
            if (swing <= 0) return;
            swing -= dt;
            float turn = (1 - swing / .30f) * 380 - 60;
            blade.transform.localPosition = Quaternion.Euler(0, 0, -turn) * Vector3.up * 1.05f + Vector3.up * .45f;
            blade.transform.localRotation = Quaternion.Euler(0, 0, -turn - 45);
        }
    }
}
