using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Text;

class PlayerInstaller {
    static readonly string Package = AppDomain.CurrentDomain.BaseDirectory;
    static string Root, Backup, StatePath;
    static List<string[]> Rows;
    static readonly string[] Names = {"data.win", "JP_UITEXT.csv", "JP_CH1_DIALOGUETEXT.csv", "JP_CH1_NOTESTEXT.csv", "JP_CH2P_NOTESTEXT.csv", "JP_CH2_DIALOGUETEXT.csv", "JP_CH2_NOTESTEXT.csv", "JP_CH3_DIALOGUETEXT.csv", "JP_CH3_NOTESTEXT.csv"};
    const string ExeHash = "9e1605fca896b22a296693ab309c728dcb8531050cf3038fddcd8abff6002c6a";
    const string ToolHash = "164f7bea9c480fca5613f0016f545304210e7e99203fedd965849306ccb862e6";
    static string Hash(string path) {
        using(var f=File.OpenRead(path)) using(var h=SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
    }
    static void Check(string path, string hash) {
        if(!File.Exists(path) || Hash(path)!=hash) throw new IOException("指紋不符或缺檔："+path);
    }
    static bool Hex(string s) { return s.Length==64 && s.All(c=>Uri.IsHexDigit(c)) && s==s.ToLowerInvariant(); }
    static string Target(string[] r) { return Path.Combine(Root,r[0]); }
    static string Saved(string[] r) { return Path.Combine(Backup,"original",r[0]); }
    static string Q(string s) { return "\""+s+"\""; }
    static void Decode(string source,string delta,string output) {
        using(var p=new Process()) {
            p.StartInfo.FileName=Path.Combine(Package,"tools","xdelta3.exe");
            p.StartInfo.Arguments="-d -s "+Q(source)+" "+Q(delta)+" "+Q(output);
            p.StartInfo.UseShellExecute=false; p.StartInfo.CreateNoWindow=true;
            p.Start(); p.WaitForExit(); if(p.ExitCode!=0) throw new IOException("差分重建失敗："+p.ExitCode);
        }
    }
    static Dictionary<string,string> ReadState() {
        if(!File.Exists(StatePath)) return null;
        var lines=File.ReadAllLines(StatePath,Encoding.UTF8);
        if(lines.Length!=Rows.Count+1 || lines[0]!="FAITH_ZH_TW_STATE=1") throw new IOException("狀態檔格式錯誤");
        var state=new Dictionary<string,string>();
        foreach(var line in lines.Skip(1)) {
            var r=line.Split('\t');
            if(r.Length!=3 || !Hex(r[1]) || !Hex(r[2]) || state.ContainsKey(r[0]) ||
                !Rows.Any(x=>x[0]==r[0] && x[1]==r[1])) throw new IOException("狀態檔與原版清單不符");
            state.Add(r[0],r[2]);
        }
        return state;
    }
    static void WriteState(IEnumerable<string> hashes) {
        var lines=new List<string>{"FAITH_ZH_TW_STATE=1"};
        var values=hashes.ToArray();
        for(int i=0;i<Rows.Count;i++) lines.Add(Rows[i][0]+"\t"+Rows[i][1]+"\t"+values[i]);
        string temp=Path.Combine(Backup,Guid.NewGuid().ToString("N")+".state.tmp");
        File.WriteAllLines(temp,lines,new UTF8Encoding(false));
        if(File.Exists(StatePath)) File.Replace(temp,StatePath,null); else File.Move(temp,StatePath);
    }
    static void VerifyBackup() {
        if(!File.Exists(Path.Combine(Backup,"backup.complete"))) throw new IOException("備份不完整，請保留備份並檢查");
        foreach(var r in Rows) Check(Saved(r),r[1]);
    }
    static void EnsureBackup() {
        if(Directory.Exists(Backup)) { VerifyBackup(); return; }
        Directory.CreateDirectory(Path.Combine(Backup,"original"));
        foreach(var r in Rows) { File.Copy(Target(r),Saved(r)); Check(Saved(r),r[1]); }
        File.WriteAllText(Path.Combine(Backup,"backup.complete"),"D06 25416947");
    }
    static void ReplaceFrom(string source,string dest) {
        string temp=Path.Combine(Backup,Guid.NewGuid().ToString("N")+".tmp");
        try { File.Copy(source,temp); File.Replace(temp,dest,null); }
        finally { if(File.Exists(temp)) File.Delete(temp); }
    }
    static void Restore() {
        VerifyBackup(); var state=ReadState();
        var current=new List<string>();
        foreach(var r in Rows) {
            string h=Hash(Target(r));
            if(h!=r[1] && h!=r[2] && (state==null || h!=state[r[0]])) throw new IOException("目標狀態不明："+r[0]);
            current.Add(h);
        }
        string stage=Path.Combine(Backup,"restore-stage-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage); bool safeCleanup=true; var replaced=new List<string[]>();
        try {
            for(int i=0;i<Rows.Count;i++) {
                var r=Rows[i]; if(current[i]==r[1]) continue;
                string previous=Path.Combine(stage,r[0]); File.Copy(Target(r),previous); Check(previous,current[i]);
            }
            try {
                for(int i=0;i<Rows.Count;i++) {
                    var r=Rows[i]; Check(Target(r),current[i]); if(current[i]==r[1]) continue;
                    ReplaceFrom(Saved(r),Target(r)); replaced.Add(r);
                }
                foreach(var r in Rows) Check(Target(r),r[1]);
                WriteState(Rows.Select(r=>r[1]));
            } catch {
                foreach(var r in replaced.AsEnumerable().Reverse()) {
                    try { ReplaceFrom(Path.Combine(stage,r[0]),Target(r)); Check(Target(r),current[Rows.IndexOf(r)]); }
                    catch(Exception e) { safeCleanup=false; Console.Error.WriteLine("回復失敗，保留暫存 "+stage+" "+e.Message); }
                }
                throw;
            }
        } finally {
            if(safeCleanup) {
                foreach(var r in Rows) { string p=Path.Combine(stage,r[0]); if(File.Exists(p)) File.Delete(p); }
                Directory.Delete(stage);
            }
        }
        Console.WriteLine("還原完成，原版備份已保留。");
    }
    static void Install() {
        var state=ReadState();
        var current=Rows.Select(r=>Hash(Target(r))).ToArray();
        bool original=Rows.Select((r,i)=>current[i]==r[1]).All(x=>x);
        bool latest=Rows.Select((r,i)=>current[i]==r[2]).All(x=>x);
        bool known=state!=null && Rows.Select((r,i)=>current[i]==state[r[0]]).All(x=>x);
        if(!original && !latest && !known) throw new IOException("版本或檔案狀態不符，已停止。若曾中斷，請先還原。");
        if(!original || Directory.Exists(Backup)) VerifyBackup();
        if(latest && !original) { WriteState(Rows.Select(r=>r[2])); Console.WriteLine("已是目前版本，指紋驗證完成。"); return; }
        Check(Path.Combine(Package,"tools","xdelta3.exe"),ToolHash);
        foreach(var r in Rows) Check(Path.Combine(Package,"payload",r[0]+".xdelta"),r[3]);
        EnsureBackup();
        string stage=Path.Combine(Backup,"stage-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage); Directory.CreateDirectory(Path.Combine(stage,"previous"));
        bool safeCleanup=true; var replaced=new List<string[]>();
        try {
            for(int i=0;i<Rows.Count;i++) {
                var r=Rows[i]; string previous=Path.Combine(stage,"previous",r[0]);
                File.Copy(Target(r),previous); Check(previous,current[i]);
                string output=Path.Combine(stage,r[0]);
                Decode(Saved(r),Path.Combine(Package,"payload",r[0]+".xdelta"),output); Check(output,r[2]);
            }
            try {
                for(int i=0;i<Rows.Count;i++) {
                    var r=Rows[i]; Check(Target(r),current[i]);
                    File.Replace(Path.Combine(stage,r[0]),Target(r),null); replaced.Add(r);
                }
                foreach(var r in Rows) Check(Target(r),r[2]);
                WriteState(Rows.Select(r=>r[2]));
            } catch {
                foreach(var r in replaced.AsEnumerable().Reverse()) {
                    try { ReplaceFrom(Path.Combine(stage,"previous",r[0]),Target(r)); Check(Target(r),current[Rows.IndexOf(r)]); }
                    catch(Exception e) { safeCleanup=false; Console.Error.WriteLine("回復失敗，保留暫存 "+stage+" "+e.Message); }
                }
                throw;
            }
            Console.WriteLine("安裝／更新完成，九檔指紋驗證通過。");
        } finally {
            if(safeCleanup) {
                foreach(var r in Rows) {
                    foreach(string p in new[]{Path.Combine(stage,r[0]),Path.Combine(stage,"previous",r[0])})
                        if(File.Exists(p)) File.Delete(p);
                }
                Directory.Delete(Path.Combine(stage,"previous")); Directory.Delete(stage);
            }
        }
    }
    static int Menu(string folder) {
        folder=Path.GetFullPath(folder);
        if(!File.Exists(Path.Combine(folder,"data.win")) || !File.Exists(Path.Combine(folder,"FAITH.exe"))) {
            Console.Error.WriteLine("找不到 FAITH.exe 或 data.win。請將完整套件解壓至 FAITH 遊戲目錄。"); return 1;
        }
        while(true) {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("  FAITH 繁體中文化補丁");
            Console.WriteLine("  Steam v1.7 / Build 25416947");
            Console.WriteLine("========================================");
            Console.WriteLine("遊戲目錄："+folder);
            Console.WriteLine("請先關閉遊戲。輸入數字後按 Enter。");
            Console.WriteLine();
            Console.WriteLine("  [1] 安裝或更新繁中");
            Console.WriteLine("      備份原檔並套用繁中補丁");
            Console.WriteLine("  [2] 還原遊戲原版");
            Console.WriteLine("      使用備份還原，保留備份與存檔");
            Console.WriteLine("  [3] 離開安裝程式");
            Console.WriteLine();
            Console.Write("請選擇 1、2 或 3 > ");
            string choice=Console.ReadLine();
            if(choice==null || choice.Trim()=="3") return 0;
            choice=choice.Trim();
            if(choice!="1" && choice!="2") { Console.WriteLine("請輸入 1、2 或 3。"); continue; }
            int result=Main(new[]{choice=="1" ? "install" : "restore",folder});
            Console.WriteLine(result==0 ? "操作完成。" : "操作未完成，請保留備份並查看上方訊息。");
            Console.Write("按 Enter 返回選單 > ");
            if(Console.ReadLine()==null) return result;
        }
    }
    static int Main(string[] args) {
        try {
            Console.OutputEncoding=new UTF8Encoding(false);
            if(args.Length==2 && args[0]=="menu") return Menu(args[1]);
            if(args.Length!=2 || !new[]{"install","update","restore"}.Contains(args[0]))
                throw new IOException("用法 Patch.exe install|update|restore <遊戲目錄>");
            Root=Path.GetFullPath(args[1]).TrimEnd(Path.DirectorySeparatorChar); Backup=Path.Combine(Root,".faith_zh_tw_D06_backup");
            StatePath=Path.Combine(Backup,"install.state"); Check(Path.Combine(Root,"FAITH.exe"),ExeHash);
            foreach(var p in Process.GetProcessesByName("FAITH")) {
                try { if(String.Equals(Path.GetFullPath(p.MainModule.FileName),Path.Combine(Root,"FAITH.exe"),StringComparison.OrdinalIgnoreCase)) throw new IOException("請先關閉目標遊戲"); }
                catch(System.ComponentModel.Win32Exception) { throw new IOException("無法確認遊戲程序，請先關閉遊戲"); }
                catch(InvalidOperationException) { }
            }
            Rows=File.ReadAllLines(Path.Combine(Package,"manifest.tsv"),Encoding.UTF8).Where(s=>s.Length>0 && !s.StartsWith("#")).Select(s=>s.Split('\t')).ToList();
            if(Rows.Count!=Names.Length || Rows.Select(r=>r[0]).Distinct().Count()!=Names.Length ||
                Rows.Any(r=>r.Length!=4 || !Names.Contains(r[0]) || r.Skip(1).Any(h=>!Hex(h)))) throw new IOException("清單格式錯誤");
            using(var l=new FileStream(Path.Combine(Root,".faith_zh_tw_D06.lock"),FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose)) {
                if(args[0]=="restore") Restore(); else Install();
            }
            return 0;
        } catch(Exception e) { Console.Error.WriteLine("作業未完成："+e.Message); return 1; }
    }
}
