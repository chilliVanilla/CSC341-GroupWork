namespace Randoms;

public class BinaryTree
{
    public Node root = null;
    
    

//Non-recursive Insert
    public void Insert2(int insertValue, BinaryTree tree)
    {
        Node window = tree.root;
        Node previous = null;
        bool left = false;
        window.balanceFactor = 0;

        if (tree.root.value == null)
        {
            tree.root.value = insertValue;
            Console.WriteLine(tree.root.value);
        }
        else
        {
            while (window is not null)
            {
                if (window.value == null)
                {
                    break;
                }
                if (insertValue <= window.value)
                {
                    previous =  window;
                    window = window.left;
                    left = true;
                    window.balanceFactor--;
                }
                else
                {
                    Console.WriteLine("In the else statement!!");
                    previous = window;
                    window = window.right;
                    left = false;
                    window.balanceFactor++;
                }
            }

            if (left)
            {
                previous.left = new  Node(insertValue);
            }
            else
            {
                previous.right = new  Node(insertValue);
            }
            Console.WriteLine("Insert Value: " + previous.value);
        }
    }

    public void Insert(int insertValue)
    {
        root = recursiveInsert(root, insertValue);
    }

    public int GetHeight(Node current)
    {
        if (current is null)
        {
            return 0;
        }

        return current.height;
    }

    public int GetBalanceFactor(Node node)
    {
        if (node is null)
        {
            return 0;
        }

        return GetHeight(node.left) - GetHeight(node.right);
    }

    public Node rightRotation(Node y)
    {
        Console.WriteLine("Right Rotationnnn!!!!!!!!!!!");
        Node x = y.left;
        Node z = x.right;

        x.right = y;
        y.left = z;

        y.height = 1 + Math.Max(GetHeight(y.left), GetHeight(y.right));
        x.height = 1 + Math.Max(GetHeight(x.left), GetHeight(x.right));

        return x;
    }
    
    public Node leftRotation(Node y)
    {
        Console.WriteLine("Left Rotationnnn!!!!!!!!!!!");
        Node x = y.right;
        Node z = x.left;

        x.left = y;
        y.right = z;

        y.height = 1 + Math.Max(GetHeight(y.left), GetHeight(y.right));
        x.height = 1 + Math.Max(GetHeight(x.left), GetHeight(x.right));

        return x;
    }
    

    private Node recursiveInsert(Node current, int insertValue)
    {
        
        if (current is null)
        {
            return new Node(insertValue);
        }

        if (insertValue < current.value)
        {
            current.left = recursiveInsert(current.left, insertValue);
        }
        else if (insertValue > current.value)
        {
            current.right = recursiveInsert(current.right, insertValue);
        }

        current.height = 1 + Math.Max(GetHeight(current.left), GetHeight(current.right));
        current.balanceFactor = GetBalanceFactor(current);

        current = BalanceNode(current, insertValue);
        

        return current;
        //This current should be the updated rot node since it has been inserted recursively
    }

    private Node BalanceNode(Node current, int value)
    {
        if (current.balanceFactor > 1 && value < current.left.value)
        {
            return rightRotation(current);
        }

        if (current.balanceFactor < -1 && value > current.right.value)
        {
            return leftRotation(current);
        }

        if (current.balanceFactor > 1 && value > current.left.value)
        {
            current.left = leftRotation(current.left);
            return rightRotation(current);
        }

        if (current.balanceFactor < -1 && value < current.right.value)
        {
            current.right = rightRotation(current.right);
            return leftRotation(current);
        }

        return current;
    }

    //Non-recursive search
    public bool find2(int searchValue, BinaryTree tree)
    {
        bool status = false;
        Node window = tree.root;
        Node previous = null;

        if (window.value == searchValue)
        {
            status = true;
        }
        else
        {
            while (window.value != searchValue)
            {
                if (searchValue <= window.value)
                {
                    previous = window;
                    window = window.left;
                }
                else
                {
                    previous = window;
                    window = window.right;
                }
                
                if (window is null){ break;}
                Console.WriteLine("Current window: " + window.value);
            }

            if (previous.value == searchValue)
            {
                // Console.WriteLine("The previous Value: " + previous.value);
                
                status = true;
            }
            else
            {
                // Console.WriteLine("The previous Value-2: " + window.value);
                status = false;
            }
        }

        Console.WriteLine("Previous Value: " + previous?.value);
        return status;
    }

    public void find(int? value)
    {
        value = recursiveFind(value, root);
        //
        // if (value is not null)
        // {
        //     Console.WriteLine("The number " + value +  " was found");
        // }
    }

    private int? recursiveFind(int? value, Node current)
    {
        if (current is null)
        {
            Console.WriteLine("Current is null");
            return null;
        }
        if (current.value == value)
        {
            Console.WriteLine("Value found in recursion function: " + value);
            return value;
        }

        if (value < current.value)
        {
            recursiveFind(value, current.left);
        }
        else if(value > current.value)
        {
            recursiveFind(value, current.right);
        }

        // Console.WriteLine("Value seen: " + value);
        return null;
    }


    public void TraverseInOrder(Node node)
    {
        if (node is null){ return;}
        
        TraverseInOrder(node.left);
        Console.Write(node.value + "  ");
        TraverseInOrder(node.right);
    }
    
    
    public void TraversePreOrder(Node node)
    {
        if (node is null){ return;}
        
        Console.Write(node.value + "  ");
        TraversePreOrder(node.left);
        TraversePreOrder(node.right);
    }
    
    
    public void TraversePostOrder(Node node)
    {
        if (node is null){ return;}
        
        TraversePostOrder(node.left);
        TraversePostOrder(node.right);
        Console.Write(node.value + "  ");
    }
    
    
    
    
    
    
    
    
    
    
  
}