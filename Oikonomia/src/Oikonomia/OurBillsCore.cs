using System;
using System.Text;

namespace Oikonomia
{
    




























    internal static class OurBillsCore
    {
        
        
        

        






        internal const string BillId = "0x010000FF0000B001";

        






        internal const string BillName = "Bill_OI_Placeholder";

        
        internal const string SignVariable = "BaseGame.Bill_OI_Placeholder_Signed";

        
        internal const string VetoVariable = "BaseGame.Bill_OI_Placeholder_Vetoed";

        
        internal static readonly string[] OwnVariables = new string[] { SignVariable, VetoVariable };

        
        
        

        

        internal static string Title => L10n.T("社群沟通和谐法", "Community Communication Harmony Act");
        internal static string HubTitle => L10n.T("社群沟通和谐法", "Community Communication Harmony Act");

        internal static string HubDescription => L10n.T("《社群沟通和谐法》已获大国民议会通过。",
            "The Community Communication Harmony Act has been passed by the Grand National Assembly.");

        

                                internal static string Description =>
            L10n.T("由于大国民议会意识到了沟通困境往往起因于新人总统对于术语的不熟稔，大国民议会特此授权予伊扎大学关于《社群沟通和谐法》的主要起草工作。\n\n",
                   "Since the Grand National Assembly has realised that communication difficulties usually stem from a new president's unfamiliarity with terminology, the Grand National Assembly hereby authorises the University of Iza to take charge of drafting the Community Communication Harmony Act.\n\n")
            + L10n.T("第一条：关于国家、国际组织或国内组织\n康塔纳安全公约应当被简称为CSP；阿卡西亚条约组织应当被简称为ATO；皇家商业交流联盟应当被简称为GRACE；\n增加司法部预算所成立的 反腐败警察 应当简称为ACP；增加内政部预算所成立的 国家秘密警察 应当被简称为SSP；人民自由与正义党应当被简称为PFJP；民族阵线党应当被简称为NFP；统一索德兰党应当被简称为USP；能源保护法简称为EPA；布尔德自由阵线通常被称为BFF。\n\n",
                   "Article 1: On nations, international organisations and domestic organisations\nThe Contanan Security Pact shall be abbreviated CSP; the Arcasian Treaty Organization shall be abbreviated ATO; the Guild of Royal Allies for Commercial Exchange shall be abbreviated GRACE;\nthe Anti-Corruption Police, established by increasing the Ministry of Justice budget, shall be abbreviated ACP; the Secret State Police, established by increasing the Ministry of Interior budget, shall be abbreviated SSP; the People's Freedom and Justice Party shall be abbreviated PFJP; the National Front Party shall be abbreviated NFP; the United Sordland Party shall be abbreviated USP; the Energy Protection Act shall be abbreviated EPA; the Bludish Freedom Front is usually called BFF.\n\n")
            + L10n.T("第二条：关于索德兰政治人物\n凯萨罗·基宾纳通常被称为KK；维克托·斯莫拉克通常被称为大佐；伊奥塞夫·兰萨通常被称为卤蛋；莉亚斯·格拉夫通常被称为牢莉；莱姆斯·霍尔斯特隆通常被称为铁墙；伯纳德·切尔克斯通常被称为诗人。\n\n",
                   "Article 2: On Sordish politicians\nKesaro Kibener is usually called KK; Wiktor Smolak is usually called the Colonel; Iosef Lancea is usually called Braised Egg; Lileas Graf is usually called Jailbird Li; Remus Holstron is usually called Iron Wall; Bernard Circas is usually called the Poet.\n\n")
            + L10n.T("第三条：关于联合行动\n在大佐提出“捕熊行动”时，无其他操作直接同意被称为全捕熊；选择“谈谈索德兰贡献”后或大佐挽留后同意被称为半捕熊。\n\n",
                   "Article 3: On joint operations\nWhen the Colonel proposes Operation Bear Trap, agreeing without any other action is called a Full Bear Trap; agreeing after choosing 'Talk about Sordland's contribution', or after the Colonel tries to keep you back, is called a Half Bear Trap.\n\n")
            + L10n.T("第四条：关于外交策略\n在未进行全捕熊的情况下，在记者采访中通过选择合适的选项，导致伦堡被踢出梅尔科帕经济合作组织的这种情况，这被称为第一次制裁；\n在国际联盟中揭露伦堡资助BFF，或揭露伦堡正在制造核武器，导致伦堡被国联制裁，这被称为第二次制裁；若两次制裁全部达成，则被称为双制裁。\n\n",
                   "Article 4: On foreign policy\nWhen no Full Bear Trap has been carried out, getting Rumburg thrown out of the Organization for Merkopan Economic Development by picking the right options in the journalist interview is called the First Sanction;\nexposing in the Alliance of Nations that Rumburg funds the BFF, or that Rumburg is building nuclear weapons, so that Rumburg is sanctioned by the Alliance, is called the Second Sanction; achieving both sanctions is called a Double Sanction.\n\n")
            + L10n.T("第五条：关于外国统治者与第二条补充\n帕特里西奥·阿尔瓦雷斯通常被称为酒鬼；约尔加·阿兹马尔通常被称为最高智者或智者；阿克塞尔·莱因哈特通常被称为大公；埃默里希·黑格尔通常被称为老黑或牢黑，罗穆斯·托拉斯通常被称为牢罗\n在讨论索德兰时，“小马”指马塞尔·科龙蒂，反之则指“马努斯·萨宗”。\n\n",
                   "Article 5: On foreign rulers, and a supplement to Article 2\nPatricio Alvarez is usually called the Drunkard; Jorga Azmal is usually called the Highest Wise One, or the Wise One; Axel Reinhart is usually called the Grand Duke; Emmerich Hegel is usually called Old Hei or Jailbird Hei; Romus Toras is usually called Jailbird Ro\nWhen Sordland is being discussed, 'Little Ma' means Marcel Koronti; otherwise it means Manus Sazon.\n\n")
            + L10n.T("第六条：关于索德兰宪法\n索德兰的1929宪法中，第六条规定，所有索德兰公民在法律面前被视为索德。第七条则规定索德（索德兰公民）人人平等。游戏中对这两条宪法的改革被称为67改，哦对了，sixseven！\n\n",
                   "Article 6: On the Sordish Constitution\nIn Sordland's 1929 Constitution, Article 6 provides that every Sordish citizen is regarded as a Sord before the law. Article 7 provides that Sords (Sordish citizens) are all equal. Reforming these two articles in the game is called the 67 reform -- oh, and sixseven!\n\n")
            + L10n.T("第七条：关于六七改\n在第六回合在讨论特区的会议上，主动选择要改革宪法的情况下，所进行的对第六条和第七条加以改动的行为被称为主动67改；\n或者在未全捕熊，并未签署《统一语言法》和《宗教和谐法》的情况下，并在胜利日加入PFJP的声明，在后续曼松·莱克与菲特·埃贾尔来访时，以改革67条换取BFF情报的情况下改革67条的行为被称为被动67改；\n除此之外，主动67改后也可以被动67改。\n\n",
                   "Article 7: On the 67 reform\nHolding the special-region meeting on Turn 6 and actively choosing to reform the Constitution, thereby amending Articles 6 and 7, is called the Active 67 Reform;\nor, without a Full Bear Trap and without signing the Unified Education Language Act and the Religious Harmony Bill, joining the PFJP statement on Victory Day and then, when Mansoun Leke and Fetih Ejall visit later, reforming Article 67 in exchange for BFF intelligence, is called the Passive 67 Reform;\napart from that, the Passive 67 Reform can also come after the Active 67 Reform.\n\n")
            + L10n.T("第八条：关于国有化或私有化\n少数 国有化OR私有化 被称为一格 国有化OR私有化 ；多数 国有化OR私有化 被称为两格 国有化OR私有化 ；完全 国有化OR私有化被称为三格 国有化OR私有化 ；当格数超过三时，通常指两家企业被国有化OR私有化的格数加和值。\n\n",
                   "Article 8: On nationalisation or privatisation\nA few nationalise-or-privatise items are called one check of nationalise-or-privatise; most are called two checks; a full nationalise-or-privatise is called three checks; when the count exceeds three, it usually means the combined checks of two companies being nationalised or privatised.\n\n")
            + L10n.T("第九条：关于动乱\n大健身指由于民意过低（低于-5）而导致的全国起义；小健身指的是由于民意过低（介于0到-5间，高于全国起义的所需阈值）而导致的全国和平抗议；大坝事件指在布尔德民意（BO）极低（BO≤-12，布朗或副总督作为总督时，BO≤-10）且未直辖的情况下所发生的布尔德人起义。\n\n",
                   "Article 9: On unrest\nThe Great Workout means the nationwide uprising caused by very low public opinion (below -5); the Little Workout means the nationwide peaceful protests caused by low public opinion (between 0 and -5, above the threshold needed for the nationwide uprising); the Dam Incident means the Bludish uprising that occurs when Bludish opinion (BO) is extremely low (BO <= -12, or BO <= -10 when Bron or the Deputy Governor governs) and the region is not under direct rule.\n\n")
            + L10n.T("第十条：其他术语补充\n通常称经济发展程度为ED，称公众舆论（民意）为PO，布尔德舆论（布尔德民意）为BO。",
                   "Article 10: Other terms\nEconomic development is usually called ED, public opinion is called PO, and Bludish opinion is called BO.");

        








