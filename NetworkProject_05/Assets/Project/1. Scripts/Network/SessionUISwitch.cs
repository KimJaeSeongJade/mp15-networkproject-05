using UnityEngine;
using UnityEngine.UI;

public class SessionUISwitch : MonoBehaviour
{
    [SerializeField] private GameObject _sessionPanel;

    [SerializeField] private GameObject _sessionListPanel;
    [SerializeField] private GameObject _sessionCreatePanel;

    [SerializeField] private Button _sessionListPanelButton;
    [SerializeField] private Button _sessionCreatePanelButton;

    private void OnEnable() => BindButtonEvents();
    private void Start() => SwitchSessionPanel(true);
    private void OnDisable() => UnbindButtonEvents();

    private void OnSessionListPanelButtonClicked() => SwitchSessionPanel(true);
    private void OnSessionCreatePanelButtonClicked() => SwitchSessionPanel(false);

    public void SwitchToSessionListPanel()
    {
        _sessionPanel.SetActive(true);
        SwitchSessionPanel(true);
    }

    private void SwitchSessionPanel(bool isList)
    {
        _sessionListPanel.SetActive(isList);
        _sessionCreatePanel.SetActive(!isList);
        _sessionListPanelButton.interactable = !isList;
        _sessionCreatePanelButton.interactable = isList;
    }

    private void BindButtonEvents()
    {
        _sessionListPanelButton.onClick.AddListener(OnSessionListPanelButtonClicked);
        _sessionCreatePanelButton.onClick.AddListener(OnSessionCreatePanelButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _sessionListPanelButton.onClick.RemoveListener(OnSessionListPanelButtonClicked);
        _sessionCreatePanelButton.onClick.RemoveListener(OnSessionCreatePanelButtonClicked);
    }
}
