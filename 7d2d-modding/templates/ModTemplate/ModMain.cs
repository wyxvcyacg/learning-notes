using HarmonyLib;
using System;

namespace ModTemplate
{
    /// <summary>
    /// MOD 主类 - 负责初始化 Harmony 补丁
    /// </summary>
    public class ModMain
    {
        // MOD 名称，必须与 ModInfo.xml 中的 Name 一致
        private const string ModName = "ModTemplate";
        
        /// <summary>
        /// 游戏启动时调用（需要配置）
        /// </summary>
        public static void Init()
        {
            try
            {
                Log.Out($"[{ModName}] Initializing...");
                
                // 创建 Harmony 实例
                var harmony = new Harmony(ModName);
                
                // 应用所有补丁
                harmony.PatchAll();
                
                Log.Out($"[{ModName}] Initialized successfully!");
            }
            catch (Exception e)
            {
                Log.Error($"[{ModName}] Initialization failed: {e}");
            }
        }
    }

    /// <summary>
    /// 示例补丁 - 修改玩家生命值
    /// 取消注释以启用
    /// </summary>
    /*
    [HarmonyPatch(typeof(EntityPlayerLocal), "SetHealth")]
    public class HealthPatch
    {
        /// <summary>
        /// 前置补丁 - 在原始方法之前执行
        /// </summary>
        [HarmonyPrefix]
        public static bool Prefix(ref float value)
        {
            // 示例：将所有生命值设置为满血
            // value = 100f;
            
            // 返回 true 继续执行原始方法
            // 返回 false 跳过原始方法
            return true;
        }
        
        /// <summary>
        /// 后置补丁 - 在原始方法之后执行
        /// </summary>
        [HarmonyPostfix]
        public static void Postfix(float value)
        {
            // 示例：记录日志
            // Log.Out($"[ModTemplate] 玩家生命值设置为：{value}");
        }
    }
    */
}
