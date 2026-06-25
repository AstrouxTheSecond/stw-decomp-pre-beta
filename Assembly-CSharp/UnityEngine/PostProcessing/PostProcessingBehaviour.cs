using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using HorizonBasedAmbientOcclusion;
using UnityEngine.Rendering;

namespace UnityEngine.PostProcessing
{
	// Token: 0x020000FB RID: 251
	[Token(Token = "0x20000FB")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[ImageEffectAllowedInSceneView]
	[Attribute(Name = "AddComponentMenu", RVA = "0x35480", Offset = "0x34880")]
	[RequireComponent(typeof(Camera))]
	public class PostProcessingBehaviour : MonoBehaviour
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x000E91DC File Offset: 0x000E73DC
		[Token(Token = "0x6002AF2")]
		[Address(RVA = "0xBE97E0", Offset = "0xBE8BE0", VA = "0x10BE97E0")]
		private void DNIIDFBLBOG()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.IBDJHILCPEF())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000E922C File Offset: 0x000E742C
		[Token(Token = "0x6002AF3")]
		[Address(RVA = "0xBE6A40", Offset = "0xBE5E40", VA = "0x10BE6A40")]
		private void AOGHNMPKHFJ()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.FONDIIILHEI();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.GNEAGLPIMJE();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000E94D8 File Offset: 0x000E76D8
		[Token(Token = "0x6002AF4")]
		[Address(RVA = "0x278EE0", Offset = "0x2782E0", VA = "0x10278EE0")]
		private void BOOBOFDKNAF<T>(BDEMFHAJHNH<T> FEHMAMBMNMG) where T : PostProcessingModel
		{
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000E94EC File Offset: 0x000E76EC
		[Token(Token = "0x6002AF5")]
		[Address(RVA = "0xBEDFB0", Offset = "0xBED3B0", VA = "0x10BEDFB0")]
		private void KMMFCDDMDFI()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.CONPFHBGMDE();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.MBFJKDDPFDN();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.GNEAGLPIMJE();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x000E9798 File Offset: 0x000E7998
		[Token(Token = "0x6002AF6")]
		[Address(RVA = "0xBEB480", Offset = "0xBEA880", VA = "0x10BEB480")]
		private void HJFELPBJMFP()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.JFPHINJDLCD();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.PFOEBGKMCDO();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000E9A44 File Offset: 0x000E7C44
		[Token(Token = "0x6002AF7")]
		[Address(RVA = "0xBE87E0", Offset = "0xBE7BE0", VA = "0x10BE87E0")]
		public void CPMKACAHPHB()
		{
			this.FLDBJNHFKED.BLPBKIKNEJI();
			this.NOOFBEJDPIG.NNAHEAOEOCK();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000E9A74 File Offset: 0x000E7C74
		[Token(Token = "0x6002AF8")]
		[Address(RVA = "0xBE7020", Offset = "0xBE6420", VA = "0x10BE7020")]
		private void APEDNGJGGEA()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.GIBGHIFMHPA())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000E9AC4 File Offset: 0x000E7CC4
		[Token(Token = "0x6002AF9")]
		[Address(RVA = "0xBE7850", Offset = "0xBE6C50", VA = "0x10BE7850")]
		private void BOIADBMJGDF()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = new Dictionary();
			this.KPEBJOOPBKP = kpebjoopbkp;
			LGABBHMEPDF kdgjnbkfane = new LGABBHMEPDF();
			this.KDGJNBKFANE = kdgjnbkfane;
			ELILNPLGGEF jlkdcgkfokp = new ELILNPLGGEF();
			this.JLKDCGKFOKP = jlkdcgkfokp;
			BCNFDAKNMMG ikfmannaide = new BCNFDAKNMMG();
			this.IKFMANNAIDE = ikfmannaide;
			List<PKONAIIKBHF> ljajmlpcmmm = new List();
			this.LJAJMLPCMMM = ljajmlpcmmm;
			BPIPHNKKBLF bpiphnkkblf = new BPIPHNKKBLF();
			BPIPHNKKBLF immfgicdnfh;
			this.IMMFGICDNFH = immfgicdnfh;
			BEPMKLNMPPF bepmklnmppf = new BEPMKLNMPPF();
			BEPMKLNMPPF flcibdoopjc;
			this.FLCIBDOOPJC = flcibdoopjc;
			NCDHGKAGOCK ncdhgkagock = new NCDHGKAGOCK();
			NCDHGKAGOCK eddichpljgf;
			this.EDDICHPLJGF = eddichpljgf;
			BCDOKOCOFNM bcdokocofnm = new BCDOKOCOFNM();
			BCDOKOCOFNM mahjbmfmjjk;
			this.MAHJBMFMJJK = mahjbmfmjjk;
			JEANMHBBIGP jeanmhbbigp = new JEANMHBBIGP();
			JEANMHBBIGP noofbejdpig;
			this.NOOFBEJDPIG = noofbejdpig;
			ECMAAJBBCLJ ecmaajbbclj = new ECMAAJBBCLJ();
			ECMAAJBBCLJ fldbjnhfked;
			this.FLDBJNHFKED = fldbjnhfked;
			KAJKJICBJKK kajkjicbjkk = new KAJKJICBJKK();
			KAJKJICBJKK gimhgblcbfo;
			this.GIMHGBLCBFO = gimhgblcbfo;
			NCPBOALBHKE ncpboalbhke = new NCPBOALBHKE();
			NCPBOALBHKE mhndfcdfoje;
			this.MHNDFCDFOJE = mhndfcdfoje;
			HAILPBMLDMN hailpbmldmn = new HAILPBMLDMN();
			HAILPBMLDMN hbnfeepehhd;
			this.HBNFEEPEHHD = hbnfeepehhd;
			CIABFIKDHGH ciabfikdhgh = new CIABFIKDHGH();
			CIABFIKDHGH cklipkncigk;
			this.CKLIPKNCIGK = cklipkncigk;
			EOGAKBPDLDF eogakbpdldf = new EOGAKBPDLDF();
			EOGAKBPDLDF kedhcckcoaa;
			this.KEDHCCKCOAA = kedhcckcoaa;
			FDNBGAJJNAP fdnbgajjnap = new FDNBGAJJNAP();
			FDNBGAJJNAP denfmmcjlcn;
			this.DENFMMCJLCN = denfmmcjlcn;
			CFIPNDCOCGH cfipndcocgh = new CFIPNDCOCGH();
			CFIPNDCOCGH mfmcfggdopn;
			this.MFMCFGGDOPN = mfmcfggdopn;
			NKEOHCDMAPP nkeohcdmapp = new NKEOHCDMAPP();
			NKEOHCDMAPP hldaijnkafl;
			this.HLDAIJNKAFL = hldaijnkafl;
			OGLDJJBLBMM ogldjjblbmm = new OGLDJJBLBMM();
			OGLDJJBLBMM dgmmjdpkoff;
			this.DGMMJDPKOFF = dgmmjdpkoff;
			IGOHDKNOKNM igohdknoknm = new IGOHDKNOKNM();
			IGOHDKNOKNM bpbednokfdm;
			this.BPBEDNOKFDM = bpbednokfdm;
			Dictionary<PKONAIIKBHF, bool> kpdhphaegad = new Dictionary();
			List<PKONAIIKBHF> ljajmlpcmmm2 = this.LJAJMLPCMMM;
			this.KPDHPHAEGAD = kpdhphaegad;
			if (ljajmlpcmmm2.GetEnumerator().MoveNext())
			{
				Dictionary<PKONAIIKBHF, bool> kpdhphaegad2 = this.KPDHPHAEGAD;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000E9C4C File Offset: 0x000E7E4C
		[Token(Token = "0x6002AFA")]
		[Address(RVA = "0xBE8600", Offset = "0xBE7A00", VA = "0x10BE8600")]
		private void CMPDAOEMGOD()
		{
			if (Event.current.type == EventType.MouseDown)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)-6L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000E9CFC File Offset: 0x000E7EFC
		[Token(Token = "0x6002AFB")]
		[Address(RVA = "0xBE7270", Offset = "0xBE6670", VA = "0x10BE7270")]
		private void BIBDDLMJGBD()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000E9D30 File Offset: 0x000E7F30
		[Token(Token = "0x6002AFC")]
		[Address(RVA = "0xBEC3E0", Offset = "0xBEB7E0", VA = "0x10BEC3E0")]
		private void IIJKPCBJHKG()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000E9D64 File Offset: 0x000E7F64
		[Token(Token = "0x6002AFD")]
		[Address(RVA = "0xBF1EF0", Offset = "0xBF12F0", VA = "0x10BF1EF0")]
		private void PFOEBGKMCDO()
		{
			if (!this.KPDHPHAEGAD.GetEnumerator().MoveNext())
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000E9DC4 File Offset: 0x000E7FC4
		[Token(Token = "0x6002AFE")]
		[Address(RVA = "0xBEE590", Offset = "0xBED990", VA = "0x10BEE590")]
		private void KOOEMPLHHIP()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x000E9DF8 File Offset: 0x000E7FF8
		[Token(Token = "0x6002AFF")]
		[Address(RVA = "0xBE73C0", Offset = "0xBE67C0", VA = "0x10BE73C0")]
		private void BLHPOKCMGGD()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = new Dictionary();
			this.KPEBJOOPBKP = kpebjoopbkp;
			LGABBHMEPDF kdgjnbkfane = new LGABBHMEPDF();
			this.KDGJNBKFANE = kdgjnbkfane;
			ELILNPLGGEF jlkdcgkfokp = new ELILNPLGGEF();
			this.JLKDCGKFOKP = jlkdcgkfokp;
			BCNFDAKNMMG ikfmannaide = new BCNFDAKNMMG();
			this.IKFMANNAIDE = ikfmannaide;
			List<PKONAIIKBHF> ljajmlpcmmm = new List();
			this.LJAJMLPCMMM = ljajmlpcmmm;
			BPIPHNKKBLF bpiphnkkblf = new BPIPHNKKBLF();
			BPIPHNKKBLF immfgicdnfh;
			this.IMMFGICDNFH = immfgicdnfh;
			BEPMKLNMPPF bepmklnmppf = new BEPMKLNMPPF();
			BEPMKLNMPPF flcibdoopjc;
			this.FLCIBDOOPJC = flcibdoopjc;
			NCDHGKAGOCK ncdhgkagock = new NCDHGKAGOCK();
			NCDHGKAGOCK eddichpljgf;
			this.EDDICHPLJGF = eddichpljgf;
			BCDOKOCOFNM bcdokocofnm = new BCDOKOCOFNM();
			BCDOKOCOFNM mahjbmfmjjk;
			this.MAHJBMFMJJK = mahjbmfmjjk;
			JEANMHBBIGP jeanmhbbigp = new JEANMHBBIGP();
			JEANMHBBIGP noofbejdpig;
			this.NOOFBEJDPIG = noofbejdpig;
			ECMAAJBBCLJ ecmaajbbclj = new ECMAAJBBCLJ();
			ECMAAJBBCLJ fldbjnhfked;
			this.FLDBJNHFKED = fldbjnhfked;
			KAJKJICBJKK kajkjicbjkk = new KAJKJICBJKK();
			KAJKJICBJKK gimhgblcbfo;
			this.GIMHGBLCBFO = gimhgblcbfo;
			NCPBOALBHKE ncpboalbhke = new NCPBOALBHKE();
			NCPBOALBHKE mhndfcdfoje;
			this.MHNDFCDFOJE = mhndfcdfoje;
			HAILPBMLDMN hailpbmldmn = new HAILPBMLDMN();
			HAILPBMLDMN hbnfeepehhd;
			this.HBNFEEPEHHD = hbnfeepehhd;
			CIABFIKDHGH ciabfikdhgh = new CIABFIKDHGH();
			CIABFIKDHGH cklipkncigk;
			this.CKLIPKNCIGK = cklipkncigk;
			EOGAKBPDLDF eogakbpdldf = new EOGAKBPDLDF();
			EOGAKBPDLDF kedhcckcoaa;
			this.KEDHCCKCOAA = kedhcckcoaa;
			FDNBGAJJNAP fdnbgajjnap = new FDNBGAJJNAP();
			FDNBGAJJNAP denfmmcjlcn;
			this.DENFMMCJLCN = denfmmcjlcn;
			CFIPNDCOCGH cfipndcocgh = new CFIPNDCOCGH();
			CFIPNDCOCGH mfmcfggdopn;
			this.MFMCFGGDOPN = mfmcfggdopn;
			NKEOHCDMAPP nkeohcdmapp = new NKEOHCDMAPP();
			NKEOHCDMAPP hldaijnkafl;
			this.HLDAIJNKAFL = hldaijnkafl;
			OGLDJJBLBMM ogldjjblbmm = new OGLDJJBLBMM();
			OGLDJJBLBMM dgmmjdpkoff;
			this.DGMMJDPKOFF = dgmmjdpkoff;
			IGOHDKNOKNM igohdknoknm = new IGOHDKNOKNM();
			IGOHDKNOKNM bpbednokfdm;
			this.BPBEDNOKFDM = bpbednokfdm;
			Dictionary<PKONAIIKBHF, bool> kpdhphaegad = new Dictionary();
			List<PKONAIIKBHF> ljajmlpcmmm2 = this.LJAJMLPCMMM;
			this.KPDHPHAEGAD = kpdhphaegad;
			if (ljajmlpcmmm2.GetEnumerator().MoveNext())
			{
				Dictionary<PKONAIIKBHF, bool> kpdhphaegad2 = this.KPDHPHAEGAD;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x000E9F80 File Offset: 0x000E8180
		[Token(Token = "0x6002B00")]
		[Address(RVA = "0xBE1E50", Offset = "0xBE1250", VA = "0x10BE1E50")]
		private T CIONBKJAIEP<T>(T FEHMAMBMNMG) where T : PKONAIIKBHF
		{
			while (this.LJAJMLPCMMM == 0)
			{
			}
			return FEHMAMBMNMG;
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x000E9F98 File Offset: 0x000E8198
		[Token(Token = "0x6002B01")]
		[Address(RVA = "0xBEC530", Offset = "0xBEB930", VA = "0x10BEC530")]
		public void ResetTemporalEffects()
		{
			this.FLDBJNHFKED.DMLNJEGLDNK();
			this.NOOFBEJDPIG.ANLAPPEKCPN();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x000E9FC8 File Offset: 0x000E81C8
		[Token(Token = "0x6002B02")]
		[Address(RVA = "0xBE9BA0", Offset = "0xBE8FA0", VA = "0x10BE9BA0")]
		private void EBFJIDEAONJ()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>>.ValueCollection values = this.KPEBJOOPBKP.Values;
			throw new NullReferenceException();
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x000EA018 File Offset: 0x000E8218
		[Token(Token = "0x6002B03")]
		[Address(RVA = "0xBEFE50", Offset = "0xBEF250", VA = "0x10BEFE50")]
		private void NNLLFLNCCKE()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>>.ValueCollection values = this.KPEBJOOPBKP.Values;
			throw new NullReferenceException();
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000EA068 File Offset: 0x000E8268
		[Token(Token = "0x6002B04")]
		[Address(RVA = "0xBF0A70", Offset = "0xBEFE70", VA = "0x10BF0A70")]
		private void OnPostRender()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.willInterrupt)
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000EA0B8 File Offset: 0x000E82B8
		[Token(Token = "0x6002B05")]
		[Address(RVA = "0xBE9DA0", Offset = "0xBE91A0", VA = "0x10BE9DA0")]
		private void EFIJEJEAIBH()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = new Dictionary();
			this.KPEBJOOPBKP = kpebjoopbkp;
			LGABBHMEPDF kdgjnbkfane = new LGABBHMEPDF();
			this.KDGJNBKFANE = kdgjnbkfane;
			ELILNPLGGEF jlkdcgkfokp = new ELILNPLGGEF();
			this.JLKDCGKFOKP = jlkdcgkfokp;
			BCNFDAKNMMG ikfmannaide = new BCNFDAKNMMG();
			this.IKFMANNAIDE = ikfmannaide;
			List<PKONAIIKBHF> ljajmlpcmmm = new List();
			this.LJAJMLPCMMM = ljajmlpcmmm;
			BPIPHNKKBLF bpiphnkkblf = new BPIPHNKKBLF();
			BPIPHNKKBLF immfgicdnfh;
			this.IMMFGICDNFH = immfgicdnfh;
			BEPMKLNMPPF bepmklnmppf = new BEPMKLNMPPF();
			BEPMKLNMPPF flcibdoopjc;
			this.FLCIBDOOPJC = flcibdoopjc;
			NCDHGKAGOCK ncdhgkagock = new NCDHGKAGOCK();
			NCDHGKAGOCK eddichpljgf;
			this.EDDICHPLJGF = eddichpljgf;
			BCDOKOCOFNM bcdokocofnm = new BCDOKOCOFNM();
			BCDOKOCOFNM mahjbmfmjjk;
			this.MAHJBMFMJJK = mahjbmfmjjk;
			JEANMHBBIGP jeanmhbbigp = new JEANMHBBIGP();
			JEANMHBBIGP noofbejdpig;
			this.NOOFBEJDPIG = noofbejdpig;
			ECMAAJBBCLJ ecmaajbbclj = new ECMAAJBBCLJ();
			ECMAAJBBCLJ fldbjnhfked;
			this.FLDBJNHFKED = fldbjnhfked;
			KAJKJICBJKK kajkjicbjkk = new KAJKJICBJKK();
			KAJKJICBJKK gimhgblcbfo;
			this.GIMHGBLCBFO = gimhgblcbfo;
			NCPBOALBHKE ncpboalbhke = new NCPBOALBHKE();
			NCPBOALBHKE mhndfcdfoje;
			this.MHNDFCDFOJE = mhndfcdfoje;
			HAILPBMLDMN hailpbmldmn = new HAILPBMLDMN();
			HAILPBMLDMN hbnfeepehhd;
			this.HBNFEEPEHHD = hbnfeepehhd;
			CIABFIKDHGH ciabfikdhgh = new CIABFIKDHGH();
			CIABFIKDHGH cklipkncigk;
			this.CKLIPKNCIGK = cklipkncigk;
			EOGAKBPDLDF eogakbpdldf = new EOGAKBPDLDF();
			EOGAKBPDLDF kedhcckcoaa;
			this.KEDHCCKCOAA = kedhcckcoaa;
			FDNBGAJJNAP fdnbgajjnap = new FDNBGAJJNAP();
			FDNBGAJJNAP denfmmcjlcn;
			this.DENFMMCJLCN = denfmmcjlcn;
			CFIPNDCOCGH cfipndcocgh = new CFIPNDCOCGH();
			CFIPNDCOCGH mfmcfggdopn;
			this.MFMCFGGDOPN = mfmcfggdopn;
			NKEOHCDMAPP nkeohcdmapp = new NKEOHCDMAPP();
			NKEOHCDMAPP hldaijnkafl;
			this.HLDAIJNKAFL = hldaijnkafl;
			OGLDJJBLBMM ogldjjblbmm = new OGLDJJBLBMM();
			OGLDJJBLBMM dgmmjdpkoff;
			this.DGMMJDPKOFF = dgmmjdpkoff;
			IGOHDKNOKNM igohdknoknm = new IGOHDKNOKNM();
			IGOHDKNOKNM bpbednokfdm;
			this.BPBEDNOKFDM = bpbednokfdm;
			Dictionary<PKONAIIKBHF, bool> kpdhphaegad = new Dictionary();
			List<PKONAIIKBHF> ljajmlpcmmm2 = this.LJAJMLPCMMM;
			this.KPDHPHAEGAD = kpdhphaegad;
			if (ljajmlpcmmm2.GetEnumerator().MoveNext())
			{
				Dictionary<PKONAIIKBHF, bool> kpdhphaegad2 = this.KPDHPHAEGAD;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000EA240 File Offset: 0x000E8440
		[Token(Token = "0x6002B06")]
		[Address(RVA = "0xBEBDB0", Offset = "0xBEB1B0", VA = "0x10BEBDB0")]
		public void HNOHJPBOGPK()
		{
			this.FLDBJNHFKED.DMLNJEGLDNK();
			this.NOOFBEJDPIG.NNAHEAOEOCK();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000EA270 File Offset: 0x000E8470
		[Token(Token = "0x6002B07")]
		[Address(RVA = "0xBE8500", Offset = "0xBE7900", VA = "0x10BE8500")]
		private void CMEMDBMPGGD()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.MHHOPGBIEME())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000EA2C0 File Offset: 0x000E84C0
		[Token(Token = "0x6002B08")]
		[Address(RVA = "0xBEE6E0", Offset = "0xBEDAE0", VA = "0x10BEE6E0")]
		private void LGAHNPKABPD()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000EA2E4 File Offset: 0x000E84E4
		[Token(Token = "0x6002B09")]
		[Address(RVA = "0xBE7E80", Offset = "0xBE7280", VA = "0x10BE7E80")]
		private void CDODLIEJCBE()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000EA308 File Offset: 0x000E8508
		[Token(Token = "0x6002B0A")]
		[Address(RVA = "0xBED100", Offset = "0xBEC500", VA = "0x10BED100")]
		private void JFKCKHPABGF()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000EA32C File Offset: 0x000E852C
		[Token(Token = "0x6002B0B")]
		[Address(RVA = "0xBEE860", Offset = "0xBEDC60", VA = "0x10BEE860")]
		private void LJPNEFIJJOM()
		{
			if (!this.KPDHPHAEGAD.GetEnumerator().MoveNext())
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000EA390 File Offset: 0x000E8590
		[Token(Token = "0x6002B0C")]
		[Address(RVA = "0xBE1EA0", Offset = "0xBE12A0", VA = "0x10BE1EA0")]
		private CommandBuffer DEHOBJIDCID<T>(CameraEvent IKPAMJBGIPI, string CKBKEEKGMIG) where T : PostProcessingModel
		{
			new CommandBuffer().name = CKBKEEKGMIG;
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = this.KPEBJOOPBKP;
			throw new NullReferenceException();
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000EA3C4 File Offset: 0x000E85C4
		[Token(Token = "0x6002B0D")]
		[Address(RVA = "0xBF1710", Offset = "0xBF0B10", VA = "0x10BF1710")]
		private void PAKCBACHJMK()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.FONDIIILHEI();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.DDHJPIMBDMC();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000EA670 File Offset: 0x000E8870
		[Token(Token = "0x6002B0E")]
		[Address(RVA = "0xBEF7B0", Offset = "0xBEEBB0", VA = "0x10BEF7B0")]
		private void MLHALBBEHPM()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.GOMNKPPODBH();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.DPIHCCIHFGK();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000EA91C File Offset: 0x000E8B1C
		[Token(Token = "0x6002B0F")]
		[Address(RVA = "0xBE1D60", Offset = "0xBE1160", VA = "0x10BE1D60")]
		private CommandBuffer BMEFDOAMFCM<T>(CameraEvent IKPAMJBGIPI, string CKBKEEKGMIG) where T : PostProcessingModel
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = this.KPEBJOOPBKP;
			RuntimeTypeHandle handle;
			Type typeFromHandle = Type.GetTypeFromHandle(handle);
			throw new NullReferenceException();
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000EA93C File Offset: 0x000E8B3C
		[Token(Token = "0x6002B10")]
		[Address(RVA = "0xBECA60", Offset = "0xBEBE60", VA = "0x10BECA60")]
		private void INPILCGMHCF()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000EA960 File Offset: 0x000E8B60
		[Token(Token = "0x6002B11")]
		[Address(RVA = "0xBEFD90", Offset = "0xBEF190", VA = "0x10BEFD90")]
		private void MNFCKBONCHI()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000EA984 File Offset: 0x000E8B84
		[Token(Token = "0x6002B12")]
		[Address(RVA = "0xBEBE00", Offset = "0xBEB200", VA = "0x10BEBE00")]
		private void IEMEKJDLFAL()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.HMJHMHIBPJD();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.PFOEBGKMCDO();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000EAC30 File Offset: 0x000E8E30
		[Token(Token = "0x6002B13")]
		[Address(RVA = "0xBEF6B0", Offset = "0xBEEAB0", VA = "0x10BEF6B0")]
		private void MJJNMDJHLFK()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.GIMMILELNNM())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000EAC80 File Offset: 0x000E8E80
		[Token(Token = "0x6002B14")]
		[Address(RVA = "0x489C60", Offset = "0x489060", VA = "0x10489C60")]
		private bool KFMDIDDMKLB<T>(OAMBEMJPJAD<T> FEHMAMBMNMG, Material GGAPELFPMPD) where T : PostProcessingModel
		{
			return true;
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x000EAC98 File Offset: 0x000E8E98
		[Token(Token = "0x6002B15")]
		[Address(RVA = "0xBE8AD0", Offset = "0xBE7ED0", VA = "0x10BE8AD0")]
		private void DDKEMCAPJEF()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.FNCBLOCDKHI();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.LJPNEFIJJOM();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000EAF44 File Offset: 0x000E9144
		[Token(Token = "0x6002B16")]
		[Address(RVA = "0xBE7120", Offset = "0xBE6520", VA = "0x10BE7120")]
		private void BDBDGNDICIM()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000EAF78 File Offset: 0x000E9178
		[Token(Token = "0x6002B17")]
		[Address(RVA = "0xBEA7C0", Offset = "0xBE9BC0", VA = "0x10BEA7C0")]
		private void FNCBLOCDKHI()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000EAFAC File Offset: 0x000E91AC
		[Token(Token = "0x6002B18")]
		[Address(RVA = "0xBF0B70", Offset = "0xBEFF70", VA = "0x10BF0B70")]
		private void OnPreCull()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.MBFJKDDPFDN();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.DGCNKDNJIJP();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000EB258 File Offset: 0x000E9458
		[Token(Token = "0x6002B19")]
		[Address(RVA = "0xBEB370", Offset = "0xBEA770", VA = "0x10BEB370")]
		private void HEAHAIPDMOJ()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000EB27C File Offset: 0x000E947C
		[Token(Token = "0x6002B1A")]
		[Address(RVA = "0xBEC580", Offset = "0xBEB980", VA = "0x10BEC580")]
		private void INJODOEFCIK(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				bool dkmdkimkfgg = this.JMEAMCDGIIA;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.MOLLAJJGODA("Location");
				RenderTexture renderTexture = this.JLKDCGKFOKP.NFAGMJMANNH(IAEBEHKHHPL);
				this.FLDBJNHFKED.ENMGPHGFONP(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.PJOAFJDJPKJ(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("_", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.BHGOIHONPOJ(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.DGGLGAIEFCE(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.MKIMOAOLDFJ("SWS_OpacityMask");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.MOLLAJJGODA(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 1);
				IGOHDKNOKNM bpbednokfdm2 = this.BPBEDNOKFDM;
				bpbednokfdm2.DIIFGGIEHPF(renderTexture3, DIJGMPMCAGF);
				if (bpbednokfdm2 != 0)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("TOP HAT");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 1);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.AJGNEBGIFEC();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000EB41C File Offset: 0x000E961C
		[Token(Token = "0x6002B1B")]
		[Address(RVA = "0xBE7800", Offset = "0xBE6C00", VA = "0x10BE7800")]
		public void BMENACGCDHG()
		{
			this.FLDBJNHFKED.BLPBKIKNEJI();
			this.NOOFBEJDPIG.CNDMCKHDOPB();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000EB44C File Offset: 0x000E964C
		[Token(Token = "0x6002B1C")]
		[Address(RVA = "0xBF26B0", Offset = "0xBF1AB0", VA = "0x10BF26B0")]
		private void PNLMCMJKIJF()
		{
			if (Event.current.type == EventType.Repaint)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)-26L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x000EB4FC File Offset: 0x000E96FC
		[Token(Token = "0x6002B1D")]
		[Address(RVA = "0xBEAD20", Offset = "0xBEA120", VA = "0x10BEAD20")]
		private void GOMNKPPODBH()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000EB530 File Offset: 0x000E9730
		[Token(Token = "0x6002B1E")]
		[Address(RVA = "0xBE9590", Offset = "0xBE8990", VA = "0x10BE9590")]
		private void DJMABLJMNLB()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x000EB564 File Offset: 0x000E9764
		[Token(Token = "0x6002B1F")]
		[Address(RVA = "0xBEA910", Offset = "0xBE9D10", VA = "0x10BEA910")]
		private void FONDIIILHEI()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000EB598 File Offset: 0x000E9798
		[Token(Token = "0x6002B20")]
		[Address(RVA = "0xBEBA60", Offset = "0xBEAE60", VA = "0x10BEBA60")]
		private void HKIMNJMJPFD()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>>.ValueCollection values = this.KPEBJOOPBKP.Values;
			throw new NullReferenceException();
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000EB5E8 File Offset: 0x000E97E8
		[Token(Token = "0x6002B21")]
		[Address(RVA = "0xBEB430", Offset = "0xBEA830", VA = "0x10BEB430")]
		public void HEHOJAALAPL()
		{
			this.FLDBJNHFKED.BLPBKIKNEJI();
			this.NOOFBEJDPIG.ANLAPPEKCPN();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000EB618 File Offset: 0x000E9818
		[Token(Token = "0x6002B22")]
		[Address(RVA = "0xBF28A0", Offset = "0xBF1CA0", VA = "0x10BF28A0")]
		public PostProcessingBehaviour()
		{
			List<PKONAIIKBHF> nonnnkgbkln = new List();
			this.NONNNKGBKLN = nonnnkgbkln;
			List<PKONAIIKBHF> cgngeblopmn = new List();
			this.CGNGEBLOPMN = cgngeblopmn;
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000EB640 File Offset: 0x000E9840
		[Token(Token = "0x6002B23")]
		[Address(RVA = "0xBED310", Offset = "0xBEC710", VA = "0x10BED310")]
		private void JNNPEAFNIFH(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				int num = 0;
				bool dkmdkimkfgg = (this.JMEAMCDGIIA ? 1 : 0) == num;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.MOLLAJJGODA("_RimColor");
				RenderTexture renderTexture = this.JLKDCGKFOKP.DACJJCAFKND(IAEBEHKHHPL);
				this.FLDBJNHFKED.IGKOOHPOHFO(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.IEKJAPANLKG(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("System.Void SceneMechanics::SyncCollectTimeIsUp()", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.PCFIKCDHECN(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.NIONHDODELN(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.NLDMNBHPCBG("_Contrast");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.EFFIMPFJGKI(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 0);
				this.BPBEDNOKFDM.IGKOOHPOHFO(renderTexture3, DIJGMPMCAGF);
				bool flag2;
				if (flag2)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("No camera transform has been assigned.");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 1);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.JCIJCACHDEC();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000EB7DC File Offset: 0x000E99DC
		[Token(Token = "0x6002B24")]
		[Address(RVA = "0xBEAA60", Offset = "0xBE9E60", VA = "0x10BEAA60")]
		private void GNEAGLPIMJE()
		{
			if (!this.KPDHPHAEGAD.GetEnumerator().MoveNext())
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000EB840 File Offset: 0x000E9A40
		[Token(Token = "0x6002B25")]
		[Address(RVA = "0xBE96E0", Offset = "0xBE8AE0", VA = "0x10BE96E0")]
		private void DMDFGBHPNPK()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.AHKPDGBHGCD())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000EB890 File Offset: 0x000E9A90
		[Token(Token = "0x6002B26")]
		[Address(RVA = "0xBF1210", Offset = "0xBF0610", VA = "0x10BF1210")]
		private void OnRenderImage(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				int num = 0;
				bool dkmdkimkfgg = (this.JMEAMCDGIIA ? 1 : 0) == num;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.NLDMNBHPCBG("Hidden/Post FX/Uber Shader");
				RenderTexture renderTexture = this.JLKDCGKFOKP.NLDMNBHPCBG(IAEBEHKHHPL);
				this.FLDBJNHFKED.IJNLALOONEH(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.PCFIKCDHECN(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("_AutoExposure", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.PCFIKCDHECN(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.PCFIKCDHECN(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.NLDMNBHPCBG("Hidden/Post FX/FXAA");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.NLDMNBHPCBG(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 0);
				this.BPBEDNOKFDM.IJNLALOONEH(renderTexture3, DIJGMPMCAGF);
				bool flag2;
				if (flag2)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("UNITY_COLORSPACE_GAMMA");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 0);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.DPHIHGKODGO();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000EBA30 File Offset: 0x000E9C30
		[Token(Token = "0x6002B27")]
		[Address(RVA = "0xBF1DF0", Offset = "0xBF11F0", VA = "0x10BF1DF0")]
		private void PDHBGKONMJP()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.AHKPDGBHGCD())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000EBA80 File Offset: 0x000E9C80
		[Token(Token = "0x6002B28")]
		[Address(RVA = "0xBED9D0", Offset = "0xBECDD0", VA = "0x10BED9D0")]
		private void KGOJOHKIGGA()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.HMJHMHIBPJD();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.PFOEBGKMCDO();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000EBD2C File Offset: 0x000E9F2C
		[Token(Token = "0x6002B29")]
		[Address(RVA = "0xBF0880", Offset = "0xBEFC80", VA = "0x10BF0880")]
		private void OnGUI()
		{
			if (Event.current.type == EventType.Repaint)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)9L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x000EBDDC File Offset: 0x000E9FDC
		[Token(Token = "0x6002B2A")]
		[Address(RVA = "0xBE8830", Offset = "0xBE7C30", VA = "0x10BE8830")]
		private void DDHJPIMBDMC()
		{
			if (!this.KPDHPHAEGAD.GetEnumerator().MoveNext())
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000EBE3C File Offset: 0x000EA03C
		[Token(Token = "0x6002B2B")]
		[Address(RVA = "0xBE6840", Offset = "0xBE5C40", VA = "0x10BE6840")]
		private void AFHAAPHBCBC()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>>.ValueCollection values = this.KPEBJOOPBKP.Values;
			throw new NullReferenceException();
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000EBE8C File Offset: 0x000EA08C
		[Token(Token = "0x6002B2C")]
		[Address(RVA = "0xBE98E0", Offset = "0xBE8CE0", VA = "0x10BE98E0")]
		private void DPIHCCIHFGK()
		{
			if (!this.KPDHPHAEGAD.GetEnumerator().MoveNext())
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x000EBEF0 File Offset: 0x000EA0F0
		[Token(Token = "0x6002B2D")]
		[Address(RVA = "0xBF0440", Offset = "0xBEF840", VA = "0x10BF0440")]
		private void OnEnable()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = new Dictionary();
			this.KPEBJOOPBKP = kpebjoopbkp;
			LGABBHMEPDF kdgjnbkfane = new LGABBHMEPDF();
			this.KDGJNBKFANE = kdgjnbkfane;
			ELILNPLGGEF jlkdcgkfokp = new ELILNPLGGEF();
			this.JLKDCGKFOKP = jlkdcgkfokp;
			BCNFDAKNMMG ikfmannaide = new BCNFDAKNMMG();
			this.IKFMANNAIDE = ikfmannaide;
			List<PKONAIIKBHF> ljajmlpcmmm = new List();
			this.LJAJMLPCMMM = ljajmlpcmmm;
			BPIPHNKKBLF bpiphnkkblf = new BPIPHNKKBLF();
			BPIPHNKKBLF immfgicdnfh;
			this.IMMFGICDNFH = immfgicdnfh;
			BEPMKLNMPPF bepmklnmppf = new BEPMKLNMPPF();
			BEPMKLNMPPF flcibdoopjc;
			this.FLCIBDOOPJC = flcibdoopjc;
			NCDHGKAGOCK ncdhgkagock = new NCDHGKAGOCK();
			NCDHGKAGOCK eddichpljgf;
			this.EDDICHPLJGF = eddichpljgf;
			BCDOKOCOFNM bcdokocofnm = new BCDOKOCOFNM();
			BCDOKOCOFNM mahjbmfmjjk;
			this.MAHJBMFMJJK = mahjbmfmjjk;
			JEANMHBBIGP jeanmhbbigp = new JEANMHBBIGP();
			JEANMHBBIGP noofbejdpig;
			this.NOOFBEJDPIG = noofbejdpig;
			ECMAAJBBCLJ ecmaajbbclj = new ECMAAJBBCLJ();
			ECMAAJBBCLJ fldbjnhfked;
			this.FLDBJNHFKED = fldbjnhfked;
			KAJKJICBJKK kajkjicbjkk = new KAJKJICBJKK();
			KAJKJICBJKK gimhgblcbfo;
			this.GIMHGBLCBFO = gimhgblcbfo;
			NCPBOALBHKE ncpboalbhke = new NCPBOALBHKE();
			NCPBOALBHKE mhndfcdfoje;
			this.MHNDFCDFOJE = mhndfcdfoje;
			HAILPBMLDMN hailpbmldmn = new HAILPBMLDMN();
			HAILPBMLDMN hbnfeepehhd;
			this.HBNFEEPEHHD = hbnfeepehhd;
			CIABFIKDHGH ciabfikdhgh = new CIABFIKDHGH();
			CIABFIKDHGH cklipkncigk;
			this.CKLIPKNCIGK = cklipkncigk;
			EOGAKBPDLDF eogakbpdldf = new EOGAKBPDLDF();
			EOGAKBPDLDF kedhcckcoaa;
			this.KEDHCCKCOAA = kedhcckcoaa;
			FDNBGAJJNAP fdnbgajjnap = new FDNBGAJJNAP();
			FDNBGAJJNAP denfmmcjlcn;
			this.DENFMMCJLCN = denfmmcjlcn;
			CFIPNDCOCGH cfipndcocgh = new CFIPNDCOCGH();
			CFIPNDCOCGH mfmcfggdopn;
			this.MFMCFGGDOPN = mfmcfggdopn;
			NKEOHCDMAPP nkeohcdmapp = new NKEOHCDMAPP();
			NKEOHCDMAPP hldaijnkafl;
			this.HLDAIJNKAFL = hldaijnkafl;
			OGLDJJBLBMM ogldjjblbmm = new OGLDJJBLBMM();
			OGLDJJBLBMM dgmmjdpkoff;
			this.DGMMJDPKOFF = dgmmjdpkoff;
			IGOHDKNOKNM igohdknoknm = new IGOHDKNOKNM();
			IGOHDKNOKNM bpbednokfdm;
			this.BPBEDNOKFDM = bpbednokfdm;
			Dictionary<PKONAIIKBHF, bool> kpdhphaegad = new Dictionary();
			List<PKONAIIKBHF> ljajmlpcmmm2 = this.LJAJMLPCMMM;
			this.KPDHPHAEGAD = kpdhphaegad;
			if (ljajmlpcmmm2.GetEnumerator().MoveNext())
			{
				Dictionary<PKONAIIKBHF, bool> kpdhphaegad2 = this.KPDHPHAEGAD;
				throw new NullReferenceException();
			}
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000EC078 File Offset: 0x000EA278
		[Token(Token = "0x6002B2E")]
		[Address(RVA = "0xBE7C90", Offset = "0xBE7090", VA = "0x10BE7C90")]
		private void CAHDPKPGHDF()
		{
			if (Event.current.type == EventType.Repaint)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x000EC128 File Offset: 0x000EA328
		[Token(Token = "0x6002B2F")]
		[Address(RVA = "0xBED810", Offset = "0xBECC10", VA = "0x10BED810")]
		private void KEGCMLOJJPB()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.IJIKANFHOOP())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000EC178 File Offset: 0x000EA378
		[Token(Token = "0x6002B30")]
		[Address(RVA = "0xBF0240", Offset = "0xBEF640", VA = "0x10BF0240")]
		private void OnDisable()
		{
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>>.ValueCollection values = this.KPEBJOOPBKP.Values;
			throw new NullReferenceException();
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000EC1C8 File Offset: 0x000EA3C8
		[Token(Token = "0x6002B31")]
		[Address(RVA = "0xBEC530", Offset = "0xBEB930", VA = "0x10BEC530")]
		public void INHGMJFEPKM()
		{
			this.FLDBJNHFKED.DMLNJEGLDNK();
			this.NOOFBEJDPIG.ANLAPPEKCPN();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x000EC1F8 File Offset: 0x000EA3F8
		[Token(Token = "0x6002B32")]
		[Address(RVA = "0xBEF1E0", Offset = "0xBEE5E0", VA = "0x10BEF1E0")]
		private void MILBOBEMDEM(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				bool dkmdkimkfgg = this.JMEAMCDGIIA;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.NLDMNBHPCBG("");
				RenderTexture renderTexture = this.JLKDCGKFOKP.KDALKHJLBMO(IAEBEHKHHPL);
				this.FLDBJNHFKED.NPHEDJBIGEI(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.LPEHCFPDOAM(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("_AO_TmpMip_", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.PCFIKCDHECN(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.IEKJAPANLKG(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.MOLLAJJGODA("_MacroBlendDistance");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.OBJAIGAAKBF(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 1);
				IGOHDKNOKNM bpbednokfdm2 = this.BPBEDNOKFDM;
				bpbednokfdm2.PBKGOAKMOMD(renderTexture3, DIJGMPMCAGF);
				if (bpbednokfdm2 != 0)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("Hidden/Post FX/Depth Of Field");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 0);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.HKEHGJHHDDP();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000EC398 File Offset: 0x000EA598
		[Token(Token = "0x6002B33")]
		[Address(RVA = "0x278FA0", Offset = "0x2783A0", VA = "0x10278FA0")]
		private void MFMOPEKBHEN<T>() where T : PostProcessingModel
		{
			RuntimeTypeHandle handle;
			Type typeFromHandle = Type.GetTypeFromHandle(handle);
			Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp = this.KPEBJOOPBKP;
			bool flag;
			if (flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> kpebjoopbkp2 = this.KPEBJOOPBKP;
			}
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000EC3D0 File Offset: 0x000EA5D0
		[Token(Token = "0x6002B34")]
		[Address(RVA = "0xBED1C0", Offset = "0xBEC5C0", VA = "0x10BED1C0")]
		private void JFPHINJDLCD()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000EC404 File Offset: 0x000EA604
		[Token(Token = "0x6002B35")]
		[Address(RVA = "0xBF1150", Offset = "0xBF0550", VA = "0x10BF1150")]
		private void OnPreRender()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000EC428 File Offset: 0x000EA628
		[Token(Token = "0x6002B36")]
		[Address(RVA = "0xBE8440", Offset = "0xBE7840", VA = "0x10BE8440")]
		private void CMAAOMDEKIC()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x000EC44C File Offset: 0x000EA64C
		[Token(Token = "0x6002B37")]
		[Address(RVA = "0xBF0050", Offset = "0xBEF450", VA = "0x10BF0050")]
		private void OEMIPPPOIPE()
		{
			if (Event.current.type == EventType.Repaint)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)-15L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x000EC4FC File Offset: 0x000EA6FC
		[Token(Token = "0x6002B38")]
		[Address(RVA = "0xBEA1E0", Offset = "0xBE95E0", VA = "0x10BEA1E0")]
		private void EOHFJJLDGGN()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.IIJKPCBJHKG();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.PFOEBGKMCDO();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x000EC7A8 File Offset: 0x000EA9A8
		[Token(Token = "0x6002B39")]
		[Address(RVA = "0xBED910", Offset = "0xBECD10", VA = "0x10BED910")]
		private void KGODHFCHDEM()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x000EC7CC File Offset: 0x000EA9CC
		[Token(Token = "0x6002B3A")]
		[Address(RVA = "0xBF21B0", Offset = "0xBF15B0", VA = "0x10BF21B0")]
		private void PKLGKICJCNN(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				int num = 0;
				bool dkmdkimkfgg = (this.JMEAMCDGIIA ? 1 : 0) == num;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.MKIMOAOLDFJ("_Unlit");
				RenderTexture renderTexture = this.JLKDCGKFOKP.NLDMNBHPCBG(IAEBEHKHHPL);
				this.FLDBJNHFKED.NPHEDJBIGEI(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.IEKJAPANLKG(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("_DoFTex", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.OHDPHFGELPH(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.KKPLLAGLABM(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.CPBFJKFPDIB("[ACTOR]");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.FGPFHMMJPJK(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 0);
				this.BPBEDNOKFDM.DGFANJKMMHO(renderTexture3, DIJGMPMCAGF);
				bool flag2;
				if (flag2)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("Press 'E' to travel to ");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 1);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.DBFFODOCEIJ();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x000EC968 File Offset: 0x000EAB68
		[Token(Token = "0x6002B3B")]
		[Address(RVA = "0xBE7F40", Offset = "0xBE7340", VA = "0x10BE7F40")]
		private void CHIGAANHBLA(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				int num = 0;
				bool dkmdkimkfgg = (this.JMEAMCDGIIA ? 1 : 0) == num;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.MOLLAJJGODA("_Shadermap");
				RenderTexture renderTexture = this.JLKDCGKFOKP.JOKJPAFBEAP(IAEBEHKHHPL);
				this.FLDBJNHFKED.NPHEDJBIGEI(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.PCFIKCDHECN(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("_AO_BlurTmp", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.PCFIKCDHECN(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.DGGLGAIEFCE(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.MKIMOAOLDFJ("System.Void Custard::RequestCollect()");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.HFNNNGJDGLB(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 1);
				this.BPBEDNOKFDM.HEACHAIIODD(renderTexture3, DIJGMPMCAGF);
				bool flag2;
				if (flag2)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("BEAUTIFY_DIRT");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 0);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.AEABHEBOKLG();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x000ECB08 File Offset: 0x000EAD08
		[Token(Token = "0x6002B3C")]
		[Address(RVA = "0xBEF0E0", Offset = "0xBEE4E0", VA = "0x10BEF0E0")]
		private void MHGCLHHEGAJ()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.ANOOCJMDALJ())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000ECB58 File Offset: 0x000EAD58
		[Token(Token = "0x6002B3D")]
		[Address(RVA = "0xBF1CF0", Offset = "0xBF10F0", VA = "0x10BF1CF0")]
		private void PBEBJFIEHKE()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				if (!this.profile.debugViews.GABADJLNHBF())
				{
					Camera penolhjohed = this.IKFMANNAIDE.PENOLHJOHED;
					return;
				}
			}
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000ECBA8 File Offset: 0x000EADA8
		[Token(Token = "0x6002B3E")]
		[Address(RVA = "0xBEE7A0", Offset = "0xBEDBA0", VA = "0x10BEE7A0")]
		private void LGDGNOHOMDO()
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (flag || !this.JMEAMCDGIIA)
			{
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000ECBCC File Offset: 0x000EADCC
		[Token(Token = "0x6002B3F")]
		[Address(RVA = "0xBE7800", Offset = "0xBE6C00", VA = "0x10BE7800")]
		public void LKJHBCGHDOC()
		{
			this.FLDBJNHFKED.BLPBKIKNEJI();
			this.NOOFBEJDPIG.CNDMCKHDOPB();
			KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x000ECBFC File Offset: 0x000EADFC
		[Token(Token = "0x6002B40")]
		[Address(RVA = "0xBEEB20", Offset = "0xBEDF20", VA = "0x10BEEB20")]
		private void MBFJKDDPFDN()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x000ECC30 File Offset: 0x000EAE30
		[Token(Token = "0x6002B41")]
		[Address(RVA = "0xBE93A0", Offset = "0xBE87A0", VA = "0x10BE93A0")]
		private void DIKEHGKFJEM()
		{
			if (Event.current.type == EventType.KeyDown)
			{
				PostProcessingProfile postProcessingProfile = this.profile;
				bool flag;
				if (!flag)
				{
					Camera jofeinchied = this.JOFEINCHIED;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
					{
						KAJKJICBJKK gimhgblcbfo2 = this.GIMHGBLCBFO;
						return;
					}
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
					{
						EOGAKBPDLDF kedhcckcoaa2 = this.KEDHCCKCOAA;
						return;
					}
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					if (this.profile.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)-125L)))
					{
						FDNBGAJJNAP denfmmcjlcn2 = this.DENFMMCJLCN;
						return;
					}
				}
			}
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000ECCE0 File Offset: 0x000EAEE0
		[Token(Token = "0x6002B42")]
		[Address(RVA = "0xBE90B0", Offset = "0xBE84B0", VA = "0x10BE90B0")]
		private void DGCNKDNJIJP()
		{
			bool flag = this.KPDHPHAEGAD.GetEnumerator().MoveNext();
			if (!flag)
			{
				List<PKONAIIKBHF> cgngeblopmn = this.CGNGEBLOPMN;
			}
			List<PKONAIIKBHF> nonnnkgbkln = this.NONNNKGBKLN;
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000ECD68 File Offset: 0x000EAF68
		[Token(Token = "0x6002B43")]
		[Address(RVA = "0xBECB20", Offset = "0xBEBF20", VA = "0x10BECB20")]
		private void JBHEAHMKCOH()
		{
			Camera component = base.GetComponent<Camera>();
			PostProcessingProfile postProcessingProfile = this.profile;
			this.JOFEINCHIED = component;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				bool flag2;
				if (!flag2)
				{
					BCNFDAKNMMG bcnfdaknmmg = this.IKFMANNAIDE.GNDPCIOFJMF();
					PostProcessingProfile gdbamommcdi = this.profile;
					bcnfdaknmmg.GDBAMOMMCDI = gdbamommcdi;
					ELILNPLGGEF jlkdcgkfokp = this.JLKDCGKFOKP;
					bcnfdaknmmg.PLJGIEFDNND = jlkdcgkfokp;
					LGABBHMEPDF kdgjnbkfane = this.KDGJNBKFANE;
					bcnfdaknmmg.KBIAIMHKHOI = kdgjnbkfane;
					Camera jofeinchied2 = this.JOFEINCHIED;
					bcnfdaknmmg.PENOLHJOHED = jofeinchied2;
					PostProcessingProfile postProcessingProfile2 = this.profile;
					BPIPHNKKBLF immfgicdnfh = this.IMMFGICDNFH;
					BuiltinDebugViewsModel debugViews = postProcessingProfile2.debugViews;
					PostProcessingProfile postProcessingProfile3 = this.profile;
					BEPMKLNMPPF flcibdoopjc = this.FLCIBDOOPJC;
					AmbientOcclusionModel ambientOcclusion = postProcessingProfile3.ambientOcclusion;
					PostProcessingProfile postProcessingProfile4 = this.profile;
					NCDHGKAGOCK eddichpljgf = this.EDDICHPLJGF;
					ScreenSpaceReflectionModel screenSpaceReflection = postProcessingProfile4.screenSpaceReflection;
					PostProcessingProfile postProcessingProfile5 = this.profile;
					BCDOKOCOFNM mahjbmfmjjk = this.MAHJBMFMJJK;
					FogModel fog = postProcessingProfile5.fog;
					PostProcessingProfile postProcessingProfile6 = this.profile;
					JEANMHBBIGP noofbejdpig = this.NOOFBEJDPIG;
					MotionBlurModel motionBlur = postProcessingProfile6.motionBlur;
					PostProcessingProfile postProcessingProfile7 = this.profile;
					ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
					AntialiasingModel antialiasing = postProcessingProfile7.antialiasing;
					PostProcessingProfile postProcessingProfile8 = this.profile;
					KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
					EyeAdaptationModel eyeAdaptation = postProcessingProfile8.eyeAdaptation;
					PostProcessingProfile postProcessingProfile9 = this.profile;
					NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
					DepthOfFieldModel depthOfField = postProcessingProfile9.depthOfField;
					PostProcessingProfile postProcessingProfile10 = this.profile;
					HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
					BloomModel bloom = postProcessingProfile10.bloom;
					PostProcessingProfile postProcessingProfile11 = this.profile;
					CIABFIKDHGH cklipkncigk = this.CKLIPKNCIGK;
					ChromaticAberrationModel chromaticAberration = postProcessingProfile11.chromaticAberration;
					PostProcessingProfile postProcessingProfile12 = this.profile;
					EOGAKBPDLDF kedhcckcoaa = this.KEDHCCKCOAA;
					ColorGradingModel colorGrading = postProcessingProfile12.colorGrading;
					PostProcessingProfile postProcessingProfile13 = this.profile;
					FDNBGAJJNAP denfmmcjlcn = this.DENFMMCJLCN;
					UserLutModel userLut = postProcessingProfile13.userLut;
					PostProcessingProfile postProcessingProfile14 = this.profile;
					CFIPNDCOCGH mfmcfggdopn = this.MFMCFGGDOPN;
					GrainModel grain = postProcessingProfile14.grain;
					PostProcessingProfile postProcessingProfile15 = this.profile;
					NKEOHCDMAPP hldaijnkafl = this.HLDAIJNKAFL;
					VignetteModel vignette = postProcessingProfile15.vignette;
					PostProcessingProfile postProcessingProfile16 = this.profile;
					OGLDJJBLBMM dgmmjdpkoff = this.DGMMJDPKOFF;
					DitheringModel dithering = postProcessingProfile16.dithering;
					PostProcessingProfile postProcessingProfile17 = this.profile;
					IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
					AntialiasingModel antialiasing2 = postProcessingProfile17.antialiasing;
					PostProcessingProfile dojilcghfjl = this.DOJILCGHFJL;
					PostProcessingProfile y = this.profile;
					if (dojilcghfjl != y)
					{
						this.GOMNKPPODBH();
						PostProcessingProfile dojilcghfjl2 = this.profile;
						this.DOJILCGHFJL = dojilcghfjl2;
					}
					this.LJPNEFIJJOM();
					DepthTextureMode depthTextureMode = bcnfdaknmmg.PENOLHJOHED.depthTextureMode;
					if (this.LJAJMLPCMMM.GetEnumerator().MoveNext())
					{
					}
					return;
				}
			}
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000ED014 File Offset: 0x000EB214
		[Token(Token = "0x6002B44")]
		[Address(RVA = "0xBEEC70", Offset = "0xBEE070", VA = "0x10BEEC70")]
		private void MBPNGBNEMAB(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				bool dkmdkimkfgg = this.JMEAMCDGIIA;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.CPBFJKFPDIB("Player");
				RenderTexture renderTexture = this.JLKDCGKFOKP.EBLJHOPCKGE(IAEBEHKHHPL);
				this.FLDBJNHFKED.ENMGPHGFONP(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture value = this.GIMHGBLCBFO.PJOAFJDJPKJ(renderTexture2, material);
				material.SetTexture("_GradientTex", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.EJFEGBKNLEK(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Material material2 = this.KDGJNBKFANE.CPBFJKFPDIB("Attempting reconnect!");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.LOFNFFPEHHA(renderTexture2);
				RenderTexture dest = renderTexture3;
				Graphics.Blit(renderTexture2, dest, material, 0);
				this.BPBEDNOKFDM.GHFMKKHKOFD(renderTexture3, DIJGMPMCAGF);
				if (!HBAO.isLinearColorSpace)
				{
					material.EnableKeyword("Death");
				}
				Graphics.Blit(renderTexture2, DIJGMPMCAGF, material, 1);
				this.JLKDCGKFOKP.KDAFBLIJNIJ();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x000ED17C File Offset: 0x000EB37C
		[Token(Token = "0x6002B45")]
		[Address(RVA = "0xBEAE70", Offset = "0xBEA270", VA = "0x10BEAE70")]
		private void HCMJGFDPGPJ(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
		{
			PostProcessingProfile postProcessingProfile = this.profile;
			bool flag;
			if (!flag)
			{
				Camera jofeinchied = this.JOFEINCHIED;
				IGOHDKNOKNM bpbednokfdm = this.BPBEDNOKFDM;
				ECMAAJBBCLJ fldbjnhfked = this.FLDBJNHFKED;
				bool dkmdkimkfgg = this.JMEAMCDGIIA;
				NCPBOALBHKE mhndfcdfoje = this.MHNDFCDFOJE;
				Material material = this.KDGJNBKFANE.MOLLAJJGODA("_CenterRadius");
				RenderTexture renderTexture = this.JLKDCGKFOKP.MOLLAJJGODA(IAEBEHKHHPL);
				this.FLDBJNHFKED.FGFFPBAAMPE(IAEBEHKHHPL, renderTexture);
				RenderTexture renderTexture2 = renderTexture;
				Texture2D texture2D = CBOFNEINJDM.OBMJDGEEFOH;
				KAJKJICBJKK gimhgblcbfo = this.GIMHGBLCBFO;
				Texture texture = this.GIMHGBLCBFO.GIBFEOOCCFN(renderTexture2, material);
				Texture value = texture;
				material.SetTexture("Prefab Name: ", value);
				ECMAAJBBCLJ fldbjnhfked2 = this.FLDBJNHFKED;
				NCPBOALBHKE mhndfcdfoje2 = this.MHNDFCDFOJE;
				Vector2 <CMNIBHHMAAH>k__BackingField = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField;
				float y = fldbjnhfked2.<CMNIBHHMAAH>k__BackingField.y;
				mhndfcdfoje2.DFMFNEGKDGM(renderTexture2, material, dkmdkimkfgg, <CMNIBHHMAAH>k__BackingField, y);
				HAILPBMLDMN hbnfeepehhd = this.HBNFEEPEHHD;
				HAILPBMLDMN hbnfeepehhd2 = this.HBNFEEPEHHD;
				Texture fikkieoboko = texture;
				hbnfeepehhd2.IPOINFPBPBP(renderTexture2, material, fikkieoboko);
				Material material2 = this.KDGJNBKFANE.MOLLAJJGODA("[ACTORS]");
				RenderTexture renderTexture3 = this.JLKDCGKFOKP.EFFIMPFJGKI(renderTexture2);
				Graphics.Blit(renderTexture2, renderTexture3, material, 1);
				this.BPBEDNOKFDM.IJNLALOONEH(renderTexture3, DIJGMPMCAGF);
				bool flag2;
				if (flag2)
				{
					bool isLinearColorSpace = HBAO.isLinearColorSpace;
					Material material3 = material;
					if (!isLinearColorSpace)
					{
						material3.EnableKeyword("System.Void PlayerData::RequestActorObject(System.String,System.Boolean)");
					}
					Graphics.Blit(renderTexture3, DIJGMPMCAGF, material3, 0);
				}
				Graphics.Blit(renderTexture3, DIJGMPMCAGF);
				this.JLKDCGKFOKP.NAOIIGBDDBL();
				return;
			}
			Graphics.Blit(IAEBEHKHHPL, DIJGMPMCAGF);
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x000ED314 File Offset: 0x000EB514
		[Token(Token = "0x6002B46")]
		[Address(RVA = "0xBEBC60", Offset = "0xBEB060", VA = "0x10BEBC60")]
		private void HMJHMHIBPJD()
		{
			bool flag = this.LJAJMLPCMMM.GetEnumerator().MoveNext();
			while (!flag)
			{
			}
			while (!flag)
			{
			}
		}

		// Token: 0x040005DB RID: 1499
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005DB")]
		public PostProcessingProfile profile;

		// Token: 0x040005DC RID: 1500
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005DC")]
		public Func<Vector2, Matrix4x4> jitteredMatrixFunc;

		// Token: 0x040005DD RID: 1501
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005DD")]
		private Dictionary<Type, KeyValuePair<CameraEvent, CommandBuffer>> KPEBJOOPBKP;

		// Token: 0x040005DE RID: 1502
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005DE")]
		private List<PKONAIIKBHF> LJAJMLPCMMM;

		// Token: 0x040005DF RID: 1503
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005DF")]
		private Dictionary<PKONAIIKBHF, bool> KPDHPHAEGAD;

		// Token: 0x040005E0 RID: 1504
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005E0")]
		private LGABBHMEPDF KDGJNBKFANE;

		// Token: 0x040005E1 RID: 1505
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40005E1")]
		private ELILNPLGGEF JLKDCGKFOKP;

		// Token: 0x040005E2 RID: 1506
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005E2")]
		private BCNFDAKNMMG IKFMANNAIDE;

		// Token: 0x040005E3 RID: 1507
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40005E3")]
		private Camera JOFEINCHIED;

		// Token: 0x040005E4 RID: 1508
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005E4")]
		private PostProcessingProfile DOJILCGHFJL;

		// Token: 0x040005E5 RID: 1509
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40005E5")]
		private bool JMEAMCDGIIA;

		// Token: 0x040005E6 RID: 1510
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40005E6")]
		private BPIPHNKKBLF IMMFGICDNFH;

		// Token: 0x040005E7 RID: 1511
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40005E7")]
		private BEPMKLNMPPF FLCIBDOOPJC;

		// Token: 0x040005E8 RID: 1512
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40005E8")]
		private NCDHGKAGOCK EDDICHPLJGF;

		// Token: 0x040005E9 RID: 1513
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40005E9")]
		private BCDOKOCOFNM MAHJBMFMJJK;

		// Token: 0x040005EA RID: 1514
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40005EA")]
		private JEANMHBBIGP NOOFBEJDPIG;

		// Token: 0x040005EB RID: 1515
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40005EB")]
		private ECMAAJBBCLJ FLDBJNHFKED;

		// Token: 0x040005EC RID: 1516
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40005EC")]
		private KAJKJICBJKK GIMHGBLCBFO;

		// Token: 0x040005ED RID: 1517
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40005ED")]
		private NCPBOALBHKE MHNDFCDFOJE;

		// Token: 0x040005EE RID: 1518
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40005EE")]
		private HAILPBMLDMN HBNFEEPEHHD;

		// Token: 0x040005EF RID: 1519
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40005EF")]
		private CIABFIKDHGH CKLIPKNCIGK;

		// Token: 0x040005F0 RID: 1520
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40005F0")]
		private EOGAKBPDLDF KEDHCCKCOAA;

		// Token: 0x040005F1 RID: 1521
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40005F1")]
		private FDNBGAJJNAP DENFMMCJLCN;

		// Token: 0x040005F2 RID: 1522
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40005F2")]
		private CFIPNDCOCGH MFMCFGGDOPN;

		// Token: 0x040005F3 RID: 1523
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40005F3")]
		private NKEOHCDMAPP HLDAIJNKAFL;

		// Token: 0x040005F4 RID: 1524
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40005F4")]
		private OGLDJJBLBMM DGMMJDPKOFF;

		// Token: 0x040005F5 RID: 1525
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40005F5")]
		private IGOHDKNOKNM BPBEDNOKFDM;

		// Token: 0x040005F6 RID: 1526
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40005F6")]
		private List<PKONAIIKBHF> NONNNKGBKLN;

		// Token: 0x040005F7 RID: 1527
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40005F7")]
		private List<PKONAIIKBHF> CGNGEBLOPMN;
	}
}
