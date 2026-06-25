using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200006D RID: 109
[Token(Token = "0x200006D")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28840", Offset = "0x27C40")]
public class CameraFilterPack_Oculus_NightVision1 : MonoBehaviour
{
	// Token: 0x0600140D RID: 5133 RVA: 0x0007CF24 File Offset: 0x0007B124
	[Token(Token = "0x600140D")]
	[Address(RVA = "0xF6D010", Offset = "0xF6C410", VA = "0x10F6D010")]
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
		if (num > 458f)
		{
			this.FOIGFDCKBGP = 1331f;
		}
		Material material = this.DEKHEPPBHPH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AO 3 - ApplyDebug", 0f);
		Material material2 = this.EDCDEKHGELF();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("FOG_LINEAR", 0f);
		Material material3 = this.EDCDEKHGELF();
		Material material4 = this.FFPCKHIAGLP();
		float vignette = this.Vignette;
		Material material5 = this.GGAPELFPMPD;
		float linecount = this.Linecount;
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0007CFF4 File Offset: 0x0007B1F4
	[Token(Token = "0x600140E")]
	[Address(RVA = "0xF6BA70", Offset = "0xF6AE70", VA = "0x10F6BA70")]
	private void DJACHDFJAHI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0007D01C File Offset: 0x0007B21C
	[Token(Token = "0x600140F")]
	[Address(RVA = "0xF71F40", Offset = "0xF71340", VA = "0x10F71F40")]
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
		if (num > 1862f)
		{
			this.FOIGFDCKBGP = 636f;
		}
		Material material = this.AFHINAGPOBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ScreenResolution", 0f);
		Material material2 = this.DCFFPGBNFFF();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Quality level changed to ", 0f);
		Material material3 = this.HOHIPIKCBDA();
		Material material4 = this.EOMAKGFPIBB();
		float vignette = this.Vignette;
		Material material5 = this.DMLBJCMHPNL();
		float linecount = this.Linecount;
		Material mat = this.BENEDMLLJJC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x0007D0EC File Offset: 0x0007B2EC
	[Token(Token = "0x6001410")]
	[Address(RVA = "0xF6AC90", Offset = "0xF6A090", VA = "0x10F6AC90")]
	private void BHJNMMJGCBF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1921f)
		{
			this.FOIGFDCKBGP = 1035f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("VerticalSpeed", 0f);
		Material material2 = this.HOHIPIKCBDA();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_Purkinje", 0f);
		Material material3 = this.DEKHEPPBHPH();
		Material material4 = this.JAIHLNDHNEI();
		float vignette = this.Vignette;
		Material material5 = this.KPCHEJMAEEP();
		float linecount = this.Linecount;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0007D1BC File Offset: 0x0007B3BC
	[Token(Token = "0x6001411")]
	[Address(RVA = "0xF70C60", Offset = "0xF70060", VA = "0x10F70C60")]
	private void NMADBMJINMN()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("ConnectingFade");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0007D204 File Offset: 0x0007B404
	[Token(Token = "0x6001412")]
	[Address(RVA = "0xF6ABF0", Offset = "0xF69FF0", VA = "0x10F6ABF0")]
	private Material BENEDMLLJJC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-117L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x0007D248 File Offset: 0x0007B448
	[Token(Token = "0x6001413")]
	[Address(RVA = "0xF6DB70", Offset = "0xF6CF70", VA = "0x10F6DB70")]
	private void ICNKGFOOHAP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 298f)
		{
			this.FOIGFDCKBGP = 95f;
		}
		Material material = this.AFHINAGPOBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::SyncForcedPosition(UnityEngine.Vector3)", 0f);
		Material material2 = this.HECEOAFCMFD();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("", 0f);
		Material material3 = this.EOMAKGFPIBB();
		Material material4 = this.HLFJFBIMKAI();
		float vignette = this.Vignette;
		Material material5 = this.HLFJFBIMKAI();
		float linecount = this.Linecount;
		Material mat = this.OPBEOHPODBH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x0007D318 File Offset: 0x0007B518
	[Token(Token = "0x6001414")]
	[Address(RVA = "0xF700D0", Offset = "0xF6F4D0", VA = "0x10F700D0")]
	private void MLJMHNFBPMF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0007D340 File Offset: 0x0007B540
	[Token(Token = "0x6001415")]
	[Address(RVA = "0xF6E260", Offset = "0xF6D660", VA = "0x10F6E260")]
	private void IPDLFBBAIEL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 619f)
		{
			this.FOIGFDCKBGP = 1967f;
		}
		Material material = this.PNCBKMPHHOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Medium", 0f);
		Material material2 = this.FFPCKHIAGLP();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("XFrame/XFrame Default", 0f);
		Material material3 = this.FFPCKHIAGLP();
		Material material4 = this.HLFJFBIMKAI();
		float vignette = this.Vignette;
		Material material5 = this.HOHIPIKCBDA();
		float linecount = this.Linecount;
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0007D410 File Offset: 0x0007B610
	[Token(Token = "0x6001416")]
	[Address(RVA = "0xF6E1F0", Offset = "0xF6D5F0", VA = "0x10F6E1F0")]
	private void IOPKCHAODFD()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0007D458 File Offset: 0x0007B658
	[Token(Token = "0x6001417")]
	[Address(RVA = "0xF6EEA0", Offset = "0xF6E2A0", VA = "0x10F6EEA0")]
	private void KJCJPPLLNNK()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x0007D4A0 File Offset: 0x0007B6A0
	[Token(Token = "0x6001418")]
	[Address(RVA = "0xF6ED10", Offset = "0xF6E110", VA = "0x10F6ED10")]
	private void KHJCKHFPDDB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x0007D4C8 File Offset: 0x0007B6C8
	[Token(Token = "0x6001419")]
	[Address(RVA = "0xF6DF00", Offset = "0xF6D300", VA = "0x10F6DF00")]
	private void IMGFOELFCGB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x0007D4F0 File Offset: 0x0007B6F0
	[Token(Token = "0x600141A")]
	[Address(RVA = "0xF6E560", Offset = "0xF6D960", VA = "0x10F6E560")]
	private void JCODKLOEFJM()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x0007D538 File Offset: 0x0007B738
	[Token(Token = "0x600141B")]
	[Address(RVA = "0xF6AA40", Offset = "0xF69E40", VA = "0x10F6AA40")]
	private void ALEMFPHDHKI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x0007D560 File Offset: 0x0007B760
	[Token(Token = "0x600141C")]
	[Address(RVA = "0xF71E40", Offset = "0xF71240", VA = "0x10F71E40")]
	private void PGACGNLHMCL()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("None");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0007D5A8 File Offset: 0x0007B7A8
	[Token(Token = "0x600141D")]
	[Address(RVA = "0xF71BE0", Offset = "0xF70FE0", VA = "0x10F71BE0")]
	private void PEFOGIGEONH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
			this.FOIGFDCKBGP = 1165f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("COLOR_GRADING", 0f);
		Material material2 = this.AFHINAGPOBJ();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material material4 = this.OPBEOHPODBH();
		float vignette = this.Vignette;
		Material material5 = this.FFPCKHIAGLP();
		float linecount = this.Linecount;
		Material mat = this.CCJGCOJLOHD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x0007D678 File Offset: 0x0007B878
	[Token(Token = "0x600141E")]
	[Address(RVA = "0xF6A480", Offset = "0xF69880", VA = "0x10F6A480")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x0007D6A0 File Offset: 0x0007B8A0
	[Token(Token = "0x600141F")]
	[Address(RVA = "0xF6B9D0", Offset = "0xF6ADD0", VA = "0x10F6B9D0")]
	private Material DHFLGLJFIMG()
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

	// Token: 0x06001420 RID: 5152 RVA: 0x0007D6E4 File Offset: 0x0007B8E4
	[Token(Token = "0x6001420")]
	[Address(RVA = "0xF722D0", Offset = "0xF716D0", VA = "0x10F722D0")]
	private void Start()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("CameraFilterPack/Oculus_NightVision1");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x0007D72C File Offset: 0x0007B92C
	[Token(Token = "0x6001421")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void PEGHDHAMKID()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x0007D740 File Offset: 0x0007B940
	[Token(Token = "0x6001422")]
	[Address(RVA = "0xF71030", Offset = "0xF70430", VA = "0x10F71030")]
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
		if (num > 819f)
		{
			this.FOIGFDCKBGP = 691f;
		}
		Material material = this.AFHINAGPOBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("No character input script has been attached to this gameobject", 0f);
		Material material2 = this.GGAPELFPMPD;
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("SceneLight", 0f);
		Material material3 = this.HLFJFBIMKAI();
		Material material4 = this.DCFFPGBNFFF();
		float vignette = this.Vignette;
		Material material5 = this.PNCBKMPHHOA();
		float linecount = this.Linecount;
		Material mat = this.PNCBKMPHHOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x0007D810 File Offset: 0x0007BA10
	[Token(Token = "0x6001423")]
	[Address(RVA = "0xF72340", Offset = "0xF71740", VA = "0x10F72340")]
	public CameraFilterPack_Oculus_NightVision1()
	{
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0007D84C File Offset: 0x0007BA4C
	[Token(Token = "0x6001424")]
	[Address(RVA = "0xF72230", Offset = "0xF71630", VA = "0x10F72230")]
	private Material PNCBKMPHHOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)104L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0007D890 File Offset: 0x0007BA90
	[Token(Token = "0x6001425")]
	[Address(RVA = "0xF6DF90", Offset = "0xF6D390", VA = "0x10F6DF90")]
	private void IOJIELEGOPP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 906f)
		{
			this.FOIGFDCKBGP = 1100f;
		}
		Material material = this.BLCLMGFNGPK();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("FOG_EXP2", 0f);
		Material material2 = this.GGAPELFPMPD;
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("CameraFilterPack/TV_Vcr", 0f);
		Material material3 = this.FFPCKHIAGLP();
		Material material4 = this.HECEOAFCMFD();
		float vignette = this.Vignette;
		Material material5 = this.BKCPFGKFNGH();
		float linecount = this.Linecount;
		Material mat = this.DMLBJCMHPNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0007D960 File Offset: 0x0007BB60
	[Token(Token = "0x6001426")]
	[Address(RVA = "0xF6AAD0", Offset = "0xF69ED0", VA = "0x10F6AAD0")]
	private void APAHOIALPOB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x0007D988 File Offset: 0x0007BB88
	[Token(Token = "0x6001427")]
	[Address(RVA = "0xF6B800", Offset = "0xF6AC00", VA = "0x10F6B800")]
	private Material DCFFPGBNFFF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-1L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x0007D9C8 File Offset: 0x0007BBC8
	[Token(Token = "0x6001428")]
	[Address(RVA = "0xF6A9B0", Offset = "0xF69DB0", VA = "0x10F6A9B0")]
	private void AKNKNHGCFKC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x0007D9F0 File Offset: 0x0007BBF0
	[Token(Token = "0x6001429")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void FFELFMCAMBI()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x0007DA04 File Offset: 0x0007BC04
	[Token(Token = "0x600142A")]
	[Address(RVA = "0xF6E7E0", Offset = "0xF6DBE0", VA = "0x10F6E7E0")]
	private void JLBDNAIAOLK()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_BlurScale");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x0007DA4C File Offset: 0x0007BC4C
	[Token(Token = "0x600142B")]
	[Address(RVA = "0xF6D870", Offset = "0xF6CC70", VA = "0x10F6D870")]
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
		if (num > 538f)
		{
			this.FOIGFDCKBGP = 56f;
		}
		Material material = this.IEBBKMIJBOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("OnPointerClick", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Player", 0f);
		Material material3 = this.KPCHEJMAEEP();
		Material material4 = this.DLOBBBPOLIP();
		float vignette = this.Vignette;
		Material material5 = this.CDHLJFHMMPJ();
		float linecount = this.Linecount;
		Material mat = this.EDCDEKHGELF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x0007DB1C File Offset: 0x0007BD1C
	[Token(Token = "0x600142C")]
	[Address(RVA = "0xF6FE70", Offset = "0xF6F270", VA = "0x10F6FE70")]
	private void MJBODIEBJBB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 943f)
		{
			this.FOIGFDCKBGP = 1598f;
		}
		Material material = this.DLOBBBPOLIP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AO 1 - ComputeOcclusion", 0f);
		Material material2 = this.DHFLGLJFIMG();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_Vignetting", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material material4 = this.GGAPELFPMPD;
		float vignette = this.Vignette;
		Material material5 = this.JAIHLNDHNEI();
		float linecount = this.Linecount;
		Material mat = this.CCJGCOJLOHD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x0007DBEC File Offset: 0x0007BDEC
	[Token(Token = "0x600142D")]
	[Address(RVA = "0xF717F0", Offset = "0xF70BF0", VA = "0x10F717F0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x0007DC14 File Offset: 0x0007BE14
	[Token(Token = "0x600142E")]
	[Address(RVA = "0xF6F050", Offset = "0xF6E450", VA = "0x10F6F050")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0007DC3C File Offset: 0x0007BE3C
	[Token(Token = "0x600142F")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void ILPGCIGJFCD()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x0007DC50 File Offset: 0x0007BE50
	[Token(Token = "0x6001430")]
	[Address(RVA = "0xF6F9B0", Offset = "0xF6EDB0", VA = "0x10F6F9B0")]
	private void MGEBBFMAFIO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1179f)
		{
			this.FOIGFDCKBGP = 213f;
		}
		Material material = this.JAIHLNDHNEI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_DotSize", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_BloomSourceDepth", 0f);
		Material material3 = this.DLOBBBPOLIP();
		Material material4 = this.DCFFPGBNFFF();
		float vignette = this.Vignette;
		Material material5 = this.BOIDBBCIBLG();
		float linecount = this.Linecount;
		Material mat = this.DMLBJCMHPNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x0007DD20 File Offset: 0x0007BF20
	[Token(Token = "0x6001431")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void AACNOHNCFDJ()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x0007DD34 File Offset: 0x0007BF34
	[Token(Token = "0x6001432")]
	[Address(RVA = "0xF6BDB0", Offset = "0xF6B1B0", VA = "0x10F6BDB0")]
	private void DOGEBGBAKEP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x0007DD5C File Offset: 0x0007BF5C
	[Token(Token = "0x6001433")]
	[Address(RVA = "0xF6A620", Offset = "0xF69A20", VA = "0x10F6A620")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 867f)
		{
			this.FOIGFDCKBGP = 354f;
		}
		Material material = this.BKCPFGKFNGH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.DEKHEPPBHPH();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("FurColorR", 0f);
		Material material3 = this.AFHINAGPOBJ();
		Material material4 = this.DHFLGLJFIMG();
		float vignette = this.Vignette;
		Material material5 = this.BENEDMLLJJC();
		float linecount = this.Linecount;
		Material mat = this.HLFJFBIMKAI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x0007DE2C File Offset: 0x0007C02C
	[Token(Token = "0x6001434")]
	[Address(RVA = "0xF6A510", Offset = "0xF69910", VA = "0x10F6A510")]
	private Material AFHINAGPOBJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-113L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x0007DE70 File Offset: 0x0007C070
	[Token(Token = "0x6001435")]
	[Address(RVA = "0xF6AEF0", Offset = "0xF6A2F0", VA = "0x10F6AEF0")]
	private void BIEOLLLAAAO()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_FurColor");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x0007DEB8 File Offset: 0x0007C0B8
	[Token(Token = "0x6001436")]
	[Address(RVA = "0xF6E850", Offset = "0xF6DC50", VA = "0x10F6E850")]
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
		if (num > 132f)
		{
			this.FOIGFDCKBGP = 1755f;
		}
		Material material = this.OPBEOHPODBH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.", 0f);
		Material material2 = this.GGAPELFPMPD;
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("ROOM ", 0f);
		Material material3 = this.CCJGCOJLOHD();
		Material material4 = this.KPCHEJMAEEP();
		float vignette = this.Vignette;
		Material material5 = this.KPCHEJMAEEP();
		float linecount = this.Linecount;
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x0007DF88 File Offset: 0x0007C188
	[Token(Token = "0x6001437")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void BEJKGLHIFJA()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x0007DF9C File Offset: 0x0007C19C
	[Token(Token = "0x6001438")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void IOCMBFKBCCM()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x0007DFB0 File Offset: 0x0007C1B0
	[Token(Token = "0x6001439")]
	[Address(RVA = "0xF6F6C0", Offset = "0xF6EAC0", VA = "0x10F6F6C0")]
	private void MCPEJCCLCOJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x0007DFD8 File Offset: 0x0007C1D8
	[Token(Token = "0x600143A")]
	[Address(RVA = "0xF6B700", Offset = "0xF6AB00", VA = "0x10F6B700")]
	private void DADJDHLPIHF()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_Wavetint");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x0007E020 File Offset: 0x0007C220
	[Token(Token = "0x600143B")]
	[Address(RVA = "0xF6AF60", Offset = "0xF6A360", VA = "0x10F6AF60")]
	private Material BKCPFGKFNGH()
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

	// Token: 0x0600143C RID: 5180 RVA: 0x0007E060 File Offset: 0x0007C260
	[Token(Token = "0x600143C")]
	[Address(RVA = "0xF6DDD0", Offset = "0xF6D1D0", VA = "0x10F6DDD0")]
	private Material IEBBKMIJBOA()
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

	// Token: 0x0600143D RID: 5181 RVA: 0x0007E0A4 File Offset: 0x0007C2A4
	[Token(Token = "0x600143D")]
	[Address(RVA = "0xF6F170", Offset = "0xF6E570", VA = "0x10F6F170")]
	private void LKOIMCPKKBB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1728f)
		{
			this.FOIGFDCKBGP = 174f;
		}
		Material material = this.CCJGCOJLOHD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BlendDst", 0f);
		Material material2 = this.DLOBBBPOLIP();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_FadeFX", 0f);
		Material material3 = this.HLFJFBIMKAI();
		Material material4 = this.HOHIPIKCBDA();
		float vignette = this.Vignette;
		Material material5 = this.KPCHEJMAEEP();
		float linecount = this.Linecount;
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x0007E174 File Offset: 0x0007C374
	[Token(Token = "0x600143E")]
	[Address(RVA = "0xF6B0A0", Offset = "0xF6A4A0", VA = "0x10F6B0A0")]
	private Material BOIDBBCIBLG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-75L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x0007E1B8 File Offset: 0x0007C3B8
	[Token(Token = "0x600143F")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void Update()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x0007E1CC File Offset: 0x0007C3CC
	[Token(Token = "0x6001440")]
	[Address(RVA = "0xF70FC0", Offset = "0xF703C0", VA = "0x10F70FC0")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find(" has vertex colors: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x0007E214 File Offset: 0x0007C414
	[Token(Token = "0x6001441")]
	[Address(RVA = "0xF6C570", Offset = "0xF6B970", VA = "0x10F6C570")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x0007E25C File Offset: 0x0007C45C
	[Token(Token = "0x6001442")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void OGKKALAKJGA()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x0007E270 File Offset: 0x0007C470
	[Token(Token = "0x6001443")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void ODPCHDMEINM()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x0007E284 File Offset: 0x0007C484
	[Token(Token = "0x6001444")]
	[Address(RVA = "0xF6EF10", Offset = "0xF6E310", VA = "0x10F6EF10")]
	private void KOOMBPBIIHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x0007E2AC File Offset: 0x0007C4AC
	[Token(Token = "0x6001445")]
	[Address(RVA = "0xF6B000", Offset = "0xF6A400", VA = "0x10F6B000")]
	private Material BLCLMGFNGPK()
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

	// Token: 0x06001446 RID: 5190 RVA: 0x0007E2F0 File Offset: 0x0007C4F0
	[Token(Token = "0x6001446")]
	[Address(RVA = "0xF6A910", Offset = "0xF69D10", VA = "0x10F6A910")]
	private Material AJIHAHCPJCD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-55L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x0007E334 File Offset: 0x0007C534
	[Token(Token = "0x6001447")]
	[Address(RVA = "0xF6BB00", Offset = "0xF6AF00", VA = "0x10F6BB00")]
	private void DJBDOHEFIDP()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("e");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x0007E37C File Offset: 0x0007C57C
	[Token(Token = "0x6001448")]
	[Address(RVA = "0xF71AE0", Offset = "0xF70EE0", VA = "0x10F71AE0")]
	private void PCDHJIAEGOI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x0007E3A4 File Offset: 0x0007C5A4
	[Token(Token = "0x6001449")]
	[Address(RVA = "0xF714F0", Offset = "0xF708F0", VA = "0x10F714F0")]
	private Material OPBEOHPODBH()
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

	// Token: 0x0600144A RID: 5194 RVA: 0x0007E3E4 File Offset: 0x0007C5E4
	[Token(Token = "0x600144A")]
	[Address(RVA = "0xF6F750", Offset = "0xF6EB50", VA = "0x10F6F750")]
	private void MFBADDLNBPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 671f)
		{
			this.FOIGFDCKBGP = 298f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Parasite", 0f);
		Material material2 = this.DMLBJCMHPNL();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("", 0f);
		Material material3 = this.EDCDEKHGELF();
		Material material4 = this.AJIHAHCPJCD();
		float vignette = this.Vignette;
		Material material5 = this.OPBEOHPODBH();
		float linecount = this.Linecount;
		Material mat = this.BENEDMLLJJC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
	[Token(Token = "0x600144B")]
	[Address(RVA = "0xF6BC00", Offset = "0xF6B000", VA = "0x10F6BC00")]
	private Material DLOBBBPOLIP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-72L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x0007E4F8 File Offset: 0x0007C6F8
	[Token(Token = "0x600144C")]
	[Address(RVA = "0xF6B570", Offset = "0xF6A970", VA = "0x10F6B570")]
	private void CIBHHEJFJHP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x0007E520 File Offset: 0x0007C720
	[Token(Token = "0x600144D")]
	[Address(RVA = "0xF6CBD0", Offset = "0xF6BFD0", VA = "0x10F6CBD0")]
	private void GHMFGJIKOAH()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_CompareParams");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x0007E568 File Offset: 0x0007C768
	[Token(Token = "0x600144E")]
	[Address(RVA = "0xF6FC10", Offset = "0xF6F010", VA = "0x10F6FC10")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1687f)
		{
			this.FOIGFDCKBGP = 226f;
		}
		Material material = this.DHFLGLJFIMG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("KickButton", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_GreenAmplifier", 0f);
		Material material3 = this.DHFLGLJFIMG();
		Material material4 = this.EOMAKGFPIBB();
		float vignette = this.Vignette;
		Material material5 = this.CCJGCOJLOHD();
		float linecount = this.Linecount;
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x0007E638 File Offset: 0x0007C838
	[Token(Token = "0x600144F")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void BJGHNJGBANH()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0007E64C File Offset: 0x0007C84C
	[Token(Token = "0x6001450")]
	[Address(RVA = "0xF6C140", Offset = "0xF6B540", VA = "0x10F6C140")]
	private void EJJFKEGHILJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0007E674 File Offset: 0x0007C874
	[Token(Token = "0x6001451")]
	[Address(RVA = "0xF6C650", Offset = "0xF6BA50", VA = "0x10F6C650")]
	private void FKFFCCBAGEP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1353f)
		{
			this.FOIGFDCKBGP = 1658f;
		}
		Material material = this.IEBBKMIJBOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Room ", 0f);
		Material material2 = this.BLCLMGFNGPK();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Action", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material material4 = this.OPBEOHPODBH();
		float vignette = this.Vignette;
		Material material5 = this.DEKHEPPBHPH();
		float linecount = this.Linecount;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x0007E744 File Offset: 0x0007C944
	[Token(Token = "0x6001452")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void ANDHEAEGCAL()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x0007E758 File Offset: 0x0007C958
	[Token(Token = "0x6001453")]
	[Address(RVA = "0xF6C8B0", Offset = "0xF6BCB0", VA = "0x10F6C8B0")]
	private void GAODEPHLGBI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x0007E780 File Offset: 0x0007C980
	[Token(Token = "0x6001454")]
	[Address(RVA = "0xF6EFB0", Offset = "0xF6E3B0", VA = "0x10F6EFB0")]
	private Material KPCHEJMAEEP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x0007E7C4 File Offset: 0x0007C9C4
	[Token(Token = "0x6001455")]
	[Address(RVA = "0xF6CF80", Offset = "0xF6C380", VA = "0x10F6CF80")]
	private void HDNFDNJDNDP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x0007E7EC File Offset: 0x0007C9EC
	[Token(Token = "0x6001456")]
	[Address(RVA = "0xF6F0E0", Offset = "0xF6E4E0", VA = "0x10F6F0E0")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x0007E814 File Offset: 0x0007CA14
	[Token(Token = "0x6001457")]
	[Address(RVA = "0xF6DE70", Offset = "0xF6D270", VA = "0x10F6DE70")]
	private void IFPHAKBMAGM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x0007E83C File Offset: 0x0007CA3C
	[Token(Token = "0x6001458")]
	[Address(RVA = "0xF703C0", Offset = "0xF6F7C0", VA = "0x10F703C0")]
	private void NCOFDHOMKBN()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("9");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x0007E884 File Offset: 0x0007CA84
	[Token(Token = "0x6001459")]
	[Address(RVA = "0xF6B430", Offset = "0xF6A830", VA = "0x10F6B430")]
	private Material CCJGCOJLOHD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)69L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x0007E8C8 File Offset: 0x0007CAC8
	[Token(Token = "0x600145A")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void DOGJCBOBBED()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x0007E8DC File Offset: 0x0007CADC
	[Token(Token = "0x600145B")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void HDDNPPLHDLJ()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0007E8F0 File Offset: 0x0007CAF0
	[Token(Token = "0x600145C")]
	[Address(RVA = "0xF6C5E0", Offset = "0xF6B9E0", VA = "0x10F6C5E0")]
	private void FINNGPICAFL()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("FurColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x0007E938 File Offset: 0x0007CB38
	[Token(Token = "0x600145D")]
	[Address(RVA = "0xF70690", Offset = "0xF6FA90", VA = "0x10F70690")]
	private void NGHCAPAOKEI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 327f)
		{
			this.FOIGFDCKBGP = 1062f;
		}
		Material material = this.HOHIPIKCBDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("|", 0f);
		Material material2 = this.DHFLGLJFIMG();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Hidden/Post FX/Builtin Debug Views", 0f);
		Material material3 = this.PNCBKMPHHOA();
		Material material4 = this.BLCLMGFNGPK();
		float vignette = this.Vignette;
		Material material5 = this.HOHIPIKCBDA();
		float linecount = this.Linecount;
		Material mat = this.DLOBBBPOLIP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x0007EA08 File Offset: 0x0007CC08
	[Token(Token = "0x600145E")]
	[Address(RVA = "0xF6D610", Offset = "0xF6CA10", VA = "0x10F6D610")]
	private void HMMABHPFBKK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1537f)
		{
			this.FOIGFDCKBGP = 23f;
		}
		Material material = this.BLCLMGFNGPK();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_NORMAL_MAP_ON", 0f);
		Material material2 = this.EOMAKGFPIBB();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Hidden/Amplify Occlusion/Occlusion", 0f);
		Material material3 = this.CCJGCOJLOHD();
		Material material4 = this.IEBBKMIJBOA();
		float vignette = this.Vignette;
		Material material5 = this.IEBBKMIJBOA();
		float linecount = this.Linecount;
		Material mat = this.HECEOAFCMFD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x0007EAD8 File Offset: 0x0007CCD8
	[Token(Token = "0x600145F")]
	[Address(RVA = "0xF6CF10", Offset = "0xF6C310", VA = "0x10F6CF10")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("Canvas/TriggerZoneText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x0007EB20 File Offset: 0x0007CD20
	[Token(Token = "0x6001460")]
	[Address(RVA = "0xF71880", Offset = "0xF70C80", VA = "0x10F71880")]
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
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_Distortion", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material material4 = this.GGAPELFPMPD;
		float vignette = this.Vignette;
		Material material5 = this.GGAPELFPMPD;
		float linecount = this.Linecount;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0007EBF0 File Offset: 0x0007CDF0
	[Token(Token = "0x6001461")]
	[Address(RVA = "0xF6B3A0", Offset = "0xF6A7A0", VA = "0x10F6B3A0")]
	private void CBKPGPAMLCE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0007EC18 File Offset: 0x0007CE18
	[Token(Token = "0x6001462")]
	[Address(RVA = "0xF6CB40", Offset = "0xF6BF40", VA = "0x10F6CB40")]
	private void GGBOEMLOABA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x0007EC40 File Offset: 0x0007CE40
	[Token(Token = "0x6001463")]
	[Address(RVA = "0xF70430", Offset = "0xF6F830", VA = "0x10F70430")]
	private void NGGIBLHBDKO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 689f)
		{
			this.FOIGFDCKBGP = 279f;
		}
		Material material = this.HOHIPIKCBDA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_DotSize", 0f);
		Material material2 = this.EDCDEKHGELF();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("System.Void Actor::RequestActorState(System.Int32)", 0f);
		Material material3 = this.HLFJFBIMKAI();
		Material material4 = this.CDHLJFHMMPJ();
		float vignette = this.Vignette;
		Material material5 = this.PNCBKMPHHOA();
		float linecount = this.Linecount;
		Material mat = this.CCJGCOJLOHD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x0007ED10 File Offset: 0x0007CF10
	[Token(Token = "0x6001464")]
	[Address(RVA = "0xF6DAD0", Offset = "0xF6CED0", VA = "0x10F6DAD0")]
	private Material HOHIPIKCBDA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-43L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x0007ED54 File Offset: 0x0007CF54
	[Token(Token = "0x6001465")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void HMGFDCPGLNF()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x0007ED68 File Offset: 0x0007CF68
	[Token(Token = "0x6001466")]
	[Address(RVA = "0xF71290", Offset = "0xF70690", VA = "0x10F71290")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1665f)
		{
			this.FOIGFDCKBGP = 785f;
		}
		Material material = this.CDHLJFHMMPJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Blue_R", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Color Grading Log LUT", 0f);
		Material material3 = this.PNCBKMPHHOA();
		Material material4 = this.DHFLGLJFIMG();
		float vignette = this.Vignette;
		Material material5 = this.DEKHEPPBHPH();
		float linecount = this.Linecount;
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0007EE38 File Offset: 0x0007D038
	[Token(Token = "0x6001467")]
	[Address(RVA = "0xF721A0", Offset = "0xF715A0", VA = "0x10F721A0")]
	private void PKMJIKHKDKP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x0007EE60 File Offset: 0x0007D060
	[Token(Token = "0x6001468")]
	[Address(RVA = "0xF6E640", Offset = "0xF6DA40", VA = "0x10F6E640")]
	private void JGGFGALMMEE()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("Credits");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x0007EEA8 File Offset: 0x0007D0A8
	[Token(Token = "0x6001469")]
	[Address(RVA = "0xF6F3D0", Offset = "0xF6E7D0", VA = "0x10F6F3D0")]
	private void LLDOOCNHNHH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1863f)
		{
			this.FOIGFDCKBGP = 798f;
		}
		Material material = this.EOMAKGFPIBB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Starting client", 0f);
		Material material2 = this.EDCDEKHGELF();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("TargetRPC SendActorObject called on server.", 0f);
		Material material3 = this.OPBEOHPODBH();
		Material material4 = this.AJIHAHCPJCD();
		float vignette = this.Vignette;
		Material material5 = this.GGAPELFPMPD;
		float linecount = this.Linecount;
		Material mat = this.DMLBJCMHPNL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x0007EF78 File Offset: 0x0007D178
	[Token(Token = "0x600146A")]
	[Address(RVA = "0xF6BD40", Offset = "0xF6B140", VA = "0x10F6BD40")]
	private void DNBJGCADJMH()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_MainTex");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
	[Token(Token = "0x600146B")]
	[Address(RVA = "0xF6B690", Offset = "0xF6AA90", VA = "0x10F6B690")]
	private void CKCHPDBPLGO()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Manga");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x0007F008 File Offset: 0x0007D208
	[Token(Token = "0x600146C")]
	[Address(RVA = "0xF6C430", Offset = "0xF6B830", VA = "0x10F6C430")]
	private Material EOMAKGFPIBB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)94L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x0007F04C File Offset: 0x0007D24C
	[Token(Token = "0x600146D")]
	[Address(RVA = "0xF6A5B0", Offset = "0xF699B0", VA = "0x10F6A5B0")]
	private void AHLDGJKGJIM()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("%");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x0007F094 File Offset: 0x0007D294
	[Token(Token = "0x600146E")]
	[Address(RVA = "0xF6EE30", Offset = "0xF6E230", VA = "0x10F6EE30")]
	private void KIIJGKFPFOD()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("RPC SetExpression called on server.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x0600146F RID: 5231 RVA: 0x0007F0DC File Offset: 0x0007D2DC
	[Token(Token = "0x1700003F")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600146F")]
		[Address(RVA = "0xF6E6B0", Offset = "0xF6DAB0", VA = "0x10F6E6B0")]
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

	// Token: 0x06001470 RID: 5232 RVA: 0x0007F120 File Offset: 0x0007D320
	[Token(Token = "0x6001470")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void MDHIEEKHMIK()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x0007F134 File Offset: 0x0007D334
	[Token(Token = "0x6001471")]
	[Address(RVA = "0xF6C4D0", Offset = "0xF6B8D0", VA = "0x10F6C4D0")]
	private Material FFPCKHIAGLP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)108L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x0007F178 File Offset: 0x0007D378
	[Token(Token = "0x6001472")]
	[Address(RVA = "0xF6C0A0", Offset = "0xF6B4A0", VA = "0x10F6C0A0")]
	private Material EDCDEKHGELF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-70L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x0007F1BC File Offset: 0x0007D3BC
	[Token(Token = "0x6001473")]
	[Address(RVA = "0xF70160", Offset = "0xF6F560", VA = "0x10F70160")]
	private void MMDCEPFMKJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 51f)
		{
			this.FOIGFDCKBGP = 289f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.BENEDMLLJJC();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Ignore Raycast", 0f);
		Material material3 = this.JAIHLNDHNEI();
		Material material4 = this.BENEDMLLJJC();
		float vignette = this.Vignette;
		Material material5 = this.AJIHAHCPJCD();
		float linecount = this.Linecount;
		Material mat = this.HOHIPIKCBDA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x0007F28C File Offset: 0x0007D48C
	[Token(Token = "0x6001474")]
	[Address(RVA = "0xF6D270", Offset = "0xF6C670", VA = "0x10F6D270")]
	private Material HECEOAFCMFD()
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

	// Token: 0x06001475 RID: 5237 RVA: 0x0007F2D0 File Offset: 0x0007D4D0
	[Token(Token = "0x6001475")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void PHAOONHIBND()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x0007F2E4 File Offset: 0x0007D4E4
	[Token(Token = "0x6001476")]
	[Address(RVA = "0xF6D310", Offset = "0xF6C710", VA = "0x10F6D310")]
	private void HFACDAEPJPP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 977f)
		{
			this.FOIGFDCKBGP = 831f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.IEBBKMIJBOA();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Mesh: ", 0f);
		Material material3 = this.AJIHAHCPJCD();
		Material material4 = this.CCJGCOJLOHD();
		float vignette = this.Vignette;
		Material material5 = this.DLOBBBPOLIP();
		float linecount = this.Linecount;
		Material mat = this.OPBEOHPODBH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x0007F3B4 File Offset: 0x0007D5B4
	[Token(Token = "0x6001477")]
	[Address(RVA = "0xF6C940", Offset = "0xF6BD40", VA = "0x10F6C940")]
	private void GAPAOMIFFFD()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("CharLight");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x0007F3FC File Offset: 0x0007D5FC
	[Token(Token = "0x6001478")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void EDGPGGLMHAP()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x0007F410 File Offset: 0x0007D610
	[Token(Token = "0x6001479")]
	[Address(RVA = "0xF6B140", Offset = "0xF6A540", VA = "0x10F6B140")]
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
		if (num > 1071f)
		{
			this.FOIGFDCKBGP = 1480f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Fog", 0f);
		Material material2 = this.EDCDEKHGELF();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("UNITY_COLORSPACE_GAMMA", 0f);
		Material material3 = this.AJIHAHCPJCD();
		Material material4 = this.JAIHLNDHNEI();
		float vignette = this.Vignette;
		Material material5 = this.EOMAKGFPIBB();
		float linecount = this.Linecount;
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x0007F4E0 File Offset: 0x0007D6E0
	[Token(Token = "0x600147A")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void FFCBLLCCPLP()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x0007F4F4 File Offset: 0x0007D6F4
	[Token(Token = "0x600147B")]
	[Address(RVA = "0xF6C9B0", Offset = "0xF6BDB0", VA = "0x10F6C9B0")]
	private void GCGFJMNAEDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x0007F51C File Offset: 0x0007D71C
	[Token(Token = "0x600147C")]
	[Address(RVA = "0xF6CAB0", Offset = "0xF6BEB0", VA = "0x10F6CAB0")]
	private void GFONPDEFMDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x0007F544 File Offset: 0x0007D744
	[Token(Token = "0x600147D")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void JNCMMINFHPD()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0007F558 File Offset: 0x0007D758
	[Token(Token = "0x600147E")]
	[Address(RVA = "0xF71EB0", Offset = "0xF712B0", VA = "0x10F71EB0")]
	private void PKCDHGGFFFA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x0007F580 File Offset: 0x0007D780
	[Token(Token = "0x600147F")]
	[Address(RVA = "0xF6BE40", Offset = "0xF6B240", VA = "0x10F6BE40")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 847f)
		{
			this.FOIGFDCKBGP = 1253f;
		}
		Material material = this.AFHINAGPOBJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_FoamDistortion", 0f);
		Material material2 = this.DLOBBBPOLIP();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Player", 0f);
		Material material3 = this.CCJGCOJLOHD();
		Material material4 = this.HLFJFBIMKAI();
		float vignette = this.Vignette;
		Material material5 = this.AJIHAHCPJCD();
		float linecount = this.Linecount;
		Material mat = this.DLOBBBPOLIP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x0007F650 File Offset: 0x0007D850
	[Token(Token = "0x6001480")]
	[Address(RVA = "0xF6CA40", Offset = "0xF6BE40", VA = "0x10F6CA40")]
	private void GEIOGONEODG()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("!");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x0007F698 File Offset: 0x0007D898
	[Token(Token = "0x6001481")]
	[Address(RVA = "0xF70B50", Offset = "0xF6FF50", VA = "0x10F70B50")]
	private Material NILMAINIDNF()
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

	// Token: 0x06001482 RID: 5250 RVA: 0x0007F6DC File Offset: 0x0007D8DC
	[Token(Token = "0x6001482")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void MFBBDHKJPIP()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x0007F6F0 File Offset: 0x0007D8F0
	[Token(Token = "0x6001483")]
	[Address(RVA = "0xF6B8A0", Offset = "0xF6ACA0", VA = "0x10F6B8A0")]
	private void DCKCDKDPMKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x0007F718 File Offset: 0x0007D918
	[Token(Token = "0x6001484")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void CPHGBLHEPNN()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x0007F72C File Offset: 0x0007D92C
	[Token(Token = "0x6001485")]
	[Address(RVA = "0xF6A880", Offset = "0xF69C80", VA = "0x10F6A880")]
	private void AJEDJMMHPBG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x0007F754 File Offset: 0x0007D954
	[Token(Token = "0x6001486")]
	[Address(RVA = "0xF70F30", Offset = "0xF70330", VA = "0x10F70F30")]
	private void ODOAGINKMKN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x0007F77C File Offset: 0x0007D97C
	[Token(Token = "0x6001487")]
	[Address(RVA = "0xF708F0", Offset = "0xF6FCF0", VA = "0x10F708F0")]
	private void NHLFMFDIDDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 255f)
		{
			this.FOIGFDCKBGP = 1055f;
		}
		Material material = this.IEBBKMIJBOA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionStrength", 0f);
		Material material2 = this.DLOBBBPOLIP();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("5", 0f);
		Material material3 = this.EDCDEKHGELF();
		Material material4 = this.JAIHLNDHNEI();
		float vignette = this.Vignette;
		Material material5 = this.IEBBKMIJBOA();
		float linecount = this.Linecount;
		Material mat = this.AJIHAHCPJCD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x0007F84C File Offset: 0x0007DA4C
	[Token(Token = "0x6001488")]
	[Address(RVA = "0xF6BB70", Offset = "0xF6AF70", VA = "0x10F6BB70")]
	private void DJMICCPCBAF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x0007F874 File Offset: 0x0007DA74
	[Token(Token = "0x6001489")]
	[Address(RVA = "0xF6BCA0", Offset = "0xF6B0A0", VA = "0x10F6BCA0")]
	private Material DMLBJCMHPNL()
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

	// Token: 0x0600148A RID: 5258 RVA: 0x0007F8B8 File Offset: 0x0007DAB8
	[Token(Token = "0x600148A")]
	[Address(RVA = "0xF71590", Offset = "0xF70990", VA = "0x10F71590")]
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
		if (num > 1688f)
		{
			this.FOIGFDCKBGP = 1188f;
		}
		Material material = this.EDCDEKHGELF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_AO_ApplyOcclusionTexture", 0f);
		Material material2 = this.AJIHAHCPJCD();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("Enemy", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material material4 = this.HLFJFBIMKAI();
		float vignette = this.Vignette;
		Material material5 = this.CDHLJFHMMPJ();
		float linecount = this.Linecount;
		Material mat = this.DLOBBBPOLIP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x0007F988 File Offset: 0x0007DB88
	[Token(Token = "0x600148B")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void JHKLHIHGFBC()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x0007F99C File Offset: 0x0007DB9C
	[Token(Token = "0x600148C")]
	[Address(RVA = "0xF71B70", Offset = "0xF70F70", VA = "0x10F71B70")]
	private void PCKHAFJOGBP()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("_AO_ApplyOcclusionTexture");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x0007F9E4 File Offset: 0x0007DBE4
	[Token(Token = "0x600148D")]
	[Address(RVA = "0xF6CCB0", Offset = "0xF6C0B0", VA = "0x10F6CCB0")]
	private void GJLFPBFNGFM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 324f)
		{
			this.FOIGFDCKBGP = 668f;
		}
		Material material = this.FFPCKHIAGLP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Drawing_Manga_FlashWhite", 0f);
		Material material2 = this.BOIDBBCIBLG();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("PlayerData", 0f);
		Material material3 = this.OPBEOHPODBH();
		Material material4 = this.GGAPELFPMPD;
		float vignette = this.Vignette;
		Material material5 = this.FFPCKHIAGLP();
		float linecount = this.Linecount;
		Material mat = this.EOMAKGFPIBB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x0007FAB4 File Offset: 0x0007DCB4
	[Token(Token = "0x600148E")]
	[Address(RVA = "0xF6F630", Offset = "0xF6EA30", VA = "0x10F6F630")]
	private void LOFBKHJHPNM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x0007FADC File Offset: 0x0007DCDC
	[Token(Token = "0x600148F")]
	[Address(RVA = "0xF6B770", Offset = "0xF6AB70", VA = "0x10F6B770")]
	private void DAGBNJFLHDO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x0007FB04 File Offset: 0x0007DD04
	[Token(Token = "0x6001490")]
	[Address(RVA = "0xF6D570", Offset = "0xF6C970", VA = "0x10F6D570")]
	private Material HLFJFBIMKAI()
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

	// Token: 0x06001491 RID: 5265 RVA: 0x0007FB48 File Offset: 0x0007DD48
	[Token(Token = "0x6001491")]
	[Address(RVA = "0xF6E5D0", Offset = "0xF6D9D0", VA = "0x10F6E5D0")]
	private void JFHOBFAKFAF()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x0007FB90 File Offset: 0x0007DD90
	[Token(Token = "0x6001492")]
	[Address(RVA = "0xF6E4C0", Offset = "0xF6D8C0", VA = "0x10F6E4C0")]
	private Material JAIHLNDHNEI()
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

	// Token: 0x06001493 RID: 5267 RVA: 0x0007FBD4 File Offset: 0x0007DDD4
	[Token(Token = "0x6001493")]
	[Address(RVA = "0xF6A470", Offset = "0xF69870", VA = "0x10F6A470")]
	private void CGKEJKFEOAL()
	{
		bool isPlaying = Application.isPlaying;
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x0007FBE8 File Offset: 0x0007DDE8
	[Token(Token = "0x6001494")]
	[Address(RVA = "0xF6EDA0", Offset = "0xF6E1A0", VA = "0x10F6EDA0")]
	private void KHNMOPMMHEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x0007FC10 File Offset: 0x0007DE10
	[Token(Token = "0x6001495")]
	[Address(RVA = "0xF6CC40", Offset = "0xF6C040", VA = "0x10F6CC40")]
	private void GINJDJBJFIL()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("Box/Text");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x0007FC58 File Offset: 0x0007DE58
	[Token(Token = "0x6001496")]
	[Address(RVA = "0xF6B930", Offset = "0xF6AD30", VA = "0x10F6B930")]
	private Material DEKHEPPBHPH()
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

	// Token: 0x06001497 RID: 5271 RVA: 0x0007FC9C File Offset: 0x0007DE9C
	[Token(Token = "0x6001497")]
	[Address(RVA = "0xF6C1D0", Offset = "0xF6B5D0", VA = "0x10F6C1D0")]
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
		if (num > 1051f)
		{
			this.FOIGFDCKBGP = 1982f;
		}
		Material material = this.AJIHAHCPJCD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Open World", 0f);
		Material material2 = this.KPCHEJMAEEP();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("_Parasite", 0f);
		Material material3 = this.AJIHAHCPJCD();
		Material material4 = this.CCJGCOJLOHD();
		float vignette = this.Vignette;
		Material material5 = this.GGAPELFPMPD;
		float linecount = this.Linecount;
		Material mat = this.JAIHLNDHNEI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x0007FD6C File Offset: 0x0007DF6C
	[Token(Token = "0x6001498")]
	[Address(RVA = "0xF6EAB0", Offset = "0xF6DEB0", VA = "0x10F6EAB0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1000f)
		{
			this.FOIGFDCKBGP = 19f;
		}
		Material material = this.BOIDBBCIBLG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Location", 0f);
		Material material2 = this.HECEOAFCMFD();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("", 0f);
		Material material3 = this.BLCLMGFNGPK();
		Material material4 = this.EDCDEKHGELF();
		float vignette = this.Vignette;
		Material material5 = this.EDCDEKHGELF();
		float linecount = this.Linecount;
		Material mat = this.AFHINAGPOBJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x0007FE3C File Offset: 0x0007E03C
	[Token(Token = "0x6001499")]
	[Address(RVA = "0xF6B600", Offset = "0xF6AA00", VA = "0x10F6B600")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x0007FE64 File Offset: 0x0007E064
	[Token(Token = "0x600149A")]
	[Address(RVA = "0xF70CD0", Offset = "0xF700D0", VA = "0x10F70CD0")]
	private void NPNKPABFNAH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1837f)
		{
			this.FOIGFDCKBGP = 226f;
		}
		Material material = this.OPBEOHPODBH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[PLAYERS]", 0f);
		Material material2 = this.DMLBJCMHPNL();
		float pldkpeceemj = this.PLDKPECEEMJ;
		material2.SetFloat("HideSpeechBubbles", 0f);
		Material material3 = this.DMLBJCMHPNL();
		Material material4 = this.AFHINAGPOBJ();
		float vignette = this.Vignette;
		Material material5 = this.IEBBKMIJBOA();
		float linecount = this.Linecount;
		Material mat = this.IEBBKMIJBOA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x0007FF34 File Offset: 0x0007E134
	[Token(Token = "0x600149B")]
	[Address(RVA = "0xF70BF0", Offset = "0xF6FFF0", VA = "0x10F70BF0")]
	private void NJBOGIIOPEB()
	{
		CameraFilterPack_Oculus_NightVision1.ChangeVignette = this.Vignette;
		CameraFilterPack_Oculus_NightVision1.ChangeLinecount = this.Linecount;
		Shader scshader = Shader.Find("CameraFilterPack/Edge_Edge_filter");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x0007FF7C File Offset: 0x0007E17C
	[Token(Token = "0x600149C")]
	[Address(RVA = "0xF6B4D0", Offset = "0xF6A8D0", VA = "0x10F6B4D0")]
	private Material CDHLJFHMMPJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-88L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x0007FFC0 File Offset: 0x0007E1C0
	[Token(Token = "0x600149D")]
	[Address(RVA = "0xF6E750", Offset = "0xF6DB50", VA = "0x10F6E750")]
	private void JKPGHJNBPGC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x0007FFE8 File Offset: 0x0007E1E8
	[Token(Token = "0x600149E")]
	[Address(RVA = "0xF6AB60", Offset = "0xF69F60", VA = "0x10F6AB60")]
	private void BAPOMLIHNLK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x04000349 RID: 841
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000349")]
	public Shader SCShader;

	// Token: 0x0400034A RID: 842
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400034A")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400034B RID: 843
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400034B")]
	private float PLDKPECEEMJ = 1f;

	// Token: 0x0400034C RID: 844
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400034C")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400034D RID: 845
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400034D")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400034E RID: 846
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400034E")]
	[Attribute(Name = "RangeAttribute", RVA = "0x288C0", Offset = "0x27CC0")]
	public float Vignette = 1.3f;

	// Token: 0x0400034F RID: 847
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400034F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28930", Offset = "0x27D30")]
	public float Linecount = 90f;

	// Token: 0x04000350 RID: 848
	[Token(Token = "0x4000350")]
	public static float ChangeVignette;

	// Token: 0x04000351 RID: 849
	[Token(Token = "0x4000351")]
	public static float ChangeLinecount;
}
