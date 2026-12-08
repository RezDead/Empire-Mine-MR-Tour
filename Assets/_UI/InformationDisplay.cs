using System.Linq;
using _Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class InformationDisplay : MonoBehaviour
    {
        [Header("Display UI Refs")]
        public Image titleImage;
        public TextMeshProUGUI title;
        public Image bodyImage;
        public TextMeshProUGUI body;
        public Button contButton;
        
        [Header("QR UI Refs")]
        public Button qrButton;
    
        [Header("Data")]
        [TextArea] public string titleText;
        [TextArea] public string bodyText;
        [SerializeField] private LocationData locationData;
        
        private bool _isSetup = false;
        private void Awake()
        {
            if (!Initialize())
            {
                Debug.LogError("Failed to initialize Information Display!");
                Destroy(gameObject);
            }
        }

        private bool Initialize()
        {
            var success = true;
            if (titleImage == null)
            {
                Debug.LogWarning("Title Image Ref not set!");
            }
            
            if (title != null)
            {
                title.text = titleText;
            }
            else
            {
                Debug.LogWarning("Title Ref not set!");
                success = false;
            }

            if (bodyImage == null)
            {
                Debug.LogWarning("Body Image Ref not set!");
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
                contButton.onClick.AddListener(() => EnableDisplay(false));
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

            if (qrButton != null)
            {
                qrButton.onClick.AddListener(() => EnableDisplay(true));
            }
            else
            {
                Debug.LogWarning("QR Button Ref not set!");
                success = false;
            }
            
            _isSetup = success;
            return success;
        }

        private void EnableDisplay(bool enable)
        {
            if (!_isSetup) return;
            titleImage.gameObject.SetActive(enable);
            bodyImage.gameObject.SetActive(enable);
            contButton.gameObject.SetActive(enable);
            qrButton.gameObject.SetActive(!enable);
        }
        
        public void UpdateInformationDisplay(string newTitle)
        {
            if (!_isSetup) return;
            
            titleText = newTitle;
            title.text = newTitle;
            
            UpdateDisplayByTitle(titleText);
        }

        private void UpdateDisplayByTitle(string newTitle)
        {
            var success = false;

            foreach (var data in locationData.locations.Where(data => data.title == newTitle))
            {
                bodyText = data.body;
                body.text = data.body;
                qrButton.image.sprite = data.qrCode;
                success = true;
                break;
            }

            if (success) return;
            
            Debug.LogWarning($"No body found for title: {newTitle}");
            body.text = "QR Code not found in database!";
        }
    }
}
