namespace MyBehaviorTree
{
    public enum NodeStatus
    {
        Success,
        Failure,
        Running
    }

    public abstract class Node
    {
        protected Node mParent;
        protected string mName;

        public Node(string name)
        {
            mName = name;
        }

        public string Name { get => mName; }
        public Node Parent { get => mParent; set => mParent = value; }
    }
}

