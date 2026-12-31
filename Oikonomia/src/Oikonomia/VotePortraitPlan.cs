using System;
using System.Globalization;

namespace Oikonomia
{
    











































    internal static class VotePortraitPlan
    {
        
        
        
        
        internal static readonly string[] JudgeNames = new string[]
        {
            "Orso Hawker",      
            "Heron Garaci",     
            "Isabel Edmonds",   
            "Nia Morgna",       
        };
        



        internal static readonly string[] AssetTokens = new string[]
        {
            "c_orso", "c_heron", "c_isabel", "c_nia",
        };
        
        internal const int BlocCount = 4;
        





        internal const string CodexEntriesFolder = "Codex Entries/";
        
        internal const string PngSuffix = ".png";

        
        internal static string JudgeName(int bloc)
        {
            if (bloc < 0 || bloc >= JudgeNames.Length) return null;
            return JudgeNames[bloc];
        }

        
        internal static string Token(int bloc)
        {
            if (bloc < 0 || bloc >= AssetTokens.Length) return null;
            return AssetTokens[bloc];
        }

        




        internal static string ImagePath(int bloc)
        {
            string tok = Token(bloc);
            if (tok == null) return null;
            return CodexEntriesFolder + tok;
        }

        
        
        
        
        internal const int ModeLoadAsset = 0;
        
        internal const int ModeAtAddress = 1;

        











        internal const int CandidateCount = 4;

        
        internal static string CandidatePath(int bloc, int cand)
        {
            string tok = Token(bloc);
            if (tok == null) return null;
            switch (cand)
            {
                case 0: return CodexEntriesFolder + tok;              
                case 1: return tok;                                    
                case 2: return tok + PngSuffix;                        
                case 3: return CodexEntriesFolder + tok + PngSuffix;   
                default: return null;
            }
        }

        
        internal static int CandidateMode(int bloc, int cand)
        {
            if (Token(bloc) == null) return -1;
            switch (cand)
            {
                case 0: return ModeLoadAsset;
                case 1: return ModeLoadAsset;
                case 2: return ModeAtAddress;
                case 3: return ModeAtAddress;
                default: return -1;
            }
        }

        
        internal static string CandidateLabel(int bloc, int cand)
        {
            string p = CandidatePath(bloc, cand);
            if (p == null) return "(越界)";
            int m = CandidateMode(bloc, cand);
            if (m == ModeAtAddress) return "LoadAssetAtAddress(\"" + p + "\")";
            if (m == ModeLoadAsset) return "LoadAsset(\"" + p + "\", FileExtension.PNG)";
            return "(未知形态 " + m + ")";
        }

        
        
        
        
        internal const int SrcRuntime = 0;
        
        internal const int SrcEmbedded = 1;
        
        internal const int SrcSymbol = 2;

        




