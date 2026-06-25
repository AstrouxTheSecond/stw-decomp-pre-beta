using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security;
using System.Threading;
using Calcatz.WorldSpaceCanvasUI;
using CodeStage.AntiCheat.Storage;
using Cpp2IlInjected;
using HorizonBasedAmbientOcclusion;
using LightReflectiveMirror;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000033 RID: 51
[Token(Token = "0x2000033")]
public class MainMechanics : MonoBehaviour
{
	// Token: 0x060006ED RID: 1773 RVA: 0x00032568 File Offset: 0x00030768
	[Token(Token = "0x60006ED")]
	[Address(RVA = "0x8FFFD0", Offset = "0x8FF3D0", VA = "0x108FFFD0")]
	private void MBFMDKANDDG()
	{
		this.MHDMFIKLJLH();
		Transform transform = GameObject.Find("4").transform;
		this.custardPosParent = transform;
		this.HLDANOJMPHH();
		Application.targetFrameRate = 52;
		if (!GameObject.FindWithTag("System.Void Actor::SyncScream()"))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.OGMDOLLCJHK();
		Transform transform2 = this.custardPosParent;
		int num2 = 0;
		int num3 = 0;
		int childCount = transform2.childCount;
		if (num3 < childCount)
		{
			this.custardPosParent.GetChild(num2).GetChild(0).gameObject.SetActive(false);
			Transform transform3 = this.custardPosParent;
			num2++;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[0];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 1)
		{
			AudioSource audioSource2 = array2[1];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x00032654 File Offset: 0x00030854
	[Token(Token = "0x60006EE")]
	[Address(RVA = "0x8F4D90", Offset = "0x8F4190", VA = "0x108F4D90")]
	private void DFDHAABLJBM()
	{
		this.LKIDFAKGLLO();
		Transform transform = GameObject.Find("_RotationMatrix").transform;
		this.custardPosParent = transform;
		this.CIENKBCEHNI();
		Application.targetFrameRate = 94;
		if (!GameObject.FindWithTag("_AO_DepthMipmap"))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.OGMDOLLCJHK();
		Transform transform2 = this.custardPosParent;
		int num2 = 0;
		int num3 = 0;
		int childCount = transform2.childCount;
		if (num3 < childCount)
		{
			this.custardPosParent.GetChild(num2).GetChild(1).gameObject.SetActive(false);
			Transform transform3 = this.custardPosParent;
			num2++;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[0];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 0)
		{
			AudioSource audioSource2 = array2[0];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00032740 File Offset: 0x00030940
	[Token(Token = "0x60006EF")]
	[Address(RVA = "0x8FA220", Offset = "0x8F9620", VA = "0x108FA220")]
	private void GIOBBOEBBAK()
	{
		Transform parent;
		for (;;)
		{
			if (Input.GetButtonDown("Refreshed server list!"))
			{
				GameObject gameObject = this.pauseMenu.gameObject;
				bool active = this.pauseMenu.gameObject.activeSelf;
				gameObject.SetActive(active);
				if (this.pauseMenu.gameObject.activeSelf)
				{
					this.characterCustomization.gameObject.SetActive(true);
				}
				this.playerListNameTemplate.gameObject.SetActive(true);
				this.BDAFNFJMOIL();
			}
			if (!this.isReady)
			{
				return;
			}
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.SANDBOX)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)");
				if (array.Length > 1)
				{
					break;
				}
				this.BKGHCKEPMOO = 1929f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.MHJFNJGHHDA();
				this.BFKOPGAMJEE = 1644f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 1)
				{
					goto IL_45F;
				}
				float volume = array2[1].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 0)
				{
					goto IL_465;
				}
				float volume2 = array3[0].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					goto IL_46B;
				}
				AudioSource audioSource = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 0)
				{
					goto IL_471;
				}
				float volume3 = array5[0].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 0)
				{
					goto IL_477;
				}
			}
			if (array6.Length <= 1)
			{
				goto IL_47D;
			}
			float volume4 = array6[1].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 0)
			{
				goto IL_483;
			}
			float volume5 = array7[0].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 0)
			{
				goto IL_489;
			}
			AudioSource audioSource2 = array8[0];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				goto IL_48F;
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("_SunPos");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (flag)
			{
				goto IL_457;
			}
			canvasGroup.gameObject.SetActive(true);
			GameObject gameObject2 = GameObject.FindWithTag("Flashlight_Light");
			bool flag2;
			if (flag2 && Input.GetButtonDown("_FurColor"))
			{
				this.characterCustomization.gameObject.SetActive(true);
			}
			if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS && Input.GetButtonDown("Action"))
			{
				if (this.gameMode == (MainMechanics.HBGPFEJHCLO)5)
				{
					int length = GameObject.FindGameObjectsWithTag("Hidden/Amplify Occlusion/Occlusion").Length;
					this.aiCount = length;
				}
				GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
				bool active2 = !this.sandboxUI.uiParent.gameObject.activeSelf;
				gameObject3.SetActive(active2);
			}
			float z = this.cameraMain.transform.position.z;
			float z2 = this.cameraMain.transform.forward.z;
			IntPtr intPtr = (IntPtr)0;
			bool flag3;
			if (!flag3)
			{
				goto Block_21;
			}
			Collider collider;
			Actor component = collider.GetComponent<Actor>();
			bool flag4;
			if (flag4)
			{
				Text text2 = this.charNameText;
				Collider collider2;
				Actor component2 = collider2.GetComponent<Actor>();
				bool flag5;
				if (flag5)
				{
					CharacterModelData characterModelData = component2.characterModelData;
					Text text3 = this.charNameText;
					string str;
					string playerName = GameObject.Find("_FXColor" + str).GetComponent<PlayerAccountInfo>().playerName;
				}
			}
			Color pcieionboaf = this.PCIEIONBOAF;
			float deltaTime7 = Time.deltaTime;
			Color color;
			if (color != 0)
			{
				return;
			}
		}
		parent = this.custardPingTemplate.parent;
		Transform transform;
		WorldSpaceUIElement component3 = transform.GetComponent<WorldSpaceUIElement>();
		throw new IndexOutOfRangeException();
		Block_21:
		Text text4 = this.charNameText;
		Color ihjoomponmh = this.IHJOOMPONMH;
		float deltaTime8 = Time.deltaTime;
		return;
		IL_457:
		GameObject gameObject4;
		gameObject4.SetActive(true);
		IL_45F:
		throw new IndexOutOfRangeException();
		IL_465:
		throw new IndexOutOfRangeException();
		IL_46B:
		throw new IndexOutOfRangeException();
		IL_471:
		throw new IndexOutOfRangeException();
		IL_477:
		throw new IndexOutOfRangeException();
		IL_47D:
		throw new IndexOutOfRangeException();
		IL_483:
		throw new IndexOutOfRangeException();
		IL_489:
		throw new IndexOutOfRangeException();
		IL_48F:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x00032BE8 File Offset: 0x00030DE8
	[Token(Token = "0x60006F0")]
	[Address(RVA = "0x8F9C70", Offset = "0x8F9070", VA = "0x108F9C70")]
	public void GHFPPKOFBCA()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 1)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = false;
		if (GameObject.Find("Room "))
		{
			float detailObjectDensity = GameObject.Find("Attempt change to ").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(true);
			num++;
		}
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x00032C78 File Offset: 0x00030E78
	[Token(Token = "0x60006F1")]
	[Address(RVA = "0x901EA0", Offset = "0x9012A0", VA = "0x10901EA0")]
	public void SwitchToPauseMenuSettings()
	{
		this.pauseMenuMain.gameObject.SetActive(false);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x00032CB0 File Offset: 0x00030EB0
	[Token(Token = "0x60006F2")]
	[Address(RVA = "0x8F4F60", Offset = "0x8F4360", VA = "0x108F4F60")]
	private void DKEFBIJKMNB()
	{
		while (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("Command ChangeCharacterSandbox called on client.", 0f);
			this.globalShaderStrength = 551f;
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapData[] array = new LightmapData[0];
			int length;
			if (array.Length > 1)
			{
				if (lightmaps.Length <= 1)
				{
					goto IL_17F;
				}
				LightmapData lightmapData = lightmaps[1];
				LightmapData lightmapData2 = new LightmapData();
				Texture2D lightmapDir = lightmapData.lightmapDir;
				lightmapData2.lightmapDir = lightmapDir;
				Texture2D shadowMask = lightmapData.shadowMask;
				lightmapData2.shadowMask = shadowMask;
				length = array.Length;
				if (length <= 1)
				{
					goto IL_17F;
				}
				array[1] = lightmapData2;
			}
			LightmapSettings.lightmaps = array;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)length;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)length;
			RenderSettings.reflectionIntensity = (float)length;
			if (GameObject.Find("Username"))
			{
				GameObject.Find("Text").SetActive(true);
			}
			Light[] array2 = UnityEngine.Object.FindObjectsOfType<Light>();
			if (array2.Length > 0)
			{
				Light light = array2[0];
				if (!(light.name != "BEAUTIFY_BLOOM"))
				{
					continue;
				}
				light.enabled = true;
			}
			int length2 = GameObject.FindGameObjectsWithTag("").Length;
			uint num;
			if (num < (uint)length2)
			{
				if (num >= (uint)length2)
				{
					goto IL_17F;
				}
				num += (uint)1;
			}
			if (GameObject.Find("|"))
			{
				Light component = GameObject.Find("BEAUTIFY_DALTONIZE").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 508f;
			break;
			IL_17F:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x00032E48 File Offset: 0x00031048
	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x8F7400", Offset = "0x8F6800", VA = "0x108F7400")]
	public void FBIBJIDNDBH()
	{
		int @int = ObscuredPrefs.GetInt("CameraFilterPack/Color_Contrast", 1);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("CameraFilterPack/Colors_Brightness");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				int num = 0;
				Transform transform = GameObject.Find("NetworkManager").transform;
				GameObject[] array3 = this.startLocations;
				if (num >= array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float z = array3[num].transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("Connecting").transform;
				GameObject[] array4 = this.startLocations;
				if (num >= array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Quaternion rotation = array4[num].transform.rotation;
			}
		}
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x00032F2C File Offset: 0x0003112C
	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x8FCF70", Offset = "0x8FC370", VA = "0x108FCF70")]
	private void JPLGADAFKMO()
	{
		if (Input.GetButtonDown("Beautify/BeautifyBasic"))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(false);
			}
			this.playerListNameTemplate.gameObject.SetActive(false);
			this.MHJFNJGHHDA();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)7 || hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)6)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("_Red_C");
				if (array.Length > 0)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 1105f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.OIIOAMMKADO();
				this.BFKOPGAMJEE = 1535f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume = array2[0].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[1].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource = array4[0];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[0].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
			}
			if (array6.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume4 = array6[0].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource2 = array8[1];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[1].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("Attempting to remove a RenderTexture that was not allocated: {0}");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(false);
				GameObject gameObject2 = GameObject.FindWithTag("Beautify/BeautifyBasic");
				bool flag2;
				if (flag2 && Input.GetButtonDown("_Value4"))
				{
					this.characterCustomization.gameObject.SetActive(true);
				}
				if (this.gameMode == (MainMechanics.HBGPFEJHCLO)5 && Input.GetButtonDown("{0}.{1}.{2}"))
				{
					if (this.gameMode == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
					{
						int length = GameObject.FindGameObjectsWithTag("_Value3").Length;
						this.aiCount = length;
					}
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = !this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (!flag3)
				{
				}
				Collider collider;
				Actor component2 = collider.GetComponent<Actor>();
				bool flag4;
				if (flag4)
				{
					Text text2 = this.charNameText;
					Collider collider2;
					Actor component3 = collider2.GetComponent<Actor>();
					bool flag5;
					if (flag5)
					{
						CharacterModelData characterModelData = component3.characterModelData;
						Text text3 = this.charNameText;
						if (component3.usePlayerName > -1)
						{
							string str;
							string playerName = GameObject.Find("_EdgeFade" + str).GetComponent<PlayerAccountInfo>().playerName;
						}
					}
					Color ajkponjimjk;
					if (component3.teamID == 0)
					{
						ajkponjimjk = this.AJKPONJIMJK;
						float deltaTime7 = Time.deltaTime;
						return;
					}
					float deltaTime8 = Time.deltaTime;
					Color value = ajkponjimjk;
					uint num;
					num.m_value = value;
					num.m_value = value;
					Color color;
					color.r = (float)num;
					color.a = (float)num;
				}
				float deltaTime9 = Time.deltaTime;
			}
			CharacterModelData characterModelData2;
			characterModelData2.gameObject.SetActive(true);
		}
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x00033400 File Offset: 0x00031600
	[Token(Token = "0x60006F5")]
	[Address(RVA = "0x8F3280", Offset = "0x8F2680", VA = "0x108F3280")]
	private IEnumerator CAGFPEIAPGJ()
	{
		/*
An exception occurred when decompiling this method (060006F5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::CAGFPEIAPGJ()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x00033424 File Offset: 0x00031624
	[Token(Token = "0x60006F6")]
	[Address(RVA = "0x905220", Offset = "0x904620", VA = "0x10905220")]
	public void PNMJKEKOKFF(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(1);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "NetworkManager";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x00033488 File Offset: 0x00031688
	[Token(Token = "0x60006F7")]
	[Address(RVA = "0x8F75F0", Offset = "0x8F69F0", VA = "0x108F75F0")]
	public void FDLAAHIHOLE(AudioClip LJEFEDKPPIM)
	{
		AudioSource[] array = this.musicSources;
		int gaeomlocnjc = this.GAEOMLOCNJC;
		this.GAEOMLOCNJC = (int)((ulong)0L);
		int num = 0;
		if (num < array.Length)
		{
			if (!(array[num].clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc2].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc3 = this.GAEOMLOCNJC;
			if (gaeomlocnjc3 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc3].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x0003354C File Offset: 0x0003174C
	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x8F70F0", Offset = "0x8F64F0", VA = "0x108F70F0")]
	public void EPHICMIOEOG()
	{
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)5)
		{
			int length = GameObject.FindGameObjectsWithTag("Hidden/Amplify Occlusion/Occlusion").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x00033580 File Offset: 0x00031780
	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x8F8F80", Offset = "0x8F8380", VA = "0x108F8F80")]
	private IEnumerator FHOPDNNIFOC(AudioClip LJEFEDKPPIM)
	{
		/*
An exception occurred when decompiling this method (060006F9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::FHOPDNNIFOC(UnityEngine.AudioClip)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(IFAGGCINAGH::System.IDisposable.Dispose, ldloc:IFAGGCINAGH(var_0)); 	stfld:MainMechanics(IFAGGCINAGH::<>4__this, ldloc:IFAGGCINAGH(var_0), ldloc:MainMechanics(this)); 	stfld:int32(IFAGGCINAGH::<>1__state, ldloc:IFAGGCINAGH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:AudioClip(IFAGGCINAGH::soundtrack, ldloc:IFAGGCINAGH(var_0), ldloc:AudioClip(LJEFEDKPPIM)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x000335AC File Offset: 0x000317AC
	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x8F1C40", Offset = "0x8F1040", VA = "0x108F1C40")]
	private void AJOCAMFGJHB()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_82;
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num++;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("1-2");
		if (array2.Length > 1)
		{
			if (array2.Length <= 1)
			{
				goto IL_82;
			}
			array2[1].SetActive(false);
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag(":");
		if (array3.Length > 1)
		{
			if (array3.Length <= 1)
			{
				goto IL_82;
			}
			array3[1].SetActive(false);
		}
		return;
		IL_82:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x00033648 File Offset: 0x00031848
	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x8FB670", Offset = "0x8FAA70", VA = "0x108FB670")]
	private void HGFGOBFALJI()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 0)
		{
			array[0].gameObject.SetActive(false);
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_BloomTex1");
		int num = 0;
		int num2 = 0;
		int length = array2.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_74;
			}
			num++;
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("_RefractionAmount");
		int num3 = 0;
		int num4 = 0;
		int length2 = array3.Length;
		if (num4 < length2)
		{
			if (num3 >= length2)
			{
				goto IL_74;
			}
			num3++;
		}
		return;
		IL_74:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x000336D4 File Offset: 0x000318D4
	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x8FCA70", Offset = "0x8FBE70", VA = "0x108FCA70")]
	public void JFPOLGBEEIH(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(0);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "Text";
		transform.gameObject.SetActive(false);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00033738 File Offset: 0x00031938
	[Token(Token = "0x60006FD")]
	[Address(RVA = "0x8FCDF0", Offset = "0x8FC1F0", VA = "0x108FCDF0")]
	private void JJPPJPFJMND()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_78;
			}
			GameObject gameObject;
			gameObject.SetActive(true);
			num++;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("HideChat");
		if (array2.Length > 1)
		{
			if (array2.Length <= 1)
			{
				goto IL_78;
			}
			array2[1].SetActive(false);
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("Chat");
		if (array3.Length > 0)
		{
			array3[0].SetActive(true);
		}
		return;
		IL_78:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x000337C8 File Offset: 0x000319C8
	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x9056A0", Offset = "0x904AA0", VA = "0x109056A0")]
	public void SpawnHats()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Hat");
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num < length)
			{
				Transform transform;
				GameObject gameObject = transform.GetChild(0).gameObject;
				gameObject.SetActive(false);
				if (num < array.Length)
				{
					string name = gameObject.name;
					Transform transform2 = this.SelectHatTransformByName(name);
					if (num < array.Length)
					{
						Transform transform3;
						transform3.gameObject.SetActive(true);
						throw new IndexOutOfRangeException();
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x00033894 File Offset: 0x00031A94
	[Token(Token = "0x60006FF")]
	[Address(RVA = "0x8F3550", Offset = "0x8F2950", VA = "0x108F3550")]
	private void CBEHCDKDJMH()
	{
		while (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("Map", 0f);
			this.globalShaderStrength = 920f;
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapData[] array = new LightmapData[0];
			int length;
			if (array.Length > 0)
			{
				if (lightmaps.Length <= 0)
				{
					goto IL_18C;
				}
				LightmapData lightmapData = lightmaps[0];
				LightmapData lightmapData2 = new LightmapData();
				Texture2D lightmapDir = lightmapData.lightmapDir;
				lightmapData2.lightmapDir = lightmapDir;
				Texture2D shadowMask = lightmapData.shadowMask;
				lightmapData2.shadowMask = shadowMask;
				length = array.Length;
				if (length == 0)
				{
					goto IL_18C;
				}
				array[0] = lightmapData2;
			}
			LightmapSettings.lightmaps = array;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)length;
			RenderSettings.fogMode = (FogMode)((ulong)0L);
			RenderSettings.fogEndDistance = (float)length;
			RenderSettings.reflectionIntensity = (float)length;
			if (GameObject.Find("_UseIntersectionFoam"))
			{
				GameObject.Find("KickButton").SetActive(false);
			}
			Light[] array2 = UnityEngine.Object.FindObjectsOfType<Light>();
			if (array2.Length > 1)
			{
				if (array2.Length <= 1)
				{
					goto IL_18C;
				}
				Light light = array2[1];
				if (!(light.name != "_WaterShallowColor"))
				{
					continue;
				}
				light.enabled = true;
			}
			GameObject[] array3 = GameObject.FindGameObjectsWithTag("(Missing)");
			if (array3.Length > 0)
			{
				array3[0].SetActive(false);
			}
			if (GameObject.Find(":"))
			{
				Light component = GameObject.Find("_BloomWeights2").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 748f;
			break;
			IL_18C:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00033A38 File Offset: 0x00031C38
	[Token(Token = "0x6000700")]
	[Address(RVA = "0x8FE540", Offset = "0x8FD940", VA = "0x108FE540")]
	private void KJIKIHNBMID()
	{
		this.MHDMFIKLJLH();
		Transform transform = GameObject.Find("Password").transform;
		this.custardPosParent = transform;
		this.JHKOIEBFLLF();
		Application.targetFrameRate = 21;
		if (!GameObject.FindWithTag("TOP HAT"))
		{
			Application.LoadLevel(1);
		}
		float num = this.globalShaderStrength;
		this.IPCAGMFJGGA();
		if (this.custardPosParent.childCount > 0)
		{
			this.custardPosParent.GetChild(0).GetChild(1).gameObject.SetActive(true);
			Transform transform2 = this.custardPosParent;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[1];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 1)
		{
			AudioSource audioSource2 = array2[1];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00033B10 File Offset: 0x00031D10
	[Token(Token = "0x6000701")]
	[Address(RVA = "0x8F7740", Offset = "0x8F6B40", VA = "0x108F7740")]
	public void FEFFFIMNGIK()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
		if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.NONE)
		{
			Transform transform = GameObject.Find("8").transform;
			this.custardPosParent = transform;
			MonoBehaviour.print("[AmplifyOcclusion] System does not support CopyTexture. CacheAware will be disabled.");
			int num = 0;
			if (this.newbornSpawnCount > num)
			{
				Transform transform2 = this.custardPosParent;
				int childCount = transform2.childCount;
				int index = UnityEngine.Random.Range(0, childCount);
				Vector3 position = transform2.GetChild(index).position;
				Transform transform3 = this.aiPrefab;
				float z = position.z;
				Quaternion rotation = base.transform.rotation;
				int num2 = this.overrideCharacterID;
				AI ai;
				ai.characterID = (int)((uint)4);
				num++;
				ai.canRespawn = false;
			}
		}
		if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)8 || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			this.PHHLJBKJJLD();
			if (this.gameMode == (MainMechanics.HBGPFEJHCLO)5)
			{
				Transform transform4 = this.versusStartLocation;
				Transform transform5 = this.aiPrefab;
				Vector3 position2 = transform4.position;
				Quaternion identity = Quaternion.identity;
				Transform transform6;
				AI component = transform6.GetComponent<AI>();
				this.collectAI = component;
				component.aiType = (AI.IPOIOIDKMMC)((ulong)0L);
				AI ai2 = this.collectAI;
				int characterID = this.slendytubbyID;
				ai2.characterID = characterID;
				this.collectAI.canRespawn = false;
				IEnumerator routine = this.EFBOKCNFJIN();
				Coroutine coroutine = base.StartCoroutine(routine);
			}
			if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
			{
				MainMechanics.JKEPBEHOFEI jkepbehofei;
				jkepbehofei.System.IDisposable.Dispose();
				jkepbehofei.<>1__state = (int)((ulong)1L);
				jkepbehofei.<>4__this = this;
				Coroutine coroutine2 = base.StartCoroutine(jkepbehofei);
			}
			if (this.gameMode == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Color pcieionboaf = this.PCIEIONBOAF;
				this.AJKPONJIMJK = pcieionboaf;
			}
			this.PMELFJLGNIG();
			this.timerText.transform.parent.gameObject.SetActive(false);
			if (this.gameMode == (MainMechanics.HBGPFEJHCLO)8)
			{
				this.mobileSandboxButton.gameObject.SetActive(false);
				Toggle disableAIToggle = this.sandboxUI.disableAIToggle;
				bool <active>k__BackingField = NetworkServer.<active>k__BackingField;
				disableAIToggle.interactable = <active>k__BackingField;
				this.COGKOBLPLGE();
			}
		}
		this.isReady = false;
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00033CF8 File Offset: 0x00031EF8
	[Token(Token = "0x6000702")]
	[Address(RVA = "0x8F3220", Offset = "0x8F2620", VA = "0x108F3220")]
	public void CAGAAPIGCIE()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00033D30 File Offset: 0x00031F30
	[Token(Token = "0x6000703")]
	[Address(RVA = "0x8F4380", Offset = "0x8F3780", VA = "0x108F4380")]
	public void CPEAGNBJGAJ()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00033D68 File Offset: 0x00031F68
	[Token(Token = "0x6000704")]
	[Address(RVA = "0x8F6F00", Offset = "0x8F6300", VA = "0x108F6F00")]
	public void EPABKAKICDE()
	{
		int @int = ObscuredPrefs.GetInt("FactoryTempTexture", 1);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("4-6");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				int num = 0;
				Transform transform = GameObject.Find("System.Void Actor::SyncAttack(System.Int32,System.String)").transform;
				GameObject[] array3 = this.startLocations;
				if (num >= array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float z = array3[num].transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("Location").transform;
				GameObject[] array4 = this.startLocations;
				if (num >= array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Quaternion rotation = array4[num].transform.rotation;
			}
		}
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x00033E4C File Offset: 0x0003204C
	[Token(Token = "0x6000705")]
	[Address(RVA = "0x8F7D10", Offset = "0x8F7110", VA = "0x108F7D10")]
	public void FGIJOICFLHL()
	{
		SWNetworkManager component = GameObject.FindWithTag("Water Shadow Mask").GetComponent<SWNetworkManager>();
		component.preventOnDisconnect = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Prefab Name: ");
		NetworkServer.Shutdown();
		Thread.Sleep(-106);
		NetworkClient.Disconnect();
		if (GameObject.FindWithTag("_Red_R"))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_Value4"));
		}
		UnityEngine.Object.Destroy(component.gameObject);
		Application.LoadLevel(0);
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x00033EC8 File Offset: 0x000320C8
	[Token(Token = "0x6000706")]
	[Address(RVA = "0x8FCBF0", Offset = "0x8FBFF0", VA = "0x108FCBF0")]
	public void JHKOIEBFLLF()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 8)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = (qualityLevel != 0);
		if (GameObject.Find("_ScreenResolution"))
		{
			float detailObjectDensity = GameObject.Find("Legacy Shaders/Transparent/Diffuse").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 0)
		{
			array[0].blobShadow.gameObject.SetActive(true);
		}
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00033F54 File Offset: 0x00032154
	[Token(Token = "0x6000707")]
	[Address(RVA = "0x8F5C20", Offset = "0x8F5020", VA = "0x108F5C20")]
	public void EHDKMFLGGEP(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(1);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "_RedAmplifier";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00033FB8 File Offset: 0x000321B8
	[Token(Token = "0x6000708")]
	[Address(RVA = "0x8FC630", Offset = "0x8FBA30", VA = "0x108FC630")]
	public void IEMGIIJOBFH(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 1);
		Transform transform;
		Transform child = transform.GetChild(0);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "_ShadowMask";
		transform.gameObject.SetActive(false);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x0003401C File Offset: 0x0003221C
	[Token(Token = "0x6000709")]
	[Address(RVA = "0x8F4380", Offset = "0x8F3780", VA = "0x108F4380")]
	public void DJBNBFJHMGA()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00034054 File Offset: 0x00032254
	[Token(Token = "0x600070A")]
	[Address(RVA = "0x901EA0", Offset = "0x9012A0", VA = "0x10901EA0")]
	public void NGLNOIDJFIO()
	{
		this.pauseMenuMain.gameObject.SetActive(false);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0003408C File Offset: 0x0003228C
	[Token(Token = "0x600070B")]
	[Address(RVA = "0x905A80", Offset = "0x904E80", VA = "0x10905A80")]
	private void Update()
	{
		if (Input.GetButtonDown("Pause"))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = !this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(false);
			}
			this.playerListNameTemplate.gameObject.SetActive(false);
			this.OIIOAMMKADO();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.COLLECT || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.VERSUS)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float bkghckepmoo = this.BKGHCKEPMOO;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("Custard");
				if (0 < array.Length)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 0f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee = parent;
				this.BFKOPGAMJEE = bfkopgamjee;
				this.OIIOAMMKADO();
				this.BFKOPGAMJEE = 0f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource audioSource;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				audioSource = array2[0];
				float volume = audioSource.volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[0].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource2 = array4[0];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[1].volume;
				float deltaTime4 = Time.deltaTime;
				AudioSource[] array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource3 = array6[1];
			}
			float volume4 = audioSource.volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource4 = array8[1];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			AudioSource[] array10 = this.musicSources;
			if (array10.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource5 = array10[0];
			bool flag = GameObject.FindWithTag("Menu");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(true);
				GameObject gameObject2 = GameObject.FindWithTag("Player");
				bool flag2;
				if (flag2 && Input.GetButtonDown("Customize"))
				{
					this.characterCustomization.gameObject.SetActive(true);
				}
				if (this.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX && Input.GetButtonDown("Sandbox"))
				{
					this.RefreshAICount();
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = !this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (!flag3)
				{
				}
				Collider collider;
				Actor component2 = collider.GetComponent<Actor>();
				bool flag4;
				if (flag4)
				{
					Text text2 = this.charNameText;
					Collider collider2;
					Actor component3 = collider2.GetComponent<Actor>();
					bool flag5;
					if (flag5)
					{
						CharacterModelData characterModelData = component3.characterModelData;
						Text text3 = this.charNameText;
						if (component3.usePlayerName > -1)
						{
							string str;
							string playerName = GameObject.Find("[PLAYER]" + str).GetComponent<PlayerAccountInfo>().playerName;
						}
					}
					if (component3.teamID != 1)
					{
						return;
					}
					float deltaTime7 = Time.deltaTime;
					Color color;
					uint num;
					color.r = (float)num;
					color.a = (float)num;
				}
				float deltaTime8 = Time.deltaTime;
			}
			CharacterModelData characterModelData2;
			characterModelData2.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x0003454C File Offset: 0x0003274C
	[Token(Token = "0x600070C")]
	[Address(RVA = "0x9018E0", Offset = "0x900CE0", VA = "0x109018E0")]
	public void MIGJMGEDLNL(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(0);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "_Sharpen";
		transform.gameObject.SetActive(false);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x000345B0 File Offset: 0x000327B0
	[Token(Token = "0x600070D")]
	[Address(RVA = "0x8FF710", Offset = "0x8FEB10", VA = "0x108FF710")]
	public void LJGDBHHEELH(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		if (HNKNJLJEMBJ)
		{
			Text component = transform.GetChild(0).GetComponent<Text>();
		}
		Text component2 = transform.GetChild(1).GetComponent<Text>();
		string text = GKKLKEJEFCH + "Image";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00034618 File Offset: 0x00032818
	[Token(Token = "0x600070E")]
	[Address(RVA = "0x901C40", Offset = "0x901040", VA = "0x10901C40")]
	public void NDCMHMPJLOB()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 2)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = false;
		if (GameObject.Find("CameraFilterPack/Drawing_Manga_Color"))
		{
			float detailObjectDensity = GameObject.Find("").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 0)
		{
			GameObject gameObject = array[0].blobShadow.gameObject;
		}
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x0003469C File Offset: 0x0003289C
	[Token(Token = "0x600070F")]
	[Address(RVA = "0x8FBF10", Offset = "0x8FB310", VA = "0x108FBF10")]
	public void HMPMDFMMMHL(AudioClip LJEFEDKPPIM)
	{
		int num = this.GAEOMLOCNJC;
		AudioSource[] array = this.musicSources;
		num++;
		this.GAEOMLOCNJC = num;
		this.GAEOMLOCNJC = (int)((ulong)0L);
		int num2 = 0;
		if (num2 < array.Length)
		{
			if (!(array[num2].clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc = this.GAEOMLOCNJC;
			if (gaeomlocnjc >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc2].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x0003476C File Offset: 0x0003296C
	[Token(Token = "0x6000710")]
	[Address(RVA = "0x8FC060", Offset = "0x8FB460", VA = "0x108FC060")]
	private void HOJEFCALPAC()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("TargetRPC SendActor called on server.", 0f);
			this.globalShaderStrength = 1845f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			int num = 0;
			int num2 = 0;
			array -= array2;
			LightmapData[] array4;
			if (num2 < array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local7->}")
				{
					goto IL_197;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= array4.Length)
				{
					goto IL_197;
				}
				num++;
				array2[0] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find(""))
			{
				GameObject.Find("Password").SetActive(true);
			}
			Light[] array5 = UnityEngine.Object.FindObjectsOfType<Light>();
			int num3 = 0;
			int num4 = 0;
			int length = array5.Length;
			if (num4 < length)
			{
				if (num3 >= length)
				{
					goto IL_197;
				}
				string a;
				if (a != "|")
				{
				}
				num3++;
			}
			GameObject[] array6 = GameObject.FindGameObjectsWithTag("Gender");
			if (array6.Length > 1)
			{
				if (array6.Length <= 1)
				{
					goto IL_197;
				}
				array6[1].SetActive(true);
			}
			if (GameObject.Find("_ScreenResolution"))
			{
				Light component = GameObject.Find("Hidden/Post FX/Builtin Debug Views").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 1954f;
			return;
			IL_197:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0003491C File Offset: 0x00032B1C
	[Token(Token = "0x6000711")]
	[Address(RVA = "0x8FE330", Offset = "0x8FD730", VA = "0x108FE330")]
	public void KFEHCKHEKBE(AudioClip LJEFEDKPPIM)
	{
		int num = this.GAEOMLOCNJC;
		AudioSource[] array = this.musicSources;
		num++;
		this.GAEOMLOCNJC = num;
		this.GAEOMLOCNJC = (int)((ulong)0L);
		int num2 = 0;
		if (num2 < array.Length)
		{
			if (!(array[num2].clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc = this.GAEOMLOCNJC;
			if (gaeomlocnjc >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc2].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x000349EC File Offset: 0x00032BEC
	[Token(Token = "0x6000712")]
	[Address(RVA = "0x9012D0", Offset = "0x9006D0", VA = "0x109012D0")]
	public void MHDMFIKLJLH()
	{
		int @int = ObscuredPrefs.GetInt("(Clone)", 0);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("Stopped client!");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				Transform transform = GameObject.Find("_ScreenResolution").transform;
				GameObject[] array3 = this.startLocations;
				if ((uint)1 >= (uint)array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject2;
				float z = gameObject2.transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("/").transform;
				GameObject[] array4 = this.startLocations;
				if ((uint)1 >= (uint)array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject3;
				Quaternion rotation = gameObject3.transform.rotation;
			}
		}
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x00034AC0 File Offset: 0x00032CC0
	[Token(Token = "0x6000713")]
	[Address(RVA = "0x8FC7B0", Offset = "0x8FBBB0", VA = "0x108FC7B0")]
	private IEnumerator IGLCIIBOEKA(AudioClip LJEFEDKPPIM)
	{
		/*
An exception occurred when decompiling this method (06000713)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::IGLCIIBOEKA(UnityEngine.AudioClip)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(IFAGGCINAGH::System.IDisposable.Dispose, ldloc:IFAGGCINAGH(var_0)); 	stfld:MainMechanics(IFAGGCINAGH::<>4__this, ldloc:IFAGGCINAGH(var_0), ldloc:MainMechanics(this)); 	stfld:int32(IFAGGCINAGH::<>1__state, ldloc:IFAGGCINAGH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:AudioClip(IFAGGCINAGH::soundtrack, ldloc:IFAGGCINAGH(var_0), ldloc:AudioClip(LJEFEDKPPIM)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x00034AEC File Offset: 0x00032CEC
	[Token(Token = "0x6000714")]
	[Address(RVA = "0x902EE0", Offset = "0x9022E0", VA = "0x10902EE0")]
	public void OGMDOLLCJHK()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("System.Void Actor::RequestFurColor(UnityEngine.Vector3)");
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num < (uint)length)
			{
				Transform transform;
				GameObject gameObject = transform.GetChild(0).gameObject;
				gameObject.SetActive(true);
				if (num < (uint)array.Length)
				{
					string name = gameObject.name;
					Transform transform2 = this.SelectHatTransformByName(name);
					if (num < (uint)array.Length)
					{
						Transform transform3;
						transform3.gameObject.SetActive(false);
						throw new IndexOutOfRangeException();
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00034BB4 File Offset: 0x00032DB4
	[Token(Token = "0x6000715")]
	[Address(RVA = "0x901F00", Offset = "0x901300", VA = "0x10901F00")]
	private void NIDAMJCDNAE()
	{
		if (Input.GetButtonDown("Hidden/Post FX/Screen Space Reflection"))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(true);
			}
			this.playerListNameTemplate.gameObject.SetActive(false);
			this.MHJFNJGHHDA();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)6 || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.VERSUS)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("HAT");
				if (array.Length > 0)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 1001f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.MHJFNJGHHDA();
				this.BFKOPGAMJEE = 267f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 0)
				{
					goto IL_42F;
				}
				float volume = array2[0].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[1].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[1].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
			}
			if (array6.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume4 = array6[1].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[0].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource2 = array8[0];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[1].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("DEPTH_OF_FIELD_COC_VIEW");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(false);
				GameObject gameObject2 = GameObject.FindWithTag("_TimeX");
				bool flag2;
				if (flag2 && Input.GetButtonDown("_Purkinje"))
				{
					this.characterCustomization.gameObject.SetActive(false);
				}
				if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT && Input.GetButtonDown("Player"))
				{
					this.RefreshAICount();
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = !this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (flag3)
				{
					Collider collider;
					Actor component2 = collider.GetComponent<Actor>();
					bool flag4;
					if (flag4)
					{
						Text text2 = this.charNameText;
						Collider collider2;
						Actor component3 = collider2.GetComponent<Actor>();
						bool flag5;
						if (flag5)
						{
							CharacterModelData characterModelData = component3.characterModelData;
							Text text3 = this.charNameText;
							string str;
							string playerName = GameObject.Find("UNITY_COLORSPACE_GAMMA" + str).GetComponent<PlayerAccountInfo>().playerName;
						}
						Color pcieionboaf = this.PCIEIONBOAF;
						float deltaTime7 = Time.deltaTime;
						return;
					}
				}
				float deltaTime8 = Time.deltaTime;
			}
			GameObject gameObject4;
			gameObject4.SetActive(true);
			IL_42F:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0003502C File Offset: 0x0003322C
	[Token(Token = "0x6000716")]
	[Address(RVA = "0x8FE110", Offset = "0x8FD510", VA = "0x108FE110")]
	public void KEGENGFOAKB()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 1)
		{
		}
		if (QualitySettings.GetQualityLevel() == 4)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = (qualityLevel != 0);
		if (GameObject.Find("_WaveHeight"))
		{
			float detailObjectDensity = GameObject.Find("Internal Curves Texture").GetComponent<Terrain>().detailObjectDensity;
		}
		int length = UnityEngine.Object.FindObjectsOfType<Actor>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num += (uint)1;
		}
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x000350B8 File Offset: 0x000332B8
	[Token(Token = "0x6000717")]
	[Address(RVA = "0x8F6C50", Offset = "0x8F6050", VA = "0x108F6C50")]
	public void ENFFFCMFAEA()
	{
		SWNetworkManager component = GameObject.FindWithTag("_LIGHTING_ON").GetComponent<SWNetworkManager>();
		component.preventOnDisconnect = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Mechanics");
		NetworkServer.Shutdown();
		Thread.Sleep(-125);
		NetworkClient.Disconnect();
		if (GameObject.FindWithTag("_CompareTex"))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Location"));
		}
		UnityEngine.Object.Destroy(component.gameObject);
		Application.LoadLevel(1);
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00035134 File Offset: 0x00033334
	[Token(Token = "0x6000718")]
	[Address(RVA = "0x8F54D0", Offset = "0x8F48D0", VA = "0x108F54D0")]
	private void DLOLFPJNKCE()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("Player", 0f);
			this.globalShaderStrength = 1437f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			array -= array2;
			uint num;
			LightmapData[] array4;
			if (num < (uint)array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local6->}")
				{
					goto IL_186;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= (uint)array4.Length)
				{
					goto IL_186;
				}
				num += (uint)1;
				array2[1] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find("_BlendSrc"))
			{
				GameObject.Find("Open World").SetActive(true);
			}
			int length = UnityEngine.Object.FindObjectsOfType<Light>().Length;
			uint num2;
			if (num2 < (uint)length)
			{
				if (num2 >= (uint)length)
				{
					goto IL_186;
				}
				string a;
				if (a != "_ScreenResolution")
				{
				}
				num2 += (uint)1;
			}
			GameObject[] array5 = GameObject.FindGameObjectsWithTag("System.Void ChatSystem::SendMessage(System.Int32,System.String,System.Int32,System.Boolean)");
			if (array5.Length > 1)
			{
				if (array5.Length <= 1)
				{
					goto IL_186;
				}
				array5[1].SetActive(true);
			}
			if (GameObject.Find("_TimeX"))
			{
				Light component = GameObject.Find("_FoamTiling").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 1172f;
			return;
			IL_186:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x000352D4 File Offset: 0x000334D4
	[Token(Token = "0x6000719")]
	[Address(RVA = "0x8F3220", Offset = "0x8F2620", VA = "0x108F3220")]
	public void SwitchToPauseMenuMain()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0003530C File Offset: 0x0003350C
	[Token(Token = "0x600071A")]
	[Address(RVA = "0x8FE7A0", Offset = "0x8FDBA0", VA = "0x108FE7A0")]
	private IEnumerator LBLHJLNNLAB()
	{
		/*
An exception occurred when decompiling this method (0600071A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::LBLHJLNNLAB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00035330 File Offset: 0x00033530
	[Token(Token = "0x600071B")]
	[Address(RVA = "0x8F3220", Offset = "0x8F2620", VA = "0x108F3220")]
	public void KPEBCNPAKCH()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00035368 File Offset: 0x00033568
	[Token(Token = "0x600071C")]
	[Address(RVA = "0x8FB2B0", Offset = "0x8FA6B0", VA = "0x108FB2B0")]
	public int GetHatIDByName(string GKKLKEJEFCH)
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.hatDatabase.childCount;
		if (num2 < childCount)
		{
			string name = this.hatDatabase.GetChild(num).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		return childCount;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x000353C8 File Offset: 0x000335C8
	[Token(Token = "0x600071D")]
	[Address(RVA = "0x8F1EC0", Offset = "0x8F12C0", VA = "0x108F1EC0")]
	private void ANLPCILFGDO()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("_Normals", 0f);
			this.globalShaderStrength = 330f;
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapData[] array = new LightmapData[0];
			int length;
			if (array.Length > 1)
			{
				if (lightmaps.Length <= 1)
				{
					goto IL_17F;
				}
				LightmapData lightmapData = lightmaps[1];
				LightmapData lightmapData2 = new LightmapData();
				Texture2D lightmapDir = lightmapData.lightmapDir;
				lightmapData2.lightmapDir = lightmapDir;
				Texture2D shadowMask = lightmapData.shadowMask;
				lightmapData2.shadowMask = shadowMask;
				length = array.Length;
				if (length <= 1)
				{
					goto IL_17F;
				}
				array[1] = lightmapData2;
			}
			LightmapSettings.lightmaps = array;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)length;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)length;
			RenderSettings.reflectionIntensity = (float)length;
			if (GameObject.Find("FurColorB"))
			{
				GameObject.Find("_FresnelColor").SetActive(true);
			}
			int length2 = UnityEngine.Object.FindObjectsOfType<Light>().Length;
			uint num;
			if (num < (uint)length2)
			{
				if (num >= (uint)length2)
				{
					goto IL_17F;
				}
				string a;
				if (a != "_TimeX")
				{
				}
				num += (uint)1;
			}
			GameObject[] array2 = GameObject.FindGameObjectsWithTag("_FlareTex");
			int num2 = 0;
			int num3 = 0;
			int length3 = array2.Length;
			if (num3 < length3)
			{
				if (num2 >= length3)
				{
					goto IL_17F;
				}
				num2++;
			}
			if (GameObject.Find("_Source"))
			{
				Light component = GameObject.Find("_CenterY").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 1497f;
			return;
			IL_17F:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00035560 File Offset: 0x00033760
	[Token(Token = "0x600071E")]
	[Address(RVA = "0x900570", Offset = "0x8FF970", VA = "0x10900570")]
	public void MEODLHKCBOI()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			int length = GameObject.FindGameObjectsWithTag("{0}.{1}.{2}").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00035594 File Offset: 0x00033794
	[Token(Token = "0x600071F")]
	[Address(RVA = "0x8FAF30", Offset = "0x8FA330", VA = "0x108FAF30")]
	private void GMGIPHBICLK()
	{
		int length = UnityEngine.Object.FindObjectsOfType<TeleportZone>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_6F;
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num += (uint)1;
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("Custard");
		int num2 = 0;
		int num3 = 0;
		int length2 = array.Length;
		if (num3 < length2)
		{
			if (num2 >= length2)
			{
				goto IL_6F;
			}
			num2++;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Command RequestAttack called on client.");
		if (array2.Length > 0)
		{
			array2[0].SetActive(true);
		}
		return;
		IL_6F:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x0003561C File Offset: 0x0003381C
	[Token(Token = "0x6000720")]
	[Address(RVA = "0x8FB2B0", Offset = "0x8FA6B0", VA = "0x108FB2B0")]
	public int KDCPNKGIGPL(string GKKLKEJEFCH)
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.hatDatabase.childCount;
		if (num2 < childCount)
		{
			string name = this.hatDatabase.GetChild(num).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		return childCount;
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0003567C File Offset: 0x0003387C
	[Token(Token = "0x6000721")]
	[Address(RVA = "0x8F5DA0", Offset = "0x8F51A0", VA = "0x108F5DA0")]
	private IEnumerator EJKOPBAJBFJ(AudioClip LJEFEDKPPIM)
	{
		/*
An exception occurred when decompiling this method (06000721)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::EJKOPBAJBFJ(UnityEngine.AudioClip)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(IFAGGCINAGH::System.IDisposable.Dispose, ldloc:IFAGGCINAGH(var_0)); 	stfld:MainMechanics(IFAGGCINAGH::<>4__this, ldloc:IFAGGCINAGH(var_0), ldloc:MainMechanics(this)); 	stfld:int32(IFAGGCINAGH::<>1__state, ldloc:IFAGGCINAGH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:AudioClip(IFAGGCINAGH::soundtrack, ldloc:IFAGGCINAGH(var_0), ldloc:AudioClip(LJEFEDKPPIM)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x000356A8 File Offset: 0x000338A8
	[Token(Token = "0x6000722")]
	[Address(RVA = "0x903590", Offset = "0x902990", VA = "0x10903590")]
	private void OJMAKEAFBNO()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_78;
			}
			GameObject gameObject;
			gameObject.SetActive(true);
			num++;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_AO_DepthMipmap");
		if (array2.Length > 1)
		{
			if (array2.Length <= 1)
			{
				goto IL_78;
			}
			array2[1].SetActive(true);
		}
		int length2 = GameObject.FindGameObjectsWithTag("SWS_OpacityMask").Length;
		uint num3;
		if (num3 < (uint)length2)
		{
			if (num3 >= (uint)length2)
			{
				goto IL_78;
			}
			num3 += (uint)1;
		}
		return;
		IL_78:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00035738 File Offset: 0x00033938
	[Token(Token = "0x6000723")]
	[Address(RVA = "0x8F2270", Offset = "0x8F1670", VA = "0x108F2270")]
	public void AOMHEDNBONE()
	{
		this.pauseMenuMain.gameObject.SetActive(false);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x00035770 File Offset: 0x00033970
	[Token(Token = "0x6000724")]
	[Address(RVA = "0x903160", Offset = "0x902560", VA = "0x10903160")]
	private void OIIOAMMKADO()
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		Text text = this.totalPlayersText;
		string str;
		string text2 = str + " Players in area";
		GameObject gameObject = GameObject.FindWithTag("PlayerData");
		bool flag;
		if (!flag)
		{
		}
		Transform transform = GameObject.FindWithTag("PlayerData").transform.Find("IsModerator");
		bool flag2;
		this.isModerator = flag2;
		int childCount = this.playerListNameTemplate.parent.childCount;
		uint num;
		if (num < (uint)childCount)
		{
			UnityEngine.Object.Destroy(this.playerListNameTemplate.parent.GetChild((int)num).gameObject);
			Transform transform2 = this.playerListNameTemplate;
			num += (uint)1;
		}
		int num2 = 0;
		PlayerAccountInfo[] array2 = array;
		if (num2 < array2.Length)
		{
			Transform transform3;
			Transform newPlayerText = transform3;
			Text component = transform3.GetComponent<Text>();
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x000358E0 File Offset: 0x00033AE0
	[Token(Token = "0x6000725")]
	[Address(RVA = "0x905400", Offset = "0x904800", VA = "0x10905400")]
	public void ResetStartLocation()
	{
		int @int = ObscuredPrefs.GetInt("Location", 0);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("STARTLOCATION");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				int num = 0;
				Transform transform = GameObject.Find("STARTLOCATION").transform;
				GameObject[] array3 = this.startLocations;
				if (num >= array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float z = array3[num].transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("STARTLOCATION").transform;
				GameObject[] array4 = this.startLocations;
				if (num >= array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Quaternion rotation = array4[num].transform.rotation;
			}
		}
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x000359C4 File Offset: 0x00033BC4
	[Token(Token = "0x6000726")]
	[Address(RVA = "0x8F38D0", Offset = "0x8F2CD0", VA = "0x108F38D0")]
	public void CHNKGNDHGLB()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo;
		do
		{
			hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Transform transform = GameObject.Find("Result").transform;
				this.custardPosParent = transform;
				MonoBehaviour.print("Mechanics");
				int num = 0;
				if (this.newbornSpawnCount > num)
				{
					Transform transform2 = this.custardPosParent;
					int childCount = transform2.childCount;
					int index = UnityEngine.Random.Range(0, childCount);
					Vector3 position = transform2.GetChild(index).position;
					Transform transform3 = this.aiPrefab;
					float z = position.z;
					Quaternion rotation = base.transform.rotation;
					int num2 = this.overrideCharacterID;
					AI ai;
					ai.characterID = (int)((uint)1);
					num++;
					ai.canRespawn = ((uint)1 != 0U);
				}
			}
		}
		while (hbgpfejhclo != MainMechanics.HBGPFEJHCLO.SANDBOX);
		this.CBEHCDKDJMH();
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)5)
		{
			Transform transform4 = this.versusStartLocation;
			Transform transform5 = this.aiPrefab;
			Vector3 position2 = transform4.position;
			Quaternion identity = Quaternion.identity;
			Transform transform6;
			AI component = transform6.GetComponent<AI>();
			this.collectAI = component;
			component.aiType = (AI.IPOIOIDKMMC)((ulong)0L);
			AI ai2 = this.collectAI;
			int characterID = this.slendytubbyID;
			ai2.characterID = characterID;
			this.collectAI.canRespawn = false;
			MainMechanics.JKEPBEHOFEI jkepbehofei;
			jkepbehofei.System.IDisposable.Dispose();
			jkepbehofei.<>1__state = (int)((ulong)1L);
			jkepbehofei.<>4__this = this;
			Coroutine coroutine = base.StartCoroutine(jkepbehofei);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
		{
			MainMechanics.JKEPBEHOFEI jkepbehofei2;
			jkepbehofei2.System.IDisposable.Dispose();
			jkepbehofei2.<>1__state = (int)((ulong)0L);
			jkepbehofei2.<>4__this = this;
			Coroutine coroutine2 = base.StartCoroutine(jkepbehofei2);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			Color pcieionboaf = this.PCIEIONBOAF;
			this.AJKPONJIMJK = pcieionboaf;
		}
		this.PIAMGOMBFOB();
		this.timerText.transform.parent.gameObject.SetActive(false);
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			this.mobileSandboxButton.gameObject.SetActive(false);
			Toggle disableAIToggle = this.sandboxUI.disableAIToggle;
			bool <active>k__BackingField = NetworkServer.<active>k__BackingField;
			disableAIToggle.interactable = <active>k__BackingField;
			this.COGKOBLPLGE();
		}
		this.isReady = false;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x00035BBC File Offset: 0x00033DBC
	[Token(Token = "0x6000727")]
	[Address(RVA = "0x8F4250", Offset = "0x8F3650", VA = "0x108F4250")]
	private void COGKOBLPLGE()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 0)
		{
			array[0].gameObject.SetActive(false);
		}
		int length = GameObject.FindGameObjectsWithTag("Command RequestCollect called on client.").Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_69;
			}
			num += (uint)1;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Mechanics");
		if (array2.Length > 1)
		{
			if (array2.Length <= 1)
			{
				goto IL_69;
			}
			array2[1].SetActive(true);
		}
		return;
		IL_69:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00035C40 File Offset: 0x00033E40
	[Token(Token = "0x6000728")]
	[Address(RVA = "0x8FDCE0", Offset = "0x8FD0E0", VA = "0x108FDCE0")]
	private void KBIADJJPFKK()
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		Text text = this.totalPlayersText;
		string str;
		string text2 = str + "HideChat";
		GameObject gameObject = GameObject.FindWithTag("_WaterColor");
		bool flag;
		if (!flag)
		{
		}
		Transform transform = GameObject.FindWithTag("FurColorB").transform.Find("");
		bool flag2;
		this.isModerator = flag2;
		int num = 0;
		Transform transform2 = this.playerListNameTemplate;
		int num2 = 0;
		int childCount = transform2.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.playerListNameTemplate.parent.GetChild(num).gameObject);
			Transform transform3 = this.playerListNameTemplate;
			num++;
		}
		int num3 = 0;
		PlayerAccountInfo[] array2 = array;
		if (num3 < array2.Length)
		{
			Transform transform4;
			Transform newPlayerText = transform4;
			Text component = transform4.GetComponent<Text>();
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x00035DB8 File Offset: 0x00033FB8
	[Token(Token = "0x6000729")]
	[Address(RVA = "0x8FB0C0", Offset = "0x8FA4C0", VA = "0x108FB0C0")]
	public void GOJPHAAMPFD()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 7)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = false;
		if (GameObject.Find("_AO_SmallOcclusionTexture"))
		{
			float detailObjectDensity = GameObject.Find("NetworkManager").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1].blobShadow.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x00035E50 File Offset: 0x00034050
	[Token(Token = "0x600072A")]
	[Address(RVA = "0x8F3220", Offset = "0x8F2620", VA = "0x108F3220")]
	public void JOHNPEGOBIL()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00035E88 File Offset: 0x00034088
	[Token(Token = "0x600072B")]
	[Address(RVA = "0x8F8D20", Offset = "0x8F8120", VA = "0x108F8D20")]
	public void FGKKAJAKDIK()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("|");
		if (array.Length > 0)
		{
			array[0].transform.GetChild(1).gameObject.SetActive(true);
			if (array.Length > 0)
			{
				string name = array[0].name;
				Transform transform = this.SelectHatTransformByName(name);
				if (array.Length > 0)
				{
					Transform transform2 = array[0].transform;
					Transform transform3;
					transform3.gameObject.SetActive(false);
					throw new IndexOutOfRangeException();
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00035F48 File Offset: 0x00034148
	[Token(Token = "0x600072C")]
	[Address(RVA = "0x8F6A60", Offset = "0x8F5E60", VA = "0x108F6A60")]
	public void EMINLHFHCJK()
	{
		int @int = ObscuredPrefs.GetInt("FOG_OFF", 1);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("Custard");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				Transform transform = GameObject.Find("XFrame/XFrame Sharp").transform;
				GameObject[] array3 = this.startLocations;
				if ((uint)1 >= (uint)array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject2;
				float z = gameObject2.transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("server stopped").transform;
				GameObject[] array4 = this.startLocations;
				if ((uint)1 >= (uint)array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject3;
				Quaternion rotation = gameObject3.transform.rotation;
			}
		}
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x0003601C File Offset: 0x0003421C
	[Token(Token = "0x600072D")]
	[Address(RVA = "0x8FB950", Offset = "0x8FAD50", VA = "0x108FB950")]
	public void HLDANOJMPHH()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 1)
		{
		}
		if (QualitySettings.GetQualityLevel() == 1)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = false;
		if (GameObject.Find("PlayerName"))
		{
			float detailObjectDensity = GameObject.Find("").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 0)
		{
			GameObject gameObject = array[0].blobShadow.gameObject;
		}
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x000360A0 File Offset: 0x000342A0
	[Token(Token = "0x600072E")]
	[Address(RVA = "0x8F1B80", Offset = "0x8F0F80", VA = "0x108F1B80")]
	public void AHPMIALBILJ()
	{
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)6)
		{
			int length = GameObject.FindGameObjectsWithTag("_TimeX").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x000360D4 File Offset: 0x000342D4
	[Token(Token = "0x600072F")]
	[Address(RVA = "0x8F4980", Offset = "0x8F3D80", VA = "0x108F4980")]
	public void ChangeQualitySettings()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 1)
		{
		}
		if (QualitySettings.GetQualityLevel() == 2)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = false;
		if (GameObject.Find("Terrain"))
		{
			float detailObjectDensity = GameObject.Find("Terrain").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(qualityLevel != 0);
			num++;
		}
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x00036168 File Offset: 0x00034368
	[Token(Token = "0x6000730")]
	[Address(RVA = "0x8F5300", Offset = "0x8F4700", VA = "0x108F5300")]
	private void DLNGHEHMCHN()
	{
		this.EPABKAKICDE();
		Transform transform = GameObject.Find("Command RequestActorObject called on client.").transform;
		this.custardPosParent = transform;
		this.GHFPPKOFBCA();
		Application.targetFrameRate = 41;
		if (!GameObject.FindWithTag("Prefab Name: "))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.FGKKAJAKDIK();
		Transform transform2 = this.custardPosParent;
		int num2 = 0;
		int num3 = 0;
		int childCount = transform2.childCount;
		if (num3 < childCount)
		{
			this.custardPosParent.GetChild(num2).GetChild(1).gameObject.SetActive(true);
			Transform transform3 = this.custardPosParent;
			num2++;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[1];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 0)
		{
			AudioSource audioSource2 = array2[0];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x00036254 File Offset: 0x00034454
	[Token(Token = "0x6000731")]
	[Address(RVA = "0x8F58F0", Offset = "0x8F4CF0", VA = "0x108F58F0")]
	private IEnumerator DODAGNENAPH()
	{
		/*
An exception occurred when decompiling this method (06000731)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::DODAGNENAPH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x00036278 File Offset: 0x00034478
	[Token(Token = "0x6000732")]
	[Address(RVA = "0x8FE4E0", Offset = "0x8FD8E0", VA = "0x108FE4E0")]
	public void KGGIEMFGJPN()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.NONE)
		{
			int length = GameObject.FindGameObjectsWithTag("").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x000362AC File Offset: 0x000344AC
	[Token(Token = "0x6000733")]
	[Address(RVA = "0x8F24A0", Offset = "0x8F18A0", VA = "0x108F24A0")]
	public void BBDMBGCOHHJ()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo;
		do
		{
			hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Transform transform = GameObject.Find(" UNLOCKED").transform;
				this.custardPosParent = transform;
				MonoBehaviour.print("");
				if (this.newbornSpawnCount > 1)
				{
					Transform transform2 = this.custardPosParent;
					int childCount = transform2.childCount;
					int index = UnityEngine.Random.Range(1, childCount);
					Vector3 position = transform2.GetChild(index).position;
					Transform transform3 = this.aiPrefab;
					float z = position.z;
					Quaternion rotation = base.transform.rotation;
					int num = this.overrideCharacterID;
					AI ai;
					ai.characterID = (int)((uint)7);
					ai.canRespawn = false;
				}
			}
		}
		while (hbgpfejhclo != (MainMechanics.HBGPFEJHCLO)5 && hbgpfejhclo != MainMechanics.HBGPFEJHCLO.COLLECT);
		this.DLOLFPJNKCE();
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			Transform transform4 = this.versusStartLocation;
			Transform transform5 = this.aiPrefab;
			Vector3 position2 = transform4.position;
			Quaternion identity = Quaternion.identity;
			Transform transform6;
			AI component = transform6.GetComponent<AI>();
			this.collectAI = component;
			component.aiType = (AI.IPOIOIDKMMC)((ulong)7L);
			AI ai2 = this.collectAI;
			int characterID = this.slendytubbyID;
			ai2.characterID = characterID;
			this.collectAI.canRespawn = true;
			IEnumerator routine = this.DODAGNENAPH();
			Coroutine coroutine = base.StartCoroutine(routine);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			IEnumerator routine2 = this.DODAGNENAPH();
			Coroutine coroutine2 = base.StartCoroutine(routine2);
		}
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)6)
		{
			Color pcieionboaf = this.PCIEIONBOAF;
			this.AJKPONJIMJK = pcieionboaf;
		}
		this.GMGIPHBICLK();
		this.timerText.transform.parent.gameObject.SetActive(true);
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)7)
		{
			this.mobileSandboxButton.gameObject.SetActive(false);
			Toggle disableAIToggle = this.sandboxUI.disableAIToggle;
			bool <active>k__BackingField = NetworkServer.<active>k__BackingField;
			disableAIToggle.interactable = <active>k__BackingField;
			this.MIHPBMPADHM();
		}
		this.isReady = true;
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x0003647C File Offset: 0x0003467C
	[Token(Token = "0x6000734")]
	[Address(RVA = "0x8FB610", Offset = "0x8FAA10", VA = "0x108FB610")]
	private IEnumerator HGALLLMEOPC(AudioClip LJEFEDKPPIM)
	{
		/*
An exception occurred when decompiling this method (06000734)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::HGALLLMEOPC(UnityEngine.AudioClip)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(IFAGGCINAGH::System.IDisposable.Dispose, ldloc:IFAGGCINAGH(var_0)); 	stfld:MainMechanics(IFAGGCINAGH::<>4__this, ldloc:IFAGGCINAGH(var_0), ldloc:MainMechanics(this)); 	stfld:int32(IFAGGCINAGH::<>1__state, ldloc:IFAGGCINAGH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:AudioClip(IFAGGCINAGH::soundtrack, ldloc:IFAGGCINAGH(var_0), ldloc:AudioClip(LJEFEDKPPIM)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x000364A8 File Offset: 0x000346A8
	[Token(Token = "0x6000735")]
	[Address(RVA = "0x8F1A00", Offset = "0x8F0E00", VA = "0x108F1A00")]
	public void AHENFLMDFHJ(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(1);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "Prefab Name: ";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0003650C File Offset: 0x0003470C
	[Token(Token = "0x6000736")]
	[Address(RVA = "0x903830", Offset = "0x902C30", VA = "0x10903830")]
	private void PBLMFHGCHKE()
	{
		if (Input.GetButtonDown("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode."))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(false);
			}
			this.playerListNameTemplate.gameObject.SetActive(false);
			this.KBIADJJPFKK();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)7 || hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)8)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("_ColorBoost");
				if (array.Length > 1)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 1987f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.OIIOAMMKADO();
				this.BFKOPGAMJEE = 471f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume = array2[0].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[1].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[1].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
			}
			if (array6.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume4 = array6[0].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource2 = array8[1];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[1].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("_BloomTex");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(true);
				GameObject gameObject2 = GameObject.FindWithTag("System.Void Actor::RequestActorState(System.Int32)");
				bool flag2;
				if (flag2 && Input.GetButtonDown("PlayerName"))
				{
					this.characterCustomization.gameObject.SetActive(false);
				}
				if (this.gameMode == (MainMechanics.HBGPFEJHCLO)6 && Input.GetButtonDown("UsernameField"))
				{
					this.AHPMIALBILJ();
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (!flag3)
				{
					Text text2 = this.charNameText;
					Color ihjoomponmh = this.IHJOOMPONMH;
					float deltaTime7 = Time.deltaTime;
					Color value = ihjoomponmh;
					flag3.m_value = (value != null);
					flag3.m_value = (value != null);
					Color color;
					color.r = flag3;
					color.a = flag3;
				}
				Collider collider;
				Actor component2 = collider.GetComponent<Actor>();
				bool flag4;
				if (flag4)
				{
					Text text3 = this.charNameText;
					Collider collider2;
					Actor component3 = collider2.GetComponent<Actor>();
					CharacterModelData characterModelData = component3.characterModelData;
					bool flag5;
					if (flag5)
					{
						CharacterModelData characterModelData2 = component3.characterModelData;
						Text text4 = this.charNameText;
						if (component3.usePlayerName > -1)
						{
							string str;
							string playerName = GameObject.Find("[ACTORS]" + str).GetComponent<PlayerAccountInfo>().playerName;
						}
					}
					bool flag6 = component3.teamID != 0;
					Text text5 = this.charNameText;
					while (flag6)
					{
					}
					float deltaTime8 = Time.deltaTime;
					return;
				}
				Color pcieionboaf = this.PCIEIONBOAF;
				float deltaTime9 = Time.deltaTime;
			}
			CharacterModelData characterModelData3;
			characterModelData3.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00036A00 File Offset: 0x00034C00
	[Token(Token = "0x6000737")]
	[Address(RVA = "0x8FF8A0", Offset = "0x8FECA0", VA = "0x108FF8A0")]
	public void LKIDFAKGLLO()
	{
		int @int = ObscuredPrefs.GetInt("Shaders/EyeHistogram", 0);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("CameraRoot/CameraControls");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				Transform transform = GameObject.Find("5").transform;
				GameObject[] array3 = this.startLocations;
				if ((uint)1 >= (uint)array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject2;
				float z = gameObject2.transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("Large").transform;
				GameObject[] array4 = this.startLocations;
				if ((uint)1 >= (uint)array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject3;
				Quaternion rotation = gameObject3.transform.rotation;
			}
		}
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x00036AD4 File Offset: 0x00034CD4
	[Token(Token = "0x6000738")]
	[Address(RVA = "0x8F2A40", Offset = "0x8F1E40", VA = "0x108F2A40")]
	private void BDAFNFJMOIL()
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		Text text = this.totalPlayersText;
		string str;
		string text2 = str + "_ReflectionTex";
		GameObject gameObject = GameObject.FindWithTag("renderScale");
		bool flag;
		if (!flag)
		{
		}
		Transform transform = GameObject.FindWithTag("FurColorR").transform.Find("Player");
		bool flag2;
		this.isModerator = flag2;
		if (this.playerListNameTemplate.parent.childCount > 1)
		{
			UnityEngine.Object.Destroy(this.playerListNameTemplate.parent.GetChild(1).gameObject);
			Transform transform2 = this.playerListNameTemplate;
		}
		if (array.Length > 1)
		{
			Transform parent = this.playerListNameTemplate.parent;
			Transform transform3;
			Transform newPlayerText = transform3;
			Text component = transform3.GetComponent<Text>();
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x00036C2C File Offset: 0x00034E2C
	[Token(Token = "0x6000739")]
	[Address(RVA = "0x8FF520", Offset = "0x8FE920", VA = "0x108FF520")]
	public void LCCBGACHBDI()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			int length = GameObject.FindGameObjectsWithTag("FOG_EXP").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x00036C60 File Offset: 0x00034E60
	[Token(Token = "0x600073A")]
	[Address(RVA = "0x8F4380", Offset = "0x8F3780", VA = "0x108F4380")]
	public void IHAHMDPGDJM()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x00036C98 File Offset: 0x00034E98
	[Token(Token = "0x600073B")]
	[Address(RVA = "0x8F4CF0", Offset = "0x8F40F0", VA = "0x108F4CF0")]
	public int PKLAMEKHMBA(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x00036CEC File Offset: 0x00034EEC
	[Token(Token = "0x600073C")]
	[Address(RVA = "0x904560", Offset = "0x903960", VA = "0x10904560")]
	public void PGNKAPCINNL()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 1)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 0)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = (qualityLevel != 0);
		if (GameObject.Find("_Green_G"))
		{
			float detailObjectDensity = GameObject.Find("_Shadermap").GetComponent<Terrain>().detailObjectDensity;
		}
		int length = UnityEngine.Object.FindObjectsOfType<Actor>().Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num += (uint)1;
		}
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x00036D78 File Offset: 0x00034F78
	[Token(Token = "0x600073D")]
	[Address(RVA = "0x8F4380", Offset = "0x8F3780", VA = "0x108F4380")]
	public void FJLFOOEKFGE()
	{
		this.pauseMenuMain.gameObject.SetActive(true);
		this.pauseMenuSettings.gameObject.SetActive(true);
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x00036DB0 File Offset: 0x00034FB0
	[Token(Token = "0x600073E")]
	[Address(RVA = "0x904C80", Offset = "0x904080", VA = "0x10904C80")]
	public void PIEACNDGOJD()
	{
		SWNetworkManager component = GameObject.FindWithTag(":").GetComponent<SWNetworkManager>();
		component.preventOnDisconnect = false;
		NetworkClient.Disconnect();
		MonoBehaviour.print("System.Void Actor::SyncScream()");
		NetworkServer.Shutdown();
		Thread.Sleep(92);
		NetworkClient.Disconnect();
		if (GameObject.FindWithTag("Player "))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_MacroBlendDistance"));
		}
		UnityEngine.Object.Destroy(component.gameObject);
		Application.LoadLevel(1);
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x00036E2C File Offset: 0x0003502C
	[Token(Token = "0x600073F")]
	[Address(RVA = "0x8F5BD0", Offset = "0x8F4FD0", VA = "0x108F5BD0")]
	private IEnumerator EFBOKCNFJIN()
	{
		/*
An exception occurred when decompiling this method (0600073F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::EFBOKCNFJIN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x00036E50 File Offset: 0x00035050
	[Token(Token = "0x6000740")]
	[Address(RVA = "0x8FB800", Offset = "0x8FAC00", VA = "0x108FB800")]
	public void HKGJKOLIGAF(AudioClip LJEFEDKPPIM)
	{
		AudioSource[] array = this.musicSources;
		int gaeomlocnjc = this.GAEOMLOCNJC;
		this.GAEOMLOCNJC = (int)((ulong)1L);
		if ((uint)1 < (uint)array.Length)
		{
			AudioSource audioSource;
			if (!(audioSource.clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc2].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc3 = this.GAEOMLOCNJC;
			if (gaeomlocnjc3 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc3].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x00036F0C File Offset: 0x0003510C
	[Token(Token = "0x6000741")]
	[Address(RVA = "0x904F30", Offset = "0x904330", VA = "0x10904F30")]
	private void PJKEOCIEIMN()
	{
		this.FBIBJIDNDBH();
		Transform transform = GameObject.Find("_DepthTexture").transform;
		this.custardPosParent = transform;
		this.NDCMHMPJLOB();
		Application.targetFrameRate = -33;
		if (!GameObject.FindWithTag("_Distortion"))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.HCMJFABIFDL();
		if (this.custardPosParent.childCount > 1)
		{
			this.custardPosParent.GetChild(1).GetChild(1).gameObject.SetActive(false);
			Transform transform2 = this.custardPosParent;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[0];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 0)
		{
			AudioSource audioSource2 = array2[0];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x00036FE4 File Offset: 0x000351E4
	[Token(Token = "0x6000742")]
	[Address(RVA = "0x8F59E0", Offset = "0x8F4DE0", VA = "0x108F59E0")]
	public void EEKLLGHKBKJ()
	{
		int @int = ObscuredPrefs.GetInt("_ScaleOffsetRes", 1);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("a");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				int num = 0;
				Transform transform = GameObject.Find("5").transform;
				GameObject[] array3 = this.startLocations;
				if (num >= array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float z = array3[num].transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find(":").transform;
				GameObject[] array4 = this.startLocations;
				if (num >= array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Quaternion rotation = array4[num].transform.rotation;
			}
		}
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x000370C8 File Offset: 0x000352C8
	[Token(Token = "0x6000743")]
	[Address(RVA = "0x8F7FF0", Offset = "0x8F73F0", VA = "0x108F7FF0")]
	private void FGIPLNDIMHA()
	{
		Transform parent;
		for (;;)
		{
			if (Input.GetButtonDown("Mechanics"))
			{
				GameObject gameObject = this.pauseMenu.gameObject;
				bool active = !this.pauseMenu.gameObject.activeSelf;
				gameObject.SetActive(active);
				if (this.pauseMenu.gameObject.activeSelf)
				{
					this.characterCustomization.gameObject.SetActive(true);
				}
				this.playerListNameTemplate.gameObject.SetActive(false);
				this.BDAFNFJMOIL();
			}
			if (!this.isReady)
			{
				return;
			}
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.COLLECT || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float bkghckepmoo = this.BKGHCKEPMOO;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("3");
				if (0 < array.Length)
				{
					break;
				}
				this.BKGHCKEPMOO = 1712f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.MHJFNJGHHDA();
				this.BFKOPGAMJEE = 1138f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 1)
				{
					goto IL_479;
				}
				float volume = array2[1].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 1)
				{
					goto IL_47F;
				}
				float volume2 = array3[1].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					goto IL_485;
				}
				AudioSource audioSource = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 1)
				{
					goto IL_48B;
				}
				float volume3 = array5[1].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					goto IL_491;
				}
			}
			if (array6.Length <= 0)
			{
				goto IL_497;
			}
			float volume4 = array6[0].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				goto IL_49D;
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 1)
			{
				goto IL_4A3;
			}
			AudioSource audioSource2 = array8[1];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				goto IL_4A9;
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("Large");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (flag)
			{
				goto IL_471;
			}
			canvasGroup.gameObject.SetActive(true);
			GameObject gameObject2 = GameObject.FindWithTag("Prefab Name: ");
			bool flag2;
			if (flag2 && Input.GetButtonDown("UNITY_COLORSPACE_GAMMA"))
			{
				this.characterCustomization.gameObject.SetActive(true);
			}
			if (this.gameMode == (MainMechanics.HBGPFEJHCLO)7 && Input.GetButtonDown("BEAUTIFY_DEPTH_OF_FIELD"))
			{
				if (this.gameMode == (MainMechanics.HBGPFEJHCLO)6)
				{
					int length = GameObject.FindGameObjectsWithTag("Collect").Length;
					this.aiCount = length;
				}
				GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
				bool active2 = this.sandboxUI.uiParent.gameObject.activeSelf;
				gameObject3.SetActive(active2);
			}
			float z = this.cameraMain.transform.position.z;
			float z2 = this.cameraMain.transform.forward.z;
			IntPtr intPtr = (IntPtr)0;
			bool flag3;
			if (!flag3)
			{
				goto Block_21;
			}
			Collider collider;
			Actor component = collider.GetComponent<Actor>();
			bool flag4;
			if (flag4)
			{
				Text text2 = this.charNameText;
				Collider collider2;
				Actor component2 = collider2.GetComponent<Actor>();
				bool flag5;
				if (flag5)
				{
					CharacterModelData characterModelData = component2.characterModelData;
					Text text3 = this.charNameText;
					string str;
					string playerName = GameObject.Find("_SunGhosts3" + str).GetComponent<PlayerAccountInfo>().playerName;
				}
			}
			Color pcieionboaf = this.PCIEIONBOAF;
			float deltaTime7 = Time.deltaTime;
			Color color;
			if (color != 0)
			{
				return;
			}
		}
		parent = this.custardPingTemplate.parent;
		Transform transform;
		WorldSpaceUIElement component3 = transform.GetComponent<WorldSpaceUIElement>();
		throw new IndexOutOfRangeException();
		Block_21:
		Text text4 = this.charNameText;
		Color ajkponjimjk = this.AJKPONJIMJK;
		float deltaTime8 = Time.deltaTime;
		return;
		IL_471:
		GameObject gameObject4;
		gameObject4.SetActive(true);
		IL_479:
		throw new IndexOutOfRangeException();
		IL_47F:
		throw new IndexOutOfRangeException();
		IL_485:
		throw new IndexOutOfRangeException();
		IL_48B:
		throw new IndexOutOfRangeException();
		IL_491:
		throw new IndexOutOfRangeException();
		IL_497:
		throw new IndexOutOfRangeException();
		IL_49D:
		throw new IndexOutOfRangeException();
		IL_4A3:
		throw new IndexOutOfRangeException();
		IL_4A9:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0003758C File Offset: 0x0003578C
	[Token(Token = "0x6000744")]
	[Address(RVA = "0x8F3ED0", Offset = "0x8F32D0", VA = "0x108F3ED0")]
	public void CIENKBCEHNI()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 8)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = true;
		if (GameObject.Find("TAA History"))
		{
			float detailObjectDensity = GameObject.Find("_Wavesspeed").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject = array[1].blobShadow.gameObject;
		}
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00037620 File Offset: 0x00035820
	[Token(Token = "0x6000745")]
	[Address(RVA = "0x8F2E70", Offset = "0x8F2270", VA = "0x108F2E70")]
	private void BFNCDFDGDLA()
	{
		this.FBIBJIDNDBH();
		Transform transform = GameObject.Find("_Distortion").transform;
		this.custardPosParent = transform;
		this.IDFHEPCFGPD();
		Application.targetFrameRate = 39;
		if (!GameObject.FindWithTag("System.Void Actor::SyncDamage(System.Int32)"))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.HCMJFABIFDL();
		if (this.custardPosParent.childCount > 0)
		{
			this.custardPosParent.GetChild(0).GetChild(0).gameObject.SetActive(true);
			Transform transform2 = this.custardPosParent;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[1];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 1)
		{
			AudioSource audioSource2 = array2[1];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x000376F8 File Offset: 0x000358F8
	[Token(Token = "0x6000746")]
	[Address(RVA = "0x8FE480", Offset = "0x8FD880", VA = "0x108FE480")]
	public void KGEOELAFIPL()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.NONE)
		{
			int length = GameObject.FindGameObjectsWithTag("Screen Space Reflection").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0003772C File Offset: 0x0003592C
	[Token(Token = "0x6000747")]
	[Address(RVA = "0x901A60", Offset = "0x900E60", VA = "0x10901A60")]
	private void MIHPBMPADHM()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 0)
		{
			array[0].gameObject.SetActive(false);
		}
		int length = GameObject.FindGameObjectsWithTag("FPS: ").Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_69;
			}
			num += (uint)1;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_BlendDst");
		if (array2.Length > 1)
		{
			if (array2.Length <= 1)
			{
				goto IL_69;
			}
			array2[1].SetActive(false);
		}
		return;
		IL_69:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x000377B0 File Offset: 0x000359B0
	[Token(Token = "0x6000748")]
	[Address(RVA = "0x901E50", Offset = "0x901250", VA = "0x10901E50")]
	private IEnumerator NFEOJNDCCPO()
	{
		/*
An exception occurred when decompiling this method (06000748)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::NFEOJNDCCPO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x000377D4 File Offset: 0x000359D4
	[Token(Token = "0x6000749")]
	[Address(RVA = "0x904780", Offset = "0x903B80", VA = "0x10904780")]
	private void PHHLJBKJJLD()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("Press 'E' to travel to ", 0f);
			this.globalShaderStrength = 1814f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			int num = 0;
			int num2 = 0;
			array -= array2;
			LightmapData[] array4;
			if (num2 < array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local7->}")
				{
					goto IL_18D;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= array4.Length)
				{
					goto IL_18D;
				}
				num++;
				array2[0] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find("Player"))
			{
				GameObject.Find("FurColorB").SetActive(false);
			}
			Light[] array5 = UnityEngine.Object.FindObjectsOfType<Light>();
			int num3 = 0;
			int num4 = 0;
			int length = array5.Length;
			if (num4 < length)
			{
				if (num3 >= length)
				{
					goto IL_18D;
				}
				string a;
				if (a != "Menu")
				{
				}
				num3++;
			}
			int length2 = GameObject.FindGameObjectsWithTag("Prefab Name: ").Length;
			uint num5;
			if (num5 < (uint)length2)
			{
				if (num5 >= (uint)length2)
				{
					goto IL_18D;
				}
				num5 += (uint)1;
			}
			if (GameObject.Find("CameraFilterPack/TV_Vcr"))
			{
				Light component = GameObject.Find("_TimeX").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 477f;
			return;
			IL_18D:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0003797C File Offset: 0x00035B7C
	[Token(Token = "0x600074A")]
	[Address(RVA = "0x8FE700", Offset = "0x8FDB00", VA = "0x108FE700")]
	public int KOFMBMFFBKP(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x000379D0 File Offset: 0x00035BD0
	[Token(Token = "0x600074B")]
	[Address(RVA = "0x8F43E0", Offset = "0x8F37E0", VA = "0x108F43E0")]
	public void ChangeGameMode()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo;
		do
		{
			hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Transform transform = GameObject.Find("Custards").transform;
				this.custardPosParent = transform;
				MonoBehaviour.print("Is Host");
				int num = 0;
				if (this.newbornSpawnCount > num)
				{
					Transform transform2 = this.custardPosParent;
					int childCount = transform2.childCount;
					int index = UnityEngine.Random.Range(0, childCount);
					Vector3 position = transform2.GetChild(index).position;
					Transform transform3 = this.aiPrefab;
					float z = position.z;
					Quaternion rotation = base.transform.rotation;
					int num2 = this.overrideCharacterID;
					AI ai;
					ai.characterID = (int)((uint)3);
					num++;
					ai.canRespawn = true;
				}
			}
		}
		while (hbgpfejhclo != MainMechanics.HBGPFEJHCLO.COLLECT && hbgpfejhclo != MainMechanics.HBGPFEJHCLO.VERSUS);
		this.MDKAEGBHGKN();
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			Transform transform4 = this.versusStartLocation;
			Transform transform5 = this.aiPrefab;
			Vector3 position2 = transform4.position;
			Quaternion identity = Quaternion.identity;
			Transform transform6;
			AI component = transform6.GetComponent<AI>();
			this.collectAI = component;
			component.aiType = (AI.IPOIOIDKMMC)((ulong)3L);
			AI ai2 = this.collectAI;
			int characterID = this.slendytubbyID;
			ai2.characterID = characterID;
			this.collectAI.canRespawn = true;
			IEnumerator routine = this.DODAGNENAPH();
			Coroutine coroutine = base.StartCoroutine(routine);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			IEnumerator routine2 = this.DODAGNENAPH();
			Coroutine coroutine2 = base.StartCoroutine(routine2);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			Color pcieionboaf = this.PCIEIONBOAF;
			this.AJKPONJIMJK = pcieionboaf;
		}
		this.ALLCCOPKPOK();
		this.timerText.transform.parent.gameObject.SetActive(true);
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			this.mobileSandboxButton.gameObject.SetActive(true);
			Toggle disableAIToggle = this.sandboxUI.disableAIToggle;
			bool <active>k__BackingField = NetworkServer.<active>k__BackingField;
			disableAIToggle.interactable = <active>k__BackingField;
			this.ALLCCOPKPOK();
		}
		this.isReady = true;
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00037BA8 File Offset: 0x00035DA8
	[Token(Token = "0x600074C")]
	[Address(RVA = "0x8F58A0", Offset = "0x8F4CA0", VA = "0x108F58A0")]
	private IEnumerator DNDFDNBIBPD()
	{
		/*
An exception occurred when decompiling this method (0600074C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::DNDFDNBIBPD()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x00037BCC File Offset: 0x00035DCC
	[Token(Token = "0x600074D")]
	[Address(RVA = "0x8F4BA0", Offset = "0x8F3FA0", VA = "0x108F4BA0")]
	public void ChangeSoundtrack(AudioClip LJEFEDKPPIM)
	{
		int num = this.GAEOMLOCNJC;
		AudioSource[] array = this.musicSources;
		num++;
		this.GAEOMLOCNJC = num;
		this.GAEOMLOCNJC = (int)((ulong)0L);
		int num2 = 0;
		if (num2 < array.Length)
		{
			if (!(array[num2].clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc = this.GAEOMLOCNJC;
			if (gaeomlocnjc >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc2].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x00037C9C File Offset: 0x00035E9C
	[Token(Token = "0x600074E")]
	[Address(RVA = "0x9005E0", Offset = "0x8FF9E0", VA = "0x109005E0")]
	private void MFBBDHKJPIP()
	{
		if (Input.GetButtonDown("Menu"))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = !this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(false);
			}
			this.playerListNameTemplate.gameObject.SetActive(true);
			this.OIIOAMMKADO();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)7 || hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)8)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("DepthCamera");
				if (array.Length > 1)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 608f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.MHJFNJGHHDA();
				this.BFKOPGAMJEE = 1704f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource audioSource;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 1)
				{
					goto IL_449;
				}
				audioSource = array2[1];
				float volume = audioSource.volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[1].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource2 = array4[0];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[1].volume;
				float deltaTime4 = Time.deltaTime;
				AudioSource[] array6 = this.musicSources;
				if (array6.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource3 = array6[0];
			}
			float volume4 = audioSource.volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[0].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource4 = array8[0];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			AudioSource[] array10 = this.musicSources;
			if (array10.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource5 = array10[1];
			bool flag = GameObject.FindWithTag("FOG_LINEAR");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(false);
				GameObject gameObject2 = GameObject.FindWithTag("_VignettingAspectRatio");
				bool flag2;
				if (flag2 && Input.GetButtonDown("0"))
				{
					this.characterCustomization.gameObject.SetActive(false);
				}
				if (this.gameMode == MainMechanics.HBGPFEJHCLO.NONE && Input.GetButtonDown("_Normals"))
				{
					this.RefreshAICount();
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (flag3)
				{
					Collider collider;
					Actor component2 = collider.GetComponent<Actor>();
					bool flag4;
					if (flag4)
					{
						Text text2 = this.charNameText;
						Collider collider2;
						Actor component3 = collider2.GetComponent<Actor>();
						bool flag5;
						if (flag5)
						{
							CharacterModelData characterModelData = component3.characterModelData;
							Text text3 = this.charNameText;
							string str;
							string playerName = GameObject.Find("BEAUTIFY_DALTONIZE" + str).GetComponent<PlayerAccountInfo>().playerName;
						}
						Color pcieionboaf = this.PCIEIONBOAF;
						float deltaTime7 = Time.deltaTime;
						return;
					}
				}
				float deltaTime8 = Time.deltaTime;
			}
			GameObject gameObject4;
			gameObject4.SetActive(false);
			IL_449:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x00038134 File Offset: 0x00036334
	[Token(Token = "0x600074F")]
	[Address(RVA = "0x8F3030", Offset = "0x8F2430", VA = "0x108F3030")]
	public void BPJONFLHIJK()
	{
		int @int = ObscuredPrefs.GetInt("_Amount", 1);
		GameObject[] array = this.startLocations;
		if (array != 0 && @int < array.Length)
		{
			GameObject gameObject = GameObject.Find("Beautify/BeautifyBasic");
			bool flag;
			if (flag)
			{
				GameObject[] array2 = this.startLocations;
				Transform transform = GameObject.Find("CameraFilterPack_Blizzard1").transform;
				GameObject[] array3 = this.startLocations;
				if ((uint)1 >= (uint)array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject2;
				float z = gameObject2.transform.position.z;
				array3.m_CachedPtr = (IntPtr)z;
				Transform transform2 = GameObject.Find("BEAUTIFY_DIRT").transform;
				GameObject[] array4 = this.startLocations;
				if ((uint)1 >= (uint)array4.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GameObject gameObject3;
				Quaternion rotation = gameObject3.transform.rotation;
			}
		}
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x00038208 File Offset: 0x00036408
	[Token(Token = "0x6000750")]
	[Address(RVA = "0x8F9040", Offset = "0x8F8440", VA = "0x108F9040")]
	public Transform FMEFOBJEIPP(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				Transform child = this.hatDatabase.GetChild(1);
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x00038270 File Offset: 0x00036470
	[Token(Token = "0x6000751")]
	[Address(RVA = "0x8FB7A0", Offset = "0x8FABA0", VA = "0x108FB7A0")]
	private IEnumerator HICJNDFCOGM(AudioClip LJEFEDKPPIM)
	{
		/*
An exception occurred when decompiling this method (06000751)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::HICJNDFCOGM(UnityEngine.AudioClip)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(IFAGGCINAGH::System.IDisposable.Dispose, ldloc:IFAGGCINAGH(var_0)); 	stfld:MainMechanics(IFAGGCINAGH::<>4__this, ldloc:IFAGGCINAGH(var_0), ldloc:MainMechanics(this)); 	stfld:int32(IFAGGCINAGH::<>1__state, ldloc:IFAGGCINAGH(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:AudioClip(IFAGGCINAGH::soundtrack, ldloc:IFAGGCINAGH(var_0), ldloc:AudioClip(LJEFEDKPPIM)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0003829C File Offset: 0x0003649C
	[Token(Token = "0x6000752")]
	[Address(RVA = "0x8F8FE0", Offset = "0x8F83E0", VA = "0x108F8FE0")]
	public void FJLDIJFIPNH()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			int length = GameObject.FindGameObjectsWithTag("_AutoExposure").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x000382D0 File Offset: 0x000364D0
	[Token(Token = "0x6000753")]
	[Address(RVA = "0x8F1D70", Offset = "0x8F1170", VA = "0x108F1D70")]
	private void ALLCCOPKPOK()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_80;
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num++;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("FastTravel");
		int num3 = 0;
		int num4 = 0;
		int length2 = array2.Length;
		if (num4 < length2)
		{
			if (num3 >= length2)
			{
				goto IL_80;
			}
			num3++;
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("Hat");
		int num5 = 0;
		int num6 = 0;
		int length3 = array3.Length;
		if (num6 < length3)
		{
			if (num5 >= length3)
			{
				goto IL_80;
			}
			num5++;
		}
		return;
		IL_80:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x00038368 File Offset: 0x00036568
	[Token(Token = "0x6000754")]
	[Address(RVA = "0x9053A0", Offset = "0x9047A0", VA = "0x109053A0")]
	public void RefreshAICount()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			int length = GameObject.FindGameObjectsWithTag("AI").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x0003839C File Offset: 0x0003659C
	[Token(Token = "0x6000755")]
	[Address(RVA = "0x8FF580", Offset = "0x8FE980", VA = "0x108FF580")]
	public void LJBAKKCAFID(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		if (HNKNJLJEMBJ)
		{
			Text component = transform.GetChild(0).GetComponent<Text>();
		}
		Text component2 = transform.GetChild(1).GetComponent<Text>();
		string text = GKKLKEJEFCH + "_ScreenResolution";
		transform.gameObject.SetActive(false);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x00038404 File Offset: 0x00036604
	[Token(Token = "0x6000756")]
	[Address(RVA = "0x8F32D0", Offset = "0x8F26D0", VA = "0x108F32D0")]
	public void CANIGJCBMFO()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Hidden/Post FX/Blit");
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num < length)
			{
				Transform transform;
				GameObject gameObject = transform.GetChild(0).gameObject;
				gameObject.SetActive(true);
				if (num < array.Length)
				{
					string name = gameObject.name;
					Transform transform2 = this.SelectHatTransformByName(name);
					if (num < array.Length)
					{
						Transform transform3;
						transform3.gameObject.SetActive(false);
						throw new IndexOutOfRangeException();
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x000384D0 File Offset: 0x000366D0
	[Token(Token = "0x6000757")]
	[Address(RVA = "0x9050F0", Offset = "0x9044F0", VA = "0x109050F0")]
	private void PMELFJLGNIG()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				goto IL_7E;
			}
			array[1].gameObject.SetActive(true);
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("CameraFilterPack/TV_Old_Movie");
		int num = 0;
		int num2 = 0;
		int length = array2.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				goto IL_7E;
			}
			num++;
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("HideChat");
		if (array3.Length > 1)
		{
			if (array3.Length <= 1)
			{
				goto IL_7E;
			}
			array3[1].SetActive(true);
		}
		return;
		IL_7E:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x00038568 File Offset: 0x00036768
	[Token(Token = "0x6000758")]
	[Address(RVA = "0x901B90", Offset = "0x900F90", VA = "0x10901B90")]
	public Transform NCCEKJDOAIB(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				Transform child = this.hatDatabase.GetChild(1);
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x000385D0 File Offset: 0x000367D0
	[Token(Token = "0x6000759")]
	[Address(RVA = "0x8FC420", Offset = "0x8FB820", VA = "0x108FC420")]
	public void IDFHEPCFGPD()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 7)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = true;
		if (GameObject.Find("NetworkManager"))
		{
			float detailObjectDensity = GameObject.Find("_EdgeFade").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(false);
			num++;
		}
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x00038660 File Offset: 0x00036860
	[Token(Token = "0x600075A")]
	[Address(RVA = "0x902BE0", Offset = "0x901FE0", VA = "0x10902BE0")]
	public void NMMEIIKICLA(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(1);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "_USE_VC_INTERSECTION";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x000386C4 File Offset: 0x000368C4
	[Token(Token = "0x600075B")]
	[Address(RVA = "0x8FB070", Offset = "0x8FA470", VA = "0x108FB070")]
	private IEnumerator GNMPHEIODKA()
	{
		/*
An exception occurred when decompiling this method (0600075B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::GNMPHEIODKA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x000386E8 File Offset: 0x000368E8
	[Token(Token = "0x600075C")]
	[Address(RVA = "0x8FFCB0", Offset = "0x8FF0B0", VA = "0x108FFCB0")]
	public void MBEKMIKNDKD()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("BEAUTIFY_BLOOM");
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num < (uint)length)
			{
				Transform transform;
				transform.GetChild(0).gameObject.SetActive(true);
				if (num < (uint)array.Length)
				{
					int childCount = this.hatDatabase.childCount;
					if (1 < childCount)
					{
						string name = this.hatDatabase.GetChild(1).name;
						if (string.Equals(name, name))
						{
							Transform child = this.hatDatabase.GetChild(1);
							int childCount2 = this.hatDatabase.childCount;
						}
					}
					GameObject[] array2 = array;
					if (num < (uint)array2.Length)
					{
						Transform transform2;
						transform2.gameObject.SetActive(false);
						throw new IndexOutOfRangeException();
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x000387E4 File Offset: 0x000369E4
	[Token(Token = "0x600075D")]
	[Address(RVA = "0x8FB350", Offset = "0x8FA750", VA = "0x108FB350")]
	public void HCBHEEEFNLN()
	{
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)6)
		{
			int length = GameObject.FindGameObjectsWithTag("Collect").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x00038818 File Offset: 0x00036A18
	[Token(Token = "0x600075E")]
	[Address(RVA = "0x8FFA90", Offset = "0x8FEE90", VA = "0x108FFA90")]
	public void LOLNBEKPCNO()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 1)
		{
		}
		if (QualitySettings.GetQualityLevel() == 5)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = (qualityLevel != 0);
		if (GameObject.Find("_CompareTex"))
		{
			float detailObjectDensity = GameObject.Find("_Green_C").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject gameObject;
			gameObject.SetActive(qualityLevel != 0);
			num++;
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x000388AC File Offset: 0x00036AAC
	[Token(Token = "0x600075F")]
	[Address(RVA = "0x9001A0", Offset = "0x8FF5A0", VA = "0x109001A0")]
	private void MDKAEGBHGKN()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("_GlobalStrength", 0f);
			this.globalShaderStrength = 0.2f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			int num = 0;
			int num2 = 0;
			array -= array2;
			LightmapData[] array4;
			if (num2 < array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local7->}")
				{
					goto IL_196;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= array4.Length)
				{
					goto IL_196;
				}
				num++;
				array2[0] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find("Clouds"))
			{
				GameObject.Find("Clouds").SetActive(false);
			}
			Light[] array5 = UnityEngine.Object.FindObjectsOfType<Light>();
			int num3 = 0;
			int num4 = 0;
			int length = array5.Length;
			if (num4 < length)
			{
				if (num3 >= length)
				{
					goto IL_196;
				}
				string a;
				if (a != "Flashlight_Light")
				{
				}
				num3++;
			}
			GameObject[] array6 = GameObject.FindGameObjectsWithTag("SceneLight");
			int num5 = 0;
			int num6 = 0;
			int length2 = array6.Length;
			if (num6 < length2)
			{
				if (num5 >= length2)
				{
					goto IL_196;
				}
				num5++;
			}
			if (GameObject.Find("Flashlight_Light"))
			{
				Light component = GameObject.Find("Flashlight_Light").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 0.2f;
			return;
			IL_196:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00038A5C File Offset: 0x00036C5C
	[Token(Token = "0x6000760")]
	[Address(RVA = "0x905920", Offset = "0x904D20", VA = "0x10905920")]
	public void UnlockHatByName(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 1);
		Transform transform;
		Text component = transform.GetChild(0).GetComponent<Text>();
		string text = GKKLKEJEFCH + " UNLOCKED";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x00038AB0 File Offset: 0x00036CB0
	[Token(Token = "0x6000761")]
	[Address(RVA = "0x906780", Offset = "0x905B80", VA = "0x10906780")]
	public MainMechanics()
	{
		Color cyan = Color.cyan;
		Color red = Color.red;
		Rect zero = Rect.zero;
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00038B00 File Offset: 0x00036D00
	[Token(Token = "0x6000762")]
	[Address(RVA = "0x9014C0", Offset = "0x9008C0", VA = "0x109014C0")]
	private void MHJFNJGHHDA()
	{
		PlayerAccountInfo[] array = UnityEngine.Object.FindObjectsOfType<PlayerAccountInfo>();
		Text text = this.totalPlayersText;
		string str;
		string text2 = str + "_EyeAdaptation";
		GameObject gameObject = GameObject.FindWithTag("SLENDYTUBBY HAS APPEARED");
		bool flag;
		if (!flag)
		{
		}
		Transform transform = GameObject.FindWithTag("_Unlit").transform.Find("_FXColor");
		bool flag2;
		this.isModerator = flag2;
		int num = 0;
		Transform transform2 = this.playerListNameTemplate;
		int num2 = 0;
		int childCount = transform2.parent.childCount;
		if (num2 < childCount)
		{
			UnityEngine.Object.Destroy(this.playerListNameTemplate.parent.GetChild(num).gameObject);
			Transform transform3 = this.playerListNameTemplate;
			num++;
		}
		if (array.Length > 1)
		{
			Transform parent = this.playerListNameTemplate.parent;
			Transform transform4;
			Transform newPlayerText = transform4;
			Text component = transform4.GetComponent<Text>();
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00038C70 File Offset: 0x00036E70
	[Token(Token = "0x6000763")]
	[Address(RVA = "0x904B50", Offset = "0x903F50", VA = "0x10904B50")]
	private void PIAMGOMBFOB()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 0)
		{
			array[0].gameObject.SetActive(false);
		}
		int length = GameObject.FindGameObjectsWithTag("TargetRPC SendActor called on server.").Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				goto IL_6A;
			}
			num += (uint)1;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_VignettingMask");
		int num2 = 0;
		int num3 = 0;
		int length2 = array2.Length;
		if (num3 < length2)
		{
			if (num2 >= length2)
			{
				goto IL_6A;
			}
			num2++;
		}
		return;
		IL_6A:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x00038CF4 File Offset: 0x00036EF4
	[Token(Token = "0x6000764")]
	[Address(RVA = "0x9036D0", Offset = "0x902AD0", VA = "0x109036D0")]
	public void PBINPPJICGH(AudioClip LJEFEDKPPIM)
	{
		int num = this.GAEOMLOCNJC;
		AudioSource[] array = this.musicSources;
		num++;
		this.GAEOMLOCNJC = num;
		this.GAEOMLOCNJC = (int)((ulong)1L);
		if ((uint)1 < (uint)array.Length)
		{
			AudioSource audioSource;
			if (!(audioSource.clip != LJEFEDKPPIM))
			{
				AudioClip y = this.chaseMusic;
				if (!(LJEFEDKPPIM == y))
				{
					return;
				}
			}
			AudioSource[] array2 = this.musicSources;
			int gaeomlocnjc = this.GAEOMLOCNJC;
			if (gaeomlocnjc >= array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array2[gaeomlocnjc].clip = LJEFEDKPPIM;
			AudioSource[] array3 = this.musicSources;
			int gaeomlocnjc2 = this.GAEOMLOCNJC;
			if (gaeomlocnjc2 >= array3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			array3[gaeomlocnjc2].Play();
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x00038DBC File Offset: 0x00036FBC
	[Token(Token = "0x6000765")]
	[Address(RVA = "0x902D60", Offset = "0x902160", VA = "0x10902D60")]
	public void NOJLOOIOOIA(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 1);
		Transform transform;
		Transform child = transform.GetChild(0);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "FurColorR";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00038E20 File Offset: 0x00037020
	[Token(Token = "0x6000766")]
	[Address(RVA = "0x8F9200", Offset = "0x8F8600", VA = "0x108F9200")]
	public void GBPDKKLJKIF()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo;
		do
		{
			hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.NONE)
			{
				Transform transform = GameObject.Find("_WaterShallowColor").transform;
				this.custardPosParent = transform;
				MonoBehaviour.print("BEAUTIFY_LUT");
				if (this.newbornSpawnCount > 0)
				{
					Transform transform2 = this.custardPosParent;
					int childCount = transform2.childCount;
					int index = UnityEngine.Random.Range(1, childCount);
					Vector3 position = transform2.GetChild(index).position;
					Transform transform3 = this.aiPrefab;
					Quaternion rotation = base.transform.rotation;
					int num = this.overrideCharacterID;
					AI ai;
					ai.characterID = (int)((uint)1);
					ai.canRespawn = ((uint)1 != 0U);
				}
			}
		}
		while (hbgpfejhclo != (MainMechanics.HBGPFEJHCLO)7 && hbgpfejhclo != MainMechanics.HBGPFEJHCLO.OPEN_WORLD);
		this.PHHLJBKJJLD();
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			Transform transform4 = this.versusStartLocation;
			Transform transform5 = this.aiPrefab;
			Vector3 position2 = transform4.position;
			Quaternion identity = Quaternion.identity;
			Transform transform6;
			AI component = transform6.GetComponent<AI>();
			this.collectAI = component;
			component.aiType = (AI.IPOIOIDKMMC)((ulong)6L);
			AI ai2 = this.collectAI;
			int characterID = this.slendytubbyID;
			ai2.characterID = characterID;
			this.collectAI.canRespawn = true;
			IEnumerator routine = this.EFBOKCNFJIN();
			Coroutine coroutine = base.StartCoroutine(routine);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			IEnumerator routine2 = this.DODAGNENAPH();
			Coroutine coroutine2 = base.StartCoroutine(routine2);
		}
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.COLLECT)
		{
			Color pcieionboaf = this.PCIEIONBOAF;
			this.AJKPONJIMJK = pcieionboaf;
		}
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1].gameObject.SetActive(true);
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_ScreenResolution");
		if (array2.Length > 0)
		{
			array2[0].SetActive(true);
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("|");
		if (array3.Length > 0)
		{
			array3[0].SetActive(true);
		}
		this.timerText.transform.parent.gameObject.SetActive(true);
		if (this.gameMode == (MainMechanics.HBGPFEJHCLO)8)
		{
			this.mobileSandboxButton.gameObject.SetActive(true);
			Toggle disableAIToggle = this.sandboxUI.disableAIToggle;
			bool <active>k__BackingField = NetworkServer.<active>k__BackingField;
			disableAIToggle.interactable = <active>k__BackingField;
			this.GMGIPHBICLK();
		}
		this.isReady = true;
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00039060 File Offset: 0x00037260
	[Token(Token = "0x6000767")]
	[Address(RVA = "0x9055F0", Offset = "0x9049F0", VA = "0x109055F0")]
	public Transform SelectHatTransformByName(string GKKLKEJEFCH)
	{
		int num = 0;
		int num2 = 0;
		int childCount = this.hatDatabase.childCount;
		if (num2 < childCount)
		{
			string name = this.hatDatabase.GetChild(num).name;
			if (string.Equals(name, name))
			{
				Transform child = this.hatDatabase.GetChild(num);
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
			num++;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x000390D4 File Offset: 0x000372D4
	[Token(Token = "0x6000768")]
	[Address(RVA = "0x8F5E00", Offset = "0x8F5200", VA = "0x108F5E00")]
	private void ELONJNHIPPP()
	{
		if (Input.GetButtonDown("_FoamOpacity"))
		{
			GameObject gameObject = this.pauseMenu.gameObject;
			bool active = !this.pauseMenu.gameObject.activeSelf;
			gameObject.SetActive(active);
			if (this.pauseMenu.gameObject.activeSelf)
			{
				this.characterCustomization.gameObject.SetActive(true);
			}
			this.playerListNameTemplate.gameObject.SetActive(true);
			this.OIIOAMMKADO();
		}
		if (this.isReady)
		{
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			Transform parent;
			if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.COLLECT || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("_FurColor");
				if (array.Length > 1)
				{
					parent = this.custardPingTemplate.parent;
					Transform transform;
					WorldSpaceUIElement component = transform.GetComponent<WorldSpaceUIElement>();
					throw new IndexOutOfRangeException();
				}
				this.BKGHCKEPMOO = 1350f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.KBIADJJPFKK();
				this.BFKOPGAMJEE = 1986f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource audioSource;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				audioSource = array2[1];
				float volume = audioSource.volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume2 = array3[0].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource2 = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				float volume3 = array5[0].volume;
				float deltaTime4 = Time.deltaTime;
				AudioSource[] array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				AudioSource audioSource3 = array6[1];
			}
			float volume4 = audioSource.volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource4 = array8[1];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			AudioSource[] array10 = this.musicSources;
			if (array10.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			AudioSource audioSource5 = array10[0];
			bool flag = GameObject.FindWithTag("_Dither");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (!flag)
			{
				canvasGroup.gameObject.SetActive(false);
				GameObject gameObject2 = GameObject.FindWithTag("INVASION");
				bool flag2;
				if (flag2 && Input.GetButtonDown("Command ChangeMusicSandbox called on client."))
				{
					this.characterCustomization.gameObject.SetActive(true);
				}
				if (this.gameMode == (MainMechanics.HBGPFEJHCLO)7 && Input.GetButtonDown(""))
				{
					this.AHPMIALBILJ();
					GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
					bool active2 = !this.sandboxUI.uiParent.gameObject.activeSelf;
					gameObject3.SetActive(active2);
				}
				float z = this.cameraMain.transform.position.z;
				float z2 = this.cameraMain.transform.forward.z;
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (flag3)
				{
					Collider collider;
					Actor component2 = collider.GetComponent<Actor>();
					bool flag4;
					if (flag4)
					{
						Text text2 = this.charNameText;
						Collider collider2;
						Actor component3 = collider2.GetComponent<Actor>();
						bool flag5;
						if (flag5)
						{
							CharacterModelData characterModelData = component3.characterModelData;
							Text text3 = this.charNameText;
							Text text4 = this.charNameText;
							string str;
							string playerName = GameObject.Find("Fullscreen set to " + str).GetComponent<PlayerAccountInfo>().playerName;
						}
					}
				}
				Text text5 = this.charNameText;
				Color pcieionboaf = this.PCIEIONBOAF;
				float deltaTime7 = Time.deltaTime;
				return;
			}
			GameObject gameObject4;
			gameObject4.SetActive(false);
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x0003956C File Offset: 0x0003776C
	[Token(Token = "0x6000769")]
	[Address(RVA = "0x8F98A0", Offset = "0x8F8CA0", VA = "0x108F98A0")]
	private void GGFPGGDIMOD()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("_BokehData3", 0f);
			this.globalShaderStrength = 1810f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			array -= array2;
			uint num;
			LightmapData[] array4;
			if (num < (uint)array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local6->}")
				{
					goto IL_18E;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= (uint)array4.Length)
				{
					goto IL_18E;
				}
				num += (uint)1;
				array2[1] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)0L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find("BEAUTIFY_DEPTH_OF_FIELD"))
			{
				GameObject.Find("_BlueAmplifier").SetActive(false);
			}
			Light[] array5 = UnityEngine.Object.FindObjectsOfType<Light>();
			int num2 = 0;
			int num3 = 0;
			int length = array5.Length;
			if (num3 < length)
			{
				if (num2 >= length)
				{
					goto IL_18E;
				}
				string a;
				if (a != "_Value4")
				{
				}
				num2++;
			}
			GameObject[] array6 = GameObject.FindGameObjectsWithTag("TargetRPC SendActor called on server.");
			int num4 = 0;
			int num5 = 0;
			int length2 = array6.Length;
			if (num5 < length2)
			{
				if (num4 >= length2)
				{
					goto IL_18E;
				}
				num4++;
			}
			if (GameObject.Find("_Circle"))
			{
				Light component = GameObject.Find("_BloomTex1").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 217f;
			return;
			IL_18E:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x00039714 File Offset: 0x00037914
	[Token(Token = "0x600076A")]
	[Address(RVA = "0x8FB3B0", Offset = "0x8FA7B0", VA = "0x108FB3B0")]
	public void HCMJFABIFDL()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("_SunData");
		if (array.Length > 0)
		{
			array[0].transform.GetChild(1).gameObject.SetActive(true);
			if (array.Length > 0)
			{
				string name = array[0].name;
				Transform transform = this.SelectHatTransformByName(name);
				if (array.Length > 0)
				{
					Transform transform2 = array[0].transform;
					Transform transform3;
					transform3.gameObject.SetActive(true);
					throw new IndexOutOfRangeException();
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x000397D4 File Offset: 0x000379D4
	[Token(Token = "0x600076B")]
	[Address(RVA = "0x8FBB50", Offset = "0x8FAF50", VA = "0x108FBB50")]
	private void HMIJIIJAMJC()
	{
		if (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("Prefab Name: ", 0f);
			this.globalShaderStrength = 1516f;
			LightmapData[] array = LightmapSettings.lightmaps;
			LightmapData[] array2 = new LightmapData[0];
			int num = 0;
			int num2 = 0;
			array -= array2;
			LightmapData[] array4;
			if (num2 < array2.Length)
			{
				LightmapData[] array3 = array;
				if (num >= "{il2cpp array field local7->}")
				{
					goto IL_18E;
				}
				LightmapData lightmapData = new LightmapData();
				Texture2D lightmapDir = array3.lightmapDir;
				lightmapData.lightmapDir = lightmapDir;
				Texture2D shadowMask = array3.shadowMask;
				lightmapData.shadowMask = shadowMask;
				array4 = array2;
				if (num >= array4.Length)
				{
					goto IL_18E;
				}
				num++;
				array2[0] = lightmapData;
			}
			LightmapSettings.lightmaps = array4;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)num;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)num;
			RenderSettings.reflectionIntensity = (float)num;
			if (GameObject.Find("Hidden/SWS/Blur"))
			{
				GameObject.Find("_TimeX").SetActive(true);
			}
			int length = UnityEngine.Object.FindObjectsOfType<Light>().Length;
			uint num3;
			if (num3 < (uint)length)
			{
				if (num3 >= (uint)length)
				{
					goto IL_18E;
				}
				string a;
				if (a != "_DotSize")
				{
				}
				num3 += (uint)1;
			}
			GameObject[] array5 = GameObject.FindGameObjectsWithTag("FurColorR");
			if (array5.Length > 1)
			{
				if (array5.Length <= 1)
				{
					goto IL_18E;
				}
				array5[1].SetActive(false);
			}
			if (GameObject.Find("_Sharpen"))
			{
				Light component = GameObject.Find("CameraFilterPack/Oculus_NightVision1").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 710f;
			return;
			IL_18E:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x0003997C File Offset: 0x00037B7C
	[Token(Token = "0x600076C")]
	[Address(RVA = "0x8F1BE0", Offset = "0x8F0FE0", VA = "0x108F1BE0")]
	public void AIBMEPGHAIL()
	{
		if (this.gameMode == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
		{
			int length = GameObject.FindGameObjectsWithTag("_Value3").Length;
			this.aiCount = length;
		}
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x000399B0 File Offset: 0x00037BB0
	[Token(Token = "0x600076D")]
	[Address(RVA = "0x8F9E90", Offset = "0x8F9290", VA = "0x108F9E90")]
	private void GIKIEGGGECB()
	{
		while (!this.ignoreNightMode)
		{
			Shader.SetGlobalFloat("[WEBGL-OPTIMIZATION]", 0f);
			this.globalShaderStrength = 1747f;
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapData[] array = new LightmapData[0];
			int length;
			if (array.Length > 0)
			{
				if (lightmaps.Length <= 0)
				{
					goto IL_188;
				}
				LightmapData lightmapData = lightmaps[0];
				LightmapData lightmapData2 = new LightmapData();
				Texture2D lightmapDir = lightmapData.lightmapDir;
				lightmapData2.lightmapDir = lightmapDir;
				Texture2D shadowMask = lightmapData.shadowMask;
				lightmapData2.shadowMask = shadowMask;
				length = array.Length;
				if (length == 0)
				{
					goto IL_188;
				}
				array[0] = lightmapData2;
			}
			LightmapSettings.lightmaps = array;
			Color black = Color.black;
			RenderSettings.ambientIntensity = (float)length;
			RenderSettings.fogMode = (FogMode)((ulong)1L);
			RenderSettings.fogEndDistance = (float)length;
			RenderSettings.reflectionIntensity = (float)length;
			if (GameObject.Find(""))
			{
				GameObject.Find("Custard").SetActive(true);
			}
			Light[] array2 = UnityEngine.Object.FindObjectsOfType<Light>();
			if (array2.Length > 0)
			{
				Light light = array2[0];
				if (!(light.name != "Menu"))
				{
					continue;
				}
				light.enabled = false;
			}
			GameObject[] array3 = GameObject.FindGameObjectsWithTag("_ScreenResolution");
			int num = 0;
			int num2 = 0;
			int length2 = array3.Length;
			if (num2 < length2)
			{
				if (num >= length2)
				{
					goto IL_188;
				}
				num++;
			}
			if (GameObject.Find("_AutoExposure"))
			{
				Light component = GameObject.Find("_ScreenResolution").GetComponent<Light>();
			}
			Camera main = Camera.main;
			Color black2 = Color.black;
			this.globalShaderStrength = 1269f;
			break;
			IL_188:
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00039B50 File Offset: 0x00037D50
	[Token(Token = "0x600076E")]
	[Address(RVA = "0x8F40D0", Offset = "0x8F34D0", VA = "0x108F40D0")]
	public void CNOMBHOPCAP(string GKKLKEJEFCH, bool HNKNJLJEMBJ)
	{
		Transform parent = this.hatUnlockUI.parent;
		ObscuredPrefs.SetInt(GKKLKEJEFCH, 0);
		Transform transform;
		Transform child = transform.GetChild(1);
		if (HNKNJLJEMBJ)
		{
			Text component = child.GetComponent<Text>();
		}
		Text component2 = child.GetComponent<Text>();
		string text = GKKLKEJEFCH + "System.Void SceneMechanics::SyncCollectTimeIsUp()";
		transform.gameObject.SetActive(true);
		GameObject gameObject = transform.gameObject;
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00039BB4 File Offset: 0x00037DB4
	[Token(Token = "0x600076F")]
	[Address(RVA = "0x8F1550", Offset = "0x8F0950", VA = "0x108F1550")]
	public void AEEAACCJKNH()
	{
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		if (QualitySettings.GetQualityLevel() == 0)
		{
		}
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel == 1)
		{
		}
		Camera.main.GetComponent<HBAO>().enabled = (qualityLevel != 0);
		if (GameObject.Find(" UNLOCKED"))
		{
			float detailObjectDensity = GameObject.Find("https://www.zeoworks.com/").GetComponent<Terrain>().detailObjectDensity;
		}
		Actor[] array = UnityEngine.Object.FindObjectsOfType<Actor>();
		if (array.Length > 0)
		{
			array[0].blobShadow.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00039C40 File Offset: 0x00037E40
	[Token(Token = "0x6000770")]
	[Address(RVA = "0x8FE7F0", Offset = "0x8FDBF0", VA = "0x108FE7F0")]
	private void LCAIJCFIGNE()
	{
		Transform parent;
		for (;;)
		{
			if (Input.GetButtonDown(""))
			{
				GameObject gameObject = this.pauseMenu.gameObject;
				bool active = !this.pauseMenu.gameObject.activeSelf;
				gameObject.SetActive(active);
				if (this.pauseMenu.gameObject.activeSelf)
				{
					this.characterCustomization.gameObject.SetActive(false);
				}
				this.playerListNameTemplate.gameObject.SetActive(true);
				this.BDAFNFJMOIL();
			}
			if (!this.isReady)
			{
				return;
			}
			MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameMode;
			if (hbgpfejhclo == (MainMechanics.HBGPFEJHCLO)5 || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.COLLECT)
			{
				Text text = this.timerText;
				Color white = Color.white;
				Color red = Color.red;
				float bkghckepmoo = this.BKGHCKEPMOO;
				float deltaTime = Time.deltaTime;
				this.BKGHCKEPMOO = deltaTime;
				GameObject[] array = GameObject.FindGameObjectsWithTag("_LIGHTING_ON");
				if (0 < array.Length)
				{
					break;
				}
				this.BKGHCKEPMOO = 490f;
			}
			if (this.pauseMenu.gameObject.activeSelf)
			{
				float bfkopgamjee = this.BFKOPGAMJEE;
				float deltaTime2 = Time.deltaTime;
				Transform bfkopgamjee2 = parent;
				this.BFKOPGAMJEE = bfkopgamjee2;
				this.KBIADJJPFKK();
				this.BFKOPGAMJEE = 482f;
			}
			AudioSource[] array2 = this.musicSources;
			AudioSource[] array6;
			if (this.GAEOMLOCNJC != 0)
			{
				if (array2.Length <= 0)
				{
					goto IL_475;
				}
				float volume = array2[0].volume;
				float deltaTime3 = Time.deltaTime;
				AudioSource[] array3 = this.musicSources;
				if (array3.Length <= 0)
				{
					goto IL_47B;
				}
				float volume2 = array3[0].volume;
				AudioSource[] array4 = this.musicSources;
				if (array4.Length <= 1)
				{
					goto IL_481;
				}
				AudioSource audioSource = array4[1];
				AudioSource[] array5 = this.musicSources;
				if (array5.Length <= 0)
				{
					goto IL_487;
				}
				float volume3 = array5[0].volume;
				float deltaTime4 = Time.deltaTime;
				array6 = this.musicSources;
				if (array6.Length <= 1)
				{
					goto IL_48D;
				}
			}
			if (array6.Length <= 1)
			{
				goto IL_493;
			}
			float volume4 = array6[1].volume;
			float deltaTime5 = Time.deltaTime;
			AudioSource[] array7 = this.musicSources;
			if (array7.Length <= 1)
			{
				goto IL_499;
			}
			float volume5 = array7[1].volume;
			AudioSource[] array8 = this.musicSources;
			if (array8.Length <= 0)
			{
				goto IL_49F;
			}
			AudioSource audioSource2 = array8[0];
			AudioSource[] array9 = this.musicSources;
			if (array9.Length <= 0)
			{
				goto IL_4A5;
			}
			float volume6 = array9[0].volume;
			float deltaTime6 = Time.deltaTime;
			bool flag = GameObject.FindWithTag("Username");
			CanvasGroup canvasGroup = this.healthBarUI;
			if (flag)
			{
				goto IL_46D;
			}
			canvasGroup.gameObject.SetActive(false);
			GameObject gameObject2 = GameObject.FindWithTag("_DotSize");
			bool flag2;
			if (flag2 && Input.GetButtonDown("_ScreenResolution"))
			{
				this.characterCustomization.gameObject.SetActive(false);
			}
			if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS && Input.GetButtonDown("_ReflectionStrength"))
			{
				if (this.gameMode == MainMechanics.HBGPFEJHCLO.VERSUS)
				{
					int length = GameObject.FindGameObjectsWithTag("_AutoExposure").Length;
					this.aiCount = length;
				}
				GameObject gameObject3 = this.sandboxUI.uiParent.gameObject;
				bool active2 = this.sandboxUI.uiParent.gameObject.activeSelf;
				gameObject3.SetActive(active2);
			}
			float z = this.cameraMain.transform.position.z;
			float z2 = this.cameraMain.transform.forward.z;
			IntPtr intPtr = (IntPtr)0;
			bool flag3;
			if (!flag3)
			{
				goto Block_21;
			}
			Collider collider;
			Actor component = collider.GetComponent<Actor>();
			bool flag4;
			if (flag4)
			{
				Text text2 = this.charNameText;
				Collider collider2;
				Actor component2 = collider2.GetComponent<Actor>();
				bool flag5;
				if (flag5)
				{
					CharacterModelData characterModelData = component2.characterModelData;
					Text text3 = this.charNameText;
					string str;
					string playerName = GameObject.Find("No waypoints have been assigned to 'MovingPlatform'!" + str).GetComponent<PlayerAccountInfo>().playerName;
				}
			}
			Color ajkponjimjk = this.AJKPONJIMJK;
			float deltaTime7 = Time.deltaTime;
			Color color;
			if (color != 0)
			{
				return;
			}
		}
		parent = this.custardPingTemplate.parent;
		Transform transform;
		WorldSpaceUIElement component3 = transform.GetComponent<WorldSpaceUIElement>();
		throw new IndexOutOfRangeException();
		Block_21:
		Text text4 = this.charNameText;
		Color pcieionboaf = this.PCIEIONBOAF;
		float deltaTime8 = Time.deltaTime;
		return;
		IL_46D:
		GameObject gameObject4;
		gameObject4.SetActive(false);
		IL_475:
		throw new IndexOutOfRangeException();
		IL_47B:
		throw new IndexOutOfRangeException();
		IL_481:
		throw new IndexOutOfRangeException();
		IL_487:
		throw new IndexOutOfRangeException();
		IL_48D:
		throw new IndexOutOfRangeException();
		IL_493:
		throw new IndexOutOfRangeException();
		IL_499:
		throw new IndexOutOfRangeException();
		IL_49F:
		throw new IndexOutOfRangeException();
		IL_4A5:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x0003A100 File Offset: 0x00038300
	[Token(Token = "0x6000771")]
	[Address(RVA = "0x8F22D0", Offset = "0x8F16D0", VA = "0x108F22D0")]
	private void Awake()
	{
		this.ResetStartLocation();
		Transform transform = GameObject.Find("Custards").transform;
		this.custardPosParent = transform;
		this.ChangeQualitySettings();
		Application.targetFrameRate = 60;
		if (!GameObject.FindWithTag("NetworkManager"))
		{
			Application.LoadLevel(0);
		}
		float num = this.globalShaderStrength;
		this.SpawnHats();
		Transform transform2 = this.custardPosParent;
		int num2 = 0;
		int num3 = 0;
		int childCount = transform2.childCount;
		if (num3 < childCount)
		{
			this.custardPosParent.GetChild(num2).GetChild(0).gameObject.SetActive(false);
			Transform transform3 = this.custardPosParent;
			num2++;
		}
		AudioSource[] array = this.musicSources;
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		AudioSource audioSource = array[0];
		AudioSource[] array2 = this.musicSources;
		if (array2.Length > 1)
		{
			AudioSource audioSource2 = array2[1];
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x0003A1EC File Offset: 0x000383EC
	[Token(Token = "0x6000772")]
	[Address(RVA = "0x8F7150", Offset = "0x8F6550", VA = "0x108F7150")]
	public void ExitToMainMenu()
	{
		SWNetworkManager component = GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>();
		component.preventOnDisconnect = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Is server, gotta disconnect everyone.");
		NetworkServer.Shutdown();
		Thread.Sleep(100);
		NetworkClient.Disconnect();
		if (GameObject.FindWithTag("Player"))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("Player"));
		}
		UnityEngine.Object.Destroy(component.gameObject);
		Application.LoadLevel(0);
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x0003A268 File Offset: 0x00038468
	[Token(Token = "0x6000773")]
	[Address(RVA = "0x8F4CF0", Offset = "0x8F40F0", VA = "0x108F4CF0")]
	public int DDHBNKBFJMD(string GKKLKEJEFCH)
	{
		int childCount = this.hatDatabase.childCount;
		if (1 < childCount)
		{
			string name = this.hatDatabase.GetChild(1).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x0003A2BC File Offset: 0x000384BC
	[Token(Token = "0x6000774")]
	[Address(RVA = "0x8FC810", Offset = "0x8FBC10", VA = "0x108FC810")]
	public void IPCAGMFJGGA()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("_ScreenResolution");
		if (array.Length > 1)
		{
			if (array.Length > 1)
			{
				array[1].transform.GetChild(1).gameObject.SetActive(false);
				if (array.Length > 1)
				{
					string name = array[1].name;
					Transform transform = this.SelectHatTransformByName(name);
					if (array.Length > 1)
					{
						Transform transform2 = array[1].transform;
						Transform transform3;
						transform3.gameObject.SetActive(true);
						throw new IndexOutOfRangeException();
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x0003A388 File Offset: 0x00038588
	[Token(Token = "0x6000775")]
	[Address(RVA = "0x8F90F0", Offset = "0x8F84F0", VA = "0x108F90F0")]
	private void FOKBNPBBNGP()
	{
		TeleportZone[] array = UnityEngine.Object.FindObjectsOfType<TeleportZone>();
		if (array.Length > 1)
		{
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1].gameObject.SetActive(true);
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("_ScreenResolution");
		if (array2.Length > 0)
		{
			array2[0].SetActive(true);
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("|");
		if (array3.Length > 0)
		{
			array3[0].SetActive(true);
		}
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x0003A410 File Offset: 0x00038610
	[Token(Token = "0x6000776")]
	[Address(RVA = "0x8F2270", Offset = "0x8F1670", VA = "0x108F2270")]
	public void EFPPPDFFLEA()
	{
		this.pauseMenuMain.gameObject.SetActive(false);
		this.pauseMenuSettings.gameObject.SetActive(false);
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x0003A448 File Offset: 0x00038648
	[Token(Token = "0x6000777")]
	[Address(RVA = "0x8FCF20", Offset = "0x8FC320", VA = "0x108FCF20")]
	private IEnumerator JMJLPAFJMHG()
	{
		/*
An exception occurred when decompiling this method (06000777)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator MainMechanics::JMJLPAFJMHG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(JKEPBEHOFEI::System.IDisposable.Dispose, ldloc:JKEPBEHOFEI(var_0)); 	stfld:int32(JKEPBEHOFEI::<>1__state, ldloc:JKEPBEHOFEI(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:MainMechanics(JKEPBEHOFEI::<>4__this, ldloc:JKEPBEHOFEI(var_0), ldloc:MainMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x0003A46C File Offset: 0x0003866C
	[Token(Token = "0x6000778")]
	[Address(RVA = "0x8F1750", Offset = "0x8F0B50", VA = "0x108F1750")]
	public void AFFNLJOEJBI()
	{
		SWNetworkManager component = GameObject.FindWithTag("DepthCamera").GetComponent<SWNetworkManager>();
		component.preventOnDisconnect = true;
		NetworkClient.Disconnect();
		MonoBehaviour.print("Refreshed server list!");
		NetworkServer.Shutdown();
		Thread.Sleep(98);
		NetworkClient.Disconnect();
		if (GameObject.FindWithTag(""))
		{
			UnityEngine.Object.Destroy(GameObject.FindWithTag("_ReflectionRefraction"));
		}
		UnityEngine.Object.Destroy(component.gameObject);
		Application.LoadLevel(1);
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x0003A4E8 File Offset: 0x000386E8
	[Token(Token = "0x6000779")]
	[Address(RVA = "0x8F5940", Offset = "0x8F4D40", VA = "0x108F5940")]
	public int ECJNKLHNFAO(string GKKLKEJEFCH)
	{
		int index = 0;
		int num = 0;
		int childCount = this.hatDatabase.childCount;
		if (num < childCount)
		{
			string name = this.hatDatabase.GetChild(index).name;
			if (string.Equals(name, name))
			{
				int childCount2 = this.hatDatabase.childCount;
			}
			Transform transform = this.hatDatabase;
		}
		return childCount;
	}

	// Token: 0x0400018F RID: 399
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400018F")]
	public Camera cameraMain;

	// Token: 0x04000190 RID: 400
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000190")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x24000", Offset = "0x23400")]
	public bool disableOpenWorldEvents;

	// Token: 0x04000191 RID: 401
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000191")]
	public GameObject[] startLocations;

	// Token: 0x04000192 RID: 402
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000192")]
	public Transform versusStartLocation;

	// Token: 0x04000193 RID: 403
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000193")]
	public float globalShaderStrength = 1f;

	// Token: 0x04000194 RID: 404
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000194")]
	public bool ignoreNightMode;

	// Token: 0x04000195 RID: 405
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000195")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x240C0", Offset = "0x234C0")]
	public AudioClip atmosphereMusic;

	// Token: 0x04000196 RID: 406
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000196")]
	public AudioClip chaseMusic;

	// Token: 0x04000197 RID: 407
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000197")]
	public AudioClip victoryMusic;

	// Token: 0x04000198 RID: 408
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000198")]
	public AudioClip openWorldMusic;

	// Token: 0x04000199 RID: 409
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000199")]
	public AudioClip invasionMusic;

	// Token: 0x0400019A RID: 410
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400019A")]
	public AudioSource[] musicSources;

	// Token: 0x0400019B RID: 411
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400019B")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x241D0", Offset = "0x235D0")]
	public int slendytubbyID;

	// Token: 0x0400019C RID: 412
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400019C")]
	public Transform custardPrefab;

	// Token: 0x0400019D RID: 413
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400019D")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x24280", Offset = "0x23680")]
	public int newbornSpawnCount = (int)((ulong)8L);

	// Token: 0x0400019E RID: 414
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400019E")]
	public int newbornSpawnRadius = (int)((ulong)50L);

	// Token: 0x0400019F RID: 415
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400019F")]
	public int overrideCharacterID = (int)((ulong)4294967295L);

	// Token: 0x040001A0 RID: 416
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001A0")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x242F0", Offset = "0x236F0")]
	public SandboxUI sandboxUI;

	// Token: 0x040001A1 RID: 417
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40001A1")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x24320", Offset = "0x23720")]
	public MainMechanics.HBGPFEJHCLO gameMode;

	// Token: 0x040001A2 RID: 418
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001A2")]
	public Transform aiPrefab;

	// Token: 0x040001A3 RID: 419
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40001A3")]
	public List<CharacterModelData> characters;

	// Token: 0x040001A4 RID: 420
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001A4")]
	public Transform hatDatabase;

	// Token: 0x040001A5 RID: 421
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40001A5")]
	public CharacterCustomization characterCustomization;

	// Token: 0x040001A6 RID: 422
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001A6")]
	public Transform pauseMenu;

	// Token: 0x040001A7 RID: 423
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40001A7")]
	public Transform pauseMenuMain;

	// Token: 0x040001A8 RID: 424
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001A8")]
	public Transform pauseMenuSettings;

	// Token: 0x040001A9 RID: 425
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40001A9")]
	public Text totalPlayersText;

	// Token: 0x040001AA RID: 426
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001AA")]
	public Transform playerListNameTemplate;

	// Token: 0x040001AB RID: 427
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40001AB")]
	public CanvasGroup healthBarUI;

	// Token: 0x040001AC RID: 428
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001AC")]
	public Image healthBar;

	// Token: 0x040001AD RID: 429
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40001AD")]
	public Image healthBarWhite;

	// Token: 0x040001AE RID: 430
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001AE")]
	public Transform deathUI;

	// Token: 0x040001AF RID: 431
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40001AF")]
	public Text respawnText;

	// Token: 0x040001B0 RID: 432
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001B0")]
	public Texture2D blackTexture;

	// Token: 0x040001B1 RID: 433
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40001B1")]
	public Transform custardsRemainingTemplate;

	// Token: 0x040001B2 RID: 434
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001B2")]
	public Text timerText;

	// Token: 0x040001B3 RID: 435
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40001B3")]
	public Transform custardPingTemplate;

	// Token: 0x040001B4 RID: 436
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40001B4")]
	[HideInInspector]
	public Transform custardPosParent;

	// Token: 0x040001B5 RID: 437
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40001B5")]
	public Text charNameText;

	// Token: 0x040001B6 RID: 438
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40001B6")]
	public Transform eventTemplate;

	// Token: 0x040001B7 RID: 439
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40001B7")]
	public int custardCount;

	// Token: 0x040001B8 RID: 440
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40001B8")]
	public float timer;

	// Token: 0x040001B9 RID: 441
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40001B9")]
	public Text triggerZoneText;

	// Token: 0x040001BA RID: 442
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001BA")]
	public Transform healthbarTemplate;

	// Token: 0x040001BB RID: 443
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40001BB")]
	public Transform mobileSandboxButton;

	// Token: 0x040001BC RID: 444
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001BC")]
	[HideInInspector]
	public AI collectAI;

	// Token: 0x040001BD RID: 445
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40001BD")]
	[HideInInspector]
	public bool isReady;

	// Token: 0x040001BE RID: 446
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40001BE")]
	[HideInInspector]
	public int aiCount;

	// Token: 0x040001BF RID: 447
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40001BF")]
	private float BKGHCKEPMOO;

	// Token: 0x040001C0 RID: 448
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40001C0")]
	public LayerMask characterMask;

	// Token: 0x040001C1 RID: 449
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40001C1")]
	private Color IHJOOMPONMH;

	// Token: 0x040001C2 RID: 450
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40001C2")]
	private Color AJKPONJIMJK;

	// Token: 0x040001C3 RID: 451
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40001C3")]
	private Color PCIEIONBOAF;

	// Token: 0x040001C4 RID: 452
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40001C4")]
	[HideInInspector]
	public bool isModerator;

	// Token: 0x040001C5 RID: 453
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40001C5")]
	private float DJLNHGKMFBJ;

	// Token: 0x040001C6 RID: 454
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40001C6")]
	private float BFKOPGAMJEE;

	// Token: 0x040001C7 RID: 455
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40001C7")]
	public Transform hatUnlockUI;

	// Token: 0x040001C8 RID: 456
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40001C8")]
	private int GAEOMLOCNJC;

	// Token: 0x040001C9 RID: 457
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40001C9")]
	private bool JHJENJMLIEG;

	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	public enum HBGPFEJHCLO
	{
		// Token: 0x040001CB RID: 459
		[Token(Token = "0x40001CB")]
		NONE,
		// Token: 0x040001CC RID: 460
		[Token(Token = "0x40001CC")]
		OPEN_WORLD,
		// Token: 0x040001CD RID: 461
		[Token(Token = "0x40001CD")]
		COLLECT,
		// Token: 0x040001CE RID: 462
		[Token(Token = "0x40001CE")]
		VERSUS,
		// Token: 0x040001CF RID: 463
		[Token(Token = "0x40001CF")]
		SANDBOX
	}

	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000035")]
	[CompilerGenerated]
	private sealed class JKEPBEHOFEI : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x0600077A RID: 1914 RVA: 0x0003A544 File Offset: 0x00038744
		[Token(Token = "0x600077A")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public JKEPBEHOFEI(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0003A560 File Offset: 0x00038760
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x8F1240", Offset = "0x8F0640", VA = "0x108F1240", Slot = "6")]
		private bool MoveNext()
		{
			int num = this.<>1__state;
			MainMechanics mainMechanics = this.<>4__this;
			if (num == 0)
			{
				this.<>1__state = (int)((ulong)4294967295L);
				Transform transform = GameObject.Find("Custards").transform;
				mainMechanics.custardPosParent = transform;
				this.<i>5__2 = (int)((ulong)0L);
			}
			if (num == 1)
			{
				int num2 = this.<i>5__2;
				this.<>1__state = (int)((ulong)4294967295L);
				if (num2 < mainMechanics.custardCount)
				{
					int childCount = mainMechanics.custardPosParent.childCount;
					int index = UnityEngine.Random.Range(0, childCount);
					Transform custardPosParent = mainMechanics.custardPosParent;
					Transform custardPrefab = mainMechanics.custardPrefab;
					float z = custardPosParent.GetChild(index).position.z;
					Quaternion identity = Quaternion.identity;
					UnityEngine.Object.Destroy(mainMechanics.custardPosParent.GetChild(index).gameObject);
					WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
					this.<>2__current = waitForEndOfFrame;
					this.<>1__state = (int)((ulong)1L);
					return true;
				}
			}
			throw new NullReferenceException();
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0003A654 File Offset: 0x00038854
		[Token(Token = "0x17000017")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x600077D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0003A668 File Offset: 0x00038868
		[Token(Token = "0x600077E")]
		[Address(RVA = "0x8F1470", Offset = "0x8F0870", VA = "0x108F1470", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (0600077E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void MainMechanics/JKEPBEHOFEI::System.Collections.IEnumerator.Reset()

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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0003A67C File Offset: 0x0003887C
		[Token(Token = "0x17000018")]
		object IEnumerator.Current
		{
			[Token(Token = "0x600077F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x040001D0 RID: 464
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D0")]
		private int <>1__state;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001D1")]
		private object <>2__current;

		// Token: 0x040001D2 RID: 466
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D2")]
		public MainMechanics <>4__this;

		// Token: 0x040001D3 RID: 467
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001D3")]
		private int <i>5__2;
	}

	// Token: 0x02000036 RID: 54
	[Token(Token = "0x2000036")]
	[CompilerGenerated]
	private sealed class KIFANPIJHKF
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x0003A690 File Offset: 0x00038890
		[Token(Token = "0x6000780")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public KIFANPIJHKF()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0003A6A4 File Offset: 0x000388A4
		[Token(Token = "0x6000781")]
		[Address(RVA = "0x8F14C0", Offset = "0x8F08C0", VA = "0x108F14C0")]
		internal void DOAGFNDKFNH()
		{
			LightReflectiveMirrorTransport lightReflectiveMirrorTransport = UnityEngine.Object.FindObjectOfType<LightReflectiveMirrorTransport>();
			int playerClientID = int.Parse(this.newPlayerText.name);
			lightReflectiveMirrorTransport.RequestKickPlayer(playerClientID);
		}

		// Token: 0x040001D4 RID: 468
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D4")]
		public Transform newPlayerText;
	}

	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000037")]
	[CompilerGenerated]
	private sealed class IFAGGCINAGH : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x0003A6D8 File Offset: 0x000388D8
		[Token(Token = "0x6000782")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public IFAGGCINAGH(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000783")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0003A6F4 File Offset: 0x000388F4
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x8F0E90", Offset = "0x8F0290", VA = "0x108F0E90", Slot = "6")]
		private bool MoveNext()
		{
			MainMechanics mainMechanics = this.<>4__this;
			this.<>1__state = (int)((ulong)4294967295L);
			this.<>1__state = (int)((ulong)4294967295L);
			this.<>1__state = (int)((ulong)4294967295L);
			mainMechanics.JHJENJMLIEG = true;
			AudioSource[] musicSources = mainMechanics.musicSources;
			int gaeomlocnjc = mainMechanics.GAEOMLOCNJC;
			if (gaeomlocnjc >= musicSources.Length)
			{
				throw new IndexOutOfRangeException();
			}
			float volume = musicSources[gaeomlocnjc].volume;
			AudioSource[] musicSources2 = mainMechanics.musicSources;
			int num = mainMechanics.GAEOMLOCNJC;
			if (num < musicSources2.Length)
			{
				AudioSource audioSource = musicSources2[num];
				float volume2 = audioSource.volume;
				float deltaTime = Time.deltaTime;
				audioSource.volume = (float)num;
				WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
				this.<>2__current = waitForEndOfFrame;
				this.<>1__state = (int)((ulong)1L);
				num++;
				float deltaTime2 = Time.deltaTime;
				WaitForEndOfFrame waitForEndOfFrame2 = new WaitForEndOfFrame();
				this.<>2__current = waitForEndOfFrame2;
				this.<>1__state = (int)((ulong)2L);
				throw new NullReferenceException();
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0003A820 File Offset: 0x00038A20
		[Token(Token = "0x17000019")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x6000785")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0003A834 File Offset: 0x00038A34
		[Token(Token = "0x6000786")]
		[Address(RVA = "0x8F11F0", Offset = "0x8F05F0", VA = "0x108F11F0", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (06000786)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void MainMechanics/IFAGGCINAGH::System.Collections.IEnumerator.Reset()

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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0003A848 File Offset: 0x00038A48
		[Token(Token = "0x1700001A")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000787")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x040001D5 RID: 469
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D5")]
		private int <>1__state;

		// Token: 0x040001D6 RID: 470
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001D6")]
		private object <>2__current;

		// Token: 0x040001D7 RID: 471
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D7")]
		public MainMechanics <>4__this;

		// Token: 0x040001D8 RID: 472
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001D8")]
		public AudioClip soundtrack;
	}
}
