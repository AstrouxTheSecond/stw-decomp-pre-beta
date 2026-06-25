using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200005C RID: 92
[Token(Token = "0x200005C")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x264D0", Offset = "0x258D0")]
public class CameraFilterPack_Color_Sepia : MonoBehaviour
{
	// Token: 0x06000EC0 RID: 3776 RVA: 0x00060BDC File Offset: 0x0005EDDC
	[Token(Token = "0x6000EC0")]
	[Address(RVA = "0xD68BD0", Offset = "0xD67FD0", VA = "0x10D68BD0")]
	private void MBDHMFLGMNG()
	{
		Shader scshader = Shader.Find("_Value2");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x00060C0C File Offset: 0x0005EE0C
	[Token(Token = "0x6000EC1")]
	[Address(RVA = "0xD68A40", Offset = "0xD67E40", VA = "0x10D68A40")]
	private Material LIAAPOPKABG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-37L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x00060C50 File Offset: 0x0005EE50
	[Token(Token = "0x6000EC2")]
	[Address(RVA = "0x48B3A0", Offset = "0x48A7A0", VA = "0x1048B3A0")]
	public CameraFilterPack_Color_Sepia()
	{
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00060C68 File Offset: 0x0005EE68
	[Token(Token = "0x6000EC3")]
	[Address(RVA = "0xD68C30", Offset = "0xD68030", VA = "0x10D68C30")]
	private void MGHKOGAMGGL()
	{
		Shader scshader = Shader.Find("CameraFilterPack/TV_Artefact");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00060C98 File Offset: 0x0005EE98
	[Token(Token = "0x6000EC4")]
	[Address(RVA = "0xD69570", Offset = "0xD68970", VA = "0x10D69570")]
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
		if (num > 1055f)
		{
			this.FOIGFDCKBGP = 1894f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("7", 0f);
		Material material2 = this.GGAPELFPMPD;
		Material mat = this.OACLIIBNAJG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00060D28 File Offset: 0x0005EF28
	[Token(Token = "0x6000EC5")]
	[Address(RVA = "0xD68560", Offset = "0xD67960", VA = "0x10D68560")]
	private Material JACDJIOOLOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-6L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00060D6C File Offset: 0x0005EF6C
	[Token(Token = "0x6000EC6")]
	[Address(RVA = "0xD68020", Offset = "0xD67420", VA = "0x10D68020")]
	private Material GCBOMDPNCHC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)53L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00060DB0 File Offset: 0x0005EFB0
	[Token(Token = "0x6000EC7")]
	[Address(RVA = "0xD68AE0", Offset = "0xD67EE0", VA = "0x10D68AE0")]
	private void LNHKHFBOLCP()
	{
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000EC8")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void MNJALHIKCHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x00060DE0 File Offset: 0x0005EFE0
	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0xD68740", Offset = "0xD67B40", VA = "0x10D68740")]
	private void JKPGHJNBPGC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00060E08 File Offset: 0x0005F008
	[Token(Token = "0x6000ECA")]
	[Address(RVA = "0xD69050", Offset = "0xD68450", VA = "0x10D69050")]
	private void NEFMIPCAHGI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x00060E30 File Offset: 0x0005F030
	[Token(Token = "0x6000ECB")]
	[Address(RVA = "0xD69140", Offset = "0xD68540", VA = "0x10D69140")]
	private Material OACLIIBNAJG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)100L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00060E74 File Offset: 0x0005F074
	[Token(Token = "0x1700002F")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0xD686A0", Offset = "0xD67AA0", VA = "0x10D686A0")]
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

	// Token: 0x06000ECD RID: 3789 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000ECD")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FHBCNJKAAAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00060EB8 File Offset: 0x0005F0B8
	[Token(Token = "0x6000ECE")]
	[Address(RVA = "0xD677F0", Offset = "0xD66BF0", VA = "0x10D677F0")]
	private void AAGBMECLONA()
	{
		Shader scshader = Shader.Find("SaturationValue");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x00060EE8 File Offset: 0x0005F0E8
	[Token(Token = "0x6000ECF")]
	[Address(RVA = "0xD67F80", Offset = "0xD67380", VA = "0x10D67F80")]
	private Material EOMAKGFPIBB()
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

	// Token: 0x06000ED0 RID: 3792 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000ED0")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HDDNPPLHDLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x00060F2C File Offset: 0x0005F12C
	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0xD697E0", Offset = "0xD68BE0", VA = "0x10D697E0")]
	private void Start()
	{
		Shader scshader = Shader.Find("CameraFilterPack/Color_Sepia");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x00060F5C File Offset: 0x0005F15C
	[Token(Token = "0x6000ED2")]
	[Address(RVA = "0xD680C0", Offset = "0xD674C0", VA = "0x10D680C0")]
	private void GDJHNIHCHKJ()
	{
		Shader scshader = Shader.Find("_Sharpen");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x00060F8C File Offset: 0x0005F18C
	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0xD69240", Offset = "0xD68640", VA = "0x10D69240")]
	private void OIPHOPNNHEB()
	{
		Shader scshader = Shader.Find("_Value4");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00060FBC File Offset: 0x0005F1BC
	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0xD69510", Offset = "0xD68910", VA = "0x10D69510")]
	private void PGHNMFHOFEP()
	{
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000ED5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LNELGMMGGKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00060FEC File Offset: 0x0005F1EC
	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0xD68B40", Offset = "0xD67F40", VA = "0x10D68B40")]
	private void LOFBKHJHPNM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x00061014 File Offset: 0x0005F214
	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0xD68860", Offset = "0xD67C60", VA = "0x10D68860")]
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
		if (num > 137f)
		{
			this.FOIGFDCKBGP = 1198f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Fresnelexponent", 0f);
		Material material2 = this.EOMAKGFPIBB();
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x000610A4 File Offset: 0x0005F2A4
	[Token(Token = "0x6000ED8")]
	[Address(RVA = "0xD69750", Offset = "0xD68B50", VA = "0x10D69750")]
	private void PMIBCENEDON()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x000610CC File Offset: 0x0005F2CC
	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0xD67DA0", Offset = "0xD671A0", VA = "0x10D67DA0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1143f)
		{
			this.FOIGFDCKBGP = 1777f;
		}
		Material material = this.LIAAPOPKABG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ScreenResolution", 0f);
		Material material2 = this.LIAAPOPKABG();
		Material mat = this.OACLIIBNAJG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0006115C File Offset: 0x0005F35C
	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0xD67AC0", Offset = "0xD66EC0", VA = "0x10D67AC0")]
	private Material AJIHAHCPJCD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)26L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x000611A0 File Offset: 0x0005F3A0
	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0xD691E0", Offset = "0xD685E0", VA = "0x10D691E0")]
	private void OFEEACNPCAJ()
	{
		Shader scshader = Shader.Find(":");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x000611D0 File Offset: 0x0005F3D0
	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0xD67B60", Offset = "0xD66F60", VA = "0x10D67B60")]
	private void BOKMFNCIJFC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1204f)
		{
			this.FOIGFDCKBGP = 353f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Jump", 0f);
		Material material2 = this.OACLIIBNAJG();
		Material mat = this.JACDJIOOLOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00061260 File Offset: 0x0005F460
	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0xD690E0", Offset = "0xD684E0", VA = "0x10D690E0")]
	private void NPPKJHBNGHK()
	{
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x00061290 File Offset: 0x0005F490
	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0xD69330", Offset = "0xD68730", VA = "0x10D69330")]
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
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x00061320 File Offset: 0x0005F520
	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0xD68120", Offset = "0xD67520", VA = "0x10D68120")]
	private void HDPBHGCNBHP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1942f)
		{
			this.FOIGFDCKBGP = 448f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Bloom", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-98L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x000613DC File Offset: 0x0005F5DC
	[Token(Token = "0x6000EE1")]
	[Address(RVA = "0xD67850", Offset = "0xD66C50", VA = "0x10D67850")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00061404 File Offset: 0x0005F604
	[Token(Token = "0x6000EE2")]
	[Address(RVA = "0xD68C90", Offset = "0xD68090", VA = "0x10D68C90")]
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
		if (num > 914f)
		{
			this.FOIGFDCKBGP = 481f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Sharpen", 0f);
		Material material2 = this.GGAPELFPMPD;
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x00061494 File Offset: 0x0005F694
	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0xD678E0", Offset = "0xD66CE0", VA = "0x10D678E0")]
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
		if (num > 1189f)
		{
			this.FOIGFDCKBGP = 244f;
		}
		Material material = this.EOMAKGFPIBB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_SunCoronaRays2", 0f);
		Material material2 = this.GGAPELFPMPD;
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000EE4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IKHEMDFOIHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000EE5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NIDAMJCDNAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x00061524 File Offset: 0x0005F724
	[Token(Token = "0x6000EE6")]
	[Address(RVA = "0xD692A0", Offset = "0xD686A0", VA = "0x10D692A0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0006154C File Offset: 0x0005F74C
	[Token(Token = "0x6000EE7")]
	[Address(RVA = "0xD67D40", Offset = "0xD67140", VA = "0x10D67D40")]
	private void DFNPFBLBIAI()
	{
		Shader scshader = Shader.Find("_VignettingAspectRatio");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x0006157C File Offset: 0x0005F77C
	[Token(Token = "0x6000EE8")]
	[Address(RVA = "0xD687D0", Offset = "0xD67BD0", VA = "0x10D687D0")]
	private void JNEEBKOIGNH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x000615A4 File Offset: 0x0005F7A4
	[Token(Token = "0x6000EE9")]
	[Address(RVA = "0xD68380", Offset = "0xD67780", VA = "0x10D68380")]
	private void IGDJPMHLEKE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1834f)
		{
			this.FOIGFDCKBGP = 1997f;
		}
		Material material = this.JACDJIOOLOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Quality level changed to ", 0f);
		Material material2 = this.AJIHAHCPJCD();
		Material mat = this.OACLIIBNAJG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x00061634 File Offset: 0x0005F834
	[Token(Token = "0x6000EEA")]
	[Address(RVA = "0xD68600", Offset = "0xD67A00", VA = "0x10D68600")]
	private Material JFIKMFAFHGF()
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

	// Token: 0x06000EEB RID: 3819 RVA: 0x00061678 File Offset: 0x0005F878
	[Token(Token = "0x6000EEB")]
	[Address(RVA = "0xD68E70", Offset = "0xD68270", VA = "0x10D68E70")]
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
		if (num > 35f)
		{
			this.FOIGFDCKBGP = 576f;
		}
		Material material = this.AJIHAHCPJCD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("NetworkManager", 0f);
		Material material2 = this.AJIHAHCPJCD();
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000EEC")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KAGCCIFHLCP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000EED")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void ECOHJCJMHNH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x040002B0 RID: 688
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002B0")]
	public Shader SCShader;

	// Token: 0x040002B1 RID: 689
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B1")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x040002B2 RID: 690
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002B2")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x040002B3 RID: 691
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002B3")]
	private Material LGOAMFKNNBF;
}
