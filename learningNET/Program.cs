using System;

// 命名空间：用于组织代码，避免命名冲突
namespace LearningCSharp
{
    // 类定义：C#是面向对象的语言，所有代码都在类中
    class Program
    {
        // 主方法：程序的入口点，当程序运行时，首先执行这里的代码
        static void Main(string[] args)
        {
            // 输出语句：向控制台打印消息
            Console.WriteLine("欢迎来到C#学习项目！");
            Console.WriteLine("====================");
            
            // 调用其他方法，展示代码组织
            BasicTypesDemo();
            Console.WriteLine();
            
            ControlFlowDemo();
            Console.WriteLine();
            
            ArrayAndCollectionDemo();
            Console.WriteLine();
            
            ObjectOrientedDemo();
            
            // 等待用户输入，防止程序立即退出
            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
        
        // 演示C#基本数据类型
        static void BasicTypesDemo()
        {
            Console.WriteLine("1. 基本数据类型演示：");
            
            // 整数类型
            int age = 25; // 32位整数
            long population = 7800000000L; // 64位整数
            
            // 浮点数类型
            double height = 1.75; // 双精度浮点数
            float weight = 65.5f; // 单精度浮点数
            
            // 布尔类型
            bool isStudent = true;
            
            // 字符类型
            char grade = 'A';
            
            // 字符串类型
            string name = "张三";
            
            // 输出变量值
            Console.WriteLine($"姓名：{name}");
            Console.WriteLine($"年龄：{age}");
            Console.WriteLine($"身高：{height}米");
            Console.WriteLine($"体重：{weight}公斤");
            Console.WriteLine($"是否学生：{isStudent}");
            Console.WriteLine($"成绩：{grade}");
            Console.WriteLine($"世界人口：{population}");
        }
        
        // 演示控制流语句
        static void ControlFlowDemo()
        {
            Console.WriteLine("2. 控制流语句演示：");
            
            // if-else条件语句
            int score = 85;
            Console.WriteLine($"分数：{score}");
            
            if (score >= 90)
            {
                Console.WriteLine("等级：A");
            }
            else if (score >= 80)
            {
                Console.WriteLine("等级：B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("等级：C");
            }
            else
            {
                Console.WriteLine("等级：D");
            }
            
            // for循环
            Console.WriteLine("\nfor循环演示：");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"循环第{i}次");
            }
            
            // while循环
            Console.WriteLine("\nwhile循环演示：");
            int count = 0;
            while (count < 3)
            {
                Console.WriteLine($"while循环第{count + 1}次");
                count++;
            }
            
            // switch语句
            Console.WriteLine("\nswitch语句演示：");
            char day = '3';
            switch (day)
            {
                case '1':
                    Console.WriteLine("星期一");
                    break;
                case '2':
                    Console.WriteLine("星期二");
                    break;
                case '3':
                    Console.WriteLine("星期三");
                    break;
                default:
                    Console.WriteLine("其他星期");
                    break;
            }
        }
        
        // 演示数组和集合
        static void ArrayAndCollectionDemo()
        {
            Console.WriteLine("3. 数组和集合演示：");
            
            // 数组：固定大小的相同类型元素集合
            string[] fruits = { "苹果", "香蕉", "橙子", "葡萄" };
            Console.WriteLine("水果数组：");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"- {fruit}");
            }
            
            // 列表：可变大小的集合
            System.Collections.Generic.List<string> colors = new System.Collections.Generic.List<string>();
            colors.Add("红色");
            colors.Add("绿色");
            colors.Add("蓝色");
            
            Console.WriteLine("\n颜色列表：");
            foreach (string color in colors)
            {
                Console.WriteLine($"- {color}");
            }
            
            // 字典：键值对集合
            System.Collections.Generic.Dictionary<string, string> capitals = new System.Collections.Generic.Dictionary<string, string>();
            capitals.Add("中国", "北京");
            capitals.Add("美国", "华盛顿");
            capitals.Add("日本", "东京");
            
            Console.WriteLine("\n国家首都字典：");
            foreach (var item in capitals)
            {
                Console.WriteLine($"- {item.Key}：{item.Value}");
            }
        }
        
        // 演示面向对象编程
        static void ObjectOrientedDemo()
        {
            Console.WriteLine("4. 面向对象编程演示：");
            
            // 创建对象
            Person person1 = new Person("李四", 30);
            Person person2 = new Person("王五", 28);
            
            // 调用对象方法
            person1.Introduce();
            person2.Introduce();
            
            // 演示继承
            Student student = new Student("赵六", 20, "计算机科学");
            student.Introduce(); // 调用继承的方法
            student.Study(); // 调用子类特有的方法
        }
    }
    
    // 定义一个简单的类
    class Person
    {
        // 属性：封装字段，提供访问控制
        public string Name { get; set; }
        public int Age { get; set; }
        
        // 构造函数：用于初始化对象
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        
        // 方法：类的行为
        public void Introduce()
        {
            Console.WriteLine($"大家好，我叫{Name}，今年{Age}岁。");
        }
    }
    
    // 演示继承：Student类继承自Person类
    class Student : Person
    {
        // 子类特有属性
        public string Major { get; set; }
        
        // 子类构造函数
        public Student(string name, int age, string major) : base(name, age)
        {
            Major = major;
        }
        
        // 子类特有方法
        public void Study()
        {
            Console.WriteLine($"我是{Name}，正在学习{Major}专业。");
        }
    }
}