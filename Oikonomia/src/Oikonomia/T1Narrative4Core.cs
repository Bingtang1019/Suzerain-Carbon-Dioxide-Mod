










































using System;

namespace Oikonomia
{
    
    internal sealed class T1NodeSpec
    {
        
        public string Id;
        
        public string Parent;
        
        public string Text;
        
        public string MenuText;
        
        public string Speaker;
        
        public string Expression;
        
        public bool IsInstruction;
        
        public string NextId;
        
        public float ZIndex, X, Y, W, H;
    }

    
    internal static class T1Narrative4
    {
        
        
        
        
        public const string CandidateId = "0x0100000B0000A001";
        
        public const string EffectsId = "0x0100000B0000A002";
        
        public const string LileasId = "0x0100000B0000A003";
        
        public const string GusId = "0x0100000B0000A004";
        
        public static readonly string[] NodeIds = { CandidateId, EffectsId, LileasId, GusId };

        
        public const string ParentDialogue = "0x010000000002ED5C";
        



        public const string LookAtOffNodeId = "0x01000069000001CF";
        
        public const string RejoinNodeId = "0x010000000002EF03";

        
        public const string SpeakerNarrator = "0x010000000000097D";   
        public const string SpeakerLileas = "0x01000000000007C1";     
        public const string SpeakerGus = "0x0100000000003A09";        

        
        
        
        
        
        
        
        
        
        public static string NarratorLine
        {
            get { return L10n.T(OptionTextZh, OptionTextEn); }
        }
        public static string LileasLine
        {
            get { return L10n.T("\"感谢上帝，我就知道你是个明白事理的人。\"",
                                "“Thank God. I knew you were a man of sense.”"); }
        }
        public static string GusLine
        {
            get { return L10n.T("\"这是个了不起的选择，总统先生。\"",
                                "“A splendid choice, Mr. President.”"); }
        }

        
        
        
        
        
        
        public const string OptionTextZh = "我决定同时推进 H-3 公路与 L-1 高铁两个项目——两者即刻开工。";
        public const string OptionTextEn =
            "I have decided to move forward with both the H-3 highway and the L-1 high-speed rail projects — both will break ground immediately.";

        
        public static string LocalizeOptionText(string cfgLabel)
        {
            string s = cfgLabel == null ? "" : cfgLabel.Trim();
            if (s.Length == 0) return "";
            if (string.Equals(s, OptionTextZh, StringComparison.Ordinal)) return L10n.T(OptionTextZh, OptionTextEn);
            return s;
        }

        
        public const string InvHighway = "BaseGame.Turn01_InT_Investment_Highway";
        public const string InvRailway = "BaseGame.Turn01_InT_Investment_Railway";
        public const string JnlHighway = "BaseGameSupport.Journal_Turn01_PickedHighway";
        public const string JnlRailway = "BaseGameSupport.Journal_Turn01_PickedRailway";
        public const string CityLachaven = "Sordland_City_Lachaven";
        public const string CityHolsord = "Sordland_City_Holsord";
        public const string StatusHighway = "Progress_Highway";
        public const string StatusRailway = "Progress_Railway";
        
        public const string EffectsDisplayName = "Oikonomia: both H-3 and L-1 (flags + AddTokenStatus)";

        







        public static string EffectsExpression()
        {
            return InvHighway + " = true;\n"
                 + InvRailway + " = true;\n"
                 + JnlHighway + " = true;\n"
                 + JnlRailway + " = true;\n"
                 + "AddTokenStatus(\"" + CityLachaven + "\", \"" + StatusHighway + "\");\n"
                 + "AddTokenStatus(\"" + CityHolsord + "\", \"" + StatusRailway + "\");";
        }

        





        public static T1NodeSpec[] Build(string label)
        {
            string menuText = label == null ? "" : label.Trim();
            return new[]
            {
                new T1NodeSpec
                {
                    Id = CandidateId, Parent = ParentDialogue,
                    Text = NarratorLine, MenuText = menuText, Speaker = SpeakerNarrator,
                    NextId = EffectsId,
                    ZIndex = 2f, X = 25850f, Y = 2400f, W = 225f, H = 200f,
                },
                new T1NodeSpec
                {
                    Id = EffectsId, Parent = ParentDialogue,
                    Expression = EffectsExpression(), IsInstruction = true,
                    NextId = LileasId,
                    ZIndex = 214f, X = 26150f, Y = 2450f, W = 225f, H = 100f,
                },
                new T1NodeSpec
                {
                    Id = LileasId, Parent = ParentDialogue,
                    Text = LileasLine, MenuText = "", Speaker = SpeakerLileas,
                    NextId = GusId,
                    ZIndex = 1f, X = 26450f, Y = 2400f, W = 225f, H = 200f,
                },
                new T1NodeSpec
                {
                    Id = GusId, Parent = ParentDialogue,
                    Text = GusLine, MenuText = "", Speaker = SpeakerGus,
                    
                    NextId = LookAtOffNodeId,
                    ZIndex = 1f, X = 26750f, Y = 2400f, W = 225f, H = 200f,
                },
            };
        }

        



