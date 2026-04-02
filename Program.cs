using System;

namespace CSharpAlgs3
{
    // Node for Linked List
    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int value)
        {
            val = value;
            next = null;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // 1) Best Time to Buy and Sell Stock
            // -------------------------------
            int[] prices = { 7, 1, 5, 3, 6, 4 };

            int profit = MaxProfit(prices);

            Console.WriteLine("Max Profit: " + profit);

            Console.WriteLine();

            // -------------------------------
            // 2) Reverse Linked List
            // -------------------------------
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(3);
            head.next.next.next = new ListNode(4);
            head.next.next.next.next = new ListNode(5);

            Console.WriteLine("Original List:");
            PrintList(head);

            head = ReverseList(head);

            Console.WriteLine("Reversed List:");
            PrintList(head);
        }

        // ----------------------------------------
        // 1) Max Profit (Single Pass)
        static int MaxProfit(int[] prices)
        {
            int minPrice = int.MaxValue;
            int maxProfit = 0;

            foreach (int price in prices)
            {
                if (price < minPrice)
                    minPrice = price;

                else if (price - minPrice > maxProfit)
                    maxProfit = price - minPrice;
            }

            return maxProfit;
        }

        // ----------------------------------------
        // 2) Reverse Linked List
        static ListNode ReverseList(ListNode head)
        {
            ListNode prev = null;
            ListNode current = head;

            while (current != null)
            {
                ListNode next = current.next;
                current.next = prev;
                prev = current;
                current = next;
            }

            return prev;
        }

        // Helper to print list
        static void PrintList(ListNode head)
        {
            while (head != null)
            {
                Console.Write(head.val + " -> ");
                head = head.next;
            }
            Console.WriteLine("NULL");
        }
    }
}