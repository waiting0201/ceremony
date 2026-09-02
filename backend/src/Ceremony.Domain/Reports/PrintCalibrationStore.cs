using System.Text.Json;

namespace Ceremony.Domain.Reports;

/// <summary>
/// 校正檔（<c>%APPDATA%/Ceremony/print-calibration.json</c>）的讀取。
/// </summary>
/// <remarks>
/// <para>
/// 格式刻意極簡、可手改：<c>{ "&lt;印表機雜湊&gt;": { "dxMm": 1.2, "dyMm": -0.5 } }</c>。
/// </para>
/// <para>
/// <b>key 是雜湊不是印表機名稱</b>，與診斷紀錄同一條規則（見 docs/design/security.md）：
/// 現場的印表機名常是 <c>\\PC-王小明\HP LaserJet 1020</c>，寫進檔案等於同時洩漏使用者姓名與內網主機名，
/// 而這類檔案是會被整份傳回來給我們看的。
/// </para>
/// <para>
/// <b>⚠️ 永不丟例外。</b> 這個檔案現場可能手改，一個打錯的逗號不該讓整條列印路徑失敗——
/// 讀不懂就當成「沒有校正」，列印照常。這與 <c>parsePrintLine</c> 的規則一致：
/// 這條路上唯一比「印歪」更糟的是「整個列印流程炸掉」。
/// </para>
/// <para>
/// 住在 Domain 而不是 helper 裡的理由同 <see cref="PrintScalePolicy"/>：
/// <c>Ceremony.PrintForm</c> 是 net10.0-windows，macOS 與 CI 都跑不到它。
/// </para>
/// </remarks>
public static class PrintCalibrationStore
{
    /// <summary>校正檔的檔名（呼叫端自己組 <c>%APPDATA%/Ceremony</c> 那一段）。</summary>
    public const string FileName = "print-calibration.json";

    /// <summary>
    /// 從校正檔內容取出某台印表機的校正值。找不到／讀不懂一律回
    /// <see cref="PrintCalibration.None"/>。
    /// </summary>
    /// <param name="json">檔案內容；null／空字串代表還沒有校正過任何印表機。</param>
    /// <param name="printerHash">
    /// 印表機名稱的 SHA-256 前 8 碼小寫十六進位（與診斷紀錄的 <c>printerHash</c> 同一個值）。
    /// </param>
    public static PrintCalibration Lookup(string? json, string? printerHash)
    {
        if (string.IsNullOrWhiteSpace(json) || string.IsNullOrWhiteSpace(printerHash))
            return PrintCalibration.None;

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return PrintCalibration.None;

            // key 比對忽略大小寫：雜湊我們產的是小寫，但現場手改時很容易貼成大寫。
            foreach (var entry in doc.RootElement.EnumerateObject())
            {
                if (!string.Equals(entry.Name, printerHash.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (entry.Value.ValueKind != JsonValueKind.Object) return PrintCalibration.None;

                return new PrintCalibration(ReadMm(entry.Value, "dxMm"), ReadMm(entry.Value, "dyMm")).Clamped();
            }
        }
        catch (JsonException)
        {
            // 手改壞掉的檔 ⇒ 當成沒有校正（見 remarks）。
        }

        return PrintCalibration.None;
    }

    private static double ReadMm(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d)
            ? d
            : 0;

    /// <summary>把一台印表機的校正值寫回既有的檔案內容，回傳新的 JSON 字串。</summary>
    /// <remarks>
    /// 保留其他印表機的既有項目——一台電腦接多台印表機是常態，寫這一台不該把別台的校正洗掉。
    /// 讀不懂舊內容時從空的開始，而不是丟例外：那代表檔案已經壞了，硬要保留只會把壞的傳下去。
    /// </remarks>
    public static string Upsert(string? json, string printerHash, PrintCalibration calibration)
    {
        var map = new Dictionary<string, PrintCalibration>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var e in doc.RootElement.EnumerateObject())
                    {
                        if (e.Value.ValueKind != JsonValueKind.Object) continue;
                        map[e.Name] = new PrintCalibration(ReadMm(e.Value, "dxMm"), ReadMm(e.Value, "dyMm")).Clamped();
                    }
                }
            }
            catch (JsonException)
            {
                // 從空的開始（見 remarks）。
            }
        }

        var key = printerHash.Trim().ToLowerInvariant();
        var value = calibration.Clamped();

        // 校正歸零 ＝ 把這一台移除，而不是留一筆全 0——檔案要看得出「誰校正過」。
        if (value.IsZero) map.Remove(key);
        else map[key] = value;

        return JsonSerializer.Serialize(
            map.ToDictionary(kv => kv.Key, kv => new { dxMm = kv.Value.DxMm, dyMm = kv.Value.DyMm }),
            new JsonSerializerOptions { WriteIndented = true });
    }
}
