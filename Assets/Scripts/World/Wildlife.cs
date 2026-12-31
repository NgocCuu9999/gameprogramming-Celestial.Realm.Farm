using UnityEngine;

namespace CelestialFarm
{
    // Rabbits, chickens, a crane, butterflies and koi. They only live in the scene and are never saved.
    public sealed class Wildlife : MonoBehaviour
    {
        sealed class Animal
        {
            public int look;
            public Rect home;
            public Vector2 at, goal;
            public float speed, size, wait, step;
            public bool flies, swims;
            public SpriteRenderer body, shade;
        }

        Animal[] animals;
        SpriteRenderer fox;
        GardenController game;

        public void Init(GardenController controller)
        {
            game = controller;
            // Bạch Mi waits in front of the herb house.
            var den = new Vector2(-10.05f, 4.05f);
            Art.Place(transform, "Shadow", Art.Shadow, den, new Vector2(.94f, .24f), 5, Ui.Alpha(Ui.Deep, .43f));
            fox = Art.Place(transform, "Bạch Mi", Art.Item(Icon.Fox), den, Vector2.one * 1.15f, Art.Depth(den.y));
            var yard = new Rect(-11.9f, -5.2f, 1.6f, 1.6f);
            var pond = new Rect(12.5f, -4.4f, 1.3f, 8.6f);
            animals = new[]
            {
                Make(0, new Rect(-8.8f, -6.2f, 5.6f, .9f), 1.5f, .62f), Make(0, new Rect(4.4f, -6.2f, 6, 1), 1.5f, .62f),
                Make(0, new Rect(-9.8f, 4.5f, 5, .8f), 1.4f, .58f),
                Make(1, yard, .7f, .68f), Make(1, yard, .7f, .68f), Make(2, yard, .8f, .78f),
                Make(3, new Rect(8.6f, 4.6f, 2.9f, .7f), .5f, 1.35f),
                Make(4, new Rect(-9, -5.5f, 9, 9), 1.1f, .42f, true), Make(5, new Rect(0, -5.5f, 10, 9), 1.1f, .42f, true),
                Make(4, new Rect(3, 3, 8, 3), 1, .38f, true), Make(5, new Rect(-11, 2.5f, 9, 3), 1, .38f, true),
                Make(6, pond, .45f, .74f, false, true), Make(7, pond, .4f, .7f, false, true), Make(6, pond, .5f, .66f, false, true)
            };
        }

        Animal Make(int look, Rect home, float speed, float size, bool flies = false, bool swims = false)
        {
            var a = new Animal { look = look, home = home, speed = speed, size = size, flies = flies, swims = swims };
            a.at = a.goal = Somewhere(home);
            a.wait = Random.Range(0f, 3f);
            if (!swims) a.shade = Art.Place(transform, "Shade", Art.Shadow, a.at, new Vector2(.62f, .17f) * size, 6, Ui.Alpha(Ui.Deep, flies ? .22f : .4f));
            a.body = Art.Place(transform, "Animal " + look, Art.Animal(look, 0), a.at, Vector2.one * size, 0);
            if (swims) a.body.color = Ui.Alpha(Art.ColorOf("BFE9F0"), .78f);
            return a;
        }

        static Vector2 Somewhere(Rect home) => new Vector2(Random.Range(home.xMin, home.xMax), Random.Range(home.yMin, home.yMax));

        void Update()
        {
            if (animals == null || game.Paused) return;
            var sky = game.Farm.Sky;
            fox.transform.localPosition = new Vector3(-10.05f, 4.49f + .028f * Mathf.Sin(game.State.played * 3.3f), 0);
            bool sleep = sky.Night || sky.Season == Season.Winter || sky.Raining;
            foreach (var a in animals)
            {
                if (a.flies)
                {
                    a.body.enabled = a.shade.enabled = !sleep;
                    if (sleep) continue;
                }
                Move(a, Time.deltaTime);
            }
        }

        void Move(Animal a, float dt)
        {
            float time = game.State.played;
            bool scared = a.look == 0 && Vector2.Distance(a.at, game.player.Position) < 1.3f;
            if (scared && a.wait > 0)
            {
                a.wait = 0;
                a.goal = a.at.x < a.home.center.x ? new Vector2(a.home.xMax, a.at.y) : new Vector2(a.home.xMin, a.at.y);
            }
            bool moving = a.wait <= 0;
            if (moving)
            {
                a.at = Vector2.MoveTowards(a.at, a.goal, a.speed * (scared ? 2.2f : 1) * dt);
                a.step += dt * a.speed * 6;
                a.body.flipX = a.goal.x > a.at.x;
                if ((a.at - a.goal).sqrMagnitude < .001f)
                {
                    a.goal = Somewhere(a.home);
                    a.wait = a.flies || a.swims ? .1f : Random.Range(1.2f, 5);
                }
            }
            else a.wait -= dt;
            int frame = a.flies ? (int)(time * 9 + a.home.x) % 2 : a.swims ? (int)(time * 3 + a.size * 9) % 2 :
                moving ? (int)a.step % 2 : Mathf.Sin(time * .9f + a.home.y * 5 + a.size * 40) > .8f ? 1 : 0;
            a.body.sprite = Art.Animal(a.look, Mathf.Abs(frame));
            float lift = a.flies ? .6f + .22f * Mathf.Sin(time * 2.6f + a.home.x) : a.swims ? 0 :
                a.size * .42f + (moving && a.look == 0 ? .14f * Mathf.Abs(Mathf.Sin(a.step * 1.6f)) : 0);
            a.body.transform.localPosition = a.at + Vector2.up * lift;
            a.body.sortingOrder = a.swims ? -150 : Art.Depth(a.at.y) + (a.flies ? 30 : 0);
            if (a.shade) a.shade.transform.localPosition = a.at;
        }
    }
}
