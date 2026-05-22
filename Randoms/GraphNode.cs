namespace Randoms;

public class GraphNode
{
    public int? value {get; set;}
    public List<GraphNode> Neighbours {get; set;}
    
    
    public GraphNode( int? value )
    {
        this.value = value;
        this.Neighbours = new List<GraphNode>();
    }
    
    
    public void AddNodeToGraph( int value )
    {
        var nodeValues = this.Neighbours.Select(n => n.value).ToList();
        
        if (nodeValues.Contains(value))
        {
            Console.WriteLine("Node with value already exists!!!");
            return;
        }

        Console.WriteLine("Adding new node to graph");
        var newNeighbour = new GraphNode( value );
        Neighbours.Add( newNeighbour );
        
        newNeighbour.Neighbours.Add(this);
        
    }
    
    
    
}