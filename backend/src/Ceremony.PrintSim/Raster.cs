using System.Diagnostics;
using SkiaSharp;

namespace Ceremony.PrintSim;

/// <summary>用 poppler 的 <c>pdftoppm</c> 把 PDF 的某一頁光柵化。</summary>
/// <remarks>
/// 為什麼外掛一個 CLI 而不是找一個 .NET 的 PDF 光柵化套件：我們**已經**有一個
/// （PDFium，在 <c>Ceremony.PrintForm</c> 裡），但那支是 Windows-only，而這支工具存在的
/// 全部理由就是要在 macOS 開發機上跑。多引一個跨平台的 PDF 渲染套件，等於為了診斷工具
/// 在產品樹裡多養一份原生相依——代價比「開發機裝 poppler」大得多。
/// </remarks>
public static class Raster
{
    public static SKBitmap? FromPdf(string pdfPath, int dpi, int page)
    {
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"找不到 PDF：{pdfPath}");
            return null;
        }

        var prefix = Path.Combine(Path.GetTempPath(), $"printsim-{Guid.NewGuid():N}");
        var psi = new ProcessStartInfo("pdftoppm")
        {
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var arg in new[]
                 {
                     "-r", dpi.ToString(), "-f", page.ToString(), "-l", page.ToString(),
                     "-png", "-singlefile", pdfPath, prefix,
                 })
        {
            psi.ArgumentList.Add(arg);
        }

        try
        {
            using var proc = Process.Start(psi)!;
            var err = proc.StandardError.ReadToEnd();
            proc.WaitForExit();
            if (proc.ExitCode != 0)
            {
                Console.Error.WriteLine($"pdftoppm 失敗（exit {proc.ExitCode}）：{err}");
                return null;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"叫不到 pdftoppm（{e.Message}）。macOS 請先 `brew install poppler`。");
            return null;
        }

        var png = prefix + ".png";
        if (!File.Exists(png)) { Console.Error.WriteLine("pdftoppm 沒有產出檔案"); return null; }

        try { return SKBitmap.Decode(png); }
        finally { File.Delete(png); }
    }
}
