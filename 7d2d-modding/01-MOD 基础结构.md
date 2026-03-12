# 七日杀 (7 Days To Die) MOD 制作入门

> 📅 创建于 2026-03-12  
> 🎮 游戏版本：V2.5 (Alpha 2.5)  
> 📍 游戏路径：`D:\Steam\steamapps\common\7 Days To Die`

---

## 📁 MOD 目录结构

游戏 MOD 放在以下目录：
```
D:\Steam\steamapps\common\7 Days To Die\Mods\
```

### MOD 命名规则

- 每个 MOD 一个独立文件夹
- 文件夹名称可以带版本号（如 `v1.0`）
- 前缀数字可以控制加载顺序（如 `0-` 开头的先加载）
- 支持中文命名

---

## 📄 ModInfo.xml - MOD 的身份证

**每个 MOD 必须有 `ModInfo.xml` 文件**，位于 MOD 文件夹根目录。

### 基本格式

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<xml>
    <Name value="你的 MOD 名称" />
    <DisplayName value="显示名称" />
    <Description value="MOD 描述" />
    <Author value="作者名" />
    <Version value="1.0.0" />
    <Website value="https://github.com/yourname/yourmod" />
    <SkipWithAntiCheat value="true" />
</xml>
```

### 字段说明

| 字段 | 必填 | 说明 |
|------|------|------|
| `Name` | ✅ | MOD 内部名称（唯一标识） |
| `DisplayName` | ❌ | 在游戏内显示的名称 |
| `Description` | ❌ | MOD 描述 |
| `Author` | ❌ | 作者名称 |
| `Version` | ❌ | 版本号 |
| `Website` | ❌ | 项目网址 |
| `SkipWithAntiCheat` | ❌ | 是否启用反作弊时跳过 |

### 示例

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<xml>
    <Name value="SimpleHPbar" />
    <DisplayName value="SimpleHPbar" />
    <Version value="1.0" />
    <Description value="A Health Bar that Works on Zombies and Animals" />
    <Author value="Alejoxd1041"/>
</xml>
```

---

## 🔧 MOD 类型

### 1️⃣ DLL 插件型 MOD

最常见的 MOD 类型，使用 C# 编写，通过 Harmony 补丁修改游戏逻辑。

**典型结构：**
```
MyMod/
├── ModInfo.xml          # 必需
├── MyMod.dll           # 编译后的插件
├── MyMod.pdb           # 调试符号（可选）
├── Config/             # 配置文件（可选）
│   └── settings.xml
└── Harmony/            # Harmony 补丁代码（可选）
```

**已安装的例子：**
- `0-Alter_OverrideSounds` - 声音覆盖
- `0-CustomPlayerActionManager` - 自定义按键绑定
- `ZZZSimpleHPBar` - 血条显示

---

### 2️⃣ XML 配置型 MOD

仅修改游戏 XML 配置，无需编程。

**典型结构：**
```
MyMod/
├── ModInfo.xml
└── Config/
    ├── items.xml       # 物品定义
    ├── entities.xml    # 实体定义
    └── progression.xml # 技能/升级
```

---

### 3️⃣ 混合型 MOD

同时包含 DLL 和 XML 配置。

---

## 🛠️ 开发环境搭建

### 必需工具

1. **Visual Studio 2022** (社区版免费)
   - 安装工作负载：`.NET 桌面开发`
   
2. **Unity 编辑器** (可选，用于查看资源)
   - 游戏使用 Unity 引擎

3. **dnSpy** 或 **ILSpy**
   - 反编译游戏 DLL 查看源码

4. **7 Days To Die 游戏文件**
   - 需要游戏中的 DLL 作为引用

### 项目模板

```xml
<!-- .csproj 文件示例 -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>latest</LangVersion>
  </PropertyGroup>
  
  <ItemGroup>
    <Reference Include="Assembly-CSharp">
      <HintPath>游戏路径\7DaysToDie_Data\Managed\Assembly-CSharp.dll</HintPath>
    </Reference>
    <Reference Include="UnityEngine.CoreModule">
      <HintPath>游戏路径\7DaysToDie_Data\Managed\UnityEngine.CoreModule.dll</HintPath>
    </Reference>
  </ItemGroup>
</Project>
```

---

## 📚 学习路径

### 第一阶段：基础了解 (1-2 周)

- [ ] 了解 MOD 文件夹结构
- [ ] 学会编写 ModInfo.xml
- [ ] 安装 Visual Studio
- [ ] 学习 C# 基础语法

### 第二阶段：简单修改 (2-4 周)

- [ ] 修改物品 XML 配置
- [ ] 创建简单的 XML MOD
- [ ] 学习 Harmony 基础概念
- [ ] 反编译游戏 DLL 查看代码

### 第三阶段：DLL 插件 (1-2 月)

- [ ] 创建第一个 DLL MOD
- [ ] 学习 Harmony 补丁
- [ ] 修改游戏逻辑
- [ ] 调试和发布

### 第四阶段：高级开发 (持续)

- [ ] 自定义 UI (XUi)
- [ ] 新实体/僵尸类型
- [ ] 网络同步
- [ ] 发布到创意工坊

---

## 🔍 参考资源

### 本地参考

你已安装的 MOD 是最好的学习材料：

```powershell
# 查看所有 MOD
dir "D:\Steam\steamapps\common\7 Days To Die\Mods"

# 查看特定 MOD 结构
dir "D:\Steam\steamapps\common\7 Days To Die\Mods\0-CustomPlayerActionManager*"
```

### 在线资源

- **官方论坛**: https://7daystodie.com/forums/
- **GitHub**: 搜索 `7d2d mod` 或 `7 days to die mod`
- **Discord**: 7 Days To Die Modding 社区
- **Bilibili**: 搜索 "七日杀 MOD 制作"

### 关键 DLL 文件

位于 `7DaysToDie_Data\Managed\` 目录：

| DLL 文件 | 用途 |
|---------|------|
| `Assembly-CSharp.dll` | 游戏主要代码 |
| `UnityEngine.CoreModule.dll` | Unity 核心 |
| `UnityEngine.UI.dll` | Unity UI 系统 |

---

## 💡 第一个 MOD 练习

### 任务：创建一个简单的 MOD

1. 在 Mods 文件夹创建 `MyFirstMod` 文件夹
2. 创建 `ModInfo.xml`：

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<xml>
    <Name value="MyFirstMod" />
    <DisplayName value="我的第一个 MOD" />
    <Description value="Hello 7D2D!" />
    <Author value="你的名字" />
    <Version value="0.1.0" />
</xml>
```

3. 启动游戏，在 MOD 菜单中应该能看到它！

---

## ⚠️ 注意事项

1. **备份存档**：修改游戏前备份存档
2. **测试环境**：先在单人模式测试
3. **版本兼容**：注意游戏版本（当前 V2.5）
4. **反作弊**：多人服务器可能禁用 MOD
5. **编码问题**：XML 文件使用 UTF-8 编码

---

## 📝 下一步

继续阅读：
- [02-Harmony 补丁入门.md](./02-Harmony 补丁入门.md)
- [03-XML 配置修改.md](./03-XML 配置修改.md)
- [04-第一个 DLL MOD.md](./04-第一个 DLL MOD.md)
