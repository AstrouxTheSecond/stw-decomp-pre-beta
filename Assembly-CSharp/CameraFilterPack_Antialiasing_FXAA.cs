using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000054 RID: 84
[Token(Token = "0x2000054")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x25B20", Offset = "0x24F20")]
public class CameraFilterPack_Antialiasing_FXAA : MonoBehaviour
{
	// Token: 0x06000C29 RID: 3113 RVA: 0x00053EA0 File Offset: 0x000520A0
	[Token(Token = "0x6000C29")]
	[Address(RVA = "0xCB0C30", Offset = "0xCB0030", VA = "0x10CB0C30")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x00053EC8 File Offset: 0x000520C8
	[Token(Token = "0x6000C2A")]
	[Address(RVA = "0xCB0180", Offset = "0xCAF580", VA = "0x10CB0180")]
	private Material CLDGKNEDJBH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)41L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00053F0C File Offset: 0x0005210C
	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0xCB2460", Offset = "0xCB1860", VA = "0x10CB2460")]
	private void OPPKCEDIJGB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 344f)
		{
			this.FOIGFDCKBGP = 808f;
		}
		Material material = this.ECLMBNABPOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Terrain", 0f);
		Material material2 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.FOPJDCHLMCA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C2C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HCNAMBEKLPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C2D")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GOPALOMOILE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00053FA8 File Offset: 0x000521A8
	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void JKIJHMBCDKO()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00053FC8 File Offset: 0x000521C8
	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void GHMFGJIKOAH()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00053FE8 File Offset: 0x000521E8
	[Token(Token = "0x6000C30")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void LKICKCEDLPI()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x00054008 File Offset: 0x00052208
	[Token(Token = "0x6000C31")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void KIIJGKFPFOD()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00054028 File Offset: 0x00052228
	[Token(Token = "0x6000C32")]
	[Address(RVA = "0xCAFFA0", Offset = "0xCAF3A0", VA = "0x10CAFFA0")]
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
		if (num > 147f)
		{
			this.FOIGFDCKBGP = 1579f;
		}
		Material material = this.ECPCEMBPODG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_FadeFX", 0f);
		Material material2 = this.PKAHBNKAOGK();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x000540C4 File Offset: 0x000522C4
	[Token(Token = "0x6000C33")]
	[Address(RVA = "0xCB2330", Offset = "0xCB1730", VA = "0x10CB2330")]
	private void NNLLFLNCCKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x000540EC File Offset: 0x000522EC
	[Token(Token = "0x6000C34")]
	[Address(RVA = "0xCAFF10", Offset = "0xCAF310", VA = "0x10CAFF10")]
	private void BNADOBELFCG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x00054114 File Offset: 0x00052314
	[Token(Token = "0x6000C35")]
	[Address(RVA = "0xCB26D0", Offset = "0xCB1AD0", VA = "0x10CB26D0")]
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
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x000541B0 File Offset: 0x000523B0
	[Token(Token = "0x6000C36")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void APLHJHIMOAH()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x000541D0 File Offset: 0x000523D0
	[Token(Token = "0x6000C37")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void AAGBMECLONA()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C38")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GBPJKGGHCFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C39")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HMGFDCPGLNF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x000541F0 File Offset: 0x000523F0
	[Token(Token = "0x6000C3A")]
	[Address(RVA = "0xCB0220", Offset = "0xCAF620", VA = "0x10CB0220")]
	private void DADCGLJJDJM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 955f)
		{
			this.FOIGFDCKBGP = 531f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)92L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("MRTBlending", 0f);
		Material material2 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)27L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x000542E4 File Offset: 0x000524E4
	[Token(Token = "0x6000C3B")]
	[Address(RVA = "0xCB0590", Offset = "0xCAF990", VA = "0x10CB0590")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0005430C File Offset: 0x0005250C
	[Token(Token = "0x6000C3C")]
	[Address(RVA = "0xCB2200", Offset = "0xCB1600", VA = "0x10CB2200")]
	private void NEFMIPCAHGI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00054334 File Offset: 0x00052534
	[Token(Token = "0x6000C3D")]
	[Address(RVA = "0xCB1850", Offset = "0xCB0C50", VA = "0x10CB1850")]
	private Material KALIKLJGAAD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-62L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C3E")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C3F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IFKACGOKHNF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00054378 File Offset: 0x00052578
	[Token(Token = "0x6000C40")]
	[Address(RVA = "0xCB17C0", Offset = "0xCB0BC0", VA = "0x10CB17C0")]
	private void JPILGBFLAHE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x000543A0 File Offset: 0x000525A0
	[Token(Token = "0x6000C41")]
	[Address(RVA = "0xCB09E0", Offset = "0xCAFDE0", VA = "0x10CB09E0")]
	private void EJJFEMFINGL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1679f)
		{
			this.FOIGFDCKBGP = 944f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionRefraction", 0f);
		Material material2 = this.MJGLPAOEGPA();
		int width = Screen.width;
		int height = Screen.height;
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)41L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x00054468 File Offset: 0x00052668
	[Token(Token = "0x6000C42")]
	[Address(RVA = "0xCB1060", Offset = "0xCB0460", VA = "0x10CB1060")]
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
		if (num > 739f)
		{
			this.FOIGFDCKBGP = 1205f;
		}
		Material material = this.PPGMLNNCJBD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[ACTOR]", 0f);
		Material material2 = this.GJLMAMHDLEB();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MJGLPAOEGPA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00054504 File Offset: 0x00052704
	[Token(Token = "0x17000027")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000C43")]
		[Address(RVA = "0xCB1540", Offset = "0xCB0940", VA = "0x10CB1540")]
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

	// Token: 0x06000C44 RID: 3140 RVA: 0x00054548 File Offset: 0x00052748
	[Token(Token = "0x6000C44")]
	[Address(RVA = "0xCB0F20", Offset = "0xCB0320", VA = "0x10CB0F20")]
	private Material GJLMAMHDLEB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)116L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x0005458C File Offset: 0x0005278C
	[Token(Token = "0x6000C45")]
	[Address(RVA = "0x48B3A0", Offset = "0x48A7A0", VA = "0x1048B3A0")]
	public CameraFilterPack_Antialiasing_FXAA()
	{
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x000545A4 File Offset: 0x000527A4
	[Token(Token = "0x6000C46")]
	[Address(RVA = "0xCAF9A0", Offset = "0xCAEDA0", VA = "0x10CAF9A0")]
	private void AEKIKCCFKOB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x000545CC File Offset: 0x000527CC
	[Token(Token = "0x6000C47")]
	[Address(RVA = "0xCB29E0", Offset = "0xCB1DE0", VA = "0x10CB29E0")]
	private Material PPGMLNNCJBD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-68L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00054610 File Offset: 0x00052810
	[Token(Token = "0x6000C48")]
	[Address(RVA = "0xCB0E00", Offset = "0xCB0200", VA = "0x10CB0E00")]
	private void GCGFJMNAEDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C49")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void POMGEOOFPFB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x00054638 File Offset: 0x00052838
	[Token(Token = "0x6000C4A")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void BPINOALOAMP()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x00054658 File Offset: 0x00052858
	[Token(Token = "0x6000C4B")]
	[Address(RVA = "0xCB1D20", Offset = "0xCB1120", VA = "0x10CB1D20")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x00054680 File Offset: 0x00052880
	[Token(Token = "0x6000C4C")]
	[Address(RVA = "0xCAFA60", Offset = "0xCAEE60", VA = "0x10CAFA60")]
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
		if (num > 301f)
		{
			this.FOIGFDCKBGP = 1531f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerData", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)12L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		int width = Screen.width;
		int height = Screen.height;
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)-39L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x00054774 File Offset: 0x00052974
	[Token(Token = "0x6000C4D")]
	[Address(RVA = "0xCB2640", Offset = "0xCB1A40", VA = "0x10CB2640")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C4E")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EBAMGIDGOOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C4F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HJAODGHIBCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x0005479C File Offset: 0x0005299C
	[Token(Token = "0x6000C50")]
	[Address(RVA = "0xCB20C0", Offset = "0xCB14C0", VA = "0x10CB20C0")]
	private Material MJGLPAOEGPA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-102L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x000547E0 File Offset: 0x000529E0
	[Token(Token = "0x6000C51")]
	[Address(RVA = "0xCB28B0", Offset = "0xCB1CB0", VA = "0x10CB28B0")]
	private void PBMHAHCNLLF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x00054808 File Offset: 0x00052A08
	[Token(Token = "0x6000C52")]
	[Address(RVA = "0xCB0FC0", Offset = "0xCB03C0", VA = "0x10CB0FC0")]
	private Material GLLCIFEFMDE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-65L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x0005484C File Offset: 0x00052A4C
	[Token(Token = "0x6000C53")]
	[Address(RVA = "0xCB2160", Offset = "0xCB1560", VA = "0x10CB2160")]
	private Material MNAHOCOHHIM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)12L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x00054890 File Offset: 0x00052A90
	[Token(Token = "0x6000C54")]
	[Address(RVA = "0xCB15E0", Offset = "0xCB09E0", VA = "0x10CB15E0")]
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
		if (num > 314f)
		{
			this.FOIGFDCKBGP = 408f;
		}
		Material material = this.MJGLPAOEGPA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.FOPJDCHLMCA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GJLMAMHDLEB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0005492C File Offset: 0x00052B2C
	[Token(Token = "0x6000C55")]
	[Address(RVA = "0xCB1E40", Offset = "0xCB1240", VA = "0x10CB1E40")]
	private Material MDAPMLMGOCJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x00054970 File Offset: 0x00052B70
	[Token(Token = "0x6000C56")]
	[Address(RVA = "0xCB23C0", Offset = "0xCB17C0", VA = "0x10CB23C0")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-103L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x000549B4 File Offset: 0x00052BB4
	[Token(Token = "0x6000C57")]
	[Address(RVA = "0xCB08A0", Offset = "0xCAFCA0", VA = "0x10CB08A0")]
	private Material ECPCEMBPODG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)85L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x000549F8 File Offset: 0x00052BF8
	[Token(Token = "0x6000C58")]
	[Address(RVA = "0xCB0E90", Offset = "0xCB0290", VA = "0x10CB0E90")]
	private void GJCICEPDOMD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x00054A20 File Offset: 0x00052C20
	[Token(Token = "0x6000C59")]
	[Address(RVA = "0xCB04F0", Offset = "0xCAF8F0", VA = "0x10CB04F0")]
	private Material DECPOPMJJPF()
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

	// Token: 0x06000C5A RID: 3162 RVA: 0x00054A64 File Offset: 0x00052C64
	[Token(Token = "0x6000C5A")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void FJFCFPLLHHK()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C5B")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void AOGOOHCJHEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x00054A84 File Offset: 0x00052C84
	[Token(Token = "0x6000C5C")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void OFEEACNPCAJ()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x00054AA4 File Offset: 0x00052CA4
	[Token(Token = "0x6000C5D")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void KHCFIHLCDNF()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x00054AC4 File Offset: 0x00052CC4
	[Token(Token = "0x6000C5E")]
	[Address(RVA = "0xCB14A0", Offset = "0xCB08A0", VA = "0x10CB14A0")]
	private Material JFIKMFAFHGF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)27L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C5F RID: 3167 RVA: 0x00054B08 File Offset: 0x00052D08
	[Token(Token = "0x6000C5F")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void BMCPMLOCEKI()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C60 RID: 3168 RVA: 0x00054B28 File Offset: 0x00052D28
	[Token(Token = "0x6000C60")]
	[Address(RVA = "0xCB2940", Offset = "0xCB1D40", VA = "0x10CB2940")]
	private Material PKAHBNKAOGK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-106L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x00054B6C File Offset: 0x00052D6C
	[Token(Token = "0x6000C61")]
	[Address(RVA = "0xCB2290", Offset = "0xCB1690", VA = "0x10CB2290")]
	private Material NJBGFEKDLNB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)92L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C62")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NIFNPLFEJLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x00054BB0 File Offset: 0x00052DB0
	[Token(Token = "0x6000C63")]
	[Address(RVA = "0xCB1C90", Offset = "0xCB1090", VA = "0x10CB1C90")]
	private void LIJCNPCFCKH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x00054BD8 File Offset: 0x00052DD8
	[Token(Token = "0x6000C64")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void GENMHOHMCPA()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C65")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void PDPEGBKPMOB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x00054BF8 File Offset: 0x00052DF8
	[Token(Token = "0x6000C66")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void DEKNIDFFEKB()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C67")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void ILHALAAMGPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00054C18 File Offset: 0x00052E18
	[Token(Token = "0x6000C68")]
	[Address(RVA = "0xCB0620", Offset = "0xCAFA20", VA = "0x10CB0620")]
	private void EBKCOAGKMDN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1693f)
		{
			this.FOIGFDCKBGP = 1821f;
		}
		Material material = this.DECPOPMJJPF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command RequestActorID called on client.", 0f);
		Material material2 = this.FOPJDCHLMCA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C69")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KLOEHMMCKOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x00054CB4 File Offset: 0x00052EB4
	[Token(Token = "0x6000C6A")]
	[Address(RVA = "0xCB0CC0", Offset = "0xCB00C0", VA = "0x10CB0CC0")]
	private Material FOPJDCHLMCA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-29L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00054CF8 File Offset: 0x00052EF8
	[Token(Token = "0x6000C6B")]
	[Address(RVA = "0xCB1EE0", Offset = "0xCB12E0", VA = "0x10CB1EE0")]
	private void MHBFFIEFPED(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1158f)
		{
			this.FOIGFDCKBGP = 230f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("HideChat", 0f);
		Material material2 = this.GLLCIFEFMDE();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x00054D94 File Offset: 0x00052F94
	[Token(Token = "0x6000C6C")]
	[Address(RVA = "0xCAFD30", Offset = "0xCAF130", VA = "0x10CAFD30")]
	private void BHCJMEFEDPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 632f)
		{
			this.FOIGFDCKBGP = 158f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Sandbox", 0f);
		Material material2 = this.PKAHBNKAOGK();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x00054E30 File Offset: 0x00053030
	[Token(Token = "0x6000C6D")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void IMNIMGPPHAL()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x00054E50 File Offset: 0x00053050
	[Token(Token = "0x6000C6E")]
	[Address(RVA = "0xCB1C00", Offset = "0xCB1000", VA = "0x10CB1C00")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C6F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KEHKOAKPFMA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x00054E78 File Offset: 0x00053078
	[Token(Token = "0x6000C70")]
	[Address(RVA = "0xCB0800", Offset = "0xCAFC00", VA = "0x10CB0800")]
	private Material ECLMBNABPOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)87L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x00054EBC File Offset: 0x000530BC
	[Token(Token = "0x6000C71")]
	[Address(RVA = "0xCB1DB0", Offset = "0xCB11B0", VA = "0x10CB1DB0")]
	private void MBDBLMJMMDM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C72")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NHBMDJHDCAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00054EE4 File Offset: 0x000530E4
	[Token(Token = "0x6000C73")]
	[Address(RVA = "0xCB1240", Offset = "0xCB0640", VA = "0x10CB1240")]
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
		if (num > 1095f)
		{
			this.FOIGFDCKBGP = 1649f;
		}
		Material material = this.PPGMLNNCJBD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::SetTeamID(System.Int32)", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-62L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00054FAC File Offset: 0x000531AC
	[Token(Token = "0x6000C74")]
	[Address(RVA = "0xCB18F0", Offset = "0xCB0CF0", VA = "0x10CB18F0")]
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
		if (num > 1225f)
		{
			this.FOIGFDCKBGP = 18f;
		}
		Material material = this.ECLMBNABPOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command RequestRandomTeleport called on client.", 0f);
		Material material2 = this.ECPCEMBPODG();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GLLCIFEFMDE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x00055048 File Offset: 0x00053248
	[Token(Token = "0x6000C75")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void DPBNPLIMMHG()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x00055068 File Offset: 0x00053268
	[Token(Token = "0x6000C76")]
	[Address(RVA = "0xCAF970", Offset = "0xCAED70", VA = "0x10CAF970")]
	private void Start()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x00055088 File Offset: 0x00053288
	[Token(Token = "0x6000C77")]
	[Address(RVA = "0xCB1B70", Offset = "0xCB0F70", VA = "0x10CB1B70")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x000550B0 File Offset: 0x000532B0
	[Token(Token = "0x6000C78")]
	[Address(RVA = "0xCB0940", Offset = "0xCAFD40", VA = "0x10CB0940")]
	private Material EDCDEKHGELF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-76L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x000550F4 File Offset: 0x000532F4
	[Token(Token = "0x6000C79")]
	[Address(RVA = "0xCB1AD0", Offset = "0xCB0ED0", VA = "0x10CB1AD0")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-99L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x00055138 File Offset: 0x00053338
	[Token(Token = "0x6000C7A")]
	[Address(RVA = "0xCB0D60", Offset = "0xCB0160", VA = "0x10CB0D60")]
	private Material GCBOMDPNCHC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)31L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C7B")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EDGPGGLMHAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0005517C File Offset: 0x0005337C
	[Token(Token = "0x6000C7C")]
	[Address(RVA = "0xCAFA30", Offset = "0xCAEE30", VA = "0x10CAFA30")]
	private void BNGAOCKMLAP()
	{
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x04000275 RID: 629
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000275")]
	public Shader SCShader;

	// Token: 0x04000276 RID: 630
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000276")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000277 RID: 631
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000277")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000278 RID: 632
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000278")]
	private Material LGOAMFKNNBF;
}