        public static string SelfCheck(T1NodeSpec[] specs)
        {
            if (specs == null) return "specs=null";
            if (specs.Length != NodeIds.Length) return "节点数=" + specs.Length + "（期望 " + NodeIds.Length + "）";
            for (int i = 0; i < specs.Length; i++)
            {
                if (specs[i] == null) return "specs[" + i + "] 是 null";
                if (!string.Equals(specs[i].Id, NodeIds[i], StringComparison.Ordinal))
                    return "specs[" + i + "].Id=" + (specs[i].Id ?? "null") + "（期望 " + NodeIds[i] + "）";
                if (string.IsNullOrEmpty(specs[i].Parent)) return "specs[" + i + "].Parent 为空";
                if (specs[i].IsInstruction == (i != 1))
                    return "specs[" + i + "] 的节点种类不对（只有 index=1 是指令节点）";
                if (string.IsNullOrEmpty(specs[i].NextId)) return "specs[" + i + "].NextId 为空";
            }
            if (!string.Equals(specs[0].NextId, EffectsId, StringComparison.Ordinal)) return "候选节点没有指向指令节点";
            if (!string.Equals(specs[1].NextId, LileasId, StringComparison.Ordinal)) return "指令节点没有指向莉亚斯";
            if (!string.Equals(specs[2].NextId, GusId, StringComparison.Ordinal)) return "莉亚斯没有指向格斯";
            
            
            if (!string.Equals(specs[3].NextId, LookAtOffNodeId, StringComparison.Ordinal))
                return "格斯没有指向原版关镜头节点 " + LookAtOffNodeId + "（实际 " + (specs[3].NextId ?? "null") + "）";

            if (string.IsNullOrEmpty(specs[0].MenuText)) return "候选节点的 MenuText 为空（按钮上没字）";
            if (string.IsNullOrEmpty(specs[0].Text)) return "候选节点的 Text 为空（点下去没有旁白句）";
            if (specs[0].Speaker != SpeakerNarrator) return "候选节点不是旁白在说话";
            if (string.IsNullOrEmpty(specs[2].Text) || specs[2].Speaker != SpeakerLileas) return "莉亚斯节点不对";
            if (string.IsNullOrEmpty(specs[3].Text) || specs[3].Speaker != SpeakerGus) return "格斯节点不对";
            if (!string.IsNullOrEmpty(specs[2].MenuText) || !string.IsNullOrEmpty(specs[3].MenuText))
                return "莉亚斯/格斯不该带 MenuText（带 MenuText = 会被当成选项节点）";

            string e = specs[1].Expression ?? "";
            if (e.IndexOf(InvHighway + " = true", StringComparison.Ordinal) < 0) return "指令串缺 Highway 旗";
            if (e.IndexOf(InvRailway + " = true", StringComparison.Ordinal) < 0) return "指令串缺 Railway 旗";
            if (e.IndexOf(JnlHighway + " = true", StringComparison.Ordinal) < 0) return "指令串缺 Journal Highway 旗";
            if (e.IndexOf(JnlRailway + " = true", StringComparison.Ordinal) < 0) return "指令串缺 Journal Railway 旗";
            if (e.IndexOf("AddTokenStatus(\"" + CityLachaven + "\", \"" + StatusHighway + "\")", StringComparison.Ordinal) < 0)
                return "指令串缺 AddTokenStatus(Lachaven, Progress_Highway)";
            if (e.IndexOf("AddTokenStatus(\"" + CityHolsord + "\", \"" + StatusRailway + "\")", StringComparison.Ordinal) < 0)
                return "指令串缺 AddTokenStatus(Holsord, Progress_Railway)";
            return null;
        }
    }

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    

    





    internal static class T1Ask4
    {
        
        
        public const string OptionId = "0x0100000B0000A005";
        
        public const string SimonId = "0x0100000B0000A006";
        
        public static readonly string[] NodeIds = { OptionId, SimonId };

        
        public const string ParentDialogue = T1Narrative4.ParentDialogue;
        



        public const string RejoinNodeId = "0x010000000002EF9A";

        
        
        public const string SpeakerPlayer = "0x0100000000000593";
        
        public const string SpeakerSimon = "0x0100000000000376";

        



        public const string EconEducatedVar = "BaseGame.Prologue_Studyplace_Lachaven_Economics";

        
        
        public const string OptionTextZh = "如果我们设法追加预算，能否同时启动两个项目？";
        public const string OptionTextEn = "If we were to find the additional budget, could both projects be launched at once?";
        



        public const string SimonTextZh = "\"事实上，当然可以，但那样一来所付出的预算很可能将同我们所需的成果不匹配。\"";
        public const string SimonTextEn = "“In fact, yes, of course. But the budget we would commit would very likely not match the results we need.”";
        
        public const string SimonEconTextZh = "\"这很有魄力。\"";
        public const string SimonEconTextEn = "“That would be a bold move.”";

        
        public const int SimonEconGapDefault = 1;

        
        
