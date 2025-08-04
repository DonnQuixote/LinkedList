using System.Numerics;

class MyLinkedList
{
    LinkedNode virHead;
    int size;
    public MyLinkedList() {
        size =0;
        virHead = new LinkedNode();
    }

    public void InitialLinkedList(int[] num)
    {
        for (int i = 0; i < num.Length; i++)
        {
            AddAtIndex(size,num[i]);
        }
    }

    public void Print(LinkedNode headNode = null)
    {
        if (headNode == null)
        {
            headNode = virHead;
        }
        Console.WriteLine("The LinkedList is:");
        LinkedNode tmp = headNode.next;
        int i = 0;
        while (tmp != null)
        {
            int val = tmp.val;
            Console.WriteLine($"index{i++} : {val}");
            tmp = tmp.next;
        }
    }
    
    public int Get(int index) {
        if(index > size-1) return -1;
        LinkedNode curNode = virHead;
        int count =0;
        while(curNode !=null && count <=index){
            curNode = curNode.next;
            count++;
        }
        return curNode.val;
    }
    
    public void AddAtHead(int val) {
        AddAtIndex(0,val);
    }
    
    public void AddAtTail(int val) {
        AddAtIndex(size,val);
    }
    
    public void AddAtIndex(int index, int val) {
        if(index > size) return;
        LinkedNode newNode = new LinkedNode(val);
        if(index ==0){
            newNode.next = virHead.next;
            virHead.next = newNode;
            size++;
            return;
        }
        LinkedNode lastNode = virHead;
        LinkedNode curNode = virHead.next;
        while(index > 0 && curNode != null){
            index--;
            lastNode = curNode;
            curNode = curNode.next;
        }
        if(size == index){
            lastNode.next = newNode;
        }else{
            newNode.next = curNode;
            lastNode.next = newNode;
        }
        size++;
    }
    
    public void DeleteAtIndex(int index) {
        if(index >size-1 || size ==0) return;
        if(index == 0){
            LinkedNode tempNode = virHead.next;
            virHead.next = virHead.next.next;
            // delete tempNode; C#GC
            size--;
            return;
        }
        LinkedNode lastNode = virHead;
        while(index > 0 && lastNode != null){
            index--;
            lastNode = lastNode.next;
        }
        LinkedNode tmpNode = lastNode.next;
        if(size == index){
            lastNode.next = null;
            // delete tmpNode; C#GC
        }else{
            lastNode.next = lastNode.next.next;
            // delete tmpNode; C#GC
        }
        size--;
    }
    
    //给定两升序的链表，合并为一个升序链表
    public LinkedNode SortNodeList(LinkedNode head1, LinkedNode head2)
    {
        LinkedNode p1 = head1.next;
        LinkedNode p2 = head2.next;
        LinkedNode vh = new LinkedNode();
        LinkedNode curNode = vh;
        while (p1 != null && p2 !=null)
        {
            if (p1.val < p2.val)
            {
                curNode.next = p1;
                p1 = p1.next;
            }
            else
            {
                curNode.next = p2;
                p2 = p2.next;
            }
            curNode = curNode.next;
        }

        curNode.next = p1 != null ? p1 : p2;
        return vh;
    }
    
    //翻转链表
    public LinkedNode ReverseList(LinkedNode head) {
        if(head == null || head.next == null) return head;
        LinkedNode curNode = head.next;
        head.next= null;
        LinkedNode preNode = head;
        while(curNode!=null){
            LinkedNode nextNode = curNode.next;
            curNode.next = preNode;
            preNode = curNode;
            curNode = nextNode; 
        }
        return preNode; 
    }
    
    //删除倒数某个结点
    public LinkedNode RemoveNthFromEnd(LinkedNode head, int n) {
        LinkedNode vHead = new LinkedNode();
        vHead.next = head;
        LinkedNode fastHead = vHead ;
        LinkedNode slowHead = vHead;
        while(n >0){
            fastHead = fastHead.next;
            n--;
        }
        LinkedNode preNode = vHead;
        while(fastHead !=null){
            fastHead = fastHead.next;
            preNode = slowHead;
            slowHead = slowHead.next;
        }
        preNode.next = slowHead.next;
        return vHead.next;
    }
    
    //链表元素两两交换位置
    public LinkedNode SwapPairs(LinkedNode head) {
        if(head ==null || head.next == null) return head;
        LinkedNode newHead = head.next;
        LinkedNode preNode = head;
        LinkedNode curNode = head.next;
        LinkedNode preStepNode = null;
        while(curNode !=null){
            //记录下一轮的新开始
            LinkedNode nextNode = curNode.next;
            //本轮交换
            preNode.next = nextNode;
            curNode.next = preNode;
            if(preStepNode!=null){
                preStepNode.next = curNode;
            }
            preStepNode = preNode;
            //下一轮的新指针
            preNode = nextNode;     
            curNode = nextNode ==null ? null : nextNode.next;
        }
        return newHead;
    }

    //链表相交无环求相交结点
    public LinkedNode GetIntersectionNode(MyLinkedList list1,MyLinkedList list2)
    {
        int difference = list1.size - list2.size;
        LinkedNode moreHead;
        LinkedNode lessHead;
        if (difference < 0)
        {
            moreHead = list2.virHead.next;
            lessHead = list1.virHead.next;
            difference *= -1;
        }
        else
        {
            moreHead = list2.virHead.next;
            lessHead = list1.virHead.next;
        }

        while (difference-- > 0)
        {
            moreHead = moreHead.next;
        }

        while (moreHead != null && lessHead != null && moreHead != lessHead)
        {
            moreHead = moreHead.next;
            lessHead = lessHead.next;
        }

        if (moreHead == null || lessHead == null) return null;
        return moreHead;
    }
    
    //环形链表找出入环的第一个结点
    //2(x+y) = x+y+n(y+z),n=1表示快指针在环内的第二圈时与慢指针相遇；
    //考虑极端情况在入口点相遇，则2x = x+nZ，其他情况不会相遇，剩下的就是环内首次相遇
    public LinkedNode DetectCycle(LinkedNode head) {
        if(head == null || head.next == null || head.next.next == null) return null;
        LinkedNode virNode = new LinkedNode();
        virNode.next = head;
        LinkedNode slowNode = head;
        LinkedNode fastNode = head.next;
        while(fastNode!= null && fastNode.next != null && slowNode != fastNode){
            slowNode = slowNode.next;
            fastNode = fastNode.next.next;
        }
        if(fastNode == null ||fastNode.next == null || slowNode == null) return null;
        LinkedNode otherNode = virNode;
        while(otherNode != fastNode){
            otherNode = otherNode.next;
            fastNode = fastNode.next;
        }
        return fastNode;
    }
    
    public class LinkedNode
    {
        public int val;
        public LinkedNode next;
        public LinkedNode(int _val = 0, LinkedNode _next = null)
        {
            this.val = _val;
            this.next = _next;
        }
    }

    static void Main()
    {
        MyLinkedList list = new MyLinkedList();
        int[] nums = { 3, 2, 8, 5, 7, 1, 9, 4 ,6};
        list.InitialLinkedList(nums);
        // list.Print();
        
        MyLinkedList list2 = new MyLinkedList();
        int[] nums2 = { 1, 3};
        list2.InitialLinkedList(nums2);
        list2.Print();

        MyLinkedList list3 = new MyLinkedList();
        int[] nums3 = { 2, 4};
        list3.InitialLinkedList(nums3);
        list3.Print();

        LinkedNode resultNode = list2.SortNodeList(list2.virHead, list3.virHead);
        list2.Print(resultNode);
    }
}