        internal const string SignVariables =
            SignVariable + " = true;\n" +
            "BaseGame.SignedBillCount += 1;";

        internal const string VetoVariables =
            VetoVariable + " = true;\n" +
            "BaseGame.VetoedBillCount += 1;";

        
        internal const string AssignedToken = "Sordland_City_Holsord";

        
        internal const string Path = "Sordland/Bills";

        
        internal const string IsVetoDisabledCondition = "BaseGame.Policy_Law_Veto_Removed == true";

        
        
        

        









        internal static string BuildEntries()
        {
            var sb = new StringBuilder(1600);
            sb.Append('{');
            sb.Append("\"Id\":\"").Append(BillId).Append("\",");
            sb.Append("\"IsWIP\":false,");
            sb.Append("\"Notes\":\"\",");
            sb.Append("\"StoryPacks\":[\"StoryPack_Main\"],");
            sb.Append("\"BillProperties\":{");
            sb.Append("\"Title\":\"").Append(Esc(Title)).Append("\",");
            sb.Append("\"HubTitle\":\"").Append(Esc(HubTitle)).Append("\",");
            sb.Append("\"Description\":\"").Append(Esc(Description)).Append("\",");
            sb.Append("\"SignVariables\":\"").Append(Esc(SignVariables)).Append("\",");
            sb.Append("\"VetoVariables\":\"").Append(Esc(VetoVariables)).Append("\",");
            sb.Append("\"HubDescription\":\"").Append(Esc(HubDescription)).Append("\",");
            sb.Append("\"IsVetoDisabledCondition\":\"").Append(Esc(IsVetoDisabledCondition)).Append("\"");
            sb.Append("},");
            sb.Append("\"NameInDatabase\":\"").Append(Esc(BillName)).Append("\",");
            sb.Append("\"TagsProperties\":{\"Tags\":\"\"},");
            sb.Append("\"AssignedTokenProperties\":{\"AssignedToken\":\"").Append(Esc(AssignedToken)).Append("\"},");
            sb.Append("\"StoryFragmentProperties\":{");
            sb.Append("\"IsDone\":false,");
            sb.Append("\"StoryFragmentCondition\":\"\",");
            sb.Append("\"OnStoryFragmentEndInstruction\":\"\",");
            sb.Append("\"OnStoryFragmentBeginInstruction\":\"\"");
            sb.Append("},");
            sb.Append("\"Path\":\"").Append(Esc(Path)).Append("\"");
            sb.Append('}');
            return sb.ToString();
        }

        
        internal static readonly string[] TopLevelKeys = new string[]
        {
            "Id", "IsWIP", "Notes", "StoryPacks", "BillProperties", "NameInDatabase",
            "TagsProperties", "AssignedTokenProperties", "StoryFragmentProperties", "Path"
        };

        
        internal static readonly string[] BillPropertyKeys = new string[]
        {
            "Title", "HubTitle", "Description", "SignVariables", "VetoVariables",
            "HubDescription", "IsVetoDisabledCondition"
        };

        
        internal static readonly string[] StoryFragmentPropertyKeys = new string[]
        {
            "IsDone", "StoryFragmentCondition", "OnStoryFragmentEndInstruction", "OnStoryFragmentBeginInstruction"
        };

        
        
        

        






















