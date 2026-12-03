






























using System;

namespace Oikonomia
{
    


    internal enum T1CommitVerdict
    {
        
        Commit = 0,

        
        AlreadyCommitted = 1,

        



        PlayerNeverChose = 2,
    }

    


    internal static class T1PersistGuard
    {
        










        internal static T1CommitVerdict Decide(bool playerChoseOurs, bool alreadyCommitted)
        {
            
            
            if (alreadyCommitted) return T1CommitVerdict.AlreadyCommitted;
            if (!playerChoseOurs) return T1CommitVerdict.PlayerNeverChose;
            return T1CommitVerdict.Commit;
        }

        
        internal static bool ShouldCommit(T1CommitVerdict verdict)
        {
            return verdict == T1CommitVerdict.Commit;
        }

        



        internal static string Why(T1CommitVerdict verdict)
        {
            switch (verdict)
            {
                case T1CommitVerdict.Commit:
                    return "玩家已选过我们那一项且尚未落账 ⇒ 代写（原版 Instruction 不认注入项）";
                case T1CommitVerdict.AlreadyCommitted:
                    return "已落过账 ⇒ 幂等跳过";
                case T1CommitVerdict.PlayerNeverChose:
                    return "玩家从未选过我们那一项 ⇒ ★ 不写（否则会把『不投资』改成『已投资』）";
                default:
                    return "未知判定 ⇒ 按『不写』处理（保守）";
            }
        }
    }
}
