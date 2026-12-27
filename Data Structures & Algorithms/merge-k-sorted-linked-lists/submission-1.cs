public class Solution {    
    public ListNode MergeKLists(ListNode[] lists) {
        var pq = new PriorityQueue<ListNode, int>(lists.Where(head => head != null).Select(head => (head, head.val))); // O(k)  
        ListNode new_head = null;
        ListNode prev = null;

        while(pq.Count > 0){
            ListNode min = pq.Dequeue();

            if(prev == null) new_head = min;     // first node
            else prev.next = min;
            prev = min;

            if(min.next != null) pq.Enqueue(min.next, min.next.val);
        }
        
        return new_head;
    }
}