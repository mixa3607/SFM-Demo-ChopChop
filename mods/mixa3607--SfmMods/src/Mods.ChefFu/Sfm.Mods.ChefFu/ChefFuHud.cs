using System.Globalization;
using UnityEngine;
using StateMachineComponent = UOP1.StateMachine.StateMachine;

namespace Sfm.Mods.ChefFu;

internal sealed class ChefFuHud
{
    private const float NpcScanIntervalSeconds = 0.75f;
    private const float MaxNpcTagDistance = 28f;
    private const float MaxNpcTagDistanceSqr = MaxNpcTagDistance * MaxNpcTagDistance;

    private readonly ChefFuConfig _config;
    private readonly ParkourController _parkour;
    private readonly CombatController _combat;
    private readonly List<NpcStateEntry> _npcEntries = [];

    private float _npcScanCooldown;

    private Texture2D? _whiteTexture;
    private Texture2D? _panelBgTexture;
    private Texture2D? _borderTexture;
    private Texture2D? _barTrackTexture;
    private Texture2D? _npcBgTexture;

    private GUIStyle? _solidRectStyle;
    private GUIStyle? _titleStyle;
    private GUIStyle? _labelStyle;
    private GUIStyle? _dimLabelStyle;
    private GUIStyle? _stateBadgeStyle;
    private GUIStyle? _npcTagStyle;
    private GUIStyle? _comboRankStyle;
    private GUIStyle? _comboBigRankStyle;
    private GUIStyle? _comboSubStyle;
    private GUIStyle? _comboHitsStyle;
    private GUIStyle? _damageStyle;
    private GUIStyle? _damageEmphasizedStyle;
    private GUIStyle? _damageShadowStyle;

    internal ChefFuHud(ChefFuConfig config, ParkourController parkour, CombatController combat)
    {
        _config = config;
        _parkour = parkour;
        _combat = combat;
    }

    internal void Tick(Protagonist? player, float unscaledDeltaTime)
    {
        if (!_config.ShowStateMachineHud || !_config.ShowNpcStates)
        {
            if (_npcEntries.Count > 0)
                _npcEntries.Clear();
            _npcScanCooldown = 0f;
            return;
        }

        _npcScanCooldown -= Mathf.Clamp(unscaledDeltaTime, 0f, 0.25f);
        if (_npcScanCooldown > 0f)
            return;

        _npcScanCooldown = NpcScanIntervalSeconds;
        RefreshNpcStateMachines(player);
    }

    internal void ClearCache()
    {
        _npcEntries.Clear();
        _npcScanCooldown = 0f;
    }

    internal void Draw(Protagonist? player)
    {
        if (Screen.width <= 40 || Screen.height <= 40)
            return;

        var drawCombo = _config.Enabled && _config.ShowComboHud
            && (_combat.ComboCount > 0 || _combat.DamagePopups.Count > 0);
        var drawStateHud = _config.ShowStateMachineHud;

        if (!drawCombo && !drawStateHud)
            return;

        EnsureResources();

        if (drawCombo)
        {
            DrawFloatingDamageNumbers();
            if (_combat.ComboCount > 0)
                DrawComboBanner();
        }

        if (drawStateHud)
        {
            if (_config.ShowNpcStates)
                DrawNpcStateTags();

            DrawStateMachinePanel(player);
        }
    }

    private void RefreshNpcStateMachines(Protagonist? player)
    {
        _npcEntries.Clear();
        var playerStateMachine = player != null ? player.GetComponent<StateMachineComponent>() : null;
        var allStateMachines = UnityEngine.Object.FindObjectsOfType<StateMachineComponent>();
        if (allStateMachines is null)
            return;

        for (var i = 0; i < allStateMachines.Length; i++)
        {
            var sm = allStateMachines[i];
            if (sm == null || !sm.isActiveAndEnabled)
                continue;

            if (playerStateMachine != null && sm == playerStateMachine)
                continue;

            // UOP1.StateMachine.StateMachine defines a throwing GetComponent<T>() helper,
            // so always query through gameObject.GetComponent<T>() when probing optional components.
            if (sm.gameObject.GetComponent<Protagonist>() != null)
                continue;

            var isCritter = sm.gameObject.GetComponent<Critter>() != null;
            _npcEntries.Add(new NpcStateEntry(sm, sm.gameObject.name, isCritter));
        }
    }

