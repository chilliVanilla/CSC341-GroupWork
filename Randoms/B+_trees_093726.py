class BPlusTreeNode:
    def __init__(self, order, is_leaf=False):
        self.order = order
        self.is_leaf = is_leaf
        self.keys = []
        self.children = []
        self.next = None  # used for leaf node linkage


class BPlusTree:
    def __init__(self, order=4):
        if order < 3:
            raise ValueError("Order must be >= 3")
        self.order = order
        self.root = BPlusTreeNode(order, is_leaf=True)

    def search(self, key):
        node = self.root
        while not node.is_leaf:
            i = 0
            while i < len(node.keys) and key >= node.keys[i]:
                i += 1
            node = node.children[i]

        for i, k in enumerate(node.keys):
            if k == key:
                return node.children[i]  # value stored alongside key
        return None

    def insert(self, key, value):
        root = self.root
        split_key, new_node = self._insert_internal(root, key, value)

        if split_key is not None:
            new_root = BPlusTreeNode(self.order, is_leaf=False)
            new_root.keys = [split_key]
            new_root.children = [root, new_node]
            self.root = new_root

    def _insert_internal(self, node, key, value):
        if node.is_leaf:
            return self._insert_into_leaf(node, key, value)

        i = 0
        while i < len(node.keys) and key >= node.keys[i]:
            i += 1

        split_key, new_child = self._insert_internal(node.children[i], key, value)

        if split_key is None:
            return None, None

        node.keys.insert(i, split_key)
        node.children.insert(i + 1, new_child)

        if len(node.children) <= self.order:
            return None, None

        return self._split_internal(node)

    def _insert_into_leaf(self, leaf, key, value):
        i = 0
        while i < len(leaf.keys) and leaf.keys[i] < key:
            i += 1

        if i < len(leaf.keys) and leaf.keys[i] == key:
            leaf.children[i] = value
            return None, None

        leaf.keys.insert(i, key)
        leaf.children.insert(i, value)

        if len(leaf.keys) < self.order:
            return None, None

        return self._split_leaf(leaf)

    def _split_leaf(self, leaf):
        mid = len(leaf.keys) // 2

        new_leaf = BPlusTreeNode(self.order, is_leaf=True)
        new_leaf.keys = leaf.keys[mid:]
        new_leaf.children = leaf.children[mid:]

        leaf.keys = leaf.keys[:mid]
        leaf.children = leaf.children[:mid]

        new_leaf.next = leaf.next
        leaf.next = new_leaf

        return new_leaf.keys[0], new_leaf

    def _split_internal(self, node):
        mid = len(node.keys) // 2
        split_key = node.keys[mid]

        new_node = BPlusTreeNode(self.order, is_leaf=False)
        new_node.keys = node.keys[mid + 1:]
        new_node.children = node.children[mid + 1:]

        node.keys = node.keys[:mid]
        node.children = node.children[:mid + 1]

        return split_key, new_node


# Example usage
if __name__ == "__main__":
    bpt = BPlusTree(order=4)

    data = [(10, "A"), (20, "B"), (5, "C"), (6, "D"), (12, "E"), (30, "F"), (7, "G")]

    for k, v in data:
        bpt.insert(k, v)

    print(bpt.search(12))  # E
    print(bpt.search(7))   # G
    print(bpt.search(99))  # None