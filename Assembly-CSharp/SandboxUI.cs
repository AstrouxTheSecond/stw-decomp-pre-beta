using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200004A RID: 74
[Token(Token = "0x200004A")]
public class SandboxUI : MonoBehaviour
{
	// Token: 0x06000B64 RID: 2916 RVA: 0x0004EC74 File Offset: 0x0004CE74
	[Token(Token = "0x6000B64")]
	[Address(RVA = "0x4EF8D0", Offset = "0x4EECD0", VA = "0x104EF8D0")]
	private void NONMOOABHBJ()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.DFBNMOALAKA(1);
		this.consoleDisabledOverlay.gameObject.SetActive(true);
		this.enableConsoleForOthers.isOn = true;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B65")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void CLOEPNGCPJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0004ED98 File Offset: 0x0004CF98
	[Token(Token = "0x6000B66")]
	[Address(RVA = "0x4EC970", Offset = "0x4EBD70", VA = "0x104EC970")]
	private void IDMMBBPDNMK(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("v" + str);
		int childCount = this.catagoryTemplate.parent.childCount;
		if (1 < childCount)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.CNIENJCMGAL();
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0004EE18 File Offset: 0x0004D018
	[Token(Token = "0x6000B67")]
	[Address(RVA = "0x4E86A0", Offset = "0x4E7AA0", VA = "0x104E86A0")]
	private void CNIENJCMGAL()
	{
		Transform newButton;
		int ffinhlkcmcj;
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.optionTemplate.parent.childCount;
			if (num < childCount)
			{
				Transform child = this.optionTemplate.parent.GetChild(num2);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(num2).gameObject);
				}
				Transform transform = this.optionTemplate;
				num2++;
				while (transform != 0)
				{
				}
			}
			ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 1;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1 || ffinhlkcmcj == 2)
			{
				break;
			}
			if (ffinhlkcmcj != 3)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform2;
			Transform newButton = transform2;
			Text component = transform2.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(1).gameObject.SetActive(false);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(true);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		bool flag = ffinhlkcmcj != 2;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform3;
		newButton = transform3;
		Text component2 = transform3.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag2;
		if (flag2)
		{
			Image component3 = newButton.GetChild(1).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x0004F030 File Offset: 0x0004D230
	[Token(Token = "0x6000B68")]
	[Address(RVA = "0x4EC3E0", Offset = "0x4EB7E0", VA = "0x104EC3E0")]
	private void HJANPCBJBOJ()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "_Value2" + str + "|";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 509f)
			{
				this.sceneMechanics.mainMechanics.FJLDIJFIPNH();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 1464f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x0004F11C File Offset: 0x0004D31C
	[Token(Token = "0x6000B69")]
	[Address(RVA = "0x4E97B0", Offset = "0x4E8BB0", VA = "0x104E97B0")]
	public void EEKEJOBBONK()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			Toggle toggle = this.disableAIToggle;
			AI ai = array[1];
			bool isOn = toggle.m_IsOn;
			ai.disableAI = isOn;
		}
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x0004F16C File Offset: 0x0004D36C
	[Token(Token = "0x6000B6A")]
	[Address(RVA = "0x4ECD40", Offset = "0x4EC140", VA = "0x104ECD40")]
	private void JFMKOBLNKGA()
	{
		Transform newButton;
		do
		{
			if (this.optionTemplate.parent.childCount > 0)
			{
				Transform child = this.optionTemplate.parent.GetChild(0);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(0).gameObject);
				}
				if (this.optionTemplate != 0)
				{
					continue;
				}
			}
			int ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 0;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 5)
			{
				break;
			}
			if (ffinhlkcmcj != 3)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(0).gameObject.SetActive(false);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(true);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform2;
		newButton = transform2;
		Text component2 = transform2.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag;
		if (flag)
		{
			Image component3 = newButton.GetChild(1).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x0004F358 File Offset: 0x0004D558
	[Token(Token = "0x6000B6B")]
	[Address(RVA = "0x4E8E60", Offset = "0x4E8260", VA = "0x104E8E60")]
	public void DCNMLOAGOCP()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num += (uint)1;
		}
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B6C")]
	[Address(RVA = "0x4EF480", Offset = "0x4EE880", VA = "0x104EF480")]
	private void NJEOOMLOCOH(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0004F398 File Offset: 0x0004D598
	[Token(Token = "0x6000B6D")]
	[Address(RVA = "0x4EDFB0", Offset = "0x4ED3B0", VA = "0x104EDFB0")]
	private void LHBJNHLDFIO(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("_MainTex2" + str);
		int childCount = this.catagoryTemplate.parent.childCount;
		if (1 < childCount)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.FHGKAEIOFKB();
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x0004F418 File Offset: 0x0004D618
	[Token(Token = "0x6000B6E")]
	[Address(RVA = "0x4E84D0", Offset = "0x4E78D0", VA = "0x104E84D0")]
	private void CNCCPDNPCMA()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "_VignettingAspectRatio" + str + "CameraFilterPack/Edge_Edge_filter";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1177f)
			{
				this.sceneMechanics.mainMechanics.FJLDIJFIPNH();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 1840f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B6F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void CHCDOONLHLB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x0004F504 File Offset: 0x0004D704
	[Token(Token = "0x6000B70")]
	[Address(RVA = "0x4EEBD0", Offset = "0x4EDFD0", VA = "0x104EEBD0")]
	public void NAMAIHAKAAL()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num += (uint)1;
		}
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0004F544 File Offset: 0x0004D744
	[Token(Token = "0x6000B71")]
	[Address(RVA = "0x4E65D0", Offset = "0x4E59D0", VA = "0x104E65D0")]
	private void APHHDGAPPJJ(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("CharLight" + str);
		Transform transform = this.catagoryTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = transform.parent.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.catagoryTemplate;
			Image component = transform2.parent.GetChild(num).GetComponent<Image>();
			Image component2 = transform2.parent.GetChild(num).GetComponent<Image>();
			Transform transform3 = this.catagoryTemplate;
			num++;
		}
		this.CLMOPKANGBK();
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B72")]
	[Address(RVA = "0x4EC660", Offset = "0x4EBA60", VA = "0x104EC660")]
	private void IAAIPMHHANH(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
	[Token(Token = "0x6000B73")]
	[Address(RVA = "0x4EE300", Offset = "0x4ED700", VA = "0x104EE300")]
	private void MJELLGINJOA()
	{
		Transform newButton;
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.optionTemplate.parent.childCount;
			if (num < childCount)
			{
				Transform child = this.optionTemplate.parent.GetChild(num2);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(num2).gameObject);
				}
				Transform transform = this.optionTemplate;
				num2++;
				while (transform != 0)
				{
				}
			}
			int ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 0;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1)
			{
				break;
			}
			if (ffinhlkcmcj != 5)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform2;
			Transform newButton = transform2;
			Text component = transform2.GetChild(1).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(1).gameObject.SetActive(true);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(true);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform3;
		newButton = transform3;
		Text component2 = transform3.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag;
		if (flag)
		{
			Image component3 = newButton.GetChild(0).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0004F7D4 File Offset: 0x0004D9D4
	[Token(Token = "0x6000B74")]
	[Address(RVA = "0x4E9C50", Offset = "0x4E9050", VA = "0x104E9C50")]
	private void FDDFHLNHFPD(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("_Value3" + str);
		int childCount = this.catagoryTemplate.parent.childCount;
		if (1 < childCount)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.MJELLGINJOA();
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x0004F854 File Offset: 0x0004DA54
	[Token(Token = "0x6000B75")]
	[Address(RVA = "0x4EF0E0", Offset = "0x4EE4E0", VA = "0x104EF0E0")]
	private void NIFNPLFEJLH()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "Map Size: " + str + "_ReflectionTex";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1990f)
			{
				this.sceneMechanics.mainMechanics.AIBMEPGHAIL();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 927f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B76")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void LBFNIEKMONC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B77")]
	[Address(RVA = "0x4EB7D0", Offset = "0x4EABD0", VA = "0x104EB7D0")]
	private void GEIIHBMAEBE(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x0004F940 File Offset: 0x0004DB40
	[Token(Token = "0x6000B78")]
	[Address(RVA = "0x4EC360", Offset = "0x4EB760", VA = "0x104EC360")]
	public void HDFEPBEFMOG()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 0)
		{
			Toggle toggle = this.disableAIToggle;
			AI ai = array[0];
			bool isOn = toggle.m_IsOn;
			ai.disableAI = isOn;
		}
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x0004F980 File Offset: 0x0004DB80
	[Token(Token = "0x6000B79")]
	[Address(RVA = "0x4ECAC0", Offset = "0x4EBEC0", VA = "0x104ECAC0")]
	private void IEEJAEFJECG()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "Jump" + str + "_Unlit";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 970f)
			{
				this.sceneMechanics.mainMechanics.HCBHEEEFNLN();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 1659f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B7A")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void AKAEKKIIAAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0004FA6C File Offset: 0x0004DC6C
	[Token(Token = "0x6000B7B")]
	[Address(RVA = "0x4E6AC0", Offset = "0x4E5EC0", VA = "0x104E6AC0")]
	private void BADELGAOILL()
	{
		Transform newButton;
		int ffinhlkcmcj;
		do
		{
			if (this.optionTemplate.parent.childCount > 0)
			{
				Transform child = this.optionTemplate.parent.GetChild(0);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(0).gameObject);
				}
				if (this.optionTemplate != 0)
				{
					continue;
				}
			}
			ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 0;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1 || ffinhlkcmcj == 6)
			{
				break;
			}
			if (ffinhlkcmcj != 4)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(0).gameObject.SetActive(false);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(true);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		bool flag = ffinhlkcmcj == 1;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform2;
		newButton = transform2;
		Text component2 = transform2.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag2;
		if (flag2)
		{
			Image component3 = newButton.GetChild(0).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x0004FC64 File Offset: 0x0004DE64
	[Token(Token = "0x6000B7C")]
	[Address(RVA = "0x4EB680", Offset = "0x4EAA80", VA = "0x104EB680")]
	private void GBPOFCLOBEA(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("[ACTOR]" + str);
		if (this.catagoryTemplate.parent.childCount > 0)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(0).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(0).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.NHLMAHPMMKF();
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x0004FCE4 File Offset: 0x0004DEE4
	[Token(Token = "0x6000B7D")]
	[Address(RVA = "0x4EF2B0", Offset = "0x4EE6B0", VA = "0x104EF2B0")]
	private void NJBLDKFGIEA()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "System.Void SceneMechanics::SyncCollectTimeIsUp()" + str + "_DotSize";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1727f)
			{
				this.sceneMechanics.mainMechanics.HCBHEEEFNLN();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 946f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B7E")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void ELGFEJFFGBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x0004FDD0 File Offset: 0x0004DFD0
	[Token(Token = "0x6000B7F")]
	[Address(RVA = "0x4EF780", Offset = "0x4EEB80", VA = "0x104EF780")]
	private void NMLJBLDGHGF(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("_TimeX" + str);
		if (this.catagoryTemplate.parent.childCount > 0)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(0).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(0).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.BADELGAOILL();
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B80")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void FGPLGDJMDDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0004FE50 File Offset: 0x0004E050
	[Token(Token = "0x6000B81")]
	[Address(RVA = "0x4EA340", Offset = "0x4E9740", VA = "0x104EA340")]
	private void FIMAPDLEGPC()
	{
		Transform newButton;
		do
		{
			int childCount = this.optionTemplate.parent.childCount;
			if (1 < childCount)
			{
				Transform child = this.optionTemplate.parent.GetChild(1);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(1).gameObject);
				}
				if (this.optionTemplate != 0)
				{
					continue;
				}
			}
			int ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 1;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1 || ffinhlkcmcj == 8)
			{
				break;
			}
			if (ffinhlkcmcj != 7)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(0).gameObject.SetActive(true);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(false);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform2;
		newButton = transform2;
		Text component2 = transform2.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag;
		if (flag)
		{
			Image component3 = newButton.GetChild(1).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00050048 File Offset: 0x0004E248
	[Token(Token = "0x6000B82")]
	[Address(RVA = "0x4F1230", Offset = "0x4F0630", VA = "0x104F1230")]
	private void Update()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "Total AI: " + str + "/64";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 0.1f)
			{
				this.sceneMechanics.mainMechanics.RefreshAICount();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 0f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B83")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void PIBCLOFMIPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x00050134 File Offset: 0x0004E334
	[Token(Token = "0x6000B84")]
	[Address(RVA = "0x4F0490", Offset = "0x4EF890", VA = "0x104F0490")]
	private void PMONOIBCNID()
	{
		Transform newButton;
		do
		{
			if (this.optionTemplate.parent.childCount > 1)
			{
				Transform child = this.optionTemplate.parent.GetChild(1);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(1).gameObject);
				}
				if (this.optionTemplate != 0)
				{
					continue;
				}
			}
			int ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 1;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 4)
			{
				break;
			}
			if (ffinhlkcmcj != 8)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(0).gameObject.SetActive(true);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(false);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform2;
		newButton = transform2;
		Text component2 = transform2.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag;
		if (flag)
		{
			Image component3 = newButton.GetChild(1).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0005031C File Offset: 0x0004E51C
	[Token(Token = "0x6000B85")]
	[Address(RVA = "0x4F0160", Offset = "0x4EF560", VA = "0x104F0160")]
	private void PHAOONHIBND()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "1" + str + "";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1316f)
			{
				this.sceneMechanics.mainMechanics.FJLDIJFIPNH();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 1246f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B86")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void IEEDKBJJPNG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x00050408 File Offset: 0x0004E608
	[Token(Token = "0x6000B87")]
	[Address(RVA = "0x4EBCB0", Offset = "0x4EB0B0", VA = "0x104EBCB0")]
	private void GHAFCICCBDI()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.LHBJNHLDFIO(1);
		this.consoleDisabledOverlay.gameObject.SetActive(true);
		this.enableConsoleForOthers.isOn = true;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B88")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void ToggleConsoleForOthers()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x00050528 File Offset: 0x0004E728
	[Token(Token = "0x6000B89")]
	[Address(RVA = "0x4E9060", Offset = "0x4E8460", VA = "0x104E9060")]
	private void DFPPOALODOH()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.NMLJBLDGHGF(1);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00050648 File Offset: 0x0004E848
	[Token(Token = "0x6000B8A")]
	[Address(RVA = "0x4EBAE0", Offset = "0x4EAEE0", VA = "0x104EBAE0")]
	private void GEKJMKPBKJF()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "g" + str + "No camera input script has been attached to this gameobject";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1706f)
			{
				this.sceneMechanics.mainMechanics.AHPMIALBILJ();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 1400f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x00050734 File Offset: 0x0004E934
	[Token(Token = "0x6000B8B")]
	[Address(RVA = "0x4E5D00", Offset = "0x4E5100", VA = "0x104E5D00")]
	private void AAGIGJAICKM(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("Hidden/Post FX/Blit" + str);
		int childCount = this.catagoryTemplate.parent.childCount;
		if (1 < childCount)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.CNIENJCMGAL();
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000507B4 File Offset: 0x0004E9B4
	[Token(Token = "0x6000B8C")]
	[Address(RVA = "0x4E79E0", Offset = "0x4E6DE0", VA = "0x104E79E0")]
	private void BGDBLBFFKFC(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("FurColorR" + str);
		if (this.catagoryTemplate.parent.childCount > 1)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.JFMKOBLNKGA();
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00050834 File Offset: 0x0004EA34
	[Token(Token = "0x6000B8D")]
	[Address(RVA = "0x4E8D10", Offset = "0x4E8110", VA = "0x104E8D10")]
	private void DCKBMBBHGKE(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("Maximum Players: " + str);
		int childCount = this.catagoryTemplate.parent.childCount;
		if (1 < childCount)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.BADELGAOILL();
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x000508B4 File Offset: 0x0004EAB4
	[Token(Token = "0x6000B8E")]
	[Address(RVA = "0x4E7630", Offset = "0x4E6A30", VA = "0x104E7630")]
	private void BFPKKIBPCME()
	{
		this.catagoryTemplate.gameObject.SetActive(true);
		this.optionTemplate.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.FDDFHLNHFPD(1);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = true;
		this.enableConsoleForOthers.interactable = false;
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x000509D4 File Offset: 0x0004EBD4
	[Token(Token = "0x6000B8F")]
	[Address(RVA = "0x4ECC90", Offset = "0x4EC090", VA = "0x104ECC90")]
	public void IMEIDAGELNI()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num += (uint)1;
		}
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00050A14 File Offset: 0x0004EC14
	[Token(Token = "0x6000B90")]
	[Address(RVA = "0x4F0C50", Offset = "0x4F0050", VA = "0x104F0C50")]
	private void PPFHGCLKNHP()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.DFBNMOALAKA(1);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = true;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00050B34 File Offset: 0x0004ED34
	[Token(Token = "0x6000B91")]
	[Address(RVA = "0x4E8C90", Offset = "0x4E8090", VA = "0x104E8C90")]
	public void DBGEGOENNFI()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 0)
		{
			Toggle toggle = this.disableAIToggle;
			AI ai = array[0];
			bool isOn = toggle.m_IsOn;
			ai.disableAI = isOn;
		}
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00050B74 File Offset: 0x0004ED74
	[Token(Token = "0x6000B92")]
	[Address(RVA = "0x4E9AF0", Offset = "0x4E8EF0", VA = "0x104E9AF0")]
	public void FCLEBKMPGAP()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AI ai = array[1];
			Actor actor = ai.actorParent.actor;
			bool flag;
			while (!flag)
			{
			}
			NetworkServer.Destroy(ai.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(ai.gameObject);
		}
		this.OELKAFJGMJJ = true;
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00050BE4 File Offset: 0x0004EDE4
	[Token(Token = "0x6000B93")]
	[Address(RVA = "0x4E9840", Offset = "0x4E8C40", VA = "0x104E9840")]
	private void ENPHDGDEEAL(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("3" + str);
		Transform transform = this.catagoryTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = transform.parent.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.catagoryTemplate;
			Image component = transform2.parent.GetChild(num).GetComponent<Image>();
			Image component2 = transform2.parent.GetChild(num).GetComponent<Image>();
			Transform transform3 = this.catagoryTemplate;
			num++;
		}
		this.JFMKOBLNKGA();
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00050C74 File Offset: 0x0004EE74
	[Token(Token = "0x6000B94")]
	[Address(RVA = "0x4E62B0", Offset = "0x4E56B0", VA = "0x104E62B0")]
	public void AOAHPODOMPJ()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 0)
		{
			AI ai = array[0];
			Actor actor = ai.actorParent.actor;
			bool flag;
			while (!flag)
			{
			}
			NetworkServer.Destroy(ai.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(ai.gameObject);
		}
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00050CD0 File Offset: 0x0004EED0
	[Token(Token = "0x6000B95")]
	[Address(RVA = "0x4F0330", Offset = "0x4EF730", VA = "0x104F0330")]
	public void PJMBNKOLAHM()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AI ai = array[1];
			Actor actor = ai.actorParent.actor;
			bool flag;
			while (!flag)
			{
			}
			NetworkServer.Destroy(ai.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(ai.gameObject);
		}
		this.OELKAFJGMJJ = false;
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B96")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void HAGGAPFBHOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B97")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void OPDPGJPJMCP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00050D40 File Offset: 0x0004EF40
	[Token(Token = "0x6000B98")]
	[Address(RVA = "0x4EC5B0", Offset = "0x4EB9B0", VA = "0x104EC5B0")]
	public void HKAIFGMCKND()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num++;
		}
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00050D84 File Offset: 0x0004EF84
	[Token(Token = "0x6000B99")]
	[Address(RVA = "0x4EE1B0", Offset = "0x4ED5B0", VA = "0x104EE1B0")]
	private void MHMMMHEPAFM(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("_FoamSize" + str);
		if (this.catagoryTemplate.parent.childCount > 1)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(1).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(1).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.NHLMAHPMMKF();
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x00050E04 File Offset: 0x0004F004
	[Token(Token = "0x6000B9A")]
	[Address(RVA = "0x4ED760", Offset = "0x4ECB60", VA = "0x104ED760")]
	public void KILLDJPJCCH()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag;
			if (flag)
			{
				GameObject obj;
				NetworkServer.Destroy(obj);
				GameObject obj2;
				UnityEngine.Object.Destroy(obj2);
			}
			num += (uint)1;
		}
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00050E4C File Offset: 0x0004F04C
	[Token(Token = "0x6000B9B")]
	[Address(RVA = "0x4EDE60", Offset = "0x4ED260", VA = "0x104EDE60")]
	private void LDCEKHJDOAM(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("Catagory changed to " + str);
		Transform transform = this.catagoryTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = transform.parent.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.catagoryTemplate;
			Image component = transform2.parent.GetChild(num).GetComponent<Image>();
			Image component2 = transform2.parent.GetChild(num).GetComponent<Image>();
			Transform transform3 = this.catagoryTemplate;
			num++;
		}
		this.CNIENJCMGAL();
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00050EDC File Offset: 0x0004F0DC
	[Token(Token = "0x6000B9C")]
	[Address(RVA = "0x4F1180", Offset = "0x4F0580", VA = "0x104F1180")]
	public void ToggleDisableAI()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num++;
		}
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000B9D")]
	[Address(RVA = "0x4E5E50", Offset = "0x4E5250", VA = "0x104E5E50")]
	private void AGCNAOFNGOE(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00050F20 File Offset: 0x0004F120
	[Token(Token = "0x6000B9E")]
	[Address(RVA = "0x4EFC70", Offset = "0x4EF070", VA = "0x104EFC70")]
	private void ODGKMBMADBG()
	{
		this.catagoryTemplate.gameObject.SetActive(true);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.FDDFHLNHFPD(1);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00051040 File Offset: 0x0004F240
	[Token(Token = "0x6000B9F")]
	[Address(RVA = "0x4F0A80", Offset = "0x4EFE80", VA = "0x104F0A80")]
	private void POMGEOOFPFB()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "Menu" + str + "Command RequestCollect called on client.";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 48f)
			{
				this.sceneMechanics.mainMechanics.EPHICMIOEOG();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 1738f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0005112C File Offset: 0x0004F32C
	[Token(Token = "0x6000BA0")]
	[Address(RVA = "0x4EE8F0", Offset = "0x4EDCF0", VA = "0x104EE8F0")]
	private void MLNLMFFFLAK(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("_MacroBlendDistance" + str);
		if (this.catagoryTemplate.parent.childCount > 0)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(0).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(0).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.CNIENJCMGAL();
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BA1")]
	[Address(RVA = "0x4E70B0", Offset = "0x4E64B0", VA = "0x104E70B0")]
	private void BAGKJCAPGBB(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x000511AC File Offset: 0x0004F3AC
	[Token(Token = "0x6000BA2")]
	[Address(RVA = "0x4E9410", Offset = "0x4E8810", VA = "0x104E9410")]
	private void DHHBHCLLHLO()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "_SWS_RENDERTEX" + str + "Mechanics";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1707f)
			{
				this.sceneMechanics.mainMechanics.FJLDIJFIPNH();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 1782f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00051298 File Offset: 0x0004F498
	[Token(Token = "0x6000BA3")]
	[Address(RVA = "0x4E95E0", Offset = "0x4E89E0", VA = "0x104E95E0")]
	private void DOGJCBOBBED()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "Grain Lookup Texture" + str + "HAT";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 496f)
			{
				this.sceneMechanics.mainMechanics.HCBHEEEFNLN();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 1939f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00051384 File Offset: 0x0004F584
	[Token(Token = "0x6000BA4")]
	[Address(RVA = "0x4EED00", Offset = "0x4EE100", VA = "0x104EED00")]
	private void NHLMAHPMMKF()
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.optionTemplate.parent.childCount;
		if (num < childCount)
		{
			Transform child = this.optionTemplate.parent.GetChild(num2);
			Transform y = this.optionTemplate;
			if (child != y)
			{
				UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(num2).gameObject);
			}
			Transform transform = this.optionTemplate;
			num2++;
			while (transform != 0)
			{
			}
		}
		int ffinhlkcmcj = this.FFINHLKCMCJ;
		bool kghkchbglkn = ffinhlkcmcj == 1;
		this.KGHKCHBGLKN = kghkchbglkn;
		if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1 || ffinhlkcmcj == 4)
		{
			List<SandboxUI.CharacterDatabase> list = this.characters;
			bool flag = ffinhlkcmcj == 8;
			Transform parent = this.optionTemplate.parent;
			Transform transform2;
			Transform newButton = transform2;
			Text component = transform2.GetChild(0).GetComponent<Text>();
			List<SandboxUI.CharacterDatabase> list2 = this.characters;
			string name;
			newButton.gameObject.name = name;
			List<SandboxUI.CharacterDatabase> list3 = this.characters;
			bool flag2;
			if (flag2)
			{
				Image component2 = newButton.GetChild(0).GetComponent<Image>();
				List<SandboxUI.CharacterDatabase> list4 = this.characters;
			}
			Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
			newButton.gameObject.SetActive(false);
			List<SandboxUI.CharacterDatabase> list5 = this.characters;
		}
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x000514E0 File Offset: 0x0004F6E0
	[Token(Token = "0x6000BA5")]
	[Address(RVA = "0x4F0010", Offset = "0x4EF410", VA = "0x104F0010")]
	private void OIJHNEJNADP(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("FOG_LINEAR" + str);
		if (this.catagoryTemplate.parent.childCount > 0)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(0).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(0).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.FHGKAEIOFKB();
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x00051560 File Offset: 0x0004F760
	[Token(Token = "0x6000BA6")]
	[Address(RVA = "0x4E6720", Offset = "0x4E5B20", VA = "0x104E6720")]
	private void Awake()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.LDCEKHJDOAM(0);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BA7")]
	[Address(RVA = "0x4EC060", Offset = "0x4EB460", VA = "0x104EC060")]
	private void GNJKFBJNCMC(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BA8")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void MLDHHAGGHMM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x00051684 File Offset: 0x0004F884
	[Token(Token = "0x6000BA9")]
	[Address(RVA = "0x4EDC90", Offset = "0x4ED090", VA = "0x104EDC90")]
	private void LCHCPIKFBFJ()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "CloseRoomButton" + str + "_ReflectionTexture1";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1282f)
			{
				this.sceneMechanics.mainMechanics.HCBHEEEFNLN();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 775f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x00051770 File Offset: 0x0004F970
	[Token(Token = "0x6000BAA")]
	[Address(RVA = "0x4E9990", Offset = "0x4E8D90", VA = "0x104E9990")]
	public void EPEPHPNEPHH()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AI ai = array[1];
			Actor actor = ai.actorParent.actor;
			bool flag;
			while (!flag)
			{
			}
			NetworkServer.Destroy(ai.actorParent.actor.gameObject);
			UnityEngine.Object.Destroy(ai.gameObject);
		}
		this.OELKAFJGMJJ = false;
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x000517E0 File Offset: 0x0004F9E0
	[Token(Token = "0x6000BAB")]
	[Address(RVA = "0x4EB2D0", Offset = "0x4EA6D0", VA = "0x104EB2D0")]
	private void GBKPMBMDKEG()
	{
		this.catagoryTemplate.gameObject.SetActive(false);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.AAGIGJAICKM(0);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = false;
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x00051900 File Offset: 0x0004FB00
	[Token(Token = "0x6000BAC")]
	[Address(RVA = "0x4ED320", Offset = "0x4EC720", VA = "0x104ED320")]
	private void JLCFCHPHLAD(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("TOP HAT" + str);
		Transform transform = this.catagoryTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = transform.parent.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.catagoryTemplate;
			Image component = transform2.parent.GetChild(num).GetComponent<Image>();
			Image component2 = transform2.parent.GetChild(num).GetComponent<Image>();
			Transform transform3 = this.catagoryTemplate;
			num++;
		}
		this.CNIENJCMGAL();
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BAD")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void CMANFNCDOCJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x00051990 File Offset: 0x0004FB90
	[Token(Token = "0x6000BAE")]
	[Address(RVA = "0x4E9F70", Offset = "0x4E9370", VA = "0x104E9F70")]
	private void FHGKAEIOFKB()
	{
		while (this.optionTemplate.parent.childCount > 0)
		{
			Transform child = this.optionTemplate.parent.GetChild(0);
			Transform y = this.optionTemplate;
			if (child != y)
			{
				UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(0).gameObject);
			}
			if (this.optionTemplate == 0)
			{
				break;
			}
		}
		int ffinhlkcmcj = this.FFINHLKCMCJ;
		bool kghkchbglkn = ffinhlkcmcj == 0;
		this.KGHKCHBGLKN = kghkchbglkn;
		if (ffinhlkcmcj == 0 || ffinhlkcmcj == 4)
		{
			List<SandboxUI.CharacterDatabase> list = this.characters;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			List<SandboxUI.CharacterDatabase> list2 = this.characters;
			string name;
			newButton.gameObject.name = name;
			List<SandboxUI.CharacterDatabase> list3 = this.characters;
			bool flag;
			if (flag)
			{
				Image component2 = newButton.GetChild(0).GetComponent<Image>();
				List<SandboxUI.CharacterDatabase> list4 = this.characters;
			}
			Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
			newButton.gameObject.SetActive(true);
			List<SandboxUI.CharacterDatabase> list5 = this.characters;
		}
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x00051AC8 File Offset: 0x0004FCC8
	[Token(Token = "0x6000BAF")]
	[Address(RVA = "0x4E6160", Offset = "0x4E5560", VA = "0x104E6160")]
	private void ALEJGALBBDK(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("DetectionEvent" + str);
		Transform transform = this.catagoryTemplate;
		int num = 0;
		int num2 = 0;
		int childCount = transform.parent.childCount;
		if (num2 < childCount)
		{
			Transform transform2 = this.catagoryTemplate;
			Image component = transform2.parent.GetChild(num).GetComponent<Image>();
			Image component2 = transform2.parent.GetChild(num).GetComponent<Image>();
			Transform transform3 = this.catagoryTemplate;
			num++;
		}
		this.PMONOIBCNID();
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BB0")]
	[Address(RVA = "0x4E73C0", Offset = "0x4E67C0", VA = "0x104E73C0")]
	private void BBMKCCMACCG(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00051B58 File Offset: 0x0004FD58
	[Token(Token = "0x6000BB1")]
	[Address(RVA = "0x4F1400", Offset = "0x4F0800", VA = "0x104F1400")]
	public SandboxUI()
	{
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00051B78 File Offset: 0x0004FD78
	[Token(Token = "0x6000BB2")]
	[Address(RVA = "0x4ED8F0", Offset = "0x4ECCF0", VA = "0x104ED8F0")]
	private void KJIKIHNBMID()
	{
		this.catagoryTemplate.gameObject.SetActive(true);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.ENPHDGDEEAL(1);
		this.consoleDisabledOverlay.gameObject.SetActive(true);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = false;
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x00051C98 File Offset: 0x0004FE98
	[Token(Token = "0x6000BB3")]
	[Address(RVA = "0x4EEA40", Offset = "0x4EDE40", VA = "0x104EEA40")]
	public void MOCKJEDOGMP()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag;
			if (flag)
			{
				GameObject obj;
				NetworkServer.Destroy(obj);
				GameObject obj2;
				UnityEngine.Object.Destroy(obj2);
			}
			num += (uint)1;
		}
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x00051CE0 File Offset: 0x0004FEE0
	[Token(Token = "0x6000BB4")]
	[Address(RVA = "0x4E7B30", Offset = "0x4E6F30", VA = "0x104E7B30")]
	private void BHLMIACLFKG()
	{
		this.catagoryTemplate.gameObject.SetActive(true);
		this.optionTemplate.gameObject.SetActive(true);
		List<SandboxUI.CatagoryData> list = this.catagories;
		Transform parent = this.catagoryTemplate.parent;
		Transform transform;
		Transform newButton = transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CatagoryData> list2 = this.catagories;
		string name;
		newButton.gameObject.name = name;
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CatagoryData> list3 = this.catagories;
		this.catagoryTemplate.SetAsLastSibling();
		this.MHMMMHEPAFM(0);
		this.consoleDisabledOverlay.gameObject.SetActive(false);
		this.enableConsoleForOthers.isOn = false;
		this.enableConsoleForOthers.interactable = true;
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BB5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void PHMIIMKNOAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BB6")]
	[Address(RVA = "0x4ED470", Offset = "0x4EC870", VA = "0x104ED470")]
	private void JPDKHOOPJLA(int DGHLMPAFBJB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x00051E00 File Offset: 0x00050000
	[Token(Token = "0x6000BB7")]
	[Address(RVA = "0x4E9DA0", Offset = "0x4E91A0", VA = "0x104E9DA0")]
	private void FHBCNJKAAAK()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "_ScreenLum" + str + "[AmplifyOcclusion] CacheAware is not supported on {0} devices. CacheAware will be disabled.";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 756f)
			{
				this.sceneMechanics.mainMechanics.AIBMEPGHAIL();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 1557f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.BKIKBCLICJJ(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x00051EEC File Offset: 0x000500EC
	[Token(Token = "0x6000BB8")]
	[Address(RVA = "0x4EA930", Offset = "0x4E9D30", VA = "0x104EA930")]
	private void FIMOKPACIFG()
	{
		Transform newButton;
		int ffinhlkcmcj;
		do
		{
			int num = 0;
			int num2 = 0;
			int childCount = this.optionTemplate.parent.childCount;
			if (num < childCount)
			{
				Transform child = this.optionTemplate.parent.GetChild(num2);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(num2).gameObject);
				}
				Transform transform = this.optionTemplate;
				num2++;
				while (transform != 0)
				{
				}
			}
			ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 1;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 5)
			{
				break;
			}
			if (ffinhlkcmcj != 2)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform2;
			Transform newButton = transform2;
			Text component = transform2.GetChild(0).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(1).gameObject.SetActive(true);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(false);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		bool flag = ffinhlkcmcj != 0;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform3;
		newButton = transform3;
		Text component2 = transform3.GetChild(1).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag2;
		if (flag2)
		{
			Image component3 = newButton.GetChild(0).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(true);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x000520F8 File Offset: 0x000502F8
	[Token(Token = "0x6000BB9")]
	[Address(RVA = "0x4E8F10", Offset = "0x4E8310", VA = "0x104E8F10")]
	private void DFBNMOALAKA(int DGHLMPAFBJB)
	{
		this.FFINHLKCMCJ = DGHLMPAFBJB;
		string str = DGHLMPAFBJB.ToString();
		MonoBehaviour.print("FurColorG" + str);
		if (this.catagoryTemplate.parent.childCount > 0)
		{
			Transform transform = this.catagoryTemplate;
			Image component = transform.parent.GetChild(0).GetComponent<Image>();
			Image component2 = transform.parent.GetChild(0).GetComponent<Image>();
			Transform transform2 = this.catagoryTemplate;
		}
		this.FIMAPDLEGPC();
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00052178 File Offset: 0x00050378
	[Token(Token = "0x6000BBA")]
	[Address(RVA = "0x4EAF30", Offset = "0x4EA330", VA = "0x104EAF30")]
	private void FKKAMAJHLNG()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "_" + str + "AO 3 - ApplyDebug";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1979f)
			{
				this.sceneMechanics.mainMechanics.AIBMEPGHAIL();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 651f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x00052264 File Offset: 0x00050464
	[Token(Token = "0x6000BBB")]
	[Address(RVA = "0x4EEC80", Offset = "0x4EE080", VA = "0x104EEC80")]
	public void NBBJJDOEHEI()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		if (array.Length > 0)
		{
			Toggle toggle = this.disableAIToggle;
			AI ai = array[0];
			bool isOn = toggle.m_IsOn;
			ai.disableAI = isOn;
		}
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x000522A4 File Offset: 0x000504A4
	[Token(Token = "0x6000BBC")]
	[Address(RVA = "0x4E6400", Offset = "0x4E5800", VA = "0x104E6400")]
	private void AOGOOHCJHEL()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "System.Void Custard::RequestCollect()" + str + "HAT";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1995f)
			{
				this.sceneMechanics.mainMechanics.KGEOELAFIPL();
				this.OELKAFJGMJJ = true;
				this.MFAEIFOOLPI = 158f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x00052390 File Offset: 0x00050590
	[Token(Token = "0x6000BBD")]
	[Address(RVA = "0x4EB100", Offset = "0x4EA500", VA = "0x104EB100")]
	private void FNNCGPNNHKF()
	{
		SceneMechanics sceneMechanics = this.sceneMechanics;
		Text text = this.totalAICountLabel;
		MainMechanics mainMechanics = sceneMechanics.mainMechanics;
		string str;
		string text2 = "|" + str + "_Value2";
		if (this.OELKAFJGMJJ)
		{
			float mfaeifoolpi = this.MFAEIFOOLPI;
			float deltaTime = Time.deltaTime;
			float num = mfaeifoolpi;
			this.MFAEIFOOLPI = num;
			if (num > 1614f)
			{
				this.sceneMechanics.mainMechanics.KGGIEMFGJPN();
				this.OELKAFJGMJJ = false;
				this.MFAEIFOOLPI = 740f;
			}
		}
		bool isOn = this.enableConsoleForOthers.m_IsOn;
		if (isOn != this.NGJDEJNEPOI)
		{
			this.sceneMechanics.ToggleSandboxAccessForOthers(isOn);
			bool isOn2 = this.enableConsoleForOthers.m_IsOn;
			this.NGJDEJNEPOI = isOn2;
		}
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BBE")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	public void NCLPCDLKNKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0005247C File Offset: 0x0005067C
	[Token(Token = "0x6000BBF")]
	[Address(RVA = "0x4E7EE0", Offset = "0x4E72E0", VA = "0x104E7EE0")]
	private void CLMOPKANGBK()
	{
		Transform newButton;
		do
		{
			if (this.optionTemplate.parent.childCount > 1)
			{
				Transform child = this.optionTemplate.parent.GetChild(1);
				Transform y = this.optionTemplate;
				if (child != y)
				{
					UnityEngine.Object.Destroy(this.optionTemplate.parent.GetChild(1).gameObject);
				}
				if (this.optionTemplate != 0)
				{
					continue;
				}
			}
			int ffinhlkcmcj = this.FFINHLKCMCJ;
			bool kghkchbglkn = ffinhlkcmcj == 1;
			this.KGHKCHBGLKN = kghkchbglkn;
			if (ffinhlkcmcj == 0 || ffinhlkcmcj == 1 || ffinhlkcmcj == 6)
			{
				break;
			}
			if (ffinhlkcmcj != 2)
			{
				return;
			}
			List<SandboxUI.SoundtrackDatabase> list = this.soundtracks;
			Transform parent = this.optionTemplate.parent;
			Transform transform;
			Transform newButton = transform;
			Text component = transform.GetChild(1).GetComponent<Text>();
			List<SandboxUI.SoundtrackDatabase> list2 = this.soundtracks;
			string name;
			newButton.gameObject.name = name;
			newButton.GetChild(1).gameObject.SetActive(false);
			UnityAction call;
			newButton.GetComponent<Button>().m_OnClick.AddListener(call);
			newButton.gameObject.SetActive(true);
		}
		while (this.soundtracks != 0);
		List<SandboxUI.CharacterDatabase> list3 = this.characters;
		Transform parent2 = this.optionTemplate.parent;
		Transform transform2;
		newButton = transform2;
		Text component2 = transform2.GetChild(0).GetComponent<Text>();
		List<SandboxUI.CharacterDatabase> list4 = this.characters;
		string name2;
		newButton.gameObject.name = name2;
		List<SandboxUI.CharacterDatabase> list5 = this.characters;
		bool flag;
		if (flag)
		{
			Image component3 = newButton.GetChild(0).GetComponent<Image>();
			List<SandboxUI.CharacterDatabase> list6 = this.characters;
		}
		Button.ButtonClickedEvent onClick = newButton.GetComponent<Button>().m_OnClick;
		newButton.gameObject.SetActive(false);
		List<SandboxUI.CharacterDatabase> list7 = this.characters;
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00052670 File Offset: 0x00050870
	[Token(Token = "0x6000BC0")]
	[Address(RVA = "0x4F1000", Offset = "0x4F0400", VA = "0x104F1000")]
	public void RemoveAllAI()
	{
		AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag;
			if (flag)
			{
				GameObject obj;
				NetworkServer.Destroy(obj);
				GameObject obj2;
				UnityEngine.Object.Destroy(obj2);
			}
			num++;
		}
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x000526BC File Offset: 0x000508BC
	[Token(Token = "0x6000BC1")]
	[Address(RVA = "0x4EE100", Offset = "0x4ED500", VA = "0x104EE100")]
	public void LMNONEOGNEC()
	{
		int length = UnityEngine.Object.FindObjectsOfType<AI>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			bool isOn = this.disableAIToggle.m_IsOn;
			num += (uint)1;
		}
	}

	// Token: 0x0400023E RID: 574
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400023E")]
	public Transform uiParent;

	// Token: 0x0400023F RID: 575
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023F")]
	public SceneMechanics sceneMechanics;

	// Token: 0x04000240 RID: 576
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000240")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x252D0", Offset = "0x246D0")]
	public List<SandboxUI.CatagoryData> catagories;

	// Token: 0x04000241 RID: 577
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000241")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x253C0", Offset = "0x247C0")]
	public Transform catagoryTemplate;

	// Token: 0x04000242 RID: 578
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000242")]
	public Transform optionTemplate;

	// Token: 0x04000243 RID: 579
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000243")]
	public Toggle disableAIToggle;

	// Token: 0x04000244 RID: 580
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000244")]
	public Toggle enableConsoleForOthers;

	// Token: 0x04000245 RID: 581
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000245")]
	public Text totalAICountLabel;

	// Token: 0x04000246 RID: 582
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000246")]
	public Button removeAIButton;

	// Token: 0x04000247 RID: 583
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000247")]
	public Transform consoleDisabledOverlay;

	// Token: 0x04000248 RID: 584
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000248")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x25440", Offset = "0x24840")]
	public List<SandboxUI.CharacterDatabase> characters;

	// Token: 0x04000249 RID: 585
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000249")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x25470", Offset = "0x24870")]
	public List<SandboxUI.SoundtrackDatabase> soundtracks;

	// Token: 0x0400024A RID: 586
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400024A")]
	private int FFINHLKCMCJ = (int)((ulong)4294967295L);

	// Token: 0x0400024B RID: 587
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400024B")]
	private bool NGJDEJNEPOI;

	// Token: 0x0400024C RID: 588
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400024C")]
	private float MFAEIFOOLPI;

	// Token: 0x0400024D RID: 589
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400024D")]
	public Color catagorySelectedColor;

	// Token: 0x0400024E RID: 590
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400024E")]
	public Color catagoryUnselectedColor;

	// Token: 0x0400024F RID: 591
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400024F")]
	private bool KGHKCHBGLKN;

	// Token: 0x04000250 RID: 592
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x4000250")]
	private bool OELKAFJGMJJ;

	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	[Serializable]
	public class CatagoryData
	{
		// Token: 0x06000BC2 RID: 3010 RVA: 0x000526FC File Offset: 0x000508FC
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CatagoryData()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000251 RID: 593
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000251")]
		public string catagoryName;
	}

	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	[Serializable]
	public class CharacterDatabase
	{
		// Token: 0x06000BC3 RID: 3011 RVA: 0x00052710 File Offset: 0x00050910
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CharacterDatabase()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000252")]
		public string characterName;

		// Token: 0x04000253 RID: 595
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000253")]
		public Sprite characterIcon;

		// Token: 0x04000254 RID: 596
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000254")]
		public int characterID;
	}

	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200004D")]
	[Serializable]
	public class SoundtrackDatabase
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00052724 File Offset: 0x00050924
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SoundtrackDatabase()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000255 RID: 597
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000255")]
		public string soundtrackName;

		// Token: 0x04000256 RID: 598
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000256")]
		public AudioClip soundtrackAudioClip;
	}

	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	[CompilerGenerated]
	private sealed class AEOCCANPIHA
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x00052738 File Offset: 0x00050938
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public AEOCCANPIHA()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0005274C File Offset: 0x0005094C
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x4E47F0", Offset = "0x4E3BF0", VA = "0x104E47F0")]
		internal void FGOCLLMIKGO()
		{
			SandboxUI sandboxUI = this.<>4__this;
			int dghlmpafbjb = int.Parse(this.newButton.name);
			sandboxUI.LDCEKHJDOAM(dghlmpafbjb);
		}

		// Token: 0x04000257 RID: 599
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000257")]
		public Transform newButton;

		// Token: 0x04000258 RID: 600
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000258")]
		public SandboxUI <>4__this;
	}

	// Token: 0x0200004F RID: 79
	[Token(Token = "0x200004F")]
	[CompilerGenerated]
	private sealed class PCEOJAPFNCK
	{
		// Token: 0x06000BC7 RID: 3015 RVA: 0x00052780 File Offset: 0x00050980
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PCEOJAPFNCK()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00052794 File Offset: 0x00050994
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0x4E4D00", Offset = "0x4E4100", VA = "0x104E4D00")]
		internal void GGBMECBMGHL()
		{
			SandboxUI sandboxUI = this.<>4__this;
			int dghlmpafbjb = int.Parse(this.newButton.name);
			sandboxUI.IAAIPMHHANH(dghlmpafbjb);
		}

		// Token: 0x04000259 RID: 601
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000259")]
		public Transform newButton;

		// Token: 0x0400025A RID: 602
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400025A")]
		public SandboxUI <>4__this;
	}

	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	[CompilerGenerated]
	private sealed class EMFPGFEGCMB
	{
		// Token: 0x06000BC9 RID: 3017 RVA: 0x000527C8 File Offset: 0x000509C8
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EMFPGFEGCMB()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x000527DC File Offset: 0x000509DC
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x4E4D00", Offset = "0x4E4100", VA = "0x104E4D00")]
		internal void OOEBCEANGEL()
		{
			SandboxUI sandboxUI = this.<>4__this;
			int dghlmpafbjb = int.Parse(this.newButton.name);
			sandboxUI.IAAIPMHHANH(dghlmpafbjb);
		}

		// Token: 0x0400025B RID: 603
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400025B")]
		public Transform newButton;

		// Token: 0x0400025C RID: 604
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400025C")]
		public SandboxUI <>4__this;
	}
}
