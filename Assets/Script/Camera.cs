using UnityEngine;

public class Camera : MonoBehaviour
{
    public GameObject esfera;
    private Vector3 distancia;
    void Start()
    {
        distancia = transform.position - esfera.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void LateUpdate()
    {
        transform.position = esfera.transform.position + distancia;
    }
}
