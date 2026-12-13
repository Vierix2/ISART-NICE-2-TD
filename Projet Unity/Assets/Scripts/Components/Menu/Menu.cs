using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Com.IsartDigital.UnityDiscovery
{
    public class Menu : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private Transform mainPoint;
        [SerializeField] private Transform settingPoint;
        [SerializeField] private Transform creditPoint;



        private void Start()
        {
            cam.transform.position = mainPoint.transform.position;
        }


        public void OnPlayPressed()
        {
            SceneManager.LoadScene("GAME");
        }
        public void OnBackPressed()
        {
            cam.transform.position = mainPoint.position;
            cam.transform.rotation = mainPoint.rotation;
        }

        public void OnSettingsPressed()
        {
            cam.transform.position = settingPoint.position;
            cam.transform.rotation = settingPoint.rotation;
        }
        public void OnCreditPressed()
        {
            cam.transform.position = creditPoint.position;
            cam.transform.rotation = creditPoint.rotation;
        }
        public void OnQuitPressed()
        {
            Application.Quit();
        }
        
    }
}