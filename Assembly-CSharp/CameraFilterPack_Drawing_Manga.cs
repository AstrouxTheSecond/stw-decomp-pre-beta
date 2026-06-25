using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000062 RID: 98
[Token(Token = "0x2000062")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26AE0", Offset = "0x25EE0")]
public class CameraFilterPack_Drawing_Manga : MonoBehaviour
{
	// Token: 0x06001044 RID: 4164 RVA: 0x00068A80 File Offset: 0x00066C80
	[Token(Token = "0x6001044")]
	[Address(RVA = "0xEF9B90", Offset = "0xEF8F90", VA = "0x10EF9B90")]
	private void ILNAEGILAJA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00068AA4 File Offset: 0x00066CA4
	[Token(Token = "0x6001045")]
	[Address(RVA = "0xEFA030", Offset = "0xEF9430", VA = "0x10EFA030")]
	private void JJIPDNKHHMO()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00068ABC File Offset: 0x00066CBC
	[Token(Token = "0x6001046")]
	[Address(RVA = "0xEF9860", Offset = "0xEF8C60", VA = "0x10EF9860")]
	private void ICBFGFDEDHN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1433f)
		{
			this.FOIGFDCKBGP = 417f;
		}
		Material material = this.CLDGKNEDJBH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack_Blizzard1", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float dotSize = this.DotSize;
		material2.SetFloat("_ScreenResolution", 0f);
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00068B60 File Offset: 0x00066D60
	[Token(Token = "0x6001047")]
	[Address(RVA = "0xEFC1B0", Offset = "0xEFB5B0", VA = "0x10EFC1B0")]
	private void PCKHAFJOGBP()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("[ACTOR]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00068B9C File Offset: 0x00066D9C
	[Token(Token = "0x6001048")]
	[Address(RVA = "0xEF3C80", Offset = "0xEF3080", VA = "0x10EF3C80")]
	private void EMKFLDKIENL()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00068BB4 File Offset: 0x00066DB4
	[Token(Token = "0x6001049")]
	[Address(RVA = "0xEFAD50", Offset = "0xEFA150", VA = "0x10EFAD50")]
	private Material LIAAPOPKABG()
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

	// Token: 0x0600104A RID: 4170 RVA: 0x00068BF8 File Offset: 0x00066DF8
	[Token(Token = "0x600104A")]
	[Address(RVA = "0xEFA070", Offset = "0xEF9470", VA = "0x10EFA070")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00068C1C File Offset: 0x00066E1C
	[Token(Token = "0x600104B")]
	[Address(RVA = "0xEEE530", Offset = "0xEED930", VA = "0x10EEE530")]
	private void CPHGBLHEPNN()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00068C40 File Offset: 0x00066E40
	[Token(Token = "0x600104C")]
	[Address(RVA = "0xEED9B0", Offset = "0xEECDB0", VA = "0x10EED9B0")]
	private Material BBOFOJDBLDA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-49L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00068C84 File Offset: 0x00066E84
	[Token(Token = "0x600104D")]
	[Address(RVA = "0xEFB9A0", Offset = "0xEFADA0", VA = "0x10EFB9A0")]
	private void ODPCHDMEINM()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00068CA8 File Offset: 0x00066EA8
	[Token(Token = "0x600104E")]
	[Address(RVA = "0xEFA780", Offset = "0xEF9B80", VA = "0x10EFA780")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x00068CC0 File Offset: 0x00066EC0
	[Token(Token = "0x600104F")]
	[Address(RVA = "0xEFACC0", Offset = "0xEFA0C0", VA = "0x10EFACC0")]
	private void LGIBKMNAIOO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00068CE4 File Offset: 0x00066EE4
	[Token(Token = "0x6001050")]
	[Address(RVA = "0xEFAF10", Offset = "0xEFA310", VA = "0x10EFAF10")]
	private void LNHKHFBOLCP()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("FastTravel");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00068D20 File Offset: 0x00066F20
	[Token(Token = "0x6001051")]
	[Address(RVA = "0xEF8D90", Offset = "0xEF8190", VA = "0x10EF8D90")]
	private void GAPAOMIFFFD()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("g");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00068D5C File Offset: 0x00066F5C
	[Token(Token = "0x6001052")]
	[Address(RVA = "0xEFBA50", Offset = "0xEFAE50", VA = "0x10EFBA50")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("SANDBOX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00068D98 File Offset: 0x00066F98
	[Token(Token = "0x6001053")]
	[Address(RVA = "0xEF31B0", Offset = "0xEF25B0", VA = "0x10EF31B0")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Sandbox");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00068DD4 File Offset: 0x00066FD4
	[Token(Token = "0x6001054")]
	[Address(RVA = "0xEFC6F0", Offset = "0xEFBAF0", VA = "0x10EFC6F0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00068DF8 File Offset: 0x00066FF8
	[Token(Token = "0x6001055")]
	[Address(RVA = "0xEF9050", Offset = "0xEF8450", VA = "0x10EF9050")]
	private void GLDKMNIBBEN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1406f)
		{
			this.FOIGFDCKBGP = 1946f;
		}
		Material material = this.KPCHEJMAEEP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void SceneMechanics::SpawnSandboxAI(System.Int32,UnityEngine.Vector3,System.Int32)", 0f);
		Material material2 = this.KPCHEJMAEEP();
		float dotSize = this.DotSize;
		material2.SetFloat("_Size", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)43L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x00068EC8 File Offset: 0x000670C8
	[Token(Token = "0x6001056")]
	[Address(RVA = "0xEFA9C0", Offset = "0xEF9DC0", VA = "0x10EFA9C0")]
	private void LAANEMFLPIN()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00068EEC File Offset: 0x000670EC
	[Token(Token = "0x6001057")]
	[Address(RVA = "0xEF9DC0", Offset = "0xEF91C0", VA = "0x10EF9DC0")]
	private void JDHJHPIFCNA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x00068F10 File Offset: 0x00067110
	[Token(Token = "0x6001058")]
	[Address(RVA = "0xEEE070", Offset = "0xEED470", VA = "0x10EEE070")]
	private void CEKAEOBPGDG()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_ColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00068F4C File Offset: 0x0006714C
	[Token(Token = "0x6001059")]
	[Address(RVA = "0xEF99C0", Offset = "0xEF8DC0", VA = "0x10EF99C0")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-84L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00068F90 File Offset: 0x00067190
	[Token(Token = "0x600105A")]
	[Address(RVA = "0xEF9440", Offset = "0xEF8840", VA = "0x10EF9440")]
	private Material HFMNMBMJCLJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-5L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00068FD4 File Offset: 0x000671D4
	[Token(Token = "0x600105B")]
	[Address(RVA = "0xEFC690", Offset = "0xEFBA90", VA = "0x10EFC690")]
	private void Start()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Manga");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x00069010 File Offset: 0x00067210
	[Token(Token = "0x600105C")]
	[Address(RVA = "0xEF34E0", Offset = "0xEF28E0", VA = "0x10EF34E0")]
	private void DGFKHJMGCFF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x00069034 File Offset: 0x00067234
	[Token(Token = "0x600105D")]
	[Address(RVA = "0xEFA5D0", Offset = "0xEF99D0", VA = "0x10EFA5D0")]
	private void KEHKOAKPFMA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x00069058 File Offset: 0x00067258
	[Token(Token = "0x600105E")]
	[Address(RVA = "0xEFAD10", Offset = "0xEFA110", VA = "0x10EFAD10")]
	private void LHGPGCEDABJ()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x00069070 File Offset: 0x00067270
	[Token(Token = "0x600105F")]
	[Address(RVA = "0xEF8DF0", Offset = "0xEF81F0", VA = "0x10EF8DF0")]
	private void GCGFJMNAEDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00069098 File Offset: 0x00067298
	[Token(Token = "0x6001060")]
	[Address(RVA = "0xEEDE60", Offset = "0xEED260", VA = "0x10EEDE60")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x000690C0 File Offset: 0x000672C0
	[Token(Token = "0x6001061")]
	[Address(RVA = "0xEFBE60", Offset = "0xEFB260", VA = "0x10EFBE60")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x000690E4 File Offset: 0x000672E4
	[Token(Token = "0x6001062")]
	[Address(RVA = "0xEFA590", Offset = "0xEF9990", VA = "0x10EFA590")]
	private void KBIHOGFNFAN()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x000690FC File Offset: 0x000672FC
	[Token(Token = "0x6001063")]
	[Address(RVA = "0xEF3690", Offset = "0xEF2A90", VA = "0x10EF3690")]
	private void DHHBHCLLHLO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x00069120 File Offset: 0x00067320
	[Token(Token = "0x6001064")]
	[Address(RVA = "0xEEDFD0", Offset = "0xEED3D0", VA = "0x10EEDFD0")]
	private Material CDHLJFHMMPJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)30L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00069164 File Offset: 0x00067364
	[Token(Token = "0x6001065")]
	[Address(RVA = "0xEFB460", Offset = "0xEFA860", VA = "0x10EFB460")]
	private Material NCEOJBCGJGP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)81L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x000691A8 File Offset: 0x000673A8
	[Token(Token = "0x6001066")]
	[Address(RVA = "0xEED960", Offset = "0xEECD60", VA = "0x10EED960")]
	private void BAOOBOAOOLO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x000691CC File Offset: 0x000673CC
	[Token(Token = "0x6001067")]
	[Address(RVA = "0xEFB7F0", Offset = "0xEFABF0", VA = "0x10EFB7F0")]
	private void NLDOOKGEPMN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1425f)
		{
			this.FOIGFDCKBGP = 93f;
		}
		Material material = this.LIAAPOPKABG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Disconnected from relay!", 0f);
		Material material2 = this.AKBNDPHGEIA();
		float dotSize = this.DotSize;
		material2.SetFloat("server stopped", 0f);
		Material mat = this.DHNEOFKBFJL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x00069270 File Offset: 0x00067470
	[Token(Token = "0x6001068")]
	[Address(RVA = "0xEFA380", Offset = "0xEF9780", VA = "0x10EFA380")]
	private void JPLGADAFKMO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x00069294 File Offset: 0x00067494
	[Token(Token = "0x6001069")]
	[Address(RVA = "0xEFB950", Offset = "0xEFAD50", VA = "0x10EFB950")]
	private void OAMIJAOOPPI()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x000692B8 File Offset: 0x000674B8
	[Token(Token = "0x600106A")]
	[Address(RVA = "0xEFA920", Offset = "0xEF9D20", VA = "0x10EFA920")]
	private Material KPCHEJMAEEP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)49L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x000692FC File Offset: 0x000674FC
	[Token(Token = "0x600106B")]
	[Address(RVA = "0xEF9230", Offset = "0xEF8630", VA = "0x10EF9230")]
	private void GLLIIGFPLBH()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("No camera input script has been attached to this gameobject");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x00069338 File Offset: 0x00067538
	[Token(Token = "0x600106C")]
	[Address(RVA = "0xEFBCA0", Offset = "0xEFB0A0", VA = "0x10EFBCA0")]
	private void OJJHKFNHIOA()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("TAA History");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x00069374 File Offset: 0x00067574
	[Token(Token = "0x600106D")]
	[Address(RVA = "0xEF9610", Offset = "0xEF8A10", VA = "0x10EF9610")]
	private Material IAEKMIOPOHL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-91L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x000693B8 File Offset: 0x000675B8
	[Token(Token = "0x600106E")]
	[Address(RVA = "0xEFB050", Offset = "0xEFA450", VA = "0x10EFB050")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x000693F4 File Offset: 0x000675F4
	[Token(Token = "0x600106F")]
	[Address(RVA = "0xEFA220", Offset = "0xEF9620", VA = "0x10EFA220")]
	private void JOPLIGGAPPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1020f)
		{
			this.FOIGFDCKBGP = 1148f;
		}
		Material material = this.BBOFOJDBLDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Connecting", 0f);
		Material material2 = this.EOHAJOIDKHF();
		float dotSize = this.DotSize;
		material2.SetFloat("ConnectingFade", 0f);
		Material mat = this.KPCHEJMAEEP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x00069498 File Offset: 0x00067698
	[Token(Token = "0x6001070")]
	[Address(RVA = "0xEF3780", Offset = "0xEF2B80", VA = "0x10EF3780")]
	private Material DJGLJKEHDFG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)23L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x000694DC File Offset: 0x000676DC
	[Token(Token = "0x6001071")]
	[Address(RVA = "0xEEDD50", Offset = "0xEED150", VA = "0x10EEDD50")]
	private void BJJOLJONGOM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x00069504 File Offset: 0x00067704
	[Token(Token = "0x6001072")]
	[Address(RVA = "0xEFB110", Offset = "0xEFA510", VA = "0x10EFB110")]
	private void MJFKIKBMJHO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1525f)
		{
			this.FOIGFDCKBGP = 850f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Quality level changed to ", 0f);
		Material material2 = this.NCEOJBCGJGP();
		float dotSize = this.DotSize;
		material2.SetFloat("_Shadermap", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x000695A8 File Offset: 0x000677A8
	[Token(Token = "0x6001073")]
	[Address(RVA = "0xEFC560", Offset = "0xEFB960", VA = "0x10EFC560")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x000695D0 File Offset: 0x000677D0
	[Token(Token = "0x6001074")]
	[Address(RVA = "0xEF96B0", Offset = "0xEF8AB0", VA = "0x10EF96B0")]
	private void IAHHLAONCHP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x000695F4 File Offset: 0x000677F4
	[Token(Token = "0x6001075")]
	[Address(RVA = "0xEF3F20", Offset = "0xEF3320", VA = "0x10EF3F20")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00069618 File Offset: 0x00067818
	[Token(Token = "0x6001076")]
	[Address(RVA = "0xEEDF30", Offset = "0xEED330", VA = "0x10EEDF30")]
	private Material CBCJCHFHHFC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-8L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x0006965C File Offset: 0x0006785C
	[Token(Token = "0x6001077")]
	[Address(RVA = "0xEF94E0", Offset = "0xEF88E0", VA = "0x10EF94E0")]
	private void HKIMNJMJPFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00069684 File Offset: 0x00067884
	[Token(Token = "0x6001078")]
	[Address(RVA = "0xEF32A0", Offset = "0xEF26A0", VA = "0x10EF32A0")]
	private void DCLMMALPHMC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1638f)
		{
			this.FOIGFDCKBGP = 1276f;
		}
		Material material = this.BDNOHGAGFHA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Map", 0f);
		Material material2 = this.BHAINLHOABL();
		float dotSize = this.DotSize;
		material2.SetFloat("Requesting Actor ID, waiting response...", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)107L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00069754 File Offset: 0x00067954
	[Token(Token = "0x6001079")]
	[Address(RVA = "0xEF3BA0", Offset = "0xEF2FA0", VA = "0x10EF3BA0")]
	private Material EFCLGAGNGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)107L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00069798 File Offset: 0x00067998
	[Token(Token = "0x600107A")]
	[Address(RVA = "0xEFC740", Offset = "0xEFBB40", VA = "0x10EFC740")]
	public CameraFilterPack_Drawing_Manga()
	{
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x000697BC File Offset: 0x000679BC
	[Token(Token = "0x600107B")]
	[Address(RVA = "0xEFA7C0", Offset = "0xEF9BC0", VA = "0x10EFA7C0")]
	private void KJKBONNGLMP()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000697F8 File Offset: 0x000679F8
	[Token(Token = "0x600107C")]
	[Address(RVA = "0xEED920", Offset = "0xEECD20", VA = "0x10EED920")]
	private void APGHGEEOBLC()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x00069810 File Offset: 0x00067A10
	[Token(Token = "0x600107D")]
	[Address(RVA = "0xEED6F0", Offset = "0xEECAF0", VA = "0x10EED6F0")]
	private void AJANNLEELEJ()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00069828 File Offset: 0x00067A28
	[Token(Token = "0x600107E")]
	[Address(RVA = "0xEFAF70", Offset = "0xEFA370", VA = "0x10EFAF70")]
	private void LNNOMPPKEBA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0006984C File Offset: 0x00067A4C
	[Token(Token = "0x600107F")]
	[Address(RVA = "0xEF3F70", Offset = "0xEF3370", VA = "0x10EF3F70")]
	private void FPOJIGFNAJO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1757f)
		{
			this.FOIGFDCKBGP = 1863f;
		}
		Material material = this.AJLIIBPCNFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_FoamSize", 0f);
		Material material2 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material2.SetFloat("_ScreenResolution", 0f);
		Material mat = this.DJGLJKEHDFG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x000698F0 File Offset: 0x00067AF0
	[Token(Token = "0x6001080")]
	[Address(RVA = "0xEFC0E0", Offset = "0xEFB4E0", VA = "0x10EFC0E0")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00069908 File Offset: 0x00067B08
	[Token(Token = "0x6001081")]
	[Address(RVA = "0xEED780", Offset = "0xEECB80", VA = "0x10EED780")]
	private Material AJLIIBPCNFD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-80L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x0006994C File Offset: 0x00067B4C
	[Token(Token = "0x6001082")]
	[Address(RVA = "0xEF9CC0", Offset = "0xEF90C0", VA = "0x10EF9CC0")]
	private Material JAIHLNDHNEI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)102L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00069990 File Offset: 0x00067B90
	[Token(Token = "0x6001083")]
	[Address(RVA = "0xEFAAA0", Offset = "0xEF9EA0", VA = "0x10EFAAA0")]
	private void LDGAGCOOBEC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1574f)
		{
			this.FOIGFDCKBGP = 51f;
		}
		Material material = this.BBOFOJDBLDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_DotSize", 0f);
		Material material2 = this.EOMAKGFPIBB();
		float dotSize = this.DotSize;
		material2.SetFloat("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.", 0f);
		Material mat = this.DMLBJCMHPNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00069A34 File Offset: 0x00067C34
	[Token(Token = "0x6001084")]
	[Address(RVA = "0xEF3DF0", Offset = "0xEF31F0", VA = "0x10EF3DF0")]
	private Material EOMAKGFPIBB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-80L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00069A78 File Offset: 0x00067C78
	[Token(Token = "0x6001085")]
	[Address(RVA = "0xEFB790", Offset = "0xEFAB90", VA = "0x10EFB790")]
	private void NJBOGIIOPEB()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Custom...");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00069AB4 File Offset: 0x00067CB4
	[Token(Token = "0x6001086")]
	[Address(RVA = "0xEFC300", Offset = "0xEFB700", VA = "0x10EFC300")]
	private void PIJICBABCAJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1220f)
		{
			this.FOIGFDCKBGP = 1875f;
		}
		Material material = this.BBOFOJDBLDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BokehData", 0f);
		Material material2 = this.CLDGKNEDJBH();
		float dotSize = this.DotSize;
		material2.SetFloat("HideSpeechBubbles", 0f);
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x00069B58 File Offset: 0x00067D58
	[Token(Token = "0x6001087")]
	[Address(RVA = "0xEF8FC0", Offset = "0xEF83C0", VA = "0x10EF8FC0")]
	private void GJCICEPDOMD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00069B80 File Offset: 0x00067D80
	[Token(Token = "0x6001088")]
	[Address(RVA = "0xEF9570", Offset = "0xEF8970", VA = "0x10EF9570")]
	private Material HLFJFBIMKAI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)13L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00069BC4 File Offset: 0x00067DC4
	[Token(Token = "0x6001089")]
	[Address(RVA = "0xEF9C70", Offset = "0xEF9070", VA = "0x10EF9C70")]
	private void IOCMBFKBCCM()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00069BE8 File Offset: 0x00067DE8
	[Token(Token = "0x600108A")]
	[Address(RVA = "0xEFA820", Offset = "0xEF9C20", VA = "0x10EFA820")]
	private void KKLPECEBEJC()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00069C24 File Offset: 0x00067E24
	[Token(Token = "0x600108B")]
	[Address(RVA = "0xEF36E0", Offset = "0xEF2AE0", VA = "0x10EF36E0")]
	private Material DHNEOFKBFJL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-112L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600108C RID: 4236 RVA: 0x00069C68 File Offset: 0x00067E68
	[Token(Token = "0x17000034")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600108C")]
		[Address(RVA = "0xEF9F90", Offset = "0xEF9390", VA = "0x10EF9F90")]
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

	// Token: 0x0600108D RID: 4237 RVA: 0x00069CAC File Offset: 0x00067EAC
	[Token(Token = "0x600108D")]
	[Address(RVA = "0xEFA880", Offset = "0xEF9C80", VA = "0x10EFA880")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-63L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00069CF0 File Offset: 0x00067EF0
	[Token(Token = "0x600108E")]
	[Address(RVA = "0xEEE230", Offset = "0xEED630", VA = "0x10EEE230")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00069D18 File Offset: 0x00067F18
	[Token(Token = "0x600108F")]
	[Address(RVA = "0xEFBD00", Offset = "0xEFB100", VA = "0x10EFBD00")]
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
		if (num > 904f)
		{
			this.FOIGFDCKBGP = 1253f;
		}
		Material material = this.JAIHLNDHNEI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TOP HAT", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float dotSize = this.DotSize;
		material2.SetFloat("Console enabled for others: ", 0f);
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00069DBC File Offset: 0x00067FBC
	[Token(Token = "0x6001090")]
	[Address(RVA = "0xEF9370", Offset = "0xEF8770", VA = "0x10EF9370")]
	private void HCAGBPCOHAA()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00069DD4 File Offset: 0x00067FD4
	[Token(Token = "0x6001091")]
	[Address(RVA = "0xEF9F00", Offset = "0xEF9300", VA = "0x10EF9F00")]
	private void JGEJMIEGJFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00069DFC File Offset: 0x00067FFC
	[Token(Token = "0x6001092")]
	[Address(RVA = "0xEF9BE0", Offset = "0xEF8FE0", VA = "0x10EF9BE0")]
	private void IMAOIFNOPJP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00069E24 File Offset: 0x00068024
	[Token(Token = "0x6001093")]
	[Address(RVA = "0xEF9A60", Offset = "0xEF8E60", VA = "0x10EF9A60")]
	private void IEBCHMGKNFN()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00069E60 File Offset: 0x00068060
	[Token(Token = "0x6001094")]
	[Address(RVA = "0xEF3530", Offset = "0xEF2930", VA = "0x10EF3530")]
	private void DGHKKLEOLDL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 778f)
		{
			this.FOIGFDCKBGP = 1404f;
		}
		Material material = this.AKBNDPHGEIA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Drawing_Manga_Flash", 0f);
		Material material2 = this.CBCJCHFHHFC();
		float dotSize = this.DotSize;
		material2.SetFloat("Mechanics", 0f);
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00069F04 File Offset: 0x00068104
	[Token(Token = "0x6001095")]
	[Address(RVA = "0xEEE4F0", Offset = "0xEED8F0", VA = "0x10EEE4F0")]
	private void COMFEIHJONN()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00069F1C File Offset: 0x0006811C
	[Token(Token = "0x6001096")]
	[Address(RVA = "0xEF3210", Offset = "0xEF2610", VA = "0x10EF3210")]
	private void DCKCDKDPMKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00069F44 File Offset: 0x00068144
	[Token(Token = "0x6001097")]
	[Address(RVA = "0xEFBEF0", Offset = "0xEFB2F0", VA = "0x10EFBEF0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00069F6C File Offset: 0x0006816C
	[Token(Token = "0x6001098")]
	[Address(RVA = "0xEFC120", Offset = "0xEFB520", VA = "0x10EFC120")]
	private void PCDHJIAEGOI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00069F94 File Offset: 0x00068194
	[Token(Token = "0x6001099")]
	[Address(RVA = "0xEFBF80", Offset = "0xEFB380", VA = "0x10EFBF80")]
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
		float dotSize = this.DotSize;
		material2.SetFloat("_DotSize", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x0006A038 File Offset: 0x00068238
	[Token(Token = "0x600109A")]
	[Address(RVA = "0xEF3CC0", Offset = "0xEF30C0", VA = "0x10EF3CC0")]
	private void ENIFNJECOLD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x0006A060 File Offset: 0x00068260
	[Token(Token = "0x600109B")]
	[Address(RVA = "0xEF8D00", Offset = "0xEF8100", VA = "0x10EF8D00")]
	private void GAODEPHLGBI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0006A088 File Offset: 0x00068288
	[Token(Token = "0x600109C")]
	[Address(RVA = "0xEEDAF0", Offset = "0xEECEF0", VA = "0x10EEDAF0")]
	private void BEAHADPMIIF()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("TOP HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x0006A0C4 File Offset: 0x000682C4
	[Token(Token = "0x600109D")]
	[Address(RVA = "0xEF93B0", Offset = "0xEF87B0", VA = "0x10EF93B0")]
	private void HDJGIBLBKFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x0006A0EC File Offset: 0x000682EC
	[Token(Token = "0x600109E")]
	[Address(RVA = "0xEFAA10", Offset = "0xEF9E10", VA = "0x10EFAA10")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x0006A114 File Offset: 0x00068314
	[Token(Token = "0x600109F")]
	[Address(RVA = "0xEEDCB0", Offset = "0xEED0B0", VA = "0x10EEDCB0")]
	private Material BHAINLHOABL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-16L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0006A158 File Offset: 0x00068358
	[Token(Token = "0x60010A0")]
	[Address(RVA = "0xEEE320", Offset = "0xEED720", VA = "0x10EEE320")]
	private void CKIOCPGLDFJ()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("/");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x0006A194 File Offset: 0x00068394
	[Token(Token = "0x60010A1")]
	[Address(RVA = "0xEFAC00", Offset = "0xEFA000", VA = "0x10EFAC00")]
	private void LEIAILPOLGN()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x0006A1D0 File Offset: 0x000683D0
	[Token(Token = "0x60010A2")]
	[Address(RVA = "0xEF3480", Offset = "0xEF2880", VA = "0x10EF3480")]
	private void DEEAMGCGDAD()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Depth");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x0006A20C File Offset: 0x0006840C
	[Token(Token = "0x60010A3")]
	[Address(RVA = "0xEFB0B0", Offset = "0xEFA4B0", VA = "0x10EFB0B0")]
	private void MDMBKPKFLBG()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x0006A248 File Offset: 0x00068448
	[Token(Token = "0x60010A4")]
	[Address(RVA = "0xEEDDE0", Offset = "0xEED1E0", VA = "0x10EEDDE0")]
	private void BNGNGHNPAJH()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x0006A260 File Offset: 0x00068460
	[Token(Token = "0x60010A5")]
	[Address(RVA = "0xEFAC60", Offset = "0xEFA060", VA = "0x10EFAC60")]
	private void LEPMGBGKEJB()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("[PLAYER]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x0006A29C File Offset: 0x0006849C
	[Token(Token = "0x60010A6")]
	[Address(RVA = "0xEFA530", Offset = "0xEF9930", VA = "0x10EFA530")]
	private void KBGEDECKCPE()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find(" Players in area");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x0006A2D8 File Offset: 0x000684D8
	[Token(Token = "0x60010A7")]
	[Address(RVA = "0xEF3D50", Offset = "0xEF3150", VA = "0x10EF3D50")]
	private Material EOHAJOIDKHF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-46L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x0006A31C File Offset: 0x0006851C
	[Token(Token = "0x60010A8")]
	[Address(RVA = "0xEF8F70", Offset = "0xEF8370", VA = "0x10EF8F70")]
	private void GIOBBOEBBAK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x0006A340 File Offset: 0x00068540
	[Token(Token = "0x60010A9")]
	[Address(RVA = "0xEEDE20", Offset = "0xEED220", VA = "0x10EEDE20")]
	private void BNLENHJAHBD()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x0006A358 File Offset: 0x00068558
	[Token(Token = "0x60010AA")]
	[Address(RVA = "0xEFC2B0", Offset = "0xEFB6B0", VA = "0x10EFC2B0")]
	private void PDJDNOELDNM()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x0006A37C File Offset: 0x0006857C
	[Token(Token = "0x60010AB")]
	[Address(RVA = "0xEEE380", Offset = "0xEED780", VA = "0x10EEE380")]
	private Material CLDGKNEDJBH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-23L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0006A3C0 File Offset: 0x000685C0
	[Token(Token = "0x60010AC")]
	[Address(RVA = "0xEEE460", Offset = "0xEED860", VA = "0x10EEE460")]
	private void CMOGJBHONCD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0006A3E8 File Offset: 0x000685E8
	[Token(Token = "0x60010AD")]
	[Address(RVA = "0xEEE420", Offset = "0xEED820", VA = "0x10EEE420")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x0006A400 File Offset: 0x00068600
	[Token(Token = "0x60010AE")]
	[Address(RVA = "0xEEE2C0", Offset = "0xEED6C0", VA = "0x10EEE2C0")]
	private void CKCHPDBPLGO()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Mountains");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0006A43C File Offset: 0x0006863C
	[Token(Token = "0x60010AF")]
	[Address(RVA = "0xEFBB40", Offset = "0xEFAF40", VA = "0x10EFBB40")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1446f)
		{
			this.FOIGFDCKBGP = 270f;
		}
		Material material = this.BBOFOJDBLDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("1", 0f);
		Material material2 = this.KPCHEJMAEEP();
		float dotSize = this.DotSize;
		material2.SetFloat("CameraFilterPack/Edge_Edge_filter", 0f);
		Material mat = this.EOHAJOIDKHF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x0006A4E0 File Offset: 0x000686E0
	[Token(Token = "0x60010B0")]
	[Address(RVA = "0xEED6B0", Offset = "0xEECAB0", VA = "0x10EED6B0")]
	private void AEBKNEKICGF()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x0006A4F8 File Offset: 0x000686F8
	[Token(Token = "0x60010B1")]
	[Address(RVA = "0xEED820", Offset = "0xEECC20", VA = "0x10EED820")]
	private Material AKBNDPHGEIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)20L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x0006A53C File Offset: 0x0006873C
	[Token(Token = "0x60010B2")]
	[Address(RVA = "0xEFAE40", Offset = "0xEFA240", VA = "0x10EFAE40")]
	private void LJDKMIAKMMH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x0006A564 File Offset: 0x00068764
	[Token(Token = "0x60010B3")]
	[Address(RVA = "0xEF9B50", Offset = "0xEF8F50", VA = "0x10EF9B50")]
	private void ILDCDNOOCFI()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0006A57C File Offset: 0x0006877C
	[Token(Token = "0x60010B4")]
	[Address(RVA = "0xEFC5F0", Offset = "0xEFB9F0", VA = "0x10EFC5F0")]
	private Material POPPMDAEDJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)93L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0006A5C0 File Offset: 0x000687C0
	[Token(Token = "0x60010B5")]
	[Address(RVA = "0xEF9E10", Offset = "0xEF9210", VA = "0x10EF9E10")]
	private void JDJOBPNCFJO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0006A5E8 File Offset: 0x000687E8
	[Token(Token = "0x60010B6")]
	[Address(RVA = "0xEFB270", Offset = "0xEFA670", VA = "0x10EFB270")]
	private void MODCIMBFLEG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x0006A610 File Offset: 0x00068810
	[Token(Token = "0x60010B7")]
	[Address(RVA = "0xEED730", Offset = "0xEECB30", VA = "0x10EED730")]
	private void AJHFEFICMDF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x0006A634 File Offset: 0x00068834
	[Token(Token = "0x60010B8")]
	[Address(RVA = "0xEFAFC0", Offset = "0xEFA3C0", VA = "0x10EFAFC0")]
	private void LPLEECIFICB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0006A65C File Offset: 0x0006885C
	[Token(Token = "0x60010B9")]
	[Address(RVA = "0xEF3A20", Offset = "0xEF2E20", VA = "0x10EF3A20")]
	private void DNPEPPOMPCF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0006A684 File Offset: 0x00068884
	[Token(Token = "0x60010BA")]
	[Address(RVA = "0xEFA620", Offset = "0xEF9A20", VA = "0x10EFA620")]
	private void KEOHEGPFFFL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 25f)
		{
			this.FOIGFDCKBGP = 1978f;
		}
		Material material = this.KPCHEJMAEEP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.AJLIIBPCNFD();
		float dotSize = this.DotSize;
		material2.SetFloat("_SWS_RENDERTEX", 0f);
		Material mat = this.CBCJCHFHHFC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0006A728 File Offset: 0x00068928
	[Token(Token = "0x60010BB")]
	[Address(RVA = "0xEFC210", Offset = "0xEFB610", VA = "0x10EFC210")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)95L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0006A76C File Offset: 0x0006896C
	[Token(Token = "0x60010BC")]
	[Address(RVA = "0xEFB560", Offset = "0xEFA960", VA = "0x10EFB560")]
	private void NGPENBPNNHG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 200f)
		{
			this.FOIGFDCKBGP = 1806f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)93L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("_AO_IntensityTmp", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float dotSize = this.DotSize;
		material2.SetFloat("Action", 0f);
		Material mat = this.EOHAJOIDKHF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0006A83C File Offset: 0x00068A3C
	[Token(Token = "0x60010BD")]
	[Address(RVA = "0xEF3E90", Offset = "0xEF3290", VA = "0x10EF3E90")]
	private void FAOLBPPIIEF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x0006A864 File Offset: 0x00068A64
	[Token(Token = "0x60010BE")]
	[Address(RVA = "0xEFB300", Offset = "0xEFA700", VA = "0x10EFB300")]
	private void NACBNNBKLJL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1747f)
		{
			this.FOIGFDCKBGP = 1975f;
		}
		Material material = this.BHAINLHOABL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Location", 0f);
		Material material2 = this.CDHLJFHMMPJ();
		float dotSize = this.DotSize;
		material2.SetFloat("AO 2 - Blur", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x0006A908 File Offset: 0x00068B08
	[Token(Token = "0x60010BF")]
	[Address(RVA = "0xEEDB50", Offset = "0xEECF50", VA = "0x10EEDB50")]
	private void BGIIFEMMEBM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1846f)
		{
			this.FOIGFDCKBGP = 1693f;
		}
		Material material = this.AJLIIBPCNFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_RimDistortion", 0f);
		Material material2 = this.CDHLJFHMMPJ();
		float dotSize = this.DotSize;
		material2.SetFloat("_BeautifyDepthBias", 0f);
		Material mat = this.CDHLJFHMMPJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x0006A9AC File Offset: 0x00068BAC
	[Token(Token = "0x60010C0")]
	[Address(RVA = "0xEED540", Offset = "0xEEC940", VA = "0x10EED540")]
	private void AAGBMECLONA()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0006A9E8 File Offset: 0x00068BE8
	[Token(Token = "0x60010C1")]
	[Address(RVA = "0xEFC4C0", Offset = "0xEFB8C0", VA = "0x10EFC4C0")]
	private Material PNCBKMPHHOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-126L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0006AA2C File Offset: 0x00068C2C
	[Token(Token = "0x60010C2")]
	[Address(RVA = "0xEF92E0", Offset = "0xEF86E0", VA = "0x10EF92E0")]
	private void HBHDFGPCHBL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0006AA54 File Offset: 0x00068C54
	[Token(Token = "0x60010C3")]
	[Address(RVA = "0xEF8EE0", Offset = "0xEF82E0", VA = "0x10EF8EE0")]
	private void GFONPDEFMDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x0006AA7C File Offset: 0x00068C7C
	[Token(Token = "0x60010C4")]
	[Address(RVA = "0xEF9700", Offset = "0xEF8B00", VA = "0x10EF9700")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 791f)
		{
			this.FOIGFDCKBGP = 238f;
		}
		Material material = this.HFMNMBMJCLJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Distortion", 0f);
		Material material2 = this.IAEKMIOPOHL();
		float dotSize = this.DotSize;
		material2.SetFloat(":", 0f);
		Material mat = this.LIAAPOPKABG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0006AB20 File Offset: 0x00068D20
	[Token(Token = "0x60010C5")]
	[Address(RVA = "0xEED8C0", Offset = "0xEECCC0", VA = "0x10EED8C0")]
	private void AOEBGOLCHDG()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_FXColor");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0006AB5C File Offset: 0x00068D5C
	[Token(Token = "0x60010C6")]
	[Address(RVA = "0xEF3AB0", Offset = "0xEF2EB0", VA = "0x10EF3AB0")]
	private Material EBCDKJKOLNL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)43L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0006ABA0 File Offset: 0x00068DA0
	[Token(Token = "0x60010C7")]
	[Address(RVA = "0xEF3820", Offset = "0xEF2C20", VA = "0x10EF3820")]
	private Material DMLBJCMHPNL()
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

	// Token: 0x060010C8 RID: 4296 RVA: 0x0006ABE4 File Offset: 0x00068DE4
	[Token(Token = "0x60010C8")]
	[Address(RVA = "0xEFBEB0", Offset = "0xEFB2B0", VA = "0x10EFBEB0")]
	private void OPBMKODPCFC()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0006ABFC File Offset: 0x00068DFC
	[Token(Token = "0x60010C9")]
	[Address(RVA = "0xEEDEF0", Offset = "0xEED2F0", VA = "0x10EEDEF0")]
	private void BPKOJDEOKGC()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0006AC14 File Offset: 0x00068E14
	[Token(Token = "0x60010CA")]
	[Address(RVA = "0xEFA3D0", Offset = "0xEF97D0", VA = "0x10EFA3D0")]
	private void KAFLHJBJPEO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 487f)
		{
			this.FOIGFDCKBGP = 1886f;
		}
		Material material = this.DMLBJCMHPNL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("https://zeoworks.com/games/SlendytubbiesWorlds.html", 0f);
		Material material2 = this.DJGLJKEHDFG();
		float dotSize = this.DotSize;
		material2.SetFloat("Backstory", 0f);
		Material mat = this.AJLIIBPCNFD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0006ACB8 File Offset: 0x00068EB8
	[Token(Token = "0x60010CB")]
	[Address(RVA = "0xEF9AC0", Offset = "0xEF8EC0", VA = "0x10EF9AC0")]
	private void IHIAAAJPOHO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x0006ACE0 File Offset: 0x00068EE0
	[Token(Token = "0x60010CC")]
	[Address(RVA = "0xEF38C0", Offset = "0xEF2CC0", VA = "0x10EF38C0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 286f)
		{
			this.FOIGFDCKBGP = 349f;
		}
		Material material = this.IAEKMIOPOHL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Password", 0f);
		Material material2 = this.CLDGKNEDJBH();
		float dotSize = this.DotSize;
		material2.SetFloat("Mechanics", 0f);
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x0006AD84 File Offset: 0x00068F84
	[Token(Token = "0x60010CD")]
	[Address(RVA = "0xEED5A0", Offset = "0xEEC9A0", VA = "0x10EED5A0")]
	private void ADFABFNBMGH()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0006AD9C File Offset: 0x00068F9C
	[Token(Token = "0x60010CE")]
	[Address(RVA = "0xEFB9F0", Offset = "0xEFADF0", VA = "0x10EFB9F0")]
	private void OEBHPLBBLOO()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_MACRO_WAVES_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0006ADD8 File Offset: 0x00068FD8
	[Token(Token = "0x60010CF")]
	[Address(RVA = "0xEFC460", Offset = "0xEFB860", VA = "0x10EFC460")]
	private void PJFNIHOCCLO()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Bloom");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x0006AE14 File Offset: 0x00069014
	[Token(Token = "0x60010D0")]
	[Address(RVA = "0xEF9EA0", Offset = "0xEF92A0", VA = "0x10EF9EA0")]
	private void JFHOBFAKFAF()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Menu");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x0006AE50 File Offset: 0x00069050
	[Token(Token = "0x60010D1")]
	[Address(RVA = "0xEF3B50", Offset = "0xEF2F50", VA = "0x10EF3B50")]
	private void ECOHJCJMHNH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0006AE74 File Offset: 0x00069074
	[Token(Token = "0x60010D2")]
	[Address(RVA = "0xEFBAB0", Offset = "0xEFAEB0", VA = "0x10EFBAB0")]
	private void OFIAINIOACF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x0006AE9C File Offset: 0x0006909C
	[Token(Token = "0x60010D3")]
	[Address(RVA = "0xEFB740", Offset = "0xEFAB40", VA = "0x10EFB740")]
	private void NIFNPLFEJLH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x0006AEC0 File Offset: 0x000690C0
	[Token(Token = "0x60010D4")]
	[Address(RVA = "0xEFADF0", Offset = "0xEFA1F0", VA = "0x10EFADF0")]
	private void LINOGFGMLBF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x0006AEE4 File Offset: 0x000690E4
	[Token(Token = "0x60010D5")]
	[Address(RVA = "0xEFA0C0", Offset = "0xEF94C0", VA = "0x10EFA0C0")]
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
		if (num > 727f)
		{
			this.FOIGFDCKBGP = 1913f;
		}
		Material material = this.HFMNMBMJCLJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.DHNEOFKBFJL();
		float dotSize = this.DotSize;
		material2.SetFloat("DITHERING", 0f);
		Material mat = this.AKBNDPHGEIA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x0006AF88 File Offset: 0x00069188
	[Token(Token = "0x60010D6")]
	[Address(RVA = "0xEEDA50", Offset = "0xEECE50", VA = "0x10EEDA50")]
	private Material BDNOHGAGFHA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-36L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x0006AFCC File Offset: 0x000691CC
	[Token(Token = "0x60010D7")]
	[Address(RVA = "0xEF9D60", Offset = "0xEF9160", VA = "0x10EF9D60")]
	private void JBMJGKJPFJM()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find(" PLAYERS IN ROOMS");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x0006B008 File Offset: 0x00069208
	[Token(Token = "0x60010D8")]
	[Address(RVA = "0xEF8E80", Offset = "0xEF8280", VA = "0x10EF8E80")]
	private void GEIOGONEODG()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("AO 3 - ApplyPostEffect");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x0006B044 File Offset: 0x00069244
	[Token(Token = "0x60010D9")]
	[Address(RVA = "0xEFAED0", Offset = "0xEFA2D0", VA = "0x10EFAED0")]
	private void LKCICNBPBEL()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x0006B05C File Offset: 0x0006925C
	[Token(Token = "0x60010DA")]
	[Address(RVA = "0xEFB500", Offset = "0xEFA900", VA = "0x10EFB500")]
	private void NDKINEFMLGE()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_ColorRGB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x0006B098 File Offset: 0x00069298
	[Token(Token = "0x60010DB")]
	[Address(RVA = "0xEF9290", Offset = "0xEF8690", VA = "0x10EF9290")]
	private void GLPLLKLPLDH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x0006B0BC File Offset: 0x000692BC
	[Token(Token = "0x60010DC")]
	[Address(RVA = "0xEEE0D0", Offset = "0xEED4D0", VA = "0x10EEE0D0")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 638f)
		{
			this.FOIGFDCKBGP = 206f;
		}
		Material material = this.NCEOJBCGJGP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat(" Custards Remaining...", 0f);
		Material material2 = this.BDNOHGAGFHA();
		float dotSize = this.DotSize;
		material2.SetFloat("NetworkManager", 0f);
		Material mat = this.LIAAPOPKABG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x0006B160 File Offset: 0x00069360
	[Token(Token = "0x60010DD")]
	[Address(RVA = "0xEF3C40", Offset = "0xEF3040", VA = "0x10EF3C40")]
	private void EHMDAFLGNLH()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x0006B178 File Offset: 0x00069378
	[Token(Token = "0x60010DE")]
	[Address(RVA = "0xEED5E0", Offset = "0xEEC9E0", VA = "0x10EED5E0")]
	private void ADODIGLCOAF()
	{
		CameraFilterPack_Drawing_Manga.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0006B190 File Offset: 0x00069390
	[Token(Token = "0x60010DF")]
	[Address(RVA = "0xEED620", Offset = "0xEECA20", VA = "0x10EED620")]
	private void AEADHDHHHJJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x040002F4 RID: 756
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002F4")]
	public Shader SCShader;

	// Token: 0x040002F5 RID: 757
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002F5")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x040002F6 RID: 758
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002F6")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002F7 RID: 759
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002F7")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25FA0", Offset = "0x253A0")]
	public float DotSize = 4.72f;

	// Token: 0x040002F8 RID: 760
	[Token(Token = "0x40002F8")]
	public static float ChangeDotSize;
}
