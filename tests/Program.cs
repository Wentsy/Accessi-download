using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using System.Text;
using AccessiDownload;
class Program {
 static int checks;
 static void Check(bool ok) { checks++; if(!ok) throw new Exception("Check " + checks); }
 static void Reject(Action action) { try {action();} catch(InvalidDataException) {checks++; return;} throw new Exception("Expected rejection"); }
 static void Main() {
 var inputs = new List<string> { "https://example.com/?b23.tv", "https://WWW.BILIBILI.COM/video/BV1",
    "https://b23.tv/abc", "https://bilibili.com.example.org/", "https://fakebilibili.com/",
    "https://bilibili.com/video/BV2", "https://bili2233.cn/a" };
 var groups = DownloadBatch.Split(inputs).ToList();
 Check(groups.Select(g => g.Offset).SequenceEqual(new[] { 0, 1, 3, 5 }));
 Check(groups.SelectMany(g => g.Urls).SequenceEqual(inputs));
 foreach (var group in groups) {
    var args = new List<string>();
    group.AddDownloadOptions(args);
    Check(group.Offset == 1 || group.Offset == 5
        ? args.SequenceEqual(new[] { "--http-chunk-size", "10M" }) : args.Count == 0);
 }
 var urls=ShareLinkParser.Parse("分享影片 https://v.douyin.com/AbC/ 複製連結\n小紅書 https://www.xiaohongshu.com/explore/abc?xsec_token=Ab%2BC=&xsec_source=pc_share。\nhttps://v.douyin.com/AbC/\nhttps://v.douyin.com/abc/");
 Check(urls.Count==3); Check(urls[1].EndsWith("xsec_token=Ab%2BC=&xsec_source=pc_share")); Check(urls[2].EndsWith("abc/"));
 Reject(()=>MediaDownloadValidation.ValidateResponse("text/html; charset=utf-8"));
 Reject(()=>MediaDownloadValidation.ValidateResponse("application/json"));
 Reject(()=>MediaDownloadValidation.ValidateResponse("application/vnd.apple.mpegurl"));
 foreach(var value in new[]{" <!DOCTYPE html>","{\"error\":1}","#EXTM3U"}) {var bytes=Encoding.UTF8.GetBytes(value); Reject(()=>MediaDownloadValidation.ValidatePrefix(bytes,bytes.Length));}
 MediaDownloadValidation.ValidateResponse("application/octet-stream");
 MediaDownloadValidation.ValidatePrefix(new byte[]{0,0,0,24,102,116,121,112},8);
 Reject(()=>MediaDownloadValidation.ValidateLength(0,-1)); Reject(()=>MediaDownloadValidation.ValidateLength(8,10));
 MediaDownloadValidation.ValidateLength(8,8); MediaDownloadValidation.ValidateLength(8,-1);
 Check(VerificationMediaPolicy.Matches("7694749967860190499", "7694749967860190499", "https://example.com/video.mp4"));
 Check(!VerificationMediaPolicy.Matches("7694749967860190499", "other", "https://example.com/video.mp4"));
 Check(!VerificationMediaPolicy.Matches("", "", "https://example.com/video.mp4"));
 Check(!VerificationMediaPolicy.Matches("123", "123", "blob:video"));
 Check(!VerificationMediaPolicy.Matches("123", "123", ""));
 Console.WriteLine(checks+" regression assertions passed");
 }
}
