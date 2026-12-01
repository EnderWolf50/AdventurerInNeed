using Dalamud.Configuration;
using Dalamud.Bindings.ImGui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Game.Text;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Utility;

namespace AdventurerInNeed {
    public class RouletteConfig {
        public bool Enabled;
        public bool Tank;
        public bool Healer;
        public bool DPS;
        public bool OnlyIncomplete;
    }

    public class AdventurerInNeedConfig : IPluginConfiguration {
        [NonSerialized]
        private AdventurerInNeed plugin;

        public Dictionary<uint, RouletteConfig> Roulettes { get; set; } = new();

#if DEBUG
        public bool AlwaysShowAlert { get; set; }
#endif

        public int Version { get; set; }
        public bool InGameAlert { get; set; }
        public XivChatType ChatType { get; set; } = XivChatType.SystemMessage;

        public void Init(AdventurerInNeed plugin) {
            this.plugin = plugin;
        }

        public void Save() {
            AdventurerInNeed.PluginInterface.SavePluginConfig(this);
        }

        public bool DrawConfigUI() {
            var drawConfig = true;

            var scale = ImGui.GetIO().FontGlobalScale;

            var modified = false;

            ImGui.SetNextWindowSize(new Vector2(420 * scale, 350 * scale), ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowSizeConstraints(new Vector2(420 * scale, 350 * scale), new Vector2(640 * scale, 650 * scale));
            ImGui.Begin(Loc.F("{0} Config", plugin.Name), ref drawConfig, ImGuiWindowFlags.NoCollapse);

#if DEBUG
            var alwaysShowAlert = AlwaysShowAlert;
            if (ImGui.Checkbox(Loc.T("Debug: Always Alert"), ref alwaysShowAlert)) {
                AlwaysShowAlert = alwaysShowAlert;
                Save();
            }

            if (ImGui.Button(Loc.T("Debug: Print All Alerts"))) {
                foreach (var r in plugin.RouletteList) {
                    if (r.ContentRouletteRoleBonus.RowId > 0) {
                        try {
                            plugin.ShowAlert(r, Roulettes[r.RowId], PreferredRole.Tank);
                            plugin.ShowAlert(r, Roulettes[r.RowId], PreferredRole.Healer);
                            plugin.ShowAlert(r, Roulettes[r.RowId], PreferredRole.DPS);
                        } catch (Exception ex) {
                            AdventurerInNeed.PluginLog.Error(ex.ToString());
                        }
                    }
                }
            }
#endif

            var inGameAlerts = InGameAlert;
            if (ImGui.Checkbox(Loc.T("Send alerts in game chat."), ref inGameAlerts)) {
                InGameAlert = inGameAlerts;
                Save();
            }

            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);

            if (ImGui.BeginCombo("###chatType", ChatTypeName(ChatType))) {

                foreach (var chatType in ((XivChatType[]) Enum.GetValues(typeof(XivChatType)))) {

                    if (ImGui.Selectable(ChatTypeName(chatType), chatType == ChatType)) {
                        ChatType = chatType;
                        Save();
                    }

                    if (chatType == ChatType) ImGui.SetItemDefaultFocus();
                }

                ImGui.EndCombo();
            }

            ImGui.Separator();
            ImGui.Columns(7, "###cols", false);
            ImGui.SetColumnWidth(0, 60f * scale);
            ImGui.SetColumnWidth(1, ImGui.GetWindowWidth() - 340f * scale);
            ImGui.SetColumnWidth(2, 40f * scale);
            ImGui.SetColumnWidth(3, 40f * scale);
            ImGui.SetColumnWidth(4, 40f * scale);
            ImGui.SetColumnWidth(5, 80f * scale);
            ImGui.SetColumnWidth(6, 80f * scale);

            ImGui.Text(Loc.T("Alerts"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("Roulette"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("T"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("H"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("D"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("Complete"));
            ImGui.NextColumn();
            ImGui.Text(Loc.T("Current"));
            ImGui.NextColumn();

            ImGui.Separator();
            ImGui.Separator();

            if (plugin.RouletteList != null) {
                
                foreach (var r in plugin.RouletteList.Where(r => r.RowId != 0 && r.ContentRouletteRoleBonus.RowId != 0)) {
                    var rCfg = Roulettes.TryGetValue(r.RowId, out var value) ? value : new RouletteConfig();
                    
                    var name = r.Name.ToDalamudString().TextValue
                        .Replace("Duty Roulette: ", "")
                        .Replace("DZufallsinhalt: ", "")
                        .Replace("Mission aléatoire : ", "")
                        .Replace("コンテンツルーレット：", "")
                        .Replace("隨機任務：", "");
                    
                    modified = ImGui.Checkbox($"###rouletteEnabled{r.RowId}", ref rCfg.Enabled) || modified;
                    if (ImGui.IsItemHovered()) {
                        ImGui.SetTooltip(Loc.F("Enable alerts for '{0}'.", name));
                    }


                    var e = rCfg.Enabled && (rCfg.Tank || rCfg.Healer || rCfg.DPS) && (InGameAlert);
                    
                    using var textColor = ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudGrey3, !e);
                    using var checkMarkColor = ImRaii.PushColor(ImGuiCol.CheckMark, ImGuiColors.DalamudGrey3, !e);

                    ImGui.NextColumn();

                    ImGui.Text(name);
                    ImGui.NextColumn();
                    modified = ImGui.Checkbox($"###rouletteTankEnabled{r.RowId}", ref rCfg.Tank) || modified;
                    if (ImGui.IsItemHovered()) {
                        ImGui.SetTooltip(Loc.T("Show alerts when roulette changes to tank bonus."));
                    }
                    ImGui.NextColumn();
                    modified = ImGui.Checkbox($"###rouletteHealerEnabled{r.RowId}", ref rCfg.Healer) || modified;
                    if (ImGui.IsItemHovered()) {
                        ImGui.SetTooltip(Loc.T("Show alerts when roulette changes to healer bonus."));
                    }
                    ImGui.NextColumn();
                    modified = ImGui.Checkbox($"###rouletteDPSEnabled{r.RowId}", ref rCfg.DPS) || modified;
                    if (ImGui.IsItemHovered()) {
                        ImGui.SetTooltip(Loc.T("Show alerts when roulette changes to DPS bonus."));
                    }
                    ImGui.NextColumn();

                   
                    
                    modified = ImGui.Checkbox($"###rouletteIncompleteOnly{r.RowId}", ref rCfg.OnlyIncomplete) || modified;
                    if (ImGui.IsItemHovered()) {
                        ImGui.SetTooltip(Loc.T("Only show alerts if roulette has not been completed today."));
                    }
                    
                    ImGui.SameLine();
                    
                    ImGui.Text(plugin.IsRouletteComplete(r) ? Loc.T("Yes") : Loc.T("No"));
                    
                    ImGui.NextColumn();
                    
                    if (plugin.LastPreferredRoleList != null) {
                        var currentRole = plugin.LastPreferredRoleList.Get(r.ContentRouletteRoleBonus.RowId);
                        ImGui.Text(currentRole.ToDisplayName());
                    }

                    ImGui.NextColumn();

                    Roulettes[r.RowId] = rCfg;
                    ImGui.Separator();
                }
            }
            
            ImGui.Columns(1);
            
            
            
            
            

            ImGui.End();

            if (modified) {
                Save();
            }

            return drawConfig;
        }

        // The chat type's name as Dalamud's XivChatTypeInfo gives it (the enum name where it has none), through the catalog.
        private static string ChatTypeName(XivChatType type) => type switch {
            XivChatType.None => Loc.T("Any"),
            XivChatType.Debug => Loc.T("Debug"),
            XivChatType.Urgent => Loc.T("Urgent"),
            XivChatType.Notice => Loc.T("Notice"),
            XivChatType.Say => Loc.T("Say"),
            XivChatType.Shout => Loc.T("Shout"),
            XivChatType.TellOutgoing => Loc.T("TellOutgoing"),
            XivChatType.TellIncoming => Loc.T("Tell"),
            XivChatType.Party => Loc.T("Party"),
            XivChatType.Alliance => Loc.T("Alliance"),
            XivChatType.Ls1 => Loc.T("Linkshell 1"),
            XivChatType.Ls2 => Loc.T("Linkshell 2"),
            XivChatType.Ls3 => Loc.T("Linkshell 3"),
            XivChatType.Ls4 => Loc.T("Linkshell 4"),
            XivChatType.Ls5 => Loc.T("Linkshell 5"),
            XivChatType.Ls6 => Loc.T("Linkshell 6"),
            XivChatType.Ls7 => Loc.T("Linkshell 7"),
            XivChatType.Ls8 => Loc.T("Linkshell 8"),
            XivChatType.FreeCompany => Loc.T("Free Company"),
            XivChatType.NoviceNetwork => Loc.T("Novice Network"),
            XivChatType.CustomEmote => Loc.T("Custom Emotes"),
            XivChatType.StandardEmote => Loc.T("Standard Emotes"),
            XivChatType.Yell => Loc.T("Yell"),
            XivChatType.CrossParty => Loc.T("Party"),
            XivChatType.PvPTeam => Loc.T("PvP Team"),
            XivChatType.Echo => Loc.T("Echo"),
            XivChatType.SystemError => Loc.T("SystemError"),
            XivChatType.SystemMessage => Loc.T("SystemMessage"),
            XivChatType.GatheringSystemMessage => Loc.T("GatheringSystemMessage"),
            XivChatType.ErrorMessage => Loc.T("ErrorMessage"),
            XivChatType.NPCDialogue => Loc.T("NPCDialogue"),
            XivChatType.NPCDialogueAnnouncements => Loc.T("NPCDialogueAnnouncements"),
            XivChatType.RetainerSale => Loc.T("RetainerSale"),
            XivChatType.CrossLinkShell1 => Loc.T("Crossworld Linkshell 1"),
            XivChatType.CrossLinkShell2 => Loc.T("Crossworld Linkshell 2"),
            XivChatType.CrossLinkShell3 => Loc.T("Crossworld Linkshell 3"),
            XivChatType.CrossLinkShell4 => Loc.T("Crossworld Linkshell 4"),
            XivChatType.CrossLinkShell5 => Loc.T("Crossworld Linkshell 5"),
            XivChatType.CrossLinkShell6 => Loc.T("Crossworld Linkshell 6"),
            XivChatType.CrossLinkShell7 => Loc.T("Crossworld Linkshell 7"),
            XivChatType.CrossLinkShell8 => Loc.T("Crossworld Linkshell 8"),
            _ => type.ToString(),
        };
    }
}
