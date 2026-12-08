using System.Collections.Generic;

public class DirectoryNode
{
    public string Name { get; set; }
    public List<DirectoryNode> Children { get; set; }

    public DirectoryNode(string name)
    {
        Name = name;
        Children = new List<DirectoryNode>();
    }
}
