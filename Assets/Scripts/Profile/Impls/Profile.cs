using UnityEngine;
using System;
using System.Threading;
using System.Threading.Tasks;

public static class Profile
{
    public static class ProfileKeys
    {
        public const string COMMON_FILE_NAME = "CommonProfile";
        public const string PLAYER_FILE_PREFIX = "PlayerProfile_";
        public const string DEFAULT_PLAYER_NAME = "Warrior";
        public const int SAVE_DELAY_MS = 1500; // Задержка перед реальной записью на диск (в миллисекундах)
    }
    
    private static readonly IProfileSaver Saver = new JsonProfileSaver();

    private static readonly IProfileDataStorage<ProfileData> DataStorage = new ProfileDataStorage<ProfileData>();

    private static string _currentPlayerId = "Default";
    
    // Токены для отмены и перезапуска таймеров
    private static CancellationTokenSource _playerSaveCts;
    private static CancellationTokenSource _commonSaveCts;
    
    // Флаги «грязных» данных (показывают, есть ли несохраненные изменения)
    private static bool _isPlayerDirty;
    private static bool _isCommonDirty;

    public static bool IsCommonLoaded { get; private set; }
    public static bool IsPlayerLoaded { get; private set; }

    public static string GetProfileFolder()
    {
        return Saver.ProfileFolder;
    }
    
