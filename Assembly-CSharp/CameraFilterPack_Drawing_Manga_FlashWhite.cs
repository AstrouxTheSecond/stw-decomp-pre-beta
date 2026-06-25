using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000065 RID: 101
[Token(Token = "0x2000065")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26E60", Offset = "0x26260")]
public class CameraFilterPack_Drawing_Manga_FlashWhite : MonoBehaviour
{
	// Token: 0x060011C4 RID: 4548 RVA: 0x0006F778 File Offset: 0x0006D978
	[Token(Token = "0x60011C4")]
	[Address(RVA = "0xDF1EE0", Offset = "0xDF12E0", VA = "0x10DF1EE0")]
	private void BPENGEBLIKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0006F7A0 File Offset: 0x0006D9A0
	[Token(Token = "0x60011C5")]
	[Address(RVA = "0xDF2A20", Offset = "0xDF1E20", VA = "0x10DF2A20")]
	private void NIFNPLFEJLH()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0006F7EC File Offset: 0x0006D9EC
	[Token(Token = "0x60011C6")]
	[Address(RVA = "0xDF2BD0", Offset = "0xDF1FD0", VA = "0x10DF2BD0")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("ALERT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0006F848 File Offset: 0x0006DA48
	[Token(Token = "0x60011C7")]
	[Address(RVA = "0xDF2B30", Offset = "0xDF1F30", VA = "0x10DF2B30")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-94L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x0006F88C File Offset: 0x0006DA8C
	[Token(Token = "0x60011C8")]
	[Address(RVA = "0xDF2200", Offset = "0xDF1600", VA = "0x10DF2200")]
	private Material DEEJKIJDGHN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-52L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x0006F8D0 File Offset: 0x0006DAD0
	[Token(Token = "0x60011C9")]
	[Address(RVA = "0xDF1F70", Offset = "0xDF1370", VA = "0x10DF1F70")]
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
		if (num > 0f)
		{
			this.FOIGFDCKBGP = 1927f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Amplify Occlusion/Occlusion", 0f);
		Material material2 = this.BLCLMGFNGPK();
		float size = this.Size;
		material2.SetFloat("FurColorR", 0f);
		this.BLCLMGFNGPK().SetFloat("Player", 0f);
		Material material3 = this.BLCLMGFNGPK();
		float posX = this.PosX;
		material3.SetFloat("FOG_EXP", 0f);
		Material material4 = this.BLCLMGFNGPK();
		float posY = this.PosY;
		material4.SetFloat("", 0f);
		Material material5 = this.BLCLMGFNGPK();
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x0006F9D8 File Offset: 0x0006DBD8
	[Token(Token = "0x60011CA")]
	[Address(RVA = "0xDF2FE0", Offset = "0xDF23E0", VA = "0x10DF2FE0")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x060011CB RID: 4555 RVA: 0x0006FA00 File Offset: 0x0006DC00
	[Token(Token = "0x17000037")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60011CB")]
		[Address(RVA = "0xDF2400", Offset = "0xDF1800", VA = "0x10DF2400")]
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

	// Token: 0x060011CC RID: 4556 RVA: 0x0006FA44 File Offset: 0x0006DC44
	[Token(Token = "0x60011CC")]
	[Address(RVA = "0xDF2990", Offset = "0xDF1D90", VA = "0x10DF2990")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("Hidden/Post FX/Screen Space Reflection");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0006FAA0 File Offset: 0x0006DCA0
	[Token(Token = "0x60011CD")]
	[Address(RVA = "0xDF2CF0", Offset = "0xDF20F0", VA = "0x10DF2CF0")]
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
		float size = this.Size;
		material2.SetFloat("_Value", 0f);
		this.GGAPELFPMPD.SetFloat("_Value2", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("_Value3", 0f);
		Material material4 = this.GGAPELFPMPD;
		float posY = this.PosY;
		material4.SetFloat("_Value4", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0006FBA8 File Offset: 0x0006DDA8
	[Token(Token = "0x60011CE")]
	[Address(RVA = "0xDF22A0", Offset = "0xDF16A0", VA = "0x10DF22A0")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
	[Token(Token = "0x60011CF")]
	[Address(RVA = "0xDF2C60", Offset = "0xDF2060", VA = "0x10DF2C60")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x0006FC0C File Offset: 0x0006DE0C
	[Token(Token = "0x60011D0")]
	[Address(RVA = "0xDF2500", Offset = "0xDF1900", VA = "0x10DF2500")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1806f)
		{
			this.FOIGFDCKBGP = 1021f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-94L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("_BokehData", 0f);
		Material material2 = this.NODJJKKGIKG();
		float size = this.Size;
		material2.SetFloat("4", 0f);
		this.GGAPELFPMPD.SetFloat("_TimeX", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("INVASION", 0f);
		Material material4 = this.BLCLMGFNGPK();
		float posY = this.PosY;
		material4.SetFloat("JoinButton", 0f);
		Material material5 = this.BLCLMGFNGPK();
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material6 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material6;
			material6.hideFlags = (HideFlags)((ulong)-52L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x0006FD70 File Offset: 0x0006DF70
	[Token(Token = "0x60011D1")]
	[Address(RVA = "0xDF3100", Offset = "0xDF2500", VA = "0x10DF3100")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0006FDBC File Offset: 0x0006DFBC
	[Token(Token = "0x60011D2")]
	[Address(RVA = "0xDF2900", Offset = "0xDF1D00", VA = "0x10DF2900")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0006FDE4 File Offset: 0x0006DFE4
	[Token(Token = "0x60011D3")]
	[Address(RVA = "0xDF2F80", Offset = "0xDF2380", VA = "0x10DF2F80")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x0006FE20 File Offset: 0x0006E020
	[Token(Token = "0x60011D4")]
	[Address(RVA = "0xDF1DE0", Offset = "0xDF11E0", VA = "0x10DF1DE0")]
	private void BIDMALEOECC()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x0006FE5C File Offset: 0x0006E05C
	[Token(Token = "0x60011D5")]
	[Address(RVA = "0xDF2890", Offset = "0xDF1C90", VA = "0x10DF2890")]
	private void LBCJJLBBILI()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x0006FEA8 File Offset: 0x0006E0A8
	[Token(Token = "0x60011D6")]
	[Address(RVA = "0xDF3070", Offset = "0xDF2470", VA = "0x10DF3070")]
	private void Start()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Manga_FlashWhite");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x0006FF04 File Offset: 0x0006E104
	[Token(Token = "0x60011D7")]
	[Address(RVA = "0xDF3170", Offset = "0xDF2570", VA = "0x10DF3170")]
	public CameraFilterPack_Drawing_Manga_FlashWhite()
	{
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0006FF48 File Offset: 0x0006E148
	[Token(Token = "0x60011D8")]
	[Address(RVA = "0xDF1E40", Offset = "0xDF1240", VA = "0x10DF1E40")]
	private Material BLCLMGFNGPK()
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

	// Token: 0x060011D9 RID: 4569 RVA: 0x0006FF8C File Offset: 0x0006E18C
	[Token(Token = "0x60011D9")]
	[Address(RVA = "0xDF24A0", Offset = "0xDF18A0", VA = "0x10DF24A0")]
	private void KAPHLOMIHFN()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0006FFC8 File Offset: 0x0006E1C8
	[Token(Token = "0x60011DA")]
	[Address(RVA = "0xDF2300", Offset = "0xDF1700", VA = "0x10DF2300")]
	private void EPKEOFJMIAK()
	{
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("HideChat");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x00070024 File Offset: 0x0006E224
	[Token(Token = "0x60011DB")]
	[Address(RVA = "0xDF2390", Offset = "0xDF1790", VA = "0x10DF2390")]
	private void ILKDMKGCPMN()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_FlashWhite.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x00070070 File Offset: 0x0006E270
	[Token(Token = "0x60011DC")]
	[Address(RVA = "0xDF2A90", Offset = "0xDF1E90", VA = "0x10DF2A90")]
	private Material NODJJKKGIKG()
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

	// Token: 0x0400030A RID: 778
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400030A")]
	public Shader SCShader;

	// Token: 0x0400030B RID: 779
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400030B")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400030C RID: 780
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400030C")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400030D RID: 781
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400030D")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400030E RID: 782
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400030E")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
	public float Size = 1f;

	// Token: 0x0400030F RID: 783
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400030F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26DB0", Offset = "0x261B0")]
	public int Speed = (int)((ulong)5L);

	// Token: 0x04000310 RID: 784
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000310")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float PosX = 0.5f;

	// Token: 0x04000311 RID: 785
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000311")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float PosY = 0.5f;

	// Token: 0x04000312 RID: 786
	[Token(Token = "0x4000312")]
	public static float ChangeValue;

	// Token: 0x04000313 RID: 787
	[Token(Token = "0x4000313")]
	public static int ChangeValue2;

	// Token: 0x04000314 RID: 788
	[Token(Token = "0x4000314")]
	public static float ChangeValue3;

	// Token: 0x04000315 RID: 789
	[Token(Token = "0x4000315")]
	public static float ChangeValue4;
}
