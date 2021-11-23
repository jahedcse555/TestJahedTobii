using UnityEngine;

public class ColliderHandle : MonoBehaviour
{
    public GameObject fucker;
    private void registerSelectedObject()
    {
        EyeOnlyRunner.selectedObj = this.gameObject;
        fucker.SetActive(true);
    }

    private void deRegisterSelectedObject()
    {
        this.gameObject.GetComponent<SpriteRenderer>().sprite =
            GameObject.Find("GameRunner").GetComponent<EyeOnlyRunner>().white;
        EyeOnlyRunner.selectedObj = null;
       // EyeOnlyRunner.headSelectedObj = null;
    }


    /// <summary>
    /// Sent each frame where another object is within a trigger collider
    /// attached to this object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.name.Equals("eyeCursor"))
        {
            Debug.Log("shutup");
            registerSelectedObject();
        }
    }

    /// <summary>
    /// Sent when another object leaves a trigger collider attached to
    /// this object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name.Equals("eyeCursor"))
        {
            deRegisterSelectedObject();
        }
    }
}
