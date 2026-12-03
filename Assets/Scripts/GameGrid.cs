using FishNet.Demo.HashGrid;
using UnityEngine;

public class GameGrid : MonoBehaviour{
    private int height = 10;
    private int width = 10;
    
    private float GameSpaceGrid = 10f;
    private float GridSpaceSize = 1.15f;

    [SerializeField] private GameObject gridCellPrefab;
    private GameObject[,] gameGrid;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateGrid();
    }

    private void CreateGrid(){
        gameGrid = new GameObject[height, width];
        if (gridCellPrefab == null){
            return;
        }

        for (int y = 0; y < height; y++){
            for (int x = 0; x < width; x++){
                gameGrid[x, y] = Instantiate(gridCellPrefab, new Vector3(x * GridSpaceSize, y * GridSpaceSize, 0),
                    Quaternion.identity);
                gameGrid[x, y].transform.parent = transform;
                gameGrid[x, y].gameObject.name = "Grid Space ( X: " + x.ToString() + " , Y: " + y.ToString()+")";
                
            }
        }
    }
}
