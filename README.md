# csharp-study

C# 学习记录仓库。每学完一个知识点／小项目就提交一次，用来积累进度、复盘问题。

## 环境

| 项目 | 版本 |
| --- | --- |
| .NET SDK | 10.0 (`net10.0`) |
| 解决方案格式 | `.slnx`（Visual Studio 2022 17.10+ / `dotnet` CLI 支持） |
| 语言特性 | 启用 `ImplicitUsings` 与 `Nullable`（见各 `.csproj`） |

验证环境：

```powershell
dotnet --version
```

## 目录结构

```
csharp-study/
├─ c#入门/                        # 基础练习
│  ├─ test_1.slnx                 # 解决方案文件（含下列项目）
│  ├─ test_1/                     # 项目 1：Hello World 起步
│  │  ├─ Program.cs               # 入口代码
│  │  └─ test_1.csproj            # 项目文件（net10.0）
│  ├─ study_20260920/             # 项目 2：2026-09-20 学习
│  │  ├─ Program.cs               # 常量 / 转义 / 类型转换
│  │  └─ study_20260920.csproj    # 项目文件（net10.0）
│  ├─ study_20260921/             # 项目 3：2026-09-21 学习
│  │  ├─ Program.cs               # 异常捕获 / 运算符
│  │  └─ study_20260921.csproj    # 项目文件（net10.0）
│  └─ study_20260923/             # 项目 4：2026-09-23 学习
│     ├─ Program.cs               # 条件语句 / 循环
│     └─ study_20260923.csproj    # 项目文件（net10.0）
├─ c#入门实践/                     # 动手实践
│  ├─ c#入门实践.slnx              # 解决方案文件（含下列项目）
│  ├─ c#入门实践/                   # 练习脚手架（Hello World）
│  │  ├─ Program.cs
│  │  └─ c#入门实践.csproj
│  ├─ 控制台相关知识/                # 项目 5：2026-09-24 学习
│  │  ├─ Program.cs               # 控制台 API / 随机数 / 移动小游戏
│  │  └─ 控制台相关知识.csproj
│  └─ 小游戏实践/                   # 项目 6：2026-10-04 综合实践
│     ├─ Program.cs               # 控制台 RPG「和风沐雪大冒险」
│     └─ 小游戏实践.csproj
├─ c#基础/                         # 语法基础
│  ├─ c#基础.slnx                  # 解决方案文件（含下列项目）
│  ├─ c#基础/                       # 练习脚手架（Hello World）
│  │  ├─ Program.cs
│  │  └─ c#基础.csproj
│  ├─ study_20261005/             # 项目 7：2026-10-05 学习
│  │  ├─ Program.cs               # 枚举 / 一维数组
│  │  └─ study_20261005.csproj
│  ├─ study_20261007/             # 项目 8：2026-10-07 学习
│  │  ├─ Program.cs               # 二维数组 / 交错数组
│  │  └─ study_20261007.csproj
│  ├─ study_20261010/             # 项目 9：2026-10-10 学习
│  │  ├─ Program.cs               # 值类型 / 引用类型
│  │  └─ study_20261010.csproj
│  ├─ study_20261012/             # 项目 10：2026-10-12 学习
│  │  ├─ Program.cs               # 函数（方法）
│  │  └─ study_20261012.csproj
│  ├─ study_20261014/             # 项目 11：2026-10-14 学习
│  │  ├─ Program.cs               # ref / out / params / 参数默认值
│  │  └─ study_20261014.csproj
│  ├─ study_20261018/             # 项目 12：2026-10-18 学习
│  │  ├─ Program.cs               # 函数重载 / 递归 / 结构体
│  │  └─ study_20261018.csproj
│  └─ study_20261022/             # 项目 13：2026-10-22 学习
│     ├─ Program.cs               # 冒泡排序 / 选择排序
│     └─ study_20261022.csproj
├─ c#基础实践小项目/                 # 综合实践（已完成）
│  ├─ c#基础实践小项目.slnx          # 解决方案文件
│  └─ c#基础实践小项目/
│     ├─ Program.cs               # 项目 14：2026-11-07～11-14 飞行棋
│     └─ c#基础实践小项目.csproj
├─ c#进阶/                         # 进阶篇（进行中）
│  ├─ c#进阶.slnx                  # 解决方案文件
│  ├─ c#进阶/                       # 练习脚手架
│  │  ├─ Program.cs               # List<T> 基础用法
│  │  └─ c#进阶.csproj
│  ├─ study_20261206/             # 项目 15：2026-12-06 学习
│  │  ├─ Program.cs               # ArrayList 集合常用 API
│  │  └─ study_20261206.csproj
│  ├─ study_20261207/             # 项目 16：2026-12-07 学习
│  │  ├─ Program.cs               # Stack 栈 / Queue 队列
│  │  └─ study_20261207.csproj
│  ├─ study_20261209/             # 项目 17：2026-12-09 学习
│  │  ├─ Program.cs               # Hashtable 哈希表（键值对）
│  │  └─ study_20261209.csproj
│  └─ study_20261210/             # 项目 18：2026-12-10 学习
│     ├─ Program.cs               # 泛型（类 / 接口 / 方法）
│     └─ study_20261210.csproj
├─ .gitignore                     # 忽略 bin/ obj/ .vs/ 等构建产物
└─ README.md
```

