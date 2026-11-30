namespace FluentAvalonia.UI.Controls;

internal static class SelectionTreeHelper
{
    public static void TraverseIndexPath(
        SelectionNode root,
        IndexPath path,
        bool realizeChildren,
        Action<SelectionNode, IndexPath, int, int> nodeAction)
    {
        var node = root;

        for (int depth = 0; depth < path.GetSize(); depth++)
        {
            int childIndex = path.GetAt(depth);
            nodeAction(node, path, depth, childIndex);

            if (depth < path.GetSize() - 1)
            {
                node = node.GetAt(childIndex, realizeChildren);
            }
        }
    }

    public static void Traverse(
        SelectionNode root,
        bool realizeChildren,
        Action<TreeWalkNodeInfo> nodeAction)
    {
        var pendingNodes = new List<TreeWalkNodeInfo>();
        var current = new IndexPath(null);

        pendingNodes.Add(new TreeWalkNodeInfo(root, current));

        while (pendingNodes.Count > 0)
        {
            var nextNode = pendingNodes.Last();
            pendingNodes.RemoveAt(pendingNodes.Count - 1);
            int count = realizeChildren ? nextNode.Node.DataCount : nextNode.Node.ChildrenNodeCount;
            for (int i = count - 1; i >= 0; i--)
            {
                var child = nextNode.Node.GetAt(i, realizeChildren);
                var childPath = nextNode.Path.CloneWithChildIndex(i);
                if (child != null)
                {
                    pendingNodes.Add(new TreeWalkNodeInfo(child, childPath, nextNode.Node));
                }
            }

            // Queue the children first and then perform the action. This way
            // the action can remove the children in the action if necessary
            nodeAction(nextNode);
        }
    }

    public struct TreeWalkNodeInfo
    {
        public TreeWalkNodeInfo(SelectionNode node, IndexPath indexPath, SelectionNode parent)
        {
            node = node ?? throw new ArgumentNullException(nameof(node));

            Node = node;
            Path = indexPath;
            ParentNode = parent;
        }

        public TreeWalkNodeInfo(SelectionNode node, IndexPath indexPath)
        {
            node = node ?? throw new ArgumentNullException(nameof(node));

            Node = node;
            Path = indexPath;
            ParentNode = null;
        }

        public SelectionNode Node { get; }
        public IndexPath Path { get; }
        public SelectionNode ParentNode { get; }
    };

}
