using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class TitleGhostText : MonoBehaviour
{
    [FormerlySerializedAs("GhostNameTxt"), SerializeField] private Text[] ghostNameTxt = new Text[3];

    private void Update()
    {
        MoveGhostNameTxt();
    }

    private void MoveGhostNameTxt()
    {
        for(int i=0; i< ghostNameTxt.Length; i++)
        {
            Transform ghostTransform = GhostManager.instance.GetGhostTransform(i);
            if (ghostTransform != null)
            {
                ghostNameTxt[i].transform.position = Camera.main.WorldToScreenPoint
                (ghostTransform.position + new Vector3(0, 0.7f, 0));
            }
        }   
    }

}//End Class
