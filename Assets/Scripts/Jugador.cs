using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class Jugador : MonoBehaviour
{
[Header("Movimiento")]
private float movimientoX;
public float velocidad = 2;
private Rigidbody2D rb2d;
[Header("************ Salto ************")]
public float fuerzaSalto = 1;
void Start()
{
rb2d = GetComponent<Rigidbody2D>();
}
void Update()
{
rb2d.linearVelocity = new Vector2(movimientoX * velocidad,
rb2d.linearVelocity.y);
}
private void OnMove(InputValue inputMovimiento)
{
movimientoX = inputMovimiento.Get<Vector2>().x;
if (movimientoX != 0)
{
transform.localScale = new Vector3(Mathf.Sign(movimientoX),
1, 1);
}
}
private void OnJump(InputValue inputSalto)
{
if (estaEnSuelo)
{
rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x,
fuerzaSalto);
}
}
[Header("******* CompruebaSuelo *******")]
private bool estaEnSuelo = false;
public LayerMask layerSuelo;
private float radioEsferaTocaSuelo = 0.1f;
public Transform compruebaSuelo;
void FixedUpdate()
{
estaEnSuelo = Physics2D.OverlapCircle(compruebaSuelo.position,
radioEsferaTocaSuelo, layerSuelo);
}
private void OnTriggerEnter2D(Collider2D collision)
{
if (collision.transform.CompareTag("zanahoria")) 
{
FindObjectOfType<GameManager>().SumarPuntos();
Destroy(collision.gameObject);
}
if (collision.transform.CompareTag("SueloMuerte") ||
collision.transform.CompareTag("Enemigo"))
{
    FindObjectOfType<GameManager>().QuitarVida();

}
if (collision.transform.CompareTag("Meta"))
{
SceneManager.LoadScene(2);
}
if (collision.transform.CompareTag("EasterEgg"))
{
     FindObjectOfType<GameManager>().SumarVida();
     Destroy(collision.gameObject);
        }
}
}