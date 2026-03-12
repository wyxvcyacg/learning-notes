# Harmony 补丁入门

> 🔧 七日杀 MOD 开发核心技能  
> 📦 Harmony 库：用于运行时修改 .NET 方法

---

## 🤔 什么是 Harmony？

Harmony 是一个 .NET 库，允许你在运行时**修改任何方法的行为**，而无需修改原始代码。

### 工作原理

```
原始方法          Harmony 补丁         最终执行
   │                   │                  │
   ├───────┬───────────┼─────────┬────────┤
   │       │           │         │        │
   ▼       ▼           ▼         ▼        ▼
 原方法 → Prefix → 原方法 → Postfix → 返回值
         (前置)    (原始)   (后置)
```

---

## 📦 安装 Harmony

### 方式 1：使用 TFP_Harmony (推荐)

你已安装的 `0-TFP_Harmony` 是七日杀社区常用的 Harmony 封装。

### 方式 2：手动引用

在你的 `.csproj` 中添加：

```xml
<ItemGroup>
  <Reference Include="0Harmony">
    <HintPath>Mods\0-TFP_Harmony\0Harmony.dll</HintPath>
  </Reference>
</ItemGroup>
```

---

## 🎯 第一个补丁

### 示例：修改玩家生命值

```csharp
using HarmonyLib;
using System;

namespace MyFirstMod
{
    [HarmonyPatch]
    public class PlayerHealthPatch
    {
        // 前置补丁 - 在原始方法之前执行
        [HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")]
        [HarmonyPrefix]
        public static bool Prefix(ref float value)
        {
            // 修改生命值为原来的 2 倍
            value *= 2f;
            
            // 返回 true 继续执行原始方法
            // 返回 false 跳过原始方法
            return true;
        }
        
        // 后置补丁 - 在原始方法之后执行
        [HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")]
        [HarmonyPostfix]
        public static void Postfix(float value)
        {
            // 记录日志
            Console.WriteLine($"玩家生命值设置为：{value}");
        }
    }
}
```

---

## 🔑 补丁类型

### 1️⃣ Prefix (前置补丁)

在原始方法**之前**执行，可以：
- 修改参数
- 跳过原始方法（返回 false）
- 执行额外逻辑

```csharp
[HarmonyPrefix]
public static bool Prefix(ref int damage)
{
    // 将所有伤害减半
    damage /= 2;
    
    // 如果伤害为 0，跳过原始方法
    if (damage == 0) return false;
    
    return true; // 继续执行
}
```

### 2️⃣ Postfix (后置补丁)

在原始方法**之后**执行，可以：
- 修改返回值
- 读取修改后的字段
- 执行清理逻辑

```csharp
[HarmonyPostfix]
public static void Postfix(ref int __result)
{
    // 修改返回值
    __result *= 2;
}
```

### 3️⃣ Transpiler (转译器)

修改方法的 IL 代码（高级用法）：

```csharp
[HarmonyTranspiler]
public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
{
    // 修改 IL 指令
    // 需要 IL 知识
}
```

---

## 📝 补丁语法速查

### 补丁类属性

```csharp
[HarmonyPatch]              // 标记为 Harmony 补丁类
[HarmonyPatch(typeof(类名))] // 指定目标类
[HarmonyPatch("方法名")]     // 指定目标方法
```

### 完整示例

```csharp
using HarmonyLib;
using System;

namespace MyMod
{
    // 方式 1：使用属性指定目标
    [HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")]
    public class HealthPatch
    {
        [HarmonyPrefix]
        public static void Prefix(EntityPlayerLocal __instance, ref float value)
        {
            // __instance 是方法所属的实例
            // ref 参数可以修改原值
            Console.WriteLine($"{__instance.EntityName} 要设置生命值：{value}");
        }
    }
    
    // 方式 2：使用 TargetMethod 指定
    public class DamagePatch
    {
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(EntityAlive), "DamageEntity");
        }
        
        [HarmonyPostfix]
        public static void Postfix(EntityAlive __instance, ref float __result)
        {
            // __result 是返回值
            Console.WriteLine($"{__instance.EntityName} 受到了伤害，剩余：{__result}");
        }
    }
}
```

