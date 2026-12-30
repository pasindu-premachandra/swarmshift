using UnityEngine;

// The Home scene's picture: the mothership with a stream of drones that change colour on the way up.
public class HomeShow : MonoBehaviour
{
    const int Ranks = 14;
    const float RankGap = 0.82f;
    const float Speed = 3f;
    const float FlightHeight = 1.2f;

    static readonly Bounds WorldBounds = new Bounds(new Vector3(0f, 1f, 18f), new Vector3(14f, 8f, 50f));

    [SerializeField] Mothership mothership;
    [SerializeField] Material unitMaterial;

    readonly InstanceBatch[] batches = new InstanceBatch[4];

    void Awake()
    {
        for (int i = 0; i < batches.Length; i++)
        {
            batches[i] = new InstanceBatch(SpecMeshData.ArrowDarts[i].ToMesh(), unitMaterial, Ranks * Swarm.BayAbreast);
        }
    }

    void Update()
    {
        foreach (InstanceBatch batch in batches)
        {
            batch.Clear();
        }
        float moved = Time.time * Speed % RankGap;
        for (int rank = 0; rank < Ranks; rank++)
        {
            for (int slot = -1; slot <= 1; slot++)
            {
                float z = mothership.NoseZ + moved + rank * RankGap;
                InstanceBatch batch = batches[Mathf.Min(3, rank / 4)];
                batch.Add(Matrix4x4.Translate(new Vector3(mothership.X + slot * Swarm.BaySpacing, FlightHeight, z)), Vector4.one);
            }
        }
        foreach (InstanceBatch batch in batches)
        {
            batch.Draw(WorldBounds);
        }
    }
}
