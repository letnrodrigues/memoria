using System;
using System.Collections.Generic;
using UnityEngine;

public class GameGrid : MonoBehaviour
{
    [SerializeField] private UnityEngine.GameObject gridObject;

    public List<Vector3> Positions { get; private set; }

    public Vector3 GetPositionAt(int index)
    {
        return Positions[index];
    }

    public void GeneratePositions(int nObjects, float xSpacing = 0.6f, float ySpacing = 0.7f)
    {
        Positions = new();

        float objWidth = gridObject.GetComponent<SpriteRenderer>().size.x * gridObject.transform.localScale.x;
        float objHeight = gridObject.GetComponent<SpriteRenderer>().size.y * gridObject.transform.localScale.y;

        float totalWidth = GetComponent<RectTransform>().rect.width;
        float totalHeight = GetComponent<RectTransform>().rect.height;

        int maxCols = Math.Max(1, (int)Math.Floor((totalWidth + xSpacing) / (objWidth + xSpacing)));
        int nRows = (int)Math.Ceiling((double)nObjects / maxCols);

        // Distribute objects evenly between rows
        int objectsPerRow = nObjects / nRows;
        int extraObjects = nObjects % nRows;

        float gridHeight = (nRows * objHeight) + ((nRows - 1) * ySpacing);
        float yStart = (gridHeight / 2f) - (objHeight / 2f);

        float zStart = -0.002799f;

        int currentIndex = 0;
        for (int row = 0; row < nRows; row++)
        {
            // Distribute remaining objects among the first rows
            int amountInCurrentRow = objectsPerRow + (row < extraObjects ? 1 : 0);

            float currentRowWidth = (amountInCurrentRow * objWidth) + ((amountInCurrentRow - 1) * xSpacing);
            float xStart = -(currentRowWidth / 2f) + (objWidth / 2f);

            for (int col = 0; col < amountInCurrentRow; col++)
            {
                float x = xStart + col * (objWidth + xSpacing);
                float y = yStart - row * (objHeight + ySpacing);

                Vector3 position = new(x, y, zStart);
                Positions.Add(position);

                currentIndex++;
                // Debug
                // GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                // sphere.transform.position = position;
            }
        }
    }
}
