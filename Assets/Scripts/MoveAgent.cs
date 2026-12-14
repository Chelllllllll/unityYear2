using UnityEngine;
using UnityEngine.AI;


public class MoveAgent : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent1;
    [SerializeField] private NavMeshAgent agent2;
    [SerializeField] private string areaName = "Water";
    [SerializeField] private float areaCostAgent1 = 20;
    [SerializeField] private float areaCostAgent2 = 1;
    [SerializeField] private Transform finish;
    
    void Start()
    {
        agent1.SetDestination(finish.position);
        agent2.SetDestination(finish.position);
        SetAreaCost();
    }

  
    void Update()
    {
        
    }

    private void SetAreaCost()
    {
        agent1.SetAreaCost(NavMesh.GetAreaFromName(areaName), areaCostAgent1);
        agent2.SetAreaCost(NavMesh.GetAreaFromName(areaName), areaCostAgent2);
    }
}
