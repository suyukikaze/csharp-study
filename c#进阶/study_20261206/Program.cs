using System;
using System.Collections;
namespace study_20261206
{
    class Program
    {
        static void Main(string[] args)
        {
            #region arraylist
            //本质：是一个object类型的数组，长度可变
            // 是c#为我们封装好的类

            //声明一个ArrayList集合
            ArrayList array = new ArrayList(); // 需要引用命名空间 using System.Collections;
            //添加元素
            array.Add(1);
            array.Add("123");
            array.Add(new object());
            array.Add("123");

            array.Insert(1, "1234567");//在索引为1的位置插入一个元素
            Console.WriteLine(array[1]);

            ArrayList array2 = new ArrayList();
            array2.Add(123);
            array.AddRange(array2); //添加集合元素
            //删除元素
            array.Remove(1); // 删除值为1的元素
            array.RemoveAt(2); // 删除索引为2的元素
            //array.Clear(); // 清空集合
            //查找元素
            Console.WriteLine(array[0]);// 通过索引查找元素
            if(array.Contains("123"))// 查找集合中是否包含某个元素
            {
                Console.WriteLine("找到了元素123");
            }

            //正向查找元素，找到返回位置索引，找不到返回-1
            int index = array.IndexOf("123");
            Console.WriteLine(index);
            //反向查找元素，找到返回位置索引，找不到返回-1
            int index2 = array.LastIndexOf("123");
            Console.WriteLine(index2);//依旧返回从头开始的索引，从后往前找但是返回的索引还是从头开始算的

            //改变元素
            array[0] = 100;
            Console.WriteLine(array[0]);

            //遍历集合
            //长度
            Console.WriteLine(array.Count);
            //容量
            Console.WriteLine(array.Capacity);
            //遍历
            Console.WriteLine("***************************************************");
            for (int i = 0; i < array.Count; i++)
            {
                Console.WriteLine(array[i]);
            }
            //foreach遍历
            Console.WriteLine("***************************************************");
            foreach (object item in array)
            {
                Console.WriteLine(item);
            }
            #endregion

        }
    }
}