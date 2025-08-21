using System;
using System.Collections.Generic;

class FamilyMember
{
    public string name;
    public List<FamilyMember> children;

    public FamilyMember(string name)
    {
        this.name = name;
        this.children = new List<FamilyMember>();
    }
}

class FamilyTree
{
    private FamilyMember firstDude;  

    public FamilyTree(string rootName)
    {
        firstDude = new FamilyMember(rootName);
    }



    public void AddChild(string parentName, string childName)
    {
        var parent = FindMember(parentName);
        if (parent != null)
        {
            parent.children.Add(new FamilyMember(childName));
            Console.WriteLine($"{childName} added as child of {parentName}");
        }
        else
        {
            Console.WriteLine($"Parent {parentName} not found.");
        }
    }

    public void PrintChildren(string parentName)
    {
        var parent = FindMember(parentName);
        if (parent == null)
        {
            Console.WriteLine($"Parent {parentName} not found.");
            return;
        }

        Console.WriteLine($"Children of {parentName}:");
        foreach (var c in parent.children)
            Console.WriteLine($"- {c.name}");
    }

    public void PrintAllMembers()
    {
        if (firstDude == null) return;

        Queue<FamilyMember> queue = new Queue<FamilyMember>();
        queue.Enqueue(firstDude);

        Console.WriteLine("Family Tree Members:");
        while (queue.Count > 0)
        {
            FamilyMember current = queue.Dequeue();
            Console.WriteLine(current.name);

            foreach (var child in current.children)
                queue.Enqueue(child);
        }
    }


    public FamilyMember FindMember(string name)
    {
        return FindMember(firstDude, name);
    }

    private FamilyMember FindMember(FamilyMember node, string target)
    {
        if (node == null) return null;
        if (node.name == target) return node;

        foreach (var child in node.children)
        {
            var found = FindMember(child, target);
            if (found != null) return found;
        }
        return null;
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
        tree.PrintAllMembers(); 
    }
}
