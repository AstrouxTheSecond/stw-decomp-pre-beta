using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using Cpp2IlInjected;
using LightReflectiveMirror;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001F RID: 31
[Token(Token = "0x200001F")]
public class CustomLobbySystem : MonoBehaviour
{
	// Token: 0x06000495 RID: 1173 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000495")]
	[Address(RVA = "0x582B00", Offset = "0x581F00", VA = "0x10582B00")]
	public void HostRoom()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x00025F60 File Offset: 0x00024160
	[Token(Token = "0x6000496")]
	[Address(RVA = "0x587780", Offset = "0x586B80", VA = "0x10587780")]
	private void PJKEAFMGIEB()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(false);
		this.mapTemplate.parent.GetChild(0).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(1, -101).ToString();
		string text = "_BlurScale" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("PlayerData");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("Hidden/Post FX/Blit").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("FactoryTempTexture").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x000260A8 File Offset: 0x000242A8
	[Token(Token = "0x6000497")]
	[Address(RVA = "0x581670", Offset = "0x580A70", VA = "0x10581670")]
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

	// Token: 0x06000498 RID: 1176 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000498")]
	[Address(RVA = "0x582840", Offset = "0x581C40", VA = "0x10582840")]
	public void HPHPNGFPBBO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x000260CC File Offset: 0x000242CC
	[Token(Token = "0x6000499")]
	[Address(RVA = "0x5832B0", Offset = "0x5826B0", VA = "0x105832B0")]
	private void JMPBHBJCFIL()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(true);
		this.mapTemplate.parent.GetChild(1).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(1, 132).ToString();
		string text = "Password" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("Beautify/CopyDepth");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("Timer: ").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("_Dirt").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049A")]
	[Address(RVA = "0x57DFF0", Offset = "0x57D3F0", VA = "0x1057DFF0")]
	public void CPABLCEAIBD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x00026214 File Offset: 0x00024414
	[Token(Token = "0x600049B")]
	[Address(RVA = "0x57DF60", Offset = "0x57D360", VA = "0x1057DF60")]
	private void EBKHBALIGCA()
	{
		this.playerAccountInfo.gameObject.SetActive(true);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x00026248 File Offset: 0x00024448
	[Token(Token = "0x600049C")]
	[Address(RVA = "0x585750", Offset = "0x584B50", VA = "0x10585750")]
	private void MDHIEEKHMIK()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Command SpawnSandboxAI called on client." + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "FurColorG" + str2 + "Map";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.FKCIFDIDLNO();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x000262BC File Offset: 0x000244BC
	[Token(Token = "0x600049D")]
	[Address(RVA = "0x57DFB0", Offset = "0x57D3B0", VA = "0x1057DFB0")]
	public void FOIPFDNDAIB()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x000262E0 File Offset: 0x000244E0
	[Token(Token = "0x600049E")]
	[Address(RVA = "0x586230", Offset = "0x585630", VA = "0x10586230")]
	private void OLJHHJLEBHL()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(false);
		this.mapTemplate.parent.GetChild(1).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(1, -103).ToString();
		string text = "_ColorRGB" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("_BloomTex");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("_Value").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("Shaders/EyeHistogram").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600049F")]
	[Address(RVA = "0x57D9B0", Offset = "0x57CDB0", VA = "0x1057D9B0")]
	public void BIKOKBMBKNO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x5866E0", Offset = "0x585AE0", VA = "0x105866E0")]
	public void OnGamemodeChange()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x00026428 File Offset: 0x00024628
	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x583260", Offset = "0x582660", VA = "0x10583260")]
	private void JCODKLOEFJM()
	{
		this.playerAccountInfo.gameObject.SetActive(false);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0002645C File Offset: 0x0002465C
	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x581670", Offset = "0x580A70", VA = "0x10581670")]
	public void HCJKPAIMONB()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)0L));
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x00026480 File Offset: 0x00024680
	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x5858A0", Offset = "0x584CA0", VA = "0x105858A0")]
	private void MFBBDHKJPIP()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Map" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "HideSpeechBubbles" + str2 + "Player";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.FIFDAKFLIGO();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x000264F4 File Offset: 0x000246F4
	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x57CB50", Offset = "0x57BF50", VA = "0x1057CB50")]
	private void ALLNCALKCLL()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(true);
		this.mapTemplate.parent.GetChild(0).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(0, 192).ToString();
		string text = "Menu" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("_FXColor").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("_Blue_C").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x5865C0", Offset = "0x5859C0", VA = "0x105865C0")]
	public void OPGEEKIHDAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x5830A0", Offset = "0x5824A0", VA = "0x105830A0")]
	public void IPBPJLINHCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x00026640 File Offset: 0x00024840
	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x5860E0", Offset = "0x5854E0", VA = "0x105860E0")]
	private void NJBLDKFGIEA()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "_Brightness" + str2 + "CameraFilterPack/VHS_Tracking";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.ENLDIKGJNIB();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x000266B4 File Offset: 0x000248B4
	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x57D270", Offset = "0x57C670", VA = "0x1057D270")]
	private void BHLMIACLFKG()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(true);
		this.mapTemplate.parent.GetChild(0).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(0, 188).ToString();
		string text = "_SunGhosts4" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("_LIGHTING_ON");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("Ally").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("Mechanics").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x000267FC File Offset: 0x000249FC
	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x57DF60", Offset = "0x57D360", VA = "0x1057DF60")]
	private void BNGAOCKMLAP()
	{
		this.playerAccountInfo.gameObject.SetActive(true);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x00026830 File Offset: 0x00024A30
	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x585F90", Offset = "0x585390", VA = "0x10585F90")]
	private void NIDAMJCDNAE()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "_Value" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "No camera transform has been assigned." + str2 + "Player";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.OnServerListUpdated();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x000268A4 File Offset: 0x00024AA4
	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x57F9C0", Offset = "0x57EDC0", VA = "0x1057F9C0")]
	private void FELDIFINPON()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Ambient Occlusion" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "_RimDistortion" + str2 + "_Green_C";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.OnServerListUpdated();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x5868A0", Offset = "0x585CA0", VA = "0x105868A0")]
	public void OnServerListUpdated()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x57FB10", Offset = "0x57EF10", VA = "0x1057FB10")]
	public void FIFDAKFLIGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x00026918 File Offset: 0x00024B18
	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x5829B0", Offset = "0x581DB0", VA = "0x105829B0")]
	private void HPPCOBHICCM()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Password" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "Chat" + str2 + "BEAUTIFY_DALTONIZE";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.FIFDAKFLIGO();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0002698C File Offset: 0x00024B8C
	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x5812D0", Offset = "0x5806D0", VA = "0x105812D0")]
	private void GHAFCICCBDI()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(false);
		this.mapTemplate.parent.GetChild(1).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(0, -1610612736).ToString();
		string text = "_RefractionTex" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("_Blue_C").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("System.Void Actor::SyncAttack(System.Int32,System.String)").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x00026AD4 File Offset: 0x00024CD4
	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x57EC60", Offset = "0x57E060", VA = "0x1057EC60")]
	private void EDGPGGLMHAP()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "_Green_G" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "Command RequestActorID called on client." + str2 + "Player ";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.LOEOGHKGPEL();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x583C00", Offset = "0x583000", VA = "0x10583C00")]
	public void LOEOGHKGPEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x587B10", Offset = "0x586F10", VA = "0x10587B10")]
	public void PNPFJLKJMHL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x00026B48 File Offset: 0x00024D48
	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x57F970", Offset = "0x57ED70", VA = "0x1057F970")]
	private void EPKEOFJMIAK()
	{
		this.playerAccountInfo.gameObject.SetActive(true);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x00026B7C File Offset: 0x00024D7C
	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x583260", Offset = "0x582660", VA = "0x10583260")]
	private void NPPKJHBNGHK()
	{
		this.playerAccountInfo.gameObject.SetActive(false);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x582290", Offset = "0x581690", VA = "0x10582290")]
	public void HOGJEAPMBLL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x00026BB0 File Offset: 0x00024DB0
	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x57F970", Offset = "0x57ED70", VA = "0x1057F970")]
	private void Start()
	{
		this.playerAccountInfo.gameObject.SetActive(true);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)0L));
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x00026BE4 File Offset: 0x00024DE4
	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x57DFB0", Offset = "0x57D3B0", VA = "0x1057DFB0")]
	public void JHKIAMMABNK()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x00026C08 File Offset: 0x00024E08
	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x5853C0", Offset = "0x5847C0", VA = "0x105853C0")]
	private void MBFMDKANDDG()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(true);
		this.mapTemplate.parent.GetChild(0).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(0, -98).ToString();
		string text = "" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("Is Host");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("Locked").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x57EDB0", Offset = "0x57E1B0", VA = "0x1057EDB0")]
	public void ENLDIKGJNIB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x00026D50 File Offset: 0x00024F50
	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x57DF60", Offset = "0x57D360", VA = "0x1057DF60")]
	private void PJJCFDEOGHN()
	{
		this.playerAccountInfo.gameObject.SetActive(true);
		this.LRMTransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x587610", Offset = "0x586A10", VA = "0x10587610")]
	public void PGBMKBBENGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x00026D84 File Offset: 0x00024F84
	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public CustomLobbySystem()
	{
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x00026D94 File Offset: 0x00024F94
	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x5874C0", Offset = "0x5868C0", VA = "0x105874C0")]
	private void PBLMFHGCHKE()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Map" + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "DEPTH_OF_FIELD_COC_VIEW" + str2 + "HideChat";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.FIFDAKFLIGO();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x00026E08 File Offset: 0x00025008
	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x57D610", Offset = "0x57CA10", VA = "0x1057D610")]
	private void BHMMCJKBJFC()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(true);
		this.mapTemplate.parent.GetChild(0).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(1, -1610612736).ToString();
		string text = "Player" + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("Ally").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("Command ChangeMusicSandbox called on client.").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x580710", Offset = "0x57FB10", VA = "0x10580710")]
	public void FKCIFDIDLNO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x00026F50 File Offset: 0x00025150
	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x57CEE0", Offset = "0x57C2E0", VA = "0x1057CEE0")]
	private void Awake()
	{
		List<CustomLobbySystem.MapData> list = this.maps;
		Transform parent = this.mapTemplate.parent;
		Transform transform;
		Transform newMapButton = transform;
		GameObject gameObject = transform.gameObject;
		List<CustomLobbySystem.MapData> list2 = this.maps;
		bool active;
		gameObject.SetActive(active);
		Text component = newMapButton.GetComponent<Text>();
		List<CustomLobbySystem.MapData> list3 = this.maps;
		string name;
		newMapButton.name = name;
		Button.ButtonClickedEvent onClick = newMapButton.GetComponent<Button>().m_OnClick;
		List<CustomLobbySystem.MapData> list4 = this.maps;
		this.mapTemplate.gameObject.SetActive(false);
		this.mapTemplate.parent.GetChild(1).GetComponent<Button>().m_OnClick.Invoke();
		InputField inputField = this.roomNameField;
		string str = UnityEngine.Random.Range(0, 999).ToString();
		string text = "Room " + str;
		inputField.text = text;
		GameObject gameObject2 = GameObject.FindWithTag("NetworkManager");
		bool flag;
		if (!flag)
		{
			SWNetworkManager component2 = GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>();
			this.networkManager = component2;
			LightReflectiveMirrorTransport component3 = GameObject.FindWithTag("NetworkManager").GetComponent<LightReflectiveMirrorTransport>();
			this.LRMTransport = component3;
			this.templateListing.gameObject.SetActive(false);
		}
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x5816A0", Offset = "0x580AA0", VA = "0x105816A0")]
	public void HDHOJHBCFOC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x5847E0", Offset = "0x583BE0", VA = "0x105847E0")]
	public void MAMKOIKGNLE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x57E590", Offset = "0x57D990", VA = "0x1057E590")]
	public void DNEELPHFAAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x5859F0", Offset = "0x584DF0", VA = "0x105859F0")]
	public void MICAONODPEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x583650", Offset = "0x582A50", VA = "0x10583650")]
	public void LNHKDGEGGGP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x57E6B0", Offset = "0x57DAB0", VA = "0x1057E6B0")]
	public void EBGFPEBKGBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0002709C File Offset: 0x0002529C
	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x57DFB0", Offset = "0x57D3B0", VA = "0x1057DFB0")]
	public void BPGPGJJEDFK()
	{
		LightReflectiveMirrorTransport lrmtransport;
		do
		{
			lrmtransport = this.LRMTransport;
		}
		while (lrmtransport == 0);
		lrmtransport.RequestServerList((LRMRegions)((ulong)1L));
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x000270C0 File Offset: 0x000252C0
	[Token(Token = "0x60004C8")]
	[Address(RVA = "0x5880C0", Offset = "0x5874C0", VA = "0x105880C0")]
	private void Update()
	{
		Slider slider = this.custardSlider;
		Text text = this.custardCountText;
		string str;
		string text2 = "Custard Amount: " + str;
		Slider slider2 = this.timerSlider;
		Text text3 = this.timerText;
		string str2;
		string text4 = "Timer: " + str2 + " minutes";
		SWNetworkManager swnetworkManager = this.networkManager;
		bool flag;
		if (!flag)
		{
			SWNetworkManager swnetworkManager2 = this.networkManager;
			this.OnServerListUpdated();
			SWNetworkManager swnetworkManager3 = this.networkManager;
		}
	}

	// Token: 0x04000133 RID: 307
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000133")]
	public PlayerAccountInfoOffline playerAccountInfo;

	// Token: 0x04000134 RID: 308
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000134")]
	[HideInInspector]
	public SWNetworkManager networkManager;

	// Token: 0x04000135 RID: 309
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000135")]
	[HideInInspector]
	public LightReflectiveMirrorTransport LRMTransport;

	// Token: 0x04000136 RID: 310
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000136")]
	public Transform templateListing;

	// Token: 0x04000137 RID: 311
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000137")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x239B0", Offset = "0x22DB0")]
	public InputField roomNameField;

	// Token: 0x04000138 RID: 312
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000138")]
	public Transform mapTemplate;

	// Token: 0x04000139 RID: 313
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000139")]
	public Image mapThumbnail;

	// Token: 0x0400013A RID: 314
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400013A")]
	public Text mapDetailsText;

	// Token: 0x0400013B RID: 315
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400013B")]
	public Text custardCountText;

	// Token: 0x0400013C RID: 316
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400013C")]
	public Slider custardSlider;

	// Token: 0x0400013D RID: 317
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400013D")]
	public Text timerText;

	// Token: 0x0400013E RID: 318
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400013E")]
	public Slider timerSlider;

	// Token: 0x0400013F RID: 319
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400013F")]
	public Dropdown gameModeDropdown;

	// Token: 0x04000140 RID: 320
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000140")]
	public Toggle hideRoomToggle;

	// Token: 0x04000141 RID: 321
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000141")]
	public List<CustomLobbySystem.MapData> maps;

	// Token: 0x04000142 RID: 322
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000142")]
	private Text HGDLHAPCCEL;

	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	[Serializable]
	public class MapData
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00027134 File Offset: 0x00025334
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MapData()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000143")]
		public string sceneName;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000144")]
		public CustomLobbySystem.NFIMNCCAOJI mapSize;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000145")]
		public Sprite mapImage;

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000146")]
		public bool disable;
	}

	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	public enum NFIMNCCAOJI
	{
		// Token: 0x04000148 RID: 328
		[Token(Token = "0x4000148")]
		SMALL,
		// Token: 0x04000149 RID: 329
		[Token(Token = "0x4000149")]
		MEDIUM,
		// Token: 0x0400014A RID: 330
		[Token(Token = "0x400014A")]
		LARGE
	}

	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[CompilerGenerated]
	private sealed class LBEKJHMDLIA
	{
		// Token: 0x060004CA RID: 1226 RVA: 0x00027148 File Offset: 0x00025348
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public LBEKJHMDLIA()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x597150", Offset = "0x596550", VA = "0x10597150")]
		internal void FGOCLLMIKGO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400014B")]
		public Transform newMapButton;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400014C")]
		public CustomLobbySystem <>4__this;
	}

	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	[CompilerGenerated]
	private sealed class CHINDHJPMPB
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0002715C File Offset: 0x0002535C
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CHINDHJPMPB()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00027170 File Offset: 0x00025370
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x571E00", Offset = "0x571200", VA = "0x10571E00")]
		internal void GHAAODHHHNH()
		{
			if (NetworkManager.<singleton>k__BackingField.isNetworkActive)
			{
				NetworkManager.<singleton>k__BackingField.StopClient();
			}
			NetworkManager <singleton>k__BackingField = NetworkManager.<singleton>k__BackingField;
			NetworkManager.<singleton>k__BackingField.StartClient();
			bool flag;
			if (flag)
			{
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x000271B0 File Offset: 0x000253B0
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x571D90", Offset = "0x571190", VA = "0x10571D90")]
		internal void DDJNADFKLEK()
		{
			while (UnityEngine.Object.FindObjectOfType<LightReflectiveMirrorTransport>() == 0)
			{
			}
		}

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400014D")]
		public string serverID;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400014E")]
		public string gameModeID;

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400014F")]
		public CustomLobbySystem <>4__this;
	}
}