        internal static int Pick(bool usePortraits, bool runtimeOk, bool embeddedOk)
        {
            if (!usePortraits) return SrcSymbol;
            if (runtimeOk) return SrcRuntime;
            if (embeddedOk) return SrcEmbedded;
            return SrcSymbol;
        }

        
        internal static string SourceName(int src)
        {
            switch (src)
            {
                case SrcRuntime: return "运行时";
                case SrcEmbedded: return "嵌入原版";
                case SrcSymbol: return "符号";
                default: return "?(=" + src.ToString(CultureInfo.InvariantCulture) + ")";
            }
        }

        
        internal static bool IsRealPortrait(int src)
        {
            return src == SrcRuntime || src == SrcEmbedded;
        }

        
        
        
        internal static string SelfCheck()
        {
            var errs = new System.Collections.Generic.List<string>();

            
            if (JudgeNames.Length != BlocCount) errs.Add("JudgeNames 个数=" + JudgeNames.Length + "（应为 " + BlocCount + "）");
            if (AssetTokens.Length != BlocCount) errs.Add("AssetTokens 个数=" + AssetTokens.Length + "（应为 " + BlocCount + "）");
            int blocCount = BlocCount;   
            if (blocCount != VoteModelPlan.CourtBloc4Count)
                errs.Add("仓数 " + blocCount + " ≠ VoteModelPlan.CourtBloc4Count " + VoteModelPlan.CourtBloc4Count);
            for (int i = 0; i < BlocCount; i++)
            {
                if (string.IsNullOrEmpty(JudgeNames[i])) errs.Add("第 " + i + " 位法官名为空");
                if (string.IsNullOrEmpty(AssetTokens[i])) errs.Add("第 " + i + " 个 token 为空");
                for (int j = i + 1; j < BlocCount; j++)
                    if (AssetTokens[i] == AssetTokens[j]) errs.Add("token 重复：" + AssetTokens[i]);
                if (!AssetTokens[i].StartsWith("c_", StringComparison.Ordinal))
                    errs.Add("第 " + i + " 个 token 不以 c_ 开头（实测 catalog 里 4 个都是 c_*）：" + AssetTokens[i]);
                
                
                
                
                
                int sp = JudgeNames[i].IndexOf(' ');
                string given = sp >= 0 ? JudgeNames[i].Substring(0, sp) : JudgeNames[i];
                if (given.Length > 0 && AssetTokens[i].IndexOf(given, StringComparison.OrdinalIgnoreCase) < 0)
                    errs.Add("第 " + i + " 仓的 token(" + AssetTokens[i] + ") 与法官教名(" + given + ") 对不上");
            }

            
            for (int i = 0; i < BlocCount; i++)
            {
                int candCount = CandidateCount;   
                if (candCount != 4) errs.Add("CandidateCount 应为 4（实际 " + candCount + "）");
                
                
                if (CandidatePath(i, 0) != CodexEntriesFolder + AssetTokens[i])
                    errs.Add("第 " + i + " 仓第 0 条候选不是 Codex Entries/<token>（" + CandidatePath(i, 0) + "）");
                if (CandidateMode(i, 0) != ModeLoadAsset) errs.Add("第 0 条候选的形态应为 LoadAsset");
                if (ImagePath(i) != CodexEntriesFolder + AssetTokens[i])
                    errs.Add("第 " + i + " 仓的 ImagePath 不是 Codex Entries/<token>（" + ImagePath(i) + "）");
                if (ImagePath(i) != CandidatePath(i, 0))
                    errs.Add("第 " + i + " 仓的 ImagePath 与第 0 条候选不一致（ImagePath 是游戏数据里的那个串）");
                if (ImagePath(-1) != null || ImagePath(BlocCount) != null)
                    errs.Add("越界的 ImagePath 应返回 null");
                if (CandidatePath(i, 1) != AssetTokens[i])
                    errs.Add("第 " + i + " 仓第 1 条候选不是平坦 token（" + CandidatePath(i, 1) + "）");
                if (CandidateMode(i, 1) != ModeLoadAsset) errs.Add("第 1 条候选的形态应为 LoadAsset");
                if (CandidatePath(i, 2) != AssetTokens[i] + PngSuffix)
                    errs.Add("第 " + i + " 仓第 2 条候选不是 <token>.png（" + CandidatePath(i, 2) + "）");
                if (CandidateMode(i, 2) != ModeAtAddress) errs.Add("第 2 条候选的形态应为 LoadAssetAtAddress");
                if (CandidatePath(i, 3) != CodexEntriesFolder + AssetTokens[i] + PngSuffix)
                    errs.Add("第 " + i + " 仓第 3 条候选不是 Codex Entries/<token>.png（" + CandidatePath(i, 3) + "）");
                if (CandidateMode(i, 3) != ModeAtAddress) errs.Add("第 3 条候选的形态应为 LoadAssetAtAddress");
                if (CandidatePath(i, -1) != null || CandidatePath(i, CandidateCount) != null)
                    errs.Add("越界的候选应返回 null");
                if (CandidateMode(i, -1) != -1 || CandidateMode(i, CandidateCount) != -1)
                    errs.Add("越界的候选形态应返回 -1");
                if (JudgeName(i) == null || Token(i) == null) errs.Add("越界的 JudgeName/Token 应返回 null");
                
                
                string folder = CodexEntriesFolder;   
                if (folder != "Codex Entries/")
                    errs.Add("目录名应为实测的 Codex Entries/（实际 " + folder + "）");
                if (folder == "Portraits/")
                    errs.Add("目录名不能是 2.17.70 那条错的 Portraits/");
            }
            
            for (int i = 0; i < BlocCount; i++)
                for (int j = i + 1; j < BlocCount; j++)
                    for (int c = 0; c < CandidateCount; c++)
                        if (CandidatePath(i, c) == CandidatePath(j, c))
                            errs.Add("第 " + i + " 与第 " + j + " 仓第 " + c + " 条候选撞名（" + CandidatePath(i, c) + "）");

            
            if (Pick(false, true, true) != SrcSymbol) errs.Add("use=false 时应直接走符号");
            if (Pick(false, false, false) != SrcSymbol) errs.Add("use=false + 都没图 时应走符号");
            if (Pick(true, true, true) != SrcRuntime) errs.Add("use=true + 运行时可用 应走运行时（优先级最高）");
            if (Pick(true, true, false) != SrcRuntime) errs.Add("use=true + 只有运行时可用 应走运行时");
            if (Pick(true, false, true) != SrcEmbedded) errs.Add("use=true + 运行时不可用 应落到嵌入原版");
            if (Pick(true, false, false) != SrcSymbol) errs.Add("use=true + 两级都不可用 应落回符号");

            
            if (SourceName(SrcRuntime) != "运行时") errs.Add("SourceName(SrcRuntime) 文案错");
            if (SourceName(SrcEmbedded) != "嵌入原版") errs.Add("SourceName(SrcEmbedded) 文案错");
            if (SourceName(SrcSymbol) != "符号") errs.Add("SourceName(SrcSymbol) 文案错");
            if (!IsRealPortrait(SrcRuntime) || !IsRealPortrait(SrcEmbedded) || IsRealPortrait(SrcSymbol))
                errs.Add("IsRealPortrait 判错（真立绘 = 运行时/嵌入原版；符号不算）");

            
            bool useCourtPortraits = VoteArt2Plan.UseCourtPortraits;   
            if (!useCourtPortraits) errs.Add("VoteArt2Plan.UseCourtPortraits 应为 true（2.17.70 起）");

            
            for (int i = 0; i < BlocCount; i++)
            {
                string r = VoteArt2Plan.CourtPortraitRes(i);
                if (r != "vote_court_portrait_" + i.ToString(CultureInfo.InvariantCulture) + ".png")
                    errs.Add("第 " + i + " 仓的嵌入立绘资源名不是 vote_court_portrait_" + i + ".png（" + r + "）");
                if (r == VoteArt2Plan.CourtIconRes(i)) errs.Add("第 " + i + " 仓的立绘资源名与符号资源名撞了");
            }

            return errs.Count == 0 ? null : string.Join(" ; ", errs.ToArray());
        }
    }
}
