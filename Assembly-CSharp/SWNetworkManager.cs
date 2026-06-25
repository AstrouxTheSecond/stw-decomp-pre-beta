using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using LightReflectiveMirror;
using Mirror;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200007E RID: 126
[Token(Token = "0x200007E")]
public class SWNetworkManager : NetworkManager
{
	// Token: 0x060018B2 RID: 6322 RVA: 0x00093CC4 File Offset: 0x00091EC4
	[Token(Token = "0x60018B2")]
	[Address(RVA = "0xA68300", Offset = "0xA67700", VA = "0x10A68300", Slot = "36")]
	public virtual void JJKPGIIAHJM()
	{
		base.OnClientConnect();
		MonoBehaviour.print("t");
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x00093CE4 File Offset: 0x00091EE4
	[Token(Token = "0x60018B3")]
	[Address(RVA = "0xA699C0", Offset = "0xA68DC0", VA = "0x10A699C0", Slot = "33")]
	public override void OnStopServer()
	{
		base.Dispose();
		MonoBehaviour.print("server stopped");
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x00093D04 File Offset: 0x00091F04
	[Token(Token = "0x60018B4")]
	[Address(RVA = "0xA6A130", Offset = "0xA69530", VA = "0x10A6A130")]
	public SWNetworkManager()
	{
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x00093D1C File Offset: 0x00091F1C
	[Token(Token = "0x60018B5")]
	[Address(RVA = "0xA67F10", Offset = "0xA67310", VA = "0x10A67F10")]
	private IEnumerator GHFDLFNPBBP(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00093D4C File Offset: 0x00091F4C
	[Token(Token = "0x60018B6")]
	[Address(RVA = "0xA67B60", Offset = "0xA66F60", VA = "0x10A67B60", Slot = "37")]
	public virtual void GBBNEIFDBLH()
	{
		base.OnClientSceneChanged();
		MonoBehaviour.print("GameModeText");
		if (this.teleportToAnotherLocation && GameObject.FindWithTag("System.Void Actor::SetPlayerName(System.Int32)"))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("HAT"));
		}
		Animation animation = this.connectingOverlay;
		this.teleportToAnotherLocation = true;
		bool flag = animation.Play("");
		if (GameObject.FindWithTag("|"))
		{
			GameObject.FindWithTag("STARTLOCATION").GetComponent<PlayerController>().actorParent.NPKPBHKBMPI();
		}
		int loadedLevel = Application.loadedLevel;
		this.OGEOLJIDCPI = loadedLevel;
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x00093DEC File Offset: 0x00091FEC
	[Token(Token = "0x60018B7")]
	[Address(RVA = "0xA68B30", Offset = "0xA67F30", VA = "0x10A68B30", Slot = "38")]
	public virtual void MAHFMMAOPMH()
	{
		base.Dispose();
		if (!this.preventOnDisconnect)
		{
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag)
			{
				MainMechanics fjogkohhfej2 = this.FJOGKOHHFEJ;
				if (fjogkohhfej2.gameMode != MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
				{
					fjogkohhfej2.FGIJOICFLHL();
				}
			}
			MonoBehaviour.print("CameraFilterPack/Drawing_EnhancedComics");
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
			bool flag2 = this.connectingOverlay.Play("_ReflectionTex");
		}
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x00093E58 File Offset: 0x00092058
	[Token(Token = "0x60018B8")]
	[Address(RVA = "0xA694E0", Offset = "0xA688E0", VA = "0x10A694E0", Slot = "24")]
	public override void OnClientDisconnect()
	{
		base.Dispose();
		if (!this.preventOnDisconnect)
		{
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag)
			{
				MainMechanics fjogkohhfej2 = this.FJOGKOHHFEJ;
				if (fjogkohhfej2.gameMode != MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
				{
					fjogkohhfej2.ExitToMainMenu();
				}
			}
			MonoBehaviour.print("Client disconnected!");
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
			bool flag2 = this.connectingOverlay.Play("Connecting");
		}
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60018B9")]
	[Address(RVA = "0xA690A0", Offset = "0xA684A0", VA = "0x10A690A0")]
	public void NEIOKPOPFOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x00093EC4 File Offset: 0x000920C4
	[Token(Token = "0x60018BA")]
	[Address(RVA = "0xA674A0", Offset = "0xA668A0", VA = "0x10A674A0")]
	public void CBMPPMGLFEF()
	{
		bool flag = this.connectingOverlay.Play("Prefab Name: ");
		MonoBehaviour.print("GameModeText");
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x00093EF4 File Offset: 0x000920F4
	[Token(Token = "0x60018BB")]
	[Address(RVA = "0xA692B0", Offset = "0xA686B0", VA = "0x10A692B0")]
	public void NPPMKDJKFPI()
	{
		string text = this.usernameField.m_Text;
		ObscuredPrefs.SetString(" has vertex colors: ", text);
		InputField inputField = this.passwordField;
		this.ConnectToRelay();
		this.KFNDFPBHFDD = true;
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x00093F34 File Offset: 0x00092134
	[Token(Token = "0x60018BC")]
	[Address(RVA = "0xA673C0", Offset = "0xA667C0", VA = "0x10A673C0")]
	public void CancelLoginToRelay()
	{
		this.KFNDFPBHFDD = false;
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x00093F48 File Offset: 0x00092148
	[Token(Token = "0x60018BD")]
	[Address(RVA = "0xA68860", Offset = "0xA67C60", VA = "0x10A68860", Slot = "39")]
	public virtual void LNAKPEOHKDA()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(1, -1610612736).ToString();
		string value = "_RimDistortion" + str;
		ObscuredPrefs.SetString("Hue/Knob", value);
		if (!ObscuredPrefs.HasKey("SceneLight"))
		{
			ObscuredPrefs.SetInt("_FurColor", 1);
			ObscuredPrefs.SetString("Player", "NetworkManager");
		}
		if (ObscuredPrefs.HasKey("Map"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("Hidden/Post FX/Builtin Debug Views", "");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("Player"))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("_BloomSourceTex", "DepthCamera");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x00094010 File Offset: 0x00092210
	[Token(Token = "0x60018BE")]
	[Address(RVA = "0xA67610", Offset = "0xA66A10", VA = "0x10A67610", Slot = "40")]
	public virtual void COCBABIDIDO()
	{
		base.Dispose();
		MonoBehaviour.print("AmplifyOcclusion_Parameters_");
		bool flag = this.connectingOverlay.Play("_FurColor");
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60018BF")]
	[Address(RVA = "0xA67500", Offset = "0xA66900", VA = "0x10A67500")]
	public void CKCCKCFHBPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x00094044 File Offset: 0x00092244
	[Token(Token = "0x60018C0")]
	[Address(RVA = "0xA69460", Offset = "0xA68860", VA = "0x10A69460", Slot = "41")]
	public virtual void ONOFIDEFNNG()
	{
		base.Dispose();
		MonoBehaviour.print("Username");
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x00094064 File Offset: 0x00092264
	[Token(Token = "0x60018C1")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "42")]
	public virtual void MEIFLNDOMDF()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x00094084 File Offset: 0x00092284
	[Token(Token = "0x60018C2")]
	[Address(RVA = "0xA68550", Offset = "0xA67950", VA = "0x10A68550", Slot = "43")]
	public virtual void KHCFIHLCDNF()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(1, -1610612736).ToString();
		string value = "_Depth" + str;
		ObscuredPrefs.SetString("profanity-whitelist", value);
		if (!ObscuredPrefs.HasKey("HAT"))
		{
			ObscuredPrefs.SetInt("_DofExclusionTexture", 1);
			ObscuredPrefs.SetString("FurColorR", "_SunGhosts4");
		}
		if (ObscuredPrefs.HasKey("OnPointerClick"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("Button", "_SunGhosts2");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("[ACTORS]"))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("[ACTOR]", "No camera controller reference has been assigned to this script.");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x0009414C File Offset: 0x0009234C
	[Token(Token = "0x60018C3")]
	[Address(RVA = "0xA68050", Offset = "0xA67450", VA = "0x10A68050")]
	public void HEDFBPCJCGB()
	{
		this.KFNDFPBHFDD = true;
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x00094160 File Offset: 0x00092360
	[Token(Token = "0x60018C4")]
	[Address(RVA = "0xA69A00", Offset = "0xA68E00", VA = "0x10A69A00", Slot = "44")]
	public virtual void PBIGFPKKMNE()
	{
		base.Dispose();
		MonoBehaviour.print("COLOR_GRADING");
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x00094180 File Offset: 0x00092380
	[Token(Token = "0x60018C5")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "45")]
	public virtual void KJIKIHNBMID()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x000941A0 File Offset: 0x000923A0
	[Token(Token = "0x60018C6")]
	[Address(RVA = "0xA68C40", Offset = "0xA68040", VA = "0x10A68C40", Slot = "46")]
	public virtual void MJKLBBNIJGN()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(1, -1610612736).ToString();
		string value = "_FoamTiling" + str;
		ObscuredPrefs.SetString("TOP HAT", value);
		if (!ObscuredPrefs.HasKey("MILITARY"))
		{
			ObscuredPrefs.SetInt("_ReflectionTexture1", 0);
			ObscuredPrefs.SetString("_USE_VC_INTERSECTION", "_MainTex");
		}
		if (ObscuredPrefs.HasKey("Builtin Debug Views"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("_Bloom", "Password");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("_TimeX"))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("AO 2 - Blur", "{0}.{1}.{2}");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x00094268 File Offset: 0x00092468
	[Token(Token = "0x60018C7")]
	[Address(RVA = "0xA69920", Offset = "0xA68D20", VA = "0x10A69920", Slot = "32")]
	public override void OnStartClient()
	{
		base.Dispose();
		MonoBehaviour.print("Starting client");
		bool flag = this.connectingOverlay.Play("Connecting");
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x0009429C File Offset: 0x0009249C
	[Token(Token = "0x60018C8")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "47")]
	public virtual void MBFMDKANDDG()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x000942BC File Offset: 0x000924BC
	[Token(Token = "0x60018C9")]
	[Address(RVA = "0xA68520", Offset = "0xA67920", VA = "0x10A68520")]
	private void OKFOJOKBKCK()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x000942E8 File Offset: 0x000924E8
	[Token(Token = "0x60018CA")]
	[Address(RVA = "0xA68260", Offset = "0xA67660", VA = "0x10A68260", Slot = "48")]
	public virtual void IJNEKPMPLNM()
	{
		base.OnClientConnect();
		MonoBehaviour.print("Mechanics");
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x00094308 File Offset: 0x00092508
	[Token(Token = "0x60018CB")]
	[Address(RVA = "0xA68C00", Offset = "0xA68000", VA = "0x10A68C00", Slot = "49")]
	public virtual void MGAOPPKOGKP()
	{
		base.Dispose();
		MonoBehaviour.print("AO 3 - ApplyDebug");
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x00094328 File Offset: 0x00092528
	[Token(Token = "0x60018CC")]
	[Address(RVA = "0xA676D0", Offset = "0xA66AD0", VA = "0x10A676D0")]
	public void CPLHKGKELIK()
	{
		bool flag = this.connectingOverlay.Play("XFrameCameraInstanced");
		MonoBehaviour.print("|");
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x00094358 File Offset: 0x00092558
	[Token(Token = "0x60018CD")]
	[Address(RVA = "0xA68520", Offset = "0xA67920", VA = "0x10A68520")]
	private void KFCAANJCHLI()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x00094384 File Offset: 0x00092584
	[Token(Token = "0x60018CE")]
	[Address(RVA = "0xA67730", Offset = "0xA66B30", VA = "0x10A67730")]
	public void ConnectToRelay()
	{
		string[] array = new string[3];
		string authenticationKey = this.LRMTransport.authenticationKey;
		if (authenticationKey != 0)
		{
		}
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = authenticationKey;
		string text = this.usernameField.m_Text;
		if (text != 0)
		{
		}
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = text;
		string text2 = this.passwordField.m_Text;
		if (text2 != 0)
		{
		}
		if (array.Length > 2)
		{
			array[2] = text2;
			LightReflectiveMirrorTransport lrmtransport = this.LRMTransport;
			string authenticationCredentials = JsonConvert.SerializeObject(array);
			lrmtransport.authenticationCredentials = authenticationCredentials;
			LightReflectiveMirrorTransport lrmtransport2 = this.LRMTransport;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x0009444C File Offset: 0x0009264C
	[Token(Token = "0x60018CF")]
	[Address(RVA = "0xA69350", Offset = "0xA68750", VA = "0x10A69350")]
	private IEnumerator OAAHOKNCJMI(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(1);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60018D0")]
	[Address(RVA = "0xA697F0", Offset = "0xA68BF0", VA = "0x10A697F0")]
	public void OnRefreshServerList()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x0009447C File Offset: 0x0009267C
	[Token(Token = "0x60018D1")]
	[Address(RVA = "0xA684B0", Offset = "0xA678B0", VA = "0x10A684B0")]
	public void JoinOpenWorld(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.<>4__this = this;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x000944B4 File Offset: 0x000926B4
	[Token(Token = "0x60018D2")]
	[Address(RVA = "0xA673C0", Offset = "0xA667C0", VA = "0x10A673C0")]
	public void BLKNNBOMOEG()
	{
		this.KFNDFPBHFDD = false;
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x000944C8 File Offset: 0x000926C8
	[Token(Token = "0x60018D3")]
	[Address(RVA = "0xA671F0", Offset = "0xA665F0", VA = "0x10A671F0", Slot = "50")]
	public virtual void AMBNJDDKHNJ()
	{
		base.Dispose();
		MonoBehaviour.print("_ScreenResolution");
		bool flag = this.connectingOverlay.Play("ConnectingFade");
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x000944FC File Offset: 0x000926FC
	[Token(Token = "0x60018D4")]
	[Address(RVA = "0xA67A70", Offset = "0xA66E70", VA = "0x10A67A70")]
	public void EJHEMNACDAO(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(1);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.<>4__this = this;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60018D5")]
	[Address(RVA = "0xA68100", Offset = "0xA67500", VA = "0x10A68100")]
	public void IBCCEKGMLOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x00094534 File Offset: 0x00092734
	[Token(Token = "0x60018D6")]
	[Address(RVA = "0xA68A90", Offset = "0xA67E90", VA = "0x10A68A90")]
	public void LoginToRelay()
	{
		string text = this.usernameField.m_Text;
		ObscuredPrefs.SetString("Username", text);
		InputField inputField = this.passwordField;
		this.ConnectToRelay();
		this.KFNDFPBHFDD = true;
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x00094574 File Offset: 0x00092774
	[Token(Token = "0x60018D7")]
	[Address(RVA = "0xA694A0", Offset = "0xA688A0", VA = "0x10A694A0", Slot = "23")]
	public override void OnClientConnect()
	{
		base.OnClientConnect();
		MonoBehaviour.print("Connected!");
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x00094594 File Offset: 0x00092794
	[Token(Token = "0x60018D8")]
	[Address(RVA = "0xA69790", Offset = "0xA68B90", VA = "0x10A69790")]
	public void OnDisconnectedFromRelay()
	{
		bool flag = this.connectingOverlay.Play("Connecting");
		MonoBehaviour.print("Disconnected from relay!");
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x000945C4 File Offset: 0x000927C4
	[Token(Token = "0x60018D9")]
	[Address(RVA = "0xA68340", Offset = "0xA67740", VA = "0x10A68340", Slot = "51")]
	public virtual void JMLKLOJGHGD()
	{
		base.Dispose();
		if (!this.preventOnDisconnect)
		{
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag)
			{
				MainMechanics fjogkohhfej2 = this.FJOGKOHHFEJ;
				if (fjogkohhfej2.gameMode != MainMechanics.HBGPFEJHCLO.NONE)
				{
					fjogkohhfej2.ExitToMainMenu();
				}
			}
			MonoBehaviour.print("IsStrafing");
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
			bool flag2 = this.connectingOverlay.Play("_USEINTERSECTIONFOAM_ON");
		}
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x00094630 File Offset: 0x00092830
	[Token(Token = "0x60018DA")]
	[Address(RVA = "0xA68200", Offset = "0xA67600", VA = "0x10A68200", Slot = "52")]
	public virtual void IIHELBCPMBO()
	{
		base.Dispose();
		MonoBehaviour.print("_Rimfalloff");
		bool flag = this.connectingOverlay.Play("FactoryTempTexture");
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x00094664 File Offset: 0x00092864
	[Token(Token = "0x60018DB")]
	[Address(RVA = "0xA69730", Offset = "0xA68B30", VA = "0x10A69730")]
	public void OnConnectedToRelay()
	{
		bool flag = this.connectingOverlay.Play("ConnectingFade");
		MonoBehaviour.print("Connected to relay!");
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x00094694 File Offset: 0x00092894
	[Token(Token = "0x60018DC")]
	[Address(RVA = "0xA67360", Offset = "0xA66760", VA = "0x10A67360")]
	public void BHOBOJOPIDO()
	{
		bool flag = this.connectingOverlay.Play(" has vertex colors: ");
		MonoBehaviour.print("_Blood");
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x000946C4 File Offset: 0x000928C4
	[Token(Token = "0x60018DD")]
	[Address(RVA = "0xA67A30", Offset = "0xA66E30", VA = "0x10A67A30", Slot = "53")]
	public virtual void DPCFFOGGCEN()
	{
		base.OnClientConnect();
		MonoBehaviour.print("StrafeSpeed");
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x000946E4 File Offset: 0x000928E4
	[Token(Token = "0x60018DE")]
	[Address(RVA = "0xA673D0", Offset = "0xA667D0", VA = "0x10A673D0")]
	private void OnEnable()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x00094710 File Offset: 0x00092910
	[Token(Token = "0x60018DF")]
	[Address(RVA = "0xA69270", Offset = "0xA68670", VA = "0x10A69270", Slot = "54")]
	public virtual void NPOAMOIHIFP()
	{
		base.Dispose();
		MonoBehaviour.print("BEAUTIFY_BLOOM_USE_DEPTH");
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x00094730 File Offset: 0x00092930
	[Token(Token = "0x60018E0")]
	[Address(RVA = "0xA687C0", Offset = "0xA67BC0", VA = "0x10A687C0")]
	private IEnumerator KPKIPIBONCN(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x00094760 File Offset: 0x00092960
	[Token(Token = "0x60018E1")]
	[Address(RVA = "0xA680A0", Offset = "0xA674A0", VA = "0x10A680A0")]
	private IEnumerator HNGGAOMLIDM(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(1);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x00094790 File Offset: 0x00092990
	[Token(Token = "0x60018E2")]
	[Address(RVA = "0xA69A80", Offset = "0xA68E80", VA = "0x10A69A80", Slot = "55")]
	public virtual void PLHMKNDMFNG()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(1, 151).ToString();
		string value = "Prefab Name: " + str;
		ObscuredPrefs.SetString("_AO_BlurTmp", value);
		if (!ObscuredPrefs.HasKey("Hidden/Amplify Occlusion/Occlusion"))
		{
			ObscuredPrefs.SetInt("No camera has been assigned to this controller!", 1);
			ObscuredPrefs.SetString("TRUE", "");
		}
		if (ObscuredPrefs.HasKey("DetectionEvent"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("_Worldspacetiling", "CameraFilterPack/VHS_Tracking");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("Total AI: "))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("LobbySample", "Player");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x00094858 File Offset: 0x00092A58
	[Token(Token = "0x60018E3")]
	[Address(RVA = "0xA69CF0", Offset = "0xA690F0", VA = "0x10A69CF0", Slot = "7")]
	public override void Start()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(0, 999).ToString();
		string value = "Player " + str;
		ObscuredPrefs.SetString("PlayerName", value);
		if (!ObscuredPrefs.HasKey("SAFETY HELMET"))
		{
			ObscuredPrefs.SetInt("SAFETY HELMET", 1);
			ObscuredPrefs.SetString("HAT", "SAFETY HELMET");
		}
		if (ObscuredPrefs.HasKey("Username"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("Username", "");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("Password"))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("Password", "");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x00094920 File Offset: 0x00092B20
	[Token(Token = "0x60018E4")]
	[Address(RVA = "0xA693B0", Offset = "0xA687B0", VA = "0x10A693B0")]
	public void OFJAAHMHFPB(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(1);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.<>4__this = this;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x00094958 File Offset: 0x00092B58
	[Token(Token = "0x60018E5")]
	[Address(RVA = "0xA67670", Offset = "0xA66A70", VA = "0x10A67670")]
	private IEnumerator CPFAOJAGACJ(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x00094988 File Offset: 0x00092B88
	[Token(Token = "0x60018E6")]
	[Address(RVA = "0xA67150", Offset = "0xA66550", VA = "0x10A67150", Slot = "56")]
	public virtual void ACMPCCAMNAP()
	{
		base.Dispose();
		MonoBehaviour.print("Ambient Occlusion");
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x000949A8 File Offset: 0x00092BA8
	[Token(Token = "0x60018E7")]
	[Address(RVA = "0xA679F0", Offset = "0xA66DF0", VA = "0x10A679F0", Slot = "57")]
	public virtual void DNCOHAJHLDN()
	{
		base.OnClientConnect();
		MonoBehaviour.print("HideChat");
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x000949C8 File Offset: 0x00092BC8
	[Token(Token = "0x60018E8")]
	[Address(RVA = "0xA673C0", Offset = "0xA667C0", VA = "0x10A673C0")]
	public void BJBGHFADKDM()
	{
		this.KFNDFPBHFDD = false;
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x000949DC File Offset: 0x00092BDC
	[Token(Token = "0x60018E9")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "58")]
	public virtual void EMKBKGNKLJB()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x000949FC File Offset: 0x00092BFC
	[Token(Token = "0x60018EA")]
	[Address(RVA = "0xA67F70", Offset = "0xA67370", VA = "0x10A67F70")]
	private IEnumerator GPBKFJDOPOG(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x00094A2C File Offset: 0x00092C2C
	[Token(Token = "0x60018EB")]
	[Address(RVA = "0xA68820", Offset = "0xA67C20", VA = "0x10A68820", Slot = "59")]
	public virtual void LFOPBGCAOEO()
	{
		base.Dispose();
		MonoBehaviour.print("_TimeX");
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x00094A4C File Offset: 0x00092C4C
	[Token(Token = "0x60018EC")]
	[Address(RVA = "0xA68410", Offset = "0xA67810", VA = "0x10A68410")]
	public void JNAFFEBFEOG()
	{
		string text = this.usernameField.m_Text;
		ObscuredPrefs.SetString("FactoryTempTexture", text);
		InputField inputField = this.passwordField;
		this.ConnectToRelay();
		this.KFNDFPBHFDD = false;
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x00094A8C File Offset: 0x00092C8C
	[Token(Token = "0x60018ED")]
	[Address(RVA = "0xA69CB0", Offset = "0xA690B0", VA = "0x10A69CB0", Slot = "60")]
	public virtual void PNLNEJPFNGJ()
	{
		base.OnClientConnect();
		MonoBehaviour.print("_BloomLayerZBias");
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x00094AAC File Offset: 0x00092CAC
	[Token(Token = "0x60018EE")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "61")]
	public virtual void HGBMIOPIBBG()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x00094ACC File Offset: 0x00092CCC
	[Token(Token = "0x60018EF")]
	[Address(RVA = "0xA673D0", Offset = "0xA667D0", VA = "0x10A673D0")]
	private void CAOFKJACDKC()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x00094AF8 File Offset: 0x00092CF8
	[Token(Token = "0x60018F0")]
	[Address(RVA = "0xA682A0", Offset = "0xA676A0", VA = "0x10A682A0")]
	private IEnumerator IMPIJNPHHIA(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(1);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		dddmahgoebi.<>4__this = this;
		throw new NullReferenceException();
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x00094B28 File Offset: 0x00092D28
	[Token(Token = "0x60018F1")]
	[Address(RVA = "0xA68520", Offset = "0xA67920", VA = "0x10A68520")]
	private void NCHJDAFLDLE()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(false);
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x00094B54 File Offset: 0x00092D54
	[Token(Token = "0x60018F2")]
	[Address(RVA = "0xA67290", Offset = "0xA66690", VA = "0x10A67290", Slot = "62")]
	public virtual void BHFJBNMGAGP()
	{
		base.Dispose();
		if (!this.preventOnDisconnect)
		{
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag)
			{
				MainMechanics fjogkohhfej2 = this.FJOGKOHHFEJ;
				if (fjogkohhfej2.gameMode != MainMechanics.HBGPFEJHCLO.NONE)
				{
					fjogkohhfej2.AFFNLJOEJBI();
				}
			}
			MonoBehaviour.print("Move");
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
			bool flag2 = this.connectingOverlay.Play("Password");
		}
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x00094BC0 File Offset: 0x00092DC0
	[Token(Token = "0x60018F3")]
	[Address(RVA = "0xA67920", Offset = "0xA66D20", VA = "0x10A67920", Slot = "63")]
	public virtual void DJAKDEDAOHO()
	{
		base.Dispose();
		if (!this.preventOnDisconnect)
		{
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag)
			{
				MainMechanics fjogkohhfej2 = this.FJOGKOHHFEJ;
				if (fjogkohhfej2.gameMode != MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
				{
					fjogkohhfej2.AFFNLJOEJBI();
				}
			}
			MonoBehaviour.print("3");
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
			bool flag2 = this.connectingOverlay.Play("_ReflectionFresnel");
		}
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x00094C2C File Offset: 0x00092E2C
	[Token(Token = "0x60018F4")]
	[Address(RVA = "0xA695B0", Offset = "0xA689B0", VA = "0x10A695B0", Slot = "29")]
	public override void OnClientSceneChanged()
	{
		base.OnClientSceneChanged();
		MonoBehaviour.print("New scene! Do all requests here for syncing...");
		if (this.teleportToAnotherLocation && GameObject.FindWithTag("Player"))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Player"));
		}
		Animation animation = this.connectingOverlay;
		this.teleportToAnotherLocation = false;
		bool flag = animation.Play("ConnectingFade");
		if (GameObject.FindWithTag("Player"))
		{
			GameObject.FindWithTag("Player").GetComponent<PlayerController>().actorParent.CreateActorObject();
		}
		int loadedLevel = Application.loadedLevel;
		this.OGEOLJIDCPI = loadedLevel;
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x00094CCC File Offset: 0x00092ECC
	[Token(Token = "0x60018F5")]
	[Address(RVA = "0xA69980", Offset = "0xA68D80", VA = "0x10A69980", Slot = "35")]
	public override void OnStopHost()
	{
		base.Dispose();
		MonoBehaviour.print("Host stopped");
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x00094CEC File Offset: 0x00092EEC
	[Token(Token = "0x60018F6")]
	[Address(RVA = "0xA69A40", Offset = "0xA68E40", VA = "0x10A69A40", Slot = "64")]
	public virtual void PDHHJEKJCLC()
	{
		base.OnClientConnect();
		MonoBehaviour.print("Prefab Name: ");
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x00094D0C File Offset: 0x00092F0C
	[Token(Token = "0x60018F7")]
	[Address(RVA = "0xA67250", Offset = "0xA66650", VA = "0x10A67250", Slot = "6")]
	public override void Awake()
	{
		base.Awake();
		string text = Application.version;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x00094D2C File Offset: 0x00092F2C
	[Token(Token = "0x60018F8")]
	[Address(RVA = "0xA69210", Offset = "0xA68610", VA = "0x10A69210")]
	public void NLFLLIICBOI()
	{
		bool flag = this.connectingOverlay.Play("Horizontal");
		MonoBehaviour.print(" UNLOCKED");
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x00094D5C File Offset: 0x00092F5C
	[Token(Token = "0x60018F9")]
	[Address(RVA = "0xA69F20", Offset = "0xA69320", VA = "0x10A69F20")]
	private new void Update()
	{
		base.Update();
		if (!this.preventOnDisconnect)
		{
			GameObject gameObject = this.loginMenuParent.gameObject;
			bool active = !this.KFNDFPBHFDD;
			gameObject.SetActive(active);
			MainMechanics fjogkohhfej = this.FJOGKOHHFEJ;
			bool flag;
			if (flag && GameObject.FindWithTag("Mechanics"))
			{
				MainMechanics component = GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>();
				this.FJOGKOHHFEJ = component;
			}
			if (this.LJFAIEBCLLH)
			{
				string @string = ObscuredPrefs.GetString("WorldName", "");
				SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
				dddmahgoebi.<>4__this = this;
				dddmahgoebi.useRandomDelay = true;
				dddmahgoebi.worldName = @string;
				Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
				this.LJFAIEBCLLH = false;
			}
		}
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x00094E5C File Offset: 0x0009305C
	[Token(Token = "0x60018FA")]
	[Address(RVA = "0xA67CE0", Offset = "0xA670E0", VA = "0x10A67CE0", Slot = "65")]
	public virtual void GENMHOHMCPA()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(1, -1610612736).ToString();
		string value = "Mechanics" + str;
		ObscuredPrefs.SetString("Mechanics", value);
		if (!ObscuredPrefs.HasKey("NetworkManager"))
		{
			ObscuredPrefs.SetInt("_Distortion", 0);
			ObscuredPrefs.SetString("PlayerData", "System.Void SceneMechanics::SendActor(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String)");
		}
		if (ObscuredPrefs.HasKey(""))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("{0}.{1}.{2}", "");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("World Space Target for object "))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("XFrame/XFrame Default", "Catagory changed to ");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x00094F24 File Offset: 0x00093124
	[Token(Token = "0x60018FB")]
	[Address(RVA = "0xA673C0", Offset = "0xA667C0", VA = "0x10A673C0")]
	public void JAGNDKCOBGM()
	{
		this.KFNDFPBHFDD = false;
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x00094F38 File Offset: 0x00093138
	[Token(Token = "0x60018FC")]
	[Address(RVA = "0xA67B20", Offset = "0xA66F20", VA = "0x10A67B20", Slot = "66")]
	public virtual void FENJNEALDEE()
	{
		base.Dispose();
		MonoBehaviour.print("Stopped Server!");
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x00094F58 File Offset: 0x00093158
	[Token(Token = "0x60018FD")]
	[Address(RVA = "0xA68E70", Offset = "0xA68270", VA = "0x10A68E70", Slot = "67")]
	public virtual void NCOFDHOMKBN()
	{
		base.Dispose();
		string str = UnityEngine.Random.Range(0, -105).ToString();
		string value = "_TimeX" + str;
		ObscuredPrefs.SetString("HideSpeechBubbles", value);
		if (!ObscuredPrefs.HasKey("Flashlight_Light"))
		{
			ObscuredPrefs.SetInt("_Unlit", 0);
			ObscuredPrefs.SetString("System.Void Actor::RequestHatID(System.Int32)", "_Shadermap");
		}
		if (ObscuredPrefs.HasKey("_ShadowMask"))
		{
			InputField inputField = this.usernameField;
			string @string = ObscuredPrefs.GetString("Customize", "Command RequestRandomTeleport called on client.");
			inputField.text = @string;
		}
		if (ObscuredPrefs.HasKey("HAT"))
		{
			InputField inputField2 = this.passwordField;
			string string2 = ObscuredPrefs.GetString("", "_NORMAL_MAP_ON");
			inputField2.text = string2;
		}
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x0009501C File Offset: 0x0009321C
	[Token(Token = "0x60018FE")]
	[Address(RVA = "0xA673D0", Offset = "0xA667D0", VA = "0x10A673D0")]
	private void GPDEIPMHIGF()
	{
		GameObject gameObject;
		for (;;)
		{
			Animation animation = this.connectingOverlay;
			if (animation != 0)
			{
				gameObject = animation.gameObject;
				if (gameObject != 0)
				{
					break;
				}
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x00095048 File Offset: 0x00093248
	[Token(Token = "0x60018FF")]
	[Address(RVA = "0xA69420", Offset = "0xA68820", VA = "0x10A69420", Slot = "68")]
	public virtual void OLNKOGMEMHH()
	{
		base.Dispose();
		MonoBehaviour.print("server stopped");
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x00095068 File Offset: 0x00093268
	[Token(Token = "0x6001900")]
	[Address(RVA = "0xA68060", Offset = "0xA67460", VA = "0x10A68060", Slot = "69")]
	public virtual void HNDLAAMFHOE()
	{
		base.Dispose();
		MonoBehaviour.print("_AO_tmpAlbedo");
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x00095088 File Offset: 0x00093288
	[Token(Token = "0x6001901")]
	[Address(RVA = "0xA67AE0", Offset = "0xA66EE0", VA = "0x10A67AE0", Slot = "70")]
	public virtual void FCKDCOPKOPK()
	{
		base.Dispose();
		MonoBehaviour.print("New scene! Do all requests here for syncing...");
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x000950A8 File Offset: 0x000932A8
	[Token(Token = "0x6001902")]
	[Address(RVA = "0xA691A0", Offset = "0xA685A0", VA = "0x10A691A0")]
	public void NGLHKGBPMGI(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.<>4__this = this;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x000950E0 File Offset: 0x000932E0
	[Token(Token = "0x6001903")]
	[Address(RVA = "0xA67FE0", Offset = "0xA673E0", VA = "0x10A67FE0")]
	public void HEADDJOHMBA(bool CJHCLBGBBOK, string OPBFPMOGHPE)
	{
		SWNetworkManager.DDDMAHGOEBI dddmahgoebi = new SWNetworkManager.DDDMAHGOEBI(0);
		dddmahgoebi.useRandomDelay = CJHCLBGBBOK;
		dddmahgoebi.<>4__this = this;
		dddmahgoebi.worldName = OPBFPMOGHPE;
		Coroutine coroutine = base.StartCoroutine(dddmahgoebi);
	}

	// Token: 0x06001904 RID: 6404 RVA: 0x00095118 File Offset: 0x00093318
	[Token(Token = "0x6001904")]
	[Address(RVA = "0xA678C0", Offset = "0xA66CC0", VA = "0x10A678C0", Slot = "71")]
	public virtual void DINKILDGPHK()
	{
		base.Dispose();
		MonoBehaviour.print("PlayerCountText");
		bool flag = this.connectingOverlay.Play("_AO_tmpEmission");
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x0009514C File Offset: 0x0009334C
	[Token(Token = "0x6001905")]
	[Address(RVA = "0xA68780", Offset = "0xA67B80", VA = "0x10A68780", Slot = "72")]
	public virtual void KOAJAEJEEEJ()
	{
		base.Dispose();
		MonoBehaviour.print("FurColorB");
	}

	// Token: 0x06001906 RID: 6406 RVA: 0x0009516C File Offset: 0x0009336C
	[Token(Token = "0x6001906")]
	[Address(RVA = "0xA67190", Offset = "0xA66590", VA = "0x10A67190")]
	public void ADKBJDHNKOA()
	{
		bool flag = this.connectingOverlay.Play("_LIGHTING_ON");
		MonoBehaviour.print("_AutoExposure");
	}

	// Token: 0x06001907 RID: 6407 RVA: 0x0009519C File Offset: 0x0009339C
	[Token(Token = "0x6001907")]
	[Address(RVA = "0xA67400", Offset = "0xA66800", VA = "0x10A67400")]
	public void CBGIMFCLBKC()
	{
		string text = this.usernameField.m_Text;
		ObscuredPrefs.SetString("Room ", text);
		InputField inputField = this.passwordField;
		this.ConnectToRelay();
		this.KFNDFPBHFDD = true;
	}

	// Token: 0x040003AF RID: 943
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003AF")]
	public LightReflectiveMirrorTransport LRMTransport;

	// Token: 0x040003B0 RID: 944
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40003B0")]
	public Animation connectingOverlay;

	// Token: 0x040003B1 RID: 945
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40003B1")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x29330", Offset = "0x28730")]
	public Transform loginMenuParent;

	// Token: 0x040003B2 RID: 946
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40003B2")]
	public InputField usernameField;

	// Token: 0x040003B3 RID: 947
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003B3")]
	public InputField passwordField;

	// Token: 0x040003B4 RID: 948
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40003B4")]
	public string version = "0";

	// Token: 0x040003B5 RID: 949
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003B5")]
	[HideInInspector]
	public MainMechanics.HBGPFEJHCLO gameMode;

	// Token: 0x040003B6 RID: 950
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40003B6")]
	private bool KFNDFPBHFDD;

	// Token: 0x040003B7 RID: 951
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003B7")]
	private MainMechanics FJOGKOHHFEJ;

	// Token: 0x040003B8 RID: 952
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40003B8")]
	private bool LJFAIEBCLLH;

	// Token: 0x040003B9 RID: 953
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40003B9")]
	private float DMKGGFBKNMO;

	// Token: 0x040003BA RID: 954
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40003BA")]
	public bool preventOnDisconnect;

	// Token: 0x040003BB RID: 955
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BB")]
	private bool JFKCJDPGELJ;

	// Token: 0x040003BC RID: 956
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BC")]
	private bool BCMMDHCJBEB;

	// Token: 0x040003BD RID: 957
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BD")]
	private bool KIKMPGPGOLG;

	// Token: 0x040003BE RID: 958
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BE")]
	public bool lobbyServerListReady;

	// Token: 0x040003BF RID: 959
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40003BF")]
	public int totalPlayers;

	// Token: 0x040003C0 RID: 960
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40003C0")]
	[HideInInspector]
	public bool teleportToAnotherLocation;

	// Token: 0x040003C1 RID: 961
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40003C1")]
	private int OGEOLJIDCPI;

	// Token: 0x0200007F RID: 127
	[Token(Token = "0x200007F")]
	[CompilerGenerated]
	private sealed class DDDMAHGOEBI : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x06001908 RID: 6408 RVA: 0x000951DC File Offset: 0x000933DC
		[Token(Token = "0x6001908")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public DDDMAHGOEBI(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001909")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000951F8 File Offset: 0x000933F8
		[Token(Token = "0x600190A")]
		[Address(RVA = "0x4E4830", Offset = "0x4E3C30", VA = "0x104E4830", Slot = "6")]
		private bool MoveNext()
		{
			int num = this.<>1__state;
			SWNetworkManager swnetworkManager = this;
			if (num <= 3)
			{
				ushort id = MessagePacking.GetId();
				this.<>1__state = (int)((ulong)4294967295L);
				swnetworkManager.gameMode = (MainMechanics.HBGPFEJHCLO)((ulong)1L);
				string value = OPBFPMOGHPE;
				ObscuredPrefs.SetString("WorldName", value);
				bool flag = swnetworkManager.connectingOverlay.Play("Connecting");
				WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
				this.<>2__current = waitForEndOfFrame;
				this.<>1__state = (int)((ulong)1L);
				this.<>1__state = (int)((ulong)4294967295L);
				if (CJHCLBGBBOK)
				{
					float num2 = UnityEngine.Random.Range(0f, 0f);
					WaitForSeconds waitForSeconds = new WaitForSeconds(0f);
					this.<>2__current = waitForSeconds;
					this.<>1__state = (int)((ulong)2L);
					this.<>1__state = (int)((ulong)4294967295L);
				}
				this.<>1__state = (int)((ulong)4294967295L);
				WaitForEndOfFrame waitForEndOfFrame2 = new WaitForEndOfFrame();
				this.<>2__current = waitForEndOfFrame2;
				this.<>1__state = (int)((ulong)3L);
				int num3 = 0;
				ThrowHelper.ThrowArgumentOutOfRangeException();
				int num4 = num3;
				string str = OPBFPMOGHPE;
				string @string = ObscuredPrefs.GetString("Map", "");
				string text = (str + "_" + @string).Normalize();
				string text2;
				bool flag2 = string.Equals(text2, text2);
				int num5 = num3;
				num5++;
				num4 += 40;
				string text3 = OPBFPMOGHPE;
				string string2 = ObscuredPrefs.GetString("Map", "");
				string text4 = text3 + "_" + string2;
				string string3 = ObscuredPrefs.GetString("Map", "");
				string string4 = ObscuredPrefs.GetString("Map", "");
				MonoBehaviour.print(text3);
			}
			throw new NullReferenceException();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x000953B0 File Offset: 0x000935B0
		[Token(Token = "0x17000047")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x600190B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000953C4 File Offset: 0x000935C4
		[Token(Token = "0x600190C")]
		[Address(RVA = "0x4E4CB0", Offset = "0x4E40B0", VA = "0x104E4CB0", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (0600190C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void SWNetworkManager/DDDMAHGOEBI::System.Collections.IEnumerator.Reset()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:NotSupportedException(var_0_05, newobj:NotSupportedException(NotSupportedException::.ctor)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x000953D8 File Offset: 0x000935D8
		[Token(Token = "0x17000048")]
		object IEnumerator.Current
		{
			[Token(Token = "0x600190D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x040003C2 RID: 962
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003C2")]
		private int <>1__state;

		// Token: 0x040003C3 RID: 963
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003C3")]
		private object <>2__current;

		// Token: 0x040003C4 RID: 964
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003C4")]
		public SWNetworkManager <>4__this;

		// Token: 0x040003C5 RID: 965
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003C5")]
		public string worldName;

		// Token: 0x040003C6 RID: 966
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003C6")]
		public bool useRandomDelay;
	}
}
