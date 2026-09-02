namespace Ceremony.PrintSim;

/// <summary>命令列參數。刻意極簡：這支工具的使用者只有我們自己。</summary>
public sealed record Args(
    string PdfPath, string Report, string Profile, string OutPath,
    int Dpi, int Page, bool Legacy, int TemplateRotate, string Scale, double CalDxMm, double CalDyMm)
{
    public static Args? Parse(string[] a)
    {
        string? pdf = null, report = null, profile = "laser", outPath = null;
        int dpi = 200, page = 1, templateRotate = -1;
        string scale = "actual";
        double calDx = 0, calDy = 0;
        bool legacy = false;

        for (int i = 0; i < a.Length; i++)
        {
            switch (a[i])
            {
                case "--pdf": pdf = Next(a, ref i); break;
                case "--report": report = Next(a, ref i); break;
                case "--profile": profile = Next(a, ref i) ?? profile; break;
                case "--out": outPath = Next(a, ref i); break;
                case "--dpi": dpi = int.TryParse(Next(a, ref i), out var d) ? d : dpi; break;
                case "--page": page = int.TryParse(Next(a, ref i), out var p) ? p : page; break;
                case "--template-rotate":
                    templateRotate = int.TryParse(Next(a, ref i), out var t) ? t : -1; break;
                case "--scale": scale = Next(a, ref i) ?? scale; break;
                case "--cal-dx": calDx = double.TryParse(Next(a, ref i), out var cx) ? cx : 0; break;
                case "--cal-dy": calDy = double.TryParse(Next(a, ref i), out var cy) ? cy : 0; break;
                case "--legacy": legacy = true; break;
                default: return null;
            }
        }

        if (pdf is null || report is null) return null;
        outPath ??= Path.ChangeExtension(pdf, null) + $".sim-{profile}{(legacy ? "-legacy" : "")}.png";
        return new Args(pdf, report, profile, outPath, dpi, page, legacy, templateRotate, scale, calDx, calDy);
    }

    private static string? Next(string[] a, ref int i) => ++i < a.Length ? a[i] : null;

    public static void PrintUsage()
    {
        Console.Error.WriteLine("""
            送印套版模擬 —— 不必印出來，就看得到紙上會長什麼樣

              dotnet run --project backend/src/Ceremony.PrintSim -- \
                --pdf <報表.pdf> --report <datacard|receipt|tablet|text|worship|worshipcard> \
                [--profile <ideal|laser|swapped|a4>]  預設 laser
                [--scale actual|fit|fitphysical|stretch]  預設 actual（1:1，＝ helper 的預設）
                [--cal-dx <mm>] [--cal-dy <mm>]           模擬每台印表機的校正偏移
                [--legacy]            重現 2026-09-02 之前的行為（fit + rotate 寫死 0）
                [--dpi 200] [--page 1] [--template-rotate 0|90|180|270] [--out <png>]

            ⚠️ 這不能取代實體套印驗收：樣板掃描件只準到約 ±0.3~2%，profile 的可列印區是合成的。
               它抓的是「一眼看得出來」的粗誤——方向錯、整份縮小、欄位落在完全錯的格子。
            """);
        Console.Error.WriteLine("可用的 profile：");
        foreach (var p in PrinterProfile.All) Console.Error.WriteLine($"  {p.Name,-8} {p.Description}");
    }
}
