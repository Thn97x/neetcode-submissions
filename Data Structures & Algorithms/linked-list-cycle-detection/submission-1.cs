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

        if(head == null){
            return false;
        }
        Dictionary<ListNode, int> count = new Dictionary<ListNode, int>();
        
        while(head.next != null){
            if(count.GetValueOrDefault(head.next) > 0){
                return true;
            }
            else{
                count[head.next] = 1;
            }
            head = head.next;
        }
        return false;


    }
}
