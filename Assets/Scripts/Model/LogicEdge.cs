using System;

namespace The_Detective.Model
{
    public class LogicEdge
    {
        public string Id { get; private set; }
        public BaseNode Source { get; private set; }
        public BaseNode Target { get; private set; }
        
        public EdgeType Type { get; private set; }
        public EdgeState State { get; set; } 
        
        public string Description { get; private set; }

        public LogicEdge(BaseNode source, BaseNode target, EdgeType type, string description)
        {
            string uniqueHash = Guid.NewGuid().ToString().Substring(0, 5);
            Id = $"{source.Id}_{type}_{target.Id}_{uniqueHash}"; 
            
            Source = source;
            Target = target;
            Type = type;
            State = EdgeState.Neutral;
            Description = description;
        }
    }
}