---

## 🔍 查找目标方法

### 使用 dnSpy 反编译

1. 打开 `7DaysToDie_Data\Managed\Assembly-CSharp.dll`
2. 查找类名和方法名
3. 查看方法签名（参数类型）

### 常用类参考

| 类名 | 用途 |
|------|------|
| `EntityPlayerLocal` | 本地玩家实体 |
| `EntityAlive` | 所有生物基类 |
| `GameManager` | 游戏管理器 |
| `World` | 世界管理 |
| `ItemStack` | 物品堆栈 |

### 示例：查找方法

```csharp
// 方法 1：直接指定
HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")

// 方法 2：使用 AccessTools
AccessTools.Method(typeof(EntityPlayerLocal), "SetHealth")

// 方法 3：指定参数类型（重载方法）
AccessTools.Method(typeof(EntityPlayerLocal), "SetHealth", 
    new Type[] { typeof(float) })
```

---

## 🧪 调试技巧

### 1️⃣ 添加日志

```csharp
[HarmonyPrefix]
public static void Prefix()
{
    Log.Out("[MyMod] Prefix executed!");
}
```

### 2️⃣ 使用调试参数

```csharp
// 在游戏启动参数中添加
-debuginput=verbose
```

### 3️⃣ 捕获异常

```csharp
[HarmonyPrefix]
public static void Prefix()
{
    try
    {
        // 你的代码
    }
    catch (Exception e)
    {
        Log.Error($"[MyMod] Error: {e}");
    }
}
```

---

## ⚠️ 常见错误

### 1️⃣ 方法签名不匹配

```csharp
// ❌ 错误：参数类型不对
[HarmonyPatch(typeof(EntityPlayer), "SetHealth")]
public static void Prefix(int value) { } // 应该是 float

// ✅ 正确
[HarmonyPatch(typeof(EntityPlayer), "SetHealth")]
public static void Prefix(ref float value) { }
```

### 2️⃣ 类名错误

```csharp
// ❌ 错误：类名拼写错误
HarmonyPatch(typeof(EntityPlayr), "SetHealth")

// ✅ 正确
HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")
```

### 3️⃣ 忘记返回类型

```csharp
// Prefix 如果要跳过原方法，需要返回 bool
[HarmonyPrefix]
public static bool Prefix()
{
    return false; // 跳过原方法
}
```

---

## 📚 练习任务

### 任务 1：无敌模式

创建一个补丁，让所有伤害变为 0：

```csharp
[HarmonyPatch(typeof(EntityAlive), "DamageEntity")]
public class GodModePatch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        // 返回 false 跳过伤害计算
        return false;
    }
}
```

### 任务 2：超级跳跃

修改玩家跳跃高度：

```csharp
[HarmonyPatch(typeof(EntityPlayerLocal), "Jump")]
public class SuperJumpPatch
{
    [HarmonyPrefix]
    public static void Prefix(EntityPlayerLocal __instance)
    {
        // 修改跳跃速度
        __instance.b2JumpForce = 15f; // 默认约 7f
    }
}
```

### 任务 3：无限耐力

```csharp
[HarmonyPatch(typeof(EntityPlayerLocal), "UseStamina")]
public class InfiniteStaminaPatch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        // 跳过耐力消耗
        return false;
    }
}
```

---

## 🔗 参考资源

- **Harmony 官方文档**: https://harmony.pardeike.net/articles/intro.html
- **七日杀 Harmony 示例**: 查看已安装的 MOD 源码
- **dnSpy 下载**: https://github.com/dnSpy/dnSpy

---

## 📝 下一步

- [03-XML 配置修改.md](./03-XML 配置修改.md) - 学习修改游戏 XML
- [04-第一个 DLL MOD.md](./04-第一个 DLL MOD.md) - 创建完整 MOD 项目
