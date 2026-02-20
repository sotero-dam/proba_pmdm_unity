using UnityEngine;

public class ControladorXogador : MonoBehaviour 
{
    public float velocidade = 10f;
    private Rigidbody rb;

    void Start() 
    {
        // Obtemos o compoñente Rigidbody da bola ao comezar
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() 
    {
        // Lemos as entradas do teclado
        float movementoH = Input.GetAxis("Horizontal");
        float movementoV = Input.GetAxis("Vertical");

        // Creamos un vector de forza e aplicámolo
        Vector3 forza = new Vector3(movementoH, 0.0f, movementoV);
        rb.AddForce(forza * velocidade);
    }

    // EXERCICIO DETECCIÓN: Detectar contacto co cubo
    void OnCollisionEnter(Collision outro) 
    {
        if (outro.gameObject.name == "Inimigo") 
        {
            Debug.Log("CONTACTO DETECTADO: A bola chocou co cubo!");
        }
    }
}