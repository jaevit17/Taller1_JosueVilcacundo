using UnityEngine;

public class CameraFlow : MonoBehaviour{
    
    //VARIABLES
    public Transform target;
    public float smoothSpeed=5f;
    public Vector3 offset=new Vector3(0,1,-10);

    //METODOS
    //-------camara se mueve con personaje
    void LateUpdate(){
        if(target != null){
            Vector3 desiredPosition=target.position+offset;
            Vector3 smoothedPosition=Vector3.Lerp(transform.position,desiredPosition,smoothSpeed*Time.deltaTime);
            transform.position=smoothedPosition;
        }
    }

}
