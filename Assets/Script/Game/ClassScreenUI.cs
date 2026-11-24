using UnityEngine;

public class ClassScreenUI : MonoBehaviour
{
    [SerializeField] private TeamManager teamManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        teamManager = FindAnyObjectByType<TeamManager>();
    }

    public void OneClass() // Drill
    {

    }

    public void TwoClass() // Scalp
    {

    }

    public void ThreeClass() // Soak
    {

    }

    public void FourClass() // Vac
    {

    }

}
