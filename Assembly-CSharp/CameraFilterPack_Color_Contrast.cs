using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200005A RID: 90
[Token(Token = "0x200005A")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26370", Offset = "0x25770")]
public class CameraFilterPack_Color_Contrast : MonoBehaviour
{
	// Token: 0x06000E0C RID: 3596 RVA: 0x0005DF4C File Offset: 0x0005C14C
	[Token(Token = "0x6000E0C")]
	[Address(RVA = "0xD60F80", Offset = "0xD60380", VA = "0x10D60F80")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0005DF70 File Offset: 0x0005C170
	[Token(Token = "0x6000E0D")]
	[Address(RVA = "0xD61250", Offset = "0xD60650", VA = "0x10D61250")]
	private Material GDLJALBBKHB()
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

	// Token: 0x06000E0E RID: 3598 RVA: 0x0005DFB4 File Offset: 0x0005C1B4
	[Token(Token = "0x6000E0E")]
	[Address(RVA = "0xD60E60", Offset = "0xD60260", VA = "0x10D60E60")]
	private void EOMBPJLJFCE()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0005DFCC File Offset: 0x0005C1CC
	[Token(Token = "0x6000E0F")]
	[Address(RVA = "0xD611C0", Offset = "0xD605C0", VA = "0x10D611C0")]
	private void GCGFJMNAEDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x0005DFF4 File Offset: 0x0005C1F4
	[Token(Token = "0x6000E10")]
	[Address(RVA = "0xD62270", Offset = "0xD61670", VA = "0x10D62270")]
	private void OLFCCCMHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0005E01C File Offset: 0x0005C21C
	[Token(Token = "0x6000E11")]
	[Address(RVA = "0xD61D20", Offset = "0xD61120", VA = "0x10D61D20")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1261f)
		{
			this.FOIGFDCKBGP = 102f;
		}
		Material material = this.NJBGFEKDLNB();
		float contrast = this.Contrast;
		material.SetFloat("", 0f);
		Material material2 = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material2.SetFloat("WorldName", 0f);
		Material material3 = this.BGMKEAIHOOD();
		Material mat = this.NJBGFEKDLNB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x0005E0CC File Offset: 0x0005C2CC
	[Token(Token = "0x6000E12")]
	[Address(RVA = "0xD62AC0", Offset = "0xD61EC0", VA = "0x10D62AC0")]
	private void PGHNMFHOFEP()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_EyeAdaptation");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x0005E108 File Offset: 0x0005C308
	[Token(Token = "0x6000E13")]
	[Address(RVA = "0xD612F0", Offset = "0xD606F0", VA = "0x10D612F0")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_Linecount");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0005E144 File Offset: 0x0005C344
	[Token(Token = "0x6000E14")]
	[Address(RVA = "0xD62300", Offset = "0xD61700", VA = "0x10D62300")]
	private void OPBMKODPCFC()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0005E15C File Offset: 0x0005C35C
	[Token(Token = "0x6000E15")]
	[Address(RVA = "0xD61490", Offset = "0xD60890", VA = "0x10D61490")]
	private void IBJJIEFGKKE()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0005E174 File Offset: 0x0005C374
	[Token(Token = "0x6000E16")]
	[Address(RVA = "0xD62C00", Offset = "0xD62000", VA = "0x10D62C00")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x0005E19C File Offset: 0x0005C39C
	[Token(Token = "0x6000E17")]
	[Address(RVA = "0xD60420", Offset = "0xD5F820", VA = "0x10D60420")]
	private void BNGNGHNPAJH()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0005E1B4 File Offset: 0x0005C3B4
	[Token(Token = "0x6000E18")]
	[Address(RVA = "0xD62340", Offset = "0xD61740", VA = "0x10D62340")]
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
		if (num > 187f)
		{
			this.FOIGFDCKBGP = 377f;
		}
		Material material = this.PDDBBFBENID();
		float contrast = this.Contrast;
		material.SetFloat("CameraFilterPack/Colors_Brightness", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)28L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("_MacroBlendDistance", 0f);
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)14L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Material lgoamfknnbf5 = this.LGOAMFKNNBF;
		bool flag4;
		if (flag4)
		{
			Material material4 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material4;
			material4.hideFlags = (HideFlags)((ulong)-95L);
		}
		Material lgoamfknnbf6 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf6);
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0005E2EC File Offset: 0x0005C4EC
	[Token(Token = "0x6000E19")]
	[Address(RVA = "0xD621B0", Offset = "0xD615B0", VA = "0x10D621B0")]
	private void OEBHPLBBLOO()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_Value2");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0005E328 File Offset: 0x0005C528
	[Token(Token = "0x6000E1A")]
	[Address(RVA = "0xD60250", Offset = "0xD5F650", VA = "0x10D60250")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0005E350 File Offset: 0x0005C550
	[Token(Token = "0x6000E1B")]
	[Address(RVA = "0xD61F90", Offset = "0xD61390", VA = "0x10D61F90")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0005E378 File Offset: 0x0005C578
	[Token(Token = "0x6000E1C")]
	[Address(RVA = "0xD62CF0", Offset = "0xD620F0", VA = "0x10D62CF0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x0005E39C File Offset: 0x0005C59C
	[Token(Token = "0x6000E1D")]
	[Address(RVA = "0xD61740", Offset = "0xD60B40", VA = "0x10D61740")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0005E3C0 File Offset: 0x0005C5C0
	[Token(Token = "0x6000E1E")]
	[Address(RVA = "0xD618C0", Offset = "0xD60CC0", VA = "0x10D618C0")]
	private void MBDBLMJMMDM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0005E3E8 File Offset: 0x0005C5E8
	[Token(Token = "0x6000E1F")]
	[Address(RVA = "0xD61610", Offset = "0xD60A10", VA = "0x10D61610")]
	private void ILPGCIGJFCD()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x0005E40C File Offset: 0x0005C60C
	[Token(Token = "0x6000E20")]
	[Address(RVA = "0xD601B0", Offset = "0xD5F5B0", VA = "0x10D601B0")]
	private Material AJIHAHCPJCD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)28L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x0005E450 File Offset: 0x0005C650
	[Token(Token = "0x6000E21")]
	[Address(RVA = "0xD61120", Offset = "0xD60520", VA = "0x10D61120")]
	private Material GCBOMDPNCHC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)14L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x0005E494 File Offset: 0x0005C694
	[Token(Token = "0x6000E22")]
	[Address(RVA = "0xD629A0", Offset = "0xD61DA0", VA = "0x10D629A0")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-47L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0005E4D8 File Offset: 0x0005C6D8
	[Token(Token = "0x6000E23")]
	[Address(RVA = "0xD62020", Offset = "0xD61420", VA = "0x10D62020")]
	private Material NJBGFEKDLNB()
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

	// Token: 0x06000E24 RID: 3620 RVA: 0x0005E51C File Offset: 0x0005C71C
	[Token(Token = "0x6000E24")]
	[Address(RVA = "0xD614D0", Offset = "0xD608D0", VA = "0x10D614D0")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-48L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x0005E560 File Offset: 0x0005C760
	[Token(Token = "0x6000E25")]
	[Address(RVA = "0xD619B0", Offset = "0xD60DB0", VA = "0x10D619B0")]
	private void MCACCFHMIIJ()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("s");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x0005E59C File Offset: 0x0005C79C
	[Token(Token = "0x6000E26")]
	[Address(RVA = "0xD60880", Offset = "0xD5FC80", VA = "0x10D60880")]
	private void DDHMCFAEEDB()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("__WaterReflection");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x0005E5D8 File Offset: 0x0005C7D8
	[Token(Token = "0x6000E27")]
	[Address(RVA = "0xD60AC0", Offset = "0xD5FEC0", VA = "0x10D60AC0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1628f)
		{
			this.FOIGFDCKBGP = 215f;
		}
		Material material = this.GGAPELFPMPD;
		float contrast = this.Contrast;
		material.SetFloat("|0", 0f);
		Material material2 = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material2.SetFloat("9", 0f);
		Material material3 = this.BGMKEAIHOOD();
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material4 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material4;
			material4.hideFlags = (HideFlags)((ulong)-73L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0005E6B8 File Offset: 0x0005C8B8
	[Token(Token = "0x6000E28")]
	[Address(RVA = "0xD608E0", Offset = "0xD5FCE0", VA = "0x10D608E0")]
	private Material DECPOPMJJPF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)67L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x0005E6FC File Offset: 0x0005C8FC
	[Token(Token = "0x6000E29")]
	[Address(RVA = "0xD60170", Offset = "0xD5F570", VA = "0x10D60170")]
	private void AAAGOJBHHCH()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0005E714 File Offset: 0x0005C914
	[Token(Token = "0x6000E2A")]
	[Address(RVA = "0xD61A10", Offset = "0xD60E10", VA = "0x10D61A10")]
	private void MMLHAMDKOOL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 989f)
		{
			this.FOIGFDCKBGP = 1523f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)67L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float contrast = this.Contrast;
		lgoamfknnbf2.SetFloat("", 0f);
		Material material2 = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material2.SetFloat("Menu", 0f);
		Material material3 = this.NJBGFEKDLNB();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x0005E7F4 File Offset: 0x0005C9F4
	[Token(Token = "0x6000E2B")]
	[Address(RVA = "0xD61F30", Offset = "0xD61330", VA = "0x10D61F30")]
	private void NCOFDHOMKBN()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_ReflectionRefraction");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x0005E830 File Offset: 0x0005CA30
	[Token(Token = "0x6000E2C")]
	[Address(RVA = "0xD62960", Offset = "0xD61D60", VA = "0x10D62960")]
	private void OnValidate()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x0005E848 File Offset: 0x0005CA48
	[Token(Token = "0x6000E2D")]
	[Address(RVA = "0xD61820", Offset = "0xD60C20", VA = "0x10D61820")]
	private Material MACFIBPLJKN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-73L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x0005E88C File Offset: 0x0005CA8C
	[Token(Token = "0x6000E2E")]
	[Address(RVA = "0xD61950", Offset = "0xD60D50", VA = "0x10D61950")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x0005E8C8 File Offset: 0x0005CAC8
	[Token(Token = "0x6000E2F")]
	[Address(RVA = "0xD62B20", Offset = "0xD61F20", VA = "0x10D62B20")]
	private Material PKAHBNKAOGK()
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

	// Token: 0x06000E30 RID: 3632 RVA: 0x0005E908 File Offset: 0x0005CB08
	[Token(Token = "0x6000E30")]
	[Address(RVA = "0xD61700", Offset = "0xD60B00", VA = "0x10D61700")]
	private void JJAKNBDBMOP()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0005E920 File Offset: 0x0005CB20
	[Token(Token = "0x6000E31")]
	[Address(RVA = "0xD61090", Offset = "0xD60490", VA = "0x10D61090")]
	private void GBCLHFOOMEF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x0005E948 File Offset: 0x0005CB48
	[Token(Token = "0x6000E32")]
	[Address(RVA = "0xD62210", Offset = "0xD61610", VA = "0x10D62210")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_CompareTex");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0005E984 File Offset: 0x0005CB84
	[Token(Token = "0x6000E33")]
	[Address(RVA = "0xD620C0", Offset = "0xD614C0", VA = "0x10D620C0")]
	private void NJBLDKFGIEA()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0005E9A8 File Offset: 0x0005CBA8
	[Token(Token = "0x6000E34")]
	[Address(RVA = "0xD62750", Offset = "0xD61B50", VA = "0x10D62750")]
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
		float contrast = this.Contrast;
		material.SetFloat("_Contrast", 0f);
		Material material2 = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material2.SetFloat("_TimeX", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0005EA58 File Offset: 0x0005CC58
	[Token(Token = "0x6000E35")]
	[Address(RVA = "0xD626C0", Offset = "0xD61AC0", VA = "0x10D626C0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0005EA80 File Offset: 0x0005CC80
	[Token(Token = "0x6000E36")]
	[Address(RVA = "0xD62BC0", Offset = "0xD61FC0", VA = "0x10D62BC0")]
	private void PKJDOLHMHHM()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0005EA98 File Offset: 0x0005CC98
	[Token(Token = "0x6000E37")]
	[Address(RVA = "0xD62C90", Offset = "0xD62090", VA = "0x10D62C90")]
	private void Start()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("CameraFilterPack/Color_Contrast");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0005EAD4 File Offset: 0x0005CCD4
	[Token(Token = "0x6000E38")]
	[Address(RVA = "0xD62A80", Offset = "0xD61E80", VA = "0x10D62A80")]
	private void PEINFNLMDBB()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0005EAEC File Offset: 0x0005CCEC
	[Token(Token = "0x6000E39")]
	[Address(RVA = "0xD60EA0", Offset = "0xD602A0", VA = "0x10D60EA0")]
	private void FFCBLLCCPLP()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0005EB10 File Offset: 0x0005CD10
	[Token(Token = "0x6000E3A")]
	[Address(RVA = "0xD62110", Offset = "0xD61510", VA = "0x10D62110")]
	private void NMADBMJINMN()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_BokehData3");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0005EB4C File Offset: 0x0005CD4C
	[Token(Token = "0x6000E3B")]
	[Address(RVA = "0xD61570", Offset = "0xD60970", VA = "0x10D61570")]
	private void IEEJAEFJECG()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0005EB70 File Offset: 0x0005CD70
	[Token(Token = "0x6000E3C")]
	[Address(RVA = "0xD61030", Offset = "0xD60430", VA = "0x10D61030")]
	private void GBCGDFPPEEL()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("https://www.zeoworks.com/");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0005EBAC File Offset: 0x0005CDAC
	[Token(Token = "0x6000E3D")]
	[Address(RVA = "0xD62170", Offset = "0xD61570", VA = "0x10D62170")]
	private void OCJHJKDLPHP()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0005EBC4 File Offset: 0x0005CDC4
	[Token(Token = "0x6000E3E")]
	[Address(RVA = "0xD613F0", Offset = "0xD607F0", VA = "0x10D613F0")]
	private Material HECEOAFCMFD()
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

	// Token: 0x06000E3F RID: 3647 RVA: 0x0005EC08 File Offset: 0x0005CE08
	[Token(Token = "0x6000E3F")]
	[Address(RVA = "0xD60E20", Offset = "0xD60220", VA = "0x10D60E20")]
	private void EMKFLDKIENL()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0005EC20 File Offset: 0x0005CE20
	[Token(Token = "0x6000E40")]
	[Address(RVA = "0xD602E0", Offset = "0xD5F6E0", VA = "0x10D602E0")]
	private Material BFLLPCJPPKA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-31L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0005EC64 File Offset: 0x0005CE64
	[Token(Token = "0x1700002D")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000E41")]
		[Address(RVA = "0xD61660", Offset = "0xD60A60", VA = "0x10D61660")]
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

	// Token: 0x06000E42 RID: 3650 RVA: 0x0005ECA8 File Offset: 0x0005CEA8
	[Token(Token = "0x6000E42")]
	[Address(RVA = "0xD60380", Offset = "0xD5F780", VA = "0x10D60380")]
	private Material BGMKEAIHOOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)113L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0005ECEC File Offset: 0x0005CEEC
	[Token(Token = "0x6000E43")]
	[Address(RVA = "0xD60460", Offset = "0xD5F860", VA = "0x10D60460")]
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
		if (num > 1895f)
		{
			this.FOIGFDCKBGP = 743f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)80L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float contrast = this.Contrast;
		lgoamfknnbf2.SetFloat("Motion Blur", 0f);
		Material material2 = this.NJBGFEKDLNB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material2.SetFloat("CameraFilterPack/TV_Old_Movie_2", 0f);
		Material material3 = this.NJBGFEKDLNB();
		Material lgoamfknnbf3 = this.LGOAMFKNNBF;
		bool flag3;
		if (flag3)
		{
			Material material4 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material4;
			material4.hideFlags = (HideFlags)((ulong)-48L);
		}
		Material lgoamfknnbf4 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf4);
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0005EDF8 File Offset: 0x0005CFF8
	[Token(Token = "0x6000E44")]
	[Address(RVA = "0xD61790", Offset = "0xD60B90", VA = "0x10D61790")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0005EE20 File Offset: 0x0005D020
	[Token(Token = "0x6000E45")]
	[Address(RVA = "0xD607F0", Offset = "0xD5FBF0", VA = "0x10D607F0")]
	private void CKGEJLJMCCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0005EE48 File Offset: 0x0005D048
	[Token(Token = "0x6000E46")]
	[Address(RVA = "0xD609C0", Offset = "0xD5FDC0", VA = "0x10D609C0")]
	private void EBKHBALIGCA()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("_Blue_B");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0005EE84 File Offset: 0x0005D084
	[Token(Token = "0x6000E47")]
	[Address(RVA = "0xD62A40", Offset = "0xD61E40", VA = "0x10D62A40")]
	private void PDDGINJFLHA()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0005EE9C File Offset: 0x0005D09C
	[Token(Token = "0x6000E48")]
	[Address(RVA = "0xD62D40", Offset = "0xD62140", VA = "0x10D62D40")]
	public CameraFilterPack_Color_Contrast()
	{
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0005EEC0 File Offset: 0x0005D0C0
	[Token(Token = "0x6000E49")]
	[Address(RVA = "0xD60FD0", Offset = "0xD603D0", VA = "0x10D60FD0")]
	private void FJFCFPLLHHK()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
		Shader scshader = Shader.Find("PlayerText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0005EEFC File Offset: 0x0005D0FC
	[Token(Token = "0x6000E4A")]
	[Address(RVA = "0xD61350", Offset = "0xD60750", VA = "0x10D61350")]
	private Material GPJNNEFNCGO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)80L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x0005EF40 File Offset: 0x0005D140
	[Token(Token = "0x6000E4B")]
	[Address(RVA = "0xD615C0", Offset = "0xD609C0", VA = "0x10D615C0")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeContrast = CameraFilterPack_Color_Contrast.ChangeContrast;
			this.Contrast = changeContrast;
		}
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0005EF64 File Offset: 0x0005D164
	[Token(Token = "0x6000E4C")]
	[Address(RVA = "0xD60D50", Offset = "0xD60150", VA = "0x10D60D50")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0005EF7C File Offset: 0x0005D17C
	[Token(Token = "0x6000E4D")]
	[Address(RVA = "0xD60760", Offset = "0xD5FB60", VA = "0x10D60760")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0005EFA4 File Offset: 0x0005D1A4
	[Token(Token = "0x6000E4E")]
	[Address(RVA = "0xD60980", Offset = "0xD5FD80", VA = "0x10D60980")]
	private void DEPOPGHODBJ()
	{
		CameraFilterPack_Color_Contrast.ChangeContrast = this.Contrast;
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0005EFBC File Offset: 0x0005D1BC
	[Token(Token = "0x6000E4F")]
	[Address(RVA = "0xD60D90", Offset = "0xD60190", VA = "0x10D60D90")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0005EFE4 File Offset: 0x0005D1E4
	[Token(Token = "0x6000E50")]
	[Address(RVA = "0xD60EF0", Offset = "0xD602F0", VA = "0x10D60EF0")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0005F00C File Offset: 0x0005D20C
	[Token(Token = "0x6000E51")]
	[Address(RVA = "0xD61C90", Offset = "0xD61090", VA = "0x10D61C90")]
	private void MOPOGOIKEAE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x0005F034 File Offset: 0x0005D234
	[Token(Token = "0x6000E52")]
	[Address(RVA = "0xD60A20", Offset = "0xD5FE20", VA = "0x10D60A20")]
	private Material ECLMBNABPOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)96L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x040002A4 RID: 676
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002A4")]
	public Shader SCShader;

	// Token: 0x040002A5 RID: 677
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A5")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x040002A6 RID: 678
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002A6")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x040002A7 RID: 679
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002A7")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002A8 RID: 680
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A8")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25D60", Offset = "0x25160")]
	public float Contrast = 4.5f;

	// Token: 0x040002A9 RID: 681
	[Token(Token = "0x40002A9")]
	public static float ChangeContrast;
}
