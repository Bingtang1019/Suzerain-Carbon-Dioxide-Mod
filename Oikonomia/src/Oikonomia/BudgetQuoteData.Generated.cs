
using System.Collections.Generic;

namespace Oikonomia
{
    internal static class BudgetQuoteData
    {
        internal static readonly Dictionary<string, BudgetQuote[]> Cells =
            new Dictionary<string, BudgetQuote[]>
        {
            { "Crisis_Collapsing", new[]
                {
                    new BudgetQuote { Text = "不过，我把节俭列为共和国头等重要的美德，把公债列为最须畏惧的危险。", Author = "托马斯·杰斐逊", Source = "致威廉·普卢默的信（1816年7月21日）", TextEn = "I, however, place economy among the first and most important republican virtues, and public debt as the greatest of the dangers to be feared.", AuthorEn = "Thomas Jefferson", SourceEn = "Letter to William Plumer (21 July 1816)" },
                    new BudgetQuote { Text = "信用扩张所创造的繁荣，是一场必将以不可避免的崩溃收场的幻梦。", Author = "路德维希·冯·米塞斯", Source = "《人的行为》", TextEn = "Credit boom is built on the sands of banknotes and deposits. It must collapse.", AuthorEn = "Ludwig von Mises", SourceEn = "Human Action" },
                    new BudgetQuote { Text = "货币不会自己管束自己，而伦巴第街有太多货币需要管束。", Author = "沃尔特·白芝浩", Source = "《伦巴第街》", TextEn = "Money will not manage itself, and Lombard street has a great deal of money to manage.", AuthorEn = "Walter Bagehot", SourceEn = "Lombard Street: A Description of the Money Market" },
                } },
            { "Crisis_Worsening", new[]
                {
                    new BudgetQuote { Text = "将当代的支出留给后代偿还，名为融资，实为针对未来的一场大规模欺诈。", Author = "托马斯·杰斐逊", Source = "致约翰·泰勒的信 (1816)", TextEn = "that the principle of spending money to be paid by posterity, under the name of funding, is but swindling futurity on a large scale.", AuthorEn = "Thomas Jefferson", SourceEn = "Letter to John Taylor (1816)" },
                    new BudgetQuote { Text = "同时要避免积债：既不开辟花销的名目，也在和平年月勉力清偿无法避免的战争所欠下的债，不把本该由我们自己承担的重负不体面地推给后人。", Author = "乔治·华盛顿", Source = "告别演说（1796）", TextEn = "…avoiding likewise the accumulation of debt, not only by shunning occasions of expense, but by vigorous exertion in time of peace to discharge the debts which unavoidable wars may have occasioned, not ungenerously throwing upon posterity the burden which we ourselves ought to bear.", AuthorEn = "George Washington", SourceEn = "Farewell Address (1796)" },
                    new BudgetQuote { Text = "要么国家毁灭公共信用，要么公共信用毁灭国家。", Author = "大卫·休谟", Source = "《论国债》", TextEn = "It must, indeed, be one of these two events; either the nation must destroy public credit, or public credit will destroy the nation.", AuthorEn = "David Hume", SourceEn = "Of Public Credit" },
                } },
            { "Crisis_Stagnant", new[]
                {
                    new BudgetQuote { Text = "欧洲各国目前背负的沉重债务，其发展历程一直相当一致，这些债务压迫着它们，最终可能会摧毁它们。", Author = "亚当·斯密", Source = "《国富论》第五卷", TextEn = "The progress of the enormous debts which at present oppress, and will in the long-run probably ruin, all the great nations of Europe, has been pretty uniform.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book V" },
                    new BudgetQuote { Text = "我们比先进国家落后了五十年至一百年。我们必须在十年内跑完这段距离。要么我们做到这一点，要么我们被人打倒。", Author = "约瑟夫·斯大林", Source = "1931年《论经济工作人员的任务》", TextEn = "We are fifty or a hundred years behind the advanced countries. We must make good this distance in ten years. Either we do it, or we shall be crushed.", AuthorEn = "Joseph Stalin", SourceEn = "The Tasks of Business Executives (1931)" },
                    new BudgetQuote { Text = "每个国家的国民，都应当尽可能按照各自能力的比例，缴纳国赋，以维持政府的生存。", Author = "亚当·斯密", Source = "《国富论》第五卷", TextEn = "The subjects of every state ought to contribute towards the support of the government, as nearly as possible, in proportion to their respective abilities.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book V" },
                } },
            { "Crisis_Improving", new[]
                {
                    new BudgetQuote { Text = "一笔国债，只要它不过度，对我们来说将是一份国家的恩赐。", Author = "亚历山大·汉密尔顿", Source = "《关于公共信用的报告》", TextEn = "A national debt, if it is not excessive, will be to us a national blessing.", AuthorEn = "Alexander Hamilton", SourceEn = "Report on Public Credit" },
                    new BudgetQuote { Text = "这种「创造性破坏」的过程，正是资本主义的根本事实。", Author = "约瑟夫·熊彼特", Source = "《资本主义、社会主义与民主》", TextEn = "This process of Creative Destruction is the essential fact about capitalism.", AuthorEn = "Joseph Schumpeter", SourceEn = "Capitalism, Socialism and Democracy" },
                    new BudgetQuote { Text = "这是考验人们灵魂的时刻。", Author = "托马斯·潘恩", Source = "《美国危机》第一篇", TextEn = "These are the times that try men's souls.", AuthorEn = "Thomas Paine", SourceEn = "The American Crisis, No. I" },
                } },
            { "Unstable_Collapsing", new[]
                {
                    new BudgetQuote { Text = "疾病在初起时容易医治，但难以察觉；若任其发展壮大，则无药可救。", Author = "尼可罗·马基雅维利", Source = "《君主论》第三章", TextEn = "And the nature of this disease is, that in its beginning it is easy to cure and difficult to recognize; but in the course of time, when it has not been recognized and treated in the beginning, it becomes easy to recognize and difficult to cure.", AuthorEn = "Niccolo Machiavelli", SourceEn = "The Prince, Chapter III" },
                    new BudgetQuote { Text = "当心微小的开销；一个小小的漏水口，足以让一艘巨轮沉没。", Author = "本杰明·富兰克林", Source = "《穷理查年鉴》", TextEn = "Beware of little expenses; a small leak will sink a great ship.", AuthorEn = "Benjamin Franklin", SourceEn = "Poor Richard's Almanack" },
                    new BudgetQuote { Text = "在人类事业的各个领域里，几乎没有哪个像金融界这样，历史被看得如此无足轻重。", Author = "约翰·肯尼思·加尔布雷思", Source = "《金融狂热简史》", TextEn = "There can be few fields of human endeavor in which history counts for so little as in the world of finance.", AuthorEn = "John Kenneth Galbraith", SourceEn = "A Short History of Financial Euphoria" },
                } },
            { "Unstable_Worsening", new[]
                {
                    new BudgetQuote { Text = "信用是一种只能生长、无法拼装的势力。身处一套宏大而稳固的信用体系之下的人该想到：一旦把它拆掉，就再也见不到第二套——另造一套替代品，年复一年。", Author = "沃尔特·白芝浩", Source = "《伦巴第街》", TextEn = "Credit is a power which may grow, but cannot be constructed. Those who live under a great and firm system of credit must consider that if they break up that one they will never see another, for it will take years upon years to make a successor to it.", AuthorEn = "Walter Bagehot", SourceEn = "Lombard Street: A Description of the Money Market" },
                    new BudgetQuote { Text = "因此，举债的做法在任何政府里几乎都必然被滥用。给一个败家子在伦敦每家银行都开信用，和授权一位政治家照这样向子孙后代开票相比，也未必更不谨慎。", Author = "大卫·休谟", Source = "《论公债》", TextEn = "The practice, therefore, of contracting debt will almost infallibly be abused, in every government. It would scarcely be more imprudent to give a prodigal son a credit in every banker's shop in London, than to impower a statesman to draw bills, in this manner, upon posterity.", AuthorEn = "David Hume", SourceEn = "Of Public Credit" },
                    new BudgetQuote { Text = "金钱被恰当地视为政治机体的生命本原：它维系机体的生命与运动，使其得以履行最根本的职能。", Author = "亚历山大·汉密尔顿", Source = "《联邦党人文集》第三十篇", TextEn = "Money is, with propriety, considered as the vital principle of the body politic; as that which sustains its life and motion, and enables it to perform its most essential functions.", AuthorEn = "Alexander Hamilton", SourceEn = "The Federalist No. 30" },
                } },
            { "Unstable_Stagnant", new[]
                {
                    new BudgetQuote { Text = "从长远来看，我们都已经死了。", Author = "约翰·梅纳德·凯恩斯", Source = "《货币改革论》", TextEn = "In the long run we are all dead.", AuthorEn = "John Maynard Keynes", SourceEn = "A Tract on Monetary Reform" },
                    new BudgetQuote { Text = "旧的世界正在死去，新的世界尚未诞生；在这个空位期，各种病态现象涌现出来。", Author = "安东尼奥·葛兰西", Source = "《狱中札记》", TextEn = "The crisis consists precisely in the fact that the old is dying and the new cannot be born; in this interregnum a great variety of morbid symptoms appear.", AuthorEn = "Antonio Gramsci", SourceEn = "Prison Notebooks" },
                    new BudgetQuote { Text = "政治经济学家们想必早已或多或少看清：财富的增长并非没有尽头；他们所谓的进步状态，其终点就是静止状态，一切财富上的进展都只是把这个终点往后推，而每前进一步，都是在向它靠近。", Author = "约翰·斯图亚特·穆勒", Source = "《政治经济学原理》", TextEn = "It must always have been seen, more or less distinctly, by political economists, that the increase of wealth is not boundless; that at the end of what they term the progressive state lies the stationary state, that all progress in wealth is but a postponement of this, and that each step in advance is an approach to it.", AuthorEn = "John Stuart Mill", SourceEn = "Principles of Political Economy" },
                } },
            { "Unstable_Improving", new[]
                {
                    new BudgetQuote { Text = "成功不是终点，失败并非致命：重要的是继续前进的勇气。", Author = "温斯顿·丘吉尔", Source = "1941年哈罗公学演讲", TextEn = "Success is not final, failure is not fatal: It is the courage to continue that counts.", AuthorEn = "Winston Churchill", SourceEn = "Speech at Harrow School (1941)" },
                    new BudgetQuote { Text = "我们已经清楚地认识到这样一个事实：没有经济上的安全与独立，真正的个人自由就无从存在。", Author = "富兰克林·D·罗斯福", Source = "1944年国情咨文", TextEn = "We have come to a clear realization of the fact that true individual freedom cannot exist without economic security and independence.", AuthorEn = "Franklin D. Roosevelt", SourceEn = "State of the Union Message to Congress (11 January 1944)" },
                    new BudgetQuote { Text = "经济生活的一切都在国家之中。在国家之外，没有任何经济生活存在。", Author = "贝尼托·墨索里尼", Source = "1932年《法西斯主义的学说》", TextEn = "Everything in the State, nothing outside the State, nothing against the State.", AuthorEn = "Benito Mussolini", SourceEn = "The Doctrine of Fascism (1932)" },
                } },
            { "Stable_Collapsing", new[]
                {
                    new BudgetQuote { Text = "文明的死亡，往往是自杀，而不是他杀。", Author = "阿诺德·约瑟夫·汤因比", Source = "《历史研究》", TextEn = "Civilizations die from suicide, not by murder.", AuthorEn = "Arnold J. Toynbee", SourceEn = "A Study of History" },
                    new BudgetQuote { Text = "货币也屡屡成为大众幻觉的根源。素来清醒的民族会突然变成亡命的赌徒，把几乎全部身家押在一张纸的涨落上。", Author = "查尔斯·麦凯", Source = "《异常流行幻象与群众疯狂》", TextEn = "Money, again, has often been a cause of the delusion of multitudes. Sober nations have all at once become desperate gamblers, and risked almost their existence upon the turn of a piece of paper.", AuthorEn = "Charles Mackay", SourceEn = "Memoirs of Extraordinary Popular Delusions and the Madness of Crowds" },
                    new BudgetQuote { Text = "因此，君王与大臣们要装作看管私人用度、用禁奢令或禁运外国奢侈品来约束别人的开销，乃是最高程度的僭妄与自负。他们自己从来、并且无一例外，是社会里最大的挥霍者。", Author = "亚当·斯密", Source = "《国富论》第二卷", TextEn = "It is the highest impertinence and presumption, therefore, in kings and ministers, to pretend to watch over the economy of private people, and to restrain their expense, either by sumptuary laws, or by prohibiting the importation of foreign luxuries. They are themselves always, and without any exception, the greatest spendthrifts in the society.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations, Book II" },
                } },
            { "Stable_Worsening", new[]
                {
                    new BudgetQuote { Text = "稳定本身就在制造不稳定。", Author = "海曼·明斯基", Source = "《金融不稳定假说》", TextEn = "Stability is destabilizing.", AuthorEn = "Hyman Minsky", SourceEn = "The Financial Instability Hypothesis" },
                    new BudgetQuote { Text = "对于一个糟糕的政府来说，最危险的时刻往往是它开始改革的时候。", Author = "亚历克西斯·德·托克维尔", Source = "《旧制度与大革命》", TextEn = "The most dangerous moment for a bad government is when it begins to reform.", AuthorEn = "Alexis de Tocqueville", SourceEn = "The Old Regime and the Revolution" },
                    new BudgetQuote { Text = "那原本已摇摇欲坠的整个结构轰然倒地，把成千上万的人埋进废墟。而这，我想，可以称为公共信用的自然死亡：它趋向这一刻，正如动物躯体趋向自身的解体与毁灭。", Author = "大卫·休谟", Source = "《论公债》", TextEn = "The whole fabric, already tottering, falls to the ground, and buries thousands in its ruins. And this, I think, may be called the natural death of public credit: For to this period it tends as naturally as an animal body to its dissolution and destruction.", AuthorEn = "David Hume", SourceEn = "Of Public Credit" },
                } },
            { "Stable_Stagnant", new[]
                {
                    new BudgetQuote { Text = "每一个节俭的人，都是公众的恩人。", Author = "亚当·斯密", Source = "《国富论》", TextEn = "Every prodigal, therefore, is a public enemy; every frugal man a public benefactor.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations" },
                    new BudgetQuote { Text = "多余，其实是一件绝对必要的东西。", Author = "伏尔泰", Source = "《世俗之人》", TextEn = "The superfluous, a very necessary thing.", AuthorEn = "Voltaire", SourceEn = "Le Mondain" },
                    new BudgetQuote { Text = "那么，财富可以界定为：一切具有交换价值的有用或宜人之物；换句话说，一切有用或宜人之物，但要除去那些无须劳动或牺牲即可按所需数量取得的东西。", Author = "约翰·斯图亚特·穆勒", Source = "《政治经济学原理》", TextEn = "Wealth, then, may be defined, all useful or agreeable things which possess exchangeable value; or, in other words, all useful or agreeable things except those which can be obtained, in the quantity desired, without labor or sacrifice.", AuthorEn = "John Stuart Mill", SourceEn = "Principles of Political Economy" },
                } },
            { "Stable_Improving", new[]
                {
                    new BudgetQuote { Text = "检验我们进步的标准，不是看我们是否为富裕者锦上添花，而是看我们是否使贫困者丰衣足食。", Author = "富兰克林·D·罗斯福", Source = "1937年第二任就职演说", TextEn = "The test of our progress is not whether we add more to the abundance of those who have much; it is whether we provide enough for those who have too little.", AuthorEn = "Franklin D. Roosevelt", SourceEn = "Second Inaugural Address (1937)" },
                    new BudgetQuote { Text = "除生命而外，别无财富。", Author = "约翰·罗斯金", Source = "《给后来者》", TextEn = "There is no wealth but life.", AuthorEn = "John Ruskin", SourceEn = "Unto This Last" },
                    new BudgetQuote { Text = "每一个人追求自身利益，往往比他有意去促进社会利益时更有效地促进社会利益。", Author = "亚当·斯密", Source = "《国富论》", TextEn = "By pursuing his own interest he frequently promotes that of the society more effectually than when he really intends to promote it.", AuthorEn = "Adam Smith", SourceEn = "The Wealth of Nations" },
                } },
            { "Wealthy_Collapsing", new[]
                {
                    new BudgetQuote { Text = "经济控制不仅仅是对人类生活一部分的控制，它是对实现所有目的的手段的控制。", Author = "弗里德里希·哈耶克", Source = "《通往奴役之路》", TextEn = "Economic control is not merely control of a sector of human life which can be separated from the rest; it is the control of the means for all our ends.", AuthorEn = "F. A. Hayek", SourceEn = "The Road to Serfdom" },
                    new BudgetQuote { Text = "因此，财富在一极的积累，同时就是另一极——即把自己的产品当作资本来生产的那一阶级——的困苦、劳动折磨、奴役、无知、粗野与精神退化的积累。", Author = "卡尔·马克思", Source = "《资本论》第一卷", TextEn = "Accumulation of wealth at one pole is, therefore, at the same time accumulation of misery, agony of toil, slavery, ignorance, brutality, mental degradation, at the opposite pole, i.e., on the side of the class that produces its own product in the form of capital.", AuthorEn = "Karl Marx", SourceEn = "Capital, Volume I" },
                    new BudgetQuote { Text = "年入二十镑，年支十九镑十九先令六便士，结果：幸福。年入二十镑，年支二十镑零六便士，结果：痛苦。", Author = "查尔斯·狄更斯", Source = "《大卫·科波菲尔》（米考伯先生）", TextEn = "Annual income twenty pounds, annual expenditure nineteen nineteen and six, result happiness. Annual income twenty pounds, annual expenditure twenty pounds ought and six, result misery.", AuthorEn = "Charles Dickens", SourceEn = "David Copperfield (Mr. Micawber)" },
                } },
            { "Wealthy_Worsening", new[]
                {
                    new BudgetQuote { Text = "要想获得并保住世人的敬重，仅仅占有财富或权力还不够。财富或权力必须摆到明面上来，因为敬重只按明面上的证据来给。", Author = "索尔斯坦·凡勃伦", Source = "《有闲阶级论》", TextEn = "In order to gain and to hold the esteem of men it is not sufficient merely to possess wealth or power. The wealth or power must be put in evidence, for esteem is awarded only on evidence.", AuthorEn = "Thorstein Veblen", SourceEn = "The Theory of the Leisure Class" },
                    new BudgetQuote { Text = "问题不在于我们是否应该计划，而在于我们是应该为竞争做计划，还是反对竞争。", Author = "弗里德里希·哈耶克", Source = "《通往奴役之路》", TextEn = "Planning and competition can be combined only by planning for competition but not by planning against competition.", AuthorEn = "F. A. Hayek", SourceEn = "The Road to Serfdom" },
                    new BudgetQuote { Text = "骄傲在败坏以先，狂心在跌倒之前。", Author = "《箴言》16:18（钦定本）", Source = "", TextEn = "Pride goeth before destruction, and an haughty spirit before a fall.", AuthorEn = "Proverbs 16:18 (KJV)", SourceEn = "" },
                } },
            { "Wealthy_Stagnant", new[]
                {
                    new BudgetQuote { Text = "在巨富中死去，是一种耻辱。", Author = "安德鲁·卡内基", Source = "《财富的福音》", TextEn = "The man who dies thus rich dies disgraced.", AuthorEn = "Andrew Carnegie", SourceEn = "The Gospel of Wealth" },
                    new BudgetQuote { Text = "人人都知道，资本一旦大量集中在少数人手里，它会怎样被用来败坏、劫掠与摧毁，其暴虐与贪婪人所共见。", Author = "亨利·乔治", Source = "《进步与贫困》", TextEn = "Every one knows the tyranny and rapacity with which capital when concentrated in large amounts is frequently wielded to corrupt, to rob, and to destroy.", AuthorEn = "Henry George", SourceEn = "Progress and Poverty" },
                    new BudgetQuote { Text = "征税与讨人喜欢，就像爱与明智一样，不能并存。", Author = "埃德蒙·伯克", Source = "《论美洲税收》", TextEn = "To tax and to please, no more than to love and to be wise, is not given to men.", AuthorEn = "Edmund Burke", SourceEn = "On American Taxation" },
                } },
            { "Wealthy_Improving", new[]
                {
                    new BudgetQuote { Text = "你凭大智慧与贸易增添了自己的财货，你的心也就因财货而高起来。", Author = "《以西结书》28:5（钦定本）", Source = "", TextEn = "By thy great wisdom and by thy traffick hast thou increased thy riches, and thine heart is lifted up because of thy riches:", AuthorEn = "Ezekiel 28:5 (KJV)", SourceEn = "" },
                    new BudgetQuote { Text = "支出总是会上升，直到与收入相匹配。", Author = "诺斯古德·帕金森", Source = "《帕金森定律》", TextEn = "Expenditure rises to meet income.", AuthorEn = "C. Northcote Parkinson", SourceEn = "Parkinson's Law" },
                    new BudgetQuote { Text = "我们急不可耐地要从缅因架一条电报线到德克萨斯；说不定缅因和德克萨斯并没什么要紧的话可说。", Author = "亨利·大卫·梭罗", Source = "《瓦尔登湖》", TextEn = "We are in great haste to construct a magnetic telegraph from Maine to Texas; but Maine and Texas, it may be, have nothing important to communicate.", AuthorEn = "Henry David Thoreau", SourceEn = "Walden" },
                } },
        };
    }
}
