















































using System;
using System.Collections.Generic;

namespace Oikonomia
{
    
    internal enum AgardVerdict { Unknown = 0, Absent = 1, Present = 2 }

    
    internal sealed class GateInputs
    {
        
        public bool Enabled;
        
        public string Force = "auto";
        
        public bool ProbeOk;
        
        public string ProbeDetail = "";
        
        public bool FilePlaneHit;
        
        public string FilePlaneWhat = "";
        
        public bool DataPlaneHit;
        
        public string DataPlaneWhat = "";
        
        public bool YieldEnabled = true;
    }

    
    internal sealed class GateDecision
    {
        public bool Allowed;            
        public AgardVerdict Verdict;    
        public string ReasonKey;        
        public string Line;             
    }

    
    internal static class RegionEDGateCore
    {
        internal const string LogTag = "[OI][regionED][gate]";

        





        internal static readonly string[] DataPlaneProbeNames =
        {
            "Agard_RumburgEthnicIssue",
            
            
            "Agard_RummlandDome_RegionalEconomy",
            "Locations_Cities_Dome",
            "Locations_Cities_StAthel",
            "Locations_Cities_Merritown",
            "Locations_Regions_Dome",
            "Sordland_City_Merritown",
        };

        

















        internal static string[] YieldProbeNamesFor(string table)
        {
            switch (table)
            {
                case "SituationData":
                    return new[] { "Economy_Rummland_WarDevastation", "Economy_Dome_OilWellsIdle" };
                case "PolicyData":
                    return new[] { "Economy_RegionalInvestment_Rummland", "Economy_RegionalInvestment_Dome" };
                case "JournalEntryData":
                    return new[] { "Turn11_Reconstruction_Rummland", "Turn11_Reconstruction_Dome" };
                case "DecisionData":
                    return new[] { "Turn11_Decision_RummlandDomeReconstruction", "Turn11_Decision_RummlandReconstruction" };
                case "ConditionalInstructionData":
                    
                    
                    
                    
                    return new[] { "BaseGame.Agard_RummlandDomeEconomyInit == false" };
                default:
                    return new string[0];
            }
        }

        
        internal static string YieldHit(string table, string tableJson)
        {
            if (string.IsNullOrEmpty(table) || string.IsNullOrEmpty(tableJson)) return null;
            var names = YieldProbeNamesFor(table);
            for (int i = 0; i < names.Length; i++)
                if (tableJson.IndexOf(names[i], StringComparison.Ordinal) >= 0) return names[i];
            return null;
        }

        
        internal static string DataPlaneHitIn(string tableJson)
        {
            if (string.IsNullOrEmpty(tableJson)) return null;
            for (int i = 0; i < DataPlaneProbeNames.Length; i++)
                if (tableJson.IndexOf(DataPlaneProbeNames[i], StringComparison.Ordinal) >= 0)
                    return DataPlaneProbeNames[i];
            return null;
        }

        
        
        
        
        
        
        
        


        
        internal static string NormalizeForce(string force)
        {
            if (string.IsNullOrEmpty(force)) return "auto";
            var v = force.Trim();
            if (string.Equals(v, "on", StringComparison.OrdinalIgnoreCase)) return "on";
            if (string.Equals(v, "off", StringComparison.OrdinalIgnoreCase)) return "off";
            return "auto";
        }

        



