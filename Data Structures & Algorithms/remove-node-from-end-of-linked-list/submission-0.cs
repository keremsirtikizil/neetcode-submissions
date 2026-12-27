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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        int size = 0;
        ListNode curr = head;
        while(curr!=null){
            size++;
            curr = curr.next; 
        }

        int toBeRemovedIndex = size-n; // starting from 0th index
        if(toBeRemovedIndex == 0){
            return head.next;
        }
        else if(toBeRemovedIndex < 0) return null;
        
        curr = head;
        ListNode prev = null;
        for(int i = 0; i < toBeRemovedIndex; i++){
            prev = curr;
            curr = curr.next;
        }

        prev.next = curr.next;

        return head;

        
        

    }

   
}
