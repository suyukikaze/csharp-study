using System;
using System.Collections;

namespace study_20261209
{
    class Program
    {
        static void Main(String[] args)
        {
            #region hashTable
            //Hashtable的本质是一个键值对（key-value）数据结构。
            //它的特点是通过键（key）来访问对应的值（value），而不是通过索引来访问。

            //声明
            Hashtable hashtable = new Hashtable();

            //增
            hashtable.Add(1, "123");
            hashtable.Add("123", 1);
            hashtable.Add(true, false);
            hashtable.Add(false, true);
            //注意：不能出现相同的键,但是可以出现相同的值。

            //删
            //只能通过键来删除对应的键值对，不能通过值来删除。
            hashtable.Remove(1);
            hashtable.Remove("123");
            //清空
            hashtable.Clear();

            hashtable.Add(1, "123");
            hashtable.Add("123", 1);
            hashtable.Add(true, false);
            hashtable.Add(false, true);

            //查
            Console.WriteLine(hashtable[1]);
            Console.WriteLine(hashtable["123"]);
            //查看是否存在某个键
            //根据键检测
            if(hashtable.Contains(1))
            {
                Console.WriteLine("键1存在");
            }
            if (hashtable.ContainsKey(1))
            {
                Console.WriteLine("键1存在");
            }
            //根据值检测
            if (hashtable.ContainsValue("123"))
            {
                Console.WriteLine("值123存在");
            }

            //改
            //修改值：直接用索引器 ht[已存在的键] = 新值 即可
            //注意：ht[不存在的键] = 值 会自动新增一对，不会报错（这点和 Dictionary 不同）
            //修改键：键本身不能改，想换键只能先 Remove 旧键，再 Add 新键
            hashtable[1] = 100.5f;
            Console.WriteLine(hashtable[1]);

            //遍历
            //得到所有的键值对的对数
            Console.WriteLine(hashtable.Count);
            Console.WriteLine("--------------------------------------------------------------");
            //1.遍历所有键
            foreach (object key in hashtable.Keys)
            {
                Console.WriteLine("键：" + key+"值："+hashtable[key]);
            }
            //2.遍历所有值
            foreach (object value in hashtable.Values)
            {
                Console.WriteLine("值："+value);
            }
            //3.遍历所有键值对
            foreach (DictionaryEntry item in hashtable)
            {
                Console.WriteLine("键：" + item.Key + "，值：" + item.Value);
            }
            //4.迭代器遍历法
            IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
            bool hasNext = enumerator.MoveNext();
            while (hasNext)
            {
                Console.WriteLine("键：" + enumerator.Key + "，值：" + enumerator.Value);
                hasNext = enumerator.MoveNext();
            }
            #endregion
        }
    }
}