        internal static GateDecision Decide(GateInputs x)
        {
            if (x == null) x = new GateInputs();
            var d = new GateDecision();

            
            if (!x.Enabled)
            {
                d.Allowed = false;
                d.Verdict = AgardVerdict.Unknown;      
                d.ReasonKey = "disabled-by-cfg";
                d.Line = LogTag + " 总开关 [RegionED] Enabled=false ⇒ 整套不注入（闸门未判）";
                return d;
            }

            
            string force = NormalizeForce(x.Force);
            if (force == "on")
            {
                d.Allowed = true;
                d.Verdict = AgardVerdict.Present;
                d.ReasonKey = "force-on";
                d.Line = LogTag + " 联动闸门：AGARD 在场=Yes（人工强制 [RegionED] Force=on）｜Enabled=true ⇒ 解锁";
                return d;
            }
            if (force == "off")
            {
                d.Allowed = false;
                d.Verdict = AgardVerdict.Absent;
                d.ReasonKey = "force-off";
                d.Line = LogTag + " 联动闸门：AGARD 在场=No（人工否决 [RegionED] Force=off）"
                          + "｜Enabled=true 但不用 ⇒ 整套不注入（A/B 对照用）";
                return d;
            }

            
            if (x.FilePlaneHit)
            {
                d.Allowed = true;
                d.Verdict = AgardVerdict.Present;
                d.ReasonKey = "file-plane";
                d.Line = LogTag + " 联动闸门：AGARD 在场=Yes ｜证据=文件面 " + x.FilePlaneWhat
                          + "｜Enabled=true ⇒ 解锁";
                return d;
            }
            if (x.DataPlaneHit)
            {
                d.Allowed = true;
                d.Verdict = AgardVerdict.Present;
                d.ReasonKey = "data-plane";
                d.Line = LogTag + " 联动闸门：AGARD 在场=Yes ｜证据=**数据面兜底** " + x.DataPlaneWhat
                          + "（文件面没命中；覆盖「他们把插件目录改名/换安装形态」）｜Enabled=true ⇒ 解锁";
                return d;
            }
            if (x.ProbeOk)
            {
                d.Allowed = false;
                d.Verdict = AgardVerdict.Absent;
                d.ReasonKey = "absent";
                d.Line = LogTag + " 联动闸门：AGARD 在场=No ｜证据=" + (string.IsNullOrEmpty(x.ProbeDetail) ? "文件面未命中" : x.ProbeDetail)
                          + " 且数据面无命中 ⇒ 整套不注入（**零注入，这是预期**，不是错误；"
                          + "要人工验证请设 [RegionED] Force=on）";
                return d;
            }

            
            d.Allowed = false;
            d.Verdict = AgardVerdict.Unknown;
            d.ReasonKey = "unknown-absent";
            d.Line = LogTag + " 联动闸门：AGARD 在场=Unknown（" + (string.IsNullOrEmpty(x.ProbeDetail) ? "探针没跑成" : x.ProbeDetail)
                      + "）⇒ **按不在场**（fail-closed）｜需要人工验证请设 [RegionED] Force=on";
            return d;
        }
    }
    




    internal sealed class RegionEDGateState
    {
        
        public GateInputs Inputs = new GateInputs();

        private GateDecision _decision;
        private string _lastTakenKey;          
        private string _dataPlaneWhat;         

        
        internal string DataPlaneWhat { get { return _dataPlaneWhat ?? ""; } }

        



        internal bool NoteDataPlane(string table, string tableJson)
        {
            if (!string.IsNullOrEmpty(_dataPlaneWhat)) return false;
            string hit = RegionEDGateCore.DataPlaneHitIn(tableJson);
            if (hit == null) return false;
            _dataPlaneWhat = table + ":" + hit;
            Inputs.DataPlaneHit = true;
            Inputs.DataPlaneWhat = _dataPlaneWhat;
            _decision = null;                  
            _lastTakenKey = null;              
            return true;
        }

        
        internal GateDecision Evaluate()
        {
            if (_decision != null) return _decision;
            var x = Inputs ?? (Inputs = new GateInputs());
            x.DataPlaneHit = !string.IsNullOrEmpty(_dataPlaneWhat);
            x.DataPlaneWhat = _dataPlaneWhat ?? "";
            _decision = RegionEDGateCore.Decide(x);
            return _decision;
        }

        
        internal bool Allowed
        {
            get { var d = Evaluate(); return d != null && d.Allowed; }
        }

        



        internal string TakeLogLine()
        {
            var d = Evaluate();
            if (d == null || string.IsNullOrEmpty(d.Line)) return null;
            if (string.Equals(_lastTakenKey, d.ReasonKey, StringComparison.Ordinal)) return null;
            _lastTakenKey = d.ReasonKey;
            return d.Line;
        }

        








        internal bool PayloadBlocked(string table, string tableJson)
        {
            NoteDataPlane(table, tableJson);
            var x = Inputs ?? (Inputs = new GateInputs());
            if (!x.Enabled) return true;
            if (!Allowed) return true;
            return ShouldYield(table, tableJson, x.YieldEnabled);
        }

        
        internal static bool ShouldYield(string table, string tableJson, bool yieldEnabled)
        {
            if (!yieldEnabled) return false;
            return RegionEDGateCore.YieldHit(table, tableJson) != null;
        }
    }

}
