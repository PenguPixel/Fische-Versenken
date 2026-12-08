using FishNet.Demo.HashGrid;
using UnityEngine;

public class GameGrid : MonoBehaviour{
    private int height = 10;
    private int width = 10;
    
    private float GameSpaceGrid = 10f;
    private float GridSpaceSize = 1.15f;

    [SerializeField] private GameObject gridCellPrefab;
    private GameObject[,] gameGrid;
    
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
                gameGrid[x, y].transform.position = gridspace2Worldspace(x, y);
            }
        }
    }
    // Gets the gridPos from worldPos
    public Vector3Int GetGridPosFromWorld(Vector3 worldPosition){
        Vector3 fromOrigin = worldPosition - transform.position;
        fromOrigin /= GridSpaceSize;
        return new Vector3Int((int)fromOrigin.x, (int)transform.position.y, (int)fromOrigin.z);
    }

    public Vector3 gridspace2Worldspace(int x, int y){
        Vector3 r = Vector3.zero;
        r.x = transform.position.x + x * GridSpaceSize;
        r.z = transform.position.z + y * GridSpaceSize;
        r.y = transform.position.y;
        return r;
    }
}