## 怎么运行

```powershell
cd "c#入门"
dotnet run --project test_1
```

输出：

```
Hello, World!
```

想跑当天最新的学习项目：

```powershell
cd "c#进阶"
dotnet run --project study_20261210
```

> 这个项目直接运行即可，**不需要任何输入**，会打印泛型类（单/多类型参数）、泛型方法与泛型类中的泛型方法的实例化结果。

> 编译时会有若干 `CS8618`（可空字段未初始化）与未使用变量警告，这是演示代码只声明字段不赋初值导致的，不影响运行。

想玩最新完成的飞行棋小项目：

```powershell
cd "c#基础实践小项目"
dotnet run --project c#基础实践小项目
```

> 🎲 **飞行棋玩法**：双方轮流按任意键掷骰子（1~6 点），先到达最后一格者获胜。
>
> - `W` / `S`：菜单上下选择；`J`：确认
> - 格子效果：`▢` 普通、`●` 炸弹（倒退 5 格）、`⇵` 暂停一回合、`¤` 时空隧道（随机倒退 / 暂停 / 与对手交换位置）
> - `★` 玩家、`▲` 电脑、`※` 两者重合
> - 必须在**真实终端**里运行（用到 `CursorVisible` / `SetWindowSize` 等控制台 API，管道输入会报「句柄无效」）

想玩那个 RPG 小游戏：

```powershell
cd "c#入门实践"
dotnet run --project 小游戏实践
```

> 🎮 **小游戏实践操作说明**（控制台 RPG「和风沐雪大冒险」）
>
> - `W` / `S`：菜单上下选择；`J`：确认
> - `W` `A` `S` `D`：地图上移动主角（★）
> - 走到 Boss（■）旁边按 `J` 进入战斗，战斗中按 `J` 攻击，`Boss` 会反击
> - 击败 Boss 后地图上出现公主（♀），走到她旁边按 `J` 完成营救
> - 必须在**真实终端**里运行（用到 `ReadKey` 和控制台绘图，管道输入会报错）
>
> `控制台相关知识` 同样会直接操作控制台（改窗口大小、颜色、光标），也必须在真实终端里运行。
>
> ⚠️ 注意：`控制台相关知识/Program.cs` 第 31 行有 `Environment.Exit(0)`，程序执行到那里就直接退出了，**后面的 `Random` 随机数部分和 WASD 移动小游戏都不会执行**。要做后面的练习，需要先把这一行注释掉。
>
> `study_20260923` 需要输入两次——先输「今天看视频的时间」（分钟），再输一个数字给 `switch` 判断星期（1-7，其他值走 `default`）。
>
> 目录名带 `#`，在终端里记得用引号包起来（`cd "c#入门实践"`），否则 `#` 后面的内容可能被当成注释。

## 学习记录

