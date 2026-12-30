using System.Collections;
using Extra;
using UnityEngine;

public class LoadLevelCtrl : MonoBehaviour
{
	[SerializeField]
	private GameObject backrender;

	private AsyncOperation asyncMerge;

	[SerializeField]
	private GameObject notebookPrefab;

	private GameObject notebook;

	[SerializeField]
	private UILabel titleTipLabel;

	[SerializeField]
	private UILabel tipLabel;

	[SerializeField]
	private UISlider slider;

	[SerializeField]
	private UISprite foreground;

	[SerializeField]
	private UITexture splash;

	[SerializeField]
	private Transform backgroundAnchor;

	private float sliderSteps;

	[SerializeField]
	private UIFont[] usedFonts;

	[SerializeField]
	private UIFont[] lowResFonts;

	[SerializeField]
	private UIFont[] highResFonts;

	[SerializeField]
	private float inspectorProgress;

	private string[] tipArray = new string[33]
	{
		"لەسەر شەمەندەفەرەکان بمێنەوە\\nبۆ دیمەنێکی باشتر\\nلەوەی دێت!", "لە هەوادا بەرەو خوارەوە خشێنە\\nبۆ هەڵوەشاندنەوەی بازدان\\nو بەکارهێنانی پێڵاوی بەهێز!", "زۆرکەری 2 هێندە وەربگرە\\nبۆ دوو هێندەکردنی ئەو خاڵەی بەدەستی دەهێنیت!", "بەسەر بەربەستەکانەوە بازبدە، لە شەمەندەفەر دووربکەوە\\n- و مەهێڵە\\nپشکنەر تۆ بگرێت!", "بەسەر شەمەندەفەرەکانەوە بڕۆ\\nتا دەتوانیت دوور\\nبۆ تۆمارکردنی خاڵی بەرزی نوێ!", "بەهێزکەری دراوی دوو هێندە وەربگرە\\nبۆ زیادکردنی هەموو دراوێک!", "کارەکتەرە دڵخوازەکانت بدۆزەوە\\nلە فرۆشگادا!", "هەموو ڕۆژێک ئاستەنگی ڕۆژانە تەواو بکە\\nو خەڵاتەکەت زیاد بکە!", "بەهێزکەرە دڵخوازەکانت لە فرۆشگا\\nبەرز بکەرەوە\\nتا درێژتر بمێننەوە!", "بە هاوڕێیانت هەڵبەزێنە\\nکاتێک خاڵی بەرزتریان تێپەڕاند!",
		"لەگەڵ هاوڕێیانت لە فەیسبوک بەشداربە\\nو لێهاتووییت پیشان بدە!", "ئەرکەکان تەواو بکە\\nبۆ زیادکردنی زۆرکەر\\nتا x30!", "گەیشتیتە زۆرکەری 30؟\\nئەرکی زیاتر تەواو بکە\\nبۆ سندووقی نهێنیی سوپەر!", "بۆ هاوڕێیانت دراو بەدەستبهێنە\\nبە چەند ڕاکردنێک!", "بچۆ بۆ شاشەی هاوڕێیان\\nبۆ وەرگرتنی خەڵاتی دراو\\nلە هاوڕێیانتەوە!", "لە ناوەڕاستی هەوادا ڕێڕەو بگۆڕە\\nبۆ دوورکەوتنەوە لە شەمەندەفەر\\nلە کاتی کۆتاییدا!", "دوو جار لەسەر شاشەکە لێبدە\\nبۆ وەرگرتنی هۆڤەربۆرد!", "هۆڤەربۆردەکان بەکاربهێنە\\nبۆ دوورکەوتنەوە لە پێکدادان!", "جامە نهێنییەکان بدۆزەوە\\nلە سندووقە نهێنییەکاندا!", "بگە بە سەرەوەی\\nلیستی پێشەنگان\\nبە زیادکردنی زۆرکەرت!",
		"سندووقە نهێنییەکان بکەرەوە\\n- بۆ خەڵاتی گەورە هەوڵبدە!", "ئەو پیتانە بگرە\\nبۆ تەواوکردنی ئاستەنگی ڕۆژانە!", "بەسەر شەمەندەفەرەکانەوە بڕۆ\\nبۆ دیمەنێکی باشتر!", "جێتپاکە ڕەنگاوییەکەت لەبەر بکە\\nبۆ فڕین بە شێوازێکی جوان!", "زۆرکەری 2 هێندە\\nبە کاتی زۆرکەرت\\nدوو هێندە دەکات!", "ئەرکەکان لە فرۆشگا تێپەڕێنە!", "پێڵاوی بەهێزی بازدەر بەکاربهێنە\\nبۆ بازدان بەسەر\\nشەمەندەفەردا!", "لە ناوەڕاستی هەوادا بەرەو خوارەوە خشێنە\\nبۆ بەکارهێنانی پێڵاوی بەهێز!", "پێشدەستپێکەکان بەکاربهێنە\\nبۆ یارمەتیدانت!", "تریکی بەدەستبهێنە\\nبە کۆکردنەوەی تۆکنی\\n دیاریکراوی کارەکتەر!",
		"فرێش بەدەستبهێنە\\nبە کۆکردنەوەی تۆکنی\\n دیاریکراوی کارەکتەر!", "سپایک بەدەستبهێنە\\nبە کۆکردنەوەی تۆکنی\\n دیاریکراوی کارەکتەر!", "یوتانی بەدەستبهێنە\\nبە کۆکردنەوەی تۆکنی\\n دیاریکراوی کارەکتەر!"
	};

