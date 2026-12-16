using UnityEngine;

public class Parallax : MonoBehaviour
{

    // SerializeField sorgt dafür das Unity den Variablenwert im Inspector der Engine speichert (deshalb auch hier kein festgelegter wert!!)
    [SerializeField] private float parallaxSpeed;
    

    private float spriteHeight;
    private Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        startPos = transform.position; // startPosition der Sprites wird sich gemerkt
        spriteHeight = GetComponent<SpriteRenderer>().bounds.size.y; // Höhe der jeweiligen Sprites wird ermittelt

    }

    // Update is called once per frame
    void Update()
    {

        transform.Translate(Vector3.down * parallaxSpeed * Time.deltaTime); // sorgt dafür das sich die Sprites bewegen
                                                                            // Time.deltaTime sorgt dafür das die bewegung proprtional zur Bildrate unterschiedlicher rechner ist
        
        // Abfrage wann die Postion soweit geändert wurde das das bild zurückspringen soll
        if (transform.position.y < startPos.y - spriteHeight)
        {

            transform.position = startPos;

        }

    }
}