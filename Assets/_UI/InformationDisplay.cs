using System.Linq;
using _Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class InformationDisplay : MonoBehaviour
    {
        [Header("UI Refs")]
        public TextMeshProUGUI title;
        public TextMeshProUGUI body;
        public Button contButton;
    
        [Header("Data")]
        [TextArea] public string titleText;
        [TextArea] public string bodyText;
        [SerializeField] private LocationData locationData;
        
        private bool _isSetup = false;

        private void Start()
        {
            Initialize();
        }

        private bool Initialize()
        {
            var success = true;
            if (title != null)
            {
                title.text = titleText;
            }
            else
            {
                Debug.LogWarning("Title Ref not set!");
                success = false;
            }

            if (body != null)
            {
                body.text = bodyText;
            }
            else
            {
                Debug.LogWarning("Body Ref not set!");
                success = false;
            }

            if (contButton != null)
            {
                contButton.onClick.AddListener(OnButtonClick);
            }
            else
            {
                Debug.LogWarning("Continue Button Ref not set!");
                success = false;
            }

            if (locationData == null)
            {
                Debug.LogWarning("Location Data not set!");
                success = false;
            }
            
            _isSetup = success;
            return success;
        }

        private void OnButtonClick()
        {
            Destroy(transform.root.gameObject);
        }
        
        public void UpdateInformationDisplay(string newTitle)
        {
            if (!_isSetup) return;
            
            titleText = newTitle;
            title.text = newTitle;
            
            SetBodyByTitle(titleText);
        }

        private void SetBodyByTitle(string newTitle)
        {
            var success = false;

            foreach (var data in locationData.locations.Where(data => data.title == newTitle))
            {
                bodyText = data.body;
                body.text = data.body;
                success = true;
                break;
            }

            if (success) return;
            
            Debug.LogWarning($"No body found for title: {newTitle}");
            body.text = "QR Code not found in database!";
        }
    }
}
