using System;
using System.Collections.Generic;

namespace Extra
{
	public class TextGame
	{
		public static Dictionary<TextKey, Translation> mTranslation;

		public static void Init()
		{
			if (mTranslation == null)
			{
				mTranslation = new Dictionary<TextKey, Translation>();
				try
				{
					mTranslation.Add(new TextKey("1TitleTip", "Here's a tip!"), new Translation("ئامۆژگارییەکت بۆ هەیە!", "ئامۆژگارییەکت بۆ هەیە!", "ئامۆژگارییەکت بۆ هەیە!", "ئامۆژگارییەکت بۆ هەیە!", "ئامۆژگارییەکت بۆ هەیە!"));
					mTranslation.Add(new TextKey("Label", "Missions"), new Translation("ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان"));
					mTranslation.Add(new TextKey("2Title", "2X MULTIPLIER"), new Translation("زۆرکەری 2 هێندە", "زۆرکەری 2 هێندە", "زۆرکەری 2 هێندە", "زۆرکەری 2 هێندە", "زۆرکەری 2 هێندە"));
					mTranslation.Add(new TextKey("Desc", "Affects all sounds and music"), new Translation("کاریگەری لەسەر هەموو دەنگ و موزیک هەیە", "کاریگەری لەسەر هەموو دەنگ و موزیک هەیە", "کاریگەری لەسەر هەموو دەنگ و موزیک هەیە", "کاریگەری لەسەر هەموو دەنگ و موزیک هەیە", "کاریگەری لەسەر هەموو دەنگ و موزیک هەیە"));
					mTranslation.Add(new TextKey("Title", "Boosts"), new Translation("بەهێزکەرەکان", "بەهێزکەرەکان", "بەهێزکەرەکان", "بەهێزکەرەکان", "بەهێزکەرەکان"));
					mTranslation.Add(new TextKey("Title", "Buy"), new Translation("بکڕە", "بکڕە", "بکڕە", "بکڕە", "بکڕە"));
					mTranslation.Add(new TextKey("Title", "Characters"), new Translation("کارەکتەرەکان", "کارەکتەرەکان", "کارەکتەرەکان", "کارەکتەرەکان", "کارەکتەرەکان"));
					mTranslation.Add(new TextKey("2Title", "COIN MAGNET"), new Translation("موگناتیسی دراو", "موگناتیسی دراو", "موگناتیسی دراو", "موگناتیسی دراو", "موگناتیسی دراو"));
					mTranslation.Add(new TextKey("3CollectLabel", "Collect letters"), new Translation("پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە"));
					mTranslation.Add(new TextKey("3CollectLabel", "Collect Letters"), new Translation("پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە", "پیتەکان کۆبکەرەوە"));
					mTranslation.Add(new TextKey("bottomLabel", "Come back and win: "), new Translation("بگەڕێوە و براوە بە: ", "بگەڕێوە و براوە بە: ", "بگەڕێوە و براوە بە: ", "بگەڕێوە و براوە بە: ", "بگەڕێوە و براوە بە: "));
					mTranslation.Add(new TextKey("bottomLabel", "Come back and win:"), new Translation("بگەڕێوە و براوە بە:", "بگەڕێوە و براوە بە:", "بگەڕێوە و براوە بە:", "بگەڕێوە و براوە بە:", "بگەڕێوە و براوە بە:"));
					mTranslation.Add(new TextKey("1title", "Daily Challenge"), new Translation("ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە"));
					mTranslation.Add(new TextKey("Label", "Daily Challenge"), new Translation("ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە", "ئاستەنگی ڕۆژانە"));
					mTranslation.Add(new TextKey("line", "Daily Challenge #complete"), new Translation("ئاستەنگی ڕۆژانە#تەواو بوو", "ئاستەنگی ڕۆژانە#تەواو بوو", "ئاستەنگی ڕۆژانە#تەواو بوو", "ئاستەنگی ڕۆژانە#تەواو بوو", "ئاستەنگی ڕۆژانە#تەواو بوو"));
					mTranslation.Add(new TextKey("1DayLabel", "Today"), new Translation("ئەمڕۆ", "ئەمڕۆ", "ئەمڕۆ", "ئەمڕۆ", "ئەمڕۆ"));
					mTranslation.Add(new TextKey("1DayLabel", "Day 1"), new Translation("ڕۆژی 1", "ڕۆژی 1", "ڕۆژی 1", "ڕۆژی 1", "ڕۆژی 1"));
					mTranslation.Add(new TextKey("1DayLabel", "Day 2"), new Translation("ڕۆژی 2", "ڕۆژی 2", "ڕۆژی 2", "ڕۆژی 2", "ڕۆژی 2"));
					mTranslation.Add(new TextKey("1DayLabel", "Day 3"), new Translation("ڕۆژی 3", "ڕۆژی 3", "ڕۆژی 3", "ڕۆژی 3", "ڕۆژی 3"));
					mTranslation.Add(new TextKey("1DayLabel", "Day 4"), new Translation("ڕۆژی 4", "ڕۆژی 4", "ڕۆژی 4", "ڕۆژی 4", "ڕۆژی 4"));
					mTranslation.Add(new TextKey("5DayLabel", "Day 5+"), new Translation("ڕۆژی 5+", "ڕۆژی 5+", "ڕۆژی 5+", "ڕۆژی 5+", "ڕۆژی 5+"));
					mTranslation.Add(new TextKey("Message", "Double Tap for*#Hoverboard"), new Translation("دوو جار لێبدە بۆ*#هۆڤەربۆرد", "دوو جار لێبدە بۆ*#هۆڤەربۆرد", "دوو جار لێبدە بۆ*#هۆڤەربۆرد", "دوو جار لێبدە بۆ*#هۆڤەربۆرد", "دوو جار لێبدە بۆ*#هۆڤەربۆرد"));
					mTranslation.Add(new TextKey("desc2", "Double tap to activate when running."), new Translation("لە کاتی ڕاکردندا دوو جار لێبدە بۆ چالاککردن.", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ چالاککردن.", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ چالاککردن.", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ چالاککردن.", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ چالاککردن."));
					mTranslation.Add(new TextKey("2Tip", "Earn coins for your friends#by making multiple runs!"), new Translation("بۆ هاوڕێیانت دراو بەدەستبهێنە#بە چەند ڕاکردنێک!", "بۆ هاوڕێیانت دراو بەدەستبهێنە#بە چەند ڕاکردنێک!", "بۆ هاوڕێیانت دراو بەدەستبهێنە#بە چەند ڕاکردنێک!", "بۆ هاوڕێیانت دراو بەدەستبهێنە#بە چەند ڕاکردنێک!", "بۆ هاوڕێیانت دراو بەدەستبهێنە#بە چەند ڕاکردنێک!"));
					mTranslation.Add(new TextKey("Message", "Fresh Moves!"), new Translation("جووڵەی نوێ!", "جووڵەی نوێ!", "جووڵەی نوێ!", "جووڵەی نوێ!", "جووڵەی نوێ!"));
					mTranslation.Add(new TextKey("Label1", "Get"), new Translation("وەربگرە", "وەربگرە", "وەربگرە", "وەربگرە", "وەربگرە"));
					mTranslation.Add(new TextKey("2Title", "HEADSTART"), new Translation("پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک"));
					mTranslation.Add(new TextKey("Title", "Home"), new Translation("سەرەکی", "سەرەکی", "سەرەکی", "سەرەکی", "سەرەکی"));
					mTranslation.Add(new TextKey("1Title", "Hoverboard"), new Translation("هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد"));
					mTranslation.Add(new TextKey("2Title", "HOVERBOARD"), new Translation("هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد", "هۆڤەربۆرد"));
					mTranslation.Add(new TextKey("3Desc", "Increases the duration of the Coin Magnet pickup."), new Translation("ماوەی وەرگرتنی موگناتیسی دراو زیاد دەکات.", "ماوەی وەرگرتنی موگناتیسی دراو زیاد دەکات.", "ماوەی وەرگرتنی موگناتیسی دراو زیاد دەکات.", "ماوەی وەرگرتنی موگناتیسی دراو زیاد دەکات.", "ماوەی وەرگرتنی موگناتیسی دراو زیاد دەکات."));
					mTranslation.Add(new TextKey("3Desc", "Increases the duration of the Double Multiplier pickup."), new Translation("ماوەی وەرگرتنی زۆرکەری دوو هێندە زیاد دەکات.", "ماوەی وەرگرتنی زۆرکەری دوو هێندە زیاد دەکات.", "ماوەی وەرگرتنی زۆرکەری دوو هێندە زیاد دەکات.", "ماوەی وەرگرتنی زۆرکەری دوو هێندە زیاد دەکات.", "ماوەی وەرگرتنی زۆرکەری دوو هێندە زیاد دەکات."));
					mTranslation.Add(new TextKey("3Desc", "Increases the duration of the Spray Can Jetpack pickup."), new Translation("ماوەی وەرگرتنی جێتپاکی سپرەی زیاد دەکات.", "ماوەی وەرگرتنی جێتپاکی سپرەی زیاد دەکات.", "ماوەی وەرگرتنی جێتپاکی سپرەی زیاد دەکات.", "ماوەی وەرگرتنی جێتپاکی سپرەی زیاد دەکات.", "ماوەی وەرگرتنی جێتپاکی سپرەی زیاد دەکات."));
					mTranslation.Add(new TextKey("3Desc", "Increases the duration of the Super Sneakers."), new Translation("ماوەی پێڵاوی بەهێز زیاد دەکات.", "ماوەی پێڵاوی بەهێز زیاد دەکات.", "ماوەی پێڵاوی بەهێز زیاد دەکات.", "ماوەی پێڵاوی بەهێز زیاد دەکات.", "ماوەی پێڵاوی بەهێز زیاد دەکات."));
					mTranslation.Add(new TextKey("1name", "Jake"), new Translation("جەیک", "جەیک", "جەیک", "جەیک", "جەیک"));
					mTranslation.Add(new TextKey("2Title", "JETPACK"), new Translation("جێتپاک", "جێتپاک", "جێتپاک", "جێتپاک", "جێتپاک"));
					mTranslation.Add(new TextKey("3Loading", "LOADING..."), new Translation("بارکردن...", "بارکردن...", "بارکردن...", "بارکردن...", "بارکردن..."));
					mTranslation.Add(new TextKey("2Title", "MEGA HEADSTART"), new Translation("پێشدەستپێکی مێگا", "پێشدەستپێکی مێگا", "پێشدەستپێکی مێگا", "پێشدەستپێکی مێگا", "پێشدەستپێکی مێگا"));
					mTranslation.Add(new TextKey("Title", "Menu"), new Translation("مێنیو", "مێنیو", "مێنیو", "مێنیو", "مێنیو"));
					mTranslation.Add(new TextKey("line2", "Mission Complete"), new Translation("ئەرک تەواو بوو", "ئەرک تەواو بوو", "ئەرک تەواو بوو", "ئەرک تەواو بوو", "ئەرک تەواو بوو"));
					mTranslation.Add(new TextKey("line", "Mission Set#complete"), new Translation("کۆمەڵەی ئەرکەکان#تەواو بوو", "کۆمەڵەی ئەرکەکان#تەواو بوو", "کۆمەڵەی ئەرکەکان#تەواو بوو", "کۆمەڵەی ئەرکەکان#تەواو بوو", "کۆمەڵەی ئەرکەکان#تەواو بوو"));
					mTranslation.Add(new TextKey("1mainTitle", "Missions"), new Translation("ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان"));
					mTranslation.Add(new TextKey("11missiondescr", "Missions can be Skipped in the Shop"), new Translation("دەتوانیت ئەرکەکان لە فرۆشگا تێپەڕێنیت", "دەتوانیت ئەرکەکان لە فرۆشگا تێپەڕێنیت", "دەتوانیت ئەرکەکان لە فرۆشگا تێپەڕێنیت", "دەتوانیت ئەرکەکان لە فرۆشگا تێپەڕێنیت", "دەتوانیت ئەرکەکان لە فرۆشگا تێپەڕێنیت"));
					mTranslation.Add(new TextKey("10Missions Label", "Missions"), new Translation("ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان", "ئەرکەکان"));
					mTranslation.Add(new TextKey("4rewardTextLine2", "Multiplier"), new Translation("زۆرکەر", "زۆرکەر", "زۆرکەر", "زۆرکەر", "زۆرکەر"));
					mTranslation.Add(new TextKey("4rewardTextLine2Shadow", "Multiplier"), new Translation("زۆرکەر", "زۆرکەر", "زۆرکەر", "زۆرکەر", "زۆرکەر"));
					mTranslation.Add(new TextKey("2Title", "MYSTERY BOX"), new Translation("سندووقی نهێنی", "سندووقی نهێنی", "سندووقی نهێنی", "سندووقی نهێنی", "سندووقی نهێنی"));
					mTranslation.Add(new TextKey("topLabel", "NEXT CHALLENGE IN"), new Translation("ئاستەنگی داهاتوو لە", "ئاستەنگی داهاتوو لە", "ئاستەنگی داهاتوو لە", "ئاستەنگی داهاتوو لە", "ئاستەنگی داهاتوو لە"));
					mTranslation.Add(new TextKey("HaveAmount", "Opens immediately"), new Translation("دەستبەجێ دەکرێتەوە", "دەستبەجێ دەکرێتەوە", "دەستبەجێ دەکرێتەوە", "دەستبەجێ دەکرێتەوە", "دەستبەجێ دەکرێتەوە"));
					mTranslation.Add(new TextKey("Play Label", "PLAY"), new Translation("یاری بکە", "یاری بکە", "یاری بکە", "یاری بکە", "یاری بکە"));
					mTranslation.Add(new TextKey("Resume label", "RESUME"), new Translation("بەردەوام بە", "بەردەوام بە", "بەردەوام بە", "بەردەوام بە", "بەردەوام بە"));
					mTranslation.Add(new TextKey("3rewardTitle", "REWARD"), new Translation("خەڵات", "خەڵات", "خەڵات", "خەڵات", "خەڵات"));
					mTranslation.Add(new TextKey("3rewardTitleShadow", "REWARD"), new Translation("خەڵات", "خەڵات", "خەڵات", "خەڵات", "خەڵات"));
					mTranslation.Add(new TextKey("4MissionGoalLine2", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("4MissionGoalLine2Shadow", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("4rewardTextLine1", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("4rewardTextLine1Shadow", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("bestLabel", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("ScoreLabel", "Score"), new Translation("خاڵ", "خاڵ", "خاڵ", "خاڵ", "خاڵ"));
					mTranslation.Add(new TextKey("text", "SELECT"), new Translation("هەڵبژێرە", "هەڵبژێرە", "هەڵبژێرە", "هەڵبژێرە", "هەڵبژێرە"));
					mTranslation.Add(new TextKey("text", "SELECTED"), new Translation("هەڵبژێردراو", "هەڵبژێردراو", "هەڵبژێردراو", "هەڵبژێردراو", "هەڵبژێردراو"));
					mTranslation.Add(new TextKey("Title", "Settings"), new Translation("ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان"));
					mTranslation.Add(new TextKey("3Title", "Settings"), new Translation("ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان", "ڕێکخستنەکان"));
					mTranslation.Add(new TextKey("000", "Single Use"), new Translation("تەنیا یەک جار", "تەنیا یەک جار", "تەنیا یەک جار", "تەنیا یەک جار", "تەنیا یەک جار"));
					mTranslation.Add(new TextKey("Title", "Sound ON"), new Translation("دەنگ: کراوە", "دەنگ: کراوە", "دەنگ: کراوە", "دەنگ: کراوە", "دەنگ: کراوە"));
					mTranslation.Add(new TextKey("Title", "Sound OFF"), new Translation("دەنگ: کوژراو", "دەنگ: کوژراو", "دەنگ: کوژراو", "دەنگ: کوژراو", "دەنگ: کوژراو"));
					mTranslation.Add(new TextKey("CountdownStartingLabel", "Starting in"), new Translation("دەستپێدەکات لە", "دەستپێدەکات لە", "دەستپێدەکات لە", "دەستپێدەکات لە", "دەستپێدەکات لە"));
					mTranslation.Add(new TextKey("6RewardLabel", "Super Mystery Box!"), new Translation("سندووقی نهێنیی سوپەر!", "سندووقی نهێنیی سوپەر!", "سندووقی نهێنیی سوپەر!", "سندووقی نهێنیی سوپەر!", "سندووقی نهێنیی سوپەر!"));
					mTranslation.Add(new TextKey("2Title", "SUPER SNEAKERS"), new Translation("پێڵاوی بەهێز", "پێڵاوی بەهێز", "پێڵاوی بەهێز", "پێڵاوی بەهێز", "پێڵاوی بەهێز"));
					mTranslation.Add(new TextKey("ContinueLabel", "Tap to continue"), new Translation("لێبدە بۆ بەردەوامبوون", "لێبدە بۆ بەردەوامبوون", "لێبدە بۆ بەردەوامبوون", "لێبدە بۆ بەردەوامبوون", "لێبدە بۆ بەردەوامبوون"));
					mTranslation.Add(new TextKey("ContinueLabel", "Tap to open"), new Translation("لێبدە بۆ کردنەوە", "لێبدە بۆ کردنەوە", "لێبدە بۆ کردنەوە", "لێبدە بۆ کردنەوە", "لێبدە بۆ کردنەوە"));
					mTranslation.Add(new TextKey("Tap to play", "Tap to play"), new Translation("لێبدە بۆ یاریکردن", "لێبدە بۆ یاریکردن", "لێبدە بۆ یاریکردن", "لێبدە بۆ یاریکردن", "لێبدە بۆ یاریکردن"));
					mTranslation.Add(new TextKey("008", "Upgrades"), new Translation("بەرزکردنەوەکان", "بەرزکردنەوەکان", "بەرزکردنەوەکان", "بەرزکردنەوەکان", "بەرزکردنەوەکان"));
					mTranslation.Add(new TextKey("Label", "View Prizes"), new Translation("خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە"));
					mTranslation.Add(new TextKey("Title", "View Prizes"), new Translation("خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە", "خەڵاتەکان ببینە"));
					mTranslation.Add(new TextKey("Message", "You rock! Now GO!"), new Translation("نایابیت! ئێستا بڕۆ!", "نایابیت! ئێستا بڕۆ!", "نایابیت! ئێستا بڕۆ!", "نایابیت! ئێستا بڕۆ!", "نایابیت! ئێستا بڕۆ!"));
					mTranslation.Add(new TextKey("3Desc", "Skip ahead 1000 meters in a run."), new Translation("لە ڕاکردنێکدا 1000 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 1000 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 1000 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 1000 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 1000 مەتر پێشبکەوە."));
					mTranslation.Add(new TextKey("3Desc", "Skip ahead 250 meters in a run."), new Translation("لە ڕاکردنێکدا 250 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 250 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 250 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 250 مەتر پێشبکەوە.", "لە ڕاکردنێکدا 250 مەتر پێشبکەوە."));
					mTranslation.Add(new TextKey("3Desc", "Protect yourself from crashing for 30 seconds. Activate by double tapping."), new Translation("بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە. بە دوو جار لێدان چالاکی بکە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە. بە دوو جار لێدان چالاکی بکە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە. بە دوو جار لێدان چالاکی بکە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە. بە دوو جار لێدان چالاکی بکە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە. بە دوو جار لێدان چالاکی بکە."));
					mTranslation.Add(new TextKey("desc", "Protect yourself from crashing for 30 seconds."), new Translation("بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە.", "بۆ ماوەی 30 چرکە خۆت لە پێکدادان بپارێزە."));
					mTranslation.Add(new TextKey("3Title", "Prizes"), new Translation("خەڵاتەکان", "خەڵاتەکان", "خەڵاتەکان", "خەڵاتەکان", "خەڵاتەکان"));
					mTranslation.Add(new TextKey("4subTitle", "found in Mystery Box"), new Translation("لە سندووقی نهێنیدا دۆزراوەتەوە", "لە سندووقی نهێنیدا دۆزراوەتەوە", "لە سندووقی نهێنیدا دۆزراوەتەوە", "لە سندووقی نهێنیدا دۆزراوەتەوە", "لە سندووقی نهێنیدا دۆزراوەتەوە"));
					mTranslation.Add(new TextKey("coinsLabel", "100 000 coins!"), new Translation("100 000 دراو!", "100 000 دراو!", "100 000 دراو!", "100 000 دراو!", "100 000 دراو!"));
					mTranslation.Add(new TextKey("TitleLabel", "Jackpot!"), new Translation("خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!"));
					mTranslation.Add(new TextKey("TitleLabelShadow", "Jackpot!"), new Translation("خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!", "خەڵاتی گەورە!"));
					mTranslation.Add(new TextKey("coinsLabelShadow", "100 000 coins!"), new Translation("100 000 دراو!", "100 000 دراو!", "100 000 دراو!", "100 000 دراو!", "100 000 دراو!"));
					mTranslation.Add(new TextKey("1prize1topLabel", "Mega"), new Translation("مێگا", "مێگا", "مێگا", "مێگا", "مێگا"));
					mTranslation.Add(new TextKey("2prize1botLabel", "Headstart"), new Translation("پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک"));
					mTranslation.Add(new TextKey("2prize2botLabel", "coins"), new Translation("دراو", "دراو", "دراو", "دراو", "دراو"));
					mTranslation.Add(new TextKey("1prize2Label", "Trophies"), new Translation("جامەکان", "جامەکان", "جامەکان", "جامەکان", "جامەکان"));
					mTranslation.Add(new TextKey("0titleLabel", "Rare"), new Translation("دەگمەن", "دەگمەن", "دەگمەن", "دەگمەن", "دەگمەن"));
					mTranslation.Add(new TextKey("1prize2Label", "Up to 10"), new Translation("تا 10", "تا 10", "تا 10", "تا 10", "تا 10"));
					mTranslation.Add(new TextKey("1prize2Label", "Hoverboards"), new Translation("هۆڤەربۆردەکان", "هۆڤەربۆردەکان", "هۆڤەربۆردەکان", "هۆڤەربۆردەکان", "هۆڤەربۆردەکان"));
					mTranslation.Add(new TextKey("1prize2Label", "Headstart"), new Translation("پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک", "پێشدەستپێک"));
					mTranslation.Add(new TextKey("1prize2Label", "Up to 1500"), new Translation("تا 1500", "تا 1500", "تا 1500", "تا 1500", "تا 1500"));
					mTranslation.Add(new TextKey("1prize2Label", "coins"), new Translation("دراو", "دراو", "دراو", "دراو", "دراو"));
					mTranslation.Add(new TextKey("0titleLabel", "Special"), new Translation("تایبەت", "تایبەت", "تایبەت", "تایبەت", "تایبەت"));
					mTranslation.Add(new TextKey("0titleLabel", "Common"), new Translation("ئاسایی", "ئاسایی", "ئاسایی", "ئاسایی", "ئاسایی"));
					mTranslation.Add(new TextKey("callout_label2", "Boards?"), new Translation("تەختە؟", "تەختە؟", "تەختە؟", "تەختە؟", "تەختە؟"));
					mTranslation.Add(new TextKey("callout_label", "Out of"), new Translation("لە", "لە", "لە", "لە", "لە"));
					mTranslation.Add(new TextKey("solution_label", "Here's 3 to#get you going!"), new Translation("ئەمە 3 دانەیە بۆ#دەستپێکردنت!", "ئەمە 3 دانەیە بۆ#دەستپێکردنت!", "ئەمە 3 دانەیە بۆ#دەستپێکردنت!", "ئەمە 3 دانەیە بۆ#دەستپێکردنت!", "ئەمە 3 دانەیە بۆ#دەستپێکردنت!"));
					mTranslation.Add(new TextKey("label2", "SURF AWAY from trouble!"), new Translation("بە خێرایی لە تەنگەژە دووربکەوە!", "بە خێرایی لە تەنگەژە دووربکەوە!", "بە خێرایی لە تەنگەژە دووربکەوە!", "بە خێرایی لە تەنگەژە دووربکەوە!", "بە خێرایی لە تەنگەژە دووربکەوە!"));
					mTranslation.Add(new TextKey("label2a", "Boards save you from crashing"), new Translation("تەختەکان لە پێکدادان دەتپارێزن", "تەختەکان لە پێکدادان دەتپارێزن", "تەختەکان لە پێکدادان دەتپارێزن", "تەختەکان لە پێکدادان دەتپارێزن", "تەختەکان لە پێکدادان دەتپارێزن"));
					mTranslation.Add(new TextKey("label3", "Have another GO!"), new Translation("جارێکی تریش هەوڵبدەرەوە!", "جارێکی تریش هەوڵبدەرەوە!", "جارێکی تریش هەوڵبدەرەوە!", "جارێکی تریش هەوڵبدەرەوە!", "جارێکی تریش هەوڵبدەرەوە!"));
					mTranslation.Add(new TextKey("label3a", "Get a flying start with 3 FREE Boards"), new Translation("بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە", "بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە", "بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە", "بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە", "بە 3 تەختەی خۆڕایی دەستپێکێکی فڕیوت بۆ دەستەبەر بکە"));
					mTranslation.Add(new TextKey("label4", "Where can I get MORE?"), new Translation("لە کوێ دەتوانم زیاتر بەدەست بهێنم؟", "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟", "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟", "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟", "لە کوێ دەتوانم زیاتر بەدەست بهێنم؟"));
					mTranslation.Add(new TextKey("label4a", "Get Hoverboards in the Shop"), new Translation("هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە", "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە", "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە", "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە", "هۆڤەربۆرد لە فرۆشگا بەدەستبهێنە"));
					mTranslation.Add(new TextKey("buttonText", "Get 3 Free!"), new Translation("3 دانەی خۆڕایی وەربگرە!", "3 دانەی خۆڕایی وەربگرە!", "3 دانەی خۆڕایی وەربگرە!", "3 دانەی خۆڕایی وەربگرە!", "3 دانەی خۆڕایی وەربگرە!"));
					mTranslation.Add(new TextKey("Title", "Coins"), new Translation("دراوەکان", "دراوەکان", "دراوەکان", "دراوەکان", "دراوەکان"));
					mTranslation.Add(new TextKey("line1", "You unlocked"), new Translation("تۆ بەدەستت هێنا:", "تۆ بەدەستت هێنا:", "تۆ بەدەستت هێنا:", "تۆ بەدەستت هێنا:", "تۆ بەدەستت هێنا:"));
					mTranslation.Add(new TextKey("subLabel", "Double tap while running to activate crash protection"), new Translation("لە کاتی ڕاکردندا دوو جار لێبدە بۆ پاراستن لە پێکدادان", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ پاراستن لە پێکدادان", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ پاراستن لە پێکدادان", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ پاراستن لە پێکدادان", "لە کاتی ڕاکردندا دوو جار لێبدە بۆ پاراستن لە پێکدادان"));
					mTranslation.Add(new TextKey("subLabel", "Activate at the beginning of a game to get a mega headstart"), new Translation("لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێکی مێگا", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێکی مێگا", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێکی مێگا", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێکی مێگا", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێکی مێگا"));
					mTranslation.Add(new TextKey("subLabel", "Activate at the beginning of a game to get a headstart"), new Translation("لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێک", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێک", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێک", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێک", "لە سەرەتای یارییەکەدا چالاکی بکە بۆ پێشدەستپێکێک"));
					mTranslation.Add(new TextKey("4Price", "Full"), new Translation("پڕ", "پڕ", "پڕ", "پڕ", "پڕ"));
					mTranslation.Add(new TextKey("0get", "GET"), new Translation("وەربگرە", "وەربگرە", "وەربگرە", "وەربگرە", "وەربگرە"));
					mTranslation.Add(new TextKey("2from", "FROM"), new Translation("لە", "لە", "لە", "لە", "لە"));
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
