using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

namespace Com.IsartDigital.UnityDiscovery
{
    public class Menu : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private Transform mainPoint;
        [SerializeField] private Transform settingPoint;
        [SerializeField] private Transform creditPoint;
        [SerializeField] private GameObject firstMainButton;
        [SerializeField] private GameObject firstSettingsButton;
        [SerializeField] private GameObject firstCreditButton;

        private void Start()
        {
            cam.transform.position = mainPoint.position;
            cam.transform.rotation = mainPoint.rotation;
            EventSystem.current.SetSelectedGameObject(firstMainButton);
        }

        public void OnPlayPressed()
        {
            SceneManager.LoadScene("GAME");
        }

        public void OnBackPressed()
        {
            cam.transform.position = mainPoint.position;
            cam.transform.rotation = mainPoint.rotation;
            EventSystem.current.SetSelectedGameObject(firstMainButton);
        }

        public void OnSettingsPressed()
        {
            cam.transform.position = settingPoint.position;
            cam.transform.rotation = settingPoint.rotation;
            EventSystem.current.SetSelectedGameObject(firstSettingsButton);
        }

        public void OnCreditPressed()
        {
            cam.transform.position = creditPoint.position;
            cam.transform.rotation = creditPoint.rotation;
            EventSystem.current.SetSelectedGameObject(firstCreditButton);
        }

        public void OnQuitPressed()
        {
            Application.Quit();
        }
    }
}