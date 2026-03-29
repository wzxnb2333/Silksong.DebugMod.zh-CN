using DebugMod.UI.Canvas;
using GlobalEnums;
using GlobalSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DebugMod.UI;

public class InfoPanel : CanvasPanel
{
    internal record InjectedInfo
    {
        public readonly string Label;
        public readonly Func<string> Generator;

        public InjectedInfo(string label, Func<string> generator)
        {
            Label = label;
            Generator = generator;
        }
    }

    public static int ListingHeight => UICommon.ScaleHeight(20);

    public static InfoPanel Instance { get; private set; }

    internal static readonly List<InjectedInfo> LeftColumnInjects = [];
    internal static readonly List<InjectedInfo> RightColumnInjects = [];

    private float x;
    private float y;
    private float labelWidth;
    private float infoWidth;
    private float lineGap;
    private int counter;
    private float injectedHeight;

    public static void BuildPanel()
    {
        Instance = new InfoPanel();
        Instance.Build();
    }

    public InfoPanel() : base(nameof(InfoPanel))
    {
        LocalPosition = new Vector2(UICommon.ScreenMargin, Screen.height - UICommon.ConsoleHeight - UICommon.InfoPanelHeight - UICommon.ScreenMargin * 2);
        Size = new Vector2(UICommon.LeftSideWidth, UICommon.InfoPanelHeight);

        x = ContentMargin();
        y = ContentMargin();
        labelWidth = UICommon.ScaleWidth(120);
        infoWidth = UICommon.ScaleWidth(160);

        if (DebugMod.settings.AltInfoPanel)
        {
            labelWidth = UICommon.ScaleWidth(100);
            infoWidth = UICommon.ScaleWidth(140);
            lineGap = UICommon.ScaleWidth(10);
        }

        int sectionBreak = UICommon.ScaleHeight(20);

        AppendInfo("Position", GetHeroPos);
        AppendInfo("Velocity", () => HeroController.instance.current_velocity);
        AppendInfo("Inputs", GetInputs);
        AppendInfo("Hero State", () => HeroController.instance.hero_state);
        AppendInfo("Damage State", () => HeroController.instance.damageMode);

        y += sectionBreak;

        AppendInfo("Needle Base", () => $"{PlayerData.instance.nailDamage} (n{PlayerData.instance.nailUpgrades})");
        AppendInfo("Last Damage", () => DebugMod.lastHit != null
            ? $"{DebugMod.lastDamage} ({DebugMod.lastHit?.DamageDealt} x {DebugMod.lastHit?.Multiplier})"
            : Localization.Text("None"));
        AppendInfo("Last Type", () => DebugMod.lastHit?.AttackType.ToString() ?? Localization.Text("None"));
        AppendInfo("Last Scaling", GetScaling);

        y += sectionBreak;

        AppendInfo("Health", () => $"{PlayerData.instance.health} / {PlayerData.instance.maxHealth}");
        AppendInfo("Silk", () => $"{PlayerData.instance.silk} / {PlayerData.instance.CurrentSilkMaxBasic}");
        AppendInfo("Completion", () => $"{PlayerData.instance.completionPercentage}%");
        AppendInfo("Fleas", () => $"{Gameplay.FleasCollectedCount} / 30");
        AppendInfo("Quest Points", GetQuestPoints);

        if (DebugMod.settings.ExpandedInfoPanel)
        {
            y += sectionBreak;

            AppendInfo("Scene Name", DebugMod.GetSceneName);
            AppendInfo("Trans State", GetTransitionStates);
            AppendInfo("Game State", () => GameManager.instance.GameState);
            AppendInfo("UI State", () => HeroController.instance.ui.uiState);
            AppendInfo("Transition", () => HeroController.instance.cState.transitioning);
            AppendInfo("Is Gameplay", () => HeroController.instance.isGameplayScene);
        }

        AppendInfo(LeftColumnInjects);

        if (DebugMod.settings.AltInfoPanel)
        {
            CanvasBorder leftLabelColumn = Add(new CanvasBorder("LeftLabelColumn"));
            leftLabelColumn.Sides = BorderSides.RIGHT;
            leftLabelColumn.LocalPosition = new Vector2(x - ContentMargin(), 0);
            leftLabelColumn.Size = new Vector2(x + labelWidth + lineGap + UICommon.BORDER_THICKNESS, y);
            leftLabelColumn.Thickness = UICommon.BORDER_THICKNESS;
            leftLabelColumn.Color = UICommon.iconColor;
        }

        x += labelWidth + infoWidth;
        y = ContentMargin();

        AppendInfo("Attacking", () => HeroController.instance.cState.attacking);
        AppendInfo("Sprinting", GetSprintFlags);
        AppendInfo("Jumping", GetJumpFlags);
        AppendInfo("Falling", () => HeroController.instance.cState.falling);
        AppendInfo("Hardland", () => HeroController.instance.cState.willHardLand);
        AppendInfo("Swimming", () => HeroController.instance.cState.swimming);
        AppendInfo("Recoiling", () => HeroController.instance.cState.recoiling);
        AppendInfo("Soaring", () => HeroController.instance.cState.superDashing);

        y += sectionBreak;

        AppendInfo("Wall States", GetWallState);
        AppendInfo("Can Cast", () => HeroController.instance.CanCast());
        AppendInfo("Can Soar", () => HeroController.instance.CanSuperJump());
        AppendInfo("Can Quickmap", () => HeroController.instance.CanQuickMap());
        AppendInfo("Can Inventory", () => HeroController.instance.CanOpenInventory());

        y += sectionBreak;

        if (DebugMod.settings.ExpandedInfoPanel)
        {
            AppendInfo("Accept Input", () => HeroController.instance.acceptingInput);
            AppendInfo("Relinquished", () => HeroController.instance.controlReqlinquished);
            AppendInfo("Hero Paused", () => HeroController.instance.IsPaused());
            AppendInfo("At Bench", () => PlayerData.instance.atBench);
            AppendInfo("Invulnerable", () => HeroController.instance.cState.Invulnerable);
            AppendInfo("Invincible", () => PlayerData.instance.isInvincible);

            y += sectionBreak;

            AppendInfo("Camera Mode", GetCameraModes);
        }
        else
        {
            AppendInfo("Scene Name", DebugMod.GetSceneName);
        }

        AppendInfo(RightColumnInjects);

        if (DebugMod.settings.AltInfoPanel)
        {
            CanvasBorder rightLabelColumn = Add(new CanvasBorder("RightLabelColumn"));
            rightLabelColumn.Sides = BorderSides.RIGHT;
            rightLabelColumn.LocalPosition = new Vector2(x - ContentMargin(), 0);
            rightLabelColumn.Size = new Vector2(labelWidth + lineGap + UICommon.BORDER_THICKNESS, y);
            rightLabelColumn.Thickness = UICommon.BORDER_THICKNESS;
            rightLabelColumn.Color = UICommon.iconColor;
        }

        LocalPosition = new Vector2(LocalPosition.x, LocalPosition.y - injectedHeight);
    }

