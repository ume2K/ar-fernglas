using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Google.XR.ARCoreExtensions;
using TMPro;

public class VPSPlacer : MonoBehaviour
{
    public AREarthManager earthManager;
    public ARAnchorManager anchorManager;
    public GameObject prefabToPlace;

    public TextMeshProUGUI feedbackText;

    [Header("OST Standort St.Gallen")]
    public double latitude = 47.423242;
    public double longitude = 9.370280;
    public double altitude = 725;

    private ARGeospatialAnchor anchor;
    private GameObject spawnedCube;

    void Start()
    {
        Handheld.Vibrate();

        Debug.Log("==== [FERNGLAS DEBUG] Skript wurde erfolgreich GESTARTET! ====");

        if (feedbackText != null)
        {
            feedbackText.text = "DEBUG: Skript läuft!";
            Debug.Log("==== [FERNGLAS DEBUG] Textfeld ist erfolgreich verknüpft! ====");
        }
        else
        {
            Debug.LogError("==== [FERNGLAS DEBUG FEHLER] Textfeld fehlt im Inspector! ====");
        }
    }

    void Update()
    {
        string systemStatus = "\nSystem: " + earthManager.EarthState + "\nTracking: " + earthManager.EarthTrackingState;

        if (earthManager.EarthState != EarthState.Enabled || earthManager.EarthTrackingState != TrackingState.Tracking)
        {
            if (feedbackText != null && anchor == null)
            {
                feedbackText.text = "Suche GPS-Signal..." + systemStatus;
                feedbackText.color = Color.yellow;
            }
            return;
        }

        var pose = earthManager.CameraGeospatialPose;

        if (anchor == null)
        {
            if (feedbackText != null)
            {
                // Zeigt jetzt exakt die 4 geforderten Werte plus den Scan-Hinweis
                feedbackText.text = $"Ungenauigkeit: {pose.HorizontalAccuracy:F1}m\n" +
                                    $"Lat: {pose.Latitude:F6}\n" +
                                    $"Lon: {pose.Longitude:F6}\n" +
                                    $"Höhe: {pose.Altitude:F1}m\n\n" +
                                    "Bitte weiter scannen!";
                feedbackText.color = Color.white;
            }

            // Sobald wir unter 5 Meter fallen -> BAM, Spawnen!
            if (pose.HorizontalAccuracy < 5.0f)
            {
                anchor = anchorManager.AddAnchor(latitude, longitude, altitude, Quaternion.identity);

                if (anchor != null)
                {
                    spawnedCube = Instantiate(prefabToPlace, anchor.transform);
                    Handheld.Vibrate();
                }
            }
        }
        else if (spawnedCube != null)
        {
            // Komplette Radar-Logik entfernt. 
            // Bildschirm wird komplett gecleart, nur noch das Kamerabild und die AR-Objekte sind sichtbar.
            if (feedbackText != null)
            {
                feedbackText.text = "";
            }
        }
    }
}