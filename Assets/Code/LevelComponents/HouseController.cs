using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Code.Misc;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HouseController : MonoBehaviour
{

    public TriggerProxy cameraTrigger;
    private CinemachineVirtualCamera _passiveCamera;

    private Transform _cameraStart;
    private Transform _cameraEnd;
    private Transform _cameraDistanceReference;

    public static HouseController Singleton;

    private bool _isPlayerInside;

    private Dictionary<string, GameObject> _quirkObjects;
    
    private GameObject _currentlyEditedQuirkObject;
    private string _currentlyEditedQuirkId;
    private PlayerInput _playerInput;

    public Collider quirkCollider;
    public List<Renderer> transparentFadeRenderers;
    public List<Renderer> opaqueFadeRenders;
    private float _fadeAlpha;
    
    private CanvasGroup _canvasGroup;
    public Image moveImage;
    public Image rotateImage;
    public Image placeImage;
    public Image removeImage;
    
    
    
    // quest stuff
    public GameObject npcObject;
    private DialogueController _npcDialogue;
    private const string ExpositionEvent = "house-exposition";
    private const string CompletionEvent = "house-completed";
    public Interactable boardInteractable;
    public GameObject boardObject;
    public ParticleSystem boardParticles;
    private const string BoardEvent = "house-boards";
    

    private void Awake()
    {
        _canvasGroup = GetComponentInChildren<CanvasGroup>();
        _canvasGroup.alpha = 0;
        _passiveCamera = transform.Find("HouseCamera").GetComponent<CinemachineVirtualCamera>();
        _cameraStart = transform.Find("CameraStart");
        _cameraEnd = transform.Find("CameraEnd");
        _cameraDistanceReference = transform.Find("CameraDistanceReference");
        _playerInput = GetComponent<PlayerInput>();
        _fadeAlpha = 1f;

        _npcDialogue = npcObject.GetComponentInChildren<DialogueController>();
        CheckForQuestCompleted(null);
        if (SaveSystem.GetPersistentEventCompleted(CompletionEvent)) Destroy(npcObject);
        
        boardInteractable.SetEnabled(false);
        if (SaveSystem.GetPersistentEventCompleted(CompletionEvent) && !SaveSystem.GetPersistentEventCompleted(BoardEvent)) boardInteractable.SetEnabled(true);
        if(SaveSystem.GetPersistentEventCompleted(BoardEvent)) boardObject.SetActive(false);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RepopulateObjects(null);
    }

    private void RepopulateObjects(QuirkRegistration _)
    {

        if (_quirkObjects != null)
        {
            foreach (var (id, obj) in _quirkObjects)
            {
                Destroy(obj);
            }
        }
        
        _quirkObjects = new Dictionary<string, GameObject>();
        foreach (var (id, data) in QuirkRegistry.QuirkRegistrations)
        {
            if (!SaveSystem.GetQuirk(id, out var quirk)) continue;
            var prefab = Resources.Load("Prefab/House/" + data.prefabPath) as GameObject;
            _quirkObjects[id] = Instantiate(prefab, transform);
            _quirkObjects[id].transform.position = new Vector3(quirk.worldPosition[0], quirk.worldPosition[1], quirk.worldPosition[2]);
            
            _quirkObjects[id].transform.rotation = Quaternion.LookRotation( 
                new Vector3(quirk.forwardDirection[0], quirk.forwardDirection[1], quirk.forwardDirection[2]),
                new Vector3(quirk.upDirection[0], quirk.upDirection[1], quirk.upDirection[2]));
            
            
            _quirkObjects[id].SetActive(quirk.isPlaced);
        }
    }

    private void OnEnable()
    {
        Singleton = this;
        cameraTrigger.OnTriggerProxyStay += CameraTriggerStay;
        cameraTrigger.OnTriggerProxyExit += CameraTriggerExit;
        PlayerFsm.OnQuirkCollected += RepopulateObjects;
        _npcDialogue.OnPreCompleted += OnPreDialogue;
        _npcDialogue.OnCompleted += OnDialogue;
        SaveSystem.OnSaveDataUpdated += CheckForQuestCompleted;
        boardInteractable.OnInteracted += OnBoard;
    }




    private void OnDisable()
    {
        Singleton = null;
        cameraTrigger.OnTriggerProxyStay -= CameraTriggerStay;
        cameraTrigger.OnTriggerProxyExit -= CameraTriggerExit;
        PlayerFsm.OnQuirkCollected -= RepopulateObjects;
        _npcDialogue.OnPreCompleted -= OnPreDialogue;
        _npcDialogue.OnCompleted -= OnDialogue;
        SaveSystem.OnSaveDataUpdated -= CheckForQuestCompleted;
        boardInteractable.OnInteracted -= OnBoard;
    }
    
    private void OnBoard()
    {
        GetComponentInChildren<CinemachineImpulseSource>().GenerateImpulse();
        boardParticles.Play();
        SaveSystem.WritePersistentEvent(BoardEvent);
        boardObject.SetActive(false);
        boardInteractable.SetEnabled(false);
    }

    private void CameraTriggerStay(Collider obj)
    {
        if (!SaveSystem.GetPersistentEventCompleted(BoardEvent)) return;
        if (!_isPlayerInside)
        {
            PlayerCinemachineFreeLook.Singleton.OnPlayerCinemachineFreeLookScript(transform.forward, 0.75f, 0.55f);
            TutorialCanvas.Singleton.ShowTutorialText("View quirks", "Quirk");
        };
        _isPlayerInside = true;
        _passiveCamera.Priority = 100;
    }
    
    private void CameraTriggerExit(Collider obj)
    {
        _isPlayerInside = false;
        _passiveCamera.Priority = -100;
        if (TutorialCanvas.Singleton.GetCurrentAction() == "Quirk") TutorialCanvas.Singleton.HideTutorialText();
    }



    // Update is called once per frame
    void Update()
    {
     
        
        _canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, _currentlyEditedQuirkObject != null ? 1f : 0f, Time.deltaTime * 5f);
        moveImage.sprite = InputTypeManager.Singleton.GetSpriteForAction("Move");
        rotateImage.sprite = InputTypeManager.Singleton.GetSpriteForAction("Jump");
        placeImage.sprite = InputTypeManager.Singleton.GetSpriteForAction("Interact");
        removeImage.sprite = InputTypeManager.Singleton.GetSpriteForAction("Inventory");


        var cameraCheckPosition = PlayerFsm.Singleton.transform.position;
        
        if (_currentlyEditedQuirkObject != null)
        {
            cameraCheckPosition = _currentlyEditedQuirkObject.transform.position;
            var positionDelta = PlayerFsm.Singleton.GetInputMovementVector3().normalized * (Time.deltaTime * 10f);
            _currentlyEditedQuirkObject.transform.position += positionDelta;
            
            var metadata = _currentlyEditedQuirkObject.GetComponentInChildren<QuirkMetadata>();
            if (metadata != null) metadata.FixAlignment(quirkCollider);
            

            if (_playerInput.actions["Jump"].WasPressedThisFrame())
            {
                _currentlyEditedQuirkObject.transform.Rotate(Vector3.up, 45f);
            }
        }
        
        var value = Mathf.Lerp(_fadeAlpha, _isPlayerInside ? 0f : 1f, Time.deltaTime * 10f);
        _fadeAlpha = value;
        var alphaCutoff = 0.95f;
        foreach (var transparent in transparentFadeRenderers)
        {
            transparent.material.SetFloat("_Alpha", value);
            transparent.enabled = value < alphaCutoff;
        }

        foreach (var opaque in opaqueFadeRenders)
        {
            opaque.enabled = value > alphaCutoff;
        }



        var distance = Vector3.Distance(cameraCheckPosition, _cameraDistanceReference.position);
        var cameraW = Mathf.InverseLerp(40f, 28f,
            distance);

        var desiredCameraPosition = Vector3.Lerp(_cameraStart.position, _cameraEnd.position, cameraW);
        var desiredCameraRotation = Quaternion.Lerp(_cameraStart.rotation, _cameraEnd.rotation, cameraW);

        var speed = Mathf.Lerp(3f, 1f, cameraW);
        _passiveCamera.transform.position = Vector3.Lerp(_passiveCamera.transform.position, desiredCameraPosition, Time.deltaTime * speed);
        _passiveCamera.transform.rotation = Quaternion.Lerp(_passiveCamera.transform.rotation, desiredCameraRotation, Time.deltaTime * speed);
        
        
        
        
    }

    public static bool IsPlayerInHouse()
    {

        if (Singleton == null) return false;
        return Singleton._isPlayerInside;
    }

    public void EditQuirk(string id)
    {
        var data = QuirkRegistry.QuirkRegistrations[id];
        PlayerFsm.Singleton.Machine.Jump(PlayerFsm.PlayerFsmState.EditingHouse);

        if (!_quirkObjects[id].activeInHierarchy)
        {
            _quirkObjects[id].transform.localPosition = Vector3.zero;
            _quirkObjects[id].transform.localRotation = Quaternion.identity;
        }
        _quirkObjects[id].SetActive(true);
        _currentlyEditedQuirkObject = _quirkObjects[id];
        _currentlyEditedQuirkId = id;

        var metadata = _currentlyEditedQuirkObject.GetComponentInChildren<QuirkMetadata>();
        if (metadata != null) metadata.StartEdit();
    }

    public void ExitEditMode(bool isPlaced)
    {
        
        if (_currentlyEditedQuirkObject == null) return;
        
        var metadata = _currentlyEditedQuirkObject.GetComponentInChildren<QuirkMetadata>();
        if (metadata != null) metadata.EndEdit();

        var position = _currentlyEditedQuirkObject.transform.position;
        var forward = _currentlyEditedQuirkObject.transform.forward;
        var up = _currentlyEditedQuirkObject.transform.up;
        SaveSystem.Quirk quirk = new SaveSystem.Quirk()
        {
            id = _currentlyEditedQuirkId,
            isPlaced = isPlaced,
            worldPosition = new[] { position.x, position.y, position.z },
            upDirection = new[] { up.x, up.y, up.z },
            forwardDirection = new[] { forward.x, forward.y, forward.z },
        };
        
        SaveSystem.WriteQuirk(quirk);
        if (!isPlaced) _currentlyEditedQuirkObject.SetActive(false);
        _currentlyEditedQuirkObject = null;
        PlayerFsm.Singleton.MakeAllRenderersVisible();
    }
    
    
    //--------
    
    private void OnPreDialogue()
    {
        if (_npcDialogue.currentDialogueIndex == 1) SaveSystem.WritePersistentEvent(ExpositionEvent);
        
        if (_npcDialogue.currentDialogueIndex == 4 && !SaveSystem.GetQuirk("Deed", out _))
        {
            SaveSystem.RemoveItem("Blanket");
            PlayerFsm.Singleton.CollectQuirk("Deed");
            SaveSystem.WritePersistentEvent(CompletionEvent);
            boardInteractable.SetEnabled(true);
        }
        
        if (_npcDialogue.currentDialogueIndex == 5)
        {
            Util.InvokeSphereEffect(npcObject.transform.position - Vector3.up, Vector3.one * 6f, 1.25f, 0.8f, -0.5f);
            Destroy(npcObject);
        }
        
    }
    
    private void OnDialogue()
    {
        CheckForQuestCompleted(null);
    }
    
    public static string QuestItemUseDescription()
    {
        return SaveSystem.GetPersistentEventCompleted(ExpositionEvent) ? "Bring this to Javokhir the ghost to help his soul move on." : 
            "It can't be used, but it might be important to someone.";
    }
    
    private void CheckForQuestCompleted(SaveSystem.SaveData _)
    {
        
        if (!SaveSystem.GetAllItems().Contains("Blanket")) return;
        if (SaveSystem.GetPersistentEventCompleted(ExpositionEvent) && (_npcDialogue.currentDialogueIndex == 2 || _npcDialogue.currentDialogueIndex == 3)) _npcDialogue.currentDialogueIndex = 4;
    }

}