    public static async Task InitializeAsync(Action onComplete = null)
    {
        try
        {
            await LoadCommonAsync();
            await LoadPlayerAsync(Profile.ProfileKeys.DEFAULT_PLAYER_NAME);
            await SaveAllAsync();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        finally
        {
            onComplete?.Invoke();
        }
    }
    
    // --- ЗАГРУЗКА ---
    
    private static async Task LoadCommonAsync(Action onComplete = null)
    {
        try
        {
            DataStorage.CommonData = await Saver.LoadAsync<ProfileData>(ProfileKeys.COMMON_FILE_NAME);
            IsCommonLoaded = true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Load common profile error: {ex}");
            IsCommonLoaded = false;
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    private static async Task LoadPlayerAsync(string playerId, Action onComplete = null)
    {
        try
        {
            _currentPlayerId = playerId;
            string fileName = $"{ProfileKeys.PLAYER_FILE_PREFIX}{playerId}";

            DataStorage.PlayerData = await Saver.LoadAsync<ProfileData>(fileName);
            IsPlayerLoaded = true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Load player profile error: {ex}");
            IsPlayerLoaded = false;
        }
        finally
        {
            onComplete?.Invoke();
        }
    }
    
    public static void LoadCommonSync()
    {
        if (IsCommonLoaded)
            return;
        
        DataStorage.CommonData = Saver.LoadSync<ProfileData>(ProfileKeys.COMMON_FILE_NAME);
        IsCommonLoaded = true;
    }

    public static void LoadPlayerSync(string playerId)
    {
        _currentPlayerId = playerId;
        string fileName = $"{ProfileKeys.PLAYER_FILE_PREFIX}{playerId}";
        
        DataStorage.PlayerData = Saver.LoadSync<ProfileData>(fileName);
        IsPlayerLoaded = true;
    }
    
    // --- ОТЛОЖЕННОЕ СОХРАНЕНИЕ (DEBOUNCE) ---

    /// <summary>
    /// Запланировать сохранение профиля игрока через 1.5 сек после последнего изменения.
    /// </summary>
    private static void RequestSavePlayer()
    {
        _isPlayerDirty = true;

        // Отменяем предыдущий таймер, если он еще тикает
        _playerSaveCts?.Cancel();
        _playerSaveCts?.Dispose();
        _playerSaveCts = new CancellationTokenSource();

        _ = DelayedSavePlayerAsync(_playerSaveCts.Token);
    }

    /// <summary>
    /// Запланировать сохранение общих настроек через 1.5 сек после последнего изменения.
    /// </summary>
    private static void RequestSaveCommon()
    {
        _isCommonDirty = true;

        _commonSaveCts?.Cancel();
        _commonSaveCts?.Dispose();
        _commonSaveCts = new CancellationTokenSource();

        _ = DelayedSaveCommonAsync(_commonSaveCts.Token);
    }

    private static async Task DelayedSavePlayerAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(ProfileKeys.SAVE_DELAY_MS, token);
            if (!token.IsCancellationRequested)
            {
                await SavePlayerAsync();
            }
        }
        catch (TaskCanceledException)
        {
            // Таймер был сброшен новым вызовом RequestSavePlayer — это нормальное поведение
        }
    }

    private static async Task DelayedSaveCommonAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(ProfileKeys.SAVE_DELAY_MS, token);
            if (!token.IsCancellationRequested)
            {
                await SaveCommonAsync();
            }
        }
        catch (TaskCanceledException)
        {
            // Таймер сброшен
        }
    }

    // --- ПРЯМОЕ (МГНОВЕННОЕ) СОХРАНЕНИЕ ---
    public static async Task SaveCommonAsync(Action onComplete = null)
    {
        try
        {
            await Saver.SaveAsync(ProfileKeys.COMMON_FILE_NAME, DataStorage.CommonData);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Save common profile error: {ex}");
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    public static async Task SavePlayerAsync(Action onComplete = null)
    {
        try
        {
            string fileName = $"{ProfileKeys.PLAYER_FILE_PREFIX}{_currentPlayerId}";
            await Saver.SaveAsync(fileName, DataStorage.PlayerData);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Save player profile error: {ex}");
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    // Параллельное сохранение обоих профилей
    public static async Task SaveAllAsync(Action onComplete = null)
    {
        try
        {
            await Task.WhenAll(SaveCommonAsync(), SavePlayerAsync());
        }
        finally
        {
            onComplete?.Invoke();
        }
    }
    
    /// <summary>
    /// Немедленно сохраняет только те профили, в которых есть несохраненные изменения.
    /// Идеально для OnApplicationPause и OnApplicationQuit.
    /// </summary>
    public static async Task FlushPendingSavesAsync(Action onComplete = null)
    {
        try
        {
            Task commonTask = _isCommonDirty ? SaveCommonAsync() : Task.CompletedTask;
            Task playerTask = _isPlayerDirty ? SavePlayerAsync() : Task.CompletedTask;

            await Task.WhenAll(commonTask, playerTask);
        }
        catch (Exception ex)
        {
            Debug.LogError($"FlushPendingSavesAsync error: {ex}");
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    public static async Task ResetPlayerAsync(Action onComplete = null)
    {
        try
        {
            DataStorage.PlayerData?.Clear();
            await SavePlayerAsync();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Reset player profile error: {ex}");
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    public static void SetVar<T>(string varName, T varValue, bool bCommon = false)
    {
        IProfileData pData = bCommon ? DataStorage.CommonData : DataStorage.PlayerData;
        pData.Set<T>(varName, varValue);
        
        if (bCommon)
            RequestSaveCommon();
        else
            RequestSavePlayer();
    }

    public static T GetVar<T>(string varName, T defaultValue = default, bool bCommon = false)
    {
        IProfileData pData = bCommon ? DataStorage.CommonData : DataStorage.PlayerData;
        return pData.Get<T>(varName, defaultValue);
    }
    
    public static bool IsVarExist<T>(string varName, bool bCommon = false)
    {
        IProfileData pData = bCommon ? DataStorage.CommonData : DataStorage.PlayerData;
        return pData.HasKey<T>(varName);
    }
    
    public static void DeleteVar<T>(string varName, bool bCommon = false)
    {
        IProfileData pData = bCommon ? DataStorage.CommonData : DataStorage.PlayerData;
        pData.Remove<T>(varName);
        
        if (bCommon)
            RequestSaveCommon();
        else
            RequestSavePlayer();
    }
}