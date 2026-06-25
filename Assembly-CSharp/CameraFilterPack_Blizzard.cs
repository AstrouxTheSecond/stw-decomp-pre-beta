using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000055 RID: 85
[Token(Token = "0x2000055")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x25B60", Offset = "0x24F60")]
public class CameraFilterPack_Blizzard : MonoBehaviour
{
	// Token: 0x06000C7D RID: 3197 RVA: 0x0005519C File Offset: 0x0005339C
	[Token(Token = "0x6000C7D")]
	[Address(RVA = "0xCB3950", Offset = "0xCB2D50", VA = "0x10CB3950")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)18L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x000551E0 File Offset: 0x000533E0
	[Token(Token = "0x6000C7E")]
	[Address(RVA = "0xCB3440", Offset = "0xCB2840", VA = "0x10CB3440")]
	private void MBPNGBNEMAB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1470f)
		{
			this.FOIGFDCKBGP = 1865f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Blue_R", 0f);
		Material material2 = this.GGAPELFPMPD;
		float speed = this._Speed;
		material2.SetFloat("_Unlit", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C7F")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NJBLDKFGIEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C80")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void JNCMMINFHPD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C81")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HDDNPPLHDLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0005528C File Offset: 0x0005348C
	[Token(Token = "0x6000C82")]
	[Address(RVA = "0x6A4C10", Offset = "0x6A4010", VA = "0x106A4C10")]
	public CameraFilterPack_Blizzard()
	{
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C83")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void ILPGCIGJFCD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x000552B0 File Offset: 0x000534B0
	[Token(Token = "0x6000C84")]
	[Address(RVA = "0xCB2FC0", Offset = "0xCB23C0", VA = "0x10CB2FC0")]
	private Material EFCLGAGNGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C85 RID: 3205 RVA: 0x000552F4 File Offset: 0x000534F4
	[Token(Token = "0x6000C85")]
	[Address(RVA = "0xCB2B20", Offset = "0xCB1F20", VA = "0x10CB2B20")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1203f)
		{
			this.FOIGFDCKBGP = 1694f;
		}
		Material material = this.CGAKEEBPJJM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::SyncForcedPosition(UnityEngine.Vector3)", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float speed = this._Speed;
		material2.SetFloat("_WaveFoam", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C86")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NIDAMJCDNAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x000553A0 File Offset: 0x000535A0
	[Token(Token = "0x6000C87")]
	[Address(RVA = "0xCB3C90", Offset = "0xCB3090", VA = "0x10CB3C90")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x000553E4 File Offset: 0x000535E4
	[Token(Token = "0x6000C88")]
	[Address(RVA = "0xCB3320", Offset = "0xCB2720", VA = "0x10CB3320")]
	private void LDGGALIDJLM()
	{
		UnityEngine.Object @object = Resources.Load("Map");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("System.Void Custard::RequestCollect()");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C89")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x00055418 File Offset: 0x00053618
	[Token(Token = "0x6000C8A")]
	[Address(RVA = "0xCB3B10", Offset = "0xCB2F10", VA = "0x10CB3B10")]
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
		float speed = this._Speed;
		material2.SetFloat("_Value", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x000554C4 File Offset: 0x000536C4
	[Token(Token = "0x6000C8B")]
	[Address(RVA = "0xCB33A0", Offset = "0xCB27A0", VA = "0x10CB33A0")]
	private Material LDLKOBCJPGN()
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

	// Token: 0x06000C8C RID: 3212 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C8C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FELDIFINPON()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C8D")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EBAMGIDGOOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x00055508 File Offset: 0x00053708
	[Token(Token = "0x6000C8E")]
	[Address(RVA = "0xCB39F0", Offset = "0xCB2DF0", VA = "0x10CB39F0")]
	private void OLFCCCMHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x00055530 File Offset: 0x00053730
	[Token(Token = "0x6000C8F")]
	[Address(RVA = "0xCB38D0", Offset = "0xCB2CD0", VA = "0x10CB38D0")]
	private void NPPKJHBNGHK()
	{
		UnityEngine.Object @object = Resources.Load("Player");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("GRAIN");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00055564 File Offset: 0x00053764
	[Token(Token = "0x6000C90")]
	[Address(RVA = "0xCB3A80", Offset = "0xCB2E80", VA = "0x10CB3A80")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0005558C File Offset: 0x0005378C
	[Token(Token = "0x6000C91")]
	[Address(RVA = "0xCB35C0", Offset = "0xCB29C0", VA = "0x10CB35C0")]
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
		if (num > 1425f)
		{
			this.FOIGFDCKBGP = 860f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-74L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float speed = this._Speed;
		lgoamfknnbf2.SetFloat("b", 0f);
		Material material3 = this.OBPDBMOIIIN();
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00055664 File Offset: 0x00053864
	[Token(Token = "0x17000028")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0xCB3060", Offset = "0xCB2460", VA = "0x10CB3060")]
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

	// Token: 0x06000C93 RID: 3219 RVA: 0x000556A8 File Offset: 0x000538A8
	[Token(Token = "0x6000C93")]
	[Address(RVA = "0xCB37C0", Offset = "0xCB2BC0", VA = "0x10CB37C0")]
	private void MGHKOGAMGGL()
	{
		UnityEngine.Object @object = Resources.Load("_TimeX");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("Command ToggleSandboxAccessForOthers called on client.");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x000556DC File Offset: 0x000538DC
	[Token(Token = "0x6000C94")]
	[Address(RVA = "0xCB2CA0", Offset = "0xCB20A0", VA = "0x10CB2CA0")]
	private void DADJDHLPIHF()
	{
		UnityEngine.Object @object = Resources.Load("OnMouseDown");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("Password");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x00055710 File Offset: 0x00053910
	[Token(Token = "0x6000C95")]
	[Address(RVA = "0xCB3840", Offset = "0xCB2C40", VA = "0x10CB3840")]
	private void NNLLFLNCCKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x00055738 File Offset: 0x00053938
	[Token(Token = "0x6000C96")]
	[Address(RVA = "0xCB2DC0", Offset = "0xCB21C0", VA = "0x10CB2DC0")]
	private void DEKNIDFFEKB()
	{
		UnityEngine.Object @object = Resources.Load("Sprint");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("_WaterShallowColor");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0005576C File Offset: 0x0005396C
	[Token(Token = "0x6000C97")]
	[Address(RVA = "0xCB2D20", Offset = "0xCB2120", VA = "0x10CB2D20")]
	private Material DECPOPMJJPF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-78L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x000557B0 File Offset: 0x000539B0
	[Token(Token = "0x6000C98")]
	[Address(RVA = "0xCB2E40", Offset = "0xCB2240", VA = "0x10CB2E40")]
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
		if (num > 1878f)
		{
			this.FOIGFDCKBGP = 1411f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Drawing_Toon", 0f);
		Material material2 = this.LDLKOBCJPGN();
		float speed = this._Speed;
		material2.SetFloat("Command RequestMovement called on client.", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0005585C File Offset: 0x00053A5C
	[Token(Token = "0x6000C99")]
	[Address(RVA = "0xCB3200", Offset = "0xCB2600", VA = "0x10CB3200")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x00055884 File Offset: 0x00053A84
	[Token(Token = "0x6000C9A")]
	[Address(RVA = "0xCB3D30", Offset = "0xCB3130", VA = "0x10CB3D30")]
	private void Start()
	{
		UnityEngine.Object @object = Resources.Load("CameraFilterPack_Blizzard1");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("CameraFilterPack/Blizzard");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x000558B8 File Offset: 0x00053AB8
	[Token(Token = "0x6000C9B")]
	[Address(RVA = "0xCB2A80", Offset = "0xCB1E80", VA = "0x10CB2A80")]
	private Material CGAKEEBPJJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-87L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x000558FC File Offset: 0x00053AFC
	[Token(Token = "0x6000C9C")]
	[Address(RVA = "0xCB3180", Offset = "0xCB2580", VA = "0x10CB3180")]
	private void JKKHPKBDGJE()
	{
		UnityEngine.Object @object = Resources.Load("HAT");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("RenderScale");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x00055930 File Offset: 0x00053B30
	[Token(Token = "0x6000C9D")]
	[Address(RVA = "0xCB3290", Offset = "0xCB2690", VA = "0x10CB3290")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x00055958 File Offset: 0x00053B58
	[Token(Token = "0x6000C9E")]
	[Address(RVA = "0xCB3100", Offset = "0xCB2500", VA = "0x10CB3100")]
	private void JKIJHMBCDKO()
	{
		UnityEngine.Object @object = Resources.Load("PlayerData");
		if (@object != 0)
		{
		}
		Shader shader = Shader.Find("_Worldspacetiling");
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
		}
	}

	// Token: 0x04000279 RID: 633
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000279")]
	public Shader SCShader;

	// Token: 0x0400027A RID: 634
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400027A")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400027B RID: 635
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400027B")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25C20", Offset = "0x25020")]
	public float _Speed = 1f;

	// Token: 0x0400027C RID: 636
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400027C")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400027D RID: 637
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400027D")]
	private Texture2D LGKFKNAOIPC;
}
