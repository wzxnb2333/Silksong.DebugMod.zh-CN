using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DebugMod.UI;

public static class Localization
{
    private static readonly Dictionary<string, string> text = new(StringComparer.Ordinal)
    {
        ["Gameplay"] = "玩法",
        ["Items"] = "物品",
        ["Keybinds"] = "按键绑定",
        ["Cheats"] = "作弊",
        ["Mod UI"] = "模组界面",
        ["Time"] = "时间",
        ["Visual"] = "视觉",
        ["Misc"] = "杂项",
        ["Skills"] = "技能",
        ["Upgrades"] = "升级",
        ["Tools"] = "工具",
        ["Consumables"] = "消耗品",
        ["Masks and Spools"] = "面甲与灵丝轴",
        ["Masks & Spools"] = "面甲与灵丝轴",
        ["Savestates"] = "即时存档",
        ["Enemies"] = "敌人",
        ["Kill All"] = "消灭全部",
        ["Infinite Jump"] = "无限跳跃",
        ["Infinite Silk"] = "无限丝线",
        ["Infinite HP"] = "无限生命",
        ["Infinite Tools"] = "无限工具",
        ["Invincibility"] = "无敌",
        ["Noclip"] = "穿墙",
        ["Toggle Hero Collider"] = "切换主角碰撞",
        ["Toggle All UI"] = "切换全部界面",
        ["Toggle Main Panel"] = "切换主面板",
        ["Toggle Enemies Panel"] = "切换敌人面板",
        ["Toggle Console Panel"] = "切换控制台面板",
        ["Toggle Info Panel"] = "切换信息面板",
        ["Toggle Savestates Panel"] = "切换即时存档面板",
        ["Expand/Collapse Savestates"] = "展开/收起即时存档",
        ["Toggle Cursor"] = "切换光标显示",
        ["Always Show Cursor"] = "总是显示光标",
        ["Increase Timescale"] = "提高时间倍率",
        ["Decrease Timescale"] = "降低时间倍率",
        ["Freeze Game"] = "冻结游戏",
        ["Advance Frame"] = "前进一帧",
        ["Force Pause"] = "强制暂停",
        ["Reset Frame Counter"] = "重置帧计数",
        ["Show Hitboxes"] = "显示碰撞箱",
        ["Toggle Hitboxes"] = "切换碰撞箱",
        ["Force Camera Follow"] = "强制镜头跟随",
        ["Preview Cocoon Position"] = "预览茧位置",
        ["Toggle Hero Light"] = "切换主角光源",
        ["Toggle HUD"] = "切换 HUD",
        ["Toggle Vignette"] = "切换暗角",
        ["Hide Hero"] = "隐藏主角",
        ["Toggle Camera Shake"] = "切换镜头震动",
        ["Deactivate Visual Masks"] = "禁用视觉遮罩",
        ["Zoom In"] = "放大镜头",
        ["Zoom Out"] = "缩小镜头",
        ["Reset Zoom"] = "重置缩放",
        ["Reset Camera Zoom"] = "重置镜头缩放",
        ["Set Hazard Respawn"] = "设置危险重生点",
        ["Hazard Respawn"] = "危险重生",
        ["Damage Self"] = "自伤",
        ["Kill Self"] = "自杀",
        ["Break Cocoon"] = "破坏茧",
        ["Reset Current Scene Data"] = "重置当前场景数据",
        ["Reset Scene Data"] = "重置场景数据",
        ["Block Scene Data Changes"] = "阻止场景数据变更",
        ["Toggle Act 3"] = "切换第三幕",
        ["Lock Keybinds"] = "锁定按键绑定",
        ["Queue Walljump Interrupt"] = "排队墙跳打断",
        ["Reset All"] = "全部重置",
        ["Reset Cheats"] = "重置作弊",
        ["All Skills"] = "全部技能",
        ["Give All"] = "给予全部",
        ["Swift Step"] = "疾风步",
        ["Give Swift Step"] = "给予疾风步",
        ["Silk Soar"] = "灵丝升腾",
        ["Give Silk Soar"] = "给予灵丝升腾",
        ["Drifter's Cloak"] = "漂泊者披风",
        ["Give Drifter's Cloak"] = "给予漂泊者披风",
        ["Needle Strike"] = "蓄力斩",
        ["Give Needle Strike"] = "给予蓄力斩",
        ["Cling Grip"] = "蛛攀术",
        ["Give Cling Grip"] = "给予蛛攀术",
        ["Needolin"] = "织忆弦针",
        ["Give Needolin"] = "给予织忆弦针",
        ["Needolin and any upgrades"] = "织忆弦针及其全部升级",
        ["Needolin with Beastling Call"] = "织忆弦针与唤兽曲",
        ["Needolin with Elegy of the Deep"] = "织忆弦针与深邃挽歌",
        ["Clawline"] = "飞针冲刺",
        ["Give Clawline"] = "给予飞针冲刺",
        ["Beastling Call"] = "唤兽曲",
        ["Give Beastling Call"] = "给予唤兽曲",
        ["Faydown Cloak"] = "雪灵披风",
        ["Give Faydown Cloak"] = "给予雪灵披风",
        ["Elegy of the Deep"] = "深邃挽歌",
        ["Give Elegy of the Deep"] = "给予深邃挽歌",
        ["Increase Needle Damage"] = "提高针伤害",
        ["Decrease Needle Damage"] = "降低针伤害",
        ["Tool Pouches"] = "工具袋",
        ["Increment Tool Pouch"] = "提升工具袋",
        ["Crafting Kits"] = "制作匣",
        ["Increment Crafting Kit"] = "提升制作匣",
        ["Silk Hearts"] = "丝之心",
        ["Give Silk Heart"] = "给予丝之心",
        ["Silk Heart"] = "丝之心",
        ["Unlock All Tools"] = "解锁全部工具",
        ["Unlock All Crests"] = "解锁全部纹章",
        ["Craft Tools"] = "补满工具",
        ["Give Rosaries"] = "给予念珠",
        ["Give Shell Shards"] = "给予甲壳碎片",
        ["Give All Memory Lockets"] = "给予全部忆境纪念盒",
        ["Give Memory Lockets"] = "给予忆境纪念盒",
        ["Give All Craftmetal"] = "给予全部制造金属",
        ["Give Craftmetal"] = "给予制造金属",
        ["Give Silkeater"] = "给予噬丝虫",
        ["Give Mask"] = "给予面甲",
        ["Take Mask"] = "移除面甲",
        ["Take Away Mask"] = "移除面甲",
        ["Give Spool"] = "给予灵丝轴",
        ["Take Spool"] = "移除灵丝轴",
        ["Take Away Spool"] = "移除灵丝轴",
        ["Give Health"] = "增加生命",
        ["Add Health"] = "增加生命",
        ["Take Health"] = "减少生命",
        ["Give Silk"] = "增加灵丝",
        ["Add Silk"] = "增加灵丝",
        ["Take Silk"] = "减少灵丝",
        ["Add Lifeblood"] = "增加命脉",
        ["Quickslot (save)"] = "快速槽位（保存）",
        ["Quickslot (load)"] = "快速槽位（读取）",
        ["Quickslot save to file"] = "快速槽位写入文件",
        ["Load file to quickslot"] = "文件读入快速槽位",
        ["Save new state to file"] = "新存档直接保存到文件",
        ["Load new state from file"] = "从文件直接读取存档",
        ["Next Save Page"] = "下一页存档",
        ["Prev Save Page"] = "上一页存档",
        ["Load Quickslot On Death"] = "死亡时读取快速槽位",
        ["Override Lockout"] = "覆盖锁定限制",
        ["Toggle HP Bars"] = "切换血条",
        ["HP Bars"] = "血条",
        ["Load"] = "读取",
        ["Save"] = "保存",
        ["Read"] = "读入",
        ["Write"] = "写入",
        ["Yes"] = "是",
        ["No"] = "否",
        ["Overwrite file slot?"] = "要覆盖这个文件槽位吗？",
        ["Press a key..."] = "请按下一个按键...",
        ["Unbound"] = "未绑定",
        ["Empty"] = "空",
        ["No enemies detected"] = "未检测到敌人",
        ["Writing quickslot to file slot"] = "将快速槽位写入文件槽位",
        ["Reading file slot to quickslot"] = "将文件槽位读入快速槽位",
        ["Saving directly to file slot"] = "直接保存到文件槽位",
        ["Loading directly from file slot"] = "直接从文件槽位读取",
        ["Position"] = "位置",
        ["Velocity"] = "速度",
        ["Inputs"] = "输入",
        ["Hero State"] = "主角状态",
        ["Damage State"] = "受伤状态",
        ["Needle Base"] = "针基础伤害",
        ["Last Damage"] = "最近伤害",
        ["Last Type"] = "最近类型",
        ["Last Scaling"] = "最近倍率",
        ["Health"] = "生命",
        ["Silk"] = "灵丝",
        ["Completion"] = "完成度",
        ["Fleas"] = "跳蚤",
        ["Quest Points"] = "任务点数",
        ["Scene Name"] = "场景名",
        ["Trans State"] = "切场状态",
        ["Game State"] = "游戏状态",
        ["UI State"] = "界面状态",
        ["Transition"] = "切换中",
        ["Is Gameplay"] = "是否玩法场景",
        ["Attacking"] = "攻击中",
        ["Sprinting"] = "冲刺",
        ["Jumping"] = "跳跃",
        ["Falling"] = "下落",
        ["Hardland"] = "重落地",
        ["Swimming"] = "游泳",
        ["Recoiling"] = "后坐",
        ["Soaring"] = "腾跃",
        ["Wall States"] = "墙体状态",
        ["Can Cast"] = "可施法",
        ["Can Soar"] = "可腾跃",
        ["Can Quickmap"] = "可开地图",
        ["Can Inventory"] = "可开背包",
        ["Accept Input"] = "接受输入",
        ["Relinquished"] = "控制让出",
        ["Hero Paused"] = "主角暂停",
        ["At Bench"] = "在长椅",
        ["Invulnerable"] = "无伤",
        ["Invincible"] = "无敌",
        ["Camera Mode"] = "镜头模式",
        ["None"] = "无",
        ["Done"] = "完成",
        ["Exiting"] = "离开中",
        ["Wait Enter"] = "等待进入",
        ["Entering"] = "进入中",
        ["Dropping down"] = "下落中",
        ["UNKNOWN"] = "未知",
        ["Frz"] = "冻",
        ["Fol"] = "跟",
        ["Lck"] = "锁",
        ["Pan"] = "移",
        ["Out"] = "出",
        ["In"] = "入",
        ["Prv"] = "前",
    };

