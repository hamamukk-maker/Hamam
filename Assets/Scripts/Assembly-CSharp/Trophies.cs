using System.Collections.Generic;

public class Trophies
{
	public enum TrophyObtainSource
	{
		Mysterybox = 0,
		Mission = 1
	}

	public enum Trophy
	{
		diamond = 0,
		goldbar = 1,
		goldChainClock = 2,
		goldChainDollar = 3,
		goldSkull = 4,
		headphones = 5,
		lpBlack = 6,
		tapeBlack = 7
	}

	public const int NUMBER_OF_TROPHIES_FOR_FIRST_ACHIEVEMENT = 8;

	public static readonly Dictionary<Trophy, TrophyData> trophyData = new Dictionary<Trophy, TrophyData>
	{
		{
			Trophy.diamond,
			new TrophyData
			{
				name = "Gemstone",
				description = "شایەنی مۆزەخانەیە!",
				spriteUnlocked = "trophy_diamond"
			}
		},
		{
			Trophy.goldbar,
			new TrophyData
			{
				name = "شەمشەی زێڕ",
				description = "Directly from Fort Knox.",
				spriteUnlocked = "trophy_gold"
			}
		},
		{
			Trophy.goldChainClock,
			new TrophyData
			{
				name = "کاتژمێری شیک",
				description = "ستایلەکەت پیشان بدە!",
				spriteUnlocked = "trophy_goldChainClock"
			}
		},
		{
			Trophy.goldChainDollar,
			new TrophyData
			{
				name = "زنجیری دۆلار",
				description = "Bring some bling to the party.",
				spriteUnlocked = "trophy_goldChainDollar"
			}
		},
		{
			Trophy.goldSkull,
			new TrophyData
			{
				name = "کاغەزگر",
				description = "A little Gold Sapiens.",
				spriteUnlocked = "trophy_goldSkull"
			}
		},
		{
			Trophy.headphones,
			new TrophyData
			{
				name = "Headphones",
				description = "Groove is in the heart.",
				spriteUnlocked = "trophy_headphones"
			}
		},
		{
			Trophy.lpBlack,
			new TrophyData
			{
				name = "تۆماری پلاتینیۆم",
				description = "ڕیتمەکە بگەڕێنەوە!",
				spriteUnlocked = "trophy_lpBlack"
			}
		},
		{
			Trophy.tapeBlack,
			new TrophyData
			{
				name = "تۆپی کاسێت",
				description = "Retro musicology.",
				spriteUnlocked = "trophy_tapeBlack"
			}
		}
	};
}
