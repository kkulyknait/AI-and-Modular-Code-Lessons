using System.Collections.Generic;
using UnityEngine;
public class Day26_PathGraph : MonoBehaviour
{
    [SerializeField] private List<Day26_PathNode> nodes=new List<Day26_PathNode>();
    [SerializeField] private Day26_AgentContext context;
    [SerializeField] private Transform agentTransform;
    [SerializeField] private float nodeRadius=.25f;
    private List<Day26_PathNode> currentPath=new List<Day26_PathNode>();
    public Day26_PathNode StartNode=>GetNearestNode(agentTransform==null?transform.position:agentTransform.position);
    public Day26_PathNode GoalNode=>context==null?null:context.NavigationGoalNode;
    public List<Day26_PathNode> CurrentPath=>currentPath;
    public Day26_PathNode GetNearestNode(Vector3 position){Day26_PathNode best=null;float bestDistance=float.PositiveInfinity;foreach(var node in nodes){if(node==null)continue;float d=(node.WorldPosition-position).sqrMagnitude;if(d<bestDistance){bestDistance=d;best=node;}}return best;}
    public void ResetSearch(){foreach(var node in nodes)if(node!=null)node.ResetSearch();currentPath.Clear();}
    public void SetPath(List<Day26_PathNode> path){currentPath=path??new List<Day26_PathNode>();}
    private void OnDrawGizmos(){foreach(var node in nodes){if(node==null)continue;Gizmos.color=node==StartNode?Color.green:node==GoalNode?Color.red:currentPath.Contains(node)?Color.cyan:Color.white;Gizmos.DrawSphere(node.WorldPosition+Vector3.up*.1f,nodeRadius);Gizmos.color=new Color(1f,1f,1f,.35f);foreach(var neighbour in node.Neighbours)if(neighbour!=null)Gizmos.DrawLine(node.WorldPosition+Vector3.up*.1f,neighbour.WorldPosition+Vector3.up*.1f);}}
}