    private void DrawFloatingDamageNumbers()
    {
        var popups = _combat.DamagePopups;
        if (popups.Count == 0)
            return;

        var cam = _combat.ResolveGameplayCamera();
        if (cam == null)
            return;

        var prevColor = GUI.color;
        var screenHeight = Screen.height;

        for (var i = 0; i < popups.Count; i++)
        {
            var popup = popups[i];
            var projected = cam.WorldToScreenPoint(popup.WorldPosition);
            if (projected.z <= 0.1f)
                continue;

            var guiX = projected.x;
            var guiY = screenHeight - projected.y;
            if (guiX < -80f || guiX > Screen.width + 80f || guiY < -40f || guiY > screenHeight + 40f)
                continue;

            var progress = Mathf.Clamp01(popup.Elapsed / Mathf.Max(0.05f, popup.Lifetime));
            var alpha = progress > 0.65f ? Mathf.Clamp01(1f - ((progress - 0.65f) / 0.35f)) : 1f;

            var text = popup.Emphasized
                ? $"-{popup.Damage.ToString(CultureInfo.InvariantCulture)}!"
                : $"-{popup.Damage.ToString(CultureInfo.InvariantCulture)}";

            var style = popup.Emphasized ? _damageEmphasizedStyle! : _damageStyle!;
            var shadowStyle = _damageShadowStyle!;
            shadowStyle.fontSize = style.fontSize;

            var content = new GUIContent(text);
            var size = style.CalcSize(content);
            var rect = new Rect(guiX - (size.x * 0.5f), guiY - (size.y * 0.5f), size.x + 6f, size.y + 4f);

            GUI.color = new Color(0f, 0f, 0f, alpha * 0.85f);
            GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), content, shadowStyle);

