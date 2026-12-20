using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using UnityStandardAssets.Water;

public class Options : MonoBehaviour
{
	public Toggle HeightLimitTog;

	public Toggle lvlCamTog;

	public Toggle InvertYTog;

	public Toggle cullAllTog;

	public Toggle usageTog;

	public Toggle msaaTog;

	public Slider SoundSlide;

	public Slider mouseSlide;

	public Slider fovSlide;

	public Slider ColorSlide;

	public Dropdown resolutionDrop;

	public Toggle fullscreenTog;

	public Dropdown QualityDrop;

	public Text QualityText;

	public InputField FPSlimitInput;

	public InputField autosaveInput;

	public Texture2D beardColors;

	public static int avatarIndex;

	public static int autosaveFreq;

	public static bool invertY;

	private static bool cullAll;

	public static bool MSAA;

	public PostProcessLayer[] ppLayers;

	public PostProcessVolume ppVolume;

	public Toggle[] avatarTogs;

	public Image[] ioColorImages;

	public Transform[] ioColorPanels;

	public Material[] ioInMaterials;

	public Material[] ioOutMaterials;

	private List<Resolution> resolutions;

	private void OnDisable()
	{
		SavePrefs();
	}

	public void GetPrefs()
	{
		Volume(get: true);
		lvlCamMove(get: true);
		InvertY(get: true);
		FOV(get: true);
		mouseLook(get: true);
		FPSlimit(get: true);
		autosaveFrequency(get: true);
		usage(get: true);
		getIoColors();
		getScreenSettings();
		if (cullAll)
		{
			cullAllTog.isOn = true;
		}
		else
		{
			cullDistances();
		}
		if (PlayerPrefs.HasKey("MSAA"))
		{
			MSAA = PlayerPrefs.GetInt("MSAA") == 1;
		}
		msaaTog.isOn = MSAA;
		if (DLC.DLC_owned)
		{
			if (PlayerPrefs.HasKey("av"))
			{
				avatarIndex = PlayerPrefs.GetInt("av");
			}
			avatarTogs[1].interactable = true;
		}
		avatarTogs[avatarIndex].isOn = true;
		QualityDrop.value = QualitySettings.GetQualityLevel();
		setAA();
	}

	private void SavePrefs()
	{
		MonoBehaviour.print("options saved");
		PlayerPrefs.SetInt("lvlCam", lvlCamTog.isOn ? 1 : 0);
		PlayerPrefs.SetInt("InvertY", InvertYTog.isOn ? 1 : 0);
		PlayerPrefs.SetFloat("Sound", SoundSlide.value);
		AudioListener.volume = SoundSlide.value;
		PlayerPrefs.SetFloat("mouseLook", mouseSlide.value);
		PlayerPrefs.SetInt("MSAA", msaaTog.isOn ? 1 : 0);
		PlayerPrefs.SetInt("av", avatarIndex);
		PlayerPrefs.SetInt("usageCalc", usageTog.isOn ? 1 : 0);
		PlayerPrefs.SetInt("FOV", (int)fovSlide.value);
		PlayerPrefs.SetInt("autosave", autosaveFreq);
		PlayerPrefs.SetInt("FPSlimit", Application.targetFrameRate);
	}

	public void getScreenSettings()
	{
		List<string> list = new List<string>();
		resolutions = Screen.resolutions.Select((Resolution resolution) => new Resolution
		{
			width = resolution.width,
			height = resolution.height
		}).Distinct().ToList();
		resolutions.Reverse();
		fullscreenTog.SetIsOnWithoutNotify(Screen.fullScreen);
		for (int num = 0; num < resolutions.Count; num++)
		{
			string text = resolutions[num].ToString();
			text = text.Substring(0, text.IndexOf("@") - 1);
			list.Add(text);
		}
		resolutionDrop.ClearOptions();
		resolutionDrop.AddOptions(list);
		string text2 = Screen.currentResolution.ToString();
		text2 = text2.Substring(0, text2.IndexOf("@") - 1);
		int num2 = list.IndexOf(text2);
		if (num2 > -1)
		{
			resolutionDrop.SetValueWithoutNotify(num2);
		}
	}

	public void setResolution()
	{
		Resolution resolution = resolutions[resolutionDrop.value];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
	}