    private void AppendInfo(string label, Func<string> info)
    {
        CanvasText labelText = Add(new CanvasText($"Label{counter}"));
        labelText.LocalPosition = new Vector2(x, y);
        labelText.Size = new Vector2(labelWidth, ListingHeight);
        labelText.Alignment = TextAnchor.MiddleLeft;
        labelText.Text = Localization.Text(label);

        CanvasText infoText = Add(new CanvasText($"Info{counter}", overflow: HorizontalWrapMode.Overflow));
        infoText.LocalPosition = new Vector2(x + labelWidth, y + ListingHeight / 10f);
        infoText.Size = new Vector2(infoWidth, ListingHeight);
        infoText.Font = UICommon.GetHeaderFont();
        infoText.FontStyle = FontStyle.Bold;
        infoText.Alignment = TextAnchor.MiddleLeft;
        infoText.OnUpdate += () => infoText.Text = info();

        if (DebugMod.settings.AltInfoPanel)
        {
            labelText.Alignment = TextAnchor.MiddleRight;
            infoText.LocalPosition = new Vector2(x + labelWidth + 2 * lineGap, y + ListingHeight / 10f);
        }

        counter++;
        y += ListingHeight;
    }

    private void AppendInfo(string label, Func<bool> info) => AppendInfo(label, () => GetStringForBool(info()));
    private void AppendInfo<T>(string label, Func<T> info) => AppendInfo(label, () => info().ToString());

    private void AppendInfo(IReadOnlyCollection<InjectedInfo> injectedInfo)
    {
        if (injectedInfo.Count == 0)
        {
            return;
        }

        float origY = y;

        y += UICommon.ScaleHeight(20);
        foreach (InjectedInfo info in injectedInfo.OrderBy(i => i.Label))
        {
            AppendInfo(info.Label, info.Generator);
        }

        injectedHeight = Mathf.Max(injectedHeight, y - origY);
    }

    private static string GetHeroPos()
    {
        if (DebugMod.RefKnight == null)
        {
            return string.Empty;
        }

        float heroX = DebugMod.RefKnight.transform.position.x;
        float heroY = DebugMod.RefKnight.transform.position.y;

        return $"{heroX:.000000#}, {heroY:.000000#}";
    }

    private static string GetQuestPoints()
    {
        QuestCompleteTotalGroup group = QuestManager.GetQuest("Soul Snare Pre").requiredCompleteTotalGroups[0];
        return $"{group.CurrentValueCount} / {group.target}";
    }

    private static string GetStringForBool(bool b) => b ? "是" : "否";

