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
        SpriteRenderer blade, tool, crescent;
        FarmState farm;
        Outcome work;
        public bool WalkingTo { get; private set; }
        public Vector2 Position => body.position;
        public bool Arrived => !WalkingTo && Vector2.Distance(Position, destination) < .16f;

        public void Init(FarmState state, Walkway ways)
        {
            farm = state;
            walkway = ways;
            body = GetComponent<Rigidbody2D>();
            var start = Limit(new Vector2(state.playerX, state.playerY));
            // A saved position may lie inside furniture that was moved in the scene since.
            if (!state.journey.within && !ways.Free(start)) start = new Vector2(-3.2f, -2.6f);
            Stand(start);
            bodyArt.sprite = Art.Hero(0, 0);
            Art.Place(transform, "Foot shadow", Art.Shadow, Vector2.zero, new Vector2(.72f, .21f), 18, Ui.Alpha(Ui.Deep, .54f));
        }

        // The garden is a rectangle. Around the altar lies an open round terrace with an abyss behind its edge.
        public Vector2 Limit(Vector2 point)
        {
            if (farm.journey.within)
            {
                var size = new Vector2(Tribulation.Wide, Tribulation.Deep);
                var centre = new Vector2(Tribulation.AltarX, Tribulation.AltarY);
                return centre + Vector2.ClampMagnitude((point - centre) / size, 1) * size;
            }
            point.x = Mathf.Clamp(point.x, -12.1f, 13.2f);
            point.y = Mathf.Clamp(point.y, -6.05f, 5.4f);
            return point;
        }

        // Puts the hero somewhere else at once, facing the player.
        public void Stand(Vector2 at)
        {
            Stop();
            transform.position = at;
            body.position = at;
            destination = at;
            direction = 0;
        }

        public void WalkTo(Vector2 target)
        {
            path = farm.journey.within ? new List<Vector2> { Limit(target) } : walkway.Find(Position, Limit(target));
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

        public void Act() { work = Outcome.None; actionTime = .25f; }
        public void Work(Outcome task)
        {
            work = task;
            actionTime = .44f;
            if (!tool) tool = Art.Place(transform, "Garden tool", Art.SpiritArt(36), Vector2.zero, Vector2.one * .72f, 1710);
            tool.sprite = Art.SpiritArt(task == Outcome.Plant ? 36 : task == Outcome.Water ? 37 : 38);
        }
        public void Push(Vector2 from) => push = (Position - from).normalized * 7;

        // Walls stop the hero in the garden. The edge of the terrace has none.
        Vector2 Step(Vector2 way) => farm.journey.within ? Limit(Position + way) : Position + way;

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
                body.MovePosition(Step(push * dt));
                push = Vector2.Lerp(push, Vector2.zero, 10 * dt);
            }
            else if (travel.sqrMagnitude > 0)
            {
                body.MovePosition(Step(travel));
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
            float duration = work == Outcome.None ? .25f : .44f;
            float hop = Mathf.Sin(actionTime * Mathf.PI / duration);
            if (tool)
            {
                tool.enabled = actionTime > 0 && work != Outcome.None;
                if (tool.enabled)
                {
                    float side = bodyArt.flipX ? -1 : 1;
                    tool.flipX = side < 0;
                    float lift = work == Outcome.Harvest ? .5f - actionTime : -.26f * hop;
                    tool.transform.localPosition = new Vector3(side * (.38f + .15f * hop), .5f + lift, 0);
                    tool.transform.localRotation = Quaternion.Euler(0, 0, side * (work == Outcome.Harvest ? 9 : -65) * hop);
                }
            }
            float sway = stepTime == 0 ? 0 : Mathf.Sin(stepTime * 16);
            bodyArt.transform.localPosition = Vector3.up * (.04f * Mathf.Abs(sway) + (work == Outcome.None ? .09f : -.08f) * hop + (farm.journey.mounted ? .26f : 0));
            bodyArt.transform.localRotation = Quaternion.Euler(0, 0, 3 * sway - 12 * hop);
            if (blade) Swing(dt);
        }

        float swing;

        // The sword sweeps once around the player when the ward is cast.
        public void Slash()
        {
            if (!blade)
            {
                crescent = Art.Place(transform, "Sword trail", Art.SpiritArt(39), Vector2.zero, Vector2.one * (Battle.Range * 1.94f), 1949);
                blade = Art.Place(transform, "Sword", Art.SpiritArt(18), Vector2.zero, Vector2.one * .8f, 1950);
                blade.enabled = false;
            }
            swing = .30f;
            Act();
        }

        void Swing(float dt)
        {
            blade.enabled = crescent.enabled = swing > 0;
            if (swing <= 0) return;
            swing -= dt;
            float turn = (1 - swing / .30f) * 380 - 60;
            blade.transform.localPosition = Quaternion.Euler(0, 0, -turn) * Vector3.up * 1.05f + Vector3.up * .45f;
            blade.transform.localRotation = Quaternion.Euler(0, 0, -turn - 45);
            crescent.transform.localPosition = Vector3.up * .3f;
            crescent.transform.localRotation = Quaternion.Euler(0, 0, -turn - 15);
            crescent.color = Ui.Alpha(Color.white, Mathf.Clamp01(swing * 7) * .78f);
        }
    }
}