    private static readonly Dictionary<string, string> consoleText = new(StringComparer.Ordinal)
    {
        ["Enabled noclip"] = "已启用穿墙",
        ["Disabled noclip"] = "已禁用穿墙",
        ["Enabled HP bars"] = "已启用血条",
        ["Disabled HP bars"] = "已禁用血条",
        ["Added Mask"] = "已增加面甲",
        ["Added Spool"] = "已增加灵丝轴",
        ["Took Away Mask"] = "已移除面甲",
        ["Removed Spool"] = "已移除灵丝轴",
        ["Added Health"] = "已增加生命",
        ["Took health"] = "已减少生命",
        ["Added Silk"] = "已增加灵丝",
        ["Attempting to take silk"] = "正在尝试减少灵丝",
        ["Attempting to add lifeblood"] = "正在尝试增加命脉",
        ["Closing Pause Menu and respawning..."] = "正在关闭暂停菜单并重生...",
        ["Respawn signal sent"] = "已发送重生信号",
        ["Respawn requested in some weird conditions, abort, ABORT"] = "当前状态异常，已取消重生请求",
        ["Cannot damage self: health <= 0"] = "无法自伤：生命值小于等于 0",
        ["Cannot damage self: player is dead"] = "无法自伤：角色已死亡",
        ["Cannot damage self: not a gameplay scene"] = "无法自伤：当前不是玩法场景",
        ["Cannot damage self: player is recoiling"] = "无法自伤：角色正在后坐",
        ["Cannot damage self: player is invulnerable"] = "无法自伤：角色当前无伤",
        ["Attempting self damage"] = "正在尝试自伤",
        ["Killed player"] = "已击杀玩家",
        ["Clearing scene data from this scene, re-enter scene or warp to apply changes"] = "已清除当前场景数据，重新进入场景或传送后生效",
        ["Scene data changes made since entering this scene will not be saved"] = "自进入场景以来的场景数据变更将不会保存",
        ["Showing cursor while unpaused"] = "非暂停状态下显示光标",
        ["Not showing cursor while unpaused"] = "非暂停状态下不显示光标",
        ["Giving player 1000 rosaries"] = "已给予玩家 1000 个念珠",
        ["Giving player 100 shell shards"] = "已给予玩家 100 个贝壳碎片",
        ["Set player memory lockets to 20"] = "已将记忆挂坠设为 20",
        ["Set player craftmetal to 8"] = "已将锻造金属设为 8",
        ["Giving player a silkeater"] = "已给予玩家噬丝虫",
        ["You have the maximum number of masks"] = "面甲数量已达上限",
        ["You have the maximum number of spools"] = "灵丝轴数量已达上限",
        ["You have the minimum number of masks"] = "面甲数量已达下限",
        ["You have the minimum number of spools"] = "灵丝轴数量已达下限",
        ["Cannot add/take health: health is too low"] = "无法增减生命：当前生命过低",
        ["Cannot add/take health: player is dead"] = "无法增减生命：角色已死亡",
        ["Cannot add/take health: not a gameplay scene"] = "无法增减生命：当前不是玩法场景",
        ["Giving player all skills and upgrades"] = "已给予玩家全部技能和升级",
        ["Game Frozen"] = "游戏已冻结",
        ["Game Unfrozen"] = "游戏已恢复",
        ["Forcing Pause Menu because pause is disabled"] = "由于暂停被禁用，正在强制打开暂停菜单",
        ["Game does not report that Pause is disabled, requesting it normally."] = "游戏未报告暂停被禁用，按常规方式请求暂停",
        ["Error while attempting to pause, check ModLog.txt"] = "尝试暂停时发生错误，请查看 ModLog.txt",
        ["Unlocked all tools"] = "已解锁全部工具",
        ["Unlocked all crests"] = "已解锁全部纹章",
        ["Crafted new tools"] = "已补满工具",
        ["Resetting needle damage to 5"] = "正在将针伤害重置为 5",
        ["Adding 4 extra needle damage"] = "正在额外增加 4 点针伤害",
        ["Adding needle upgrade"] = "正在增加针升级",
        ["Setting needle damage to 0"] = "正在将针伤害设为 0",
        ["Reducing nail damage by 4"] = "正在减少 4 点针伤害",
        ["Removing needle upgrade"] = "正在移除针升级",
        ["Resetting tool pouch level"] = "正在重置工具袋等级",
        ["Resetting crafting kit level"] = "正在重置制作套件等级",
        ["Taking away all Silk Hearts"] = "正在移除全部丝之心",
        ["Forcing camera follow"] = "已强制镜头跟随",
        ["Returning camera to normal settings"] = "已恢复镜头默认设置",
        ["Enabled cocoon spawn point preview"] = "已启用茧出生点预览",
        ["Disabled cocoon spawn point preview"] = "已禁用茧出生点预览",
        ["Rendering HeroLight invisible..."] = "正在隐藏主角光源...",
        ["Rendering HeroLight visible..."] = "正在显示主角光源...",
        ["Disabling HUD..."] = "正在禁用 HUD...",
        ["Enabling HUD..."] = "正在启用 HUD...",
        ["Zoom factor was reset"] = "缩放倍率已重置",
        ["Rendering Hero sprite invisible..."] = "正在隐藏主角模型...",
        ["Rendering Hero sprite visible..."] = "正在显示主角模型...",
        ["Disabled all visual masks"] = "已禁用全部视觉遮罩",
        ["No longer disabling all visual masks; reload the room to see changes"] = "已停止禁用全部视觉遮罩；重新加载房间后可见变化",
        ["Disabled vignette"] = "已禁用暗角",
        ["Enabled vignette"] = "已启用暗角",
        ["All visual masks were disabled; re-enabling"] = "此前已禁用全部视觉遮罩；现已重新启用",
        ["Saved temp state"] = "已保存临时状态",
        ["Critical error loading savestate, please create a bug report"] = "加载即时存档时发生严重错误，请提交 bug 反馈",
        ["Overriding savestate lockout"] = "正在覆盖即时存档锁定限制",
        ["Cannot save a savestate while another savestate is loading"] = "另一份即时存档正在加载时，无法保存即时存档",
        ["Invalid name for savestate"] = "即时存档名称无效",
        ["Savestates cannot be loaded when dead"] = "死亡状态下无法读取即时存档",
        ["Savestates cannot be loaded when transitioning"] = "场景切换过程中无法读取即时存档",
        ["Cannot load a savestate while another savestate is loading"] = "另一份即时存档正在加载时，无法读取即时存档",
        ["Save a state to the quickslot before copying to a file slot"] = "复制到文件槽位前，请先把一个存档保存到快速槽位",
        ["Lethal damage prevented, savestate loading"] = "已阻止致命伤害，正在读取即时存档",
    };

