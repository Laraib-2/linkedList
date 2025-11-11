using System;
class Node
{
    public int data;
    public Node next;

    public Node(int value)
    {
        data = value;
        next = null;
    }
}

class LinkedList
{
    private Node head;

    // Insert node at end
    public void InsertAtEnd(int value)
    {
        Node newNode = new Node(value);

        if (head == null)
        {
            head = newNode;
            return;
        }

        Node temp = head;
        while (temp.next != null)
            temp = temp.next;

        temp.next = newNode;
    }

    // Insert node at beginning
    public void InsertAtBeginning(int value)
    {
        Node newNode = new Node(value);
        newNode.next = head;
        head = newNode;
    }

    // Insert after a specific value
    public void InsertAfterValue(int key, int value)
    {
        Node temp = head;
        while (temp != null && temp.data != key)
            temp = temp.next;

        if (temp == null)
        {
            Console.WriteLine($"Value {key} not found in list.");
            return;
        }

        Node newNode = new Node(value);
        newNode.next = temp.next;
        temp.next = newNode;
    }

    // Delete a node by value
    public void DeleteNode(int value)
    {
        if (head == null)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        // If head node itself needs to be deleted
        if (head.data == value)
        {
            head = head.next;
            return;
        }

        Node temp = head;
        Node prev = null;

        while (temp != null && temp.data != value)
        {
            prev = temp;
            temp = temp.next;
        }

        if (temp == null)
        {
            Console.WriteLine($"Value {value} not found in list.");
            return;
        }

        prev.next = temp.next; // Unlink the node
    }

    // Traverse / Display the list
    public void Traverse()
    {
        if (head == null)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        Console.WriteLine("Linked List elements:");
        Node temp = head;
        while (temp != null)
        {
            Console.Write(temp.data + " -> ");
            temp = temp.next;
        }
        Console.WriteLine("NULL");
    }
}

class Program
{
    static void Main()
    {
        LinkedList list = new LinkedList();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== LINKED LIST MENU =====");
            Console.WriteLine("1. Insert at Beginning");
            Console.WriteLine("2. Insert at End");
            Console.WriteLine("3. Insert After a Value");
            Console.WriteLine("4. Delete a Node");
            Console.WriteLine("5. Traverse / Display");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter value to insert at beginning: ");
                    int valBeg = int.Parse(Console.ReadLine());
                    list.InsertAtBeginning(valBeg);
                    break;

                case "2":
                    Console.Write("Enter value to insert at end: ");
                    int valEnd = int.Parse(Console.ReadLine());
                    list.InsertAtEnd(valEnd);
                    break;

                case "3":
                    Console.Write("Enter existing value after which to insert: ");
                    int key = int.Parse(Console.ReadLine());
                    Console.Write("Enter new value to insert: ");
                    int newVal = int.Parse(Console.ReadLine());
                    list.InsertAfterValue(key, newVal);
                    break;

                case "4":
                    Console.Write("Enter value to delete: ");
                    int delVal = int.Parse(Console.ReadLine());
                    list.DeleteNode(delVal);
                    break;

                case "5":
                    list.Traverse();
                    break;

                case "6":
                    exit = true;
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}
