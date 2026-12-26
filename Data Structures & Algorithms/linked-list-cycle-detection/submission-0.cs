/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        var set = new HashSet<ListNode>();

        ListNode curr = head;

        while(curr!=null){
            if(set.Contains(curr)) break;
            else {set.Add(curr); curr = curr.next;}
        }

        if(curr == null) return false;
        return true;
    }
}
