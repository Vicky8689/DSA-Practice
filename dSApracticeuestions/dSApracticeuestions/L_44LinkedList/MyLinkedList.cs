using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dSApracticeuestions.L_44LinkedList
{
    public class MyLinkedList
    {
        public  Node Head {  get; set; }
        public Node Last { get; set; }
        public MyLinkedList(int data)
        {
            Head = new Node { data = data, next = null };
            Last = Head;
        }
        public void AddAtEnd(int data)
        {
            this.Last.next = new Node { data = data, next = null };
            this.Last = this.Last.next;
        }
        public void AddAtStart(int data)
        {
            Node temp = new Node { data = data, next = Head };
            this.Head = temp;
        }
        public void InsertAt(int val ,int data)
        {
            int count = 1;
            Node temp = Head;
            while (count<val-1)
            {
                temp = temp.next;
                ++count;
            }
            Node newNode = new Node { data = data, next = temp.next };
            temp.next = newNode;
        }
        public void PrintLinkedList()
        {
            Node temp = Head;
            while (temp != null)
            {
                Console.Write(temp.data + "-->>");
                temp = temp.next;
            }
            Console.WriteLine("Null");
        }
       
        //insert at

        //deletat at position
        public  void ReverseSolve(Node p ,Node c )
        {             
            if (c== null)
            {
                Head = p;
                return;
            }
            Node f = c.next;
            c.next = p;

            ReverseSolve( c, f);

        }
        public void ReverseRecurSive()
        {
            if (Head is null || Head.next is null)
            {
                return;
            }
            Node c = Head;
            Node p = null;
            this.Last = Head;

            ReverseSolve(p,c );

        }

        public void Reverse()
        {
            if(Head is null || Head.next is null)
            {
                return;
            }
            Node c = Head;
            Node P = null;
            this.Last = Head;
            while (c != null)
            {
                Node f= c.next;
                c.next = P;
                P = c;
                c = f;

            }
            this.Head = P;

        }

        public int Length
        {
            get {
                if (Head is null)
                {
                    return 0; 
                }

                Node temp = Head;
                int count = 0;
                while (temp!=null)
                {
                    temp = temp.next;
                    count++;
                }

                return count;

            }
        }
        public int Middle
        {
            get {
                if (Head is null)
                {
                    return 0;
                }
                Node temp = Head;
                int count = 0;
                int ans = (Length / 2) + 1;
                while (temp != null)
                {
                    count++;
                    if (count==ans)
                    {
                        return temp.data;
                    }
                    temp = temp.next;
                }
                return 0;
            }
        }

        public Node GetMiddle()
        {
            if (Head is null)
            {
                return null;
            }
            if (Head.next is null)
            {
                return Head;
            }
            if (Head.next.next is null)
            {
                return Head.next;
            }
            Node fast  = Head;
            Node slow  = Head;

            while (fast?.next != null)
            {
                fast = fast?.next?.next;
                slow = slow?.next;
            }
            return slow;
            
        }

        public Node GetMiddleRecusiveSolve(Node? fast , Node? Slow)
        {
            if (fast?.next==null)
            {
                return Slow;
            }
          return   GetMiddleRecusiveSolve(fast?.next?.next,Slow?.next);

        }

        public Node GetMiddleRecusive()
        {
            if (Head is null)
            {
                return null;
            }
            if (Head.next is null)
            {
                return Head;
            }
            if (Head.next.next is null)
            {
                return Head.next;
            }
            Node fast = Head;
            Node slow = Head;
            
            return GetMiddleRecusiveSolve(fast, slow); ;

        }

        public Node ReverseKthListSolve(Node curr,int Count ,int k )
        {
            if (k==Count || curr?.next ==null )
            {
                Count = 0;
                Head = curr;
                return curr;
            }
            Node pre = ReverseKthListSolve(curr?.next, Count + 1, k);
            if (curr?.next != null)
            {
                curr.next = ReverseKthListSolve(curr?.next, Count + 1, k);
            }
           // Head = pre;
//            Head = curr;
            return pre;

        }
        //public Node ReverseKthList(Node head, int k) { 


        //}


        public Node ReverseKthList(Node head, int k)
        {
            //base case
            if (head == null)
            {
                return null;
            }
            //step 1 

            Node prv = null!;
            Node curr = head!;
            Node next = null!;
            int count = 0;
            while (curr != null && count < k)
            {
                next = curr.next;
                curr.next = prv;
                prv = curr;
                curr = next;
                count++;
            }
            if (next != null)
            {
                head.next = ReverseKthList(next, k);
            }
            return prv;
        }



}
}
