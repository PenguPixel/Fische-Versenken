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
                gameGrid[x,y].GetComponent<GridCell>().SetPosition(x,y);
                gameGrid[x, y].transform.parent = transform;
                gameGrid[x, y].gameObject.name = "Grid Space ( X: " + x.ToString() + " , Y: " + y.ToString()+")";
                
            }
        }
    }
    // Gets the gridPos from worldPos
    public Vector3Int GetGridPosFromWorld(Vector3 worldPosition){
        int x = Mathf.FloorToInt(worldPosition.x / GridSpaceSize);
        int y = Mathf.FloorToInt(worldPosition.y / GridSpaceSize);

        x = Mathf.Clamp(x, 0, width);
        y = Mathf.Clamp(y, 0, height);

        return new Vector3Int(x,y);
    }
    
    // Gets the worldPos of a gridPos
    public Vector3 GetWorldPosFromGridPos(Vector3Int gridPos){
        float x = gridPos.x * GridSpaceSize;
        float y = gridPos.y * GridSpaceSize;
        return new Vector3(x, 0 ,y);
    }
}
