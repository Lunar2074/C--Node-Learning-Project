namespace Project
{
    public class NodeObject
    {
        public int Id { get; }
        public string Name { get; }
        public int Index { get; }
        public NodeObject(int id, string name, int index)
        {
            Id = id;
            Name = name;
            Index = index;
        }
    }
    public class EdgeObject
    {
        public NodeObject From { get;}
        public NodeObject To { get;}
        public int Id { get; }
        public bool Exists { get; set; }
        public EdgeObject(NodeObject from, NodeObject to, int id)
        {
            From = from;
            To = to;
            Exists = true;
            Id = id;

        }
    }


}
