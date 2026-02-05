using UnityEngine;

namespace OneLineDraw.UI
{
    public class UIRouter : MonoBehaviour
    {
        public GameObject mainMenu;
        public GameObject worldSelect;
        public GameObject levelSelect;
        public GameObject hud;
        public GameObject results;

        public void ShowMainMenu()
        {
            SetActive(mainMenu, true);
            SetActive(worldSelect, false);
            SetActive(levelSelect, false);
            SetActive(hud, false);
            SetActive(results, false);
        }

        public void ShowWorldSelect()
        {
            SetActive(mainMenu, false);
            SetActive(worldSelect, true);
            SetActive(levelSelect, false);
            SetActive(hud, false);
            SetActive(results, false);
        }

        public void ShowLevelSelect()
        {
            SetActive(mainMenu, false);
            SetActive(worldSelect, false);
            SetActive(levelSelect, true);
            SetActive(hud, false);
            SetActive(results, false);
        }

        public void ShowHUD()
        {
            SetActive(mainMenu, false);
            SetActive(worldSelect, false);
            SetActive(levelSelect, false);
            SetActive(hud, true);
            SetActive(results, false);
        }

        public void ShowResults()
        {
            SetActive(mainMenu, false);
            SetActive(worldSelect, false);
            SetActive(levelSelect, false);
            SetActive(hud, false);
            SetActive(results, true);
        }

        private void SetActive(GameObject go, bool state)
        {
            if (go != null) go.SetActive(state);
        }
    }
}
