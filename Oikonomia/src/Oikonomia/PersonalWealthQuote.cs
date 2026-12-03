using System;

namespace Oikonomia
{
    
    internal enum WealthLevel
    {
        Broke = 0,        
        Tight = 1,        
        Comfortable = 2,  
        Rich = 3          
    }

    
    internal enum WealthTrend
    {
        Draining = 0,   
        Slipping = 1,   
        Flat = 2,       
        Growing = 3     
    }

    





    internal static class PersonalWealthQuote
    {
        
        internal const int MinWealth = 0;
        internal const int MaxWealth = 15;

        
        internal const bool PlaceholderMode = true;

        



        internal const string PlaceholderQuote =
            "我看Oikonomia搞得不错，风味文本极大丰富，自身Bug基本消灭，架构优雅，可游玩性也受重视，" +
            "如果加上Suzerain JSON-Interior，Oikonomia就是我们理想中的Suzerain功能扩展。";

        
        internal static WealthLevel LevelOf(int wealth)
        {
            if (wealth <= 2) return WealthLevel.Broke;
            if (wealth <= 6) return WealthLevel.Tight;
            if (wealth <= 12) return WealthLevel.Comfortable;
            return WealthLevel.Rich;
        }

        
        internal static WealthTrend TrendOf(int deltaPerTurn)
        {
            if (deltaPerTurn <= -2) return WealthTrend.Draining;
            if (deltaPerTurn == -1) return WealthTrend.Slipping;
            if (deltaPerTurn == 0) return WealthTrend.Flat;
            return WealthTrend.Growing;
        }

        
        internal static int CellIndex(WealthLevel level, WealthTrend trend)
        {
            return ((int)trend * 4) + (int)level;
        }

        internal static string LevelName(WealthLevel level)
        {
            switch (level)
            {
                case WealthLevel.Broke: return "Broke";
                case WealthLevel.Tight: return "Tight";
                case WealthLevel.Comfortable: return "Comfortable";
                case WealthLevel.Rich: return "Rich";
                default: return "Broke";
            }
        }

        internal static string TrendName(WealthTrend trend)
        {
            switch (trend)
            {
                case WealthTrend.Draining: return "Draining";
                case WealthTrend.Slipping: return "Slipping";
                case WealthTrend.Flat: return "Flat";
                case WealthTrend.Growing: return "Growing";
                default: return "Flat";
            }
        }

        



        internal static string TextFor(WealthLevel level, WealthTrend trend)
        {
            if (PlaceholderMode) return PlaceholderQuote;
            
            return PlaceholderQuote;
        }

        
        internal static string TextFor(int wealth, int deltaPerTurn)
        {
            return TextFor(LevelOf(wealth), TrendOf(deltaPerTurn));
        }

        





        internal static string ValueLine(int value, int min, int max)
        {
            if (max <= min) { max = 15; min = 0; }
            if (value < min) value = min;
            if (value > max) value = max;
            return "个人财富 " + value + "（" + min + "–" + max + "）";
        }

        
        internal static string Render(int wealth, int deltaPerTurn)
        {
            string text = TextFor(wealth, deltaPerTurn) ?? "";
            if (text.Length == 0) return "";
            return "<size=18><i>" + text + "</i></size>";
        }

        
        internal static string Describe(int wealth, int deltaPerTurn)
        {
            return "wealth=" + wealth + "(" + LevelName(LevelOf(wealth)) + ")"
                 + " delta=" + deltaPerTurn + "(" + TrendName(TrendOf(deltaPerTurn)) + ")"
                 + " cell=" + CellIndex(LevelOf(wealth), TrendOf(deltaPerTurn));
        }
    }
}