| 日期 | 项目 | 内容 |
| --- | --- | --- |
| 2026-09-20 | `study_20260920` | 常量 `const`、转义字符（`\n` `\t` `\"` `\\` `\b` `\a`）、`@` 取消转义、隐式转换规则、显式转换（括号强转 / `Parse` / `Convert` / `ToString`），做完成绩录入练习 |
| 2026-09-21 | `study_20260921` | 异常捕获 `try` / `catch` / `finally`、算术运算符与优先级、自增减 `++` `--`、字符串拼接（`+` / `string.Format`）、条件运算符、逻辑运算符（`!` `&&` `\|\|` 及短路规则）、位运算符、三目运算符，做完比较大小练习 |
| 2026-09-23 | `study_20260923` | 条件语句 `if` / `else`、`switch` / `case` / `default` / `break`，循环 `while`、`do-while`（特点：先执行一次再判断）、`for`，做完「看视频时长」练习 |
| 2026-09-24 | `控制台相关知识` | 控制台 API：`Console.Clear`、`SetWindowSize` / `SetBufferSize`（先窗口后缓冲区）、`SetCursorPosition`、`ForegroundColor` / `BackgroundColor`、`CursorVisible`、`Environment.Exit`；`Random` 随机数（`Next()` / `Next(max)` / `Next(min, max)`）；用 `Console.ReadKey(true)` + `while` + `switch` 做了 WASD 移动小游戏 |
| 2026-10-04 | `小游戏实践` | 综合实践：用多场景状态机（`nowSceneID` + `while` + `switch`）搭出控制台 RPG「和风沐雪大冒险」——开始菜单、地图绘制与碰撞、Boss 回合制战斗（`Random` 算伤害、血量判定）、营救公主、结算界面。综合运用了前面学的分支、循环、`Random`、控制台 API 与方法封装 |
| 2026-10-05 | `study_20261005` | **枚举** `enum`：声明位置（namespace 内，不能写在方法里）、`if` / `else` 比较、`switch` 匹配、`(int)` 转序号、`ToString()`、`Enum.Parse` 字符串转枚举；**数组**：五种声明方式（`int[] arr1` / `new int[5]` / `new int[5]{...}` / `new int[]{...}` / `{...}`）、通过重建数组实现「增加/删除元素」、遍历查找元素 |
| 2026-10-07 | `study_20261007` | **二维数组** `int[,]`：`new int[3,4]` 与 `new int[3,3]{{...}}` 初始化、`GetLength(0)` 取行 / `GetLength(1)` 取列、双层 `for` 遍历；**交错数组** `int[][]`：数组的数组、每行长度可不同、`arr[i].Length` 遍历 |
| 2026-10-10 | `study_20261010` | **值类型与引用类型**：引用类型（类、数组、`string`）vs 值类型（`int` / `float` / `bool` / `char` / `enum` / `struct`）；赋值的区别——值类型拷贝值（它变我不变），引用类型拷贝地址（它变我也变）；栈与堆；`string` 作为不可变的特殊引用类型 |
| 2026-10-12 | `study_20261012` | **函数（方法）**：写在哪（`class` / `struct` 中）、基本语法（修饰符 + 返回值类型 + 函数名 + 参数列表）、`void` 无返回值（`Sayhello()`）、有返回值（`cmp(a,b)` 求最大值）、用数组一次返回多个值（`circul(r)` 返回面积与周长） |
| 2026-10-14 | `study_20261014` | **参数传递进阶**：值类型按值传递 vs 引用类型按值传递；`ref`（必须初始化，可在函数内改外部变量）；`out`（不必初始化，但函数内必须赋值）；`params` 变长参数（只能是数组类型、只能有一个、必须在最后）；参数默认值（多个参数时须从右往左依次赋值） |
| 2026-10-18 | `study_20261018` | **函数重载**：同名函数靠参数个数 / 类型 / 顺序区分（含 `ref` 版本）；**递归**：`Cul(n)` 求阶乘；**结构体** `struct`：写在 namespace 中、字段不能在声明时初始化、可含其他结构体但不能包含自身、方法无需 `static`，实例化后赋值并调用成员方法 |
| 2026-10-22 | `study_20261022` | **排序算法**：冒泡排序（相邻两两比较交换，每轮把一个最大值冒到末尾）、选择排序（每轮找出剩余区间最大值，与末尾交换）。两者均为 O(n²)，并用 `Random` 生成数据验证排序结果 |
| 2026-11-07 | `c#基础实践小项目` | **飞行棋小项目（进行中）**：把前面学的知识组装成完整程序——`ConsoleInit` 统一初始化控制台、`enum SceneType` + `while` + `switch` 构成的场景状态机、用 `ref` 参数在场景间切换状态、`Console.ReadKey(true).Key` 配合 `switch (ConsoleKey.W/S/J)` 做菜单选择。`GameScene` 与结束场景待补完 |
| 2026-11-14 | `c#基础实践小项目` | **飞行棋小项目（完成）**：`Map` / `Grid` / `Player` / `Vector2` 四个结构体承载游戏数据；蛇形棋盘布局算法（80 格、坐标无重复）；骰子与炸弹 / 暂停 / 时空隧道（含互换位置）等格子效果；玩家与电脑回合制对局、重合显示、胜负判定。**至此 C# 基础阶段学完** |
| 2026-12-06 | `study_20261206` | **集合入门（进阶篇开篇）**：`ArrayList`（本质是长度可变的 `object[]`，可混装任意类型）——`Add` / `Insert` / `AddRange` / `Remove`（按值）/ `RemoveAt`（按索引）/ `Clear`、索引器读写、`Contains` / `IndexOf` / `LastIndexOf`、`Count` 与 `Capacity` 的区别、`for` 与 `foreach` 两种遍历；对比 `List<T>` 泛型集合的基本用法 |
| 2026-12-07 | `study_20261207` | **栈与队列**：`Stack` 后进先出（LIFO）——`Push` / `Pop`（取出并移除栈顶）/ `Peek`（只看不移除）/ `Contains` / `Clear` / `Count` / `foreach`；`Queue` 先进先出（FIFO）——`Enqueue` / `Dequeue`（取出并移除队头）/ `Peek` / `Contains` / `Clear` / `Count` / `foreach`。两者都是非泛型集合（存 `object`，有装箱开销），且都不支持直接修改中间元素 |
| 2026-12-09 | `study_20261209` | **哈希表 `Hashtable`**：键值对结构，靠 key 访问 value——`Add`（键不能重复、值可重复）/ `Remove`（只能按键删）/ `Clear`、索引器 `ht[key]` 读写（key 存在即改值，不存在则新增）、`Contains` / `ContainsKey` / `ContainsValue`、`Count`；4 种遍历方式：`Keys`、`Values`、`DictionaryEntry`、`IDictionaryEnumerator`（`MoveNext` / `Key` / `Value`）。遍历顺序不确定（哈希桶序） |
| 2026-12-10 | `study_20261210` | **泛型 `Generics`**：泛型类 `TestClass<T>` / 多类型参数 `TestClass2<T,U>`、泛型接口 `ITestInterface<T>` 及实现、泛型方法（`TestMethod<T>(T)` / 无参 / 作为返回值）、泛型类中的泛型方法 `TestClass4<T>.TestMethod<U>`、`default(T)` 取类型默认值；并用自定义 `ArrayList<T>` 说明泛型如何避免装箱拆箱、提升性能与类型安全。**练习**：用 `typeof(T) == typeof(int)` 判断类型并输出各类型字节数（`sizeof`） |

