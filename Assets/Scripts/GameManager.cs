using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameManager : MonoBehaviour
{
    [Header("Regras do jogo")]
     [SerializeField] private int InimigosDerrotados = 5;
    [SerializeField] private string cenaVitoria = "Fase2";
    private bool venceu = false;
    
  public void InimigosCaiu()
    {
        if (venceu) 
            return;
        InimigosDerrotados--;
        
        if (InimigosDerrotados <= 0)
        {
           CondicaoDeVitoria();
        }
    }
    void CondicaoDeVitoria()
    {
        
        if(venceu) 
            return;
        venceu = true;
        
            
            StartCoroutine(EliminarResto());
    }
    IEnumerator EliminarResto()
    {
         EnemyController[] inimigos =
            FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
        foreach (EnemyController inimigo in inimigos)
        { if (inimigo != null)
            {
                inimigo.Forcar();
            }
        }
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(cenaVitoria);
    }
}
