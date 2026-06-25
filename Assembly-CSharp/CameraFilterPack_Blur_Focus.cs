using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000058 RID: 88
[Token(Token = "0x2000058")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26060", Offset = "0x25460")]
public class CameraFilterPack_Blur_Focus : MonoBehaviour
{
	// Token: 0x06000D64 RID: 3428 RVA: 0x00059AAC File Offset: 0x00057CAC
	[Token(Token = "0x6000D64")]
	[Address(RVA = "0xD56930", Offset = "0xD55D30", VA = "0x10D56930")]
	private Material AJIHAHCPJCD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-101L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x00059AF0 File Offset: 0x00057CF0
	[Token(Token = "0x6000D65")]
	[Address(RVA = "0xD5BD10", Offset = "0xD5B110", VA = "0x10D5BD10")]
	private void MFDOJGFNBMJ()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x00059B2C File Offset: 0x00057D2C
	[Token(Token = "0x6000D66")]
	[Address(RVA = "0xD58C80", Offset = "0xD58080", VA = "0x10D58C80")]
	private void GCGFJMNAEDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x00059B54 File Offset: 0x00057D54
	[Token(Token = "0x6000D67")]
	[Address(RVA = "0xD5ADD0", Offset = "0xD5A1D0", VA = "0x10D5ADD0")]
	private void JOPBMPGACEJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 696f)
		{
			this.FOIGFDCKBGP = 546f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.PDDBBFBENID();
		float centerX = this.CenterX;
		material2.SetFloat("Command RequestActorObject called on client.", 0f);
		Material material3 = this.OBIMIGNILLC();
		float centerY = this.CenterY;
		material3.SetFloat("System.Void Custard::RequestCollect()", 0f);
		float size = this._Size;
		this.GPJNNEFNCGO().SetFloat("Hidden/Post FX/FXAA", 0f);
		Material material4 = this.PDDBBFBENID();
		float eyes = this._Eyes;
		material4.SetFloat("Prefab Name: ", 0f);
		Material material5 = this.BLCLMGFNGPK();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.HCGAGDODPOF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x00059C74 File Offset: 0x00057E74
	[Token(Token = "0x6000D68")]
	[Address(RVA = "0xD5BD70", Offset = "0xD5B170", VA = "0x10D5BD70")]
	private void MKGFAHOOHFL()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_OverlayTex");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x00059CFC File Offset: 0x00057EFC
	[Token(Token = "0x6000D69")]
	[Address(RVA = "0xD59250", Offset = "0xD58650", VA = "0x10D59250")]
	private Material HECEOAFCMFD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-92L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x00059D40 File Offset: 0x00057F40
	[Token(Token = "0x6000D6A")]
	[Address(RVA = "0xD563A0", Offset = "0xD557A0", VA = "0x10D563A0")]
	private void ADFODOMFHHF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x00059D68 File Offset: 0x00057F68
	[Token(Token = "0x6000D6B")]
	[Address(RVA = "0xD5B4C0", Offset = "0xD5A8C0", VA = "0x10D5B4C0")]
	private Material KMCIGFCMBBI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x00059DAC File Offset: 0x00057FAC
	[Token(Token = "0x6000D6C")]
	[Address(RVA = "0xD59C70", Offset = "0xD59070", VA = "0x10D59C70")]
	private void IEFKKIHOHOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x00059DD4 File Offset: 0x00057FD4
	[Token(Token = "0x6000D6D")]
	[Address(RVA = "0xD583B0", Offset = "0xD577B0", VA = "0x10D583B0")]
	private void EKAMKAPKDCH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 920f)
		{
			this.FOIGFDCKBGP = 1995f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/TV_VHS", 0f);
		Material material2 = this.JACDJIOOLOD();
		float centerX = this.CenterX;
		material2.SetFloat("[ACTOR]", 0f);
		Material material3 = this.GJLMAMHDLEB();
		float centerY = this.CenterY;
		material3.SetFloat("|", 0f);
		float size = this._Size;
		this.OBIMIGNILLC().SetFloat("_Transparency", 0f);
		Material material4 = this.HECEOAFCMFD();
		float eyes = this._Eyes;
		material4.SetFloat("PlayerData", 0f);
		Material material5 = this.BHAINLHOABL();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DMLBJCMHPNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x00059EF4 File Offset: 0x000580F4
	[Token(Token = "0x6000D6E")]
	[Address(RVA = "0xD592F0", Offset = "0xD586F0", VA = "0x10D592F0")]
	private Material HHDHHLGCGKE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)36L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x00059F38 File Offset: 0x00058138
	[Token(Token = "0x6000D6F")]
	[Address(RVA = "0xD5A6B0", Offset = "0xD59AB0", VA = "0x10D5A6B0")]
	private void JCLDPOFBBDK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x00059F60 File Offset: 0x00058160
	[Token(Token = "0x6000D70")]
	[Address(RVA = "0xD5DBE0", Offset = "0xD5CFE0", VA = "0x10D5DBE0")]
	private void PGJICNJFLIP()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("OnMouseDown");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x00059FE8 File Offset: 0x000581E8
	[Token(Token = "0x6000D71")]
	[Address(RVA = "0xD56340", Offset = "0xD55740", VA = "0x10D56340")]
	private void ACFBIIDPHAC()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0005A024 File Offset: 0x00058224
	[Token(Token = "0x6000D72")]
	[Address(RVA = "0xD5D420", Offset = "0xD5C820", VA = "0x10D5D420")]
	private void OPOLNGKIFEN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 557f)
		{
			this.FOIGFDCKBGP = 1270f;
		}
		Material material = this.KMCIGFCMBBI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_USE_VC_INTERSECTION", 0f);
		Material material2 = this.MACFIBPLJKN();
		float centerX = this.CenterX;
		material2.SetFloat("CameraFilterPack_Blizzard1", 0f);
		Material material3 = this.HHDHHLGCGKE();
		float centerY = this.CenterY;
		material3.SetFloat("[AmplifyOcclusion] Deferred Method requires a Deferred Shading path. Switching to Post Effect Method.", 0f);
		float size = this._Size;
		this.KODNIEAKHEN().SetFloat("9", 0f);
		Material material4 = this.EBCDKJKOLNL();
		float eyes = this._Eyes;
		material4.SetFloat("CameraFilterPack/Oculus_NightVision1", 0f);
		Material material5 = this.PDDBBFBENID();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0005A144 File Offset: 0x00058344
	[Token(Token = "0x6000D73")]
	[Address(RVA = "0xD59390", Offset = "0xD58790", VA = "0x10D59390")]
	private void HIEJBBLEKPI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x0005A16C File Offset: 0x0005836C
	[Token(Token = "0x6000D74")]
	[Address(RVA = "0xD5D2E0", Offset = "0xD5C6E0", VA = "0x10D5D2E0")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0005A1B8 File Offset: 0x000583B8
	[Token(Token = "0x6000D75")]
	[Address(RVA = "0xD5C870", Offset = "0xD5BC70", VA = "0x10D5C870")]
	private void NODAFNIHHCO()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x0005A1F4 File Offset: 0x000583F4
	[Token(Token = "0x6000D76")]
	[Address(RVA = "0xD5E2A0", Offset = "0xD5D6A0", VA = "0x10D5E2A0")]
	private void Start()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("CameraFilterPack/Blur_Focus");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0005A27C File Offset: 0x0005847C
	[Token(Token = "0x6000D77")]
	[Address(RVA = "0xD56220", Offset = "0xD55620", VA = "0x10D56220")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0005A2A4 File Offset: 0x000584A4
	[Token(Token = "0x6000D78")]
	[Address(RVA = "0xD568D0", Offset = "0xD55CD0", VA = "0x10D568D0")]
	private void AJANNLEELEJ()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0005A2E0 File Offset: 0x000584E0
	[Token(Token = "0x6000D79")]
	[Address(RVA = "0xD5DA70", Offset = "0xD5CE70", VA = "0x10D5DA70")]
	private void OnValidate()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0005A31C File Offset: 0x0005851C
	[Token(Token = "0x6000D7A")]
	[Address(RVA = "0xD58B90", Offset = "0xD57F90", VA = "0x10D58B90")]
	private void FPIEJLMBANE()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0005A358 File Offset: 0x00058558
	[Token(Token = "0x6000D7B")]
	[Address(RVA = "0xD5CED0", Offset = "0xD5C2D0", VA = "0x10D5CED0")]
	private void OKPHPEPDCHI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 490f)
		{
			this.FOIGFDCKBGP = 381f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("ShadowDistance", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float centerX = this.CenterX;
		material2.SetFloat("", 0f);
		Material material3 = this.GJLMAMHDLEB();
		float centerY = this.CenterY;
		material3.SetFloat("o", 0f);
		float size = this._Size;
		this.KMCIGFCMBBI().SetFloat("Open World", 0f);
		Material material4 = this.BLCLMGFNGPK();
		float eyes = this._Eyes;
		material4.SetFloat("FurColorG", 0f);
		Material material5 = this.CBCJCHFHHFC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0005A478 File Offset: 0x00058678
	[Token(Token = "0x6000D7C")]
	[Address(RVA = "0xD59D90", Offset = "0xD59190", VA = "0x10D59D90")]
	private void IHPCENDNNAN()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("Pause");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0005A500 File Offset: 0x00058700
	[Token(Token = "0x6000D7D")]
	[Address(RVA = "0xD58D10", Offset = "0xD58110", VA = "0x10D58D10")]
	private void GEKJMKPBKJF()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000D7E RID: 3454 RVA: 0x0005A54C File Offset: 0x0005874C
	[Token(Token = "0x6000D7E")]
	[Address(RVA = "0xD58690", Offset = "0xD57A90", VA = "0x10D58690")]
	private void EKPOFOAFBIC()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_Noise");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x0005A5D4 File Offset: 0x000587D4
	[Token(Token = "0x6000D7F")]
	[Address(RVA = "0xD5AA00", Offset = "0xD59E00", VA = "0x10D5AA00")]
	private void JJIPDNKHHMO()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0005A610 File Offset: 0x00058810
	[Token(Token = "0x6000D80")]
	[Address(RVA = "0xD58F10", Offset = "0xD58310", VA = "0x10D58F10")]
	private void GLLIIGFPLBH()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_ENABLE_SHADOWS");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0005A698 File Offset: 0x00058898
	[Token(Token = "0x6000D81")]
	[Address(RVA = "0xD5C2A0", Offset = "0xD5B6A0", VA = "0x10D5C2A0")]
	private void NBCNOAGEIKJ()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("x");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0005A720 File Offset: 0x00058920
	[Token(Token = "0x6000D82")]
	[Address(RVA = "0xD57220", Offset = "0xD56620", VA = "0x10D57220")]
	private Material CBCJCHFHHFC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)123L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0005A764 File Offset: 0x00058964
	[Token(Token = "0x6000D83")]
	[Address(RVA = "0xD5A740", Offset = "0xD59B40", VA = "0x10D5A740")]
	private void JDJOBPNCFJO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0005A78C File Offset: 0x0005898C
	[Token(Token = "0x6000D84")]
	[Address(RVA = "0xD598F0", Offset = "0xD58CF0", VA = "0x10D598F0")]
	private void IBEIPGOMMJP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1634f)
		{
			this.FOIGFDCKBGP = 386f;
		}
		Material material = this.MACFIBPLJKN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("NEWSID", 0f);
		Material material2 = this.GJLMAMHDLEB();
		float centerX = this.CenterX;
		material2.SetFloat("e", 0f);
		Material material3 = this.OBIMIGNILLC();
		float centerY = this.CenterY;
		material3.SetFloat("[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!", 0f);
		float size = this._Size;
		this.OEMDDGOBCNA().SetFloat("Menu", 0f);
		Material material4 = this.KMFMAPAGLHB();
		float eyes = this._Eyes;
		material4.SetFloat("_FoamSpeed", 0f);
		Material material5 = this.OBPDBMOIIIN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MACFIBPLJKN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0005A8AC File Offset: 0x00058AAC
	[Token(Token = "0x6000D85")]
	[Address(RVA = "0xD5A580", Offset = "0xD59980", VA = "0x10D5A580")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("RPC SyncAttack called on server.");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0005A934 File Offset: 0x00058B34
	[Token(Token = "0x6000D86")]
	[Address(RVA = "0xD59890", Offset = "0xD58C90", VA = "0x10D59890")]
	private void IAAALCOOKOP()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0005A970 File Offset: 0x00058B70
	[Token(Token = "0x1700002B")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000D87")]
		[Address(RVA = "0xD5A960", Offset = "0xD59D60", VA = "0x10D5A960")]
		get
		{
			Material lgoamfknnbf = this.LGOAMFKNNBF;
			bool flag;
			if (flag)
			{
				Material material = new Material(this.SCShader);
				this.LGOAMFKNNBF = material;
				material.hideFlags = (HideFlags)((ulong)61L);
			}
			return this.LGOAMFKNNBF;
		}
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0005A9B4 File Offset: 0x00058BB4
	[Token(Token = "0x6000D88")]
	[Address(RVA = "0xD5A900", Offset = "0xD59D00", VA = "0x10D5A900")]
	private void JGHFHPMIDFI()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0005A9F0 File Offset: 0x00058BF0
	[Token(Token = "0x6000D89")]
	[Address(RVA = "0xD5B0B0", Offset = "0xD5A4B0", VA = "0x10D5B0B0")]
	private void KCBKDIILGLJ()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("HideSpeechBubbles");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x0005AA78 File Offset: 0x00058C78
	[Token(Token = "0x6000D8A")]
	[Address(RVA = "0xD56560", Offset = "0xD55960", VA = "0x10D56560")]
	private void AEKIKCCFKOB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0005AAA0 File Offset: 0x00058CA0
	[Token(Token = "0x6000D8B")]
	[Address(RVA = "0xD5A4E0", Offset = "0xD598E0", VA = "0x10D5A4E0")]
	private Material JACDJIOOLOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-122L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0005AAE4 File Offset: 0x00058CE4
	[Token(Token = "0x6000D8C")]
	[Address(RVA = "0xD58280", Offset = "0xD57680", VA = "0x10D58280")]
	private Material EBCDKJKOLNL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)9L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x0005AB28 File Offset: 0x00058D28
	[Token(Token = "0x6000D8D")]
	[Address(RVA = "0xD5B9F0", Offset = "0xD5ADF0", VA = "0x10D5B9F0")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x0005AB50 File Offset: 0x00058D50
	[Token(Token = "0x6000D8E")]
	[Address(RVA = "0xD590A0", Offset = "0xD584A0", VA = "0x10D590A0")]
	private Material GPJNNEFNCGO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)125L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0005AB94 File Offset: 0x00058D94
	[Token(Token = "0x6000D8F")]
	[Address(RVA = "0xD5E3D0", Offset = "0xD5D7D0", VA = "0x10D5E3D0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0005ABE0 File Offset: 0x00058DE0
	[Token(Token = "0x6000D90")]
	[Address(RVA = "0xD5C500", Offset = "0xD5B900", VA = "0x10D5C500")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0005AC08 File Offset: 0x00058E08
	[Token(Token = "0x6000D91")]
	[Address(RVA = "0xD5B1E0", Offset = "0xD5A5E0", VA = "0x10D5B1E0")]
	private void KEPPDHHJOFN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1123f)
		{
			this.FOIGFDCKBGP = 1956f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("NetworkManager", 0f);
		Material material2 = this.BEMIAJGFDMJ();
		float centerX = this.CenterX;
		material2.SetFloat("Player", 0f);
		Material material3 = this.BLCLMGFNGPK();
		float centerY = this.CenterY;
		material3.SetFloat("RPC SyncAttack called on server.", 0f);
		float size = this._Size;
		this.CBCJCHFHHFC().SetFloat("3", 0f);
		Material material4 = this.CBCJCHFHHFC();
		float eyes = this._Eyes;
		material4.SetFloat("Chat", 0f);
		Material material5 = this.EBCDKJKOLNL();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0005AD28 File Offset: 0x00058F28
	[Token(Token = "0x6000D92")]
	[Address(RVA = "0xD572C0", Offset = "0xD566C0", VA = "0x10D572C0")]
	private void CFDPBAEBDNO()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0005AD74 File Offset: 0x00058F74
	[Token(Token = "0x6000D93")]
	[Address(RVA = "0xD5A7D0", Offset = "0xD59BD0", VA = "0x10D5A7D0")]
	private void JFHOBFAKFAF()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_Blue_R");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0005ADFC File Offset: 0x00058FFC
	[Token(Token = "0x6000D94")]
	[Address(RVA = "0xD5AD40", Offset = "0xD5A140", VA = "0x10D5AD40")]
	private void JNDLHEDHFLN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0005AE24 File Offset: 0x00059024
	[Token(Token = "0x6000D95")]
	[Address(RVA = "0xD562B0", Offset = "0xD556B0", VA = "0x10D562B0")]
	private void ABFNDADBOPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0005AE4C File Offset: 0x0005904C
	[Token(Token = "0x6000D96")]
	[Address(RVA = "0xD587C0", Offset = "0xD57BC0", VA = "0x10D587C0")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0005AE74 File Offset: 0x00059074
	[Token(Token = "0x6000D97")]
	[Address(RVA = "0xD5CAB0", Offset = "0xD5BEB0", VA = "0x10D5CAB0")]
	private void OHANNEHCCGJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1073f)
		{
			this.FOIGFDCKBGP = 184f;
		}
		Material material = this.EBCDKJKOLNL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TIME IS UP", 0f);
		Material material2 = this.EBCDKJKOLNL();
		float centerX = this.CenterX;
		material2.SetFloat("*", 0f);
		Material material3 = this.OBPDBMOIIIN();
		float centerY = this.CenterY;
		material3.SetFloat("Menu", 0f);
		float size = this._Size;
		this.BLCLMGFNGPK().SetFloat("o", 0f);
		Material material4 = this.OEMDDGOBCNA();
		float eyes = this._Eyes;
		material4.SetFloat("NetworkManager", 0f);
		Material material5 = this.JACDJIOOLOD();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BHAINLHOABL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0005AF94 File Offset: 0x00059194
	[Token(Token = "0x6000D98")]
	[Address(RVA = "0xD56B80", Offset = "0xD55F80", VA = "0x10D56B80")]
	private void BIDMALEOECC()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0005AFD0 File Offset: 0x000591D0
	[Token(Token = "0x6000D99")]
	[Address(RVA = "0xD5BA80", Offset = "0xD5AE80", VA = "0x10D5BA80")]
	private void LKICKCEDLPI()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("RoomText");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x0005B058 File Offset: 0x00059258
	[Token(Token = "0x6000D9A")]
	[Address(RVA = "0xD58B30", Offset = "0xD57F30", VA = "0x10D58B30")]
	private void FKCLBDCIMPL()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0005B094 File Offset: 0x00059294
	[Token(Token = "0x6000D9B")]
	[Address(RVA = "0xD569D0", Offset = "0xD55DD0", VA = "0x10D569D0")]
	private void ANDHEAEGCAL()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x0005B0E0 File Offset: 0x000592E0
	[Token(Token = "0x6000D9C")]
	[Address(RVA = "0xD56BE0", Offset = "0xD55FE0", VA = "0x10D56BE0")]
	private void BJMHGDOIOIB()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0005B168 File Offset: 0x00059368
	[Token(Token = "0x6000D9D")]
	[Address(RVA = "0xD57AF0", Offset = "0xD56EF0", VA = "0x10D57AF0")]
	private void DGHPBKPHBPA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1073f)
		{
			this.FOIGFDCKBGP = 1441f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BloomDepthTreshold", 0f);
		Material material2 = this.AJIHAHCPJCD();
		float centerX = this.CenterX;
		material2.SetFloat("CameraFilterPack/Colors_Brightness", 0f);
		Material material3 = this.HHDHHLGCGKE();
		float centerY = this.CenterY;
		material3.SetFloat("Custom...", 0f);
		float size = this._Size;
		this.BEMIAJGFDMJ().SetFloat("Hidden/Amplify Occlusion/Blur", 0f);
		Material material4 = this.BLCLMGFNGPK();
		float eyes = this._Eyes;
		material4.SetFloat("Internal Curves Texture", 0f);
		Material material5 = this.KODNIEAKHEN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.KODNIEAKHEN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0005B288 File Offset: 0x00059488
	[Token(Token = "0x6000D9E")]
	[Address(RVA = "0xD57FA0", Offset = "0xD573A0", VA = "0x10D57FA0")]
	private void DNHDJANFEAA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 963f)
		{
			this.FOIGFDCKBGP = 1111f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Custom...", 0f);
		Material material2 = this.PDDBBFBENID();
		float centerX = this.CenterX;
		material2.SetFloat("PlayerName", 0f);
		Material material3 = this.OBIMIGNILLC();
		float centerY = this.CenterY;
		material3.SetFloat("Custard Amount: ", 0f);
		float size = this._Size;
		this.PDDBBFBENID().SetFloat("Command RequestActorID called on client.", 0f);
		Material material4 = this.GPJNNEFNCGO();
		float eyes = this._Eyes;
		material4.SetFloat("_Green_R", 0f);
		Material material5 = this.BHAINLHOABL();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MACFIBPLJKN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0005B3A8 File Offset: 0x000595A8
	[Token(Token = "0x6000D9F")]
	[Address(RVA = "0xD5C8D0", Offset = "0xD5BCD0", VA = "0x10D5C8D0")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-98L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0005B3EC File Offset: 0x000595EC
	[Token(Token = "0x6000DA0")]
	[Address(RVA = "0xD59040", Offset = "0xD58440", VA = "0x10D59040")]
	private void GPCBILPGJLC()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x0005B428 File Offset: 0x00059628
	[Token(Token = "0x6000DA1")]
	[Address(RVA = "0xD5C590", Offset = "0xD5B990", VA = "0x10D5C590")]
	private void NHEEAIEICBM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 352f)
		{
			this.FOIGFDCKBGP = 1328f;
		}
		Material material = this.IEBBKMIJBOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TOP HAT", 0f);
		Material material2 = this.DMLBJCMHPNL();
		float centerX = this.CenterX;
		material2.SetFloat("_Value3", 0f);
		Material material3 = this.PDDBBFBENID();
		float centerY = this.CenterY;
		material3.SetFloat("System.Void Actor::RequestForcedPosition(UnityEngine.Vector3)", 0f);
		float size = this._Size;
		this.HECEOAFCMFD().SetFloat("_Transparency", 0f);
		Material material4 = this.MACFIBPLJKN();
		float eyes = this._Eyes;
		material4.SetFloat("STARTLOCATION", 0f);
		Material material5 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BEMIAJGFDMJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x0005B548 File Offset: 0x00059748
	[Token(Token = "0x6000DA2")]
	[Address(RVA = "0xD5BCB0", Offset = "0xD5B0B0", VA = "0x10D5BCB0")]
	private void MDCJFEPBGBE()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0005B584 File Offset: 0x00059784
	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0xD5BFC0", Offset = "0xD5B3C0", VA = "0x10D5BFC0")]
	private void NACJKFOGNLB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1111f)
		{
			this.FOIGFDCKBGP = 1550f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.BEMIAJGFDMJ();
		float centerX = this.CenterX;
		material2.SetFloat("_Value4", 0f);
		Material material3 = this.KMFMAPAGLHB();
		float centerY = this.CenterY;
		material3.SetFloat("Stopped Server!", 0f);
		float size = this._Size;
		this.GJLMAMHDLEB().SetFloat("TargetRPC SendActor called on server.", 0f);
		Material material4 = this.JACDJIOOLOD();
		float eyes = this._Eyes;
		material4.SetFloat("_LUTTex", 0f);
		Material material5 = this.OEMDDGOBCNA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.JACDJIOOLOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x0005B6A4 File Offset: 0x000598A4
	[Token(Token = "0x6000DA4")]
	[Address(RVA = "0xD57810", Offset = "0xD56C10", VA = "0x10D57810")]
	private void CNDNOJHMFMJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1157f)
		{
			this.FOIGFDCKBGP = 362f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("(Missing)", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float centerX = this.CenterX;
		material2.SetFloat("TOP HAT", 0f);
		Material material3 = this.JACDJIOOLOD();
		float centerY = this.CenterY;
		material3.SetFloat("CameraFilterPack/Blur_Blurry", 0f);
		float size = this._Size;
		this.JACDJIOOLOD().SetFloat("_Bloom", 0f);
		Material material4 = this.CBCJCHFHHFC();
		float eyes = this._Eyes;
		material4.SetFloat("Open World", 0f);
		Material material5 = this.GJLMAMHDLEB();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BEMIAJGFDMJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x0005B7C4 File Offset: 0x000599C4
	[Token(Token = "0x6000DA5")]
	[Address(RVA = "0xD56430", Offset = "0xD55830", VA = "0x10D56430")]
	private void ADLCPNGOOKI()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("BEAUTIFY_BLOOM_USE_DEPTH");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x0005B84C File Offset: 0x00059A4C
	[Token(Token = "0x6000DA6")]
	[Address(RVA = "0xD5DD10", Offset = "0xD5D110", VA = "0x10D5DD10")]
	private void PHBOOLCMPBH()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x0005B888 File Offset: 0x00059A88
	[Token(Token = "0x6000DA7")]
	[Address(RVA = "0xD5D700", Offset = "0xD5CB00", VA = "0x10D5D700")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x0005B8B0 File Offset: 0x00059AB0
	[Token(Token = "0x6000DA8")]
	[Address(RVA = "0xD56AE0", Offset = "0xD55EE0", VA = "0x10D56AE0")]
	private Material BHAINLHOABL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)7L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0005B8F0 File Offset: 0x00059AF0
	[Token(Token = "0x6000DA9")]
	[Address(RVA = "0xD5BC10", Offset = "0xD5B010", VA = "0x10D5BC10")]
	private Material MACFIBPLJKN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-95L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x0005B934 File Offset: 0x00059B34
	[Token(Token = "0x6000DAA")]
	[Address(RVA = "0xD58BF0", Offset = "0xD57FF0", VA = "0x10D58BF0")]
	private void GAODEPHLGBI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x0005B95C File Offset: 0x00059B5C
	[Token(Token = "0x6000DAB")]
	[Address(RVA = "0xD5A3B0", Offset = "0xD597B0", VA = "0x10D5A3B0")]
	private void IODGDFJGDJA()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("Menu");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x0005B9E4 File Offset: 0x00059BE4
	[Token(Token = "0x6000DAC")]
	[Address(RVA = "0xD571C0", Offset = "0xD565C0", VA = "0x10D571C0")]
	private void BNLENHJAHBD()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x0005BA20 File Offset: 0x00059C20
	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0xD5D1B0", Offset = "0xD5C5B0", VA = "0x10D5D1B0")]
	private void OLBOLKOILIL()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("FOG_LINEAR");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x0005BAA8 File Offset: 0x00059CA8
	[Token(Token = "0x6000DAE")]
	[Address(RVA = "0xD57330", Offset = "0xD56730", VA = "0x10D57330")]
	private void CGKEJKFEOAL()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0005BAF4 File Offset: 0x00059CF4
	[Token(Token = "0x6000DAF")]
	[Address(RVA = "0xD5B560", Offset = "0xD5A960", VA = "0x10D5B560")]
	private Material KMFMAPAGLHB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)17L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x0005BB38 File Offset: 0x00059D38
	[Token(Token = "0x6000DB0")]
	[Address(RVA = "0xD59420", Offset = "0xD58820", VA = "0x10D59420")]
	private void HMOKFNPHNBP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1845f)
		{
			this.FOIGFDCKBGP = 594f;
		}
		Material material = this.MACFIBPLJKN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command RequestMovement called on client.", 0f);
		Material material2 = this.PDDBBFBENID();
		float centerX = this.CenterX;
		material2.SetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", 0f);
		Material material3 = this.GGAPELFPMPD;
		float centerY = this.CenterY;
		material3.SetFloat("CameraFilterPack/FX_Glitch1", 0f);
		float size = this._Size;
		this.HCGAGDODPOF().SetFloat("Requesting Actor ID, waiting response...", 0f);
		Material material4 = this.GPJNNEFNCGO();
		float eyes = this._Eyes;
		material4.SetFloat("HideSpeechBubbles", 0f);
		Material material5 = this.KMCIGFCMBBI();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.KMFMAPAGLHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x0005BC58 File Offset: 0x00059E58
	[Token(Token = "0x6000DB1")]
	[Address(RVA = "0xD58DE0", Offset = "0xD581E0", VA = "0x10D58DE0")]
	private Material GJLMAMHDLEB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)73L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0005BC9C File Offset: 0x00059E9C
	[Token(Token = "0x6000DB2")]
	[Address(RVA = "0xD5E180", Offset = "0xD5D580", VA = "0x10D5E180")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0005BCC4 File Offset: 0x00059EC4
	[Token(Token = "0x6000DB3")]
	[Address(RVA = "0xD5DD70", Offset = "0xD5D170", VA = "0x10D5DD70")]
	private void PJFNIHOCCLO()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_AO_Target_TexelSize");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x0005BD4C File Offset: 0x00059F4C
	[Token(Token = "0x6000DB4")]
	[Address(RVA = "0xD5CA10", Offset = "0xD5BE10", VA = "0x10D5CA10")]
	private Material OEMDDGOBCNA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x0005BD90 File Offset: 0x00059F90
	[Token(Token = "0x6000DB5")]
	[Address(RVA = "0xD59F30", Offset = "0xD59330", VA = "0x10D59F30")]
	private void IKNFBKPPKAI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 527f)
		{
			this.FOIGFDCKBGP = 233f;
		}
		Material material = this.BHAINLHOABL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.BLCLMGFNGPK();
		float centerX = this.CenterX;
		material2.SetFloat("FactoryTempTexture", 0f);
		Material material3 = this.BHAINLHOABL();
		float centerY = this.CenterY;
		material3.SetFloat("_FoamSpeed", 0f);
		float size = this._Size;
		this.IEBBKMIJBOA().SetFloat("|", 0f);
		Material material4 = this.HCGAGDODPOF();
		float eyes = this._Eyes;
		material4.SetFloat("Prefab Name: ", 0f);
		Material material5 = this.BHAINLHOABL();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.KMFMAPAGLHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0005BEB0 File Offset: 0x0005A0B0
	[Token(Token = "0x6000DB6")]
	[Address(RVA = "0xD56A40", Offset = "0xD55E40", VA = "0x10D56A40")]
	private Material BEMIAJGFDMJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-71L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0005BEF4 File Offset: 0x0005A0F4
	[Token(Token = "0x6000DB7")]
	[Address(RVA = "0xD56DB0", Offset = "0xD561B0", VA = "0x10D56DB0")]
	private void BMEHBMBDGKH()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x0005BF7C File Offset: 0x0005A17C
	[Token(Token = "0x6000DB8")]
	[Address(RVA = "0xD5B6A0", Offset = "0xD5AAA0", VA = "0x10D5B6A0")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x0005BFA4 File Offset: 0x0005A1A4
	[Token(Token = "0x6000DB9")]
	[Address(RVA = "0xD59BD0", Offset = "0xD58FD0", VA = "0x10D59BD0")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)38L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x0005BFE8 File Offset: 0x0005A1E8
	[Token(Token = "0x6000DBA")]
	[Address(RVA = "0xD5B8C0", Offset = "0xD5ACC0", VA = "0x10D5B8C0")]
	private void LDDKEIMBPDL()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DBB RID: 3515 RVA: 0x0005C034 File Offset: 0x0005A234
	[Token(Token = "0x6000DBB")]
	[Address(RVA = "0xD57780", Offset = "0xD56B80", VA = "0x10D57780")]
	private void CKGEJLJMCCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x0005C05C File Offset: 0x0005A25C
	[Token(Token = "0x6000DBC")]
	[Address(RVA = "0xD5E440", Offset = "0xD5D840", VA = "0x10D5E440")]
	public CameraFilterPack_Blur_Focus()
	{
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x0005C08C File Offset: 0x0005A28C
	[Token(Token = "0x6000DBD")]
	[Address(RVA = "0xD5A340", Offset = "0xD59740", VA = "0x10D5A340")]
	private void IOCMBFKBCCM()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0005C0D8 File Offset: 0x0005A2D8
	[Token(Token = "0x6000DBE")]
	[Address(RVA = "0xD57410", Offset = "0xD56810", VA = "0x10D57410")]
	private void CHIGAANHBLA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1307f)
		{
			this.FOIGFDCKBGP = 1755f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("MapNameText", 0f);
		Material material2 = this.AJIHAHCPJCD();
		float centerX = this.CenterX;
		material2.SetFloat("HAT", 0f);
		Material material3 = this.HECEOAFCMFD();
		float centerY = this.CenterY;
		material3.SetFloat("4-6", 0f);
		float size = this._Size;
		this.BLCLMGFNGPK().SetFloat("_BlendDst", 0f);
		Material material4 = this.CBCJCHFHHFC();
		float eyes = this._Eyes;
		material4.SetFloat("HAT", 0f);
		Material material5 = this.GPJNNEFNCGO();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.EBCDKJKOLNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0005C1F8 File Offset: 0x0005A3F8
	[Token(Token = "0x6000DBF")]
	[Address(RVA = "0xD5D350", Offset = "0xD5C750", VA = "0x10D5D350")]
	private void OODCGKBLDGM()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x0005C234 File Offset: 0x0005A434
	[Token(Token = "0x6000DC0")]
	[Address(RVA = "0xD565F0", Offset = "0xD559F0", VA = "0x10D565F0")]
	private void AGHLDCDBFJN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 434f)
		{
			this.FOIGFDCKBGP = 1151f;
		}
		Material material = this.KMCIGFCMBBI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Canvas/TriggerZoneText", 0f);
		Material material2 = this.DMLBJCMHPNL();
		float centerX = this.CenterX;
		material2.SetFloat("Username", 0f);
		Material material3 = this.GJLMAMHDLEB();
		float centerY = this.CenterY;
		material3.SetFloat("Command ToggleSandboxAccessForOthers called on client.", 0f);
		float size = this._Size;
		this.KMCIGFCMBBI().SetFloat("_UseIntersectionFoam", 0f);
		Material material4 = this.AJIHAHCPJCD();
		float eyes = this._Eyes;
		material4.SetFloat("", 0f);
		Material material5 = this.PDDBBFBENID();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x0005C354 File Offset: 0x0005A554
	[Token(Token = "0x6000DC1")]
	[Address(RVA = "0xD591E0", Offset = "0xD585E0", VA = "0x10D591E0")]
	private void HCNAMBEKLPJ()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x0005C3A0 File Offset: 0x0005A5A0
	[Token(Token = "0x6000DC2")]
	[Address(RVA = "0xD58E80", Offset = "0xD58280", VA = "0x10D58E80")]
	private void GLFNGEBHBFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x0005C3C8 File Offset: 0x0005A5C8
	[Token(Token = "0x6000DC3")]
	[Address(RVA = "0xD5BF30", Offset = "0xD5B330", VA = "0x10D5BF30")]
	private void MPJHJOFDAII()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0005C3F0 File Offset: 0x0005A5F0
	[Token(Token = "0x6000DC4")]
	[Address(RVA = "0xD5C3D0", Offset = "0xD5B7D0", VA = "0x10D5C3D0")]
	private void NCOFDHOMKBN()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("_Blood");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x0005C478 File Offset: 0x0005A678
	[Token(Token = "0x6000DC5")]
	[Address(RVA = "0xD5AA60", Offset = "0xD59E60", VA = "0x10D5AA60")]
	private void JJOHJCFLEGG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 626f)
		{
			this.FOIGFDCKBGP = 1696f;
		}
		Material material = this.OEMDDGOBCNA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[ACTOR]", 0f);
		Material material2 = this.JACDJIOOLOD();
		float centerX = this.CenterX;
		material2.SetFloat("", 0f);
		Material material3 = this.OEMDDGOBCNA();
		float centerY = this.CenterY;
		material3.SetFloat("MILITARY", 0f);
		float size = this._Size;
		this.DMLBJCMHPNL().SetFloat("RenderType", 0f);
		Material material4 = this.BLCLMGFNGPK();
		float eyes = this._Eyes;
		material4.SetFloat("_BlurScale", 0f);
		Material material5 = this.HHDHHLGCGKE();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.KODNIEAKHEN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0005C598 File Offset: 0x0005A798
	[Token(Token = "0x6000DC6")]
	[Address(RVA = "0xD59140", Offset = "0xD58540", VA = "0x10D59140")]
	private Material HCGAGDODPOF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-12L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0005C5DC File Offset: 0x0005A7DC
	[Token(Token = "0x6000DC7")]
	[Address(RVA = "0xD576F0", Offset = "0xD56AF0", VA = "0x10D576F0")]
	private void CHOPLLDDKKL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0005C604 File Offset: 0x0005A804
	[Token(Token = "0x6000DC8")]
	[Address(RVA = "0xD58D80", Offset = "0xD58180", VA = "0x10D58D80")]
	private void GGMFMMKKBPF()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x0005C640 File Offset: 0x0005A840
	[Token(Token = "0x6000DC9")]
	[Address(RVA = "0xD57E70", Offset = "0xD57270", VA = "0x10D57E70")]
	private void DNEIHBEMOBF()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("profanity-blacklist");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0005C6C8 File Offset: 0x0005A8C8
	[Token(Token = "0x6000DCA")]
	[Address(RVA = "0xD560F0", Offset = "0xD554F0", VA = "0x10D560F0")]
	private void AAGBMECLONA()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("Custard");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0005C750 File Offset: 0x0005A950
	[Token(Token = "0x6000DCB")]
	[Address(RVA = "0xD56D10", Offset = "0xD56110", VA = "0x10D56D10")]
	private Material BLCLMGFNGPK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)60L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0005C794 File Offset: 0x0005A994
	[Token(Token = "0x6000DCC")]
	[Address(RVA = "0xD5B730", Offset = "0xD5AB30", VA = "0x10D5B730")]
	private void LBGJKBAKNJL()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0005C81C File Offset: 0x0005AA1C
	[Token(Token = "0x6000DCD")]
	[Address(RVA = "0xD58320", Offset = "0xD57720", VA = "0x10D58320")]
	private void EFMJLBFIHEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0005C844 File Offset: 0x0005AA44
	[Token(Token = "0x6000DCE")]
	[Address(RVA = "0xD5E210", Offset = "0xD5D610", VA = "0x10D5E210")]
	private void PPPLNJCEDBM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0005C86C File Offset: 0x0005AA6C
	[Token(Token = "0x6000DCF")]
	[Address(RVA = "0xD5BBB0", Offset = "0xD5AFB0", VA = "0x10D5BBB0")]
	private void LLDLNPHMCKG()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0005C8A8 File Offset: 0x0005AAA8
	[Token(Token = "0x6000DD0")]
	[Address(RVA = "0xD59EC0", Offset = "0xD592C0", VA = "0x10D59EC0")]
	private void IKHEMDFOIHB()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0005C8F4 File Offset: 0x0005AAF4
	[Token(Token = "0x6000DD1")]
	[Address(RVA = "0xD57DD0", Offset = "0xD571D0", VA = "0x10D57DD0")]
	private Material DMLBJCMHPNL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-34L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0005C938 File Offset: 0x0005AB38
	[Token(Token = "0x6000DD2")]
	[Address(RVA = "0xD5B860", Offset = "0xD5AC60", VA = "0x10D5B860")]
	private void LCGMALIAGKM()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x0005C974 File Offset: 0x0005AB74
	[Token(Token = "0x6000DD3")]
	[Address(RVA = "0xD5B930", Offset = "0xD5AD30", VA = "0x10D5B930")]
	private void LHFNEFGNHIH()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x0005C9B0 File Offset: 0x0005ABB0
	[Token(Token = "0x6000DD4")]
	[Address(RVA = "0xD5DAD0", Offset = "0xD5CED0", VA = "0x10D5DAD0")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-114L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0005C9F4 File Offset: 0x0005ABF4
	[Token(Token = "0x6000DD5")]
	[Address(RVA = "0xD59D00", Offset = "0xD59100", VA = "0x10D59D00")]
	private void IFFGPKEJMKO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0005CA1C File Offset: 0x0005AC1C
	[Token(Token = "0x6000DD6")]
	[Address(RVA = "0xD59700", Offset = "0xD58B00", VA = "0x10D59700")]
	private void HNCMOFPKNPO()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("AO 3 - ApplyDeferred");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)0L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x0005CAA4 File Offset: 0x0005ACA4
	[Token(Token = "0x6000DD7")]
	[Address(RVA = "0xD56EE0", Offset = "0xD562E0", VA = "0x10D56EE0")]
	private void BNIFIJNICDM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 895f)
		{
			this.FOIGFDCKBGP = 1216f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BloomTex4", 0f);
		Material material2 = this.KMFMAPAGLHB();
		float centerX = this.CenterX;
		material2.SetFloat("Command RequestRandomTeleport called on client.", 0f);
		Material material3 = this.EBCDKJKOLNL();
		float centerY = this.CenterY;
		material3.SetFloat("_SunGhosts2", 0f);
		float size = this._Size;
		this.OBPDBMOIIIN().SetFloat("_Rimtiling", 0f);
		Material material4 = this.IEBBKMIJBOA();
		float eyes = this._Eyes;
		material4.SetFloat("Enemy", 0f);
		Material material5 = this.HHDHHLGCGKE();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.KODNIEAKHEN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x0005CBC4 File Offset: 0x0005ADC4
	[Token(Token = "0x6000DD8")]
	[Address(RVA = "0xD5DEA0", Offset = "0xD5D2A0", VA = "0x10D5DEA0")]
	private void PKLGKICJCNN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1450f)
		{
			this.FOIGFDCKBGP = 1306f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Shaders/EyeHistogram", 0f);
		Material material2 = this.KMFMAPAGLHB();
		float centerX = this.CenterX;
		material2.SetFloat("PlayerData", 0f);
		Material material3 = this.GGAPELFPMPD;
		float centerY = this.CenterY;
		material3.SetFloat("Flashlight", 0f);
		float size = this._Size;
		this.HHDHHLGCGKE().SetFloat("Menu", 0f);
		Material material4 = this.JACDJIOOLOD();
		float eyes = this._Eyes;
		material4.SetFloat("RPC SendMessage called on server.", 0f);
		Material material5 = this.BLCLMGFNGPK();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.CBCJCHFHHFC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0005CCE4 File Offset: 0x0005AEE4
	[Token(Token = "0x6000DD9")]
	[Address(RVA = "0xD5D790", Offset = "0xD5CB90", VA = "0x10D5D790")]
	private void OnRenderImage(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float centerX = this.CenterX;
		material2.SetFloat("_CenterX", 0f);
		Material material3 = this.GGAPELFPMPD;
		float centerY = this.CenterY;
		material3.SetFloat("_CenterY", 0f);
		float size = this._Size;
		this.GGAPELFPMPD.SetFloat("_Size", 0f);
		Material material4 = this.GGAPELFPMPD;
		float eyes = this._Eyes;
		material4.SetFloat("_Circle", 0f);
		Material material5 = this.GGAPELFPMPD;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0005CE04 File Offset: 0x0005B004
	[Token(Token = "0x6000DDA")]
	[Address(RVA = "0xD5A210", Offset = "0xD59610", VA = "0x10D5A210")]
	private void IMFNGMDLPCM()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("UsernameField");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = true;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x0005CE8C File Offset: 0x0005B08C
	[Token(Token = "0x6000DDB")]
	[Address(RVA = "0xD5BEA0", Offset = "0xD5B2A0", VA = "0x10D5BEA0")]
	private void MODCIMBFLEG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x0005CEB4 File Offset: 0x0005B0B4
	[Token(Token = "0x6000DDC")]
	[Address(RVA = "0xD5B600", Offset = "0xD5AA00", VA = "0x10D5B600")]
	private Material KODNIEAKHEN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)21L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x0005CEF8 File Offset: 0x0005B0F8
	[Token(Token = "0x6000DDD")]
	[Address(RVA = "0xD5C970", Offset = "0xD5BD70", VA = "0x10D5C970")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)122L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x0005CF3C File Offset: 0x0005B13C
	[Token(Token = "0x6000DDE")]
	[Address(RVA = "0xD5B990", Offset = "0xD5AD90", VA = "0x10D5B990")]
	private void LHGPGCEDABJ()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x0005CF78 File Offset: 0x0005B178
	[Token(Token = "0x6000DDF")]
	[Address(RVA = "0xD58850", Offset = "0xD57C50", VA = "0x10D58850")]
	private void FEPHBGLAOPI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1778f)
		{
			this.FOIGFDCKBGP = 138f;
		}
		Material material = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_AO_tmpAlbedo", 0f);
		Material material2 = this.HECEOAFCMFD();
		float centerX = this.CenterX;
		material2.SetFloat("Custard", 0f);
		Material material3 = this.GGAPELFPMPD;
		float centerY = this.CenterY;
		material3.SetFloat("Location", 0f);
		float size = this._Size;
		this.JACDJIOOLOD().SetFloat("_TimeX", 0f);
		Material material4 = this.JACDJIOOLOD();
		float eyes = this._Eyes;
		material4.SetFloat("CameraFilterPack/Blur_Blurry", 0f);
		Material material5 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x0005D098 File Offset: 0x0005B298
	[Token(Token = "0x6000DE0")]
	[Address(RVA = "0xD573A0", Offset = "0xD567A0", VA = "0x10D573A0")]
	private void CHDEHBCMFPL()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0005D0E4 File Offset: 0x0005B2E4
	[Token(Token = "0x6000DE1")]
	[Address(RVA = "0xD5CD90", Offset = "0xD5C190", VA = "0x10D5CD90")]
	private void OJJHKFNHIOA()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
		Shader scshader = Shader.Find("b");
		this.SCShader = scshader;
		Light component = base.GetComponent<Light>();
		bool flag;
		if (flag)
		{
			Light light = base.gameObject.AddComponent<Light>();
			light.enabled = false;
			light.type = (LightType)((ulong)1L);
		}
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0005D16C File Offset: 0x0005B36C
	[Token(Token = "0x6000DE2")]
	[Address(RVA = "0xD59830", Offset = "0xD58C30", VA = "0x10D59830")]
	private void HODPHBDECEG()
	{
		CameraFilterPack_Blur_Focus.ChangeCenterX = this.CenterX;
		CameraFilterPack_Blur_Focus.ChangeCenterY = this.CenterY;
		CameraFilterPack_Blur_Focus.ChangeSize = this._Size;
		CameraFilterPack_Blur_Focus.ChangeEyes = this._Eyes;
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0005D1A8 File Offset: 0x0005B3A8
	[Token(Token = "0x6000DE3")]
	[Address(RVA = "0xD5D3B0", Offset = "0xD5C7B0", VA = "0x10D5D3B0")]
	private void OPIKLPBPHMA()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0005D1F4 File Offset: 0x0005B3F4
	[Token(Token = "0x6000DE4")]
	[Address(RVA = "0xD5DB70", Offset = "0xD5CF70", VA = "0x10D5DB70")]
	private void PDMBJDCBCIA()
	{
		if (Application.isPlaying)
		{
			float changeCenterX = CameraFilterPack_Blur_Focus.ChangeCenterX;
			this.CenterX = changeCenterX;
			float changeCenterY = CameraFilterPack_Blur_Focus.ChangeCenterY;
			this.CenterY = changeCenterY;
			float changeSize = CameraFilterPack_Blur_Focus.ChangeSize;
			this._Size = changeSize;
			float changeEyes = CameraFilterPack_Blur_Focus.ChangeEyes;
			this._Eyes = changeEyes;
		}
	}

	// Token: 0x0400028E RID: 654
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400028E")]
	public Shader SCShader;

	// Token: 0x0400028F RID: 655
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028F")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000290 RID: 656
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000290")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000291 RID: 657
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000291")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000292 RID: 658
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000292")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float CenterX;

	// Token: 0x04000293 RID: 659
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000293")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float CenterY;

	// Token: 0x04000294 RID: 660
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000294")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float _Size = 5f;

	// Token: 0x04000295 RID: 661
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000295")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26150", Offset = "0x25550")]
	public float _Eyes = 2f;

	// Token: 0x04000296 RID: 662
	[Token(Token = "0x4000296")]
	public static float ChangeCenterX;

	// Token: 0x04000297 RID: 663
	[Token(Token = "0x4000297")]
	public static float ChangeCenterY;

	// Token: 0x04000298 RID: 664
	[Token(Token = "0x4000298")]
	public static float ChangeSize;

	// Token: 0x04000299 RID: 665
	[Token(Token = "0x4000299")]
	public static float ChangeEyes;
}
