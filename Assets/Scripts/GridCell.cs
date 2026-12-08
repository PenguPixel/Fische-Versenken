using Unity.VisualScripting;
using UnityEngine;

public class GridCell : MonoBehaviour{
    private int posX;
    private int posY;
    
    public GameObject objectInGridSpace = null;

    public bool isOccupied = false;

    public void SetPosition(int x, int y){
        posX = x;
        posY = y;
    }

    public Vector3Int GetPosition(){
        return new Vector3Int(posX, posY);
    }
}
