using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Tank_Movement))]
public class RBData : Editor
{
    private void OnSceneGUI()
    {
        //Tank_Movement tank = target as Tank_Movement;
        //Rigidbody tankRB = tank.GetComponent<Rigidbody>();
        //Handles.color = Color.yellow;
        //Handles.Label(tank.transform.position + Vector3.up, "mass: " + tankRB.mass + "\nvelocity: " + tankRB.linearVelocity);

        //foreach(Transform tire in tank.tirePositions)
        //{
        //    Handles.color = Color.yellow;
        //    Vector3 tireWorldVelocity = tankRB.GetPointVelocity(tire.position);
        //    Vector3 endPoint = tire.position + tireWorldVelocity;
        //    Handles.DrawLine(tire.position, endPoint);

        //    Handles.color = Color.red;
        //    Vector3 tractionEndPoint = tire.position + tank.traction;
        //    Handles.DrawLine(tire.position, tractionEndPoint);
        //}
    }
}
