using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform leftWall;
    public Transform rightWall;
    private int speed = 10;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
                var mousePos = Input.mousePosition;
            mousePos.z= Camera.main.nearClipPlane;
            var worldMousePos= Camera.main.ScreenToWorldPoint(mousePos);

            var rEdgeX = rightWall.transform.position.x - rightWall.transform.localScale.x/2;
            var lEdgeX = leftWall.transform.position.x + leftWall.transform.localScale.x/2;

            var rBoundaryX= rEdgeX - transform.localScale.x/2;
            var lBoundaryX= lEdgeX + transform.localScale.x/2;

            var targetX= worldMousePos.x*speed;
            Debug.Log(targetX);

            var clampedX = Mathf.Clamp(targetX, lBoundaryX, rBoundaryX);
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
        }
    }
}
