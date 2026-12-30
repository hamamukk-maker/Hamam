// شێوەگرتنی پیتە کۆردییەکان (سۆرانی) بۆ NGUI
// پیتەکان بەپێی شوێنیان لە وشەدا (تاکەکەوی / سەرەتا / ناوەند / کۆتا) و بە ڕیزی ڕاستەوخۆ (RTL) دەردەخات.
using System;
using System.Collections.Generic;
using System.Text;

public static class ArabicShaper
{
	private const int Dual = 0;
	private const int Right = 1;
	private const int NonJoining = 2;

	// بۆ هەر پیتێک: [جۆری بەستنەوە, تاکەکەوی, سەرەتا, ناوەند, کۆتا]
	private static readonly Dictionary<char, int[]> Table = new Dictionary<char, int[]>
	{
		{ 'ب', new int[5] { 0, 57344, 57345, 57346, 57347 } },
		{ 'پ', new int[5] { 0, 57348, 57349, 57350, 57351 } },
		{ 'ت', new int[5] { 0, 57352, 57353, 57354, 57355 } },
		{ 'ث', new int[5] { 0, 57356, 57357, 57358, 57359 } },
		{ 'ج', new int[5] { 0, 57360, 57361, 57362, 57363 } },
		{ 'چ', new int[5] { 0, 57364, 57365, 57366, 57367 } },
		{ 'ح', new int[5] { 0, 57368, 57369, 57370, 57371 } },
		{ 'خ', new int[5] { 0, 57372, 57373, 57374, 57375 } },
		{ 'س', new int[5] { 0, 57376, 57377, 57378, 57379 } },
		{ 'ش', new int[5] { 0, 57380, 57381, 57382, 57383 } },
		{ 'ص', new int[5] { 0, 57384, 57385, 57386, 57387 } },
		{ 'ض', new int[5] { 0, 57388, 57389, 57390, 57391 } },
		{ 'ط', new int[5] { 0, 57392, 57393, 57394, 57395 } },
		{ 'ظ', new int[5] { 0, 57396, 57397, 57398, 57399 } },
		{ 'ع', new int[5] { 0, 57400, 57401, 57402, 57403 } },
		{ 'غ', new int[5] { 0, 57404, 57405, 57406, 57407 } },
		{ 'ف', new int[5] { 0, 57408, 57409, 57410, 57411 } },
		{ 'ق', new int[5] { 0, 57412, 57413, 57414, 57415 } },
		{ 'ك', new int[5] { 0, 57416, 57417, 57418, 57419 } },
		{ 'گ', new int[5] { 0, 57420, 57421, 57422, 57423 } },
		{ 'ل', new int[5] { 0, 57424, 57425, 57426, 57427 } },
		{ 'ڵ', new int[5] { 0, 57428, 57429, 57430, 57431 } },
		{ 'م', new int[5] { 0, 57432, 57433, 57434, 57435 } },
		{ 'ن', new int[5] { 0, 57436, 57437, 57438, 57439 } },
		{ 'ڼ', new int[5] { 0, 57440, 57441, 57442, 57443 } },
		{ 'ه', new int[5] { 0, 57444, 57445, 57446, 57447 } },
		{ 'ھ', new int[5] { 0, 57448, 57449, 57450, 57451 } },
		{ 'ي', new int[5] { 0, 57452, 57453, 57454, 57455 } },
		{ 'ی', new int[5] { 0, 57456, 57457, 57458, 57459 } },
		{ 'ڤ', new int[5] { 0, 57460, 57461, 57462, 57463 } },
		{ 'د', new int[5] { 1, 57464, 57465, 57466, 57467 } },
		{ 'ذ', new int[5] { 1, 57468, 57469, 57470, 57471 } },
		{ 'ر', new int[5] { 1, 57472, 57473, 57474, 57475 } },
		{ 'ز', new int[5] { 1, 57476, 57477, 57478, 57479 } },
		{ 'ژ', new int[5] { 1, 57480, 57481, 57482, 57483 } },
		{ 'ڕ', new int[5] { 1, 57484, 57485, 57486, 57487 } },
		{ 'و', new int[5] { 1, 57488, 57489, 57490, 57491 } },
		{ 'ۆ', new int[5] { 1, 57492, 57493, 57494, 57495 } },
		{ 'ە', new int[5] { 1, 57496, 57497, 57498, 57499 } },
		{ 'ێ', new int[5] { 1, 57500, 57501, 57502, 57503 } },
		{ 'ى', new int[5] { 1, 57504, 57505, 57506, 57507 } },
		{ 'ا', new int[5] { 2, 57508, 57509, 57510, 57511 } },
		{ 'أ', new int[5] { 2, 57512, 57513, 57514, 57515 } },
		{ 'إ', new int[5] { 2, 57516, 57517, 57518, 57519 } },
		{ 'آ', new int[5] { 2, 57520, 57521, 57522, 57523 } },
		{ 'ئ', new int[5] { 2, 57524, 57525, 57526, 57527 } },
		{ 'ء', new int[5] { 2, 57528, 57529, 57530, 57531 } },
		{ 'ؤ', new int[5] { 2, 57532, 57533, 57534, 57535 } },
		{ 'ة', new int[5] { 2, 57536, 57537, 57538, 57539 } },
		{ '،', new int[5] { 2, 57540, 57541, 57542, 57543 } },
		{ '؛', new int[5] { 2, 57544, 57545, 57546, 57547 } },
		{ '؟', new int[5] { 2, 57548, 57549, 57550, 57551 } },
	};