        internal static bool ShouldEnable(int turnNo, int stepNo, int cfgTurnNo, int cfgStepNo)
        {
            if (turnNo <= 0 || stepNo <= 0) return false;      
            if (cfgTurnNo > 0 && turnNo != cfgTurnNo) return false;
            if (cfgStepNo > 0 && stepNo != cfgStepNo) return false;
            return true;
        }

        
        
        

        

















        internal sealed class EnableGate
        {
            private string _lastKey;
            private int _lastVarsLoad = -1;

            



            internal bool ShouldAct(int turnNo, int stepNo, int cfgTurnNo, int cfgStepNo, int loadId)
            {
                if (!ShouldEnable(turnNo, stepNo, cfgTurnNo, cfgStepNo)) return false;
                string key = turnNo + "|" + stepNo + "|L" + loadId;
                if (string.Equals(_lastKey, key, StringComparison.Ordinal)) return false;
                _lastKey = key;
                return true;
            }

            




            internal bool VarsNeedRefresh(int loadId)
            {
                if (loadId == _lastVarsLoad) return false;
                _lastVarsLoad = loadId;
                return true;
            }

            
            internal string LastKey { get { return _lastKey; } }
        }

        




        internal static string EnableLine(int turnNo, int stepNo, int cfgTurnNo, int cfgStepNo,
                                          bool cfgOn, bool addToStepOk, string why)
        {
            var sb = new StringBuilder();
            sb.Append("[OI][bills][enable] turn=").Append(turnNo)
              .Append(" step=").Append(stepNo)
              .Append(" ｜ cfg[Enabled]=").Append(cfgOn ? "true" : "false")
              .Append(" TurnNo=").Append(cfgTurnNo)
              .Append(" StepNo=").Append(cfgStepNo);
            if (!cfgOn)
            {
                sb.Append(" ⇒ 未使能（cfg 关闭）");
                return sb.ToString();
            }
            if (!ShouldEnable(turnNo, stepNo, cfgTurnNo, cfgStepNo))
            {
                sb.Append(" ⇒ 未使能（不是目标回合/步，或还没进游戏）");
                return sb.ToString();
            }
            sb.Append(" ⇒ 命中 ⇒ AddToCurrentStep(\"").Append(BillName).Append("\") ")
              .Append(addToStepOk ? "已调用 ✓" : "调用失败 ✘");
            if (!addToStepOk && !string.IsNullOrEmpty(why)) sb.Append("：").Append(why);
            return sb.ToString();
        }

        
        
        

