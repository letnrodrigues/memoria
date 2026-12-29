using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Credits : MonoBehaviour
{
    [SerializeField] Button Dummy;

    private void Awake()
    {
        TextMeshProUGUI versionLabel = GameObject.FindWithTag("versionLabel").GetComponent<TextMeshProUGUI>();
        versionLabel.text = Application.version;
    }

    public void SetFirstSelectedObject()
    {
        InputManager.Instance.SetSelectedGameObjectOnUI(Dummy.gameObject);
    }
}
