namespace Randoms;

public class BTreeNode
{
    public int[] Keys;
    public BTreeNode[] Children;
    public int KeyCount;
    public bool isLeaf;
    public int t;

    public BTreeNode(int t, bool isLeaf)
    {
        this.t = t;
        this.isLeaf = isLeaf;
        this.Keys = new int[2*t-1];
        this.Children = new BTreeNode[2*t];
        this.KeyCount = 0;
    }
    
    public void traverse()
    {
        Console.WriteLine("Traversing the Btree   ");
        int i;
        for (i = 0; i < KeyCount; i++)
        {
            if(!isLeaf) Children[i].traverse();
            Console.WriteLine(Keys[i] + " ");
        }
        if (!isLeaf) Children[i].traverse();
    }

    public BTreeNode Find(int key)
    {
        int i = 0;
        while (i < KeyCount && key > Keys[i])i++;

        if (i < KeyCount && Keys[i] == key) return this;

        if (isLeaf) return null;
            
        return Children[i].Find(key);
    }

}