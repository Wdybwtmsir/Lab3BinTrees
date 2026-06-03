using Lab3BinTrees;

BinaryTree<int> tree = new BinaryTree<int>();
tree.Root = new BinaryTreeNode<int>(10)
{
    Left = new BinaryTreeNode<int>(5)
    {
        Left = new BinaryTreeNode<int>(3),
        Right = new BinaryTreeNode<int>(7)
        {
            Left = new BinaryTreeNode<int>(6)
        }
    },
    Right = new BinaryTreeNode<int>(15)
    {
        Left = new BinaryTreeNode<int>(12),
        Right = new BinaryTreeNode<int>(20)
    }
};

Console.WriteLine("Дерево создано");
Console.WriteLine("Инфиксный обход:");
var nodes = tree.Traverse(TraversalEnum.INORDER);
foreach (var node in nodes)
{
    Console.Write(node.Data + " ");
}
Console.WriteLine("\n");


Console.WriteLine("Задание Дерево номер 5");
int leftCount = tree.CountLeftChildren();
Console.WriteLine($"Количество левых дочерних вершин: {leftCount}");
Console.WriteLine();


Console.WriteLine(" Задание Дерево номер 15");
Console.Write("Введите N: ");
int n = int.Parse(Console.ReadLine());
Console.WriteLine($"Первые {n} вершин в инфиксном порядке:");
tree.PrintFirstN(n);
Console.WriteLine();

Console.WriteLine("Задание Дерево номер 24 ");
var lastMaxOddNode = tree.FindLastMaxOdd();
if (lastMaxOddNode != null)
{
    Console.WriteLine($"Последняя вершина с максимальным нечётным значением: {lastMaxOddNode.Data}");
}
else
{
    Console.WriteLine("Нечётных вершин в дереве нет :(((.");
}

Console.ReadKey();