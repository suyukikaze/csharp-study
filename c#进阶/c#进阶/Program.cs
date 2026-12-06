using System;
using System.Collections.Generic;   
namespace CSharpAdvanced
{
    class Program
    {
        static void Main(string[] args)
        {
            // 创建一个 List<int> 对象
            List<int> numbers = new List<int>();
            // 添加元素到 List 中
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            // 遍历 List 并打印元素
            Console.WriteLine("List 中的元素:");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
            // 移除一个元素
            numbers.Remove(2);
            // 打印移除后的 List
            Console.WriteLine("移除元素后的 List:");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}