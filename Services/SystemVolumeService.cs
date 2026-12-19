using System.Runtime.InteropServices;

namespace MusicEdge.Services;

/// <summary>
/// Controls the default playback device volume through the Core Audio API.
/// </summary>
public sealed class SystemVolumeService : IDisposable
{
    private IMMDeviceEnumerator? _enumerator;
    private IAudioEndpointVolume? _endpoint;
    private string? _endpointId;

    public bool TryGetVolume(out int percent, out bool muted, bool refreshDevice = false)
    {
        percent = 0;
        muted = false;

        try
        {
            var endpoint = GetEndpoint(refreshDevice);
            if (endpoint == null) return false;

            endpoint.GetMasterVolumeLevelScalar(out float level);
            endpoint.GetMute(out bool isMuted);
            percent = (int)Math.Round(level * 100);
            muted = isMuted;
            return true;
        }
        catch
        {
            ResetEndpoint();
            return false;
        }
    }

    public bool TrySetVolume(int percent)
    {
        try
        {
            var endpoint = GetEndpoint();
            if (endpoint == null) return false;

            float level = Math.Clamp(percent, 0, 100) / 100f;
            endpoint.SetMasterVolumeLevelScalar(level, IntPtr.Zero);
            return true;
        }
        catch
        {
            ResetEndpoint();
            return false;
        }
    }

    public bool TrySetMute(bool muted)
    {
        try
        {
            var endpoint = GetEndpoint();
            if (endpoint == null) return false;
            endpoint.SetMute(muted, IntPtr.Zero);
            return true;
        }
        catch
        {
            ResetEndpoint();
            return false;
        }
    }

    public bool TryToggleMute(out bool muted)
    {
        muted = false;

        try
        {
            var endpoint = GetEndpoint();
            if (endpoint == null) return false;

            endpoint.GetMute(out bool current);
            muted = !current;
            return TrySetMute(muted);
        }
        catch
        {
            ResetEndpoint();
            return false;
        }
    }

    private IAudioEndpointVolume? GetEndpoint(bool refreshDevice = false)
    {
        if (_endpoint != null && !refreshDevice) return _endpoint;

        _enumerator ??= (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
        _enumerator.GetDefaultAudioEndpoint(EDataFlow.Render, ERole.Multimedia, out IMMDevice device);
        var iid = typeof(IAudioEndpointVolume).GUID;
        try
        {
            // Recheck the default output without reactivating the same COM
            // volume interface on every one-second refresh.
            device.GetId(out string id);
            if (_endpoint != null && id == _endpointId) return _endpoint;
            ResetEndpoint();
            device.Activate(ref iid, ClsCtx.All, IntPtr.Zero, out object endpoint);
            _endpoint = (IAudioEndpointVolume)endpoint;
            _endpointId = id;
        }
        finally { Marshal.ReleaseComObject(device); }
        return _endpoint;
    }

    private void ResetEndpoint()
    {
        _endpointId = null;
        if (_endpoint != null)
        {
            try { Marshal.ReleaseComObject(_endpoint); } catch { }
            _endpoint = null;
        }
    }

    public void Dispose()
    {
        ResetEndpoint();
        if (_enumerator != null)
        {
            try { Marshal.ReleaseComObject(_enumerator); } catch { }
            _enumerator = null;
        }
    }

    private enum EDataFlow
    {
        Render = 0
    }

    private enum ERole
    {
        Multimedia = 1
    }

    private enum ClsCtx : uint
    {
        All = 0x17
    }

    [ComImport]
    [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private class MMDeviceEnumeratorComObject
    {
    }

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        void EnumAudioEndpoints(EDataFlow dataFlow, int stateMask, out IntPtr devices);
        void GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice device);
        void GetDevice(string id, out IMMDevice device);
        void RegisterEndpointNotificationCallback(IntPtr callback);
        void UnregisterEndpointNotificationCallback(IntPtr callback);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        void Activate(ref Guid iid, ClsCtx clsCtx, IntPtr activationParams,
            [MarshalAs(UnmanagedType.IUnknown)] out object interfacePointer);
        void OpenPropertyStore(int access, out IntPtr properties);
        void GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
        void GetState(out int state);
    }

    [ComImport]
    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        void RegisterControlChangeNotify(IntPtr notify);
        void UnregisterControlChangeNotify(IntPtr notify);
        void GetChannelCount(out uint count);
        void SetMasterVolumeLevel(float levelDb, IntPtr eventContext);
        void SetMasterVolumeLevelScalar(float level, IntPtr eventContext);
        void GetMasterVolumeLevel(out float levelDb);
        void GetMasterVolumeLevelScalar(out float level);
        void SetChannelVolumeLevel(uint channel, float levelDb, IntPtr eventContext);
        void SetChannelVolumeLevelScalar(uint channel, float level, IntPtr eventContext);
        void GetChannelVolumeLevel(uint channel, out float levelDb);
        void GetChannelVolumeLevelScalar(uint channel, out float level);
        void SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, IntPtr eventContext);
        void GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
        void GetVolumeStepInfo(out uint step, out uint stepCount);
        void VolumeStepUp(IntPtr eventContext);
        void VolumeStepDown(IntPtr eventContext);
        void QueryHardwareSupport(out uint hardwareSupportMask);
        void GetVolumeRange(out float minDb, out float maxDb, out float incrementDb);
    }
}