    private static string GetSprintFlags()
    {
        if (HeroController.instance.cState.isSprinting)
        {
            return HeroController.instance.cState.dashing ? "冲+疾" : "疾";
        }

        return HeroController.instance.cState.dashing ? "冲" : "无";
    }

    private static string GetJumpFlags()
    {
        List<string> jumpStates = [];
        if (HeroController.instance.cState.jumping) jumpStates.Add("跳");
        if (HeroController.instance.cState.doubleJumping) jumpStates.Add("二");
        if (HeroController.instance.isUmbrellaActive.Value) jumpStates.Add("伞");

        return jumpStates.Count == 0 ? "无" : string.Join("", jumpStates);
    }

    private static string GetWallState() =>
          (HeroController.instance.touchingWallL ? "<" : "-")
        + (HeroController.instance.cState.touchingWall ? "T" : "-")
        + (HeroController.instance.wallLocked ? "L" : "-")
        + (HeroController.instance.cState.wallSliding ? "S" : "-")
        + (HeroController.instance.queuedWallJumpInterrupt ? "Q" : "-")
        + (HeroController.instance.touchingWallR ? ">" : "-");

    private static string GetScaling()
    {
        if (DebugMod.lastScaling == null)
        {
            return Localization.Text("None");
        }

        string[] scaleMultipliers =
        [
            $"{DebugMod.lastScaling.Level1Mult:.###}",
            $"{DebugMod.lastScaling.Level2Mult:.###}",
            $"{DebugMod.lastScaling.Level3Mult:.###}",
            $"{DebugMod.lastScaling.Level4Mult:.###}",
            $"{DebugMod.lastScaling.Level5Mult:.###}"
        ];

        int level = DebugMod.lastScaleLevel;
        if (level > 4)
        {
            level = 4;
        }

        if (level >= 0)
        {
            scaleMultipliers[level] = $"({scaleMultipliers[level]})";
        }

        return string.Join(" / ", scaleMultipliers);
    }

    private static string GetTransitionStates()
    {
        return HeroController.instance.transitionState switch
        {
            HeroTransitionState.WAITING_TO_TRANSITION => $"{Localization.Text("Done")} ({DebugMod.GetLoadTime()}s)",
            HeroTransitionState.EXITING_SCENE => Localization.Text("Exiting"),
            HeroTransitionState.WAITING_TO_ENTER_LEVEL => Localization.Text("Wait Enter"),
            HeroTransitionState.ENTERING_SCENE => Localization.Text("Entering"),
            HeroTransitionState.DROPPING_DOWN => Localization.Text("Dropping down"),
            _ => Localization.Text("UNKNOWN")
        };
    }

    private static string GetCameraModes()
    {
        return DebugMod.RefCamera.mode switch
        {
            CameraController.CameraMode.FROZEN => Localization.Text("Frz"),
            CameraController.CameraMode.FOLLOWING => Localization.Text("Fol"),
            CameraController.CameraMode.LOCKED => Localization.Text("Lck"),
            CameraController.CameraMode.PANNING => Localization.Text("Pan"),
            CameraController.CameraMode.FADEOUT => Localization.Text("Out"),
            CameraController.CameraMode.FADEIN => Localization.Text("In"),
            CameraController.CameraMode.PREVIOUS => Localization.Text("Prv"),
            _ => Localization.Text("UNKNOWN")
        };
    }

    private static string GetInputs()
    {
        string l = DebugMod.IH.inputActions.Left.State ? "<" : "  ";
        string u = DebugMod.IH.inputActions.Up.State ? "^" : "  ";
        string d = DebugMod.IH.inputActions.Down.State ? "v" : "  ";
        string r = DebugMod.IH.inputActions.Right.State ? ">" : "  ";
        string j = DebugMod.IH.inputActions.Jump.State ? "j" : " ";
        string s = DebugMod.IH.inputActions.Dash.State ? "s" : "  ";
        string a = DebugMod.IH.inputActions.Attack.State ? "a" : "  ";
        string h = DebugMod.IH.inputActions.SuperDash.State ? "h" : "   ";
        string n = DebugMod.IH.inputActions.DreamNail.State ? "n" : "   ";
        string c = DebugMod.IH.inputActions.QuickCast.State ? "c" : "  ";
        string b = DebugMod.IH.inputActions.Cast.State ? "b" : "  ";
        string t = DebugMod.IH.inputActions.Taunt.State ? "t" : "  ";
        string m = DebugMod.IH.inputActions.QuickMap.State ? "m" : "   ";
        string i = DebugMod.IH.inputActions.OpenInventory.State ? "i" : "  ";
        string p = DebugMod.IH.inputActions.Pause.State ? "p" : "  ";

        return $"{l}{u}{d}{r} {j}{s}{a}{h} {n}{c}{b}{t} {m}{i}{p}";
    }
}
