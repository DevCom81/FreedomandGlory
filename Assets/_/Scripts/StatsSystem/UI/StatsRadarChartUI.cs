using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsRadarChartUI : MonoBehaviour
{
    [SerializeField] private CanvasRenderer canvasRenderer;
    [SerializeField] private Material material;
    [SerializeField] private float radarRadius = 148f;

    [SerializeField] private Color level1;
    [SerializeField] private Color level2;
    [SerializeField] private Color level3;

    [SerializeField] private TMP_Text gunnerText;
    [SerializeField] private TMP_Text carpenterText;
    [SerializeField] private TMP_Text plumberText;
    [SerializeField] private TMP_Text helmsmanText;
    [SerializeField] private TMP_Text firefighterText;

    private Dictionary<int, Color> levelColors;

    private void Awake()
    {
        CreateDictionary();
    }

    private void OnValidate()
    {
        CreateDictionary();
    }

    private void CreateDictionary()
    {
        levelColors = new Dictionary<int, Color>
        {
            { 1, level1 },
            { 2, level2 },
            { 3, level3 }
        };
    }

    public void SetStats(Levels stats)
    {
        UpdateStatsVisual(stats);
    }

    private void UpdateStatsVisual(Levels stats)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[6];
        Vector2[] uv = new Vector2[6];
        int[] triangles = new int[3 * 5];

        float angleStep = 360f / 5f;
        int maxLevel = Levels.MAX_LEVEL;

        gunnerText.color = levelColors[stats.GetStatMultiplier(Stats.Gunner)];
        carpenterText.color = levelColors[stats.GetStatMultiplier(Stats.Carpenter)];
        plumberText.color = levelColors[stats.GetStatMultiplier(Stats.Plumber)];
        helmsmanText.color = levelColors[stats.GetStatMultiplier(Stats.Helmsman)];
        firefighterText.color = levelColors[stats.GetStatMultiplier(Stats.Firefighter)];

        Vector3 gunnerVertex = Quaternion.Euler(0, 0, -angleStep * 0) * Vector3.up * radarRadius * Mathf.Clamp01((float)stats.GetStatLevel(Stats.Gunner) / maxLevel);
        int gunnerVertexIndex = 1;
        Vector3 carpenterVertex = Quaternion.Euler(0, 0, -angleStep * 1) * Vector3.up * radarRadius * Mathf.Clamp01((float)stats.GetStatLevel(Stats.Carpenter) / maxLevel);
        int carpenterVertexIndex = 2;
        Vector3 plumberVertex = Quaternion.Euler(0, 0, -angleStep * 2) * Vector3.up * radarRadius * Mathf.Clamp01((float)stats.GetStatLevel(Stats.Plumber) / maxLevel);
        int plumberVertexIndex = 3;
        Vector3 helmsmanVertex = Quaternion.Euler(0, 0, -angleStep * 3) * Vector3.up * radarRadius * Mathf.Clamp01((float)stats.GetStatLevel(Stats.Helmsman) / maxLevel);
        int helmsmanVertexIndex = 4;
        Vector3 firefighterVertex = Quaternion.Euler(0, 0, -angleStep * 4) * Vector3.up * radarRadius * Mathf.Clamp01((float)stats.GetStatLevel(Stats.Firefighter) / maxLevel);
        int firefighterVertexIndex = 5;

        vertices[0] = new Vector3(0, 0, 0);
        vertices[gunnerVertexIndex] = gunnerVertex;
        vertices[carpenterVertexIndex] = carpenterVertex;
        vertices[plumberVertexIndex] = plumberVertex;
        vertices[helmsmanVertexIndex] = helmsmanVertex;
        vertices[firefighterVertexIndex] = firefighterVertex;

        uv[0] = Vector2.zero;
        uv[gunnerVertexIndex] = Vector2.one;
        uv[carpenterVertexIndex] = Vector2.one;
        uv[plumberVertexIndex] = Vector2.one;
        uv[helmsmanVertexIndex] = Vector2.one;
        uv[firefighterVertexIndex] = Vector2.one;

        triangles[0] = 0;
        triangles[1] = 1;
        triangles[2] = 2;

        triangles[3] = 0;
        triangles[4] = 2;
        triangles[5] = 3;

        triangles[6] = 0;
        triangles[7] = 3;
        triangles[8] = 4;

        triangles[9] = 0;
        triangles[10] = 4;
        triangles[11] = 5;

        triangles[12] = 0;
        triangles[13] = 5;
        triangles[14] = 1;

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        canvasRenderer.SetMesh(mesh);
        canvasRenderer.SetMaterial(material, null);
    }
}
