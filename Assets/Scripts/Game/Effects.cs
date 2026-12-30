using UnityEngine;

// Contact sparks (DESIGN 17.3): a star that grows and shrinks, with six shards thrown out of it. One pool, two instanced draws.
public class Effects
{
    struct Spark
    {
        public Vector3 place;
        public Vector4 star;
        public Vector4 shardA;
        public Vector4 shardB;
        public float size;
        public float life;
        public float age;
        public float turn;
    }

    const int Capacity = 24; // DESIGN 17.2: the most on screen
    const int Shards = 6;
    const float ShardReach = 0.715f; // 1.43 across with shards
    const float PopTime = 0.16f;
    const float TradeTime = 0.4f;

    readonly Spark[] sparks = new Spark[Capacity];
    readonly InstanceBatch stars;
    readonly InstanceBatch shards;
    readonly Transform view;
    int next;

    public Effects(Material material, Transform view)
    {
        var star = new MeshBuilder();
        star.FlatPolygon(Vector3.zero, 0.5f, 4, 0f, Color.white);
        star.FlatPolygon(Vector3.zero, 0.36f, 4, 45f, Color.white);
        stars = new InstanceBatch(star.ToMesh("Spark Star"), material, Capacity * 2);

        var shard = new MeshBuilder();
        shard.FlatPolygon(Vector3.zero, 0.1f, 3, 90f, Color.white);
        shards = new InstanceBatch(shard.ToMesh("Spark Shard"), material, Capacity * Shards);
        this.view = view;
    }

    // Same colour: one colour. A trade alternates the two colours and lasts longer.
    public void Contact(Vector3 place, UnitColour mite, UnitColour drone, float size)
    {
        Color one = Palette.Unit(mite);
        Add(place, one, Palette.Unit(drone), size, mite == drone ? PopTime : TradeTime);
    }

    public void Burst(Vector3 place, Color colour, Color second, float size)
    {
        Add(place, colour, second, size, TradeTime);
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < Capacity; i++)
        {
            sparks[i].age += deltaTime;
        }
    }

    public void Draw(Bounds worldBounds)
    {
        stars.Clear();
        shards.Clear();
        for (int i = 0; i < Capacity; i++)
        {
            Spark spark = sparks[i];
            if (spark.age >= spark.life)
            {
                continue;
            }

            float t = spark.age / spark.life;
            float star = spark.size * (t < 0.3f ? Mathf.Lerp(0.6f, 1f, t / 0.3f) : Mathf.Lerp(1f, 0f, (t - 0.3f) / 0.7f));
            Quaternion facing = view.rotation;
            stars.Add(Matrix4x4.TRS(spark.place, facing, Vector3.one * star), spark.star);
            stars.Add(Matrix4x4.TRS(spark.place - view.forward * 0.05f, facing, Vector3.one * (star * 0.5f)), Vector4.one);

            float reach = spark.size * ShardReach * (1f - (1f - t) * (1f - t));
            for (int k = 0; k < Shards; k++)
            {
                float angle = spark.turn + k * Mathf.PI * 2f / Shards;
                Vector3 offset = (view.right * Mathf.Cos(angle) + view.up * Mathf.Sin(angle)) * reach;
                shards.Add(Matrix4x4.TRS(spark.place + offset, facing, Vector3.one * (spark.size * (1.2f - t))), k % 2 == 0 ? spark.shardA : spark.shardB);
            }
        }
        stars.Draw(worldBounds);
        shards.Draw(worldBounds);
    }

    void Add(Vector3 place, Color colour, Color second, float size, float life)
    {
        sparks[next] = new Spark
        {
            place = place,
            star = MeshBuilder.ToShaderColour(colour),
            shardA = MeshBuilder.ToShaderColour(colour),
            shardB = MeshBuilder.ToShaderColour(second),
            size = size,
            life = life,
            turn = next * 0.7f
        };
        next = (next + 1) % Capacity; // the oldest spark gives way
    }
}
