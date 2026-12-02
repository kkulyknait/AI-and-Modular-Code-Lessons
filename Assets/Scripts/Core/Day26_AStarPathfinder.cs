using System.Collections.Generic;
using UnityEngine;
public class Day26_AStarPathfinder : MonoBehaviour
{
    public List<Day26_PathNode> FindPath(Day26_PathGraph graph,Day26_PathNode start,Day26_PathNode goal){var open=new List<Day26_PathNode>();if(graph==null||start==null||goal==null)return new List<Day26_PathNode>();graph.ResetSearch();start.GCost=0;start.HCost=Cost(start,goal);start.CalculateFCost();start.IsOpen=true;open.Add(start);while(open.Count>0){var current=Lowest(open);if(current==goal)return Reconstruct(goal);open.Remove(current);current.IsOpen=false;current.IsClosed=true;foreach(var neighbour in current.Neighbours){if(neighbour==null||neighbour.IsClosed)continue;int candidate=current.GCost+Cost(current,neighbour);if(candidate<neighbour.GCost){neighbour.Parent=current;neighbour.GCost=candidate;neighbour.HCost=Cost(neighbour,goal);neighbour.CalculateFCost();}if(!neighbour.IsOpen){neighbour.IsOpen=true;open.Add(neighbour);}}}return new List<Day26_PathNode>();}
    private int Cost(Day26_PathNode a,Day26_PathNode b){return Mathf.RoundToInt(Vector3.Distance(a.WorldPosition,b.WorldPosition)*10f);}
    private Day26_PathNode Lowest(List<Day26_PathNode> nodes){var best=nodes[0];foreach(var n in nodes)if(n.FCost<best.FCost||n.FCost==best.FCost&&n.HCost<best.HCost)best=n;return best;}
    private List<Day26_PathNode> Reconstruct(Day26_PathNode goal){var path=new List<Day26_PathNode>();for(var node=goal;node!=null;node=node.Parent)path.Add(node);path.Reverse();return path;}
}
