using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10)]
public class SpriteSwarmController : MonoBehaviour
{
    [SerializeField] private int spriteCount = 100;
    [SerializeField] private float minSpeed = 1.5f;
    [SerializeField] private float maxSpeed = 3.5f;
    [SerializeField] private Vector2 spriteScaleRange = new Vector2(0.35f, 0.9f);
    [SerializeField] private Vector2 spawnPadding = new Vector2(0.5f, 0.5f);

    private Camera mainCamera;
    private bool createdCamera;

    private struct SpriteAgent
    {
        public Transform Transform;
        public Vector2 Direction;
        public float Speed;
        public Vector2 HalfExtents;
    }

    private SpriteAgent[] agents;
    private readonly List<Texture2D> allocatedTextures = new List<Texture2D>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoBootstrap()
    {
        if (FindObjectOfType<SpriteSwarmController>() == null)
        {
            var controller = new GameObject(nameof(SpriteSwarmController));
            controller.AddComponent<SpriteSwarmController>();
        }
    }

    private void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            var cameraObject = new GameObject("Main Camera");
            mainCamera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            createdCamera = true;
        }

        mainCamera.orthographic = true;
        if (mainCamera.orthographicSize <= 0f)
        {
            mainCamera.orthographicSize = 5f;
        }

        if (createdCamera)
        {
            Vector3 cameraPosition = mainCamera.transform.position;
            cameraPosition.z = -10f;
            mainCamera.transform.position = cameraPosition;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = Color.black;
        }

        SpawnAgents();
    }

    private void OnDestroy()
    {
        for (int i = 0; i < allocatedTextures.Count; i++)
        {
            if (allocatedTextures[i] != null)
            {
                Destroy(allocatedTextures[i]);
            }
        }

        allocatedTextures.Clear();
    }

    private void SpawnAgents()
    {
        agents = new SpriteAgent[spriteCount];

        for (int i = 0; i < spriteCount; i++)
        {
            var agentObject = new GameObject($"SpriteAgent_{i:000}");
            agentObject.transform.SetParent(transform);

            var renderer = agentObject.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateProceduralSprite(i);
            renderer.sortingOrder = i;

            float scale = Random.Range(spriteScaleRange.x, spriteScaleRange.y);
            agentObject.transform.localScale = Vector3.one * scale;

            Vector2 halfExtents = GetSpriteHalfExtents(renderer);
            Vector2 position = GetRandomSpawnPosition(halfExtents);
            agentObject.transform.position = position;

            Vector2 direction = Random.insideUnitCircle.normalized;
            if (direction == Vector2.zero)
            {
                direction = Vector2.right;
            }

            float speed = Random.Range(minSpeed, maxSpeed);

            agents[i] = new SpriteAgent
            {
                Transform = agentObject.transform,
                Direction = direction,
                Speed = speed,
                HalfExtents = halfExtents
            };
        }
    }

    private static Vector2 GetSpriteHalfExtents(SpriteRenderer renderer)
    {
        var bounds = renderer.sprite.bounds.extents;
        Vector3 scale = renderer.transform.lossyScale;
        bounds = new Vector3(bounds.x * scale.x, bounds.y * scale.y, 0f);
        return new Vector2(bounds.x, bounds.y);
    }

    private Sprite CreateProceduralSprite(int index)
    {
        const int textureSize = 48;
        var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        var baseColor = Random.ColorHSV(0f, 1f, 0.5f, 0.9f, 0.6f, 1f);
        var pixels = new Color[textureSize * textureSize];
        float noiseSeed = index * 0.173f;

        for (int y = 0; y < textureSize; y++)
        {
            float ny = (y / (float)textureSize) * 3.5f + noiseSeed;
            for (int x = 0; x < textureSize; x++)
            {
                float nx = (x / (float)textureSize) * 3.5f + noiseSeed;
                float noise = Mathf.PerlinNoise(nx, ny);
                Color tint = Color.Lerp(baseColor * 0.35f, baseColor, noise);
                tint.a = 1f;
                pixels[y * textureSize + x] = tint;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        allocatedTextures.Add(texture);

        return Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f), textureSize);
    }

    private Vector2 GetRandomSpawnPosition(Vector2 halfExtents)
    {
        Bounds worldBounds = GetCameraBounds();

        float minX = worldBounds.min.x + spawnPadding.x + halfExtents.x;
        float maxX = worldBounds.max.x - spawnPadding.x - halfExtents.x;
        float minY = worldBounds.min.y + spawnPadding.y + halfExtents.y;
        float maxY = worldBounds.max.y - spawnPadding.y - halfExtents.y;

        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }

    private Bounds GetCameraBounds()
    {
        float height = mainCamera.orthographicSize * 2f;
        float width = height * Mathf.Max(mainCamera.aspect, 0.01f);
        return new Bounds(mainCamera.transform.position, new Vector3(width, height, 0f));
    }

    private void Update()
    {
        if (agents == null || agents.Length == 0)
        {
            return;
        }

        Bounds worldBounds = GetCameraBounds();
        float minX = worldBounds.min.x;
        float maxX = worldBounds.max.x;
        float minY = worldBounds.min.y;
        float maxY = worldBounds.max.y;

        for (int i = 0; i < agents.Length; i++)
        {
            SpriteAgent agent = agents[i];
            if (agent.Transform == null)
            {
                continue;
            }

            Vector3 position = agent.Transform.position;
            position += (Vector3)(agent.Direction * agent.Speed * Time.deltaTime);

            bool bounced = false;

            if (position.x - agent.HalfExtents.x <= minX || position.x + agent.HalfExtents.x >= maxX)
            {
                agent.Direction.x = -agent.Direction.x;
                position.x = Mathf.Clamp(position.x, minX + agent.HalfExtents.x, maxX - agent.HalfExtents.x);
                bounced = true;
            }

            if (position.y - agent.HalfExtents.y <= minY || position.y + agent.HalfExtents.y >= maxY)
            {
                agent.Direction.y = -agent.Direction.y;
                position.y = Mathf.Clamp(position.y, minY + agent.HalfExtents.y, maxY - agent.HalfExtents.y);
                bounced = true;
            }

            if (bounced)
            {
                agent.Direction.Normalize();
            }

            agent.Transform.position = position;
            agents[i] = agent;
        }
    }
}