        public static string LocalizeOption(string cfgLabel)
        {
            return Localize(cfgLabel, OptionTextZh, OptionTextEn);
        }
        public static string LocalizeSimon(string cfgLabel)
        {
            return Localize(cfgLabel, SimonTextZh, SimonTextEn);
        }
        public static string LocalizeSimonEcon(string cfgLabel)
        {
            return Localize(cfgLabel, SimonEconTextZh, SimonEconTextEn);
        }
        private static string Localize(string cfgLabel, string zh, string en)
        {
            string s = cfgLabel == null ? "" : cfgLabel.Trim();
            if (s.Length == 0) return "";
            if (string.Equals(s, zh, StringComparison.Ordinal)) return L10n.T(zh, en);
            return s;
        }

        




        public static string PlayerLine(string option)
        {
            string s = option == null ? "" : option.Trim();
            if (s.Length == 0) return "";
            char c = s[0];
            if (c == '"' || c == '“' || c == '「' || c == '『' || c == '《') return s;
            return L10n.Lang == "en" ? ("“" + s + "”") : ("\"" + s + "\"");
        }

        




        public static string ComposeSimon(string simon, string simonEcon, int gap, bool econEducated)
        {
            string baseText = simon ?? "";
            if (gap < 0) gap = 0;
            if (gap > 3) gap = 3;
            if (econEducated && !string.IsNullOrEmpty(simonEcon))
                return simonEcon + "\n" + new string('\n', gap) + baseText;
            return baseText;
        }

        
        public static string DescribeCompose(string simonEcon, int gap, bool econEducated)
        {
            if (gap < 0) gap = 0;
            if (gap > 3) gap = 3;
            return (econEducated && !string.IsNullOrEmpty(simonEcon))
                ? "前置「" + Short(simonEcon) + "」＋ " + gap + " 个空行 ＋ 原句"
                : "只用原句";
        }

        private static string Short(string s, int max = 40)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= max ? s : s.Substring(0, max) + "…";
        }

        




        public static T1NodeSpec[] Build(string optionText, string simonText)
        {
            string opt = optionText == null ? "" : optionText.Trim();
            return new[]
            {
                new T1NodeSpec
                {
                    Id = OptionId, Parent = ParentDialogue,
                    Text = PlayerLine(opt), MenuText = opt, Speaker = SpeakerPlayer,
                    NextId = SimonId,
                    
                    ZIndex = 2f, X = 18970f, Y = 2110f, W = 225f, H = 200f,
                },
                new T1NodeSpec
                {
                    Id = SimonId, Parent = ParentDialogue,
                    Text = simonText ?? "", MenuText = "", Speaker = SpeakerSimon,
                    NextId = RejoinNodeId,
                    
                    ZIndex = 1f, X = 19270f, Y = 2110f, W = 314f, H = 227f,
                },
            };
        }

        



        public static string SelfCheck(T1NodeSpec[] specs)
        {
            if (specs == null) return "specs=null";
            if (specs.Length != NodeIds.Length) return "节点数=" + specs.Length + "（期望 " + NodeIds.Length + "）";
            for (int i = 0; i < specs.Length; i++)
            {
                if (specs[i] == null) return "specs[" + i + "] 是 null";
                if (!string.Equals(specs[i].Id, NodeIds[i], StringComparison.Ordinal))
                    return "specs[" + i + "].Id=" + (specs[i].Id ?? "null") + "（期望 " + NodeIds[i] + "）";
                if (string.IsNullOrEmpty(specs[i].Parent)) return "specs[" + i + "].Parent 为空";
                if (specs[i].IsInstruction) return "specs[" + i + "] 标了 IsInstruction（阶段二没有指令节点）";
                if (string.IsNullOrEmpty(specs[i].NextId)) return "specs[" + i + "].NextId 为空";
            }
            if (!string.Equals(specs[0].NextId, SimonId, StringComparison.Ordinal)) return "提问节点没有指向西蒙";
            if (!string.Equals(specs[1].NextId, RejoinNodeId, StringComparison.Ordinal))
                return "西蒙没有指向原版「我已经决定了。」" + RejoinNodeId + "（实际 " + (specs[1].NextId ?? "null") + "）";
            if (specs[0].Speaker != SpeakerPlayer) return "提问节点不是玩家在说话";
            if (string.IsNullOrEmpty(specs[0].MenuText)) return "提问节点的 MenuText 为空（按钮上没字）";
            if (string.IsNullOrEmpty(specs[0].Text)) return "提问节点的 Text 为空（点下去没有那句提问）";
            if (specs[1].Speaker != SpeakerSimon) return "回答节点不是西蒙在说话";
            if (string.IsNullOrEmpty(specs[1].Text)) return "西蒙那句是空的（cfg [T1Ask] Simon 为空？）";
            if (!string.IsNullOrEmpty(specs[1].MenuText)) return "西蒙节点不该带 MenuText（带 MenuText = 会被当成选项节点）";
            if (specs[0].Text.IndexOf(specs[0].MenuText, StringComparison.Ordinal) < 0)
                return "提问节点的 Text 不含 MenuText（玩家说出来的那句与按钮文案对不上）";
            return null;
        }
    }
}