	private float progress;

	private bool sendDebug;

	private float freezetime;

	public static float continueTime = 99999f;

	private float fakeProgress
	{
		get
		{
			float num = 0f;
			num += progress * 0.5f;
			if (progress > 0.74f)
			{
				num += (progress - 0.74f) * 3.7f;
			}
			return num;
		}
	}

	private void Awake()
	{
		tipArray = Text.SetTips(tipArray);
		Object.DontDestroyOnLoad(base.transform.gameObject);
		sliderSteps = (int)slider.fullSize.x * 2;
		splash.mainTexture = Resources.Load("Textures/splashScreen") as Texture;
		if (DeviceInfo.isHighres)
		{
			for (int i = 0; i < usedFonts.Length; i++)
			{
				usedFonts[i].replacement = highResFonts[i];
			}
		}
		else
		{
			for (int j = 0; j < usedFonts.Length; j++)
			{
				usedFonts[j].replacement = lowResFonts[j];
			}
		}
	}

	private void Update()
	{
		LoadBar();
	}

	private string GetTip()
	{
		return tipArray[Random.Range(0, tipArray.Length)];
	}

	private IEnumerator Start()
	{
		notebook = Object.Instantiate(notebookPrefab) as GameObject;
		Utility.SetLayerRecursively(notebook.transform, tipLabel.gameObject.layer);
		notebook.transform.parent = backgroundAnchor;
		notebook.transform.localScale = Vector3.one;
		notebook.transform.localPosition = tipLabel.cachedTransform.localPosition - new Vector3(0f, 400f, 0f);
		notebook.GetComponent<UIPanel>().widgetsAreStatic = false;
		titleTipLabel.text = "ئامۆژگارییەکت بۆ هەیە!";
		tipLabel.text = GetTip();
		notebook.GetComponent<UIPanel>().BroadcastMessage("CreatePanel", SendMessageOptions.DontRequireReceiver);
		tipLabel.panel.Refresh();
		asyncMerge = Application.LoadLevelAdditiveAsync("Merge");
		StartCoroutine(Progress());
		yield return asyncMerge;
		Debug.Log("Merge Level Loaded " + Time.frameCount);
	}

	private IEnumerator Progress()
	{
		while (!asyncMerge.isDone)
		{
			progress = 0f;
			if (asyncMerge != null)
			{
				progress = asyncMerge.progress;
			}
			if (progress > 0.89f && !sendDebug)
			{
				freezetime = Time.realtimeSinceStartup;
				sendDebug = true;
			}
			yield return null;
		}
		Debug.Log("FROZEN TIMER:" + freezetime + ", FROZEN DELTATIME:" + (Time.realtimeSinceStartup - freezetime));
		Transform[] componentsInChildren = GameObject.Find("cameraRig_startGame").GetComponentsInChildren<Transform>(true);
		foreach (Transform child in componentsInChildren)
		{
			if (child.name != "Main Camera")
			{
				child.parent = Camera.main.transform;
			}
		}
		Object.Destroy(GameObject.Find("cameraRig_startGame"));
		continueTime = Time.realtimeSinceStartup + 2f;
		while (!Social.localUser.authenticated && Time.realtimeSinceStartup < continueTime)
		{
			yield return null;
		}
		continueTime = 0f;
		yield return null;
		Object.Destroy(base.gameObject, 0.1f);
		UnloadAssets();
	}

	public float LoadBar()
	{
		slider.sliderValue = (float)Mathf.RoundToInt(fakeProgress * sliderSteps) / sliderSteps;
		return slider.sliderValue;
	}

	private void UnloadAssets()
	{
		Resources.UnloadAsset(splash.mainTexture);
		Object.Destroy(splash);
	}
}
