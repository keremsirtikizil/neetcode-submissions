public class Solution {
    public void ReorderList(ListNode head) {
        if(head == null || head.next == null) return;

        int size = 0;
        ListNode curr = head;
        while(curr != null){
            size++;
            curr = curr.next;
        }

        int mid = size / 2;

        ListNode second_head = null;
        curr = head;
        ListNode prev = null;
        int idx = 0;
        while(true){
            if(mid == idx){ second_head = curr; break; }
            prev = curr;
            curr = curr.next;
            idx++;
        }

        prev.next = null;

        ListNode new_second_head = ReverseList(second_head);

        // merge: one from the normal list, one from the reversed list
        ListNode first = head;
        ListNode second = new_second_head;
        while(first != null){
            ListNode next1 = first.next;             // save both next nodes
            ListNode next2 = second.next;

            first.next = second;                     // normal → reversed
            if(next1 != null) second.next = next1;   // reversed → next normal

            first = next1;                           // move both forward
            second = next2;
        }
    }

    private ListNode ReverseList(ListNode head){
        if(head.next == null) return head;

        ListNode new_head = ReverseList(head.next);
        head.next.next = head;
        head.next = null;
        return new_head;
    }
}