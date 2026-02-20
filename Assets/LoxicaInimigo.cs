using UnityEngine;

public class LoxicaInimigo : MonoBehaviour 
{
    public Transform xogador; 
    public float velocidadeInimigo = 2f;
    public float distanciaLimite = 3f; 

    void Update() 
    {
        if (xogador == null) return;

        float distancia = Vector3.Distance(transform.position, xogador.position);

        if (distancia > distanciaLimite) 
        {
            Debug.Log("Estado: LONXE - O inimigo agarda (Distancia: " + distancia + ")");
        } 
        else 
        {
            Debug.Log("Estado: PRETO - Atacando! (Distancia: " + distancia + ")");
            transform.position = Vector3.MoveTowards(transform.position, xogador.position, velocidadeInimigo * Time.deltaTime);
        }
    }
}