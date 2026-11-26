using UnityEngine;

public class ClassScreenUI : MonoBehaviour
{
    [SerializeField] private PlayerTeamController playerController;

    private void Awake()
    {
        if (playerController == null)
            playerController = GetComponentInParent<PlayerTeamController>();
    }

    public void OneClass() // Drill
    {
        Debug.Log("pressed");
        playerController.RequestDentist(0);
    }

    public void TwoClass() // Scalp
    {
        Debug.Log("pressed");
        playerController.RequestDentist(1);
    }

    public void ThreeClass() // Soak
    {
        Debug.Log("pressed");
        playerController.RequestDentist(2);
    }

    public void FourClass() // Vac
    {
        Debug.Log("pressed");
        playerController.RequestDentist(3);
    }
}