using System.Collections.Generic;
using UnityEngine;

public static class WaitCache
{
    private static Dictionary<float, WaitForSeconds> _waitForSecondsDict = new();
    private static Dictionary<float, WaitForSecondsRealtime> _waitForSecondsRealtimeDict = new();

    /// <summary>
    /// 캐싱 된 `WaitForSeconds` 객체 반환 (없으면 생성 후 반환)
    /// </summary>
    /// <param name="time">시간</param>
    /// <returns>캐싱 된 `WaitForSeconds` 객체</returns>
    public static WaitForSeconds GetWaitForSeconds(float time)
    {
        if(!_waitForSecondsDict.TryGetValue(time, out WaitForSeconds cachedWaitForSeconds)){
            WaitForSeconds waitForSeconds = new(time);
            _waitForSecondsDict.Add(time, waitForSeconds);
            return waitForSeconds;
        }
        return cachedWaitForSeconds;
    }

    /// <summary>
    /// 캐싱 된 `WaitForSecondsRealtime` 객체 반환 (없으면 생성 후 반환)
    /// </summary>
    /// <param name="time">시간</param>
    /// <returns>캐싱 된 `WaitForSecondsRealtime` 객체</returns>
    public static WaitForSecondsRealtime GetWaitForSecondsRealtime(float time)
    {
        if(!_waitForSecondsRealtimeDict.TryGetValue(time, out WaitForSecondsRealtime cachedWaitForSecondsRealtime))
        {
            WaitForSecondsRealtime waitForSecondsRealtime = new(time);
            _waitForSecondsRealtimeDict.Add(time, waitForSecondsRealtime);
            return waitForSecondsRealtime;
        }
        return cachedWaitForSecondsRealtime;
    }
}
