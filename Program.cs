
namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool on = true;
            List<NodeObject> nodes = new List<NodeObject>();
            List<EdgeObject> edges = new List<EdgeObject>();
            while(on == true)
            {
                Console.WriteLine("Select an option: \n1. Create Node \n2. Create Edge \n3. Checks a node's connections \n4. Exit");
                string input = Console.ReadLine();
                switch (input){
                case "1":
                    Console.WriteLine("Enter Node ID:");
                    int id = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Node Name:");
                    string name = Console.ReadLine();
                    int index = nodes.Count + 1;
                    NodeObject node = new NodeObject(id, name, index);
                    Console.WriteLine($"Node created: {node.Name} with ID {node.Id}");
                    nodes.Add(node);
                    break;
                case "2":
                    Console.WriteLine("test");
                    break;
                case "3":
                    Console.WriteLine("");
                    Functions.ListEdgesOfNode(edges, nodes);
                    break;
                case "4":
                    on = false; // turns off the loop and exits the program
                    break;
                }
            }
        }
    }
}