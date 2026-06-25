using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000072 RID: 114
[Token(Token = "0x2000072")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28FC0", Offset = "0x283C0")]
public class CameraFilterPack_TV_Vcr : MonoBehaviour
{
	// Token: 0x0600161A RID: 5658 RVA: 0x00088418 File Offset: 0x00086618
	[Token(Token = "0x600161A")]
	[Address(RVA = "0x6A1C90", Offset = "0x6A1090", VA = "0x106A1C90")]
	private void CEPIMFCENJK()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x0008843C File Offset: 0x0008663C
	[Token(Token = "0x600161B")]
	[Address(RVA = "0x6A3D90", Offset = "0x6A3190", VA = "0x106A3D90")]
	private void MILBOBEMDEM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1454f)
		{
			this.FOIGFDCKBGP = 309f;
		}
		Material material = this.KALIKLJGAAD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_CompareParams", 0f);
		Material material2 = this.MIBDFGDFFFM();
		float distortion = this.Distortion;
		material2.SetFloat("COLOR_GRADING_LOG_VIEW", 0f);
		Material mat = this.PDDBBFBENID();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x000884E0 File Offset: 0x000866E0
	[Token(Token = "0x600161C")]
	[Address(RVA = "0x6A1ED0", Offset = "0x6A12D0", VA = "0x106A1ED0")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("__WaterRefraction");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x0008851C File Offset: 0x0008671C
	[Token(Token = "0x600161D")]
	[Address(RVA = "0x6A4BC0", Offset = "0x6A3FC0", VA = "0x106A4BC0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00088540 File Offset: 0x00086740
	[Token(Token = "0x600161E")]
	[Address(RVA = "0x6A3C00", Offset = "0x6A3000", VA = "0x106A3C00")]
	private void MCACCFHMIIJ()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x0008857C File Offset: 0x0008677C
	[Token(Token = "0x600161F")]
	[Address(RVA = "0x6A23D0", Offset = "0x6A17D0", VA = "0x106A23D0")]
	private void ELONJNHIPPP()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x000885A0 File Offset: 0x000867A0
	[Token(Token = "0x6001620")]
	[Address(RVA = "0x6A2940", Offset = "0x6A1D40", VA = "0x106A2940")]
	private void GPCBILPGJLC()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x000885B8 File Offset: 0x000867B8
	[Token(Token = "0x6001621")]
	[Address(RVA = "0x6A4C10", Offset = "0x6A4010", VA = "0x106A4C10")]
	public CameraFilterPack_TV_Vcr()
	{
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x000885DC File Offset: 0x000867DC
	[Token(Token = "0x6001622")]
	[Address(RVA = "0x6A13E0", Offset = "0x6A07E0", VA = "0x106A13E0")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00088604 File Offset: 0x00086804
	[Token(Token = "0x6001623")]
	[Address(RVA = "0x6A4110", Offset = "0x6A3510", VA = "0x106A4110")]
	private void OAMIJAOOPPI()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00088628 File Offset: 0x00086828
	[Token(Token = "0x6001624")]
	[Address(RVA = "0x6A3720", Offset = "0x6A2B20", VA = "0x106A3720")]
	private void LEJIMLDKLMB()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x0008864C File Offset: 0x0008684C
	[Token(Token = "0x6001625")]
	[Address(RVA = "0x6A1470", Offset = "0x6A0870", VA = "0x106A1470")]
	private void ADLCPNGOOKI()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("RoomText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x00088688 File Offset: 0x00086888
	[Token(Token = "0x6001626")]
	[Address(RVA = "0x6A2460", Offset = "0x6A1860", VA = "0x106A2460")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 919f)
		{
			this.FOIGFDCKBGP = 1616f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ENABLE_SHADOWS", 0f);
		Material material2 = this.DECPOPMJJPF();
		float distortion = this.Distortion;
		material2.SetFloat(" ", 0f);
		Material mat = this.PPGMLNNCJBD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x0008872C File Offset: 0x0008692C
	[Token(Token = "0x6001627")]
	[Address(RVA = "0x6A3000", Offset = "0x6A2400", VA = "0x106A3000")]
	private void JDJOBPNCFJO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00088754 File Offset: 0x00086954
	[Token(Token = "0x6001628")]
	[Address(RVA = "0x6A2E10", Offset = "0x6A2210", VA = "0x106A2E10")]
	private void IKHEMDFOIHB()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00088778 File Offset: 0x00086978
	[Token(Token = "0x6001629")]
	[Address(RVA = "0x6A2070", Offset = "0x6A1470", VA = "0x106A2070")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000887A0 File Offset: 0x000869A0
	[Token(Token = "0x600162A")]
	[Address(RVA = "0x6A1A90", Offset = "0x6A0E90", VA = "0x106A1A90")]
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
		if (num > 1388f)
		{
			this.FOIGFDCKBGP = 593f;
		}
		Material material = this.PGMHNAFOBOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("XFrameBillboard", 0f);
		Material material2 = this.PPGMLNNCJBD();
		float distortion = this.Distortion;
		material2.SetFloat("_RimSize", 0f);
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x00088844 File Offset: 0x00086A44
	[Token(Token = "0x600162B")]
	[Address(RVA = "0x6A3270", Offset = "0x6A2670", VA = "0x106A3270")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x0008886C File Offset: 0x00086A6C
	[Token(Token = "0x600162C")]
	[Address(RVA = "0x6A1910", Offset = "0x6A0D10", VA = "0x106A1910")]
	private Material BKCPFGKFNGH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-20L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x000888B0 File Offset: 0x00086AB0
	[Token(Token = "0x600162D")]
	[Address(RVA = "0x6A39A0", Offset = "0x6A2DA0", VA = "0x106A39A0")]
	private Material MACFIBPLJKN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-96L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x000888F4 File Offset: 0x00086AF4
	[Token(Token = "0x600162E")]
	[Address(RVA = "0x6A3460", Offset = "0x6A2860", VA = "0x106A3460")]
	private void JNPHNGEAPOA()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x00088918 File Offset: 0x00086B18
	[Token(Token = "0x600162F")]
	[Address(RVA = "0x6A4060", Offset = "0x6A3460", VA = "0x106A4060")]
	private void NIDAMJCDNAE()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x0008893C File Offset: 0x00086B3C
	[Token(Token = "0x6001630")]
	[Address(RVA = "0x6A2E60", Offset = "0x6A2260", VA = "0x106A2E60")]
	private void IMFAECBLIBK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 352f)
		{
			this.FOIGFDCKBGP = 1236f;
		}
		Material material = this.PPGMLNNCJBD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionTexture2", 0f);
		Material material2 = this.KALIKLJGAAD();
		float distortion = this.Distortion;
		material2.SetFloat("_Bloom", 0f);
		Material mat = this.BKCPFGKFNGH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x000889E0 File Offset: 0x00086BE0
	[Token(Token = "0x6001631")]
	[Address(RVA = "0x6A1560", Offset = "0x6A0960", VA = "0x106A1560")]
	private void AHLDGJKGJIM()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("HideChat");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x00088A1C File Offset: 0x00086C1C
	[Token(Token = "0x6001632")]
	[Address(RVA = "0x6A35A0", Offset = "0x6A29A0", VA = "0x106A35A0")]
	private void KBGEDECKCPE()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("_Blue_C");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x00088A58 File Offset: 0x00086C58
	[Token(Token = "0x6001633")]
	[Address(RVA = "0x6A3130", Offset = "0x6A2530", VA = "0x106A3130")]
	private void JFHOBFAKFAF()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("BEAUTIFY_DALTONIZE");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x00088A94 File Offset: 0x00086C94
	[Token(Token = "0x6001634")]
	[Address(RVA = "0x6A3FC0", Offset = "0x6A33C0", VA = "0x106A3FC0")]
	private Material NFOCEPEPFKJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)0L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x00088AD4 File Offset: 0x00086CD4
	[Token(Token = "0x6001635")]
	[Address(RVA = "0x6A2FC0", Offset = "0x6A23C0", VA = "0x106A2FC0")]
	private void JCCPKPNKHFF()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x00088AEC File Offset: 0x00086CEC
	[Token(Token = "0x6001636")]
	[Address(RVA = "0x6A2DC0", Offset = "0x6A21C0", VA = "0x106A2DC0")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x00088B10 File Offset: 0x00086D10
	[Token(Token = "0x6001637")]
	[Address(RVA = "0x6A17C0", Offset = "0x6A0BC0", VA = "0x106A17C0")]
	private void AOODENJIKIE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x00088B38 File Offset: 0x00086D38
	[Token(Token = "0x6001638")]
	[Address(RVA = "0x6A3CF0", Offset = "0x6A30F0", VA = "0x106A3CF0")]
	private Material MIBDFGDFFFM()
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

	// Token: 0x06001639 RID: 5689 RVA: 0x00088B7C File Offset: 0x00086D7C
	[Token(Token = "0x6001639")]
	[Address(RVA = "0x6A4850", Offset = "0x6A3C50", VA = "0x106A4850")]
	private Material PGMHNAFOBOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-15L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00088BC0 File Offset: 0x00086DC0
	[Token(Token = "0x600163A")]
	[Address(RVA = "0x6A2380", Offset = "0x6A1780", VA = "0x106A2380")]
	private void EJDLDINJCLK()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x00088BE4 File Offset: 0x00086DE4
	[Token(Token = "0x600163B")]
	[Address(RVA = "0x6A4350", Offset = "0x6A3750", VA = "0x106A4350")]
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
		if (num > 376f)
		{
			this.FOIGFDCKBGP = 1134f;
		}
		Material material = this.BKCPFGKFNGH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float distortion = this.Distortion;
		material2.SetFloat("Prefab Name: ", 0f);
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x00088C88 File Offset: 0x00086E88
	[Token(Token = "0x600163C")]
	[Address(RVA = "0x6A1380", Offset = "0x6A0780", VA = "0x106A1380")]
	private void AAGBMECLONA()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("TONEMAPPING_NEUTRAL");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x00088CC4 File Offset: 0x00086EC4
	[Token(Token = "0x600163D")]
	[Address(RVA = "0x6A1850", Offset = "0x6A0C50", VA = "0x106A1850")]
	private void BCFCKHPDDOK()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("_TintColor");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x00088D00 File Offset: 0x00086F00
	[Token(Token = "0x600163E")]
	[Address(RVA = "0x6A37B0", Offset = "0x6A2BB0", VA = "0x106A37B0")]
	private void LLCBBBEOIJH()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00088D24 File Offset: 0x00086F24
	[Token(Token = "0x600163F")]
	[Address(RVA = "0x6A3600", Offset = "0x6A2A00", VA = "0x106A3600")]
	private void KDPIMIFKHDP()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x00088D3C File Offset: 0x00086F3C
	[Token(Token = "0x6001640")]
	[Address(RVA = "0x6A40B0", Offset = "0x6A34B0", VA = "0x106A40B0")]
	private void NPPKJHBNGHK()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("_ColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x00088D78 File Offset: 0x00086F78
	[Token(Token = "0x6001641")]
	[Address(RVA = "0x6A4950", Offset = "0x6A3D50", VA = "0x106A4950")]
	private void PKCDHGGFFFA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00088DA0 File Offset: 0x00086FA0
	[Token(Token = "0x6001642")]
	[Address(RVA = "0x6A2A20", Offset = "0x6A1E20", VA = "0x106A2A20")]
	private void HCAGBPCOHAA()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x00088DB8 File Offset: 0x00086FB8
	[Token(Token = "0x6001643")]
	[Address(RVA = "0x6A4B60", Offset = "0x6A3F60", VA = "0x106A4B60")]
	private void Start()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("CameraFilterPack/TV_Vcr");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x00088DF4 File Offset: 0x00086FF4
	[Token(Token = "0x6001644")]
	[Address(RVA = "0x6A1E40", Offset = "0x6A1240", VA = "0x106A1E40")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x00088E0C File Offset: 0x0008700C
	[Token(Token = "0x6001645")]
	[Address(RVA = "0x6A3C60", Offset = "0x6A3060", VA = "0x106A3C60")]
	private void MDFMHAKCKEP()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00088E24 File Offset: 0x00087024
	[Token(Token = "0x6001646")]
	[Address(RVA = "0x6A2AB0", Offset = "0x6A1EB0", VA = "0x106A2AB0")]
	private Material HECEOAFCMFD()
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

	// Token: 0x06001647 RID: 5703 RVA: 0x00088E68 File Offset: 0x00087068
	[Token(Token = "0x6001647")]
	[Address(RVA = "0x6A36D0", Offset = "0x6A2AD0", VA = "0x106A36D0")]
	private void LCHCPIKFBFJ()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x00088E8C File Offset: 0x0008708C
	[Token(Token = "0x6001648")]
	[Address(RVA = "0x6A28B0", Offset = "0x6A1CB0", VA = "0x106A28B0")]
	private void GJJHOLPNDIC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x00088EB4 File Offset: 0x000870B4
	[Token(Token = "0x6001649")]
	[Address(RVA = "0x6A3300", Offset = "0x6A2700", VA = "0x106A3300")]
	private void JNNPEAFNIFH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1070f)
		{
			this.FOIGFDCKBGP = 1573f;
		}
		Material material = this.DECPOPMJJPF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Depth", 0f);
		Material material2 = this.CCJGCOJLOHD();
		float distortion = this.Distortion;
		material2.SetFloat("World Space Target for object ", 0f);
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x00088F58 File Offset: 0x00087158
	[Token(Token = "0x600164A")]
	[Address(RVA = "0x6A2980", Offset = "0x6A1D80", VA = "0x106A2980")]
	private Material HBJLGIPCPFF()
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

	// Token: 0x0600164B RID: 5707 RVA: 0x00088F9C File Offset: 0x0008719C
	[Token(Token = "0x600164B")]
	[Address(RVA = "0x6A4610", Offset = "0x6A3A10", VA = "0x106A4610")]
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
		float distortion = this.Distortion;
		material2.SetFloat("_Distortion", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00089040 File Offset: 0x00087240
	[Token(Token = "0x600164C")]
	[Address(RVA = "0x6A2420", Offset = "0x6A1820", VA = "0x106A2420")]
	private void EPCAHJDBCHO()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00089058 File Offset: 0x00087258
	[Token(Token = "0x600164D")]
	[Address(RVA = "0x6A2850", Offset = "0x6A1C50", VA = "0x106A2850")]
	private void GHMFGJIKOAH()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00089094 File Offset: 0x00087294
	[Token(Token = "0x600164E")]
	[Address(RVA = "0x6A3A40", Offset = "0x6A2E40", VA = "0x106A3A40")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("NetworkManager");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000890D0 File Offset: 0x000872D0
	[Token(Token = "0x600164F")]
	[Address(RVA = "0x6A2D30", Offset = "0x6A2130", VA = "0x106A2D30")]
	private void IEFKKIHOHOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000890F8 File Offset: 0x000872F8
	[Token(Token = "0x6001650")]
	[Address(RVA = "0x6A15C0", Offset = "0x6A09C0", VA = "0x106A15C0")]
	private void AIEKBMBDJAO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 889f)
		{
			this.FOIGFDCKBGP = 1575f;
		}
		Material material = this.PDDBBFBENID();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Fog", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float distortion = this.Distortion;
		material2.SetFloat("SLENDYTUBBY HAS APPEARED", 0f);
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x0008919C File Offset: 0x0008739C
	[Token(Token = "0x6001651")]
	[Address(RVA = "0x6A34B0", Offset = "0x6A28B0", VA = "0x106A34B0")]
	private void JPLGADAFKMO()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x000891C0 File Offset: 0x000873C0
	[Token(Token = "0x6001652")]
	[Address(RVA = "0x6A2330", Offset = "0x6A1730", VA = "0x106A2330")]
	private void ECOHJCJMHNH()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x000891E4 File Offset: 0x000873E4
	[Token(Token = "0x6001653")]
	[Address(RVA = "0x6A1770", Offset = "0x6A0B70", VA = "0x106A1770")]
	private void AKNPDEOFLOP()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00089208 File Offset: 0x00087408
	[Token(Token = "0x6001654")]
	[Address(RVA = "0x6A2150", Offset = "0x6A1550", VA = "0x106A2150")]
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
		if (num > 1781f)
		{
			this.FOIGFDCKBGP = 1611f;
		}
		Material material = this.PPGMLNNCJBD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("ModelRoot", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)-120L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float distortion = this.Distortion;
		lgoamfknnbf2.SetFloat("FurColorB", 0f);
		Material mat = this.DECPOPMJJPF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000892D8 File Offset: 0x000874D8
	[Token(Token = "0x6001655")]
	[Address(RVA = "0x6A3CA0", Offset = "0x6A30A0", VA = "0x106A3CA0")]
	private void MDPMKMKJOFD()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x000892FC File Offset: 0x000874FC
	[Token(Token = "0x6001656")]
	[Address(RVA = "0x6A3EF0", Offset = "0x6A32F0", VA = "0x106A3EF0")]
	private void NFAIINOFCNL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00089324 File Offset: 0x00087524
	[Token(Token = "0x6001657")]
	[Address(RVA = "0x6A2A60", Offset = "0x6A1E60", VA = "0x106A2A60")]
	private void HCNAMBEKLPJ()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00089348 File Offset: 0x00087548
	[Token(Token = "0x6001658")]
	[Address(RVA = "0x6A1CE0", Offset = "0x6A10E0", VA = "0x106A1CE0")]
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
		if (num > 1574f)
		{
			this.FOIGFDCKBGP = 1681f;
		}
		Material material = this.HBJLGIPCPFF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("VIGNETTE_MASKED", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float distortion = this.Distortion;
		material2.SetFloat("UsernameField", 0f);
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x000893EC File Offset: 0x000875EC
	[Token(Token = "0x6001659")]
	[Address(RVA = "0x6A3800", Offset = "0x6A2C00", VA = "0x106A3800")]
	private void LLDLNPHMCKG()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00089404 File Offset: 0x00087604
	[Token(Token = "0x600165A")]
	[Address(RVA = "0x6A19B0", Offset = "0x6A0DB0", VA = "0x106A19B0")]
	private Material BLCLMGFNGPK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-120L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00089448 File Offset: 0x00087648
	[Token(Token = "0x600165B")]
	[Address(RVA = "0x6A1FD0", Offset = "0x6A13D0", VA = "0x106A1FD0")]
	private void DEKNIDFFEKB()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Console enabled for others: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00089484 File Offset: 0x00087684
	[Token(Token = "0x600165C")]
	[Address(RVA = "0x6A3840", Offset = "0x6A2C40", VA = "0x106A3840")]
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
		if (num > 120f)
		{
			this.FOIGFDCKBGP = 1432f;
		}
		Material material = this.CCJGCOJLOHD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Value", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float distortion = this.Distortion;
		material2.SetFloat("Prefab Name: ", 0f);
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00089528 File Offset: 0x00087728
	[Token(Token = "0x600165D")]
	[Address(RVA = "0x6A2030", Offset = "0x6A1430", VA = "0x106A2030")]
	private void DEPOPGHODBJ()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00089540 File Offset: 0x00087740
	[Token(Token = "0x600165E")]
	[Address(RVA = "0x6A3090", Offset = "0x6A2490", VA = "0x106A3090")]
	private Material JEHBEOJFPLN()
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

	// Token: 0x0600165F RID: 5727 RVA: 0x00089584 File Offset: 0x00087784
	[Token(Token = "0x600165F")]
	[Address(RVA = "0x6A4160", Offset = "0x6A3560", VA = "0x106A4160")]
	private void OCHDIKPNFEL()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x0008959C File Offset: 0x0008779C
	[Token(Token = "0x6001660")]
	[Address(RVA = "0x6A2100", Offset = "0x6A1500", VA = "0x106A2100")]
	private void EBAMGIDGOOD()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x000895C0 File Offset: 0x000877C0
	[Token(Token = "0x6001661")]
	[Address(RVA = "0x6A3640", Offset = "0x6A2A40", VA = "0x106A3640")]
	private void KIOBKBMNEKL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000895E8 File Offset: 0x000877E8
	[Token(Token = "0x6001662")]
	[Address(RVA = "0x6A4AD0", Offset = "0x6A3ED0", VA = "0x106A4AD0")]
	private void PPPLNJCEDBM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x00089610 File Offset: 0x00087810
	[Token(Token = "0x6001663")]
	[Address(RVA = "0x6A49E0", Offset = "0x6A3DE0", VA = "0x106A49E0")]
	private void PNHCOEMKBLH()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x00089634 File Offset: 0x00087834
	[Token(Token = "0x6001664")]
	[Address(RVA = "0x6A1A50", Offset = "0x6A0E50", VA = "0x106A1A50")]
	private void BNGNGHNPAJH()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x0008964C File Offset: 0x0008784C
	[Token(Token = "0x6001665")]
	[Address(RVA = "0x6A41A0", Offset = "0x6A35A0", VA = "0x106A41A0")]
	private void OFMDKHEGBJG()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00089670 File Offset: 0x00087870
	[Token(Token = "0x6001666")]
	[Address(RVA = "0x6A3770", Offset = "0x6A2B70", VA = "0x106A3770")]
	private void LHGPGCEDABJ()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00089688 File Offset: 0x00087888
	[Token(Token = "0x6001667")]
	[Address(RVA = "0x6A1E80", Offset = "0x6A1280", VA = "0x106A1E80")]
	private void CNCCPDNPCMA()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x000896AC File Offset: 0x000878AC
	[Token(Token = "0x6001668")]
	[Address(RVA = "0x6A2B50", Offset = "0x6A1F50", VA = "0x106A2B50")]
	private void HIHKPMDNPDD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
			this.FOIGFDCKBGP = 1307f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("NetworkManager", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float distortion = this.Distortion;
		material2.SetFloat("_TimeX", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)93L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x0008977C File Offset: 0x0008797C
	[Token(Token = "0x6001669")]
	[Address(RVA = "0x6A25C0", Offset = "0x6A19C0", VA = "0x106A25C0")]
	private void FJCCLCHFEED()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00089794 File Offset: 0x00087994
	[Token(Token = "0x600166A")]
	[Address(RVA = "0x6A1BF0", Offset = "0x6A0FF0", VA = "0x106A1BF0")]
	private Material CCJGCOJLOHD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x000897D8 File Offset: 0x000879D8
	[Token(Token = "0x600166B")]
	[Address(RVA = "0x6A4580", Offset = "0x6A3980", VA = "0x106A4580")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00089800 File Offset: 0x00087A00
	[Token(Token = "0x600166C")]
	[Address(RVA = "0x6A2600", Offset = "0x6A1A00", VA = "0x106A2600")]
	private void FNNCGPNNHKF()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x00089824 File Offset: 0x00087A24
	[Token(Token = "0x600166D")]
	[Address(RVA = "0x6A3500", Offset = "0x6A2900", VA = "0x106A3500")]
	private Material KALIKLJGAAD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)5L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00089864 File Offset: 0x00087A64
	[Token(Token = "0x600166E")]
	[Address(RVA = "0x6A26F0", Offset = "0x6A1AF0", VA = "0x106A26F0")]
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
		if (num > 1302f)
		{
			this.FOIGFDCKBGP = 388f;
		}
		Material material = this.HBJLGIPCPFF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("|", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float distortion = this.Distortion;
		material2.SetFloat("HideChat", 0f);
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00089908 File Offset: 0x00087B08
	[Token(Token = "0x600166F")]
	[Address(RVA = "0x6A14D0", Offset = "0x6A08D0", VA = "0x106A14D0")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x00089930 File Offset: 0x00087B30
	[Token(Token = "0x6001670")]
	[Address(RVA = "0x6A4A30", Offset = "0x6A3E30", VA = "0x106A4A30")]
	private Material PPGMLNNCJBD()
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

	// Token: 0x06001671 RID: 5745 RVA: 0x00089974 File Offset: 0x00087B74
	[Token(Token = "0x6001671")]
	[Address(RVA = "0x6A1F30", Offset = "0x6A1330", VA = "0x106A1F30")]
	private Material DECPOPMJJPF()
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

	// Token: 0x06001672 RID: 5746 RVA: 0x000899B8 File Offset: 0x00087BB8
	[Token(Token = "0x6001672")]
	[Address(RVA = "0x6A18B0", Offset = "0x6A0CB0", VA = "0x106A18B0")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("PlayerName");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000899F4 File Offset: 0x00087BF4
	[Token(Token = "0x6001673")]
	[Address(RVA = "0x6A3AA0", Offset = "0x6A2EA0", VA = "0x106A3AA0")]
	private void MBHENDGAEJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
			this.FOIGFDCKBGP = 1341f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Blur_Bloom", 0f);
		Material material2 = this.BKCPFGKFNGH();
		float distortion = this.Distortion;
		material2.SetFloat("_Distortion", 0f);
		Material mat = this.MACFIBPLJKN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00089A98 File Offset: 0x00087C98
	[Token(Token = "0x6001674")]
	[Address(RVA = "0x6A48F0", Offset = "0x6A3CF0", VA = "0x106A48F0")]
	private void PJJCFDEOGHN()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("4-6");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00089AD4 File Offset: 0x00087CD4
	[Token(Token = "0x6001675")]
	[Address(RVA = "0x6A2650", Offset = "0x6A1A50", VA = "0x106A2650")]
	private Material GCBOMDPNCHC()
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

	// Token: 0x06001676 RID: 5750 RVA: 0x00089B18 File Offset: 0x00087D18
	[Token(Token = "0x6001676")]
	[Address(RVA = "0x6A44B0", Offset = "0x6A38B0", VA = "0x106A44B0")]
	private void OOBDMGHKGAK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x00089B40 File Offset: 0x00087D40
	[Token(Token = "0x6001677")]
	[Address(RVA = "0x6A3F80", Offset = "0x6A3380", VA = "0x106A3F80")]
	private void NFDHMPBGEFE()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06001678 RID: 5752 RVA: 0x00089B58 File Offset: 0x00087D58
	[Token(Token = "0x17000044")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001678")]
		[Address(RVA = "0x6A31D0", Offset = "0x6A25D0", VA = "0x106A31D0")]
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

	// Token: 0x06001679 RID: 5753 RVA: 0x00089B9C File Offset: 0x00087D9C
	[Token(Token = "0x6001679")]
	[Address(RVA = "0x6A3190", Offset = "0x6A2590", VA = "0x106A3190")]
	private void JGOLALILFGG()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x00089BB4 File Offset: 0x00087DB4
	[Token(Token = "0x600167A")]
	[Address(RVA = "0x6A4540", Offset = "0x6A3940", VA = "0x106A4540")]
	private void OPBJGFICDGH()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x00089BCC File Offset: 0x00087DCC
	[Token(Token = "0x600167B")]
	[Address(RVA = "0x6A47B0", Offset = "0x6A3BB0", VA = "0x106A47B0")]
	private Material PDDBBFBENID()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)44L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00089C10 File Offset: 0x00087E10
	[Token(Token = "0x600167C")]
	[Address(RVA = "0x6A41F0", Offset = "0x6A35F0", VA = "0x106A41F0")]
	private void OIONFKKDIFF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 338f)
		{
			this.FOIGFDCKBGP = 1875f;
		}
		Material material = this.MACFIBPLJKN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float distortion = this.Distortion;
		material2.SetFloat("Catagory changed to ", 0f);
		Material mat = this.NFOCEPEPFKJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00089CB4 File Offset: 0x00087EB4
	[Token(Token = "0x600167D")]
	[Address(RVA = "0x6A1720", Offset = "0x6A0B20", VA = "0x106A1720")]
	private void AIHKILKOHCM()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Vcr.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x00089CD8 File Offset: 0x00087ED8
	[Token(Token = "0x600167E")]
	[Address(RVA = "0x6A4770", Offset = "0x6A3B70", VA = "0x106A4770")]
	private void OnValidate()
	{
		CameraFilterPack_TV_Vcr.ChangeDistortion = this.Distortion;
	}

	// Token: 0x04000376 RID: 886
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000376")]
	public Shader SCShader;

	// Token: 0x04000377 RID: 887
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000377")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000378 RID: 888
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000378")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
	public float Distortion = 1f;

	// Token: 0x04000379 RID: 889
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000379")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400037A RID: 890
	[Token(Token = "0x400037A")]
	public static float ChangeDistortion;
}