        internal static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length + 16);
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }

    























    internal static class Il2CppListScan
    {
        
        internal static System.Reflection.MethodInfo IntIndexer(object list)
        {
            if (list == null) return null;
            try
            {
                var t = list.GetType();
                var m = t.GetMethod("get_Item",
                    System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.NonPublic,
                    null, new[] { typeof(int) }, null);
                if (m != null) return m;
                foreach (var cand in t.GetMethods(System.Reflection.BindingFlags.Instance
                                                   | System.Reflection.BindingFlags.Public
                                                   | System.Reflection.BindingFlags.NonPublic))
                {
                    if (cand == null || cand.Name != "get_Item") continue;
                    var ps = cand.GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == typeof(int)) return cand;
                }
            }
            catch { }
            return null;
        }

        
        internal static int Count(object list)
        {
            if (list == null) return -1;
            try
            {
                var p = list.GetType().GetProperty("Count");
                if (p != null)
                {
                    var v = p.GetValue(list, null);
                    if (v != null)
                    {
                        try { return Convert.ToInt32(v); } catch { }
                        try { return int.Parse(v.ToString()); } catch { }
                    }
                }
            }
            catch { }
            try
            {
                var c = list as System.Collections.ICollection;
                if (c != null) return c.Count;
            }
            catch { }
            return -1;
        }

        




        internal static System.Collections.Generic.List<object> Items(object list)
        {
            if (list == null) return null;
            var idx = IntIndexer(list);
            int n = idx == null ? -1 : Count(list);
            if (idx != null && n >= 0)
            {
                var o = new System.Collections.Generic.List<object>(n);
                for (int i = 0; i < n; i++)
                {
                    object v = null;
                    try { v = idx.Invoke(list, new object[] { i }); } catch { }
                    o.Add(v);
                }
                return o;
            }
            try
            {
                var en = list as System.Collections.IEnumerable;
                if (en != null)
                {
                    var o2 = new System.Collections.Generic.List<object>();
                    foreach (var it in en) o2.Add(it);
                    return o2;
                }
            }
            catch { }
            return null;
        }
    }
}
