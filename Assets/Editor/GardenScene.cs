using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace CelestialFarm.Editor
{
    // Lays out the valley and the altar above the clouds once: soil grid, places, scenery, walls, lights and the two actors.
    // The saved scene is what the game uses, so everything can be moved by hand in the Editor afterwards.
    static class GardenScene
    {
        const string SeasonalPath = "Assets/Art/Seasonal.mat";
        static readonly Color Lantern = Art.ColorOf("FFB45E"), Jade = Art.ColorOf("5FE6E0"), Violet = Art.ColorOf("B04CFF"), Fire = Art.ColorOf("FF7A3C");
        static Transform scenery;
        static Material seasonal;

        public static Material Seasonal
        {
            get
            {
                seasonal = AssetDatabase.LoadAssetAtPath<Material>(SeasonalPath);
                if (seasonal) return seasonal;
                seasonal = new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Shaders/Seasonal.shader"));
                AssetDatabase.CreateAsset(seasonal, SeasonalPath);
                return seasonal;
            }
        }

        public static void Build(Landscape landscape, SpriteRenderer backdrop)
        {
            backdrop.sharedMaterial = Seasonal;
            Art.Size(backdrop, new Vector2(Landscape.Width, Landscape.Height));
            var map = Soil();
            scenery = new GameObject("Scenery").transform;
            Places();
            Plaza();
            Trees();
            Edges();
            Walls();
            Summit();
            Actors(map, landscape);
        }

        static GardenMap Soil()
        {
            var grid = new GameObject("Garden Grid", typeof(Grid)).GetComponent<Grid>();
            grid.cellSize = new Vector3(1.6f, 1.32f, 0);
            grid.transform.position = new Vector3(-.8f, -.66f, 0);
            var tiles = new GameObject("Soil", typeof(Tilemap), typeof(TilemapRenderer));
            tiles.transform.SetParent(grid.transform, false);
            var map = new GameObject("Garden", typeof(GardenMap), typeof(GardenController)).GetComponent<GardenMap>();
            map.soil = tiles.GetComponent<Tilemap>();
            map.dry = new TileBase[3];
            map.watered = new TileBase[3];
            for (int i = 0; i < 3; i++)
            {
                map.dry[i] = SoilArt.Create(false, i);
                map.watered[i] = SoilArt.Create(true, i);
            }
            for (int i = 0; i < Beds.Starting; i++) map.soil.SetTile(GardenMap.Cell(i), map.dry[(i + i / 3) % 3]);
            map.weedArt = new[] { Picture("CoDai1"), Picture("CoDai2"), Picture("CoDai3") };
            map.signArt = Picture("BienGo");
            return map;
        }

        static Sprite Picture(string art)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtImporter.Props + art + ".png");
            if (!sprite) throw new BuildFailedException("Missing scenery picture " + art);
            return sprite;
        }

        // x, y is where it touches the ground. A size of zero means one can walk over it.
        static GameObject Prop(string art, float x, float y, float width = 0, float depth = 0, bool flip = false)
        {
            var obj = new GameObject(art, typeof(SpriteRenderer));
            obj.transform.SetParent(scenery);
            obj.transform.position = new Vector3(x, y, 0);
            var picture = obj.GetComponent<SpriteRenderer>();
            picture.sprite = Picture(art);
            picture.sharedMaterial = Seasonal;
            picture.sortingOrder = Art.Depth(y);
            picture.flipX = flip;
            if (width <= 0) return obj;
            var box = obj.AddComponent<BoxCollider2D>();
            box.size = new Vector2(width, depth);
            box.offset = new Vector2(0, depth / 2 + .04f);
            return obj;
        }

        static Station Place(GameObject at, Place place, Rect area, Vector2 stand, float label = 0)
        {
            var station = at.AddComponent<Station>();
            station.place = place;
            station.area = area;
            station.stand = stand;
            station.label = label > 0 ? label : area.yMax;
            return station;
        }

        static void Light(GameObject at, float x, float y, Color color, float radius, bool always = false)
        {
            var spot = new GameObject("Light", typeof(LightSpot)).GetComponent<LightSpot>();
            spot.transform.SetParent(at.transform, false);
            spot.transform.localPosition = new Vector3(x, y, 0);
            spot.color = color;
            spot.radius = radius;
            spot.always = always;
        }

        static void Move(GameObject at, float x, float y, Motion motion, float rate = 1)
        {
            var part = new GameObject(motion.ToString(), typeof(Ornament)).GetComponent<Ornament>();
            part.transform.SetParent(at.transform, false);
            part.transform.localPosition = new Vector3(x, y, 0);
            part.motion = motion;
            part.rate = rate;
        }

        static void Places()
        {
            var house = new GameObject("Dược Các");
            house.transform.SetParent(scenery);
            house.transform.position = new Vector3(-11.6f, 4.6f, 0);
            Place(house, CelestialFarm.Place.Shop, new Rect(-2.5f, .3f, 3.7f, 3.1f), new Vector2(.3f, -.75f), .75f);
            Light(house, -1.12f, 1.68f, Lantern, 1.5f);
            Light(house, .78f, 2.05f, Lantern, 1.5f);
            Light(house, -.3f, 1.35f, Lantern, 2.2f);

            Place(Prop("BangDonHang", -8.3f, 3.75f, 1.6f, .35f), CelestialFarm.Place.Orders, new Rect(-1, 0, 2, 2.05f), new Vector2(0, -.65f));
            const float ahead = .7f;
            Place(Gate(Tribulation.GardenX, Tribulation.GardenY + ahead, 1), CelestialFarm.Place.Gate, new Rect(-1.15f, 0, 2.3f, 2.6f), new Vector2(0, -ahead));
            var globe = Prop("NhatQuy", -3.2f, 3.75f, 1.2f, .4f);
            Place(globe, CelestialFarm.Place.Sundial, new Rect(-.8f, 0, 1.6f, 2), new Vector2(0, -.65f));
            Light(globe, 0, 1.3f, Jade, .8f, true);
            var stele = Prop("BiaCanhGioi", -1.25f, 3.75f, 1.1f, .4f);
            Place(stele, CelestialFarm.Place.Stele, new Rect(-.7f, 0, 1.4f, 2), new Vector2(0, -.65f));
            Light(stele, 0, 1.28f, Jade, .8f, true);
            var pavilion = Prop("DinhToaThien", 2.4f, 3.2f, 3.6f, 1.35f);
            Place(pavilion, CelestialFarm.Place.Pavilion, new Rect(-2, 0, 4, 3.6f), new Vector2(0, -.4f), 2.75f);
            Light(pavilion, -1.7f, 2.02f, Lantern, 1.1f);
            Light(pavilion, 1.7f, 2.02f, Lantern, 1.1f);
            Place(Prop("MocNhan", 5.9f, 3.9f, .8f, .3f), CelestialFarm.Place.Dummy, new Rect(-.7f, 0, 1.4f, 1.85f), new Vector2(0, -.65f));
            Place(Prop("MocNhan", 7.3f, 3.9f, .8f, .3f, true), CelestialFarm.Place.Dummy, new Rect(-.7f, 0, 1.4f, 1.85f), new Vector2(0, -.65f));
            Prop("GiaBinhKhi", 8.8f, 4.35f, 1.5f, .3f);
            var spring = Prop("LinhTuyen", 10.55f, 3.75f, 1.9f, .9f);
            Place(spring, CelestialFarm.Place.Spring, new Rect(-1.1f, 0, 2.2f, 1.5f), new Vector2(0, -.55f));
            Light(spring, 0, .75f, Jade, 1.6f);

            var rift = Prop("KheYeuKhi", 10.45f, -5.15f);
            rift.GetComponent<SpriteRenderer>().sortingOrder = -90;
            Place(rift, CelestialFarm.Place.Rift, new Rect(-1.25f, 0, 2.5f, 1.75f), new Vector2(0, 2), 1.75f);
            Light(rift, 0, .9f, Violet, 1.9f, true);
            var flat = new GameObject("Swirl").transform;
            flat.SetParent(rift.transform, false);
            flat.localPosition = new Vector3(0, .86f, 0);
            flat.localScale = new Vector3(.92f, .5f, 1);
            Move(flat.gameObject, 0, 0, Motion.Spin);
            var swirl = Prop("XoayYeuKhi", 0, 0);
            swirl.GetComponent<SpriteRenderer>().sortingOrder = -89;
            swirl.transform.SetParent(flat.GetChild(0), false);
            swirl.transform.localPosition = new Vector3(0, -swirl.GetComponent<SpriteRenderer>().sprite.bounds.size.y / 2, 0);
        }

        static void Plaza()
        {
            var furnace = Prop("LoLuyenDan", 2.4f, -.85f, 1.8f, .7f);
            Place(furnace, CelestialFarm.Place.Furnace, new Rect(-1.15f, 0, 2.3f, 2.5f), new Vector2(0, -.6f));
            furnace.GetComponent<Station>().ruins = Picture("LoDanVo");
            Light(furnace, 0, .5f, Fire, 1.7f, true);
            Move(furnace, 0, 2.4f, Motion.Steam);
            Altar();
            foreach (var (x, y) in new[] { (.1f, 1.5f), (4.7f, 1.5f), (.1f, -1.75f), (4.7f, -1.75f) })
                Light(Prop("DenDa", x, y, .55f, .28f), 0, .92f, Lantern, 1.6f);
            foreach (var (x, y) in new[] { (-9.65f, 3.25f), (-4.45f, 3.25f), (4.85f, 3.25f), (9.35f, 3.25f), (-11.55f, -2.45f), (-4.25f, -6.1f), (1.35f, -6.1f), (4.1f, -5.25f), (9.4f, -3.35f) })
                Light(Prop("DenLong", x, y, .3f, .25f), .22f, 1.36f, Lantern, 1.7f);
            var incense = Prop("LuHuong", .05f, 3.7f, .7f, .3f);
            Move(incense, 0, .95f, Motion.Steam, .7f);
        }

        // The frame has a round opening. The storm turns behind it, so the swirl is a picture of its own.
        static GameObject Gate(float x, float y, float size)
        {
            const float middle = 1.346f, room = .84f;
            var gate = Prop("CongDoKiep", x, y, 1.9f, .3f);
            gate.transform.localScale = Vector3.one * size;
            Move(gate, 0, middle, Motion.Spin);
            var spin = gate.GetComponentInChildren<Ornament>();
            var swirl = Prop("XoayLoiKiep", 0, 0).GetComponent<SpriteRenderer>();
            swirl.sortingOrder = Art.Depth(y) - 1;
            swirl.transform.SetParent(spin.transform, false);
            swirl.transform.localScale = Vector3.one * room;
            swirl.transform.localPosition = new Vector3(0, -swirl.sprite.bounds.size.y / 2 * room, 0);
            Light(gate, 0, middle, Violet, 1.9f, true);
            var portal = gate.AddComponent<Portal>();
            portal.swirl = swirl;
            portal.spin = spin;
            portal.glow = gate.GetComponentInChildren<LightSpot>();
            return gate;
        }

        // Another painting far beside the garden: a terrace above the clouds with the altar, six pillars and the way back.
        static void Summit()
        {
            var garden = scenery;
            scenery = new GameObject("Tribulation altar").transform;
            var sky = new GameObject("Summit background", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            sky.transform.SetParent(scenery);
            sky.transform.position = Landscape.Summit;
            sky.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Summit.png");
            if (!sky.sprite) throw new BuildFailedException("Backdrop import failed for Summit");
            sky.sortingOrder = -200;
            Art.Size(sky, new Vector2(Landscape.Width, Landscape.Height));

            Place(Gate(57.55f, 1.3f, .9f), CelestialFarm.Place.Return, new Rect(-1.1f, 0, 2.2f, 2.4f), new Vector2(0, -.6f), 2.2f);
            var dais = new GameObject("Dais");
            dais.transform.SetParent(scenery);
            dais.transform.position = new Vector3(Tribulation.AltarX, Tribulation.AltarY, 0);
            Place(dais, CelestialFarm.Place.Dais, new Rect(-1.25f, -.7f, 2.5f, 1.4f), Vector2.zero, 1.35f);

            var view = scenery.gameObject.AddComponent<ThunderAltar>();
            view.eye = new GameObject("Eye of the storm").transform;
            view.eye.SetParent(scenery);
            view.eye.position = new Vector3(Landscape.Summit.x, Landscape.Summit.y + 3.85f, 0);
            // Clockwise from the back right, so the light walks once around the hero.
            var spots = new[] { (62.15f, 1.85f), (63.45f, 1.12f), (63.9f, -.6f), (62.64f, -1.66f), (57.36f, -1.66f), (56.1f, -.6f) };
            view.pillars = new SpriteRenderer[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                view.pillars[i] = Prop("LoiTru", spots[i].Item1, spots[i].Item2).GetComponent<SpriteRenderer>();
                view.pillars[i].transform.localScale = Vector3.one * .8f;
            }
            // The seasons of the garden do not reach up here.
            var plain = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            foreach (var picture in scenery.GetComponentsInChildren<SpriteRenderer>()) picture.sharedMaterial = plain;
            scenery = garden;
        }

        // Whoever is killed wakes up in front of it.
        static void Altar()
        {
            const float ahead = .55f;
            var altar = Prop("TeDan", FarmState.AltarX, FarmState.AltarY + ahead, 1.4f, .5f);
            altar.transform.localScale = Vector3.one * .9f;
            Place(altar, CelestialFarm.Place.Altar, new Rect(-.8f, 0, 1.6f, 1.9f), new Vector2(0, -ahead));
            Light(altar, 0, 1.3f, Jade, 1.3f, true);
        }

        static void Trees()
        {
            foreach (var (art, x, y) in new[]
            {
                ("CayQua", -9.75f, 5.2f), ("CayDao", -7.1f, 5.3f), ("CayTung", -4.4f, 5.35f), ("CayQua", -.2f, 5.35f), ("CayDao", 5.0f, 5.3f), ("CayPhong", 8.1f, 5.4f),
                ("CayTung", -8.5f, -6.25f), ("CayDao", -4.9f, -6.9f), ("CayQua", .4f, -6.95f), ("CayPhong", 4.9f, -6.55f), ("CayTung", 7.35f, -6.85f), ("CayDao", 9.5f, -6.6f)
            }) Prop(art, x, y, .5f, .3f);
            foreach (var (art, x, y) in new[]
            {
                ("BuiHoa", -8.4f, 5.45f), ("BuiXanh", -5.7f, 5.45f), ("BuiTrang", -2.9f, 5.4f), ("BuiXanh", 9.55f, 5.35f),
                ("BuiXanh", -7.25f, -6.5f), ("BuiTrang", -3.4f, -6.75f), ("BuiHoa", 6.1f, -6.6f), ("BuiXanh", 8.5f, -6.75f)
            }) Prop(art, x, y, 1.1f, .35f);
            foreach (var (art, x, y) in new[]
            {
                ("HoaHong", -6.2f, 5.35f), ("HoaTim", -1.55f, 5.3f), ("HoaVang", -12.0f, 4.05f), ("HoaDo", 11.1f, 2.45f), ("HoaTim", -.25f, 1.95f), ("HoaVang", -.3f, -2.15f),
                ("HoaHong", 5.15f, -2.2f), ("HoaDo", -9.65f, -6.5f), ("HoaVang", 6.9f, -5.55f), ("HoaHong", 3.05f, 4.95f), ("HoaDo", 1.75f, 4.95f),
                ("HoaHong", -10.9f, -6.05f), ("HoaTim", 8.95f, -5.75f)
            }) Prop(art, x, y);
        }

        static void Edges()
        {
            Prop("BuNhin", -9.75f, -5.05f, .4f, .25f);
            Prop("ToOng", -11.75f, 3.35f, .9f, .3f);
            Prop("ToOng", -11.95f, 2.75f, .9f, .3f);
            Prop("ThungNuoc", -11.25f, 2.3f, .8f, .3f);
            Prop("XeCutKit", 7.9f, -5.75f, 1.5f, .35f);
            Prop("GianPhoi", 5.6f, -6.05f, 2.3f, .3f);
            Prop("VoRuou", -.85f, -6.6f, .7f, .3f);
            Prop("ThungNuoc", -.35f, -6.1f, .8f, .3f);
            Prop("BanDa", -2.05f, -6.75f, 1.7f, .35f);
            Prop("CoDao", -7.0f, -6.35f, .25f, .2f);
            Prop("CoDao", -5.55f, -6.35f, .25f, .2f);
            Prop("CoXanh", 1.95f, -6.4f, .25f, .2f);
            Prop("CoXanh", 3.6f, -6.4f, .25f, .2f);
            Prop("CoDao", 6.55f, 5.0f, .25f, .2f);
            Prop("CoXanh", 11.75f, 4.75f, .25f, .2f);
            Prop("Da2", 11.35f, 5.35f, 1.1f, .35f);
            Prop("Da1", -11.35f, -5.55f, 1.1f, .35f);
            Prop("Da3", 11.15f, -6.35f, 1.1f, .35f);
            foreach (var (x, y) in new[] { (11.65f, -5.15f), (9.05f, -5.0f) })
            {
                var crystal = Prop("LinhThach", x, y, 1, .3f);
                crystal.transform.localScale = Vector3.one * .62f;
                crystal.AddComponent<Ornament>().motion = Motion.Pulse;
                Light(crystal, 0, .8f, Jade, 1.8f, true);
            }
            // The landing over the pond lies flat, so the player always stands on top of it.
            Prop("CauGo", 12.55f, -1.05f).GetComponent<SpriteRenderer>().sortingOrder = -100;
            var lantern = new GameObject("Stone lantern in the painting");
            lantern.transform.SetParent(scenery);
            lantern.transform.position = new Vector3(11.8f, 6.45f, 0);
            Light(lantern, 0, 0, Lantern, 1.6f);
        }

        static void Walls()
        {
            var walls = new GameObject("Solid boundaries").transform;
            Wall(walls, "Bamboo", -14.4f, -8, -12.2f, 4.7f);
            Wall(walls, "Herbalist house", -14.4f, 4.75f, -10.45f, 8);
            Wall(walls, "North fence", -14.4f, 5.65f, 14.4f, 8);
            Wall(walls, "South fence", -14.4f, -8, 14.4f, -6.3f);
            Wall(walls, "Pond north of the landing", 11.95f, .1f, 14.4f, 8);
            Wall(walls, "Pond south of the landing", 11.95f, -8, 14.4f, -.95f);
            Wall(walls, "End of the landing", 13.45f, -1, 14.4f, .2f);
            Wall(walls, "Old tree in the south-west", -14.4f, -8, -10.1f, -5.45f);
            Wall(walls, "Old tree in the south-east", 11, -8, 14.4f, -5.5f);
        }

        static void Wall(Transform parent, string label, float left, float bottom, float right, float top)
        {
            var box = new GameObject(label, typeof(BoxCollider2D)).GetComponent<BoxCollider2D>();
            box.transform.SetParent(parent);
            box.transform.position = new Vector3((left + right) / 2, (bottom + top) / 2, 0);
            box.size = new Vector2(right - left, top - bottom);
        }

        static void Actors(GardenMap map, Landscape landscape)
        {
            var player = Actor("Herbalist", false);
            var child = new GameObject("Appearance", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            child.transform.SetParent(player.transform, false);
            const string idlePath = "Assets/Prefabs/Idle.asset";
            var idle = AssetDatabase.LoadAssetAtPath<Sprite>(idlePath);
            if (!idle)
            {
                idle = Art.Hero(0, 0);
                AssetDatabase.CreateAsset(idle, idlePath);
            }
            child.sprite = idle;
            child.sortingOrder = 100;
            player.AddComponent<PlayerMotor>().bodyArt = child;
            if (!PrefabUtility.SaveAsPrefabAssetAndConnect(player, "Assets/Prefabs/Herbalist.prefab", InteractionMode.AutomatedAction))
                throw new BuildFailedException("Player prefab failed");
            player.transform.position = new Vector3(-3.2f, -2.6f, 0);
            var monster = Actor("Monster", true);
            monster.AddComponent<Monster>();
            var enemy = PrefabUtility.SaveAsPrefabAsset(monster, "Assets/Prefabs/Monster.prefab");
            Object.DestroyImmediate(monster);

            var game = map.GetComponent<GardenController>();
            game.map = map;
            game.player = player.GetComponent<PlayerMotor>();
            game.landscape = landscape;
            game.monsterPrefab = enemy.GetComponent<Monster>();
        }

        static GameObject Actor(string name, bool enemy)
        {
            var obj = new GameObject(name, typeof(Rigidbody2D), typeof(CircleCollider2D));
            var body = obj.GetComponent<Rigidbody2D>();
            body.gravityScale = 0;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.bodyType = enemy ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            var hitbox = obj.GetComponent<CircleCollider2D>();
            hitbox.radius = enemy ? .30f : .23f;
            hitbox.isTrigger = enemy;
            return obj;
        }
    }
}
