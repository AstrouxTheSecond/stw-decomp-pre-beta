using System;
using Calcatz.WorldSpaceCanvasUI;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using LightReflectiveMirror;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001B RID: 27
[Token(Token = "0x200001B")]
public class ChatSystem : NetworkBehaviour
{
	// Token: 0x060003E4 RID: 996 RVA: 0x00021190 File Offset: 0x0001F390
	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x6BC1C0", Offset = "0x6BB5C0", VA = "0x106BC1C0")]
	protected static void BGOFPCHMOAJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("Shader not found ({0})");
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x000211D4 File Offset: 0x0001F3D4
	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x6BB310", Offset = "0x6BA710", VA = "0x106BB310")]
	private void AEPDIABCJPG(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x000211E4 File Offset: 0x0001F3E4
	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x6C4FD0", Offset = "0x6C43D0", VA = "0x106C4FD0")]
	private void LMGMNCKDBCC(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x000211F4 File Offset: 0x0001F3F4
	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x6BE2B0", Offset = "0x6BD6B0", VA = "0x106BE2B0")]
	protected void FFPAHKJKEFH(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("ChatText").GetComponent<Text>();
			Text component2 = transform.Find("Menu").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("_ReflectionTexture1").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("_Value4", 1);
			if (@int != 1)
			{
				string str = @int.ToString();
				if (GameObject.Find("Legacy Shaders/Transparent/Diffuse" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("Player" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("XFrameCamera").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("_Amount", 1) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0002139C File Offset: 0x0001F59C
	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x6C6D40", Offset = "0x6C6140", VA = "0x106C6D40")]
	private void Update()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("PlayerData"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("Chat") && !GameObject.FindWithTag("Menu"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)13L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("PlayerData").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("PlayerData");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("PlayerData").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("PlayerData").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 0)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = false;
		this.inputField.text = "";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00021528 File Offset: 0x0001F728
	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x6C7110", Offset = "0x6C6510", VA = "0x106C7110")]
	static ChatSystem()
	{
		RemoteCallDelegate func;
		RemoteProcedureCalls.RegisterCommand(typeof(ChatSystem), "System.Void ChatSystem::RequestMessage(System.Int32,System.String,System.Int32,System.Boolean)", func, false);
		Type componentType;
		RemoteCallDelegate func2;
		RemoteProcedureCalls.RegisterRpc(componentType, "System.Void ChatSystem::SendMessage(System.Int32,System.String,System.Int32,System.Boolean)", func2);
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00021558 File Offset: 0x0001F758
	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x6BB4C0", Offset = "0x6BA8C0", VA = "0x106BB4C0")]
	private void AIHKILKOHCM()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("Player"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("_AO_BlurIntensityTmp") && !GameObject.FindWithTag("NetworkManager"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)79L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("Mechanics").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("FurColorR");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("CameraFilterPack/Color_Sepia").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("Map").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "|";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x000216E4 File Offset: 0x0001F8E4
	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x6BDEE0", Offset = "0x6BD2E0", VA = "0x106BDEE0")]
	private void FFCBLLCCPLP()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("_BlurBuffer2"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("_Green_C"))
			{
				bool flag2 = GameObject.FindWithTag("Custard");
				if (!flag2)
				{
					this.PAJIEMOLEEN = flag2;
				}
			}
			if (Input.GetKeyDown((KeyCode)((ulong)25L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("Mechanics found!").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("PlayerData");
		bool flag3;
		if (flag3)
		{
			Actor playerActor = GameObject.FindWithTag("VictoryText").GetComponent<PlayerData>().playerActor;
			bool flag4;
			if (flag4)
			{
				uint netId = GameObject.FindWithTag("_Rimtiling").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag5;
			if (flag5 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "Hat";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00021874 File Offset: 0x0001FA74
	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x6C5140", Offset = "0x6C4540", VA = "0x106C5140")]
	protected void LONGCLIMBCA(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			Text component = transform.Find("_ShadowMask").GetComponent<Text>();
			Text component2 = transform.Find("BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT").GetComponent<Text>();
			num++;
			num += num;
			Text component3 = transform.Find("ShadowDistance").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("_ReflectionTexture3", 0);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("All Custards Have Been Found" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("g" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("FastTravel").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("_Blue_G", 0) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00021A24 File Offset: 0x0001FC24
	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x6BDA40", Offset = "0x6BCE40", VA = "0x106BDA40")]
	protected void JOKOECIFGEJ(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
		this.JILIHGPAEKA(KJCCGAFBINE, KHBCHLLJHLH, JHAAHFHGGPI, DDHELGGFMHO);
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00021A50 File Offset: 0x0001FC50
	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x6C3300", Offset = "0x6C2700", VA = "0x106C3300")]
	protected static void JLOAFNIJKPE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("FurColorG");
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x00021A94 File Offset: 0x0001FC94
	[Token(Token = "0x60003EF")]
	[Address(RVA = "0x6C4100", Offset = "0x6C3500", VA = "0x106C4100")]
	protected static void KPGMIFHJNHP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("BEAUTIFY_BLOOM");
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60003F0")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NPFJNIOAMBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00021AD8 File Offset: 0x0001FCD8
	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x6BE920", Offset = "0x6BDD20", VA = "0x106BE920")]
	protected static void FFPBGBBCNEO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00021B1C File Offset: 0x0001FD1C
	[Token(Token = "0x60003F2")]
	[Address(RVA = "0x6C1130", Offset = "0x6C0530", VA = "0x106C1130")]
	protected void HKDNFJMMKAB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
			num += (uint)1;
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("XFrameCameraInstanced").GetComponent<Text>();
			Text component2 = transform.Find("_LIGHTING_ON").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("[ACTORS]").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("Stopped client!", 1);
			if (@int != 1)
			{
				string str = @int.ToString();
				if (GameObject.Find("9" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("_OverlayTex" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("Connected to relay!", 1) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00021CC8 File Offset: 0x0001FEC8
	[Token(Token = "0x60003F3")]
	[Address(RVA = "0x6BDAB0", Offset = "0x6BCEB0", VA = "0x106BDAB0")]
	protected static void EOICPICAPDF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00021D0C File Offset: 0x0001FF0C
	[Token(Token = "0x60003F4")]
	[Address(RVA = "0x6BD4C0", Offset = "0x6BC8C0", VA = "0x106BD4C0")]
	protected static void DNOBOMOCKNE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("[Connecting]");
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00021D50 File Offset: 0x0001FF50
	[Token(Token = "0x60003F5")]
	[Address(RVA = "0x6C0CC0", Offset = "0x6C00C0", VA = "0x106C0CC0")]
	private void HJANPCBJBOJ()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("_Worldspacetiling"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = false;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("Action") && !GameObject.FindWithTag("_Glossiness"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)77L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("Enemy").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("BEAUTIFY_THERMAL_VISION");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("Attempting reconnect!").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("FactoryTempTexture").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 0)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = false;
		this.inputField.text = "Password";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00021EDC File Offset: 0x000200DC
	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x6C45E0", Offset = "0x6C39E0", VA = "0x106C45E0")]
	protected static void LGDCBPALELO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("Prefab Name: ");
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x00021F20 File Offset: 0x00020120
	[Token(Token = "0x60003F7")]
	[Address(RVA = "0x6C3260", Offset = "0x6C2660", VA = "0x106C3260")]
	private void JILIHGPAEKA(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00021F30 File Offset: 0x00020130
	[Token(Token = "0x60003F8")]
	[Address(RVA = "0x6C57B0", Offset = "0x6C4BB0", VA = "0x106C57B0")]
	private void MCEDADAAKGI()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = -93;
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00021F50 File Offset: 0x00020150
	[Token(Token = "0x60003F9")]
	[Address(RVA = "0x6C6C30", Offset = "0x6C6030", VA = "0x106C6C30")]
	protected static void PMMGOOJOGEL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("3");
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00021F94 File Offset: 0x00020194
	[Token(Token = "0x60003FA")]
	[Address(RVA = "0x6C38F0", Offset = "0x6C2CF0", VA = "0x106C38F0")]
	private void KFKDIFCAKLK()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = -21;
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00021FB4 File Offset: 0x000201B4
	[Token(Token = "0x60003FB")]
	[Address(RVA = "0x6C3950", Offset = "0x6C2D50", VA = "0x106C3950")]
	protected void KHJDJPACKAK(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			Text component = transform.Find("BEAUTIFY_FRAME_MASK").GetComponent<Text>();
			Text component2 = transform.Find("Requesting Actor ID, waiting response...").GetComponent<Text>();
			num++;
			num += num;
			Text component3 = transform.Find("_USE_VC_INTERSECTION").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("_ScreenResolution", 0);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("FurColorR" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("Flashlight_Light" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("_CompareTex").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("_SunGhosts2", 1) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x00022164 File Offset: 0x00020364
	[Token(Token = "0x60003FC")]
	[Address(RVA = "0x6BEA90", Offset = "0x6BDE90", VA = "0x106BEA90")]
	protected static void FGENCLFPKLK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("FurColorG");
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x000221A8 File Offset: 0x000203A8
	[Token(Token = "0x60003FD")]
	[Address(RVA = "0x6C4B60", Offset = "0x6C3F60", VA = "0x106C4B60")]
	private void LGKEONMMCPB()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("Mesh: "))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = false;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("Prefab Name: "))
			{
				bool flag2 = GameObject.FindWithTag("AO 3 - ApplyPostEffect");
				if (!flag2)
				{
					this.PAJIEMOLEEN = flag2;
				}
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-49L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("_ScreenResolution").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("TRUE");
		bool flag3;
		if (flag3)
		{
			Actor playerActor = GameObject.FindWithTag("CameraFilterPack/Blizzard").GetComponent<PlayerData>().playerActor;
			bool flag4;
			if (flag4)
			{
				uint netId = GameObject.FindWithTag("_Value3").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 0)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag5;
			if (flag5 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = false;
		this.inputField.text = ":";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x00022338 File Offset: 0x00020538
	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x6BC8B0", Offset = "0x6BBCB0", VA = "0x106BC8B0")]
	protected static void CHEDHJGJFNA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x00022374 File Offset: 0x00020574
	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x6BF6B0", Offset = "0x6BEAB0", VA = "0x106BF6B0")]
	protected void HEFCFBMIIGN(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("TRUE").GetComponent<Text>();
			Text component2 = transform.Find("_ScreenResolution").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("OnPointerClick").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("NetworkManager", 0);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("Prefab Name: " + str))
				{
					string str2;
					Actor component4 = GameObject.Find("Hat" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("|").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("7", 1) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x0002251C File Offset: 0x0002071C
	[Token(Token = "0x6000400")]
	[Address(RVA = "0x6BF2B0", Offset = "0x6BE6B0", VA = "0x106BF2B0")]
	private void GEBEHIEGCOJ()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 126;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x0002253C File Offset: 0x0002073C
	[Token(Token = "0x6000401")]
	[Address(RVA = "0x6C3410", Offset = "0x6C2810", VA = "0x106C3410")]
	private void KAGCCIFHLCP()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("Mechanics"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("HAT"))
			{
				bool flag2 = GameObject.FindWithTag("BEAUTIFY_DALTONIZE");
				if (!flag2)
				{
					this.PAJIEMOLEEN = flag2;
				}
			}
			if (Input.GetKeyDown((KeyCode)((ulong)99L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("COLOR_GRADING").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("_AO_TemporalAccum_");
		bool flag3;
		if (flag3)
		{
			Actor playerActor = GameObject.FindWithTag("HAT").GetComponent<PlayerData>().playerActor;
			bool flag4;
			if (flag4)
			{
				uint netId = GameObject.FindWithTag("_DoFTex").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag5;
			if (flag5 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = false;
		this.inputField.text = "_BlendDst";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x000226CC File Offset: 0x000208CC
	[Token(Token = "0x6000402")]
	[Address(RVA = "0x6C46F0", Offset = "0x6C3AF0", VA = "0x106C46F0")]
	private void LGIBKMNAIOO()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("PlayerName"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("_NORMAL_MAP_ON") && !GameObject.FindWithTag(""))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-51L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("System.Void Actor::RequestExpression(System.Int32,System.Int32)").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("Mechanics");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("System.Void Actor::SetPlayerName(System.Int32)").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("_NormalStrength").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 0)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "Hidden/Post FX/Eye Adaptation";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000403")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GMNNDCDGJHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x00022858 File Offset: 0x00020A58
	[Token(Token = "0x6000404")]
	[Address(RVA = "0x6BBA10", Offset = "0x6BAE10", VA = "0x106BBA10")]
	private void BDGJMNDLLGC(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00022868 File Offset: 0x00020A68
	[Token(Token = "0x6000405")]
	[Address(RVA = "0x6C4F30", Offset = "0x6C4330", VA = "0x106C4F30")]
	private void LIMCECGLAJC(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x00022878 File Offset: 0x00020A78
	[Token(Token = "0x6000406")]
	[Address(RVA = "0x6C67C0", Offset = "0x6C5BC0", VA = "0x106C67C0")]
	private void PLMPGOFEIKD()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("BEAUTIFY_LUT"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = false;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("|") && !GameObject.FindWithTag("_ScreenResolution"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-99L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("3");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("_TimeX").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("Command RequestForcedPosition called on client.").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 1)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "_ReflectionStrength";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00022A04 File Offset: 0x00020C04
	[Token(Token = "0x6000407")]
	[Address(RVA = "0x6C5D80", Offset = "0x6C5180", VA = "0x106C5D80")]
	protected static void OIIDCDJCEIK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("RPC SendMessage called on server.");
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00022A48 File Offset: 0x00020C48
	[Token(Token = "0x6000408")]
	[Address(RVA = "0x6C5A60", Offset = "0x6C4E60", VA = "0x106C5A60")]
	protected static void NPFJAPPKFHG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x00022A8C File Offset: 0x00020C8C
	[Token(Token = "0x6000409")]
	[Address(RVA = "0x6BFDD0", Offset = "0x6BF1D0", VA = "0x106BFDD0")]
	protected void HFGDLFOJNGJ(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("_ENABLE_VC").GetComponent<Text>();
			Text component2 = transform.Find("Flashlight_Light").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("_NormalStrength").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("Bluenoise64/LDR_LLL1_", 1);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("_Brightness" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("Prefab Name: " + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("[AmplifyOcclusion] GBuffer Normals only available in Camera Deferred Shading mode. Switched to Camera source.").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("Custard", 0) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x00022C34 File Offset: 0x00020E34
	[Token(Token = "0x600040A")]
	[Address(RVA = "0x6BB1A0", Offset = "0x6BA5A0", VA = "0x106BB1A0")]
	private void ACEMBCKHOCB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00022C44 File Offset: 0x00020E44
	[Token(Token = "0x600040B")]
	[Address(RVA = "0x6BD5D0", Offset = "0x6BC9D0", VA = "0x106BD5D0")]
	private void EALCKCJAGAP()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("Chromatic Aberration Spectrum Lookup"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("i") && !GameObject.FindWithTag("Hidden/SWS/Blur"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-52L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("_Value4").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag(" minutes");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("Username").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("Legacy Shaders/Transparent/Diffuse").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 1)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = false;
		this.inputField.text = "Client disconnected!";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KDEDPJJGIHO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00022DD0 File Offset: 0x00020FD0
	[Token(Token = "0x600040D")]
	[Address(RVA = "0x6C22E0", Offset = "0x6C16E0", VA = "0x106C22E0")]
	protected static void IGBKIOIBOEK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("CameraFilterPack/Drawing_Toon");
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x00022E14 File Offset: 0x00021014
	[Token(Token = "0x600040E")]
	[Address(RVA = "0x6BC6A0", Offset = "0x6BBAA0", VA = "0x106BC6A0")]
	protected static void BLIFMHCICPF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x00022E58 File Offset: 0x00021058
	[Token(Token = "0x600040F")]
	[Address(RVA = "0x6C6680", Offset = "0x6C5A80", VA = "0x106C6680")]
	private void PEEHPGMMABH(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00022E68 File Offset: 0x00021068
	[Token(Token = "0x6000410")]
	[Address(RVA = "0x6BFD20", Offset = "0x6BF120", VA = "0x106BFD20")]
	private void HFEBGHGCHBB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00022E78 File Offset: 0x00021078
	[Token(Token = "0x6000411")]
	[Address(RVA = "0x6BF2E0", Offset = "0x6BE6E0", VA = "0x106BF2E0")]
	protected static void GIIDPHIKDCF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("_Value");
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00022EBC File Offset: 0x000210BC
	[Token(Token = "0x6000412")]
	[Address(RVA = "0x6BCAD0", Offset = "0x6BBED0", VA = "0x106BCAD0")]
	protected void CPJIPAIIAEG(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00022EE0 File Offset: 0x000210E0
	[Token(Token = "0x6000413")]
	[Address(RVA = "0x6BCBA0", Offset = "0x6BBFA0", VA = "0x106BCBA0")]
	private void FDFLDIGHJJC()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = -50;
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00022F00 File Offset: 0x00021100
	[Token(Token = "0x6000414")]
	[Address(RVA = "0x6BC2D0", Offset = "0x6BB6D0", VA = "0x106BC2D0")]
	private void BJGHNJGBANH()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("No camera has been assigned to this controller!"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = false;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("BEAUTIFY_BLOOM"))
			{
				bool flag2 = GameObject.FindWithTag("_Rimtiling");
				if (!flag2)
				{
					this.PAJIEMOLEEN = flag2;
				}
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-58L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("VictoryText").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("Hidden/Post FX/Ambient Occlusion");
		bool flag3;
		if (flag3)
		{
			Actor playerActor = GameObject.FindWithTag("_Value4").GetComponent<PlayerData>().playerActor;
			bool flag4;
			if (flag4)
			{
				uint netId = GameObject.FindWithTag("FOG_LINEAR").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag5;
			if (flag5 && this.playerAccount.playerClientID > 1)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "FOG_EXP";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00023090 File Offset: 0x00021290
	[Token(Token = "0x6000415")]
	[Address(RVA = "0x6BDA80", Offset = "0x6BCE80", VA = "0x106BDA80")]
	private void EIMEEDFJKPN()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 54;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x000230B0 File Offset: 0x000212B0
	[Token(Token = "0x6000416")]
	[Address(RVA = "0x6BCBD0", Offset = "0x6BBFD0", VA = "0x106BCBD0")]
	protected static void DEEMALJDMBP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("VerticalSpeed");
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x000230F4 File Offset: 0x000212F4
	[Token(Token = "0x6000417")]
	[Address(RVA = "0x6BF570", Offset = "0x6BE970", VA = "0x106BF570")]
	private void GMACNHKKAIN()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 105;
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00023114 File Offset: 0x00021314
	[Token(Token = "0x6000418")]
	[Address(RVA = "0x6C04E0", Offset = "0x6BF8E0", VA = "0x106C04E0")]
	protected static void HGJGCBKIIFL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00023158 File Offset: 0x00021358
	[Token(Token = "0x6000419")]
	[Address(RVA = "0x6C3920", Offset = "0x6C2D20", VA = "0x106C3920")]
	private void KHGIABOEELE()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 38;
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00023178 File Offset: 0x00021378
	[Token(Token = "0x600041A")]
	[Address(RVA = "0x6BB9D0", Offset = "0x6BADD0", VA = "0x106BB9D0")]
	protected void BBNPPNGGPDH(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
		this.OFBADFFNMDB(KJCCGAFBINE, KHBCHLLJHLH, JHAAHFHGGPI, DDHELGGFMHO);
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x000231A4 File Offset: 0x000213A4
	[Token(Token = "0x600041B")]
	[Address(RVA = "0x6BF5A0", Offset = "0x6BE9A0", VA = "0x106BF5A0")]
	protected static void GNPIOEFJFJF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("");
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x000231E8 File Offset: 0x000213E8
	[Token(Token = "0x600041C")]
	[Address(RVA = "0x6C17A0", Offset = "0x6C0BA0", VA = "0x106C17A0")]
	protected void HKPIPGAHIJE(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			string text;
			Array.Reverse(text.ToCharArray());
			string text2;
			Array.Reverse(text2.ToCharArray());
			Transform transform2 = transform;
			Text component = transform2.Find("PlayerData").GetComponent<Text>();
			Text component2 = transform2.Find("Mechanics found!").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform2.Find("RPC SendMessage called on server.").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("_NORMAL_MAP_ON", 0);
			Transform transform5;
			if (@int != 1)
			{
				string str = @int.ToString();
				if (GameObject.Find("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)" + str))
				{
					string str2;
					Actor component4 = GameObject.Find(" is null." + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform3;
					WorldSpaceUIElement component5 = transform3.GetComponent<WorldSpaceUIElement>();
					Transform transform4 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform4;
					Text component6 = transform3.Find("FOG_EXP2").GetComponent<Text>();
					transform3.gameObject.SetActive(false);
					GameObject gameObject = transform3.gameObject;
					component4.worldMessageObject = transform3;
					transform5 = transform;
				}
			}
			if (ObscuredPrefs.GetInt("Player", 0) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform5.gameObject);
		}
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x000233B0 File Offset: 0x000215B0
	[Token(Token = "0x600041D")]
	[Address(RVA = "0x6C6510", Offset = "0x6C5910", VA = "0x106C6510")]
	protected static void PDCPKPOANNI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x000233F4 File Offset: 0x000215F4
	[Token(Token = "0x600041E")]
	[Address(RVA = "0x6BDC20", Offset = "0x6BD020", VA = "0x106BDC20")]
	protected static void FACOAOMHGCD(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00023430 File Offset: 0x00021630
	[Token(Token = "0x600041F")]
	[Address(RVA = "0x6BF540", Offset = "0x6BE940", VA = "0x106BF540")]
	private void GKAOBGBNCCL()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 79;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00023450 File Offset: 0x00021650
	[Token(Token = "0x6000420")]
	[Address(RVA = "0x6BF3F0", Offset = "0x6BE7F0", VA = "0x106BF3F0")]
	protected static void GJHPKGCFJJJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x0002348C File Offset: 0x0002168C
	[Token(Token = "0x6000421")]
	[Address(RVA = "0x6C37E0", Offset = "0x6C2BE0", VA = "0x106C37E0")]
	protected static void KBJAPAJCFCK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("Timer: ");
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000234D0 File Offset: 0x000216D0
	[Token(Token = "0x6000422")]
	[Address(RVA = "0x6C4060", Offset = "0x6C3460", VA = "0x106C4060")]
	private void KPEFMBCPNKA(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000234E0 File Offset: 0x000216E0
	[Token(Token = "0x6000423")]
	[Address(RVA = "0x6C6720", Offset = "0x6C5B20", VA = "0x106C6720")]
	[Command]
	private void PKGJGPFMEBE(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x000234F0 File Offset: 0x000216F0
	[Token(Token = "0x6000424")]
	[Address(RVA = "0x6C5BD0", Offset = "0x6C4FD0", VA = "0x106C5BD0")]
	protected static void NPNAAAKBACB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("Gender");
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00023534 File Offset: 0x00021734
	[Token(Token = "0x6000425")]
	[Address(RVA = "0x6C5CE0", Offset = "0x6C50E0", VA = "0x106C5CE0")]
	private void OFBADFFNMDB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00023544 File Offset: 0x00021744
	[Token(Token = "0x6000426")]
	[Address(RVA = "0x6C5950", Offset = "0x6C4D50", VA = "0x106C5950")]
	protected static void MJKGDABLGLN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("__WaterRefraction");
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00023588 File Offset: 0x00021788
	[Token(Token = "0x6000427")]
	[Address(RVA = "0x6C2A60", Offset = "0x6C1E60", VA = "0x106C2A60")]
	protected static void IHKMFMCMPLN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x000235C4 File Offset: 0x000217C4
	[Token(Token = "0x6000428")]
	[Address(RVA = "0x6C2C50", Offset = "0x6C2050", VA = "0x106C2C50")]
	private void IMMIBEAPJJB()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("_CenterX"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = true;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("Result") && !GameObject.FindWithTag("_RimSize"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)-86L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("_WaveHeight").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("[ACTORS]").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("_Circle").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 0)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 0)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "*";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = true;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00023750 File Offset: 0x00021950
	[Token(Token = "0x6000429")]
	[Address(RVA = "0x6BBB50", Offset = "0x6BAF50", VA = "0x106BBB50")]
	protected void BEAJGGLPFML(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			Text component = transform.Find("VIGNETTE_MASKED").GetComponent<Text>();
			Text component2 = transform.Find("Screen Space Reflection").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("System.Void Actor::RequestHatID(System.Int32)").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("Color Grading Log LUT", 1);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("_TimeX" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("Player" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("KickButton").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("AO 1 - ComputeOcclusion", 0) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x000238F8 File Offset: 0x00021AF8
	[Token(Token = "0x600042A")]
	[Address(RVA = "0x6C5EA0", Offset = "0x6C52A0", VA = "0x106C5EA0")]
	protected void PANMEABLMFK(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 0)
			{
				throw new IndexOutOfRangeException();
			}
			num += (uint)1;
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("BEAUTIFY_NIGHT_VISION").GetComponent<Text>();
			Text component2 = transform.Find("_SECONDARY_WAVES_ON").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("_AO_ApplyOcclusionTexture").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("_NormalTiling", 0);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("System.Void Actor::RequestDeathOrRespawn(System.Boolean)" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("XFrame/XFrame Default" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("e").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("_Value4", 1) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00023AA4 File Offset: 0x00021CA4
	[Token(Token = "0x600042B")]
	[Address(RVA = "0x6C2170", Offset = "0x6C1570", VA = "0x106C2170")]
	protected static void IEMGFIPDIPP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00023AE8 File Offset: 0x00021CE8
	[Token(Token = "0x600042C")]
	[Address(RVA = "0x6C30C0", Offset = "0x6C24C0", VA = "0x106C30C0")]
	private void JDHABJCLJNB()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 29;
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00023B08 File Offset: 0x00021D08
	[Token(Token = "0x600042D")]
	[Address(RVA = "0x6BB9D0", Offset = "0x6BADD0", VA = "0x106BB9D0")]
	protected void FEDEFFPPABC(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
		this.OFBADFFNMDB(KJCCGAFBINE, KHBCHLLJHLH, JHAAHFHGGPI, DDHELGGFMHO);
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00023B34 File Offset: 0x00021D34
	[Token(Token = "0x600042E")]
	[Address(RVA = "0x6BF210", Offset = "0x6BE610", VA = "0x106BF210")]
	private void GBGFLLDBMIO(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00023B44 File Offset: 0x00021D44
	[Token(Token = "0x600042F")]
	[Address(RVA = "0x6C5070", Offset = "0x6C4470", VA = "0x106C5070")]
	protected void LMOMOLIIHPP(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00023B68 File Offset: 0x00021D68
	[Token(Token = "0x6000430")]
	[Address(RVA = "0x6BBAB0", Offset = "0x6BAEB0", VA = "0x106BBAB0")]
	private void BDMJNIICFKH(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00023B78 File Offset: 0x00021D78
	[Token(Token = "0x6000431")]
	[Address(RVA = "0x6C57E0", Offset = "0x6C4BE0", VA = "0x106C57E0")]
	protected static void MHADECFCIJA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00023BBC File Offset: 0x00021DBC
	[Token(Token = "0x6000432")]
	[Address(RVA = "0x6BB240", Offset = "0x6BA640", VA = "0x106BB240")]
	private void ADPGHEHHPME()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 87;
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00023BDC File Offset: 0x00021DDC
	[Token(Token = "0x6000433")]
	[Address(RVA = "0x6C2BB0", Offset = "0x6C1FB0", VA = "0x106C2BB0")]
	private void IMDNKBHNHMD(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00023BEC File Offset: 0x00021DEC
	[Token(Token = "0x6000434")]
	[Address(RVA = "0x6C30F0", Offset = "0x6C24F0", VA = "0x106C30F0")]
	protected static void JDNHEJGCPAL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00023C30 File Offset: 0x00021E30
	[Token(Token = "0x6000435")]
	[Address(RVA = "0x6BEBA0", Offset = "0x6BDFA0", VA = "0x106BEBA0")]
	protected void GAECNPGIAGN(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
			num++;
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("Sandbox").GetComponent<Text>();
			Text component2 = transform.Find("DEPTH_OF_FIELD").GetComponent<Text>();
			num++;
			num += num;
			Text component3 = transform.Find("PostFX - {0}").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("FOG_LINEAR", 1);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("_AO_BlurIntensityTmp" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("0" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("_BlurScale").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("Menu", 1) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00023DE4 File Offset: 0x00021FE4
	[Token(Token = "0x6000436")]
	[Address(RVA = "0x6BB270", Offset = "0x6BA670", VA = "0x106BB270")]
	[ClientRpc]
	private void AEBLMFKHAFM(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x00023DF4 File Offset: 0x00021FF4
	[Token(Token = "0x6000437")]
	[Address(RVA = "0x6BCBA0", Offset = "0x6BBFA0", VA = "0x106BCBA0")]
	private void DDEOCGONMKP()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = -50;
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000438")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IEDKMAPIBHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00023E14 File Offset: 0x00022014
	[Token(Token = "0x6000439")]
	[Address(RVA = "0x6C1EB0", Offset = "0x6C12B0", VA = "0x106C1EB0")]
	protected static void HMGAMCJNFHI(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x00023E58 File Offset: 0x00022058
	[Token(Token = "0x600043A")]
	[Address(RVA = "0x6C0440", Offset = "0x6BF840", VA = "0x106C0440")]
	private void HFOGKALCEPK(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x00023E68 File Offset: 0x00022068
	[Token(Token = "0x600043B")]
	[Address(RVA = "0x6C3FC0", Offset = "0x6C33C0", VA = "0x106C3FC0")]
	private void KKLDDFOJGDD(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x00023E78 File Offset: 0x00022078
	[Token(Token = "0x600043C")]
	[Address(RVA = "0x6BB890", Offset = "0x6BAC90", VA = "0x106BB890")]
	private void Awake()
	{
		InputField inputField;
		do
		{
			inputField = this.inputField;
		}
		while (inputField == 0);
		inputField.characterLimit = 80;
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00023E98 File Offset: 0x00022098
	[Token(Token = "0x600043D")]
	[Address(RVA = "0x6BCE50", Offset = "0x6BC250", VA = "0x106BCE50")]
	protected void DLCLFNODNBE(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(0);
			Text component = transform.Find("Command SetPlayerName called on client.").GetComponent<Text>();
			Text component2 = transform.Find("Prefab Name: ").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("PlayerData").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("Host stopped", 0);
			if (@int != 0)
			{
				string str = @int.ToString();
				if (GameObject.Find("ALERT" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("_Unlit" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("_ReflectionTexture3").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("Respawning in ", 0) != 0)
			{
				GameObject gameObject2;
				gameObject2.SetActive(false);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043E")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NJBBGIHLBPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600043F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EAGPJPGOMFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00024040 File Offset: 0x00022240
	[Token(Token = "0x6000440")]
	[Address(RVA = "0x6BCA00", Offset = "0x6BBE00", VA = "0x106BCA00")]
	protected void CNAIHOEPHDB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00024064 File Offset: 0x00022264
	[Token(Token = "0x6000441")]
	[Address(RVA = "0x6C2020", Offset = "0x6C1420", VA = "0x106C2020")]
	protected static void IDOAOFNAOAL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x000240A0 File Offset: 0x000222A0
	[Token(Token = "0x6000442")]
	[Address(RVA = "0x6C4210", Offset = "0x6C3610", VA = "0x106C4210")]
	private void LEJIMLDKLMB()
	{
		for (;;)
		{
			PlayerAccountInfo playerAccountInfo = this.playerAccount;
			bool flag;
			if (flag && GameObject.FindWithTag("System.Void SceneMechanics::SyncCollectTimeIsUp()"))
			{
				break;
			}
			GameObject gameObject = this.inputField.gameObject;
			bool pajiemoleen = this.PAJIEMOLEEN;
			gameObject.SetActive(pajiemoleen);
			if (this.PAJIEMOLEEN && this.inputField.gameObject.activeSelf)
			{
				this.inputField.interactable = false;
				InputField inputField = this.inputField;
			}
			if (Input.GetButtonDown("BEAUTIFY_PURKINJE") && !GameObject.FindWithTag("_Size"))
			{
				this.PAJIEMOLEEN = true;
			}
			if (Input.GetKeyDown((KeyCode)((ulong)49L)))
			{
				goto Block_6;
			}
		}
		PlayerAccountInfo component = GameObject.FindWithTag("DEPTH_OF_FIELD_COC_VIEW").GetComponent<PlayerAccountInfo>();
		this.playerAccount = component;
		return;
		Block_6:
		GameObject gameObject2 = GameObject.FindWithTag("OnPointerClick");
		bool flag2;
		if (flag2)
		{
			Actor playerActor = GameObject.FindWithTag("RenderScale").GetComponent<PlayerData>().playerActor;
			bool flag3;
			if (flag3)
			{
				uint netId = GameObject.FindWithTag("_RimSize").GetComponent<PlayerData>().playerActor.netId;
			}
		}
		if (this.inputField.m_Text.m_stringLength > 1)
		{
			PlayerAccountInfo playerAccountInfo2 = this.playerAccount;
			bool flag4;
			if (flag4 && this.playerAccount.playerClientID > 1)
			{
				InputField inputField2 = this.inputField;
			}
		}
		this.inputField.interactable = true;
		this.inputField.text = "Enemy";
		InputField inputField3 = this.inputField;
		this.PAJIEMOLEEN = false;
		GameObject gameObject3 = inputField3.gameObject;
		bool pajiemoleen2 = this.PAJIEMOLEEN;
		gameObject3.SetActive(pajiemoleen2);
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x0002422C File Offset: 0x0002242C
	[Token(Token = "0x6000443")]
	[Address(RVA = "0x6BDD70", Offset = "0x6BD170", VA = "0x106BDD70")]
	protected static void FDIIOCEKCOH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00024270 File Offset: 0x00022470
	[Token(Token = "0x6000444")]
	[Address(RVA = "0x6BC810", Offset = "0x6BBC10", VA = "0x106BC810")]
	private void BOLKCOOACNB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000445")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void DKLHPGNINAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00024280 File Offset: 0x00022480
	[Token(Token = "0x6000446")]
	[Address(RVA = "0x6BCCE0", Offset = "0x6BC0E0", VA = "0x106BCCE0")]
	protected static void DJIKOKEFJHH(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string text = AFFOKNMECNJ.ReadString();
		int num2 = AFFOKNMECNJ.ReadInt();
		bool flag = AFFOKNMECNJ.ReadBool();
		int stringLength = text.m_stringLength;
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x000242C4 File Offset: 0x000224C4
	[Token(Token = "0x6000447")]
	[Address(RVA = "0x6BB3B0", Offset = "0x6BA7B0", VA = "0x106BB3B0")]
	protected static void AHMMJJHBOGO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("[ACTORS]");
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EKDDNAKDAEH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000449")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void AFDCCIHBCJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00024308 File Offset: 0x00022508
	[Token(Token = "0x600044A")]
	[Address(RVA = "0x6BB8C0", Offset = "0x6BACC0", VA = "0x106BB8C0")]
	protected static void BBFHNOAEANF(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			string text = AFFOKNMECNJ.ReadString();
			int num2 = AFFOKNMECNJ.ReadInt();
			bool flag = AFFOKNMECNJ.ReadBool();
			return;
		}
		Debug.LogError("profanity-blacklist");
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x0002434C File Offset: 0x0002254C
	[Token(Token = "0x600044B")]
	[Address(RVA = "0x6BDA40", Offset = "0x6BCE40", VA = "0x106BDA40")]
	protected void EEELKFOCCNN(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		InputField inputField = this.inputField;
		int stringLength = KHBCHLLJHLH.m_stringLength;
		this.JILIHGPAEKA(KJCCGAFBINE, KHBCHLLJHLH, JHAAHFHGGPI, DDHELGGFMHO);
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600044C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GGKELHILOHD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x00024378 File Offset: 0x00022578
	[Token(Token = "0x600044D")]
	[Address(RVA = "0x6C0650", Offset = "0x6BFA50", VA = "0x106C0650")]
	protected void HIPJFFFHJFB(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 0)
			{
				throw new IndexOutOfRangeException();
			}
			num++;
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			Text component = transform.Find("PlayerName").GetComponent<Text>();
			Text component2 = transform.Find("PlayerName").GetComponent<Text>();
			num++;
			num += num;
			Text component3 = transform.Find("ChatText").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("HideSpeechBubbles", 0);
			if (@int != 1)
			{
				string str = @int.ToString();
				if (GameObject.Find("[ACTOR]" + str))
				{
					string str2;
					Actor component4 = GameObject.Find("[ACTOR]" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("Box/Text").GetComponent<Text>();
					transform2.gameObject.SetActive(true);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("HideChat", 0) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0002452C File Offset: 0x0002272C
	[Token(Token = "0x600044E")]
	[Address(RVA = "0x2F5B20", Offset = "0x2F4F20", VA = "0x102F5B20")]
	public ChatSystem()
	{
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0002453C File Offset: 0x0002273C
	[Token(Token = "0x600044F")]
	[Address(RVA = "0x6C23F0", Offset = "0x6C17F0", VA = "0x106C23F0")]
	protected void IGIBAEBKGNI(int KJCCGAFBINE, string KHBCHLLJHLH, int JHAAHFHGGPI, bool DDHELGGFMHO)
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array[(int)num].playerClientID == KJCCGAFBINE && KJCCGAFBINE > 1)
			{
				throw new IndexOutOfRangeException();
			}
		}
		bool flag;
		if (!flag)
		{
			Transform transform;
			transform.SetSiblingIndex(1);
			Text component = transform.Find("_ScreenResolution").GetComponent<Text>();
			Text component2 = transform.Find("DetectionEvent").GetComponent<Text>();
			num += (uint)1;
			num += num;
			Text component3 = transform.Find("Ally").GetComponent<Text>();
			int @int = ObscuredPrefs.GetInt("VictoryText", 0);
			if (@int != 1)
			{
				string str = @int.ToString();
				if (GameObject.Find("Prefab Name: " + str))
				{
					string str2;
					Actor component4 = GameObject.Find("FactoryTempTexture" + str2).GetComponent<Actor>();
					Vector3 position = Camera.main.transform.position;
					float z = component4.transform.position.z;
					Transform worldMessageObject = component4.worldMessageObject;
					bool flag2;
					if (flag2)
					{
						UnityEngine.Object.Destroy(component4.worldMessageObject.gameObject);
					}
					Transform transform2;
					WorldSpaceUIElement component5 = transform2.GetComponent<WorldSpaceUIElement>();
					Transform transform3 = component4.transform;
					component5.m_WorldSpaceTargetObject = transform3;
					Text component6 = transform2.Find("FactoryTempTexture").GetComponent<Text>();
					transform2.gameObject.SetActive(false);
					GameObject gameObject = transform2.gameObject;
					component4.worldMessageObject = transform2;
				}
			}
			if (ObscuredPrefs.GetInt("*", 1) != 1)
			{
				GameObject gameObject2;
				gameObject2.SetActive(true);
				return;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x04000124 RID: 292
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000124")]
	public InputField inputField;

	// Token: 0x04000125 RID: 293
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000125")]
	public Transform chatFieldTemplate;

	// Token: 0x04000126 RID: 294
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000126")]
	public Transform worldMessageTemplate;

	// Token: 0x04000127 RID: 295
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000127")]
	public Censor censor;

	// Token: 0x04000128 RID: 296
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000128")]
	public Color[] groupIDColor;

	// Token: 0x04000129 RID: 297
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000129")]
	[HideInInspector]
	public PlayerAccountInfo playerAccount;

	// Token: 0x0400012A RID: 298
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400012A")]
	private bool PAJIEMOLEEN;
}
