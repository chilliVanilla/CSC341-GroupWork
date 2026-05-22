namespace Randoms;

public class Node{

    public int value {get; set;}
    public Node? left { get; set; }
    public Node? right {get; set;}
    public int height { get; set; } = 1;
    public int balanceFactor { get; set; }

    public Node( int value) {
        this.value = value;
        // left = null;
        // right = null;
    }
    
}