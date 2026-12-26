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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode tracker1 = list1;
        ListNode tracker2 = list2;
        ListNode newList = null; //head
        ListNode prev = null;
        int x = 0;
        while(tracker1 != null && tracker2 != null){
            if(tracker1.val > tracker2.val){
                if(x == 0) {newList = new ListNode(tracker2.val,null); x++; prev=newList;}
                else {ListNode curr = new ListNode(tracker2.val,null); prev.next = curr; prev = curr;}
                tracker2 = tracker2.next;
            }else{
                if(x == 0) {newList = new ListNode(tracker1.val,null); x++; prev=newList;}
                else {ListNode curr = new ListNode(tracker1.val,null); prev.next = curr; prev = curr;}
                tracker1 = tracker1.next;
            }
        }
        ListNode rest = tracker1 != null ? tracker1 : tracker2;
        if(prev == null) return rest;      // one of the lists was empty from the start
        prev.next = rest;
        return newList;
        
    }
}