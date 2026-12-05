using UnityEngine;

public class M3_DrawerPushZone : MonoBehaviour
{
    public M3_CashDrawer drawer;

    private bool IsPlayerHand(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player")) return true;
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerHand(other)) return;

        if (drawer == null)
        {
            return;
        }

        drawer.TryCloseByHand();
    }
}