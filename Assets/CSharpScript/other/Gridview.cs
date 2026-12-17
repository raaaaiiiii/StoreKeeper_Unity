using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gridview : MonoBehaviour
{
    public GameObject grid;
    public PlayerMove playerMove;
    public PlayerEnventory playerEnventory;
    public Raycast raycast;
    public Vector3 position = Vector3.zero;
    public GameObject player;
    public Vector3 playerposition=Vector3.zero;
    public Gridmanager gridmanager;
    // Start is called before the first frame update
    void Start()
    {
        grid.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        position = player.transform.TransformPoint(playerEnventory.holdpoint.transform.localPosition);
        position.y = 0f;
        playerposition=player.transform.position;
        playerposition.y=0f;
        grid.transform.position = gridmanager.gridposition(playerposition+(position-playerposition)*3f);
        Debug.Log(transform.TransformPoint(playerEnventory.holdpoint.transform.position));
        Debug.Log(playerEnventory.holdpoint.transform.position);
    }
    public void GridActive(bool active)
    {
        grid.SetActive(active);
        Debug.Log("active");
    }
}
