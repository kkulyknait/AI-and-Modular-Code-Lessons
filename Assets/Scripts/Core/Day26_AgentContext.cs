using System.Collections.Generic;
using UnityEngine;
public class Day26_AgentContext : MonoBehaviour
{
    public Transform VisibleKey; public Transform VisibleChest;
    public Transform KnownChest; public Day26_PathNode KnownChestNode;
    public bool HasKey; public bool IsChestOpen;
    public Day26_PathNode NavigationGoalNode; public Transform LocalTarget;
    public bool HasCommittedDirection; public Vector3 CurrentDirection; public List<Vector3> AvailableDirections=new List<Vector3>();
    public List<Day26_PathNode> CurrentPath=new List<Day26_PathNode>(); public int CurrentPathIndex; public Day26_PathNode PreviousGoalNode;
    public void ClearPerception(){VisibleKey=null;VisibleChest=null;}
    public void RememberChest(Transform chest,Day26_PathNode chestNode){if(chest==null)return;KnownChest=chest;KnownChestNode=chestNode;}
    public void SetNavigationGoal(Day26_PathNode node){NavigationGoalNode=node;}
    public void ClearNavigationGoal(){NavigationGoalNode=null;PreviousGoalNode=null;CurrentPath.Clear();CurrentPathIndex=0;}
    public void SetLocalTarget(Transform target){LocalTarget=target;} public void ClearLocalTarget(){LocalTarget=null;}
    public void ClearAvailableDirections(){AvailableDirections.Clear();}
    public void AddAvailableDirection(Vector3 d){d=d.normalized;if(d.sqrMagnitude>0f)AvailableDirections.Add(d);}
    public void SetCommittedDirection(Vector3 d){CurrentDirection=d.normalized;HasCommittedDirection=CurrentDirection.sqrMagnitude>0f;}
    public void ClearCommittedDirection(){CurrentDirection=Vector3.zero;HasCommittedDirection=false;}
    public void SetPath(List<Day26_PathNode> path,Day26_PathNode goal){CurrentPath=path??new List<Day26_PathNode>();CurrentPathIndex=CurrentPath.Count>1?1:0;PreviousGoalNode=goal;ClearCommittedDirection();}
}
