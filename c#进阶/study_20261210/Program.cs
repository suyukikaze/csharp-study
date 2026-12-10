using System;
using System.Collections;
using System.Linq.Expressions;

namespace study_20261210
{


    #region 泛型
    //泛型（Generics）是C#语言中的一种特性，
    //它允许在定义类、接口、方法等时使用类型参数，从而实现类型的参数化。
    //泛型提供了更强的类型安全性和代码重用性，避免了在运行时出现类型转换错误。

    //分类
    //泛型类
    class TestClass<T>
    {
        public T Vaule;
    }
    //泛型占位字母可以有多个
    class TestClass2<T, U>
    {
        public T Vaule1;
        public U Vaule2;
    }
    //泛型接口
    interface ITestInterface<T>
    {
        T value
        {
            get;
            set;
        }
    }
    //继承接口
    class Test : ITestInterface<int>
    {
        public int value { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
    //泛型函数
    //1.普通类中的泛型函数
    class TestClass3
    {
        public void TestMethod<T>(T value)
        {
            Console.WriteLine($"Value: {value}");
        }
        public void TestMethod<T>()
        {
            //用泛型类型在里面进行一些逻辑处理
            T t = default(T);
        }
        //作为返回值
        public T TestMethod<T>(String str)
        {
            return default(T);
        }
    }
    //2.泛型类中的泛型函数
    class TestClass4<T>
    {
        public T Vaule;
        public void TestMethod<U>(U value)
        {

            Console.WriteLine($"Value: {value}");
        }
    }

    //使用泛型可以一定程度上避免装箱拆箱的性能损耗，提升程序的性能。
    //例：优化ArrayList
    class ArrayList<T>
    {
        private T[] values;
        public void Add(T value)
        {
            //添加逻辑
        }
        public void Remove(T value)
        {
            //删除逻辑
        }
        //******
    }
    #endregion

    class Program
    {

        //练习题
        static String judge<T>()
        {
            if (typeof(T) == typeof(int))
            {
                return String.Format("整形，{0}字节", sizeof(int));
            }

            else if (typeof(T) == typeof(String))
            {
                return String.Format("字符串，{0}字节", "?");
            }

            else if (typeof(T) == typeof(float))
            {
                return String.Format("单精度浮点数，{0}字节", sizeof(float));
            }

            else if (typeof(T) == typeof(double))
            {
                return String.Format("双精度浮点数，{0}字节", sizeof(double));
            }

            return "其他类型";
        }
        static void Main(String[] args)
        {
            TestClass<int> t = new TestClass<int>();
            t.Vaule = 10;
            Console.WriteLine(t.Vaule);

            TestClass<String> t2 = new TestClass<String>();
            t2.Vaule = "Hello, World!";
            Console.WriteLine(t2.Vaule);

            TestClass2<int, String> t3 = new TestClass2<int, String>();
            t3.Vaule1 = 20;
            t3.Vaule2 = "Generics";
            Console.WriteLine($"Vaule1: {t3.Vaule1}, Vaule2: {t3.Vaule2}");

            TestClass3 testClass3 = new TestClass3();
            testClass3.TestMethod<int>(30);

            TestClass4<int> tt2 = new TestClass4<int>();
            tt2.TestMethod<String>("Hello, Generics!");
            tt2.TestMethod<float>(1.2f);

            Console.WriteLine("练习题--------------------------------------------------------");
            Console.WriteLine(judge<int>());
            Console.WriteLine(judge<String>());
            Console.WriteLine(judge<float>());
            Console.WriteLine(judge<double>());
            Console.WriteLine(judge<object>());
        }
    }
}