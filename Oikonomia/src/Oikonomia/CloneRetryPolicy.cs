using System;

namespace Oikonomia
{
    

































    internal static class CloneRetryPolicy
    {
        
        
        
        internal enum FailPoint
        {
            
            PanelsInstanceNull = 0,

            
            OurDataMissing = 1,

            

            TemplatePanelNull = 2,

            
            TemplateGoNull = 3,

            
            TemplateNotComponent = 4,

            

            CloneComponentNull = 5,

            
            SetupMethodMissing = 6,

            
            Threw = 7,

            






            SetupNotShown = 8,
        }

        
        internal enum FailKind
        {
            
            Transient = 0,

            
            Permanent = 1,
        }

        
        internal enum FailAction
        {
            
            Retry = 0,

            

            StopAutoRetry = 1,

            
            Permanent = 2,
        }

        








        internal const int RetryBudgetAttempts = 600;

        





        internal static bool ElapsedIsLogOnly(int streak, FailPoint point)
        {
            
            var a = Decide(point, streak, 0f);
            var b = Decide(point, streak, 1e6f);
            return a == b;
        }

        





        internal const int LogEvery = 300;

        
        
        

        
        internal static FailKind Classify(FailPoint point)
        {
            switch (point)
            {
                
                case FailPoint.TemplateGoNull:
                case FailPoint.TemplateNotComponent:
                case FailPoint.SetupMethodMissing:
                    return FailKind.Permanent;

                
                case FailPoint.PanelsInstanceNull:
                case FailPoint.OurDataMissing:
                case FailPoint.TemplatePanelNull:
                case FailPoint.CloneComponentNull:
                case FailPoint.Threw:
                case FailPoint.SetupNotShown:
                    return FailKind.Transient;

                default:
                    
                    
                    return FailKind.Transient;
            }
        }

        

        internal static int BudgetAttempts(FailPoint point)
        {
            if (point == FailPoint.SetupNotShown) return 1;
            return RetryBudgetAttempts;
        }

        
        internal static bool BudgetExhausted(int streak, float elapsedSeconds)
        {
            
            
            return BudgetExhausted(streak, elapsedSeconds, RetryBudgetAttempts);
        }

        
        internal static bool BudgetExhausted(int streak, float elapsedSeconds, int attemptsBudget)
        {
            if (streak >= attemptsBudget) return true;
            return false;
        }

        







        internal static FailAction Decide(FailPoint point, int streak, float elapsedSeconds)
        {
            if (Classify(point) == FailKind.Permanent) return FailAction.Permanent;
            if (BudgetExhausted(streak, elapsedSeconds, BudgetAttempts(point))) return FailAction.StopAutoRetry;
            return FailAction.Retry;
        }

        





        internal static bool ShouldLog(int streak, int lastLoggedStreak, bool reasonChanged)
        {
            if (streak <= 1) return true;
            if (reasonChanged) return true;
            if (lastLoggedStreak > streak) return true;              
            if (streak - lastLoggedStreak >= LogEvery) return true;
            return false;
        }

        
        
        

        
        internal static string Name(FailPoint point)
        {
            switch (point)
            {
                case FailPoint.PanelsInstanceNull: return "Panels.Instance 未就绪";
                case FailPoint.OurDataMissing: return "面板数据未装载";
                case FailPoint.TemplatePanelNull: return "模板面板取不到";
                case FailPoint.TemplateGoNull: return "模板 gameObject 为空";
                case FailPoint.TemplateNotComponent: return "模板不是 Component";
                case FailPoint.CloneComponentNull: return "克隆未取到面板组件";
                case FailPoint.SetupMethodMissing: return "面板类型无 Setup";
                case FailPoint.Threw: return "克隆过程抛异常";
                case FailPoint.SetupNotShown: return "Setup 后仍未显示";
                default: return "未登记的失败点";
            }
        }

        
        internal static string KindText(FailKind kind)
        {
            return kind == FailKind.Permanent ? "永久" : "暂时";
        }

        
        internal static string ActionText(FailAction action)
        {
            switch (action)
            {
                case FailAction.Permanent: return "永久（不再重试）";
                case FailAction.StopAutoRetry: return "暂时但已耗尽预算（只停自动重试）";
                default: return "暂时（保留重试）";
            }
        }
    }
}