	private static bool IsLetter(char c, out int[] info)
	{
		return Table.TryGetValue(c, out info);
	}

	private static bool IsNeutral(char c)
	{
		return c == ' ' || c == '\t' || c == ',' || c == '.' || c == ':' || c == ';' ||
			c == '!' || c == '?' || c == '-' || c == '،' || c == '؛' || c == '؟';
	}

	private static bool IsCombiningMark(char c)
	{
		return c == '\u0640' || (c >= '\u064B' && c <= '\u0652');
	}

	private static int PrevIndex(string s, int i)
	{
		for (int j = i - 1; j >= 0; j--)
		{
			if (!IsCombiningMark(s[j])) return j;
		}
		return -1;
	}

	private static int NextIndex(string s, int i)
	{
		for (int j = i + 1; j < s.Length; j++)
		{
			if (!IsCombiningMark(s[j])) return j;
		}
		return -1;
	}

	public static string Shape(string text)
	{
		if (string.IsNullOrEmpty(text)) return text;

		// ١) دیاریکردنی شێوەی هەر پیتێکی کۆردی
		StringBuilder shaped = new StringBuilder(text.Length);
		bool[] isKu = new bool[text.Length];
		for (int i = 0; i < text.Length; i++)
		{
			int[] info;
			if (IsLetter(text[i], out info))
			{
				int p = PrevIndex(text, i);
				int n = NextIndex(text, i);
				int[] prevInfo, nextInfo;
				bool joinPrev = p >= 0 && IsLetter(text[p], out prevInfo) && prevInfo[0] == Dual;
				bool joinNext = n >= 0 && IsLetter(text[n], out nextInfo) && (nextInfo[0] == Dual || nextInfo[0] == Right);
				int form;
				if (info[0] == NonJoining || info[0] == Right)
				{
					form = joinPrev ? 4 : 1;
				}
				else
				{
					form = !joinPrev ? (!joinNext ? 1 : 2) : (!joinNext ? 4 : 3);
				}
				int cp = info[form];
				if (cp != 0) { shaped.Append((char)cp); isKu[i] = true; continue; }
			}
			shaped.Append(text[i]);
		}

		// ٢) ڕێزگرتنی ڕاستەوخۆ (RTL) بە پاراستنی ژمارە و تەگەکانی ڕەنگ
		List<string> segments = new List<string>();
		List<bool> rtl = new List<bool>();
		StringBuilder cur = new StringBuilder();
		bool curRtl = false;
		bool hasCur = false;
		for (int i = 0; i < isKu.Length; i++)
		{
			bool b = isKu[i];
			if (hasCur && b != curRtl)
			{
				// بۆشایی/نیشانەی بێلایەن لە نێوان دوو پیتی کۆردیدا لەگەڵ بەشی کۆردی دەمێنێتەوە
				if (!b && curRtl && IsNeutral(shaped[i]) && segments.Count == rtl.Count)
				{
					cur.Append(shaped[i]);
					continue;
				}
				segments.Add(cur.ToString()); rtl.Add(curRtl);
				cur.Clear();
			}
			curRtl = b; hasCur = true;
			cur.Append(shaped[i]);
		}
		if (hasCur) { segments.Add(cur.ToString()); rtl.Add(curRtl); }

		StringBuilder result = new StringBuilder(text.Length);
		for (int i = segments.Count - 1; i >= 0; i--)
		{
			if (rtl[i])
			{
				string seg = segments[i];
				for (int j = seg.Length - 1; j >= 0; j--) result.Append(seg[j]);
			}
			else result.Append(segments[i]);
		}
		return result.ToString();
	}
}
