namespace The_Detective.Model
{
    public enum NodeType
    {
        Person,
        Location,
        Item,
        Time,
        Document
    }

    public enum EdgeType
    {
        Relationship, 
        Statement,    
        Evidence,     
        Motive,       
        MurderAct  
    }

    public enum EdgeState
    {
        Hidden,
        Neutral,
        Contradicted,
        Confirmed
    }
}