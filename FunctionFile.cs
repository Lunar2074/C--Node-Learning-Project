namespace Project
{
    internal class Functions
    {
            public static void EdgeExists(NodeObject from, NodeObject to)
    {
        if (from != null && to != null)
        {
            Console.WriteLine($"Edge exists between {from.Name} and {to.Name}");
        }
        else
        {
            Console.WriteLine("One or both nodes are null. Cannot determine edge existence.");
        }
        
    }  
        public static bool CheckNodesExist(int id, List<NodeObject> nodes)
        {
            NodeObject node = nodes.Find(n => n.Id == id);   
        {
            if (node != null)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Node does not exist.");
                return false;
            }
        }
        }
        public static object FindNodeById(int id, List<NodeObject> nodes)
        {
            NodeObject node = nodes.Find(n => n.Id == id);
            if (node != null)
            {
                Console.WriteLine($"Node found: {node.Name} with ID {node.Id}");
            }
            else
            {
                Console.WriteLine("Node not found.");
                return null;
            }
            return node;
        }
        public static void ListEdgesOfNode(List<EdgeObject> edges, List<NodeObject> nodes)
        {

            // TODO: I need to make something that checks if the node exists, then plug it in.
            Console.WriteLine("Please enter the ID of the node you want to check:");
            int id = int.Parse(Console.ReadLine());
            NodeObject node = (NodeObject)FindNodeById(id, nodes);
            if(CheckNodesExist(id, nodes) == false)
            {
                return; // exits the method if the node does not exist
            }
            Console.WriteLine($"Edges connected to {node.Name}:");
            if (node == null)
            {
                Console.WriteLine("Node not found. Cannot list edges.");
                return; // exits the method if the node is not found
            }
            foreach (var edge in edges)
            {
                if (edge.From == node) // checks if the current edge starts from the node
                {
                    Console.WriteLine($"- Edge Towards {edge.To.Name}");
                }
                else if (edge.To == node) // checks if the current edge ends at the node
                {
                    Console.WriteLine($"- Edge From {edge.From.Name}");
                }
            }
        }
}
}