            var tint = popup.Emphasized
                ? new Color(1.0f, 0.84f, 0.24f, alpha)
                : new Color(1.0f, 0.44f, 0.34f, alpha);
            GUI.color = tint;
            GUI.Label(rect, content, style);
        }

        GUI.color = prevColor;
    }

    private void DrawComboBanner()
    {
        var comboCount = _combat.ComboCount;
        var (rank, subtitle, accent) = CombatController.GetComboRank(comboCount);

        const float outerMargin = 16f;
        const float padding = 12f;
        const float accentWidth = 5f;
        const float panelWidth = 236f;
        const float panelHeight = 96f;

        var popOffset = _combat.ComboPopTimer > 0f
            ? Mathf.Sin((_combat.ComboPopTimer / 0.24f) * Mathf.PI) * 6f
            : 0f;

        var x = Screen.width - panelWidth - outerMargin - popOffset;
        var y = Mathf.Clamp(Screen.height * 0.34f, 220f, Mathf.Max(220f, Screen.height - panelHeight - 40f));

        var prevColor = GUI.color;

        var decayAlpha = _combat.ComboRemainingSeconds < 0.5f
            ? Mathf.Clamp01(_combat.ComboRemainingSeconds / 0.5f)
            : 1f;

        GUI.color = new Color(1f, 1f, 1f, decayAlpha);
        DrawSolidRect(new Rect(x, y, panelWidth, panelHeight), _panelBgTexture!);
        DrawBorder(x, y, panelWidth, panelHeight);

        GUI.color = new Color(accent.r, accent.g, accent.b, decayAlpha);
        DrawSolidRect(new Rect(x, y, accentWidth, panelHeight), _whiteTexture!);

        var innerX = x + accentWidth + padding;
        var innerWidth = panelWidth - accentWidth - (padding * 2f);

        var rankStyle = rank.Length > 2 ? _comboRankStyle! : _comboBigRankStyle!;
        GUI.color = new Color(accent.r, accent.g, accent.b, decayAlpha);
        GUI.Label(new Rect(innerX, y + 8f, innerWidth, 34f), rank, rankStyle);

        GUI.color = new Color(0.95f, 0.96f, 0.98f, decayAlpha);
        var hitText = comboCount == 1
            ? "1 HIT"
            : $"{comboCount.ToString(CultureInfo.InvariantCulture)} HITS";
        GUI.Label(new Rect(innerX, y + 42f, innerWidth, 20f), $"{hitText}  |  {subtitle}", _comboHitsStyle!);

        var barY = y + panelHeight - 16f;
        GUI.color = new Color(1f, 1f, 1f, decayAlpha);
        DrawSolidRect(new Rect(innerX, barY, innerWidth, 6f), _barTrackTexture!);

        GUI.color = new Color(accent.r, accent.g, accent.b, decayAlpha);
        DrawSolidRect(new Rect(innerX, barY, innerWidth * _combat.ComboRemainingFraction, 6f), _whiteTexture!);

        GUI.color = new Color(0.70f, 0.74f, 0.78f, decayAlpha);
        GUI.Label(new Rect(innerX, y + 60f, innerWidth, 16f),
            $"Decay: {_combat.ComboRemainingSeconds.ToString("0.0", CultureInfo.InvariantCulture)}s",
            _comboSubStyle!);

        GUI.color = prevColor;
    }

    private void DrawNpcStateTags()
    {
        if (_npcEntries.Count == 0)
            return;

        var cam = _combat.ResolveGameplayCamera();
        if (cam == null)
            return;

        var camPos = cam.transform.position;
        var screenWidth = Screen.width;
        var screenHeight = Screen.height;
        var prevColor = GUI.color;

        for (var i = 0; i < _npcEntries.Count; i++)
        {
            var entry = _npcEntries[i];
            var sm = entry.StateMachine;
            if (sm == null || !sm.isActiveAndEnabled)
                continue;

            var worldPos = sm.transform.position;
            if ((worldPos - camPos).sqrMagnitude > MaxNpcTagDistanceSqr)
                continue;

            var projected = cam.WorldToScreenPoint(worldPos + new Vector3(0f, 2.15f, 0f));
            if (projected.z <= 0.2f)
                continue;

            var guiX = projected.x;
            var guiY = screenHeight - projected.y;
            if (guiX < -100f || guiX > screenWidth + 100f || guiY < -30f || guiY > screenHeight + 30f)
                continue;

            var stateName = ReadStateName(sm);
            var tagText = $"{TrimName(entry.Name, 18)}: {stateName}";
            var content = new GUIContent(tagText);
            var textSize = _npcTagStyle!.CalcSize(content);

            var boxWidth = textSize.x + 14f;
            var boxHeight = textSize.y + 6f;
            var bx = guiX - (boxWidth * 0.5f);
            var by = guiY - boxHeight;

            GUI.color = Color.white;
            DrawSolidRect(new Rect(bx, by, boxWidth, boxHeight), _npcBgTexture!);

            var accent = entry.IsCritter
                ? new Color(0.95f, 0.36f, 0.32f, 0.95f)
                : new Color(0.32f, 0.80f, 0.88f, 0.95f);
            GUI.color = accent;
            DrawSolidRect(new Rect(bx, by, 3f, boxHeight), _whiteTexture!);

            GUI.color = new Color(0.94f, 0.96f, 0.98f, 0.98f);
            GUI.Label(new Rect(bx + 7f, by + 3f, textSize.x + 2f, textSize.y), content, _npcTagStyle);
        }

        GUI.color = prevColor;
    }

    private void DrawStateMachinePanel(Protagonist? player)
    {
        const float outerMargin = 16f;
        const float padding = 11f;
        const float accentWidth = 4f;
        const float panelWidth = 372f;
        const float panelHeight = 168f;

        var x = outerMargin;
        var y = Screen.height - panelHeight - outerMargin;

        var prevColor = GUI.color;

        GUI.color = Color.white;
        DrawSolidRect(new Rect(x, y, panelWidth, panelHeight), _panelBgTexture!);
        DrawBorder(x, y, panelWidth, panelHeight);

        var accent = _config.Enabled
            ? new Color(0.28f, 0.82f, 0.56f, 1f)
            : new Color(0.86f, 0.58f, 0.24f, 1f);
        GUI.color = accent;
        DrawSolidRect(new Rect(x, y, accentWidth, panelHeight), _whiteTexture!);

        var innerX = x + accentWidth + padding;
        var innerWidth = panelWidth - accentWidth - (padding * 2f);
        var cursorY = y + padding;

        var keyLabel = _config.StateMachineHudKey != KeyCode.None
            ? $"[{_config.StateMachineHudKey}]"
            : string.Empty;
        var statusTag = _config.Enabled ? "ACTIVE" : "DISABLED";
        GUI.color = Color.white;
        GUI.Label(new Rect(innerX, cursorY, innerWidth, 20f),
            $"Chef-Fu StateMachine HUD  {keyLabel}  ({statusTag})", _titleStyle!);
        cursorY += 23f;

        var stateName = "<no player>";
        var groundedText = "-";
        var horizontalSpeed = 0f;
        var verticalVelocity = 0f;
        var jumpInput = false;
        var attackInput = false;

        if (player != null)
        {
            var sm = player.GetComponent<StateMachineComponent>();
            stateName = sm != null ? ReadStateName(sm) : "<no StateMachine>";

            var cc = player.GetComponent<CharacterController>();
            groundedText = cc != null ? (cc.isGrounded ? "Grounded" : "Airborne") : "No CC";

            var vel = player.movementVector;
            horizontalSpeed = new Vector2(vel.x, vel.z).magnitude;
            verticalVelocity = vel.y;
            jumpInput = player.jumpInput;
            attackInput = player.attackInput;
        }

        GUI.color = new Color(0.55f, 0.95f, 0.78f, 1f);
        GUI.Label(new Rect(innerX, cursorY, innerWidth, 19f),
            $"State: {stateName}  ({groundedText})", _stateBadgeStyle!);
        cursorY += 21f;

        GUI.color = Color.white;
        var physicsLine = string.Create(CultureInfo.InvariantCulture,
            $"Horiz: {horizontalSpeed:0.00} m/s  |  Vert: {verticalVelocity:+0.00;-0.00;0.00} m/s");
        GUI.Label(new Rect(innerX, cursorY, innerWidth, 18f), physicsLine, _labelStyle!);
        cursorY += 19f;

        var inputLine = string.Create(CultureInfo.InvariantCulture,
            $"Inputs: Jump={(jumpInput ? "ON" : "off")}  Atk={(attackInput ? "ON" : "off")}  |  AirJumps: {_parkour.RemainingAirJumps}/{_parkour.MaxAirJumps}");
        GUI.Label(new Rect(innerX, cursorY, innerWidth, 18f), inputLine, _labelStyle!);
        cursorY += 21f;

        // Dash cooldown bar
        var dashLabel = !_config.Enabled || !_config.DashEnabled
            ? "Dash: disabled"
            : _parkour.IsDashing
                ? $"Dash [{_config.DashKey}]: DASHING!"
                : _parkour.DashCooldownRemaining <= 0f
                    ? $"Dash [{_config.DashKey}]: READY"
                    : string.Create(CultureInfo.InvariantCulture,
                        $"Dash [{_config.DashKey}]: {_parkour.DashCooldownRemaining:0.00}s");

        GUI.Label(new Rect(innerX, cursorY, innerWidth, 16f), dashLabel, _dimLabelStyle!);
        cursorY += 17f;

        var barHeight = 7f;
        GUI.color = Color.white;
        DrawSolidRect(new Rect(innerX, cursorY, innerWidth, barHeight), _barTrackTexture!);

        var dashBarColor = _parkour.IsDashing
            ? new Color(1.00f, 0.78f, 0.24f, 1f)
            : _parkour.DashReadyFraction >= 0.999f
                ? new Color(0.32f, 0.88f, 0.62f, 1f)
                : new Color(0.34f, 0.64f, 0.96f, 1f);
        GUI.color = dashBarColor;
        var fillFraction = _config.Enabled && _config.DashEnabled ? _parkour.DashReadyFraction : 0f;
        DrawSolidRect(new Rect(innerX, cursorY, innerWidth * fillFraction, barHeight), _whiteTexture!);
        cursorY += 14f;

        // Summary line
        var summary = _config.Enabled
            ? string.Create(CultureInfo.InvariantCulture,
                $"Speed x{_config.MoveSpeedMultiplier:0.00} | Jump x{_config.JumpForceMultiplier:0.00} | AirJumps {_config.ExtraAirJumps} | DMG x{_config.DamageMultiplier}{(_config.GodMode ? " | GOD" : string.Empty)}")
            : "Chef-Fu paused — vanilla movement & damage active";

        GUI.color = new Color(0.76f, 0.84f, 0.80f, 1f);
        GUI.Label(new Rect(innerX, cursorY, innerWidth, 18f), summary, _dimLabelStyle!);

        GUI.color = prevColor;
    }

    private void DrawBorder(float x, float y, float width, float height)
    {
        DrawSolidRect(new Rect(x, y, width, 1f), _borderTexture!);
        DrawSolidRect(new Rect(x, y + height - 1f, width, 1f), _borderTexture!);
        DrawSolidRect(new Rect(x + width - 1f, y, 1f, height), _borderTexture!);
    }

    private void DrawSolidRect(Rect rect, Texture2D texture)
    {
        if (Event.current.type != EventType.Repaint || rect.width <= 0f || rect.height <= 0f)
            return;

        _solidRectStyle!.normal.background = texture;
        _solidRectStyle.Draw(rect, GUIContent.none, false, false, false, false);
    }

    private static string ReadStateName(StateMachineComponent sm)
    {
        var currentState = sm._currentState;
        var originSo = currentState?._originSO;
        if (originSo == null || string.IsNullOrEmpty(originSo.name))
            return "<unknown>";

        return originSo.name;
    }

    private static string TrimName(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return "NPC";

        return value.Length <= maxLength ? value : string.Concat(value.AsSpan(0, maxLength - 1), "~");
    }

    private void EnsureResources()
    {
        if (_whiteTexture == null)
        {
            _whiteTexture = CreateSolidTexture(Color.white);
            _panelBgTexture = CreateSolidTexture(new Color(0.07f, 0.08f, 0.11f, 0.88f));
            _borderTexture = CreateSolidTexture(new Color(1f, 1f, 1f, 0.16f));
            _barTrackTexture = CreateSolidTexture(new Color(1f, 1f, 1f, 0.14f));
            _npcBgTexture = CreateSolidTexture(new Color(0.06f, 0.07f, 0.10f, 0.82f));
        }

        if (_solidRectStyle is null)
            _solidRectStyle = new GUIStyle();

        var baseFont = GUI.skin.label.font ?? GUI.skin.font;

        if (_titleStyle is null)
        {
            _titleStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _titleStyle.normal.textColor = new Color(0.96f, 0.98f, 0.97f, 1f);
        }

        if (_stateBadgeStyle is null)
        {
            _stateBadgeStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _stateBadgeStyle.normal.textColor = Color.white;
        }

        if (_labelStyle is null)
        {
            _labelStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 12,
                fontStyle = FontStyle.Normal,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _labelStyle.normal.textColor = new Color(0.86f, 0.91f, 0.89f, 1f);
        }

        if (_dimLabelStyle is null)
        {
            _dimLabelStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 11,
                fontStyle = FontStyle.Normal,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _dimLabelStyle.normal.textColor = new Color(0.72f, 0.78f, 0.76f, 1f);
        }

        if (_npcTagStyle is null)
        {
            _npcTagStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _npcTagStyle.normal.textColor = Color.white;
        }

        if (_comboBigRankStyle is null)
        {
            _comboBigRankStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 28,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _comboBigRankStyle.normal.textColor = Color.white;
        }

        if (_comboRankStyle is null)
        {
            _comboRankStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _comboRankStyle.normal.textColor = Color.white;
        }

        if (_comboHitsStyle is null)
        {
            _comboHitsStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _comboHitsStyle.normal.textColor = Color.white;
        }

        if (_comboSubStyle is null)
        {
            _comboSubStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 11,
                fontStyle = FontStyle.Italic,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleLeft,
            };
            _comboSubStyle.normal.textColor = Color.white;
        }

        if (_damageStyle is null)
        {
            _damageStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleCenter,
            };
            _damageStyle.normal.textColor = Color.white;
        }

        if (_damageEmphasizedStyle is null)
        {
            _damageEmphasizedStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 23,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleCenter,
            };
            _damageEmphasizedStyle.normal.textColor = Color.white;
        }

        if (_damageShadowStyle is null)
        {
            _damageShadowStyle = new GUIStyle
            {
                font = baseFont,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                richText = false,
                alignment = TextAnchor.MiddleCenter,
            };
            _damageShadowStyle.normal.textColor = Color.white;
        }
    }

    private static Texture2D CreateSolidTexture(Color color)
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
        };
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }

    private readonly struct NpcStateEntry
    {
        internal readonly StateMachineComponent StateMachine;
        internal readonly string Name;
        internal readonly bool IsCritter;

        internal NpcStateEntry(StateMachineComponent stateMachine, string name, bool isCritter)
        {
            StateMachine = stateMachine;
            Name = name;
            IsCritter = isCritter;
        }
    }
}
