namespace Randoms;

public class BTree
{
    private BTreeNode root;
    private int minimumDegree;

    public BTree(int minimumDegree)
    {
        this.minimumDegree = minimumDegree;
        this.root = null;
    }

    public void traverse()
    {
        if (root != null)
        {
            root.traverse();
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("The treee is empty!!");
        }
    }

    public BTreeNode search(int k)
    {
        if (root == null)
        {
            return null;
        }

        return root.Find(k);
    }

    public void insert(int value)
    {
        if (root == null)
        {
            root = new BTreeNode(value, true);
            root.Keys[0] = value;
            root.KeyCount = 1;
        }
        else
        {
            if (root.KeyCount == 2*minimumDegree-1)
            {
                BTreeNode newRoot = new BTreeNode(value, false);
                newRoot.Children[0] = root;
                splitChild(newRoot, 0, root);
                int i = 0;
                if (newRoot.Keys[0] < value) i++;

                insertNonFull(newRoot.Children[0], value);
                
                root = newRoot;
            }
            else
            {
                insertNonFull(root, value);
            }
        }
    }

    private void insertNonFull(BTreeNode node, int value)
    {
        int i = node.KeyCount - 1;

        if (node.isLeaf)
        {
            while (i >= 0 && node.Keys[i] > value)
            {
                node.Keys[i + 1] = node.Keys[i];
                i--;
            }
            node.Keys[i + 1] = value;
            node.KeyCount++;
        }
        else
        {
            while (i >= 0 && node.Keys[i] > value) i--;
            
            if (node.Children[i + 1].KeyCount == 2 * minimumDegree - 1)
            {
                splitChild(node, i + 1, node.Children[i + 1]);

                if (node.Keys[i + 1] < value)
                    i++;
            }
            insertNonFull(node.Children[i + 1], value);
            
        }
    }

    private void splitChild(BTreeNode parent, int i, BTreeNode fullChild)
    {
        BTreeNode newChild = new BTreeNode(fullChild.t, fullChild.isLeaf); //Come back to this later
        newChild.KeyCount = minimumDegree - 1;

        for (int j = 0; j < minimumDegree - 1; j++)
            newChild.Keys[j] = fullChild.Keys[j + minimumDegree];

        if (!fullChild.isLeaf)
        {
            for (int j = 0; j < minimumDegree; j++)
                newChild.Children[j] = fullChild.Children[j + minimumDegree];
        }

        fullChild.KeyCount = minimumDegree - 1;

        for (int j = parent.KeyCount; j >= i + 1; j--)
            parent.Children[j + 1] = parent.Children[j];

        parent.Children[i + 1] = newChild;

        for (int j = parent.KeyCount - 1; j >= i; j--)
            parent.Keys[j + 1] = parent.Keys[j];

        parent.Keys[i] = fullChild.Keys[minimumDegree - 1];
        parent.KeyCount++;
    }
    private void SplitChild(BTreeNode parent, int i, BTreeNode fullChild)
    {
        BTreeNode newChild = new BTreeNode(fullChild.t, fullChild.isLeaf); //Come back to this later
        newChild.KeyCount = minimumDegree - 1;

        for (int j = 0; j < minimumDegree - 1; j++)
            newChild.Keys[j] = fullChild.Keys[j + minimumDegree];

        if (!fullChild.isLeaf)
        {
            for (int j = 0; j < minimumDegree; j++)
                newChild.Children[j] = fullChild.Children[j + minimumDegree];
        }

        fullChild.KeyCount = minimumDegree - 1;

        for (int j = parent.KeyCount; j >= i + 1; j--)
            parent.Children[j + 1] = parent.Children[j];

        parent.Children[i + 1] = newChild;

        for (int j = parent.KeyCount - 1; j >= i; j--)
            parent.Keys[j + 1] = parent.Keys[j];

        parent.Keys[i] = fullChild.Keys[minimumDegree - 1];
        parent.KeyCount++;
    }
}