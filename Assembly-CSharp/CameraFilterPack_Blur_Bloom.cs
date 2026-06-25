using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000056 RID: 86
[Token(Token = "0x2000056")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x25CD0", Offset = "0x250D0")]
public class CameraFilterPack_Blur_Bloom : MonoBehaviour
{
	// Token: 0x06000C9F RID: 3231 RVA: 0x0005598C File Offset: 0x00053B8C
	[Token(Token = "0x6000C9F")]
	[Address(RVA = "0xCB7590", Offset = "0xCB6990", VA = "0x10CB7590")]
	private void POMGEOOFPFB()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x000559BC File Offset: 0x00053BBC
	[Token(Token = "0x6000CA0")]
	[Address(RVA = "0xCB6E10", Offset = "0xCB6210", VA = "0x10CB6E10")]
	private void OFIAINIOACF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x000559E4 File Offset: 0x00053BE4
	[Token(Token = "0x6000CA1")]
	[Address(RVA = "0xCB5190", Offset = "0xCB4590", VA = "0x10CB5190")]
	private void GKGEOCAFHKP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 561f)
		{
			this.FOIGFDCKBGP = 1207f;
		}
		Material material = this.BFLLPCJPPKA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Button", 0f);
		Material material2 = this.NGOFFLDLPGC();
		float amount = this.Amount;
		material2.SetFloat("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", 0f);
		Material material3 = this.IPKCKDGLNBJ();
		float glow = this.Glow;
		material3.SetFloat("Flashlight_Light", 0f);
		Material material4 = this.DJOGGEDJPPM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.IPKCKDGLNBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x00055AC0 File Offset: 0x00053CC0
	[Token(Token = "0x6000CA2")]
	[Address(RVA = "0xCB5480", Offset = "0xCB4880", VA = "0x10CB5480")]
	private void HJAODGHIBCA()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x00055AF0 File Offset: 0x00053CF0
	[Token(Token = "0x6000CA3")]
	[Address(RVA = "0xCB7550", Offset = "0xCB6950", VA = "0x10CB7550")]
	private void PKJDOLHMHHM()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x00055B14 File Offset: 0x00053D14
	[Token(Token = "0x6000CA4")]
	[Address(RVA = "0xCB7140", Offset = "0xCB6540", VA = "0x10CB7140")]
	private void OMMGMOOOEGB()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x00055B38 File Offset: 0x00053D38
	[Token(Token = "0x6000CA5")]
	[Address(RVA = "0xCB46A0", Offset = "0xCB3AA0", VA = "0x10CB46A0")]
	private void DDOALKJNOKO()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_FoamDistortion");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x00055B80 File Offset: 0x00053D80
	[Token(Token = "0x6000CA6")]
	[Address(RVA = "0xCB5B20", Offset = "0xCB4F20", VA = "0x10CB5B20")]
	private void JKKHPKBDGJE()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("Mechanics found!");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x00055BC8 File Offset: 0x00053DC8
	[Token(Token = "0x6000CA7")]
	[Address(RVA = "0xCB64C0", Offset = "0xCB58C0", VA = "0x10CB64C0")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_EALumSrc");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x00055C10 File Offset: 0x00053E10
	[Token(Token = "0x6000CA8")]
	[Address(RVA = "0xCB4D10", Offset = "0xCB4110", VA = "0x10CB4D10")]
	private void FLAEGCDDDPN()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x00055C34 File Offset: 0x00053E34
	[Token(Token = "0x6000CA9")]
	[Address(RVA = "0xCB5B90", Offset = "0xCB4F90", VA = "0x10CB5B90")]
	private void JNLPNAIHABJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 686f)
		{
			this.FOIGFDCKBGP = 1256f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BokehData2", 0f);
		Material material2 = this.BFLLPCJPPKA();
		float amount = this.Amount;
		material2.SetFloat("Password", 0f);
		Material material3 = this.NODJJKKGIKG();
		float glow = this.Glow;
		material3.SetFloat("_TimeX", 0f);
		Material material4 = this.KALDBOPFFBA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BGMKEAIHOOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x00055D10 File Offset: 0x00053F10
	[Token(Token = "0x6000CAA")]
	[Address(RVA = "0xCB4970", Offset = "0xCB3D70", VA = "0x10CB4970")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x00055D38 File Offset: 0x00053F38
	[Token(Token = "0x6000CAB")]
	[Address(RVA = "0xCB4C80", Offset = "0xCB4080", VA = "0x10CB4C80")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x00055D68 File Offset: 0x00053F68
	[Token(Token = "0x6000CAC")]
	[Address(RVA = "0xCB7810", Offset = "0xCB6C10", VA = "0x10CB7810")]
	private void Start()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("CameraFilterPack/Blur_Bloom");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x00055DB0 File Offset: 0x00053FB0
	[Token(Token = "0x6000CAD")]
	[Address(RVA = "0xCB6D60", Offset = "0xCB6160", VA = "0x10CB6D60")]
	private void NPPKJHBNGHK()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("FurColorR");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x00055DF8 File Offset: 0x00053FF8
	[Token(Token = "0x6000CAE")]
	[Address(RVA = "0xCB63D0", Offset = "0xCB57D0", VA = "0x10CB63D0")]
	private void KDJPODCNLBD()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00055E1C File Offset: 0x0005401C
	[Token(Token = "0x6000CAF")]
	[Address(RVA = "0xCB6B40", Offset = "0xCB5F40", VA = "0x10CB6B40")]
	private void NAEMIHNDHPE()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x00055E40 File Offset: 0x00054040
	[Token(Token = "0x6000CB0")]
	[Address(RVA = "0xCB78D0", Offset = "0xCB6CD0", VA = "0x10CB78D0")]
	public CameraFilterPack_Blur_Bloom()
	{
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x00055E70 File Offset: 0x00054070
	[Token(Token = "0x6000CB1")]
	[Address(RVA = "0xCB6820", Offset = "0xCB5C20", VA = "0x10CB6820")]
	private void MCPALECECAD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1018f)
		{
			this.FOIGFDCKBGP = 102f;
		}
		Material material = this.MJGLPAOEGPA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Medium", 0f);
		Material material2 = this.NGOFFLDLPGC();
		float amount = this.Amount;
		material2.SetFloat("IsStrafing", 0f);
		Material material3 = this.DJOGGEDJPPM();
		float glow = this.Glow;
		material3.SetFloat("Player", 0f);
		Material material4 = this.GGAPELFPMPD;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BGMKEAIHOOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x00055F4C File Offset: 0x0005414C
	[Token(Token = "0x6000CB2")]
	[Address(RVA = "0xCB4C30", Offset = "0xCB4030", VA = "0x10CB4C30")]
	private void FHBCNJKAAAK()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x00055F7C File Offset: 0x0005417C
	[Token(Token = "0x6000CB3")]
	[Address(RVA = "0xCB7250", Offset = "0xCB6650", VA = "0x10CB7250")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x00055FA4 File Offset: 0x000541A4
	[Token(Token = "0x6000CB4")]
	[Address(RVA = "0xCB7180", Offset = "0xCB6580", VA = "0x10CB7180")]
	private void OOBDMGHKGAK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x00055FCC File Offset: 0x000541CC
	[Token(Token = "0x6000CB5")]
	[Address(RVA = "0xCB5A40", Offset = "0xCB4E40", VA = "0x10CB5A40")]
	private void JFCBHECOLCC()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x00055FF0 File Offset: 0x000541F0
	[Token(Token = "0x6000CB6")]
	[Address(RVA = "0xCB6C20", Offset = "0xCB6020", VA = "0x10CB6C20")]
	private Material NJBGFEKDLNB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)75L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x00056034 File Offset: 0x00054234
	[Token(Token = "0x6000CB7")]
	[Address(RVA = "0xCB4A00", Offset = "0xCB3E00", VA = "0x10CB4A00")]
	private void FAOLNDGLCJH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 144f)
		{
			this.FOIGFDCKBGP = 1932f;
		}
		Material material = this.IPKCKDGLNBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_MACRO_WAVES_ON", 0f);
		Material material2 = this.FOPJDCHLMCA();
		float amount = this.Amount;
		material2.SetFloat("Menu", 0f);
		Material material3 = this.BFLLPCJPPKA();
		float glow = this.Glow;
		material3.SetFloat("_ColorB", 0f);
		Material material4 = this.NGOFFLDLPGC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x00056110 File Offset: 0x00054310
	[Token(Token = "0x6000CB8")]
	[Address(RVA = "0xCB4030", Offset = "0xCB3430", VA = "0x10CB4030")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x00056138 File Offset: 0x00054338
	[Token(Token = "0x6000CB9")]
	[Address(RVA = "0xCB48B0", Offset = "0xCB3CB0", VA = "0x10CB48B0")]
	private void EBEAPDACDMH()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0005615C File Offset: 0x0005435C
	[Token(Token = "0x6000CBA")]
	[Address(RVA = "0xCB6CC0", Offset = "0xCB60C0", VA = "0x10CB6CC0")]
	private Material NODJJKKGIKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)48L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x000561A0 File Offset: 0x000543A0
	[Token(Token = "0x6000CBB")]
	[Address(RVA = "0xCB75E0", Offset = "0xCB69E0", VA = "0x10CB75E0")]
	private void PPJDAFMDAAK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 222f)
		{
			this.FOIGFDCKBGP = 1403f;
		}
		Material material = this.KALDBOPFFBA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_EAHist", 0f);
		Material material2 = this.IPKCKDGLNBJ();
		float amount = this.Amount;
		material2.SetFloat("_AO_ApplyOcclusionTexture", 0f);
		Material material3 = this.NGOFFLDLPGC();
		float glow = this.Glow;
		material3.SetFloat("BEAUTIFY_BLOOM_USE_LAYER", 0f);
		Material material4 = this.NJBGFEKDLNB();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.FOPJDCHLMCA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x0005627C File Offset: 0x0005447C
	[Token(Token = "0x6000CBC")]
	[Address(RVA = "0xCB4610", Offset = "0xCB3A10", VA = "0x10CB4610")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x000562A4 File Offset: 0x000544A4
	[Token(Token = "0x6000CBD")]
	[Address(RVA = "0xCB3E40", Offset = "0xCB3240", VA = "0x10CB3E40")]
	private void ADLCPNGOOKI()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("RoomText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x000562EC File Offset: 0x000544EC
	[Token(Token = "0x6000CBE")]
	[Address(RVA = "0xCB7210", Offset = "0xCB6610", VA = "0x10CB7210")]
	private void OPBMKODPCFC()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x00056310 File Offset: 0x00054510
	[Token(Token = "0x6000CBF")]
	[Address(RVA = "0xCB6DD0", Offset = "0xCB61D0", VA = "0x10CB6DD0")]
	private void OCJHJKDLPHP()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x00056334 File Offset: 0x00054534
	[Token(Token = "0x6000CC0")]
	[Address(RVA = "0xCB5700", Offset = "0xCB4B00", VA = "0x10CB5700")]
	private Material IPKCKDGLNBJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-19L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x00056378 File Offset: 0x00054578
	[Token(Token = "0x6000CC1")]
	[Address(RVA = "0xCB57A0", Offset = "0xCB4BA0", VA = "0x10CB57A0")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("There is no collider attached to ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x000563C0 File Offset: 0x000545C0
	[Token(Token = "0x6000CC2")]
	[Address(RVA = "0xCB7510", Offset = "0xCB6910", VA = "0x10CB7510")]
	private void OnValidate()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x000563E4 File Offset: 0x000545E4
	[Token(Token = "0x6000CC3")]
	[Address(RVA = "0xCB5DC0", Offset = "0xCB51C0", VA = "0x10CB5DC0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1804f)
		{
			this.FOIGFDCKBGP = 365f;
		}
		Material material = this.MJGLPAOEGPA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Blue_R", 0f);
		Material material2 = this.BENEDMLLJJC();
		float amount = this.Amount;
		material2.SetFloat("TOP HAT", 0f);
		Material material3 = this.NGOFFLDLPGC();
		float glow = this.Glow;
		material3.SetFloat("All Custards Have Been Found", 0f);
		Material material4 = this.FOPJDCHLMCA();
		int width = Screen.width;
		int height = Screen.height;
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material5 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material5;
			material5.hideFlags = (HideFlags)((ulong)86L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x000564F0 File Offset: 0x000546F0
	[Token(Token = "0x6000CC4")]
	[Address(RVA = "0xCB6A50", Offset = "0xCB5E50", VA = "0x10CB6A50")]
	private Material MJGLPAOEGPA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-69L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x00056534 File Offset: 0x00054734
	[Token(Token = "0x6000CC5")]
	[Address(RVA = "0xCB6410", Offset = "0xCB5810", VA = "0x10CB6410")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0005657C File Offset: 0x0005477C
	[Token(Token = "0x6000CC6")]
	[Address(RVA = "0xCB4EF0", Offset = "0xCB42F0", VA = "0x10CB4EF0")]
	private void GEFHNLLHMMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1845f)
		{
			this.FOIGFDCKBGP = 941f;
		}
		Material material = this.BENEDMLLJJC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("|", 0f);
		Material material2 = this.NJBGFEKDLNB();
		float amount = this.Amount;
		material2.SetFloat("Mechanics", 0f);
		Material material3 = this.KALDBOPFFBA();
		float glow = this.Glow;
		material3.SetFloat("_EALum", 0f);
		Material material4 = this.NODJJKKGIKG();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DJOGGEDJPPM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x00056658 File Offset: 0x00054858
	[Token(Token = "0x6000CC7")]
	[Address(RVA = "0xCB48F0", Offset = "0xCB3CF0", VA = "0x10CB48F0")]
	private void EHMDAFLGNLH()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0005667C File Offset: 0x0005487C
	[Token(Token = "0x6000CC8")]
	[Address(RVA = "0xCB6070", Offset = "0xCB5470", VA = "0x10CB6070")]
	private void JPILGBFLAHE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x000566A4 File Offset: 0x000548A4
	[Token(Token = "0x6000CC9")]
	[Address(RVA = "0xCB47A0", Offset = "0xCB3BA0", VA = "0x10CB47A0")]
	private Material DJOGGEDJPPM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)62L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x000566E8 File Offset: 0x000548E8
	[Token(Token = "0x6000CCA")]
	[Address(RVA = "0xCB6480", Offset = "0xCB5880", VA = "0x10CB6480")]
	private void LKCICNBPBEL()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x0005670C File Offset: 0x0005490C
	[Token(Token = "0x6000CCB")]
	[Address(RVA = "0xCB72E0", Offset = "0xCB66E0", VA = "0x10CB72E0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat("_Amount", 0f);
		Material material3 = this.GGAPELFPMPD;
		float glow = this.Glow;
		material3.SetFloat("_Glow", 0f);
		Material material4 = this.GGAPELFPMPD;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x000567E8 File Offset: 0x000549E8
	[Token(Token = "0x6000CCC")]
	[Address(RVA = "0xCB4710", Offset = "0xCB3B10", VA = "0x10CB4710")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x00056810 File Offset: 0x00054A10
	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0xCB3FE0", Offset = "0xCB33E0", VA = "0x10CB3FE0")]
	private void ANDHEAEGCAL()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x00056840 File Offset: 0x00054A40
	[Token(Token = "0x6000CCE")]
	[Address(RVA = "0xCB4CD0", Offset = "0xCB40D0", VA = "0x10CB4CD0")]
	private void FKCLBDCIMPL()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x00056864 File Offset: 0x00054A64
	[Token(Token = "0x6000CCF")]
	[Address(RVA = "0xCB5120", Offset = "0xCB4520", VA = "0x10CB5120")]
	private void GENMHOHMCPA()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_BeautifyDepthBias");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x000568AC File Offset: 0x00054AAC
	[Token(Token = "0x6000CD0")]
	[Address(RVA = "0xCB54D0", Offset = "0xCB48D0", VA = "0x10CB54D0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1333f)
		{
			this.FOIGFDCKBGP = 1241f;
		}
		Material material = this.FOPJDCHLMCA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BlendSrc", 0f);
		Material material2 = this.NJBGFEKDLNB();
		float amount = this.Amount;
		material2.SetFloat("Command RequestActorObject called on client.", 0f);
		Material material3 = this.NODJJKKGIKG();
		float glow = this.Glow;
		material3.SetFloat("_ReflectionStrength", 0f);
		Material material4 = this.BGMKEAIHOOD();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.NGOFFLDLPGC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x00056988 File Offset: 0x00054B88
	[Token(Token = "0x6000CD1")]
	[Address(RVA = "0xCB6530", Offset = "0xCB5930", VA = "0x10CB6530")]
	private void LNELGMMGGKB()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x000569B8 File Offset: 0x00054BB8
	[Token(Token = "0x6000CD2")]
	[Address(RVA = "0xCB7880", Offset = "0xCB6C80", VA = "0x10CB7880")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x000569E8 File Offset: 0x00054BE8
	[Token(Token = "0x6000CD3")]
	[Address(RVA = "0xCB4100", Offset = "0xCB3500", VA = "0x10CB4100")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("Gender");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x00056A30 File Offset: 0x00054C30
	[Token(Token = "0x6000CD4")]
	[Address(RVA = "0xCB4840", Offset = "0xCB3C40", VA = "0x10CB4840")]
	private void DOCGICADJCF()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_Value3");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x00056A78 File Offset: 0x00054C78
	[Token(Token = "0x6000CD5")]
	[Address(RVA = "0xCB4170", Offset = "0xCB3570", VA = "0x10CB4170")]
	private Material BENEDMLLJJC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-56L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x00056ABC File Offset: 0x00054CBC
	[Token(Token = "0x6000CD6")]
	[Address(RVA = "0xCB67B0", Offset = "0xCB5BB0", VA = "0x10CB67B0")]
	private void MCIEKAMNGNI()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("_Value");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x00056B04 File Offset: 0x00054D04
	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0xCB61A0", Offset = "0xCB55A0", VA = "0x10CB61A0")]
	private void KDBNHFNCHOO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 732f)
		{
			this.FOIGFDCKBGP = 1581f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Vignetting", 0f);
		Material material2 = this.BFLLPCJPPKA();
		float amount = this.Amount;
		material2.SetFloat(" Custards Remaining...", 0f);
		Material material3 = this.NODJJKKGIKG();
		float glow = this.Glow;
		material3.SetFloat("Flashlight_Light", 0f);
		Material material4 = this.BFLLPCJPPKA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x00056BE0 File Offset: 0x00054DE0
	[Token(Token = "0x6000CD8")]
	[Address(RVA = "0xCB6F10", Offset = "0xCB6310", VA = "0x10CB6F10")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 994f)
		{
			this.FOIGFDCKBGP = 638f;
		}
		Material material = this.KALDBOPFFBA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Blit", 0f);
		Material material2 = this.MJGLPAOEGPA();
		float amount = this.Amount;
		material2.SetFloat("|", 0f);
		Material material3 = this.NGOFFLDLPGC();
		float glow = this.Glow;
		material3.SetFloat("_TimeX", 0f);
		Material material4 = this.DJOGGEDJPPM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.IPKCKDGLNBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x00056CBC File Offset: 0x00054EBC
	[Token(Token = "0x6000CD9")]
	[Address(RVA = "0xCB6B80", Offset = "0xCB5F80", VA = "0x10CB6B80")]
	private Material NGOFFLDLPGC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)57L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x00056D00 File Offset: 0x00054F00
	[Token(Token = "0x6000CDA")]
	[Address(RVA = "0xCB4930", Offset = "0xCB3D30", VA = "0x10CB4930")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x00056D24 File Offset: 0x00054F24
	[Token(Token = "0x6000CDB")]
	[Address(RVA = "0xCB4DF0", Offset = "0xCB41F0", VA = "0x10CB4DF0")]
	private void GAODEPHLGBI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CDC RID: 3292 RVA: 0x00056D4C File Offset: 0x00054F4C
	[Token(Token = "0x6000CDC")]
	[Address(RVA = "0xCB4D50", Offset = "0xCB4150", VA = "0x10CB4D50")]
	private Material FOPJDCHLMCA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)118L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CDD RID: 3293 RVA: 0x00056D90 File Offset: 0x00054F90
	[Token(Token = "0x6000CDD")]
	[Address(RVA = "0xCB4350", Offset = "0xCB3750", VA = "0x10CB4350")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1113f)
		{
			this.FOIGFDCKBGP = 241f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("|", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat("4", 0f);
		Material material3 = this.KALDBOPFFBA();
		float glow = this.Glow;
		material3.SetFloat("_ReflectionFresnel", 0f);
		Material material4 = this.NODJJKKGIKG();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BFLLPCJPPKA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x00056E6C File Offset: 0x0005506C
	[Token(Token = "0x6000CDE")]
	[Address(RVA = "0xCB6EA0", Offset = "0xCB62A0", VA = "0x10CB6EA0")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("AO 2b - Combine");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x00056EB4 File Offset: 0x000550B4
	[Token(Token = "0x6000CDF")]
	[Address(RVA = "0xCB5430", Offset = "0xCB4830", VA = "0x10CB5430")]
	private void HCNAMBEKLPJ()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00056EE4 File Offset: 0x000550E4
	[Token(Token = "0x17000029")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0xCB5A80", Offset = "0xCB4E80", VA = "0x10CB5A80")]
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

	// Token: 0x06000CE1 RID: 3297 RVA: 0x00056F28 File Offset: 0x00055128
	[Token(Token = "0x6000CE1")]
	[Address(RVA = "0xCB4210", Offset = "0xCB3610", VA = "0x10CB4210")]
	private Material BFLLPCJPPKA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)103L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x00056F6C File Offset: 0x0005516C
	[Token(Token = "0x6000CE2")]
	[Address(RVA = "0xCB6100", Offset = "0xCB5500", VA = "0x10CB6100")]
	private Material KALDBOPFFBA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)111L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x00056FB0 File Offset: 0x000551B0
	[Token(Token = "0x6000CE3")]
	[Address(RVA = "0xCB3DB0", Offset = "0xCB31B0", VA = "0x10CB3DB0")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x00056FD8 File Offset: 0x000551D8
	[Token(Token = "0x6000CE4")]
	[Address(RVA = "0xCB40C0", Offset = "0xCB34C0", VA = "0x10CB40C0")]
	private void BBEFGAJNBLN()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x00056FFC File Offset: 0x000551FC
	[Token(Token = "0x6000CE5")]
	[Address(RVA = "0xCB6AF0", Offset = "0xCB5EF0", VA = "0x10CB6AF0")]
	private void MNJALHIKCHG()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Bloom.ChangeAmount;
			this.Amount = changeAmount;
			float changeGlow = CameraFilterPack_Blur_Bloom.ChangeGlow;
			this.Glow = changeGlow;
		}
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0005702C File Offset: 0x0005522C
	[Token(Token = "0x6000CE6")]
	[Address(RVA = "0xCB3EB0", Offset = "0xCB32B0", VA = "0x10CB3EB0")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x00057054 File Offset: 0x00055254
	[Token(Token = "0x6000CE7")]
	[Address(RVA = "0xCB53C0", Offset = "0xCB47C0", VA = "0x10CB53C0")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("FurColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x0005709C File Offset: 0x0005529C
	[Token(Token = "0x6000CE8")]
	[Address(RVA = "0xCB6580", Offset = "0xCB5980", VA = "0x10CB6580")]
	private void LNLOPGLADCH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 473f)
		{
			this.FOIGFDCKBGP = 502f;
		}
		Material material = this.NJBGFEKDLNB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Source", 0f);
		Material material2 = this.KALDBOPFFBA();
		float amount = this.Amount;
		material2.SetFloat("|", 0f);
		Material material3 = this.GGAPELFPMPD;
		float glow = this.Glow;
		material3.SetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", 0f);
		Material material4 = this.FOPJDCHLMCA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.NGOFFLDLPGC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x00057178 File Offset: 0x00055378
	[Token(Token = "0x6000CE9")]
	[Address(RVA = "0xCB5810", Offset = "0xCB4C10", VA = "0x10CB5810")]
	private void JDHODOOGJOP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1450f)
		{
			this.FOIGFDCKBGP = 1583f;
		}
		Material material = this.FOPJDCHLMCA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Menu", 0f);
		Material material2 = this.FOPJDCHLMCA();
		float amount = this.Amount;
		material2.SetFloat("Hidden/Post FX/FXAA", 0f);
		Material material3 = this.MJGLPAOEGPA();
		float glow = this.Glow;
		material3.SetFloat("Location", 0f);
		Material material4 = this.MJGLPAOEGPA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x00057254 File Offset: 0x00055454
	[Token(Token = "0x6000CEA")]
	[Address(RVA = "0xCB4580", Offset = "0xCB3980", VA = "0x10CB4580")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0005727C File Offset: 0x0005547C
	[Token(Token = "0x6000CEB")]
	[Address(RVA = "0xCB3F40", Offset = "0xCB3340", VA = "0x10CB3F40")]
	private Material AKLJJOPPCAL()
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

	// Token: 0x06000CEC RID: 3308 RVA: 0x000572C0 File Offset: 0x000554C0
	[Token(Token = "0x6000CEC")]
	[Address(RVA = "0xCB4E80", Offset = "0xCB4280", VA = "0x10CB4E80")]
	private void GDJHNIHCHKJ()
	{
		CameraFilterPack_Blur_Bloom.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Bloom.ChangeGlow = this.Glow;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00057308 File Offset: 0x00055508
	[Token(Token = "0x6000CED")]
	[Address(RVA = "0xCB42B0", Offset = "0xCB36B0", VA = "0x10CB42B0")]
	private Material BGMKEAIHOOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)121L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0400027E RID: 638
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400027E")]
	public Shader SCShader;

	// Token: 0x0400027F RID: 639
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400027F")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000280 RID: 640
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000280")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000281 RID: 641
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000281")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000282 RID: 642
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000282")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float Amount = 4.5f;

	// Token: 0x04000283 RID: 643
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000283")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float Glow = 0.5f;

	// Token: 0x04000284 RID: 644
	[Token(Token = "0x4000284")]
	public static float ChangeAmount;

	// Token: 0x04000285 RID: 645
	[Token(Token = "0x4000285")]
	public static float ChangeGlow;
}
