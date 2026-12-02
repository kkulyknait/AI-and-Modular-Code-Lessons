using System.Collections.Generic;
using UnityEngine;
public class Day26_PathNode : MonoBehaviour
{
    [SerializeField] private List<Day26_PathNode> neighbours = new List<Day26_PathNode>();
    public int GCost; public int HCost; public int FCost; public bool IsOpen; public bool IsClosed; public Day26_PathNode Parent;
    public Vector3 WorldPosition => transform.position;
    public List<Day26_PathNode> Neighbours => neighbours;
    public void CalculateFCost(){ FCost = GCost + HCost; }
    public void ResetSearch(){ GCost=int.MaxValue; HCost=0; FCost=int.MaxValue; IsOpen=false; IsClosed=false; Parent=null; }
}
