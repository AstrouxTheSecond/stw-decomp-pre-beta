using System;
using System.Security;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000155 RID: 341
[Token(Token = "0x2000155")]
public class LFMONJKMNIF : UnityEngine.Object
{
	// Token: 0x060039F0 RID: 14832 RVA: 0x001459A8 File Offset: 0x00143BA8
	[Token(Token = "0x60039F0")]
	[Address(RVA = "0x8B5F80", Offset = "0x8B5380", VA = "0x108B5F80")]
	public static Material ADFPKFFFICI()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("Password"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "0";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x060039F1 RID: 14833 RVA: 0x001459FC File Offset: 0x00143BFC
	[Token(Token = "0x60039F1")]
	[Address(RVA = "0x8BA4C0", Offset = "0x8B98C0", VA = "0x108BA4C0")]
	private RenderTexture IAMACDNEAAP()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 1);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)-11L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x00145A48 File Offset: 0x00143C48
	[Token(Token = "0x60039F2")]
	[Address(RVA = "0x8BB650", Offset = "0x8BAA50", VA = "0x108BB650")]
	public static Material KIONHCPHBBP()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find(""));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "CameraFilterPack/Drawing_Manga_Color";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x060039F3 RID: 14835 RVA: 0x00145A9C File Offset: 0x00143C9C
	[Token(Token = "0x60039F3")]
	[Address(RVA = "0x8B9140", Offset = "0x8B8540", VA = "0x108B9140")]
	private Vector4 FFAOJNPHHCE(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[8];
			string text;
			if (text != 0)
			{
			}
			array[1] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "Prefab Name: " + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text2;
			Debug.LogErrorFormat("HAT", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[1];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = text3;
		if ("RenderCamera" != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = "RenderCamera";
		if (array2.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		if ("_EyeAdaptation" != 0)
		{
		}
		if (array2.Length > 8)
		{
			array2[8] = "_EyeAdaptation";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("No controller reference has been assigned to this script.", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060039F4 RID: 14836 RVA: 0x00145C14 File Offset: 0x00143E14
	[Token(Token = "0x60039F4")]
	[Address(RVA = "0x8B89C0", Offset = "0x8B7DC0", VA = "0x108B89C0")]
	public static Material EFANMJJMHIN()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("_BlendSrc"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "_Value2";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x060039F5 RID: 14837 RVA: 0x00145C68 File Offset: 0x00143E68
	[Token(Token = "0x60039F5")]
	[Address(RVA = "0x8BBA70", Offset = "0x8BAE70", VA = "0x108BBA70")]
	private RenderTexture LKHJAAOMIMG(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.KAEPOILNGAI();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EEHMFMLBLIP());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("HAT", value);
		return this.KAEPOILNGAI();
	}

	// Token: 0x060039F6 RID: 14838 RVA: 0x00145CAC File Offset: 0x00143EAC
	[Token(Token = "0x60039F6")]
	[Address(RVA = "0x8BCA70", Offset = "0x8BBE70", VA = "0x108BCA70")]
	public static Material OCNPLALMPJE()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("_"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "Location";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x060039F7 RID: 14839 RVA: 0x00145D00 File Offset: 0x00143F00
	[Token(Token = "0x60039F7")]
	[Address(RVA = "0x8BB9A0", Offset = "0x8BADA0", VA = "0x108BB9A0")]
	public void LHOPFMJDAIH(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.OGBOMDPDBBA();
		RenderTexture targetTexture = this.KAEPOILNGAI();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EEHMFMLBLIP());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("HAT", value);
		RenderTexture renderTexture = this.KAEPOILNGAI();
	}

	// Token: 0x060039F8 RID: 14840 RVA: 0x00145D64 File Offset: 0x00143F64
	[Token(Token = "0x60039F8")]
	[Address(RVA = "0x8BC400", Offset = "0x8BB800", VA = "0x108BC400")]
	private RenderTexture NLHFEIIFHHC()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 0);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)37L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x060039F9 RID: 14841 RVA: 0x00145DB0 File Offset: 0x00143FB0
	[Token(Token = "0x60039F9")]
	[Address(RVA = "0x8BCD30", Offset = "0x8BC130", VA = "0x108BCD30")]
	private Camera OGBOMDPDBBA()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "_Saturation";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)7L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)6L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)1L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x060039FA RID: 14842 RVA: 0x00145EDC File Offset: 0x001440DC
	[Token(Token = "0x60039FA")]
	[Address(RVA = "0x8BC0F0", Offset = "0x8BB4F0", VA = "0x108BC0F0")]
	private Camera NFFEHEABEDJ()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "HideSpeechBubbles";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)6L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)5L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)0L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x060039FB RID: 14843 RVA: 0x00146008 File Offset: 0x00144208
	[Token(Token = "0x60039FB")]
	[Address(RVA = "0x8BA1C0", Offset = "0x8B95C0", VA = "0x108BA1C0")]
	public void HACAIJOHPNA(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.CPJEBBOBNPE();
		RenderTexture targetTexture = this.EDNHPGHFJBM();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("_VignettingAspectRatio", value);
		RenderTexture renderTexture = this.NLHFEIIFHHC();
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x060039FC RID: 14844 RVA: 0x0014606C File Offset: 0x0014426C
	[Token(Token = "0x1700016B")]
	private RenderTexture PGNEDEJDEKN
	{
		[Token(Token = "0x60039FC")]
		[Address(RVA = "0x8BB900", Offset = "0x8BAD00", VA = "0x108BB900")]
		get
		{
			RenderTexture bgapcioajco = this.BGAPCIOAJCO;
			bool flag;
			if (flag)
			{
				int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
				RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 0);
				this.BGAPCIOAJCO = renderTexture;
				renderTexture.hideFlags = (HideFlags)((ulong)52L);
			}
			return this.BGAPCIOAJCO;
		}
	}

	// Token: 0x060039FD RID: 14845 RVA: 0x001460B8 File Offset: 0x001442B8
	[Token(Token = "0x60039FD")]
	[Address(RVA = "0x8B9820", Offset = "0x8B8C20", VA = "0x108B9820")]
	private Vector4 FLNOKLMMBEG(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[3];
			string text;
			if (text != 0)
			{
			}
			array[1] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "Hidden/Post FX/Builtin Debug Views" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text2;
			Debug.LogErrorFormat("_BloomWeights2", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[7];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = text3;
		if ("HAT" != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = "HAT";
		if (array2.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		if ("_AutoExposure" != 0)
		{
		}
		if (array2.Length > 2)
		{
			array2[2] = "_AutoExposure";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("Idle", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060039FE RID: 14846 RVA: 0x00146230 File Offset: 0x00144430
	[Token(Token = "0x60039FE")]
	[Address(RVA = "0x8B7D30", Offset = "0x8B7130", VA = "0x108B7D30")]
	private Camera CPJEBBOBNPE()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "Prefab Name: ";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)8L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = true;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = true;
		camera.clearFlags = (CameraClearFlags)((ulong)0L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)1L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x060039FF RID: 14847 RVA: 0x0014635C File Offset: 0x0014455C
	[Token(Token = "0x60039FF")]
	[Address(RVA = "0x8BB580", Offset = "0x8BA980", VA = "0x108BB580")]
	public void KHMPOPFEADA(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.IHEEBPMDNPB();
		RenderTexture targetTexture = this.EEHMFMLBLIP();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EEHMFMLBLIP());
		RenderTexture value = this.NLHFEIIFHHC();
		Shader.SetGlobalTexture("%", value);
		RenderTexture renderTexture = this.PGNEDEJDEKN;
	}

	// Token: 0x06003A00 RID: 14848 RVA: 0x001463C0 File Offset: 0x001445C0
	[Token(Token = "0x6003A00")]
	[Address(RVA = "0x8B6920", Offset = "0x8B5D20", VA = "0x108B6920")]
	public static Material BBDMHBONHOH()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("_Green_B"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "DataText";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A01 RID: 14849 RVA: 0x00146414 File Offset: 0x00144614
	[Token(Token = "0x6003A01")]
	[Address(RVA = "0x8BAB40", Offset = "0x8B9F40", VA = "0x108BAB40")]
	public static Material JIELFODNJHK()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find(""));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "RPC SetExpression called on server.";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A02 RID: 14850 RVA: 0x00146468 File Offset: 0x00144668
	[Token(Token = "0x6003A02")]
	[Address(RVA = "0x8B5EB0", Offset = "0x8B52B0", VA = "0x108B5EB0")]
	public void ACBOLPHNPPF(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.PIOCONBOPPF();
		RenderTexture targetTexture = this.KAEPOILNGAI();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EEHMFMLBLIP());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("HAT", value);
		RenderTexture renderTexture = this.KAEPOILNGAI();
	}

	// Token: 0x06003A03 RID: 14851 RVA: 0x001464CC File Offset: 0x001446CC
	[Token(Token = "0x6003A03")]
	[Address(RVA = "0x8B8160", Offset = "0x8B7560", VA = "0x108B8160")]
	private RenderTexture DGOKEIJJEGC(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.PGNEDEJDEKN);
		RenderTexture value = this.PGNEDEJDEKN;
		Shader.SetGlobalTexture("_SWS_RENDERTEX", value);
		return this.PGNEDEJDEKN;
	}

	// Token: 0x06003A04 RID: 14852 RVA: 0x00146510 File Offset: 0x00144710
	[Token(Token = "0x6003A04")]
	[Address(RVA = "0x8B80E0", Offset = "0x8B74E0", VA = "0x108B80E0")]
	private RenderTexture DFKEAOPOEDN(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.EDNHPGHFJBM();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("_VignettingAspectRatio", value);
		return this.NLHFEIIFHHC();
	}

	// Token: 0x06003A05 RID: 14853 RVA: 0x00146554 File Offset: 0x00144754
	[Token(Token = "0x6003A05")]
	[Address(RVA = "0x8B6850", Offset = "0x8B5C50", VA = "0x108B6850")]
	public void AIODKGJLKDL(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.IHEEBPMDNPB();
		RenderTexture targetTexture = this.EDNHPGHFJBM();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.KAEPOILNGAI();
		Shader.SetGlobalTexture("_VignettingAspectRatio", value);
		RenderTexture renderTexture = this.NLHFEIIFHHC();
	}

	// Token: 0x06003A06 RID: 14854 RVA: 0x001465B8 File Offset: 0x001447B8
	[Token(Token = "0x6003A06")]
	[Address(RVA = "0x8B6A80", Offset = "0x8B5E80", VA = "0x108B6A80")]
	private RenderTexture BGAFLBDIPHH(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.IEIJEIKPGID();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.EEHMFMLBLIP();
		Shader.SetGlobalTexture("_TimeX", value);
		return this.NLHFEIIFHHC();
	}

	// Token: 0x06003A07 RID: 14855 RVA: 0x001465FC File Offset: 0x001447FC
	[Token(Token = "0x6003A07")]
	[Address(RVA = "0x8B8040", Offset = "0x8B7440", VA = "0x108B8040")]
	private RenderTexture DDNABHACCAD()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 1);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)60L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A08 RID: 14856 RVA: 0x00146648 File Offset: 0x00144848
	[Token(Token = "0x6003A08")]
	[Address(RVA = "0x8B9F90", Offset = "0x8B9390", VA = "0x108B9F90")]
	public void GIJJCBDGEBN(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.DJGKDLLNEBE();
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.CCHLAPJALOM();
		Shader.SetGlobalTexture("Mechanics", value);
		RenderTexture renderTexture = this.CCHLAPJALOM();
	}

	// Token: 0x06003A09 RID: 14857 RVA: 0x001466AC File Offset: 0x001448AC
	[Token(Token = "0x6003A09")]
	[Address(RVA = "0x8BC070", Offset = "0x8BB470", VA = "0x108BC070")]
	private RenderTexture MPPNEBKJPGP(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.DDNABHACCAD();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EDNHPGHFJBM());
		RenderTexture value = this.IAMACDNEAAP();
		Shader.SetGlobalTexture("|", value);
		return this.DDNABHACCAD();
	}

	// Token: 0x06003A0A RID: 14858 RVA: 0x001466F0 File Offset: 0x001448F0
	[Token(Token = "0x6003A0A")]
	[Address(RVA = "0x8BA600", Offset = "0x8B9A00", VA = "0x108BA600")]
	public static Material IFEKJNJDLAO()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("_AO_ApplyOcclusionTexture"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "SOLDIER HELMET";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A0B RID: 14859 RVA: 0x00146744 File Offset: 0x00144944
	[Token(Token = "0x6003A0B")]
	[Address(RVA = "0x8B6240", Offset = "0x8B5640", VA = "0x108B6240")]
	private Vector4 AHGIOBNNGED(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[2];
			string text;
			if (text != 0)
			{
			}
			array[1] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "o" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = text2;
			Debug.LogErrorFormat("Internal Curves Texture", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[4];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = text3;
		if ("FurColorG" != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = "FurColorG";
		if (array2.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		if ("VerticalSpeed" != 0)
		{
		}
		if (array2.Length > 5)
		{
			array2[5] = "VerticalSpeed";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("_LUTTex", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A0C RID: 14860 RVA: 0x001468BC File Offset: 0x00144ABC
	[Token(Token = "0x6003A0C")]
	[Address(RVA = "0x8B8800", Offset = "0x8B7C00", VA = "0x108B8800")]
	private RenderTexture EDNHPGHFJBM()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 1);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)5L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A0D RID: 14861 RVA: 0x00146908 File Offset: 0x00144B08
	[Token(Token = "0x6003A0D")]
	[Address(RVA = "0x8B88A0", Offset = "0x8B7CA0", VA = "0x108B88A0")]
	private RenderTexture EEHMFMLBLIP()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 1);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)25L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A0E RID: 14862 RVA: 0x00146954 File Offset: 0x00144B54
	[Token(Token = "0x6003A0E")]
	[Address(RVA = "0x8B7BD0", Offset = "0x8B6FD0", VA = "0x108B7BD0")]
	public static Material CNNNDOGJGOM()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("CharLight"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "HideChat";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A0F RID: 14863 RVA: 0x001469A8 File Offset: 0x00144BA8
	[Token(Token = "0x6003A0F")]
	[Address(RVA = "0x8BD920", Offset = "0x8BCD20", VA = "0x108BD920")]
	public LFMONJKMNIF()
	{
	}

	// Token: 0x06003A10 RID: 14864 RVA: 0x001469B8 File Offset: 0x00144BB8
	[Token(Token = "0x6003A10")]
	[Address(RVA = "0x8BC910", Offset = "0x8BBD10", VA = "0x108BC910")]
	public static Material OCAIGABOHCE()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("_BloomSourceTex"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "Actor ID requested";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A11 RID: 14865 RVA: 0x00146A0C File Offset: 0x00144C0C
	[Token(Token = "0x6003A11")]
	[Address(RVA = "0x8BACA0", Offset = "0x8BA0A0", VA = "0x108BACA0")]
	public void JMNLMMFICFD(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.OGBOMDPDBBA();
		RenderTexture targetTexture = this.NLHFEIIFHHC();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.IEIJEIKPGID());
		RenderTexture value = this.IAMACDNEAAP();
		Shader.SetGlobalTexture("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", value);
		RenderTexture renderTexture = this.DDNABHACCAD();
	}

	// Token: 0x06003A12 RID: 14866 RVA: 0x00146A70 File Offset: 0x00144C70
	[Token(Token = "0x6003A12")]
	[Address(RVA = "0x8B9E30", Offset = "0x8B9230", VA = "0x108B9E30")]
	public static Material GIHPNHNOJOM()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("g"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "[WEBGL-OPTIMIZATION]";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A13 RID: 14867 RVA: 0x00146AC4 File Offset: 0x00144CC4
	[Token(Token = "0x6003A13")]
	[Address(RVA = "0x8B6B00", Offset = "0x8B5F00", VA = "0x108B6B00")]
	public static Material BIGJJIKDKHE()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("_TimeX"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "Hidden/Post FX/Ambient Occlusion";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A14 RID: 14868 RVA: 0x00146B18 File Offset: 0x00144D18
	[Token(Token = "0x6003A14")]
	[Address(RVA = "0x8BBF10", Offset = "0x8BB310", VA = "0x108BBF10")]
	public static Material MKMPNPLDNAD()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("_Unlit"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "Command RequestMessage called on client.";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A15 RID: 14869 RVA: 0x00146B6C File Offset: 0x00144D6C
	[Token(Token = "0x6003A15")]
	[Address(RVA = "0x8BBAF0", Offset = "0x8BAEF0", VA = "0x108BBAF0")]
	public static Material LPLGKAOPBBC()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("TargetRPC SendActorObject called on server."));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "_TimeX";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x00146BC0 File Offset: 0x00144DC0
	[Token(Token = "0x6003A16")]
	[Address(RVA = "0x8B84F0", Offset = "0x8B78F0", VA = "0x108B84F0")]
	private Camera EDEKGHMGDJC()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "Mechanics";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)7L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = true;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)4L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)0L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A17 RID: 14871 RVA: 0x00146CEC File Offset: 0x00144EEC
	[Token(Token = "0x6003A17")]
	[Address(RVA = "0x8B8B30", Offset = "0x8B7F30", VA = "0x108B8B30")]
	private Vector4 FCPALLPHDFC(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[3];
			string text;
			if (text != 0)
			{
			}
			array[1] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "Map" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = text2;
			Debug.LogErrorFormat("Player", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[6];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = text3;
		if ("_ScreenResolution" != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = "_ScreenResolution";
		if (array2.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		if ("Mechanics" != 0)
		{
		}
		if (array2.Length > 5)
		{
			array2[5] = "Mechanics";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("DataText", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A18 RID: 14872 RVA: 0x00146E64 File Offset: 0x00145064
	[Token(Token = "0x6003A18")]
	[Address(RVA = "0x8B6CE0", Offset = "0x8B60E0", VA = "0x108B6CE0")]
	private RenderTexture CCHLAPJALOM()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 0);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)108L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A19 RID: 14873 RVA: 0x00146EB0 File Offset: 0x001450B0
	[Token(Token = "0x6003A19")]
	[Address(RVA = "0x8BCBD0", Offset = "0x8BBFD0", VA = "0x108BCBD0")]
	public static Material OFJBDJKJHKA()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("USER_LUT"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "Hidden/Amplify Occlusion/Blur";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x00146F04 File Offset: 0x00145104
	[Token(Token = "0x6003A1A")]
	[Address(RVA = "0x8B7390", Offset = "0x8B6790", VA = "0x108B7390")]
	public static Material CDGKKOLABHB()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("_NORMAL_MAP_ON"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "No camera target transform has been assigned.";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x00146F58 File Offset: 0x00145158
	[Token(Token = "0x6003A1B")]
	[Address(RVA = "0x8BB830", Offset = "0x8BAC30", VA = "0x108BB830")]
	public void KOINEHIMJBJ(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.DJGKDLLNEBE();
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.PGNEDEJDEKN);
		RenderTexture value = this.PGNEDEJDEKN;
		Shader.SetGlobalTexture("_SWS_RENDERTEX", value);
		RenderTexture renderTexture = this.PGNEDEJDEKN;
	}

	// Token: 0x06003A1C RID: 14876 RVA: 0x00146FBC File Offset: 0x001451BC
	[Token(Token = "0x6003A1C")]
	[Address(RVA = "0x8BC4A0", Offset = "0x8BB8A0", VA = "0x108BC4A0")]
	public static Material NNOGIHENEIJ()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("Password"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "Player";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x00147010 File Offset: 0x00145210
	[Token(Token = "0x6003A1D")]
	[Address(RVA = "0x8BA290", Offset = "0x8B9690", VA = "0x108BA290")]
	public static Material HKOBOLCIDML()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("_Value"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "_BloomDepthTreshold";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x00147064 File Offset: 0x00145264
	[Token(Token = "0x6003A1E")]
	[Address(RVA = "0x8B6C60", Offset = "0x8B6060", VA = "0x108B6C60")]
	private RenderTexture BJEONHNLHGI(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.EEHMFMLBLIP();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.EEHMFMLBLIP());
		RenderTexture value = this.NLHFEIIFHHC();
		Shader.SetGlobalTexture("%", value);
		return this.PGNEDEJDEKN;
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x001470A8 File Offset: 0x001452A8
	[Token(Token = "0x6003A1F")]
	[Address(RVA = "0x8BD040", Offset = "0x8BC440", VA = "0x108BD040")]
	public static Material OPHHOBKKFDD()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("STARTLOCATION"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "|";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06003A20 RID: 14880 RVA: 0x001470FC File Offset: 0x001452FC
	[Token(Token = "0x1700016D")]
	public static Material EHCPJALIGHL
	{
		[Token(Token = "0x6003A20")]
		[Address(RVA = "0x8BAE10", Offset = "0x8BA210", VA = "0x108BAE10")]
		get
		{
			Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
			bool flag;
			if (flag)
			{
				LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("Legacy Shaders/Transparent/Diffuse"));
				Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
				Color green = Color.green;
				LFMONJKMNIF.NHFEALDAABP.name = "SWS_OpacityMask";
			}
			return LFMONJKMNIF.NHFEALDAABP;
		}
	}

	// Token: 0x06003A21 RID: 14881 RVA: 0x00147150 File Offset: 0x00145350
	[Token(Token = "0x6003A21")]
	[Address(RVA = "0x8BAA70", Offset = "0x8B9E70", VA = "0x108BAA70")]
	public void IKAOFMDMLPG(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.NPKKGCNPJEK();
		RenderTexture targetTexture = this.NLHFEIIFHHC();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.IEIJEIKPGID());
		RenderTexture value = this.IAMACDNEAAP();
		Shader.SetGlobalTexture("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", value);
		RenderTexture renderTexture = this.DDNABHACCAD();
	}

	// Token: 0x06003A22 RID: 14882 RVA: 0x001471B4 File Offset: 0x001453B4
	[Token(Token = "0x6003A22")]
	[Address(RVA = "0x8BBDB0", Offset = "0x8BB1B0", VA = "0x108BBDB0")]
	public static Material MINACIOJOJD()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("_AutoExposure"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = " <color=red>PVP</color>";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A23 RID: 14883 RVA: 0x00147208 File Offset: 0x00145408
	[Token(Token = "0x6003A23")]
	[Address(RVA = "0x8BD610", Offset = "0x8BCA10", VA = "0x108BD610")]
	private Camera PMKMGHEOJPC()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "_ScreenResolution";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)2L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = true;
		camera.clearFlags = (CameraClearFlags)((ulong)5L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)0L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x00147334 File Offset: 0x00145534
	[Token(Token = "0x6003A24")]
	[Address(RVA = "0x8BBC50", Offset = "0x8BB050", VA = "0x108BBC50")]
	public static Material MGHEIEHCCGD()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find(" Player Online"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "_FlareTex";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A25 RID: 14885 RVA: 0x00147388 File Offset: 0x00145588
	[Token(Token = "0x6003A25")]
	[Address(RVA = "0x8BA760", Offset = "0x8B9B60", VA = "0x108BA760")]
	private Camera IHEEBPMDNPB()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)0L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)7L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.cullingMask = 0;
		camera.renderingPath = (RenderingPath)((ulong)0L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A26 RID: 14886 RVA: 0x001474B8 File Offset: 0x001456B8
	[Token(Token = "0x6003A26")]
	[Address(RVA = "0x8BD1A0", Offset = "0x8BC5A0", VA = "0x108BD1A0")]
	public static Material PEDKAGHFCIB()
	{
		Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("System.Void PlayerData::SendActorObject(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String,System.Boolean)"));
			Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
			Color red = Color.red;
			LFMONJKMNIF.EMGNJPIJOAA.name = "_TimeX";
		}
		return LFMONJKMNIF.EMGNJPIJOAA;
	}

	// Token: 0x06003A27 RID: 14887 RVA: 0x00002050 File Offset: 0x00000250
	// Note: this type is marked as 'beforefieldinit'.
	[Token(Token = "0x6003A27")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	static LFMONJKMNIF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06003A28 RID: 14888 RVA: 0x0014750C File Offset: 0x0014570C
	[Token(Token = "0x6003A28")]
	[Address(RVA = "0x8BD300", Offset = "0x8BC700", VA = "0x108BD300")]
	private Camera PIOCONBOPPF()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "RenderCamera";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)8L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = true;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)2L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)1L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x00147638 File Offset: 0x00145838
	[Token(Token = "0x6003A29")]
	[Address(RVA = "0x8BA3F0", Offset = "0x8B97F0", VA = "0x108BA3F0")]
	public void IABONDEOLDP(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.PIOCONBOPPF();
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.PGNEDEJDEKN);
		RenderTexture value = this.PGNEDEJDEKN;
		Shader.SetGlobalTexture("_SWS_RENDERTEX", value);
		RenderTexture renderTexture = this.PGNEDEJDEKN;
	}

	// Token: 0x06003A2A RID: 14890 RVA: 0x0014769C File Offset: 0x0014589C
	[Token(Token = "0x6003A2A")]
	[Address(RVA = "0x8BC600", Offset = "0x8BBA00", VA = "0x108BC600")]
	private Camera NPKKGCNPJEK()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "DetectionEvent";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)4L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)5L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)0L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A2B RID: 14891 RVA: 0x001477C8 File Offset: 0x001459C8
	[Token(Token = "0x6003A2B")]
	[Address(RVA = "0x8B6D80", Offset = "0x8B6180", VA = "0x108B6D80")]
	private Vector4 CCLFHAOBFFJ(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[2];
			string text;
			if (text != 0)
			{
			}
			array[0] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "x" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text2;
			Debug.LogErrorFormat("[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[5];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = text3;
		if (" : Size = " != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = " : Size = ";
		if (array2.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		if (" Center = " != 0)
		{
		}
		if (array2.Length > 3)
		{
			array2[3] = " Center = ";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("_SWS_RENDERTEX_POS", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x00147940 File Offset: 0x00145B40
	[Token(Token = "0x6003A2C")]
	[Address(RVA = "0x8B81E0", Offset = "0x8B75E0", VA = "0x108B81E0")]
	private Camera DJGKDLLNEBE()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.name = "[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.";
		Transform transform = camera.transform;
		Transform transform2 = this.IFLLPPLGFHN.transform;
		transform.parent = transform2;
		camera.transform.hideFlags = (HideFlags)((ulong)5L);
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk = this.HGPDOONFFJK;
		int width = Screen.width;
		int value = 0;
		width.m_value = value;
		Rect rect;
		rect.m_YMin = (float)width;
		rect.m_Width = (float)width;
		camera.rect = rect;
		camera.orthographic = false;
		Vector3 phejpngkojd = this.PHEJPNGKOJD;
		camera.orthographicSize = 0f;
		float y = this.PHEJPNGKOJD.y;
		camera.farClipPlane = 0f;
		camera.useOcclusionCulling = false;
		camera.clearFlags = (CameraClearFlags)((ulong)6L);
		Color black = Color.black;
		camera.depth = 0f;
		LFMONJKMNIF.HEHDCFMINEI hgpdoonffjk2 = this.HGPDOONFFJK;
		camera.renderingPath = (RenderingPath)((ulong)1L);
		Vector3 jkccdbaklfg = this.JKCCDBAKLFG;
		float y2 = this.JKCCDBAKLFG.y;
		float z = this.JKCCDBAKLFG.z;
		Transform transform3 = camera.transform;
		Transform transform4 = camera.transform;
		return camera;
	}

	// Token: 0x06003A2D RID: 14893 RVA: 0x00147A6C File Offset: 0x00145C6C
	[Token(Token = "0x6003A2D")]
	[Address(RVA = "0x8BA560", Offset = "0x8B9960", VA = "0x108BA560")]
	private RenderTexture IEIJEIKPGID()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 0);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)56L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A2E RID: 14894 RVA: 0x00147AB8 File Offset: 0x00145CB8
	[Token(Token = "0x6003A2E")]
	[Address(RVA = "0x8BAD70", Offset = "0x8BA170", VA = "0x108BAD70")]
	private RenderTexture KAEPOILNGAI()
	{
		RenderTexture bgapcioajco = this.BGAPCIOAJCO;
		bool flag;
		if (flag)
		{
			int fglfeippbfa = this.HGPDOONFFJK.FGLFEIPPBFA;
			RenderTexture renderTexture = new RenderTexture(fglfeippbfa, fglfeippbfa, 1);
			this.BGAPCIOAJCO = renderTexture;
			renderTexture.hideFlags = (HideFlags)((ulong)-75L);
		}
		return this.BGAPCIOAJCO;
	}

	// Token: 0x06003A2F RID: 14895 RVA: 0x00147B04 File Offset: 0x00145D04
	[Token(Token = "0x6003A2F")]
	[Address(RVA = "0x8B7B00", Offset = "0x8B6F00", VA = "0x108B7B00")]
	public void CMECHGFELKO(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.PIOCONBOPPF();
		RenderTexture targetTexture = this.NLHFEIIFHHC();
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.IEIJEIKPGID());
		RenderTexture value = this.IAMACDNEAAP();
		Shader.SetGlobalTexture("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", value);
		RenderTexture renderTexture = this.DDNABHACCAD();
	}

	// Token: 0x06003A30 RID: 14896 RVA: 0x00147B68 File Offset: 0x00145D68
	[Token(Token = "0x6003A30")]
	[Address(RVA = "0x8BAF70", Offset = "0x8BA370", VA = "0x108BAF70")]
	private Vector4 KHMANHEDDML(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[1];
			string text;
			if (text != 0)
			{
			}
			array[0] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "_AO_ApplyOcclusionTexture" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text2;
			Debug.LogErrorFormat("FurColorB", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[6];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = text3;
		if ("Hidden/Post FX/Builtin Debug Views" != 0)
		{
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = "Hidden/Post FX/Builtin Debug Views";
		if (array2.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		if ("_TimeX" != 0)
		{
		}
		if (array2.Length > 8)
		{
			array2[8] = "_TimeX";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("Custards", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A31 RID: 14897 RVA: 0x00147CE0 File Offset: 0x00145EE0
	[Token(Token = "0x6003A31")]
	[Address(RVA = "0x8BA060", Offset = "0x8B9460", VA = "0x108BA060")]
	public static Material GPHOJHBBMMK()
	{
		Material nhfealdaabp = LFMONJKMNIF.NHFEALDAABP;
		bool flag;
		if (flag)
		{
			LFMONJKMNIF.NHFEALDAABP = new Material(Shader.Find("SOLDIER HELMET"));
			Material nhfealdaabp2 = LFMONJKMNIF.NHFEALDAABP;
			Color green = Color.green;
			LFMONJKMNIF.NHFEALDAABP.name = "AO 3 - ApplyDeferred";
		}
		return LFMONJKMNIF.NHFEALDAABP;
	}

	// Token: 0x06003A32 RID: 14898 RVA: 0x00147D34 File Offset: 0x00145F34
	[Token(Token = "0x6003A32")]
	[Address(RVA = "0x8BB7B0", Offset = "0x8BABB0", VA = "0x108BB7B0")]
	private RenderTexture KLJELKHHLFH(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.NLHFEIIFHHC();
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.IEIJEIKPGID());
		RenderTexture value = this.IAMACDNEAAP();
		Shader.SetGlobalTexture("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", value);
		return this.DDNABHACCAD();
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06003A33 RID: 14899 RVA: 0x00147D78 File Offset: 0x00145F78
	[Token(Token = "0x1700016C")]
	public static Material AEHAOIOIDLG
	{
		[Token(Token = "0x6003A33")]
		[Address(RVA = "0x8B60E0", Offset = "0x8B54E0", VA = "0x108B60E0")]
		get
		{
			Material emgnjpijoaa = LFMONJKMNIF.EMGNJPIJOAA;
			bool flag;
			if (flag)
			{
				LFMONJKMNIF.EMGNJPIJOAA = new Material(Shader.Find("Legacy Shaders/Transparent/Diffuse"));
				Material emgnjpijoaa2 = LFMONJKMNIF.EMGNJPIJOAA;
				Color red = Color.red;
				LFMONJKMNIF.EMGNJPIJOAA.name = "SWS_IntersectionMask";
			}
			return LFMONJKMNIF.EMGNJPIJOAA;
		}
	}

	// Token: 0x06003A34 RID: 14900 RVA: 0x00147DCC File Offset: 0x00145FCC
	[Token(Token = "0x6003A34")]
	[Address(RVA = "0x8B8940", Offset = "0x8B7D40", VA = "0x108B8940")]
	private RenderTexture EFAHCPIHOJJ(Camera BKOMLLEMOJH)
	{
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		BKOMLLEMOJH.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.CCHLAPJALOM();
		Shader.SetGlobalTexture("Mechanics", value);
		return this.CCHLAPJALOM();
	}

	// Token: 0x06003A35 RID: 14901 RVA: 0x00147E10 File Offset: 0x00146010
	[Token(Token = "0x6003A35")]
	[Address(RVA = "0x8B74F0", Offset = "0x8B68F0", VA = "0x108B74F0")]
	private Vector4 CHOJPCNNHDL(MeshRenderer FACPDFFDIPO)
	{
		Bounds bounds;
		Vector3 extents = bounds.extents;
		Bounds bounds2;
		float z = bounds2.extents.z;
		bool flag;
		if (flag)
		{
			object[] array = new object[1];
			string text;
			if (text != 0)
			{
			}
			array[0] = text;
			Bounds bounds3;
			Vector3 extents2 = bounds3.extents;
			Bounds bounds4;
			float z2 = bounds4.extents.z;
			string text2 = extents2 + "[AmplifyOcclusion] Cannot find shader: \"{0}\" Please contact support@amplify.pt" + z2;
			if (text2 != 0)
			{
			}
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = text2;
			Debug.LogErrorFormat("_AO_BlurTmp", array);
		}
		Vector3 vector;
		float z3 = vector.z;
		object[] array2 = new object[2];
		string text3;
		if (text3 != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = text3;
		if ("LobbySample" != 0)
		{
		}
		if (array2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array2[0] = "LobbySample";
		if (array2.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		if ("COLOR_GRADING_LOG_VIEW" != 0)
		{
		}
		if (array2.Length > 3)
		{
			array2[3] = "COLOR_GRADING_LOG_VIEW";
			Debug.Log(string.Concat(array2));
			Vector4 value;
			Shader.SetGlobalVector("_TimeX", value);
			throw new ArrayTypeMismatchException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A36 RID: 14902 RVA: 0x00147F88 File Offset: 0x00146188
	[Token(Token = "0x6003A36")]
	[Address(RVA = "0x8B9750", Offset = "0x8B8B50", VA = "0x108B9750")]
	public void FIHPDOAGAHF(LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK, MeshRenderer FACPDFFDIPO, out Camera BKOMLLEMOJH, out Vector4 OFPBOBOPFFA)
	{
		this.HGPDOONFFJK = HGPDOONFFJK;
		GameObject gameObject = FACPDFFDIPO.gameObject;
		this.IFLLPPLGFHN = gameObject;
		Camera camera = this.IHEEBPMDNPB();
		RenderTexture targetTexture = this.PGNEDEJDEKN;
		camera.targetTexture = targetTexture;
		RenderTexture.SetActive(this.NLHFEIIFHHC());
		RenderTexture value = this.CCHLAPJALOM();
		Shader.SetGlobalTexture("Mechanics", value);
		RenderTexture renderTexture = this.CCHLAPJALOM();
	}

	// Token: 0x04000A15 RID: 2581
	[Token(Token = "0x4000A15")]
	private static bool GPOHFDKFPEI;

	// Token: 0x04000A16 RID: 2582
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000A16")]
	private LFMONJKMNIF.HEHDCFMINEI HGPDOONFFJK;

	// Token: 0x04000A17 RID: 2583
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A17")]
	private GameObject IFLLPPLGFHN;

	// Token: 0x04000A18 RID: 2584
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A18")]
	private Vector3 PHEJPNGKOJD;

	// Token: 0x04000A19 RID: 2585
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A19")]
	private Vector3 JKCCDBAKLFG;

	// Token: 0x04000A1A RID: 2586
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000A1A")]
	private RenderTexture BGAPCIOAJCO;

	// Token: 0x04000A1B RID: 2587
	[Token(Token = "0x4000A1B")]
	private const int HCGAPNJNLDF = 20;

	// Token: 0x04000A1C RID: 2588
	[Token(Token = "0x4000A1C")]
	private static Material EMGNJPIJOAA;

	// Token: 0x04000A1D RID: 2589
	[Token(Token = "0x4000A1D")]
	private static Material NHFEALDAABP;

	// Token: 0x02000156 RID: 342
	[Token(Token = "0x2000156")]
	public class HEHDCFMINEI
	{
		// Token: 0x06003A37 RID: 14903 RVA: 0x00147FEC File Offset: 0x001461EC
		[Token(Token = "0x6003A37")]
		[Address(RVA = "0x8AE810", Offset = "0x8ADC10", VA = "0x108AE810")]
		public HEHDCFMINEI()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000A1E RID: 2590
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A1E")]
		public LayerMask MBFAGEGGPLM;

		// Token: 0x04000A1F RID: 2591
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A1F")]
		public int FGLFEIPPBFA = (int)((ulong)1024L);
	}
}
