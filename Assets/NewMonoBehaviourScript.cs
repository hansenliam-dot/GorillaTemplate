using UnityEngine;
using Normal.Realtime;

public class Kick : MonoBehaviour
{
    public RealtimeView realtimeView;

    private void OnTriggerEnter(Collider other)
    {
        // If this object is owned by the local player, do nothing
        if (realtimeView.isOwnedLocallyInHierarchy)
            return;

        // Otherwise quit the application
        Application.Quit();
    }
}