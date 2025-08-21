using System;
using System.Collections.Generic;

class FamilyMember
{
    public string Name { get; set; }
    public List<FamilyMember> Children { get; set; }

    public FamilyMember(string name)
    {
        Name = name;
        Children = new List<FamilyMember>();
    }

    public void AddChild(FamilyMember child)
    {
        Children.Add(child);
    }
}

class FamilyTree
{
    private FamilyMember root;

    public FamilyTree(string rootName)
    {
        root = new FamilyMember(rootName);
    }

    // Find a member in the tree (recursive)
    private FamilyMember FindMember(FamilyMember node, string name)
    {
        if (node == null) return null;
        if (node.Name == name) return node;

        foreach (var child in node.Children)
        {
            var found = FindMember(child, name);
            if (found != null) return found;
        }
        return null;
    }

    public void AddChild(string parentName, string childName)
    {
        var parent = FindMember(root, parentName);
        if (parent != null)
        {
            parent.AddChild(new FamilyMember(childName));
            Console.WriteLine($"{childName} added as child of {parentName}");
        }
        else
        {
            Console.WriteLine($"Parent {parentName} not found.");
        }
    }

    public void PrintChildren(string parentName)
    {
        var parent = FindMember(root, parentName);
        if (parent != null)
        {
            Console.WriteLine($"Children of {parentName}:");
            foreach (var child in parent.Children)
                Console.WriteLine($"- {child.Name}");
        }
        else
        {
            Console.WriteLine($"Parent {parentName} not found.");
        }
    }

    public void PrintFamilyTree()
    {
        Console.WriteLine("\nFamily Tree (Level Order):");
        Queue<FamilyMember> queue = new Queue<FamilyMember>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var member = queue.Dequeue();
            Console.Write($"{member.Name} ");

            foreach (var child in member.Children)
                queue.Enqueue(child);
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        FamilyTree tree = new FamilyTree("Grandparent");

        tree.AddChild("Grandparent", "Parent1");
        tree.AddChild("Grandparent", "Parent2");
        tree.AddChild("Parent1", "Child1");
        tree.AddChild("Parent1", "Child2");
        tree.AddChild("Parent2", "Child3");

        tree.PrintChildren("Parent1");
        tree.PrintFamilyTree();
    }
}
