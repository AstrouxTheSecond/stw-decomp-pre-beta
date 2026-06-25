using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200006F RID: 111
[Token(Token = "0x200006F")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28A60", Offset = "0x27E60")]
public class CameraFilterPack_TV_Old_Movie : MonoBehaviour
{
	// Token: 0x06001514 RID: 5396 RVA: 0x00082704 File Offset: 0x00080904
	[Token(Token = "0x6001514")]
	[Address(RVA = "0xF81060", Offset = "0xF80460", VA = "0x10F81060")]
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
		if (num > 404f)
		{
			this.FOIGFDCKBGP = 22f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("RPC SyncAttack called on server.", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float distortion = this.Distortion;
		material2.SetFloat("_NORMAL_MAP_ON", 0f);
		Material mat = this.CBCJCHFHHFC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x000827A8 File Offset: 0x000809A8
	[Token(Token = "0x6001515")]
	[Address(RVA = "0xF80E50", Offset = "0xF80250", VA = "0x10F80E50")]
	private Material CBCJCHFHHFC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-40L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x000827EC File Offset: 0x000809EC
	[Token(Token = "0x6001516")]
	[Address(RVA = "0xF81410", Offset = "0xF80810", VA = "0x10F81410")]
	private void DPBNPLIMMHG()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Ignore Raycast");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x00082828 File Offset: 0x00080A28
	[Token(Token = "0x6001517")]
	[Address(RVA = "0xF831F0", Offset = "0xF825F0", VA = "0x10F831F0")]
	private void OCHDIKPNFEL()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x00082840 File Offset: 0x00080A40
	[Token(Token = "0x6001518")]
	[Address(RVA = "0xF82C60", Offset = "0xF82060", VA = "0x10F82C60")]
	private void MHLMFJMENLA()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x0008287C File Offset: 0x00080A7C
	[Token(Token = "0x6001519")]
	[Address(RVA = "0xF824F0", Offset = "0xF818F0", VA = "0x10F824F0")]
	private void JKPGHJNBPGC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x000828A4 File Offset: 0x00080AA4
	[Token(Token = "0x600151A")]
	[Address(RVA = "0xF82BD0", Offset = "0xF81FD0", VA = "0x10F82BD0")]
	private void MBDBLMJMMDM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x000828CC File Offset: 0x00080ACC
	[Token(Token = "0x600151B")]
	[Address(RVA = "0xF813B0", Offset = "0xF807B0", VA = "0x10F813B0")]
	private void DDHMCFAEEDB()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Menu");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x00082908 File Offset: 0x00080B08
	[Token(Token = "0x600151C")]
	[Address(RVA = "0xF81010", Offset = "0xF80410", VA = "0x10F81010")]
	private void CNCCPDNPCMA()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x0008292C File Offset: 0x00080B2C
	[Token(Token = "0x600151D")]
	[Address(RVA = "0xF83340", Offset = "0xF82740", VA = "0x10F83340")]
	private void OOBDMGHKGAK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00082954 File Offset: 0x00080B54
	[Token(Token = "0x600151E")]
	[Address(RVA = "0xF816F0", Offset = "0xF80AF0", VA = "0x10F816F0")]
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
		if (num > 989f)
		{
			this.FOIGFDCKBGP = 1313f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("x", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float distortion = this.Distortion;
		material2.SetFloat("_SunGhosts4", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)-87L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00082A24 File Offset: 0x00080C24
	[Token(Token = "0x600151F")]
	[Address(RVA = "0xF81BD0", Offset = "0xF80FD0", VA = "0x10F81BD0")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x00082A48 File Offset: 0x00080C48
	[Token(Token = "0x6001520")]
	[Address(RVA = "0xF82920", Offset = "0xF81D20", VA = "0x10F82920")]
	private void LBGJKBAKNJL()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("ModelRoot");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x00082A84 File Offset: 0x00080C84
	[Token(Token = "0x6001521")]
	[Address(RVA = "0xF83230", Offset = "0xF82630", VA = "0x10F83230")]
	private void OEBHPLBBLOO()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x00082AC0 File Offset: 0x00080CC0
	[Token(Token = "0x6001522")]
	[Address(RVA = "0xF80730", Offset = "0xF7FB30", VA = "0x10F80730")]
	private void ADLCPNGOOKI()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Connecting");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x00082AFC File Offset: 0x00080CFC
	[Token(Token = "0x6001523")]
	[Address(RVA = "0xF819B0", Offset = "0xF80DB0", VA = "0x10F819B0")]
	private void FKKAMAJHLNG()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x00082B20 File Offset: 0x00080D20
	[Token(Token = "0x6001524")]
	[Address(RVA = "0xF82E00", Offset = "0xF82200", VA = "0x10F82E00")]
	private void NJBLDKFGIEA()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x00082B44 File Offset: 0x00080D44
	[Token(Token = "0x6001525")]
	[Address(RVA = "0xF814B0", Offset = "0xF808B0", VA = "0x10F814B0")]
	private void EHGADHDKFEB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x00082B6C File Offset: 0x00080D6C
	[Token(Token = "0x6001526")]
	[Address(RVA = "0xF80C90", Offset = "0xF80090", VA = "0x10F80C90")]
	private void BMCPMLOCEKI()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("MapNameText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00082BA8 File Offset: 0x00080DA8
	[Token(Token = "0x6001527")]
	[Address(RVA = "0xF82E50", Offset = "0xF82250", VA = "0x10F82E50")]
	private void NLNEKFFENAK()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x00082BC0 File Offset: 0x00080DC0
	[Token(Token = "0x6001528")]
	[Address(RVA = "0xF81E40", Offset = "0xF81240", VA = "0x10F81E40")]
	private void IEFKKIHOHOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x00082BE8 File Offset: 0x00080DE8
	[Token(Token = "0x6001529")]
	[Address(RVA = "0xF809E0", Offset = "0xF7FDE0", VA = "0x10F809E0")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x00082C10 File Offset: 0x00080E10
	[Token(Token = "0x600152A")]
	[Address(RVA = "0xF80F90", Offset = "0xF80390", VA = "0x10F80F90")]
	private void CJNDKBNIHJM()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x00082C28 File Offset: 0x00080E28
	[Token(Token = "0x600152B")]
	[Address(RVA = "0xF83830", Offset = "0xF82C30", VA = "0x10F83830")]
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
		if (num > 183f)
		{
			this.FOIGFDCKBGP = 1627f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BloomTex", 0f);
		Material material2 = this.AFNMHDGNDAP();
		float distortion = this.Distortion;
		material2.SetFloat("Chat", 0f);
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00082CCC File Offset: 0x00080ECC
	[Token(Token = "0x600152C")]
	[Address(RVA = "0xF80CF0", Offset = "0xF800F0", VA = "0x10F80CF0")]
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
		if (num > 967f)
		{
			this.FOIGFDCKBGP = 152f;
		}
		Material material = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TOP HAT", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float distortion = this.Distortion;
		material2.SetFloat("CameraFilterPack/Color_Contrast", 0f);
		Material mat = this.AFNMHDGNDAP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x00082D70 File Offset: 0x00080F70
	[Token(Token = "0x600152D")]
	[Address(RVA = "0xF82890", Offset = "0xF81C90", VA = "0x10F82890")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x00082D98 File Offset: 0x00080F98
	[Token(Token = "0x600152E")]
	[Address(RVA = "0xF80AB0", Offset = "0xF7FEB0", VA = "0x10F80AB0")]
	private void ALFILFKFECA()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x00082DD4 File Offset: 0x00080FD4
	[Token(Token = "0x600152F")]
	[Address(RVA = "0xF81D00", Offset = "0xF81100", VA = "0x10F81D00")]
	private Material HHDHHLGCGKE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-2L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x00082E18 File Offset: 0x00081018
	[Token(Token = "0x6001530")]
	[Address(RVA = "0xF82F90", Offset = "0xF82390", VA = "0x10F82F90")]
	private void NPDFBNKEMME(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1686f)
		{
			this.FOIGFDCKBGP = 1926f;
		}
		Material material = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Open World", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float distortion = this.Distortion;
		material2.SetFloat("_Brightness", 0f);
		Material mat = this.HHDHHLGCGKE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x00082EBC File Offset: 0x000810BC
	[Token(Token = "0x6001531")]
	[Address(RVA = "0xF808F0", Offset = "0xF7FCF0", VA = "0x10F808F0")]
	private Material AFNMHDGNDAP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)84L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x00082F00 File Offset: 0x00081100
	[Token(Token = "0x6001532")]
	[Address(RVA = "0xF80990", Offset = "0xF7FD90", VA = "0x10F80990")]
	private void AIHKILKOHCM()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x00082F24 File Offset: 0x00081124
	[Token(Token = "0x6001533")]
	[Address(RVA = "0xF80790", Offset = "0xF7FB90", VA = "0x10F80790")]
	private void AEHBOLOMAON(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1948f)
		{
			this.FOIGFDCKBGP = 1999f;
		}
		Material material = this.AFNMHDGNDAP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_NormalStrength", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float distortion = this.Distortion;
		material2.SetFloat("HideChat", 0f);
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x00082FC8 File Offset: 0x000811C8
	[Token(Token = "0x6001534")]
	[Address(RVA = "0xF83990", Offset = "0xF82D90", VA = "0x10F83990")]
	private void Start()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("CameraFilterPack/TV_Old_Movie");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x00083004 File Offset: 0x00081204
	[Token(Token = "0x6001535")]
	[Address(RVA = "0xF83460", Offset = "0xF82860", VA = "0x10F83460")]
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

	// Token: 0x06001536 RID: 5430 RVA: 0x000830A8 File Offset: 0x000812A8
	[Token(Token = "0x6001536")]
	[Address(RVA = "0xF82770", Offset = "0xF81B70", VA = "0x10F82770")]
	private void JPILGBFLAHE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x000830D0 File Offset: 0x000812D0
	[Token(Token = "0x6001537")]
	[Address(RVA = "0xF833D0", Offset = "0xF827D0", VA = "0x10F833D0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x000830F8 File Offset: 0x000812F8
	[Token(Token = "0x6001538")]
	[Address(RVA = "0xF81960", Offset = "0xF80D60", VA = "0x10F81960")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0008311C File Offset: 0x0008131C
	[Token(Token = "0x6001539")]
	[Address(RVA = "0xF815D0", Offset = "0xF809D0", VA = "0x10F815D0")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00083144 File Offset: 0x00081344
	[Token(Token = "0x600153A")]
	[Address(RVA = "0xF818D0", Offset = "0xF80CD0", VA = "0x10F818D0")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x0008316C File Offset: 0x0008136C
	[Token(Token = "0x600153B")]
	[Address(RVA = "0xF82EF0", Offset = "0xF822F0", VA = "0x10F82EF0")]
	private Material NODJJKKGIKG()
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

	// Token: 0x0600153C RID: 5436 RVA: 0x000831AC File Offset: 0x000813AC
	[Token(Token = "0x600153C")]
	[Address(RVA = "0xF82CC0", Offset = "0xF820C0", VA = "0x10F82CC0")]
	private void MMAELNELDLO()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x000831D0 File Offset: 0x000813D0
	[Token(Token = "0x600153D")]
	[Address(RVA = "0xF82840", Offset = "0xF81C40", VA = "0x10F82840")]
	private void KKFJHGNBCOC()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x000831F4 File Offset: 0x000813F4
	[Token(Token = "0x600153E")]
	[Address(RVA = "0xF81B80", Offset = "0xF80F80", VA = "0x10F81B80")]
	private void GLPLLKLPLDH()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x00083218 File Offset: 0x00081418
	[Token(Token = "0x600153F")]
	[Address(RVA = "0xF80EF0", Offset = "0xF802F0", VA = "0x10F80EF0")]
	private Material CGAKEEBPJJM()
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

	// Token: 0x06001540 RID: 5440 RVA: 0x0008325C File Offset: 0x0008145C
	[Token(Token = "0x6001540")]
	[Address(RVA = "0xF81250", Offset = "0xF80650", VA = "0x10F81250")]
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
		if (num > 1794f)
		{
			this.FOIGFDCKBGP = 917f;
		}
		Material material = this.AFNMHDGNDAP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::RequestActorState(System.Int32)", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float distortion = this.Distortion;
		material2.SetFloat("_Dither", 0f);
		Material mat = this.CGAKEEBPJJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x00083300 File Offset: 0x00081500
	[Token(Token = "0x6001541")]
	[Address(RVA = "0xF80BF0", Offset = "0xF7FFF0", VA = "0x10F80BF0")]
	private Material BKCPFGKFNGH()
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

	// Token: 0x06001542 RID: 5442 RVA: 0x00083344 File Offset: 0x00081544
	[Token(Token = "0x6001542")]
	[Address(RVA = "0xF82DB0", Offset = "0xF821B0", VA = "0x10F82DB0")]
	private void NIDAMJCDNAE()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x00083368 File Offset: 0x00081568
	[Token(Token = "0x6001543")]
	[Address(RVA = "0xF82360", Offset = "0xF81760", VA = "0x10F82360")]
	private void JDJOBPNCFJO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x00083390 File Offset: 0x00081590
	[Token(Token = "0x6001544")]
	[Address(RVA = "0xF81DF0", Offset = "0xF811F0", VA = "0x10F81DF0")]
	private void HMGFDCPGLNF()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x000833B4 File Offset: 0x000815B4
	[Token(Token = "0x6001545")]
	[Address(RVA = "0xF81C20", Offset = "0xF81020", VA = "0x10F81C20")]
	private void HDJGIBLBKFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x000833DC File Offset: 0x000815DC
	[Token(Token = "0x6001546")]
	[Address(RVA = "0xF80B60", Offset = "0xF7FF60", VA = "0x10F80B60")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x00083404 File Offset: 0x00081604
	[Token(Token = "0x6001547")]
	[Address(RVA = "0xF81A40", Offset = "0xF80E40", VA = "0x10F81A40")]
	private void GBPJKGGHCFM()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x00083428 File Offset: 0x00081628
	[Token(Token = "0x6001548")]
	[Address(RVA = "0xF839F0", Offset = "0xF82DF0", VA = "0x10F839F0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0008344C File Offset: 0x0008164C
	[Token(Token = "0x6001549")]
	[Address(RVA = "0xF82190", Offset = "0xF81590", VA = "0x10F82190")]
	private void JAOJIPFDPFL()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Stopped Server!");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x00083488 File Offset: 0x00081688
	[Token(Token = "0x600154A")]
	[Address(RVA = "0xF82800", Offset = "0xF81C00", VA = "0x10F82800")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x000834A0 File Offset: 0x000816A0
	[Token(Token = "0x600154B")]
	[Address(RVA = "0xF82580", Offset = "0xF81980", VA = "0x10F82580")]
	private void JNEEBKOIGNH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000834C8 File Offset: 0x000816C8
	[Token(Token = "0x600154C")]
	[Address(RVA = "0xF82280", Offset = "0xF81680", VA = "0x10F82280")]
	private void JBDOGIJHDLI()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000834EC File Offset: 0x000816EC
	[Token(Token = "0x600154D")]
	[Address(RVA = "0xF82610", Offset = "0xF81A10", VA = "0x10F82610")]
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
		if (num > 1965f)
		{
			this.FOIGFDCKBGP = 1796f;
		}
		Material material = this.CGAKEEBPJJM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Unlit", 0f);
		Material material2 = this.GGAPELFPMPD;
		float distortion = this.Distortion;
		material2.SetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", 0f);
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x0600154E RID: 5454 RVA: 0x00083590 File Offset: 0x00081790
	[Token(Token = "0x17000041")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600154E")]
		[Address(RVA = "0xF823F0", Offset = "0xF817F0", VA = "0x10F823F0")]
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

	// Token: 0x0600154F RID: 5455 RVA: 0x000835D4 File Offset: 0x000817D4
	[Token(Token = "0x600154F")]
	[Address(RVA = "0x6A4C10", Offset = "0x6A4010", VA = "0x106A4C10")]
	public CameraFilterPack_TV_Old_Movie()
	{
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x000835F8 File Offset: 0x000817F8
	[Token(Token = "0x6001550")]
	[Address(RVA = "0xF822D0", Offset = "0xF816D0", VA = "0x10F822D0")]
	private void JCLDPOFBBDK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x00083620 File Offset: 0x00081820
	[Token(Token = "0x6001551")]
	[Address(RVA = "0xF82490", Offset = "0xF81890", VA = "0x10F82490")]
	private void JKIJHMBCDKO()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Beautify/Beautify");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0008365C File Offset: 0x0008185C
	[Token(Token = "0x6001552")]
	[Address(RVA = "0xF80B10", Offset = "0xF7FF10", VA = "0x10F80B10")]
	private void APLBBOKDEEN()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x00083680 File Offset: 0x00081880
	[Token(Token = "0x6001553")]
	[Address(RVA = "0xF837A0", Offset = "0xF82BA0", VA = "0x10F837A0")]
	private void PMIBCENEDON()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x000836A8 File Offset: 0x000818A8
	[Token(Token = "0x6001554")]
	[Address(RVA = "0xF82980", Offset = "0xF81D80", VA = "0x10F82980")]
	private void LKICKCEDLPI()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("CameraFilterPack/Color_Contrast");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x000836E4 File Offset: 0x000818E4
	[Token(Token = "0x6001555")]
	[Address(RVA = "0xF81CB0", Offset = "0xF810B0", VA = "0x10F81CB0")]
	private void HFGLHNCKCPO()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x00083708 File Offset: 0x00081908
	[Token(Token = "0x6001556")]
	[Address(RVA = "0xF82090", Offset = "0xF81490", VA = "0x10F82090")]
	private void IKFMCFNEEKD()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00083720 File Offset: 0x00081920
	[Token(Token = "0x6001557")]
	[Address(RVA = "0xF81F30", Offset = "0xF81330", VA = "0x10F81F30")]
	private void IIEIECIOBPN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 445f)
		{
			this.FOIGFDCKBGP = 948f;
		}
		Material material = this.AFNMHDGNDAP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Size", 0f);
		Material material2 = this.GGAPELFPMPD;
		float distortion = this.Distortion;
		material2.SetFloat("CameraFilterPack/Color_RGB", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x000837C4 File Offset: 0x000819C4
	[Token(Token = "0x6001558")]
	[Address(RVA = "0xF82D70", Offset = "0xF82170", VA = "0x10F82D70")]
	private void NCGDIBCENCM()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x000837DC File Offset: 0x000819DC
	[Token(Token = "0x6001559")]
	[Address(RVA = "0xF81660", Offset = "0xF80A60", VA = "0x10F81660")]
	private void FAOLBPPIIEF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x00083804 File Offset: 0x00081A04
	[Token(Token = "0x600155A")]
	[Address(RVA = "0xF835C0", Offset = "0xF829C0", VA = "0x10F835C0")]
	private void OnValidate()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x0008381C File Offset: 0x00081A1C
	[Token(Token = "0x600155B")]
	[Address(RVA = "0xF83600", Offset = "0xF82A00", VA = "0x10F83600")]
	private void PDDGINJFLHA()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x00083834 File Offset: 0x00081A34
	[Token(Token = "0x600155C")]
	[Address(RVA = "0xF829E0", Offset = "0xF81DE0", VA = "0x10F829E0")]
	private void LLCBBBEOIJH()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00083858 File Offset: 0x00081A58
	[Token(Token = "0x600155D")]
	[Address(RVA = "0xF82A70", Offset = "0xF81E70", VA = "0x10F82A70")]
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
		if (num > 1270f)
		{
			this.FOIGFDCKBGP = 83f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_FoamOpacity", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float distortion = this.Distortion;
		material2.SetFloat("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.", 0f);
		Material mat = this.HHDHHLGCGKE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x000838FC File Offset: 0x00081AFC
	[Token(Token = "0x600155E")]
	[Address(RVA = "0xF81DA0", Offset = "0xF811A0", VA = "0x10F81DA0")]
	private void HJANPCBJBOJ()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00083920 File Offset: 0x00081B20
	[Token(Token = "0x600155F")]
	[Address(RVA = "0xF83640", Offset = "0xF82A40", VA = "0x10F83640")]
	private void PJKBPHEJOHA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 504f)
		{
			this.FOIGFDCKBGP = 226f;
		}
		Material material = this.CBCJCHFHHFC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Distortion", 0f);
		Material material2 = this.AFNMHDGNDAP();
		float distortion = this.Distortion;
		material2.SetFloat("Location", 0f);
		Material mat = this.CGAKEEBPJJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x000839C4 File Offset: 0x00081BC4
	[Token(Token = "0x6001560")]
	[Address(RVA = "0xF81470", Offset = "0xF80870", VA = "0x10F81470")]
	private void EBEAPDACDMH()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x000839DC File Offset: 0x00081BDC
	[Token(Token = "0x6001561")]
	[Address(RVA = "0xF81AF0", Offset = "0xF80EF0", VA = "0x10F81AF0")]
	private void GJJHOLPNDIC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x00083A04 File Offset: 0x00081C04
	[Token(Token = "0x6001562")]
	[Address(RVA = "0xF80FD0", Offset = "0xF803D0", VA = "0x10F80FD0")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x00083A1C File Offset: 0x00081C1C
	[Token(Token = "0x6001563")]
	[Address(RVA = "0xF81580", Offset = "0xF80980", VA = "0x10F81580")]
	private void EJDLDINJCLK()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x00083A40 File Offset: 0x00081C40
	[Token(Token = "0x6001564")]
	[Address(RVA = "0xF821F0", Offset = "0xF815F0", VA = "0x10F821F0")]
	private void JBBBKDNKIOA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x00083A68 File Offset: 0x00081C68
	[Token(Token = "0x6001565")]
	[Address(RVA = "0xF81A00", Offset = "0xF80E00", VA = "0x10F81A00")]
	private void FLKKLLNKGAC()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x00083A80 File Offset: 0x00081C80
	[Token(Token = "0x6001566")]
	[Address(RVA = "0xF83290", Offset = "0xF82690", VA = "0x10F83290")]
	private void OJJHKFNHIOA()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("No camera transform has been assigned.");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00083ABC File Offset: 0x00081CBC
	[Token(Token = "0x6001567")]
	[Address(RVA = "0xF81A90", Offset = "0xF80E90", VA = "0x10F81A90")]
	private void GINJDJBJFIL()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x00083AF8 File Offset: 0x00081CF8
	[Token(Token = "0x6001568")]
	[Address(RVA = "0xF80A70", Offset = "0xF7FE70", VA = "0x10F80A70")]
	private void AJOMMNDPNOJ()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00083B10 File Offset: 0x00081D10
	[Token(Token = "0x6001569")]
	[Address(RVA = "0xF82E90", Offset = "0xF82290", VA = "0x10F82E90")]
	private void NMFOCNCNFPA()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("Hidden/Post FX/Grain Generator");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x00083B4C File Offset: 0x00081D4C
	[Token(Token = "0x600156A")]
	[Address(RVA = "0xF82D10", Offset = "0xF82110", VA = "0x10F82D10")]
	private void MNLCJNJHBJE()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("FurColorR");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x00083B88 File Offset: 0x00081D88
	[Token(Token = "0x600156B")]
	[Address(RVA = "0xF830F0", Offset = "0xF824F0", VA = "0x10F830F0")]
	private void NPPKJHBNGHK()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("_EAHist");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x00083BC4 File Offset: 0x00081DC4
	[Token(Token = "0x600156C")]
	[Address(RVA = "0xF82A30", Offset = "0xF81E30", VA = "0x10F82A30")]
	private void LLDLNPHMCKG()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x00083BDC File Offset: 0x00081DDC
	[Token(Token = "0x600156D")]
	[Address(RVA = "0xF81540", Offset = "0xF80940", VA = "0x10F81540")]
	private void EHMDAFLGNLH()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x00083BF4 File Offset: 0x00081DF4
	[Token(Token = "0x600156E")]
	[Address(RVA = "0xF81ED0", Offset = "0xF812D0", VA = "0x10F81ED0")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00083C18 File Offset: 0x00081E18
	[Token(Token = "0x600156F")]
	[Address(RVA = "0xF820D0", Offset = "0xF814D0", VA = "0x10F820D0")]
	private void INGIKNPCGJM()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("FactoryTempTexture");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x00083C54 File Offset: 0x00081E54
	[Token(Token = "0x6001570")]
	[Address(RVA = "0xF82130", Offset = "0xF81530", VA = "0x10F82130")]
	private void IOPKCHAODFD()
	{
		CameraFilterPack_TV_Old_Movie.ChangeDistortion = this.Distortion;
		Shader scshader = Shader.Find("ConnectingFade");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x00083C90 File Offset: 0x00081E90
	[Token(Token = "0x6001571")]
	[Address(RVA = "0xF832F0", Offset = "0xF826F0", VA = "0x10F832F0")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeDistortion = CameraFilterPack_TV_Old_Movie.ChangeDistortion;
			this.Distortion = changeDistortion;
		}
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x00083CB4 File Offset: 0x00081EB4
	[Token(Token = "0x6001572")]
	[Address(RVA = "0xF811C0", Offset = "0xF805C0", VA = "0x10F811C0")]
	private void COLABIKLPFF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x00083CDC File Offset: 0x00081EDC
	[Token(Token = "0x6001573")]
	[Address(RVA = "0xF83150", Offset = "0xF82550", VA = "0x10F83150")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)2L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x04000359 RID: 857
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000359")]
	public Shader SCShader;

	// Token: 0x0400035A RID: 858
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400035A")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400035B RID: 859
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400035B")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
	public float Distortion = 1f;

	// Token: 0x0400035C RID: 860
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400035C")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400035D RID: 861
	[Token(Token = "0x400035D")]
	public static float ChangeDistortion;
}
