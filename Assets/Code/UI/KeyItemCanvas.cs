using System;
using System.Collections;
using Code.Misc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyItemCanvas : MonoBehaviour
{
    public static KeyItemCanvas Singleton;
    
    private CanvasGroup _mainCanvasGroup;
    private CanvasGroup _textCanvasGroup;
    private CanvasGroup _inputCanvasGroup;
    private TextMeshProUGUI _itemText;
    private TextMeshProUGUI _titleText;
    private TextMeshProUGUI _descriptionText;
    private TextMeshProUGUI _inputText;
    private Image _inputImage;

    private bool _type;
    private bool _isOpen;
    
    private void OnItemCollected(KeyItemRegistration data)
    {
        _titleText.text = "new use item found";
        _inputText.text = "view use items";
        _itemText.text = data.displayName;
        _descriptionText.text = data.description;
        _type = true;
        StartCoroutine(CanvasCoroutine());
    }
    
    private void OnQuirkCollected(QuirkRegistration data)
    {
        _titleText.text = "new quirk found";
        _inputText.text = "view quirks";
        _itemText.text = data.displayName;
        _descriptionText.text = data.description;
        _type = false;
        StartCoroutine(CanvasCoroutine());
    }

    private void Awake()
    {
        Singleton = this;
        _mainCanvasGroup = GetComponent<CanvasGroup>();
        _textCanvasGroup = transform.Find("Holder").transform.Find("Holder").GetComponent<CanvasGroup>();
        _inputCanvasGroup = transform.Find("Input").GetComponent<CanvasGroup>();
        
        _itemText = transform.Find("Holder").transform.Find("Holder").Find("ItemText").GetComponent<TextMeshProUGUI>();
        _titleText = transform.Find("Holder").Find("TitleText").GetComponent<TextMeshProUGUI>();
        _descriptionText = transform.Find("Holder").transform.Find("Holder").Find("DescriptionText").GetComponent<TextMeshProUGUI>();
        _inputText = transform.Find("Input").Find("Text").GetComponent<TextMeshProUGUI>();
        _inputImage = transform.Find("Input").Find("Image").GetComponent<Image>();
        _mainCanvasGroup.alpha = 0;
        _textCanvasGroup.alpha = 0;
        _inputCanvasGroup.alpha = 0;
    }

    private void OnEnable()
    {
        // KeyItem.OnKeyItemCollected += OnItemCollected;
        // CultistIncenseFsm.OnIncenseGiven += OnItemCollected;
        PlayerFsm.OnItemCollected += OnItemCollected;
        PlayerFsm.OnQuirkCollected += OnQuirkCollected;
    }

    private void OnDisable()
    {
        // KeyItem.OnKeyItemCollected -= OnItemCollected;
        // CultistIncenseFsm.OnIncenseGiven -= OnItemCollected;
        PlayerFsm.OnItemCollected -= OnItemCollected;
        PlayerFsm.OnQuirkCollected -= OnQuirkCollected;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _inputImage.sprite = InputTypeManager.Singleton.GetSpriteForAction("Inventory");
    }
    
    
    IEnumerator CanvasCoroutine()
    {
        _mainCanvasGroup.alpha = 0;
        _textCanvasGroup.alpha = 0;
        _inputCanvasGroup.alpha = 0;
        
        FMODUnity.RuntimeManager.PlayOneShotAttached("event:/KeyItem", gameObject);
        
        _isOpen = true;
        var t = 0f;
        var d = 0.75f;
        while (t < d)
        {
            var w = Util.SmoothLerp01(Mathf.Pow(t / d, 1.5f));
            transform.localScale = Vector3.Lerp(Vector3.one * 0.85f, Vector3.one, w);
            _mainCanvasGroup.alpha = w;
            t += Time.deltaTime;
            yield return null;
        }
        
        // FMODUnity.RuntimeManager.PlayOneShotAttached("event:/ProgressDialogue", gameObject);
        t = 0;
        d = 0.75f;
        while (t < d)
        {
            if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.InventorySlowdown))
            {
                _isOpen = false;
                _mainCanvasGroup.alpha = 0;
                yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }

        t = 0;
        d = 0.75f;
        while (t < d)
        {
            var w = Util.SmoothLerp01(t / d);
            if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.InventorySlowdown))
            {
                _isOpen = false;
                _mainCanvasGroup.alpha = 0;
                yield break;
            }
            _textCanvasGroup.alpha = w;
            t += Time.deltaTime;
            yield return null;
        }
        
        // FMODUnity.RuntimeManager.PlayOneShotAttached("event:/ProgressDialogue", gameObject);
        
        t = 0;
        d = 0.5f;
        while (t < d)
        {
            if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.InventorySlowdown))
            {
                _isOpen = false;
                _mainCanvasGroup.alpha = 0;
                yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }
        
        t = 0;
        d = 0.75f;
        while (t < d)
        {
            var w = Util.SmoothLerp01(t / d);
            if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.InventorySlowdown))
            {
                _isOpen = false;
                _mainCanvasGroup.alpha = 0;
                yield break;
            }
            _inputCanvasGroup.alpha = w;
            t += Time.deltaTime;
            yield return null;
        }
        
        // FMODUnity.RuntimeManager.PlayOneShotAttached("event:/ProgressDialogue", gameObject);
        
        t = 0;
        d = 3.5f;
        while (t < d)
        {
            if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.InventorySlowdown))
            {
                _isOpen = false;
                _mainCanvasGroup.alpha = 0;
                yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }

        t = 0;
        d = 1f;
        while (t < d)
        {
            var w = 1f - Util.SmoothLerp01(t / d);
            
            transform.localScale = Vector3.Lerp(Vector3.one * 0.85f, Vector3.one, w);
            _mainCanvasGroup.alpha = w;
            t += Time.deltaTime;
            yield return null;
        }

        _isOpen = false;
        _mainCanvasGroup.alpha = 0f;

    }

    public bool IsOpen()
    {
        return _isOpen;
    }

    public bool IsUsePromptActive()
    {
        return _type && _isOpen;
    }
    
    public bool IsQuirkPromptActive()
    {
        return !_type && _isOpen;
    }
}
