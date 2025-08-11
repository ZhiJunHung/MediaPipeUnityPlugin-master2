using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Mediapipe.Unity;
using UnityEngine;

public class JJCamSDK : ImageSource
{
  [SerializeField] private Texture[] _availableSources;
  [SerializeField] private ResolutionStruct[] _defaultAvailableResolutions;

  private Texture2D _outputTexture;
  public Texture _image;
  private Texture image
  {
    get => _image;
    set
    {
      _image = value;
      resolution = GetDefaultResolution();
    }
  }

  public override SourceType type => SourceType.Image;

  public override double frameRate => 0;

  public override string sourceName => image != null ? image.name : null;

  public override string[] sourceCandidateNames => _availableSources?.Select(source => source.name).ToArray();

  public override ResolutionStruct[] availableResolutions => _defaultAvailableResolutions;

  public override bool isPrepared => _outputTexture != null;

  private bool _isPlaying = false;
  public override bool isPlaying => _isPlaying;

  private void Start()
  {
    if (_availableSources != null && _availableSources.Length > 0)
    {
      image = _availableSources[0];
    }
  }

  void Update()
  {

  }

  public override void SelectSource(int sourceId)
  {
    if (sourceId < 0 || sourceId >= _availableSources.Length)
    {
      throw new ArgumentException($"Invalid source ID: {sourceId}");
    }

    image = _availableSources[sourceId];
  }

  public override IEnumerator Play()
  {
    //if (image == null)
    //{
    //  throw new InvalidOperationException("Image is not selected");
    //}
    if (isPlaying)
    {
      yield break;
    }

    InitializeOutputTexture(image);
    _isPlaying = true;
    yield return null;
  }

  public override IEnumerator Resume()
  {
    if (!isPrepared)
    {
      throw new InvalidOperationException("Image is not prepared");
    }
    _isPlaying = true;

    yield return null;
  }

  public override void Pause()
  {
    _isPlaying = false;
  }
  public override void Stop()
  {
    _isPlaying = false;
    _outputTexture = null;
  }

  public override Texture GetCurrentTexture()
  {
    InitializeOutputTexture(_image);
    return _outputTexture;
  }

  private ResolutionStruct GetDefaultResolution()
  {
    var resolutions = availableResolutions;

    return (resolutions == null || resolutions.Length == 0) ? new ResolutionStruct() : resolutions[0];
  }

  private void InitializeOutputTexture(Texture src)
  {
    _outputTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);

    Texture resizedTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
    // TODO: assert ConvertTexture finishes successfully
    var _ = Graphics.ConvertTexture(src, resizedTexture);

    var currentRenderTexture = RenderTexture.active;
    var tmpRenderTexture = new RenderTexture(resizedTexture.width, resizedTexture.height, 32);
    Graphics.Blit(resizedTexture, tmpRenderTexture);
    RenderTexture.active = tmpRenderTexture;

    var rect = new Rect(0, 0, _outputTexture.width, _outputTexture.height);
    _outputTexture.ReadPixels(rect, 0, 0);
    _outputTexture.Apply();

    RenderTexture.active = currentRenderTexture;
    Resources.UnloadUnusedAssets();
  }
}
