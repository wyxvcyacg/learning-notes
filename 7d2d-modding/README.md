# 七日杀 (7 Days To Die) MOD 制作教程

> 🎮 从 0 开始学习制作七日杀 MOD  
> 📚 适合完全新手，有 C# 基础更佳  
> 🔧 游戏版本：V2.5 (Alpha 2.5)

---

## 📖 目录

| 章节 | 内容 | 难度 | 预计时间 |
|------|------|------|---------|
| [01-MOD 基础结构.md](./01-MOD 基础结构.md) | MOD 目录结构、ModInfo.xml | ⭐ | 1 小时 |
| [02-Harmony 补丁入门.md](./02-Harmony 补丁入门.md) | Harmony 基础、第一个补丁 | ⭐⭐ | 3 小时 |
| [03-XML 配置修改.md](./03-XML 配置修改.md) | 物品、实体、配方修改 | ⭐⭐ | 2 小时 |
| [04-第一个 DLL MOD.md](./04-第一个 DLL MOD.md) | 完整项目创建 | ⭐⭐⭐ | 4 小时 |

---

## 🚀 快速开始

### 1️⃣ 准备工具

```powershell
# 安装 Visual Studio 2022 (社区版)
winget install Microsoft.VisualStudio.2022.Community

# 安装 .NET Framework 4.8
winget install Microsoft.DotNet.Framework.4_8
```

### 2️⃣ 创建第一个 MOD

```bash
# 在 Mods 文件夹创建目录
mkdir "D:\Steam\steamapps\common\7 Days To Die\Mods\MyFirstMod"

# 创建 ModInfo.xml
```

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

### 3️⃣ 测试

启动游戏 → 主菜单 → Options → Mods，应该能看到你的 MOD！

---

## 📁 项目结构

```
7d2d-modding/
├── README.md                    # 本文件
├── 01-MOD 基础结构.md           # 基础概念
├── 02-Harmony 补丁入门.md       # Harmony 教程
├── 03-XML 配置修改.md           # XML 配置
├── 04-第一个 DLL MOD.md         # 完整项目
├── templates/                   # 项目模板（待添加）
│   └── ModTemplate/
│       ├── ModInfo.xml
│       └── ModTemplate.csproj
└── examples/                    # 示例代码（待添加）
    ├── GodMode/
    ├── SuperJump/
    └── InfiniteStamina/
```

---

## 🎯 学习路线

```
Week 1-2: 基础了解
├── 了解 MOD 结构
├── 学会 ModInfo.xml
└── 安装开发工具

Week 3-4: 简单修改
├── XML 配置修改
├── 物品/配方调整
└── 测试和调试

Month 2: DLL 开发
├── C# 基础
├── Harmony 补丁
└── 第一个功能 MOD

Month 3+: 高级开发
├── 自定义 UI
├── 新实体/僵尸
└── 发布到创意工坊
```

---

## 🛠️ 开发环境

### 必需

- **Visual Studio 2022** (社区版免费)
  - 工作负载：`.NET 桌面开发`
  
- **七日杀游戏** (Steam)
  - 路径：`D:\Steam\steamapps\common\7 Days To Die`

### 推荐

- **dnSpy** - 反编译游戏 DLL
- **7+ Days to Die Mod Launcher** - MOD 管理工具
- **Notepad++** / **VS Code** - XML 编辑

---

## 📚 参考资源

### 本地参考

你已安装的 MOD 是最好的学习材料：

```powershell
# 查看所有 MOD
dir "D:\Steam\steamapps\common\7 Days To Die\Mods"

# 查看具体 MOD 结构
dir "D:\Steam\steamapps\common\7 Days To Die\Mods\0-CustomPlayerActionManager*"
```

### 在线资源

| 资源 | 链接 |
|------|------|
| 官方论坛 | https://7daystodie.com/forums/ |
| GitHub 示例 | 搜索 `7d2d mod` |
| Discord | 7 Days To Die Modding |
| Bilibili | 搜索 "七日杀 MOD 制作" |

### 关键 DLL

位于 `7DaysToDie_Data\Managed\`：

- `Assembly-CSharp.dll` - 游戏主代码
- `UnityEngine.CoreModule.dll` - Unity 核心
- `0Harmony.dll` - Harmony 库

---

## 💡 常见 MOD 创意

### 新手友好

- [ ] 修改物品堆叠上限
- [ ] 调整制作配方
- [ ] 修改玩家属性（生命、耐力）
- [ ] 添加新物品

### 进阶

- [ ] 新武器/工具
- [ ] 新僵尸类型
- [ ] 自定义 UI 界面
- [ ] 自动拾取/整理

### 高级

- [ ] 新游戏机制
- [ ] 网络同步功能
- [ ] 大型 overhaul MOD
- [ ] 创意工坊发布

---

## ⚠️ 注意事项

1. **备份存档**：修改前备份 `SaveGame` 文件夹
2. **测试环境**：先在单人模式测试
3. **版本兼容**：注意游戏版本（当前 V2.5）
4. **反作弊**：多人服务器可能禁用 MOD
5. **编码问题**：XML 使用 UTF-8 编码

---

## 🤝 贡献

欢迎提交 PR 改进教程！

- 发现错误 → 提 Issue
- 补充内容 → 提 PR
- 示例代码 → 放到 `examples/` 目录

---

## 📄 许可证

MIT License - 自由学习使用

---

**🎮 祝你 MOD 制作愉快！**

有任何问题可以在 GitHub 提 Issue，或者在官方论坛提问。