	public void fullscreen()
	{
		Screen.fullScreen = fullscreenTog.isOn;
	}

	public void setQuality()
	{
		QualitySettings.SetQualityLevel(QualityDrop.value);
		setAA();
		WaterBase.UpdateShader();
	}

	public void setAA()
	{
		QualityText.text = "";
		if (QualitySettings.GetQualityLevel() == 0)
		{
			PostProcessLayer[] array = ppLayers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
			QualityText.text += "shadows off\n";
			QualityText.text += "AO off \n";
			msaaTog.isOn = false;
			MSAA = false;
			msaaTog.gameObject.SetActive(value: false);
			CameraCtrl.inst.cams[0].renderingPath = RenderingPath.Forward;
			CameraCtrl.inst.cams[1].renderingPath = RenderingPath.Forward;
		}
		else
		{
			msaaTog.gameObject.SetActive(value: true);
			MSAA = msaaTog.isOn;
			if (MSAA)
			{
				QualitySettings.antiAliasing = 4;
				CameraCtrl.inst.cams[0].renderingPath = RenderingPath.Forward;
				CameraCtrl.inst.cams[1].renderingPath = RenderingPath.Forward;
				AOmode(multiScale: false);
			}
			else
			{
				QualitySettings.antiAliasing = 0;
				CameraCtrl.inst.cams[0].renderingPath = RenderingPath.DeferredShading;
				CameraCtrl.inst.cams[1].renderingPath = RenderingPath.DeferredShading;
				AOmode(multiScale: true);
			}
			PostProcessLayer[] array = ppLayers;
			foreach (PostProcessLayer postProcessLayer in array)
			{
				postProcessLayer.enabled = true;
				if (MSAA)
				{
					postProcessLayer.antialiasingMode = PostProcessLayer.Antialiasing.None;
				}
				else
				{
					postProcessLayer.antialiasingMode = PostProcessLayer.Antialiasing.TemporalAntialiasing;
				}
			}
			Text qualityText = QualityText;
			qualityText.text = qualityText.text + "shadow distance - " + QualitySettings.shadowDistance + "\n";
			Text qualityText2 = QualityText;
			qualityText2.text = qualityText2.text + "shadow quality - " + QualitySettings.shadowResolution.ToString() + "\n";
		}
		if (MSAA)
		{
			QualityText.text += "MSAA x4";
		}
		else
		{
			QualityText.text += ppLayers[0].antialiasingMode;
		}
	}

	private void AOmode(bool multiScale)
	{
		if (ppVolume.profile.TryGetSettings<AmbientOcclusion>(out var outSetting))
		{
			if (multiScale)
			{
				outSetting.intensity.value = 0.8f;
			}
			else
			{
				outSetting.intensity.value = 0.4f;
			}
		}
	}

	public void Volume(bool get)
	{
		if (get && PlayerPrefs.HasKey("Sound"))
		{
			AudioListener.volume = PlayerPrefs.GetFloat("Sound");
			SoundSlide.value = AudioListener.volume;
		}
		AudioListener.volume = SoundSlide.value;
	}

	public void PickColor()
	{
		int y = Mathf.RoundToInt(128f * ColorSlide.value);
		MonoBehaviour.print(beardColors.GetPixel(0, y));
	}

	public void setAvatar(int index)
	{
		avatarIndex = index;
		if (CameraCtrl.inst.mode == CameraCtrl.Mode.third)
		{
			CameraCtrl.inst.enableAvatar(option: true);
		}
		if (BuilderSystem.multiplayer)
		{
			Multiplayer.inst.sendAvatar();
		}
	}

	public void mouseLook(bool get)
	{
		if (get && PlayerPrefs.HasKey("mouseLook"))
		{
			mouseSlide.value = PlayerPrefs.GetFloat("mouseLook");
		}
		CameraCtrl.inst.setlookMulti(mouseSlide.value);
	}

	public void FPSlimit(bool get)
	{
		int num = 60;
		if (get)
		{
			if (PlayerPrefs.HasKey("FPSlimit"))
			{
				num = PlayerPrefs.GetInt("FPSlimit");
				if (num > 144)
				{
					num = 144;
				}
				FPSlimitInput.text = num.ToString();
			}
		}
		else
		{
			if (FPSlimitInput.text == "")
			{
				FPSlimitInput.text = Application.targetFrameRate.ToString();
				return;
			}
			num = int.Parse(FPSlimitInput.text);
			if (num < 10)
			{
				FPSlimitInput.text = "10";
				num = 10;
			}
			else if (num > 144)
			{
				FPSlimitInput.text = "144";
				num = 144;
			}
		}
		Application.targetFrameRate = num;
	}