    private static readonly Regex setToRegex = new(@"^(?<name>.+) set to (?<value>TRUE|FALSE|True|False)$", RegexOptions.Compiled);
    private static readonly Regex givingPlayerRegex = new(@"^Giving player (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex takingAwayRegex = new(@"^Taking away (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex destroyRegex = new(@"^Destroyed (?<name>.+)$", RegexOptions.Compiled);
    private static readonly Regex cloneRegex = new(@"^Cloned (?<name>.+)$", RegexOptions.Compiled);
    private static readonly Regex enemyHpRegex = new(@"^Set (?<name>.+) HP to 9999$", RegexOptions.Compiled);
    private static readonly Regex act3Regex = new(@"^Act 3 world is now (?<value>enabled|disabled)$", RegexOptions.Compiled);
    private static readonly Regex manualRespawnRegex = new(@"^Manual respawn point on this map set to(?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex quickslotDeathRegex = new(@"^Quickslot savestate will now(?<value> be| no longer) loaded on death$", RegexOptions.Compiled);
    private static readonly Regex newSessionRegex = new(@"^New session started (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex newSceneRegex = new(@"^New scene loaded: (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex hazardLocationRegex = new(@"^Hazard Respawn location updated: (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex respawnUpdateRegex = new(@"^Save Respawn updated, new scene: (?<scene>.+), Map Zone: (?<zone>.+), Respawn Marker: (?<marker>.+)$", RegexOptions.Compiled);
    private static readonly Regex savegameRegex = new(@"^New savegame loaded\. Profile playtime (?<time>.+) Completion: (?<completion>.+) Save slot: (?<slot>.+) Game Version: (?<version>.+)$", RegexOptions.Compiled);
    private static readonly Regex loadedSavestateRegex = new(@"^Loaded savestate in (?<time>.+)$", RegexOptions.Compiled);
    private static readonly Regex roomSpecificRegex = new(@"^Performing Room Specific Option (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex zoomInRegex = new(@"^Zoom level increased to: (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex zoomOutRegex = new(@"^Zoom level decreased to: (?<value>.+)$", RegexOptions.Compiled);
    private static readonly Regex toggleRespawnOverrideRegex = new(@"^Savestate lockout override set to (?<value>TRUE|FALSE|True|False)$", RegexOptions.Compiled);
    private static readonly Regex killAllRegex = new(@"^Killing (?<count>\d+) HealthManagers in scene!$", RegexOptions.Compiled);
    private static readonly Regex heroColliderRegex = new(@"^(?<mode>Enabled|Disabled) hero collider(?<extra> and disabled noclip| and enabled noclip)?$", RegexOptions.Compiled);
    private static readonly Regex keybindLockRegex = new(@"^(?<mode>Removing|Adding) the ability to use keybinds$", RegexOptions.Compiled);
    private static readonly Regex keyAlreadyBoundRegex = new(@"^(?<key>.+) already bound to (?<action>.+), press again to confirm$", RegexOptions.Compiled);
    private static readonly Regex frameCounterRegex = new(@"^Frame Counter reset \(was (?<value>\d+)\)$", RegexOptions.Compiled);
    private static readonly Regex timescaleRegex = new(@"^Timescale (?<direction>increased|decreased): (?<current>.+) \(was (?<previous>.+)\)$", RegexOptions.Compiled);
    private static readonly Regex toolPouchRegex = new(@"^Increasing tool pouch level \(now (?<value>\d+)\)$", RegexOptions.Compiled);
    private static readonly Regex craftingKitRegex = new(@"^Increasing crafting kit level \(now (?<value>\d+)\)$", RegexOptions.Compiled);
    private static readonly Regex silkHeartRegex = new(@"^Giving player Silk Heart \(now (?<value>\d+)\)$", RegexOptions.Compiled);
    private static readonly Regex hitboxRegex = new(@"^Toggled show hitboxes: (?<value>\d+)$", RegexOptions.Compiled);
    private static readonly Regex cameraShakeRegex = new(@"^(?<mode>Enabling|Disabling) Camera Shake\.\.\.$", RegexOptions.Compiled);
    private static readonly Regex deactivateMasksRegex = new(@"^Deactivated (?<count>\d+) masks(?<extra> and toggling vignette off)?$", RegexOptions.Compiled);
    private static readonly Regex invalidRoomSpecificRegex = new(@"^Invalid room-specific options for (?<scene>.+): (?<options>.+)$", RegexOptions.Compiled);
    private static readonly Regex loadConflictRegex = new(@"^Attempted to load savestate in (?<scene>.+) while another is already loading, cancelling$", RegexOptions.Compiled);
    private static readonly Regex deathDetailsRegex = new(@"^Hero death detected\. Game playtime: (?<time>.+) Respawn scene: (?<scene>.+)$", RegexOptions.Compiled);

    public static string Text(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return text.TryGetValue(value, out string localized) ? localized : value;
    }

    public static string Action(string value) => Text(value);
    public static string Category(string value) => Text(value);

    public static string QuickslotLabel(string state) => $"快速槽位：{state}";
    public static string PageLabel(int currentPage, int totalPages) => $"第 {currentPage}/{totalPages} 页";
    public static string MoreEnemies(int count) => $"... 还有 {count} 个";

    public static string Console(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return message;
        }

        if (consoleText.TryGetValue(message, out string localized))
        {
            return localized;
        }

        Match match = setToRegex.Match(message);
        if (match.Success)
        {
            return $"{Text(match.Groups["name"].Value)}已设为{BoolState(match.Groups["value"].Value)}";
        }

        match = givingPlayerRegex.Match(message);
        if (match.Success)
        {
            return $"已给予玩家 {Text(match.Groups["value"].Value)}";
        }

        match = takingAwayRegex.Match(message);
        if (match.Success)
        {
            return $"已移除 {Text(match.Groups["value"].Value)}";
        }

        match = destroyRegex.Match(message);
        if (match.Success)
        {
            return $"已销毁 {match.Groups["name"].Value}";
        }

        match = cloneRegex.Match(message);
        if (match.Success)
        {
            return $"已复制 {match.Groups["name"].Value}";
        }

        match = enemyHpRegex.Match(message);
        if (match.Success)
        {
            return $"已将 {match.Groups["name"].Value} 的生命值设为 9999";
        }

        match = act3Regex.Match(message);
        if (match.Success)
        {
            return $"第三幕世界状态现已{EnabledState(match.Groups["value"].Value)}";
        }

        match = manualRespawnRegex.Match(message);
        if (match.Success)
        {
            return $"本地图的手动重生点已设为 {match.Groups["value"].Value.Trim()}";
        }

        match = quickslotDeathRegex.Match(message);
        if (match.Success)
        {
            bool enabled = match.Groups["value"].Value.Trim() == "be";
            return $"死亡时{(enabled ? "将会" : "不会")}读取快速槽位即时存档";
        }

        match = newSessionRegex.Match(message);
        if (match.Success)
        {
            return $"新会话开始：{match.Groups["value"].Value}";
        }

        match = newSceneRegex.Match(message);
        if (match.Success)
        {
            return $"已加载新场景：{match.Groups["value"].Value}";
        }

        match = hazardLocationRegex.Match(message);
        if (match.Success)
        {
            return $"危险重生点位置已更新：{match.Groups["value"].Value}";
        }

        match = respawnUpdateRegex.Match(message);
        if (match.Success)
        {
            return $"存档重生点已更新，新场景：{match.Groups["scene"].Value}，地图区域：{match.Groups["zone"].Value}，重生标记：{match.Groups["marker"].Value}";
        }

        match = savegameRegex.Match(message);
        if (match.Success)
        {
            return $"已加载新存档。游玩时长：{match.Groups["time"].Value}，完成度：{match.Groups["completion"].Value}，存档槽位：{match.Groups["slot"].Value}，游戏版本：{match.Groups["version"].Value}";
        }

        match = loadedSavestateRegex.Match(message);
        if (match.Success)
        {
            return $"即时存档加载完成，用时 {match.Groups["time"].Value}";
        }

        match = roomSpecificRegex.Match(message);
        if (match.Success)
        {
            return $"正在执行房间特定选项 {match.Groups["value"].Value}";
        }

        match = zoomInRegex.Match(message);
        if (match.Success)
        {
            return $"缩放等级已提高到：{match.Groups["value"].Value}";
        }

        match = zoomOutRegex.Match(message);
        if (match.Success)
        {
            return $"缩放等级已降低到：{match.Groups["value"].Value}";
        }

        match = toggleRespawnOverrideRegex.Match(message);
        if (match.Success)
        {
            return $"即时存档锁定覆盖已设为{BoolState(match.Groups["value"].Value)}";
        }

        match = killAllRegex.Match(message);
        if (match.Success)
        {
            return $"正在消灭场景中的 {match.Groups["count"].Value} 个生命管理器";
        }

        match = heroColliderRegex.Match(message);
        if (match.Success)
        {
            bool enabled = match.Groups["mode"].Value == "Enabled";
            string suffix = match.Groups["extra"].Value switch
            {
                " and disabled noclip" => "，并已关闭穿墙",
                " and enabled noclip" => "，并已开启穿墙",
                _ => string.Empty
            };
            return $"{(enabled ? "已启用" : "已禁用")}主角碰撞{suffix}";
        }

        match = keybindLockRegex.Match(message);
        if (match.Success)
        {
            return match.Groups["mode"].Value == "Removing"
                ? "已锁定按键绑定"
                : "已解锁按键绑定";
        }

        match = keyAlreadyBoundRegex.Match(message);
        if (match.Success)
        {
            return $"{match.Groups["key"].Value} 已绑定到 {Action(match.Groups["action"].Value)}，再次按下以确认覆盖";
        }

        match = frameCounterRegex.Match(message);
        if (match.Success)
        {
            return $"帧计数器已重置（之前为 {match.Groups["value"].Value}）";
        }

        match = timescaleRegex.Match(message);
        if (match.Success)
        {
            string direction = match.Groups["direction"].Value == "increased" ? "提高" : "降低";
            return $"时间倍率已{direction}至 {match.Groups["current"].Value}（原为 {match.Groups["previous"].Value}）";
        }

        match = toolPouchRegex.Match(message);
        if (match.Success)
        {
            return $"工具袋等级已提升（当前 {match.Groups["value"].Value}）";
        }

        match = craftingKitRegex.Match(message);
        if (match.Success)
        {
            return $"制作套件等级已提升（当前 {match.Groups["value"].Value}）";
        }

        match = silkHeartRegex.Match(message);
        if (match.Success)
        {
            return $"已给予玩家丝心（当前 {match.Groups["value"].Value}）";
        }

        match = hitboxRegex.Match(message);
        if (match.Success)
        {
            return $"碰撞箱显示模式已切换为 {match.Groups["value"].Value}";
        }

        match = cameraShakeRegex.Match(message);
        if (match.Success)
        {
            return $"{(match.Groups["mode"].Value == "Enabling" ? "正在启用" : "正在禁用")}镜头震动...";
        }

        match = deactivateMasksRegex.Match(message);
        if (match.Success)
        {
            string suffix = string.IsNullOrEmpty(match.Groups["extra"].Value) ? string.Empty : "，并关闭暗角";
            return $"已禁用 {match.Groups["count"].Value} 个视觉遮罩{suffix}";
        }

        match = invalidRoomSpecificRegex.Match(message);
        if (match.Success)
        {
            return $"房间特定选项无效，场景：{match.Groups["scene"].Value}，参数：{match.Groups["options"].Value}";
        }

        match = loadConflictRegex.Match(message);
        if (match.Success)
        {
            return $"尝试在 {match.Groups["scene"].Value} 读取即时存档时，另一份即时存档已在加载中，已取消";
        }

        match = deathDetailsRegex.Match(message);
        if (match.Success)
        {
            return $"检测到主角死亡。游玩时长：{match.Groups["time"].Value}，重生场景：{match.Groups["scene"].Value}";
        }

        return message;
    }

    private static string BoolState(string value)
    {
        return value.Equals("TRUE", StringComparison.OrdinalIgnoreCase)
            ? "开启"
            : "关闭";
    }

    private static string EnabledState(string value)
    {
        return value.Equals("enabled", StringComparison.OrdinalIgnoreCase)
            ? "启用"
            : "禁用";
    }
}