> 注：`Program.cs` 里已经学过的小节用 `#region` 分段、以注释保留，方便日后回看当时的理解。

> 📌 **阶段进度**
>
> - **C# 基础 ✅ 已完成**（2026.09 – 2026.11，14 个项目）：变量 → 运算符 → 分支循环 → 函数 → 数组 → 枚举 / 结构体 → 排序 → 综合小项目
> - **C# 进阶 🔄 进行中**（2026.12 起）：集合（`ArrayList` / `List<T>`）→ 后续面向对象（类与对象、封装、继承、多态、接口）、泛型、委托与事件等

## 怎么新增一个练习项目

每个知识点建一个独立项目，互不干扰：

```powershell
# 1. 新建控制台项目（例如练变量与类型）
dotnet new console -o practice_02_types

# 2. 把练习代码写进 practice_02_types/Program.cs

# 3. 单独运行
dotnet run --project practice_02_types
```

想把新项目加进解决方案，编辑 `c#入门/test_1.slnx` 即可：

```xml
<Solution>
  <Project Path="test_1/test_1.csproj" />
  <Project Path="../practice_02_types/practice_02_types.csproj" />
</Solution>
```

## 学习完怎么上传（日常流程）

每次学完，在 `c#_study` 目录下执行这三步：

```powershell
git add .
git commit -m "学习：变量与数据类型练习"
git push
```

## 提交信息建议

用「类型: 内容」的格式，方便以后翻记录：

| 前缀 | 用途 | 例子 |
| --- | --- | --- |
| `学习:` | 新增练习或笔记 | `学习: 完成面向对象继承练习` |
| `修复:` | 修正代码或笔记错误 | `修复: 循环边界写错导致数组越界` |
| `笔记:` | 纯文字笔记整理 | `笔记: 补充装箱拆箱的理解` |
| `重构:` | 优化已有代码 | `重构: 把重复逻辑抽成方法` |

## 备注

`bin/`、`obj/`、`.vs/` 这些是编译和 IDE 缓存，已被 `.gitignore` 忽略，不会上传到仓库；换台电脑 `git clone` 后 `dotnet build` 就能重新生成。
