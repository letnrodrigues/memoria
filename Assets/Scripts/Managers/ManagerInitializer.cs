using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerInitializer : MonoBehaviour
{
    [SerializeField] private List<UnityEngine.GameObject> managersToInitialize = new();

    public void Awake()
    {
        StartCoroutine(InitializeManagers());   
    }

    private IEnumerator InitializeManagers ()
    {
        foreach (UnityEngine.GameObject managerPrefab in managersToInitialize)
        {
            Manager manager = Instantiate(managerPrefab).GetComponent<Manager>();
            manager.gameObject.name = managerPrefab.name; // Avoid adding a (Clone) to the gameObject name

            while (!manager.isInitialized)
            {
                yield return null;
            }
        }

        yield return null;

        SceneManager.LoadScene("Title");
    }
}
