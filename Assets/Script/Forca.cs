using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Forca : MonoBehaviour
{
    private Rigidbody rb;
    private float xDir;
    private float yDir;
    private int score;

    public float vel;
    public Text campoScore;
    public Text fim;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vel = 5.0f;

        score = 0;
        campoScore.text = "Score: " + score.ToString();
        fim.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        xDir = Input.GetAxis("Horizontal");
        yDir = Input.GetAxis("Vertical");

        Vector3 vetor = new Vector3(xDir, 0.0f, yDir);

        rb.AddForce(vetor * vel);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Moeda"))
        {
            other.gameObject.SetActive(false);
            score++;
            campoScore.text = "Score: " + score.ToString();

            if (score >= 8)
            {
                fim.text = "VOCÊ VENCEU!";
            }
        }
    }
}
