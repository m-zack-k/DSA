// using System;

// /**
//  * Definition for singly-linked list.
//  * public class ListNode {
//  *     public int val;
//  *     public ListNode next;
//  *     public ListNode(int val=0, ListNode next=null) {
//  *         this.val = val;
//  *         this.next = next;
//  *     }
//  * }
//  */
// public class Solution {
//     public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
//         ListNode list3 = new ListNode;
//         if (list1.next == null){
//             while (list2.next != null){
//                 list3 = new ListNode(list2.val, list3);
//             }
//         } else if (list2.next == null)
//         {
//             while (list1.next != null){
//                 list3 = new ListNode(list1.val, list3);
//             }
//         } else if (list1.val < list2.val){
            
//         }
//     }
// }