	public void FOV(bool get)
	{
		if (get && PlayerPrefs.HasKey("FOV"))
		{
			fovSlide.value = PlayerPrefs.GetInt("FOV");
		}
		CameraCtrl.inst.cams[0].fieldOfView = fovSlide.value;
	}

	public void autosaveFrequency(bool get)
	{
		if (get)
		{
			if (PlayerPrefs.HasKey("autosave"))
			{
				int num = PlayerPrefs.GetInt("autosave");
				if (num < 5)
				{
					num = 5;
				}
				autosaveFreq = num;
			}
			else
			{
				autosaveFreq = 10;
			}
			autosaveInput.text = autosaveFreq.ToString();
		}
		else if (!(autosaveInput.text == ""))
		{
			int num2 = int.Parse(autosaveInput.text);
			if (num2 < 5)
			{
				autosaveInput.text = "5";
				num2 = 5;
			}
			autosaveFreq = num2;
		}
	}

	public void cullDistances()
	{
		float[] array = new float[32];
		int num = 100;
		if (cullAllTog.isOn)
		{
			cullAll = true;
			num = 30;
			array[0] = num;
			array[2] = num;
		}
		else
		{
			cullAll = false;
		}
		array[23] = Mathf.Min(num, 10);
		array[20] = Mathf.Min(num, 30);
		array[21] = Mathf.Min(num, 70);
		CameraCtrl.inst.cams[0].layerCullDistances = array;
		CameraCtrl.inst.cams[1].layerCullDistances = array;
	}

	public void lvlCamMove(bool get)
	{
		if (get && PlayerPrefs.HasKey("lvlCam"))
		{
			lvlCamTog.isOn = PlayerPrefs.GetInt("lvlCam") == 1;
		}
		CameraCtrl.lvlCamMove = lvlCamTog.isOn;
	}

	public void InvertY(bool get)
	{
		if (get && PlayerPrefs.HasKey("InvertY"))
		{
			InvertYTog.isOn = PlayerPrefs.GetInt("InvertY") == 1;
		}
		invertY = InvertYTog.isOn;
	}

	public void usage(bool get)
	{
		if (get && PlayerPrefs.HasKey("usageCalc"))
		{
			usageTog.isOn = PlayerPrefs.GetInt("usageCalc") == 1;
		}
		Device.noUsage = !usageTog.isOn;
	}

	public void getIoColors()
	{
		if (PlayerPrefs.HasKey("ioInColor"))
		{
			int num = PlayerPrefs.GetInt("ioInColor");
			ioColorImages[0].color = ioColorPanels[0].Find(num.ToString()).GetComponent<Image>().color;
			Material[] array = ioInMaterials;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetColor("_OutlineColor", ioColorImages[0].color);
			}
		}
		if (PlayerPrefs.HasKey("ioOutColor"))
		{
			int num2 = PlayerPrefs.GetInt("ioOutColor");
			ioColorImages[1].color = ioColorPanels[1].Find(num2.ToString()).GetComponent<Image>().color;
			Material[] array = ioOutMaterials;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetColor("_OutlineColor", ioColorImages[1].color);
			}
		}
	}

	public void setIoInColor(int id)
	{
		ioColorImages[0].color = ioColorPanels[0].Find(id.ToString()).GetComponent<Image>().color;
		ioColorPanels[0].gameObject.SetActive(value: false);
		Material[] array = ioInMaterials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetColor("_OutlineColor", ioColorImages[0].color);
		}
		PlayerPrefs.SetInt("ioInColor", id);
	}

	public void setIoOutColor(int id)
	{
		ioColorImages[1].color = ioColorPanels[1].Find(id.ToString()).GetComponent<Image>().color;
		ioColorPanels[1].gameObject.SetActive(value: false);
		Material[] array = ioOutMaterials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetColor("_OutlineColor", ioColorImages[1].color);
		}
		PlayerPrefs.SetInt("ioOutColor", id);
	}
}
