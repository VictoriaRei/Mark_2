using Mark_2;

namespace Mark_2

{
    public class SingleLinkedList
    {
        private Node first;

        public Node FirstNode
        {
            get { return first; }
        }
        public void AddFirst(int data)
        {
            Node p = new Node(data);
            p.Link = first;
            first = p;
        }

        public void AddLast(int data)
        {
            if (first == null)
            {
                first = new Node(data);
            }
            else
            {
                Node p = first;
                while (p.Link != null)
                {
                    p = p.Link;
                }
                p.Link = new Node(data);
            }
        }

        public bool AddAtPosition(int pos, int data)
        {
            bool success = false;

            if (pos == 1)
            {
                AddFirst(data);
                success = true;
            }
            else if (first != null && pos > 1)
            {
                Node p = first;
                int currentPos = 1;

                while (p != null && currentPos < pos - 1)
                {
                    p = p.Link;
                    currentPos++;
                }

                if (p != null)
                {
                    Node q = new Node(data);
                    q.Link = p.Link;
                    p.Link = q;
                    success = true;
                }
            }

            return success;
        }

        public void RemoveFirst()
        {
            if (first != null)
            {
                first = first.Link;
            }
        }

        public void RemoveLast()
        {
            if (first != null)
            {
                if (first.Link == null)
                {
                    first = null;
                }
                else
                {
                    Node p = first;
                    while (p.Link.Link != null)
                    {
                        p = p.Link;
                    }
                    p.Link = null;
                }
            }
        }

        public bool RemoveAtPosition(int pos)
        {
            bool success = false;

            if (first != null)
            {
                if (pos == 1)
                {
                    first = first.Link;
                    success = true;
                }
                else
                {
                    Node p = first;
                    int currentPos = 1;

                    while (p.Link != null && currentPos < pos - 1)
                    {
                        p = p.Link;
                        currentPos++;
                    }

                    if (p.Link != null)
                    {
                        p.Link = p.Link.Link;
                        success = true;
                    }
                }
            }

            return success;
        }

        public void Clear()
        {
            first = null;
        }

        public SingleLinkedList ProcessVariant21(SingleLinkedList resultList, int k, int n)
        {
            if (first != null && k > 0)
            {
                Node p = first;
                int count = 1;

                while (p != null)
                {
                    if (count % k == 0 && p.Info <= n)
                    {
                        resultList.AddLast(p.Info);
                    }
                    p = p.Link;
                    count++;
                }
            }

            return resultList;
        }
        public string Print()
        {
            Node p = first;
            string res = "";
            while (p != null)
            {
                res += p.Info + " , ";
                p = p.Link;
            }
            return res;
        }
    }
}