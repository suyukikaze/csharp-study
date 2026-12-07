using  System;
using  System.Collections;

namespace study_20261207
{
    class Program
    {
        static void Main(string[] args)
        {
            #region stack
            //stack的本质是一个后进先出（LIFO）的数据结构。
            //它的特点是只能在一端进行插入和删除操作，这一端被称为栈顶（top），另一端被称为栈底（bottom）。
            //在栈中，最后插入的元素最先被删除，而最先插入的元素最后被删除。

            //stack的声明和初始化
            Stack stack = new Stack();

            //增
            stack.Push(1);
            stack.Push("213");
            stack.Push(true);

            //取
            object obj = stack.Pop();
            Console.WriteLine(obj);

            //查
            //stack.Peek()方法可以查看栈顶的元素，但不会将其从栈中移除。
            obj = stack.Peek();
            Console.WriteLine(obj);
            //查看元素是否存在于栈中
            if(stack.Contains("213"))
            {
                Console.WriteLine("元素存在于栈中");
            }

            //改
            //stack没有提供直接修改栈中元素的方法，如果需要修改栈中的元素，通常需要先将其弹出（Pop）出来，进行修改后再重新压入（Push）栈中。
            //清空
            stack.Clear();

            stack.Push(1);
            stack.Push("213");
            stack.Push(true);
            //遍历
            //长度
            Console.WriteLine(stack.Count);
            foreach (object item in stack)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Queue
            //Queue的本质是一个先进先出（FIFO）的数据结构。
            //它的特点是只能在一端进行插入操作，这一端被称为队尾（rear），而在另一端进行删除操作，这一端被称为队头（front）。
            //在队列中，最先插入的元素最先被删除，而最后插入的元素最后被删除。

            //Queue的声明
            Queue queue = new Queue();

            //增
            queue.Enqueue(1);
            queue.Enqueue("123");
            queue.Enqueue(true);
            //取
            object obj1 = queue.Dequeue();
            Console.WriteLine(obj1);

            //查
            //1.查看队头元素 但不会移除
            obj1 = queue.Peek();
            Console.WriteLine(obj1);
            //2.查看元素是否存在于队列中
            if (queue.Contains("123"))
            {
                Console.WriteLine("元素存在于队列中");
            }
            //改
            //Queue没有提供直接修改队列中元素的方法，如果需要修改队列中的元素，通常需要先将其出队（Dequeue）出来，进行修改后再重新入队（Enqueue）队列中。
            //清空
            queue.Clear();

            queue.Enqueue(1);
            queue.Enqueue("123");
            queue.Enqueue(true);

            //遍历
            //长度    
            Console.WriteLine(queue.Count);
            foreach (object item in queue)
            {
                Console.WriteLine(item);
            }
            #endregion 
        }

    }
}