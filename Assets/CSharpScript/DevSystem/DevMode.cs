using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DevMode : MonoBehaviour
{
    public GameObject player;
    public bool devactive=false;
    public GameObject block;
    public GameObject devcanvas;
    public TextMeshProUGUI leftclick;
    public GameObject unlockbotton;
    public GameObject toolserect;
    public ToolUnlock toolUnlock;
    public TMP_InputField toolserectfield;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.F3) && Input.GetKeyDown(KeyCode.B))
        {
            Vector3 instanceposition = player.transform.localPosition += new Vector3(4f, 4f, 0f);
            GameObject instance = (GameObject)Instantiate(block, new Vector3(instanceposition.x, instanceposition.y, instanceposition.z), Quaternion.identity);
        }
        else if (Input.GetKeyUp(KeyCode.F3))
        {
            devactive=!devactive;
            devcanvas.SetActive(devactive);
            unlockbotton.gameObject.SetActive(devactive);
            toolserect.gameObject.SetActive(devactive);
        }
        if (Input.GetMouseButton(0))
        {
            leftclick.text="leftclick true";
        }
        else
        {
            leftclick.text="leftclick false";
        }
    }
    public void devtoolget()
    {
        if (int.TryParse(toolserectfield.text,out int result))
        {
            toolUnlock.Unlocktool(result);
        }
        else
        {
            Debug.Log("そのツールはありません");
        }
    }
}
