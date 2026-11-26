
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class LevelManagerGame2 : MonoBehaviour
{
    public TextMeshProUGUI levelCompletedText;

    void StartGame2()
    {
        StartCoroutine(CheckEnemies2());
    }

    IEnumerator CheckEnemies2()
    {
        while (CountEnemies2() == 0)
        {
            yield return new WaitForSeconds(0.25f);
        }

        while (CountEnemies2() > 0)
        {
            yield return new WaitForSeconds(0.25f);
        }

        // Mostrar mensagem
        levelCompletedText.gameObject.SetActive(true);

        // Esperar 3 segundos
        yield return new WaitForSeconds(3f);

        // Carregar próxima fase
        SceneManager.LoadScene("Game3");
    }

    int CountEnemies2()
    {
        int count = 0;

        GameObject[] objects = FindObjectsByType<GameObject>(
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in objects)
        {
            if (obj.name.StartsWith("Enemy2"))
            {
                count++;
            }
        }

        return count;
    }
}
