using Randoms;

Console.WriteLine("Hello, World!");

var newTree = new BinaryTree();
//
// newTree.root  = new Node(10);

// newTree.root.right = new Node(11);
// newTree.root.left = new Node(7);
// newTree.root.left.left = new Node(6);
// newTree.root.right.right = new Node(12);
// newTree.root.right.right.right = new Node(13);
// newTree.root.right.left = new Node(11);

// Console.WriteLine("The balance factor of the root is: " + newTree.root.balanceFactor);
//
//
newTree.Insert(2);
newTree.Insert(3);
newTree.Insert(4);
newTree.Insert(10);
newTree.Insert(14);
newTree.Insert(15);

// Console.WriteLine("The balance factor of the root is: " + newTree.root.balanceFactor);

//
newTree.TraversePreOrder(newTree.root);
Console.WriteLine("\n");
newTree.find(15);
//


var btree = new BTree(4);
btree.insert(10);
btree.insert(14);
btree.insert(15);
btree.insert(21);
btree.insert(30);
btree.insert(23);
btree.insert(31);
btree.insert(33);


btree.traverse();
// newTree.find(15, newTree);



// int[] numbers = {5, 6, 7, 8, 9, 10};
//
// foreach (var num in numbers)
// {
//     newTree.Insert(num, newTree);
// }

// newTree.Insert(8, newTree);
// Console.WriteLine(newTree.root.right.value);

// var test = newTree.find(8, newTree);
// Console.WriteLine();
// if (test == true)
// {
//     Console.WriteLine("Found 8");
// }


// Console.WriteLine(newTree.root.right.value);


// var newGraph = new GraphNode(10);
//
// newGraph.AddNodeToGraph(9);

// Console.WriteLine(newGraph.value);

// for (int i = 0; i < newGraph.Neighbours.Count; i++)
// {
//     Console.WriteLine(newGraph.Neighbours[i].value);
//     
//     var neighbour =  newGraph.Neighbours[i];
//     Console.WriteLine("Neighbour's neighbours: " + neighbour.Neighbours[i].value);
// }


















