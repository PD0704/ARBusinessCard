using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Anchors the AR profile overlay to a tracked image (the business card).
/// Shows the overlay while the card is tracked, hides it when tracking is lost.
/// Attach to the AR Session Origin or the object that has ARTrackedImageManager.
/// </summary>
public class AROverlayController : MonoBehaviour
{
    public static AROverlayController Instance { get; private set; }

    [Header("AR Components")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;

    [Header("UI References")]
    [Tooltip("The world-space canvas prefab to anchor on the card")]
    [SerializeField] private GameObject overlayPrefab;
    [SerializeField] private Vector3 overlayOffset = new Vector3(0, 0.05f, 0);
    [SerializeField] private Vector3 overlayScale = new Vector3(0.001f, 0.001f, 0.001f);

    public static event Action OnOverlayShown;
    public static event Action OnOverlayHidden;

    private GameObject _overlayInstance;
    private ProfileCardUI _profileCardUI;
    private UserProfile _profile;
    private bool _isVisible;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    /// <summary>
    /// Sets the profile to show. Task 2.1 will call this after loading the JSON.
    /// </summary>
    public void SetProfile(UserProfile profile)
    {
        _profile = profile;
        if (_isVisible && _profileCardUI != null)
            _profileCardUI.Populate(_profile);
    }

    public void ShowOverlay(UserProfile profile)
    {
        if (profile == null) return;

        EnsureOverlay();
        if (_overlayInstance == null) return;

        _profileCardUI?.Populate(profile);
        _overlayInstance.SetActive(true);
        _isVisible = true;
        OnOverlayShown?.Invoke();
    }

    public void HideOverlay()
    {
        if (!_isVisible) return;

        if (_overlayInstance != null)
            _overlayInstance.SetActive(false);

        _isVisible = false;
        OnOverlayHidden?.Invoke();
    }

    private void EnsureOverlay()
    {
        if (_overlayInstance != null) return;

        if (overlayPrefab == null)
        {
            Debug.LogError("Overlay prefab not assigned to AROverlayController");
            return;
        }

        _overlayInstance = Instantiate(overlayPrefab);
        _overlayInstance.transform.localScale = overlayScale;
        _overlayInstance.SetActive(false);
        _profileCardUI = _overlayInstance.GetComponentInChildren<ProfileCardUI>();
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var trackedImage in args.added)
            HandleTracked(trackedImage);

        foreach (var trackedImage in args.updated)
            HandleTracked(trackedImage);

        foreach (var trackedImage in args.removed)
            HideOverlay();
    }

    private void HandleTracked(ARTrackedImage trackedImage)
    {
        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            if (!_isVisible)
                ShowOverlay(_profile);

            UpdateOverlayTransform(trackedImage);
        }
        else
        {
            HideOverlay();
        }
    }

    private void UpdateOverlayTransform(ARTrackedImage trackedImage)
    {
        if (_overlayInstance == null) return;

        _overlayInstance.transform.position = trackedImage.transform.position + overlayOffset;
        _overlayInstance.transform.rotation = trackedImage.transform.rotation;
    }
}