


using System.Collections.Generic;

namespace Oikonomia
{
    
    internal sealed class WealthQuote
    {
        internal string Text;
        internal string Author;
        internal string Source;
        internal string TextEn;
        internal string AuthorEn;
        internal string SourceEn;
    }

    internal static class WealthQuoteData
    {
        
        internal const string Schema = "oikonomia.wealthquotes/1";
        internal const int Revision = 4;
        
        internal const int QuotesPerCell = 3;
        
        internal const int FilledCount = 48;
        
        internal const int MaxCap = 200;
        
        internal static readonly string[] XBandNames = new string[] { "Destitute", "Tight", "Comfortable", "Magnate" };
        
        internal static readonly int[] XBandMax = new int[] { 15, 50, 120, 200 };
        
        internal static readonly string[] YBandNames = new string[] { "Draining", "Slipping", "Steady", "Surging" };
        internal static readonly Dictionary<string, WealthQuote[]> Cells =
            new Dictionary<string, WealthQuote[]>
        {
            { "Destitute_Draining", new[]
                {
                    new WealthQuote { Text = "宁可饿着肚子上床，也别欠着债起身。", Author = "本杰明·富兰克林", Source = "《穷理查年鉴》系引语", TextEn = "Better go to bed supperless than rise in debt.", AuthorEn = "Benjamin Franklin", SourceEn = "Poor Richard's Almanack" },
                    new WealthQuote { Text = "债主比欠债人记性好。", Author = "本杰明·富兰克林", Source = "", TextEn = "Creditors have better memories than debtors.", AuthorEn = "Benjamin Franklin", SourceEn = "Poor Richard's Almanack" },
                    new WealthQuote { Text = "小债生债务人，大债生仇敌。", Author = "普布利留斯·叙鲁斯", Source = "", TextEn = "A small debt produces a debtor; a large one, an enemy.", AuthorEn = "Publilius Syrus", SourceEn = "" },
                } },
            { "Destitute_Slipping", new[]
                {
                    new WealthQuote { Text = "欠债之人，在某种程度上已是奴隶。", Author = "拉尔夫·沃尔多·爱默生", Source = "", TextEn = "A man in debt is so far a slave.", AuthorEn = "Ralph Waldo Emerson", SourceEn = "" },
                    new WealthQuote { Text = "债主比奴隶主更狠：奴隶主只占有人身，债主却能支配尊严。", Author = "维克多·雨果", Source = "", TextEn = "A creditor is worse than a master; for a master only holds your person, while a creditor holds your dignity and may insult it.", AuthorEn = "Victor Hugo", SourceEn = "" },
                    new WealthQuote { Text = "别借钱给朋友，也别向朋友借钱；借贷常会两败俱伤。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》", TextEn = "Neither a borrower nor a lender be; For loan oft loses both itself and friend.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet" },
                } },
            { "Destitute_Steady", new[]
                {
                    new WealthQuote { Text = "爵衔不过是金币上压的印戳，人本身才是那成色的金。", Author = "罗伯特·彭斯", Source = "《人总归是人》", TextEn = "The rank is but the guinea's stamp, / The Man's the gowd for a' that.", AuthorEn = "Robert Burns", SourceEn = "A Man's A Man For A' That" },
                    new WealthQuote { Text = "财富不在于拥有多少财物，而在于欲望有多寡。", Author = "爱比克泰德", Source = "", TextEn = "Wealth consists not in having great possessions, but in having few wants.", AuthorEn = "Epictetus", SourceEn = "" },
                    new WealthQuote { Text = "真正贫穷的不是囊中羞涩，而是贪得无厌。", Author = "塞涅卡", Source = "", TextEn = "It is not the man who has too little, but the man who craves more, that is poor.", AuthorEn = "Seneca", SourceEn = "" },
                } },
            { "Destitute_Surging", new[]
                {
                    new WealthQuote { Text = "许多人不光白白扔掉、甚至糟蹋掉的零钱，往往足以成为一生之产业与独立的底子。", Author = "塞缪尔·斯迈尔斯", Source = "《自己拯救自己》", TextEn = "The loose cash which many persons throw away uselessly, and worse, would often form a basis of fortune and independence for life.", AuthorEn = "Samuel Smiles", SourceEn = "Self-Help" },
                    new WealthQuote { Text = "当进取心苏醒，财富便会累积；当进取心沉睡，节俭也救不了颓势。", Author = "约翰·梅纳德·凯恩斯", Source = "《货币论》", TextEn = "If enterprise is afoot, wealth accumulates whatever may be happening to thrift; and if enterprise is asleep, wealth decays whatever thrift may be doing.", AuthorEn = "John Maynard Keynes", SourceEn = "A Treatise on Money" },
                    new WealthQuote { Text = "智慧人的居所有可羡慕的宝物与膏油；愚昧人却把它吞吃净尽。", Author = "《箴言》21:20（钦定本）", Source = "", TextEn = "There is treasure to be desired and oil in the dwelling of the wise; but a foolish man spendeth it up.", AuthorEn = "Proverbs 21:20 (KJV)", SourceEn = "" },
                } },
            { "Tight_Draining", new[]
                {
                    new WealthQuote { Text = "节俭，而非勤劳，才是资本增加的直接原因；挥霍与管理不善则会侵蚀既有储备。", Author = "亚当·斯密", Source = "《国富论》第 2 卷第 3 章", TextEn = "Parsimony, and not industry, is the immediate cause of the increase of capital.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book II, Chapter III" },
                    new WealthQuote { Text = "在公共挥霍与失当面前，私产的薄弱往往最先被吞噬。", Author = "亚当·斯密", Source = "《国富论》第 2 卷第 3 章", TextEn = "Great nations are never impoverished by private, though they sometimes are by public prodigality and misconduct.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book II, Chapter III" },
                    new WealthQuote { Text = "古老的信用与长期形成的商业惯例，在突如其来的抽贷与恐慌面前并不总是可靠。", Author = "沃尔特·白芝浩", Source = "《伦巴第街：货币市场描述》", TextEn = "we must not confide too surely in long-established credit, or in firmly-rooted traditions of business.", AuthorEn = "Walter Bagehot", SourceEn = "Lombard Street: A Description of the Money Market" },
                } },
            { "Tight_Slipping", new[]
                {
                    new WealthQuote { Text = "因懒惰过甚，房梁朽坏；因手懒，屋子就漏。", Author = "《传道书》10:18（钦定本）", Source = "", TextEn = "By much slothfulness the building decayeth; and through idleness of the hands the house droppeth through.", AuthorEn = "Ecclesiastes 10:18 (KJV)", SourceEn = "" },
                    new WealthQuote { Text = "没有自我纠偏与适度变通能力的体制，也很难守住既有的存量。", Author = "埃德蒙·伯克", Source = "《法国革命反思》", TextEn = "A state without the means of some change, is without the means of its own conservation.", AuthorEn = "Edmund Burke", SourceEn = "Reflections on the Revolution in France" },
                    new WealthQuote { Text = "软弱无力的治理往往比严苛更具破坏性，账面与秩序都会在失序中漏损。", Author = "埃德蒙·伯克", Source = "《法国革命反思》", TextEn = "Nothing turns out to be so oppressive and unjust as a feeble government.", AuthorEn = "Edmund Burke", SourceEn = "Reflections on the Revolution in France" },
                } },
            { "Tight_Steady", new[]
                {
                    new WealthQuote { Text = "每个人改善自身处境的那份恒常努力，往往足以在夹缝中撑住局面的缓慢修复。", Author = "亚当·斯密", Source = "《国富论》第 2 卷第 3 章", TextEn = "The uniform, constant, and uninterrupted effort of every man to better his condition…", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book II, Chapter III" },
                    new WealthQuote { Text = "如此，一笔积蓄对做工的人就是一堵挡穷的壁垒：它让他站住脚，让他可以等——或许还带着兴致和指望地等——等到好日子回来。", Author = "塞缪尔·斯迈尔斯", Source = "《自己拯救自己》", TextEn = "Thus a store of savings is to the working man as a barricade against want; it secures him a footing, and enables him to wait, it may be in cheerfulness and hope, until better days come round.", AuthorEn = "Samuel Smiles", SourceEn = "Self-Help" },
                    new WealthQuote { Text = "真正稳健的政体，总是在克制与进取之间反复校準，而不是靠一时的豪赌。", Author = "埃德蒙·伯克", Source = "《法国革命反思》", TextEn = "to temper together these opposite elements of liberty and restraint…", AuthorEn = "Edmund Burke", SourceEn = "Reflections on the Revolution in France" },
                } },
            { "Tight_Surging", new[]
                {
                    new WealthQuote { Text = "货币本身不是贸易的标的，而是让轮轴转得更顺滑的润滑油；真正的底气仍在实业与周转。", Author = "大卫·休谟", Source = "《论货币》", TextEn = "It is none of the wheels of trade: It is the oil which renders the motion of the wheels more smooth and easy.", AuthorEn = "David Hume", SourceEn = "Of Money" },
                    new WealthQuote { Text = "善用信贷与贴现机制的新进者，在周转效率上往往能压过只靠自有现钞的守成者。", Author = "沃尔特·白芝浩", Source = "《伦巴第街：货币市场描述》", TextEn = "borrow… by discounts", AuthorEn = "Walter Bagehot", SourceEn = "Lombard Street: A Description of the Money Market" },
                    new WealthQuote { Text = "审慎且得当的经营在任何地方都多于轻率的失算，一轮顺风足以把吃紧的盘面拉回正轨。", Author = "亚当·斯密", Source = "《国富论》第 2 卷第 3 章", TextEn = "the number of prudent and successful undertakings is everywhere much greater than that of injudicious and unsuccessful ones.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book II, Chapter III" },
                } },
            { "Comfortable_Draining", new[]
                {
                    new WealthQuote { Text = "既别做借方，也别做贷方；放贷往往既丢了钱，又伤了朋友。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》（第 1 幕第 3 场）", TextEn = "Neither a borrower nor a lender be; For loan oft loses both itself and friend; And borrowing dulls the edge of husbandry.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet (Act I, Scene 3)" },
                    new WealthQuote { Text = "贪财是万恶之源。", Author = "《提摩太前书》6:10（钦定本）", Source = "", TextEn = "For the love of money is the root of all evil.", AuthorEn = "1 Timothy 6:10 (KJV)", SourceEn = "" },
                    new WealthQuote { Text = "不要倚靠君王，也不要倚靠世人；他们一点也帮不上忙。", Author = "《诗篇》146:3（钦定本）", Source = "", TextEn = "Put not your trust in princes, nor in the son of man, in whom there is no help.", AuthorEn = "Psalm 146:3 (KJV)", SourceEn = "" },
                } },
            { "Comfortable_Slipping", new[]
                {
                    new WealthQuote { Text = "省下一个便士，等于赚了两个。", Author = "乔治·赫伯特", Source = "《异域谚语集》（约 1633 / 1640 年）", TextEn = "A penny spar'd is twice got.", AuthorEn = "George Herbert", SourceEn = "Jacula Prudentum (Outlandish Proverbs)" },
                    new WealthQuote { Text = "省下一便士，等于净赚两便士。", Author = "本杰明·富兰克林", Source = "《穷理查年鉴》（1737 年）", TextEn = "A penny saved is twopence clear.", AuthorEn = "Benjamin Franklin", SourceEn = "Poor Richard's Almanack (1737)" },
                    new WealthQuote { Text = "衣着要配得上你的钱包，但别刻意标新立异——要富贵而不浮夸。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》（第 1 幕第 3 场）", TextEn = "Costly thy habit as thy purse can buy, But not express'd in fancy; rich, not gaudy.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet (Act I, Scene 3)" },
                } },
            { "Comfortable_Steady", new[]
                {
                    new WealthQuote { Text = "洗耳恭听每个人的话，但少开口。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》（第 1 幕第 3 场）", TextEn = "Give every man thine ear, but few thy voice.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet (Act I, Scene 3)" },
                    new WealthQuote { Text = "省下一便士，就是得了一便士。", Author = "爱德华·雷文斯克罗夫特", Source = "《坎特伯雷之客》（1695 年）", TextEn = "a penny sav'd, is a penny got.", AuthorEn = "Edward Ravenscroft", SourceEn = "The Canterbury Guests (1695)" },
                    new WealthQuote { Text = "最重要的是：对自己忠实。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》（第 1 幕第 3 场）", TextEn = "This above all: to thine own self be true.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet (Act I, Scene 3)" },
                } },
            { "Comfortable_Surging", new[]
                {
                    new WealthQuote { Text = "往钱包里塞钱吧。", Author = "威廉·莎士比亚", Source = "《奥赛罗》", TextEn = "Put money in thy purse.", AuthorEn = "William Shakespeare", SourceEn = "Othello" },
                    new WealthQuote { Text = "缺钱、缺门路、又缺知足的人，等于少了三位好朋友。", Author = "威廉·莎士比亚", Source = "《皆大欢喜》", TextEn = "he that wants money, means, and content is without three good friends.", AuthorEn = "William Shakespeare", SourceEn = "As You Like It" },
                    new WealthQuote { Text = "听取每个人的指责，但把决断留在自己手里。", Author = "威廉·莎士比亚", Source = "《哈姆雷特》（第 1 幕第 3 场）", TextEn = "Take each man's censure, but reserve thy judgment.", AuthorEn = "William Shakespeare", SourceEn = "Hamlet (Act I, Scene 3)" },
                } },
            { "Magnate_Draining", new[]
                {
                    new WealthQuote { Text = "闪闪发光的不尽是黄金。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场）", TextEn = "All that glisters is not gold.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                    new WealthQuote { Text = "戴王冠的头颅睡得并不安稳。", Author = "威廉·莎士比亚", Source = "《亨利四世下篇》（第 3 幕第 1 场）", TextEn = "Uneasy lies the head that wears a crown.", AuthorEn = "William Shakespeare", SourceEn = "Henry IV, Part 2 (Act III, Scene 1)" },
                    new WealthQuote { Text = "贪财是万恶之源。", Author = "《提摩太前书》（第 6 章第 10 节，钦定本）", Source = "", TextEn = "For the love of money is the root of all evil.", AuthorEn = "1 Timothy 6:10 (KJV)", SourceEn = "" },
                } },
            { "Magnate_Slipping", new[]
                {
                    new WealthQuote { Text = "贪爱银子的，银子不能使他满足；贪爱丰裕的，进项也不能使他满足；这也是虚空。", Author = "《传道书》5:10（钦定本）", Source = "", TextEn = "He that loveth silver shall not be satisfied with silver; nor he that loveth abundance with increase: this is also vanity.", AuthorEn = "Ecclesiastes 5:10 (KJV)", SourceEn = "" },
                    new WealthQuote { Text = "镀金的坟墓里包裹的终究是虫豸。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场）", TextEn = "Gilded tombs do worms infold.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                    new WealthQuote { Text = "多少人为了只看一眼我的外表，便把性命典当。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场）", TextEn = "Many a man his life hath sold / But my outside to behold.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                } },
            { "Magnate_Steady", new[]
                {
                    new WealthQuote { Text = "贪恋钱财是各样祸患的根源。", Author = "《提摩太前书》（第 6 章第 10 节，现代译本变体）", Source = "", TextEn = "For the love of money is the root of all kinds of evil.", AuthorEn = "1 Timothy 6:10 (modern versions)", SourceEn = "" },
                    new WealthQuote { Text = "若你既有胆识又有智慧，四肢年轻而判断老成。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场）", TextEn = "Had you been as wise as bold, / Young in limbs, in judgment old.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                    new WealthQuote { Text = "即便在最宁静沉寂的夜里，坐拥一切器具与权柄。", Author = "威廉·莎士比亚", Source = "《亨利四世下篇》（第 3 幕第 1 场）", TextEn = "And in the calmest and most stillest night, / With all appliances and means to boot, / Deny it to a king?", AuthorEn = "William Shakespeare", SourceEn = "Henry IV, Part 2 (Act III, Scene 1)" },
                } },
            { "Magnate_Surging", new[]
                {
                    new WealthQuote { Text = "择我者，将得众人所欲。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场，金匣铭文）", TextEn = "Who chooseth me shall gain what many men desire.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                    new WealthQuote { Text = "在华贵的仪仗华盖之下。", Author = "威廉·莎士比亚", Source = "《亨利四世下篇》（第 3 幕第 1 场）", TextEn = "Under the canopies of costly state.", AuthorEn = "William Shakespeare", SourceEn = "Henry IV, Part 2 (Act III, Scene 1)" },
                    new WealthQuote { Text = "他们在英格兰铸有印着天使徽记的金币。", Author = "威廉·莎士比亚", Source = "《威尼斯商人》（第 2 幕第 7 场）", TextEn = "They have in England / Coins that bear the figure of an angel.", AuthorEn = "William Shakespeare", SourceEn = "The Merchant of Venice (Act II, Scene 7)" },
                } },
        };
    }
}
