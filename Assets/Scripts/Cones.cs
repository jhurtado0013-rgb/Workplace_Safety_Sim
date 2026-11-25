using UnityEngine;

public class HazardCone : MonoBehaviour
{
    public Transform startPoint;

    private void OnTriggerEnter(Collider other)
    {
        ResetPlayer(other.gameObject);
    }

    private void OnCollisionEnter(Collision other)
    {
        ResetPlayer(other.gameObject);
    }

    private void ResetPlayer(GameObject hitObject)
    {
        // Looks for PlayerInventory since we know that is on your Player
        PlayerInventory player = hitObject.GetComponentInParent<PlayerInventory>();

        if (player != null && startPoint != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();

            // Briefly disable CharacterController so Unity allows teleporting
            if (cc != null)
            {
                cc.enabled = false;
            }

            player.transform.position = startPoint.position;
            player.transform.rotation = startPoint.rotation;

            if (cc != null)
            {
                cc.enabled = true;
            }

            Debug.Log("Touched a cone! Returning to start.");
        }
    }
}
