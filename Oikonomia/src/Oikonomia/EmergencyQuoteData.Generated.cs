
using System.Collections.Generic;

namespace Oikonomia
{
    internal sealed class EmergencyQuoteGroup
    {
        internal string Id;
        internal string Name;
        internal string[] BannedTags;
        internal int Priority;
        internal BudgetQuote[] Quotes;
    }

    internal static class EmergencyQuoteData
    {
        internal static readonly EmergencyQuoteGroup[] Groups =
        {
            new EmergencyQuoteGroup
            {
                Id = "embargo_arcasia",
                Name = "禁运阿卡西亚（ATO）",
                BannedTags = new[] { "arcasia" },
                Priority = 85,
                Quotes = new[]
                {
                    new BudgetQuote { Text = "新殖民主义的实质在于：受其支配的国家理论上独立，具备国际主权的一切外在形式；实际上，它的经济体系、从而它的政治政策，都是从外面被指挥的。", Author = "夸梅·恩克鲁玛", Source = "《新殖民主义：帝国主义的最后阶段》", TextEn = "The essence of neo-colonialism is that the State which is subject to it is, in theory, independent and has all the outward trappings of international sovereignty. In reality its economic system and thus its political policy is directed from outside.", AuthorEn = "Kwame Nkrumah", SourceEn = "Neo-Colonialism: The Last Stage of Imperialism" },
                    new BudgetQuote { Text = "殖民主义无论在哪里出现、何时出现、以何种形态出现，都是邪恶之物，必须从地球上铲除。", Author = "苏加诺", Source = "万隆会议开幕演说（1955年4月18日）", TextEn = "Wherever, whenever and however it appears, colonialism is an evil thing, and one which must be eradicated from the earth.", AuthorEn = "Sukarno", SourceEn = "Speech at the Opening of the Bandung Conference (18 April 1955)" },
                    new BudgetQuote { Text = "我们的经济再也无法忍受这种从属状态：八成以上的出口集中在少数几家外国大公司手里，而这些公司总是把自身利益放在它们赚取暴利的那些国家的需要之前。", Author = "萨尔瓦多·阿连德", Source = "联合国大会演讲（1972年12月4日）", TextEn = "Our economy could no longer tolerate the state of subordination implied in the concentration of more than 80 per cent of its exports in the hands of a small group of large, foreign companies that have always placed their own interests before the needs of the countries in which they were making exorbitant profits.", AuthorEn = "Salvador Allende", SourceEn = "Address to the United Nations General Assembly (4 December 1972)" },
                }
            },
            new EmergencyQuoteGroup
            {
                Id = "embargo_contana",
                Name = "禁运康塔纳（CSP）",
                BannedTags = new[] { "contana" },
                Priority = 85,
                Quotes = new[]
                {
                    new BudgetQuote { Text = "计划导致独裁。", Author = "弗里德里希·哈耶克", Source = "《通往奴役之路》", TextEn = "Planning leads to dictatorship because dictatorship is the most effective instrument of coercion and the enforcement of ideals and, as such, essential if central planning on a large scale is to be possible.", AuthorEn = "F. A. Hayek", SourceEn = "The Road to Serfdom" },
                    new BudgetQuote { Text = "资本主义的内在罪恶是幸福的不平等分配，而社会主义的内在美德是苦难的平等分配。", Author = "温斯顿·丘吉尔", Source = "1945年下议院演讲", TextEn = "The inherent vice of capitalism is the unequal sharing of blessings; the inherent virtue of socialism is the equal sharing of miseries.", AuthorEn = "Winston Churchill", SourceEn = "Speech to the House of Commons (1945)" },
                    new BudgetQuote { Text = "那些试图在地上建立天堂的人，最终总是把大地变成了地狱。", Author = "卡尔·波普尔", Source = "《开放社会及其敌人》", TextEn = "The attempt to make heaven on earth invariably produces hell.", AuthorEn = "Karl Popper", SourceEn = "The Open Society and Its Enemies" },
                }
            },
            new EmergencyQuoteGroup
            {
                Id = "embargo_monarchy",
                Name = "禁运君主国（伦堡）",
                BannedTags = new[] { "monarchy" },
                Priority = 85,
                Quotes = new[]
                {
                    new BudgetQuote { Text = "由此可见，被某些人算作世上唯一统治形式的君主专制，其实与公民社会相悖，因而根本算不上一种公民政体。", Author = "约翰·洛克", Source = "《政府论（下篇）》", TextEn = "Hence it is evident, that absolute monarchy, which by some men is counted the only government in the world, is indeed inconsistent with civil society, and so can be no form of civil-government at all", AuthorEn = "John Locke", SourceEn = "Two Treatises of Government" },
                    new BudgetQuote { Text = "我认为，选举继任胜过世袭继任的一项显著优点在于：自然已充分供给的才具，应由社会挑选出来主理公共事务，而不是经由无赖与蠢材的腰肾传下去——从餐桌上的纵饮传到床笫上的放纵。", Author = "托马斯·杰斐逊", Source = "致美国总统（华盛顿）的信（1792年9月9日）", TextEn = "I hold it to be one of the distinguishing excellences of elective over hereditary successions, that the talents which nature has provided in sufficient proportion, should be selected by the society for the government of their affairs, rather than that this should be transmitted through the loins of knaves and fools, passing from the debauches of the table to those of the bed.", AuthorEn = "Thomas Jefferson", SourceEn = "Letter to the President of the United States (9 September 1792)" },
                    new BudgetQuote { Text = "一切时代、一切世代，都应当像在它之前的时代与世代那样，在任何事情上自由地为自己做主。", Author = "托马斯·潘恩", Source = "《人的权利》", TextEn = "Every age and generation must be as free to act for itself in all cases as the age and generations which preceded it.", AuthorEn = "Thomas Paine", SourceEn = "Rights of Man" },
                }
            },
            new EmergencyQuoteGroup
            {
                Id = "embargo_arcasia_contana",
                Name = "同时禁运两极（ATO与CSP）",
                BannedTags = new[] { "arcasia", "contana" },
                Priority = 95,
                Quotes = new[]
                {
                    new BudgetQuote { Text = "与外部世界的任何部分都避开永久同盟，才是我们真正的政策。", Author = "乔治·华盛顿", Source = "告别演说（1796）", TextEn = "It is our true policy to steer clear of permanent alliances with any portion of the foreign world", AuthorEn = "George Washington", SourceEn = "Farewell Address (1796)" },
                    new BudgetQuote { Text = "我们所奉行的政策不是消极的、否定的；它是一项积极的政策。", Author = "贾瓦哈拉尔·尼赫鲁", Source = "议会外交政策辩论演说（1950年4月12日）", TextEn = "The policy we are pursuing is not passive or negative, it is a positive policy.", AuthorEn = "Jawaharlal Nehru", SourceEn = "Speech in Parliament on Foreign Affairs (12 April 1950)" },
                    new BudgetQuote { Text = "但她不出门去猎杀怪物。她祝愿一切地方的自由与独立；她所捍卫、所辩白的，只是她自己。", Author = "约翰·昆西·亚当斯", Source = "独立日演说（1821年7月4日）", TextEn = "But she goes not abroad, in search of monsters to destroy. She is the well-wisher to the freedom and independence of all. She is the champion and vindicator only of her own.", AuthorEn = "John Quincy Adams", SourceEn = "Address on U.S. Foreign Policy (4 July 1821)" },
                }
            },
            new EmergencyQuoteGroup
            {
                Id = "embargo_all",
                Name = "全球禁运（极端孤立）",
                BannedTags = new[] { "arcasia", "contana", "monarchy" },
                Priority = 100,
                Quotes = new[]
                {
                    new BudgetQuote { Text = "君主不该有别的目标或念头，也不该把别的东西当成本业，唯有战争、战争的规矩与纪律；因为这是属于统治者唯一的一门技艺，其力之大，不但能维系生而为君主的人，还常常使出身平民者升到那个位次。", Author = "尼可罗·马基雅维利", Source = "《君主论》第十四章", TextEn = "A prince ought to have no other aim or thought, nor select anything else for his study, than war and its rules and discipline; for this is the sole art that belongs to him who rules, and it is of such force that it not only upholds those who are born princes, but it often enables men to rise from a private station to that rank.", AuthorEn = "Niccolo Machiavelli", SourceEn = "The Prince, Chapter XIV" },
                    new BudgetQuote { Text = "自然状态是一切人反对一切人的战争。", Author = "托马斯·霍布斯", Source = "《利维坦》", TextEn = "The condition of man ... is a condition of war of everyone against everyone.", AuthorEn = "Thomas Hobbes", SourceEn = "Leviathan" },
                    new BudgetQuote { Text = "如果我们不能团结一致，我们必定会被一个个地送上绞刑架。", Author = "本杰明·富兰克林", Source = "1776年关于签署《独立宣言》的演讲", TextEn = "We must all hang together, or assuredly we shall all hang separately.", AuthorEn = "Benjamin Franklin", SourceEn = "Speech on the signing of the Declaration of Independence (1776)" },
                }
            },
        };
    }
}
