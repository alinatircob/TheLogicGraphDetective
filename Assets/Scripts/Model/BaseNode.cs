using System;

namespace The_Detective.Model
{
    public abstract class BaseNode
    {
        public string Id { get; private set; } 
        public string Name { get; private set; } 
        public NodeType Type { get; private set; }

        protected BaseNode(string id, string name, NodeType type)
        {
            Id = id;
            Name = name;
            Type = type;
        }
    }

    public class PersonNode : BaseNode
    {
        public int Age { get; private set; }
        
        public PersonNode(string id, string name, int age) 
            : base(id, name, NodeType.Person)
        {
            Age = age;
        }
    }

    public class LocationNode : BaseNode
    {
        public LocationNode(string id, string name) 
            : base(id, name, NodeType.Location) { }
    }

    public class ItemNode : BaseNode
    {
        public ItemNode(string id, string name) 
            : base(id, name, NodeType.Item) { }
    }

    public class TimeNode : BaseNode
    {
        public TimeNode(string id, string timeValue) 
            : base(id, timeValue, NodeType.Time) { }
    }
}