using System;
using System.Runtime.CompilerServices;
using System.Security;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using LightReflectiveMirror;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000031 RID: 49
[Token(Token = "0x2000031")]
public class LobbySystem : MonoBehaviour
{
	// Token: 0x060006BB RID: 1723 RVA: 0x00031AC8 File Offset: 0x0002FCC8
	[Token(Token = "0x60006BB")]
	[Address(RVA = "0x8C2740", Offset = "0x8C1B40", VA = "0x108C2740")]
	private void Awake()
	{
		InputField inputField = this.roomNameInputField;
		string str = UnityEngine.Random.Range(0, 999).ToString();
		string text = "ROOM " + str;
		inputField.text = text;
		InputField inputField2 = this.playerNameInputField;
		string str2 = UnityEngine.Random.Range(0, 999).ToString();
		string text2 = "Player " + str2;
		inputField2.text = text2;
		Application.targetFrameRate = 60;
		Cursor.visible = true;
		Cursor.lockState = (CursorLockMode)((ulong)0L);
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006BC")]
	[Address(RVA = "0x8C5350", Offset = "0x8C4750", VA = "0x108C5350")]
	public void OCCOEPKGAIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x00031B4C File Offset: 0x0002FD4C
	[Token(Token = "0x60006BD")]
	[Address(RVA = "0x8C2F10", Offset = "0x8C2310", VA = "0x108C2F10")]
	public void NABLPDJJEED()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006BE")]
	[Address(RVA = "0x8C3230", Offset = "0x8C2630", VA = "0x108C3230")]
	public void FILGLPNFPLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x00031B70 File Offset: 0x0002FD70
	[Token(Token = "0x60006BF")]
	[Address(RVA = "0x8C5810", Offset = "0x8C4C10", VA = "0x108C5810")]
	public void OnDisconnectedFromRelay()
	{
		MonoBehaviour.print("Disconnected from relay!");
		GameObject gameObject = GameObject.FindWithTag("Mechanics");
		bool flag;
		if (flag)
		{
			this.LRMTransport.ConnectToRelay();
			MonoBehaviour.print("Attempting reconnect!");
		}
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x00031BB4 File Offset: 0x0002FDB4
	[Token(Token = "0x60006C0")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void AMPBOHBKHHN()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C1")]
	[Address(RVA = "0x8C3830", Offset = "0x8C2C30", VA = "0x108C3830")]
	public void JGJGGGHCGHD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C2")]
	[Address(RVA = "0x8C3640", Offset = "0x8C2A40", VA = "0x108C3640")]
	public void JGCPFKHAPKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C3")]
	[Address(RVA = "0x8C4150", Offset = "0x8C3550", VA = "0x108C4150")]
	public void JoinRoom()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C4")]
	[Address(RVA = "0x8C4360", Offset = "0x8C3760", VA = "0x108C4360")]
	public void KCEGIMICGHM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x00031BEC File Offset: 0x0002FDEC
	[Token(Token = "0x60006C5")]
	[Address(RVA = "0x8C2680", Offset = "0x8C1A80", VA = "0x108C2680")]
	public void AJHACKJJHJH()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(false);
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x00031C24 File Offset: 0x0002FE24
	[Token(Token = "0x60006C6")]
	[Address(RVA = "0x8C5570", Offset = "0x8C4970", VA = "0x108C5570")]
	public void ONDNPIMECOC()
	{
		MonoBehaviour.print("_RimDistortion");
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
		GameObject gameObject = GameObject.FindWithTag("Ambient Occlusion");
		bool flag;
		if (flag)
		{
			MonoBehaviour.print("_Blue_R");
			if (GameObject.FindWithTag("Map").GetComponent<MainMechanics>().gameMode == MainMechanics.HBGPFEJHCLO.NONE)
			{
				InputField inputField = this.roomNameInputField;
				string loadedLevelName = Application.loadedLevelName;
				inputField.text = loadedLevelName;
				this.FILGLPNFPLA();
			}
		}
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006C7")]
	[Address(RVA = "0x8C2F40", Offset = "0x8C2340", VA = "0x108C2F40")]
	public void DNJGBNFPLBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x00031C9C File Offset: 0x0002FE9C
	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x8C6A90", Offset = "0x8C5E90", VA = "0x108C6A90")]
	public void POMCEGPJEKB()
	{
		MonoBehaviour.print("Beautify/CopyDepth");
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
		GameObject gameObject = GameObject.FindWithTag("_SWS_RENDERTEX_POS");
		bool flag;
		if (flag)
		{
			MonoBehaviour.print("_Frame");
			if (GameObject.FindWithTag("_SECONDARY_WAVES_ON").GetComponent<MainMechanics>().gameMode == MainMechanics.HBGPFEJHCLO.NONE)
			{
				InputField inputField = this.roomNameInputField;
				string loadedLevelName = Application.loadedLevelName;
				inputField.text = loadedLevelName;
				this.CreateRoom();
			}
		}
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x00031D14 File Offset: 0x0002FF14
	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x8C60D0", Offset = "0x8C54D0", VA = "0x108C60D0")]
	public void PFEMBKICCJN()
	{
		MonoBehaviour.print("Player");
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
		GameObject gameObject = GameObject.FindWithTag("_ReflectionStrength");
		bool flag;
		if (flag)
		{
			MonoBehaviour.print("_TimeX");
			if (GameObject.FindWithTag("[WEBGL-OPTIMIZATION]").GetComponent<MainMechanics>().gameMode == MainMechanics.HBGPFEJHCLO.NONE)
			{
				InputField inputField = this.roomNameInputField;
				string loadedLevelName = Application.loadedLevelName;
				inputField.text = loadedLevelName;
				this.CreateRoom();
			}
		}
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006CA")]
	[Address(RVA = "0x8C5040", Offset = "0x8C4440", VA = "0x108C5040")]
	public void LPNOKDKOHDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006CB")]
	[Address(RVA = "0x8C2CF0", Offset = "0x8C20F0", VA = "0x108C2CF0")]
	public void CreateRoom()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x00031D8C File Offset: 0x0002FF8C
	[Token(Token = "0x60006CC")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void HCDLDNLDCMM()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006CD")]
	[Address(RVA = "0x8C61D0", Offset = "0x8C55D0", VA = "0x108C61D0")]
	public void PHDKHJIKGCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x00031DC4 File Offset: 0x0002FFC4
	[Token(Token = "0x60006CE")]
	[Address(RVA = "0x8C25E0", Offset = "0x8C19E0", VA = "0x108C25E0")]
	public void AGKPLAHMDGG()
	{
		MonoBehaviour.print("System.Void Custard::RequestCollect()");
		GameObject gameObject = GameObject.FindWithTag("Water Shadow Mask");
		bool flag;
		if (flag)
		{
			this.LRMTransport.ConnectToRelay();
			MonoBehaviour.print("PlayerName");
		}
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x00031E08 File Offset: 0x00030008
	[Token(Token = "0x60006CF")]
	[Address(RVA = "0x8C4C50", Offset = "0x8C4050", VA = "0x108C4C50")]
	public void KGMGCFPFBNB()
	{
		MonoBehaviour.print("Command RequestCollect called on client.");
		GameObject gameObject = GameObject.FindWithTag("_AccumOrig");
		bool flag;
		if (flag)
		{
			this.LRMTransport.ConnectToRelay();
			MonoBehaviour.print("Hidden/Post FX/Screen Space Reflection");
		}
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x00031E4C File Offset: 0x0003004C
	[Token(Token = "0x60006D0")]
	[Address(RVA = "0x8C3160", Offset = "0x8C2560", VA = "0x108C3160")]
	private void EMEPDAMEOCB()
	{
		InputField inputField = this.roomNameInputField;
		string str = UnityEngine.Random.Range(0, 34).ToString();
		string text = "AmplifyOcclusion_Parameters_" + str;
		inputField.text = text;
		InputField inputField2 = this.playerNameInputField;
		string str2 = UnityEngine.Random.Range(0, -78).ToString();
		string text2 = "_SunGhosts1" + str2;
		inputField2.text = text2;
		Application.targetFrameRate = -39;
		Cursor.visible = true;
		Cursor.lockState = (CursorLockMode)((ulong)0L);
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x00031EC8 File Offset: 0x000300C8
	[Token(Token = "0x60006D1")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void OpenLobbyMenu()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x00031F00 File Offset: 0x00030100
	[Token(Token = "0x60006D2")]
	[Address(RVA = "0x8C5250", Offset = "0x8C4650", VA = "0x108C5250")]
	private void NDCKKKFDBOH()
	{
		if (this.autoRefeshServerList)
		{
			float hcihecnlohg = this.HCIHECNLOHG;
			float deltaTime = Time.deltaTime;
			float hcihecnlohg2 = hcihecnlohg;
			this.HCIHECNLOHG = hcihecnlohg2;
			SampleNeworkManager sampleNeworkManager = this.networkManager;
			this.HCIHECNLOHG = 1469f;
			bool isNetworkActive = sampleNeworkManager.isNetworkActive;
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
		}
		Slider slider = this.maxPlayersSlider;
		Text text = this.maxPlayersText;
		string str;
		string text2 = "_MACRO_WAVES_ON" + str;
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x00031F78 File Offset: 0x00030178
	[Token(Token = "0x60006D3")]
	[Address(RVA = "0x8C4CF0", Offset = "0x8C40F0", VA = "0x108C4CF0")]
	private void LBCJJLBBILI()
	{
		if (this.autoRefeshServerList)
		{
			float hcihecnlohg = this.HCIHECNLOHG;
			float deltaTime = Time.deltaTime;
			float hcihecnlohg2 = hcihecnlohg;
			this.HCIHECNLOHG = hcihecnlohg2;
			SampleNeworkManager sampleNeworkManager = this.networkManager;
			this.HCIHECNLOHG = 91f;
			bool isNetworkActive = sampleNeworkManager.isNetworkActive;
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
		}
		Slider slider = this.maxPlayersSlider;
		Text text = this.maxPlayersText;
		string str;
		string text2 = "Versus" + str;
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006D4")]
	[Address(RVA = "0x8C2A30", Offset = "0x8C1E30", VA = "0x108C2A30")]
	public void CKENKFKIDBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x00031FF0 File Offset: 0x000301F0
	[Token(Token = "0x60006D5")]
	[Address(RVA = "0x8C6BC0", Offset = "0x8C5FC0", VA = "0x108C6BC0")]
	private void Update()
	{
		if (this.autoRefeshServerList)
		{
			float hcihecnlohg = this.HCIHECNLOHG;
			float deltaTime = Time.deltaTime;
			float hcihecnlohg2 = hcihecnlohg;
			this.HCIHECNLOHG = hcihecnlohg2;
			SampleNeworkManager sampleNeworkManager = this.networkManager;
			this.HCIHECNLOHG = 0f;
			bool isNetworkActive = sampleNeworkManager.isNetworkActive;
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
		}
		Slider slider = this.maxPlayersSlider;
		Text text = this.maxPlayersText;
		string str;
		string text2 = "Maximum Players: " + str;
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006D6")]
	[Address(RVA = "0x8C3450", Offset = "0x8C2850", VA = "0x108C3450")]
	public void IJDCPMGFBOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x00032068 File Offset: 0x00030268
	[Token(Token = "0x60006D7")]
	[Address(RVA = "0x8C2680", Offset = "0x8C1A80", VA = "0x108C2680")]
	public void JJOHPAOFPII()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(false);
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x000320A0 File Offset: 0x000302A0
	[Token(Token = "0x60006D8")]
	[Address(RVA = "0x8C4DF0", Offset = "0x8C41F0", VA = "0x108C4DF0")]
	public void NLEJBOLANIF()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x000320D8 File Offset: 0x000302D8
	[Token(Token = "0x60006D9")]
	[Address(RVA = "0x8C2F10", Offset = "0x8C2310", VA = "0x108C2F10")]
	public void DKFIHMPDEMN()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x000320FC File Offset: 0x000302FC
	[Token(Token = "0x60006DA")]
	[Address(RVA = "0x8C4DF0", Offset = "0x8C41F0", VA = "0x108C4DF0")]
	public void LIEMDMJMNJM()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x00032134 File Offset: 0x00030334
	[Token(Token = "0x60006DB")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void OJDKOEENEKD()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006DC")]
	[Address(RVA = "0x8C4E50", Offset = "0x8C4250", VA = "0x108C4E50")]
	public void LLILJGEEDMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0003216C File Offset: 0x0003036C
	[Token(Token = "0x60006DD")]
	[Address(RVA = "0x8C2C20", Offset = "0x8C2020", VA = "0x108C2C20")]
	private void CPPJMDDKPJH()
	{
		InputField inputField = this.roomNameInputField;
		string str = UnityEngine.Random.Range(0, -52).ToString();
		string text = "Menu" + str;
		inputField.text = text;
		InputField inputField2 = this.playerNameInputField;
		string str2 = UnityEngine.Random.Range(0, 157).ToString();
		string text2 = "Flashlight_Light" + str2;
		inputField2.text = text2;
		Application.targetFrameRate = -4;
		Cursor.visible = true;
		Cursor.lockState = (CursorLockMode)((ulong)1L);
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x000321EC File Offset: 0x000303EC
	[Token(Token = "0x60006DE")]
	[Address(RVA = "0x8C5670", Offset = "0x8C4A70", VA = "0x108C5670")]
	public void ONGGLMIHGNG()
	{
		MonoBehaviour.print("Mechanics");
		GameObject gameObject = GameObject.FindWithTag("ALERT");
		bool flag;
		if (flag)
		{
			this.LRMTransport.ConnectToRelay();
			MonoBehaviour.print("Custards");
		}
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x00032230 File Offset: 0x00030430
	[Token(Token = "0x60006DF")]
	[Address(RVA = "0x8C6CB0", Offset = "0x8C60B0", VA = "0x108C6CB0")]
	public LobbySystem()
	{
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x00032254 File Offset: 0x00030454
	[Token(Token = "0x60006E0")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void FHKIEBMBGNP()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E1")]
	[Address(RVA = "0x8C58B0", Offset = "0x8C4CB0", VA = "0x108C58B0")]
	public void OnServerListUpdated()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0003228C File Offset: 0x0003048C
	[Token(Token = "0x60006E2")]
	[Address(RVA = "0x8C4B80", Offset = "0x8C3F80", VA = "0x108C4B80")]
	private void KFKDIFCAKLK()
	{
		InputField inputField = this.roomNameInputField;
		string str = UnityEngine.Random.Range(0, 190).ToString();
		string text = "_Distortion" + str;
		inputField.text = text;
		InputField inputField2 = this.playerNameInputField;
		string str2 = UnityEngine.Random.Range(0, 157).ToString();
		string text2 = " for " + str2;
		inputField2.text = text2;
		Application.targetFrameRate = -93;
		Cursor.visible = true;
		Cursor.lockState = (CursorLockMode)((ulong)0L);
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x00032310 File Offset: 0x00030510
	[Token(Token = "0x60006E3")]
	[Address(RVA = "0x8C4050", Offset = "0x8C3450", VA = "0x108C4050")]
	private void JNPHNGEAPOA()
	{
		if (this.autoRefeshServerList)
		{
			float hcihecnlohg = this.HCIHECNLOHG;
			float deltaTime = Time.deltaTime;
			float hcihecnlohg2 = hcihecnlohg;
			this.HCIHECNLOHG = hcihecnlohg2;
			SampleNeworkManager sampleNeworkManager = this.networkManager;
			this.HCIHECNLOHG = 1257f;
			bool isNetworkActive = sampleNeworkManager.isNetworkActive;
			this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
		}
		Slider slider = this.maxPlayersSlider;
		Text text = this.maxPlayersText;
		string str;
		string text2 = "AO 3 - ApplyPostEffect" + str;
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00032388 File Offset: 0x00030588
	[Token(Token = "0x60006E4")]
	[Address(RVA = "0x8C2680", Offset = "0x8C1A80", VA = "0x108C2680")]
	public void OpenCreateRoomMenu()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(false);
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E5")]
	[Address(RVA = "0x8C2810", Offset = "0x8C1C10", VA = "0x108C2810")]
	public void BDLOEMMDGEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x000323C0 File Offset: 0x000305C0
	[Token(Token = "0x60006E6")]
	[Address(RVA = "0x8C6B90", Offset = "0x8C5F90", VA = "0x108C6B90")]
	public void RefreshServerList()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)0L));
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x000323E4 File Offset: 0x000305E4
	[Token(Token = "0x60006E7")]
	[Address(RVA = "0x8C5710", Offset = "0x8C4B10", VA = "0x108C5710")]
	public void OnConnectedToRelay()
	{
		MonoBehaviour.print("Connected to relay!");
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
		GameObject gameObject = GameObject.FindWithTag("Mechanics");
		bool flag;
		if (flag)
		{
			MonoBehaviour.print("Mechanics found on relay!");
			if (GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>().gameMode == MainMechanics.HBGPFEJHCLO.NONE)
			{
				InputField inputField = this.roomNameInputField;
				string loadedLevelName = Application.loadedLevelName;
				inputField.text = loadedLevelName;
				this.CreateRoom();
			}
		}
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0003245C File Offset: 0x0003065C
	[Token(Token = "0x60006E8")]
	[Address(RVA = "0x8C2680", Offset = "0x8C1A80", VA = "0x108C2680")]
	public void KNCENBIKLCK()
	{
		this.createRoomMenuParent.gameObject.SetActive(true);
		this.LobbyMenuParent.gameObject.SetActive(false);
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x00032494 File Offset: 0x00030694
	[Token(Token = "0x60006E9")]
	[Address(RVA = "0x8C26E0", Offset = "0x8C1AE0", VA = "0x108C26E0")]
	public void EEJDNHGCHHN()
	{
		this.createRoomMenuParent.gameObject.SetActive(false);
		this.LobbyMenuParent.gameObject.SetActive(true);
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x000324CC File Offset: 0x000306CC
	[Token(Token = "0x60006EA")]
	[Address(RVA = "0x8C69F0", Offset = "0x8C5DF0", VA = "0x108C69F0")]
	public void PHKCEJGJMGE()
	{
		MonoBehaviour.print("CameraFilterPack/TV_Vcr");
		GameObject gameObject = GameObject.FindWithTag("Menu");
		bool flag;
		if (flag)
		{
			this.LRMTransport.ConnectToRelay();
			MonoBehaviour.print("Prefab Name: ");
		}
	}

	// Token: 0x0400017C RID: 380
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400017C")]
	public SampleNeworkManager networkManager;

	// Token: 0x0400017D RID: 381
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400017D")]
	public LightReflectiveMirrorTransport LRMTransport;

	// Token: 0x0400017E RID: 382
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400017E")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x23D90", Offset = "0x23190")]
	public bool autoRefeshServerList;

	// Token: 0x0400017F RID: 383
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400017F")]
	public int refreshServerListTimer = (int)((ulong)10L);

	// Token: 0x04000180 RID: 384
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000180")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x23E50", Offset = "0x23250")]
	public Transform LobbyMenuParent;

	// Token: 0x04000181 RID: 385
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000181")]
	public Text lobbyMenuText;

	// Token: 0x04000182 RID: 386
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000182")]
	public InputField joinRoomNameInputField;

	// Token: 0x04000183 RID: 387
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000183")]
	public Transform lobbyPanel;

	// Token: 0x04000184 RID: 388
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000184")]
	public Transform templateListing;

	// Token: 0x04000185 RID: 389
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000185")]
	public InputField playerNameInputField;

	// Token: 0x04000186 RID: 390
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000186")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x23EE0", Offset = "0x232E0")]
	public Transform createRoomMenuParent;

	// Token: 0x04000187 RID: 391
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000187")]
	public InputField roomNameInputField;

	// Token: 0x04000188 RID: 392
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000188")]
	public Slider maxPlayersSlider;

	// Token: 0x04000189 RID: 393
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000189")]
	public Text maxPlayersText;

	// Token: 0x0400018A RID: 394
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400018A")]
	public Dropdown mapListDropdown;

	// Token: 0x0400018B RID: 395
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400018B")]
	private string OBELGEHBDCL = "2";

	// Token: 0x0400018C RID: 396
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400018C")]
	private float HCIHECNLOHG;

	// Token: 0x02000032 RID: 50
	[Token(Token = "0x2000032")]
	[CompilerGenerated]
	private sealed class BONKMAJBEJD
	{
		// Token: 0x060006EB RID: 1771 RVA: 0x00032510 File Offset: 0x00030710
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BONKMAJBEJD()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00032524 File Offset: 0x00030724
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x8AE5F0", Offset = "0x8AD9F0", VA = "0x108AE5F0")]
		internal void GHAAODHHHNH()
		{
			string text = this.<>4__this.playerNameInputField.m_Text;
			ObscuredPrefs.SetString("PlayerName", text);
			string text2 = this.serverID;
			NetworkManager <singleton>k__BackingField = NetworkManager.<singleton>k__BackingField;
			NetworkManager <singleton>k__BackingField2 = NetworkManager.<singleton>k__BackingField;
		}

		// Token: 0x0400018D RID: 397
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400018D")]
		public string serverID;

		// Token: 0x0400018E RID: 398
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400018E")]
		public LobbySystem <>4__this;
	}
}
