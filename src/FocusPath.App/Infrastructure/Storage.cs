using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using FocusPath.App.Domain;
namespace FocusPath.App.Infrastructure;
public interface IFilePathProvider { string DataDirectory {get;} string BackupDirectory {get;} string RecoveryDirectory {get;} string LogDirectory {get;} }
public sealed class MauiFilePathProvider : IFilePathProvider
{
 public string DataDirectory=>Path.Combine(FileSystem.Current.AppDataDirectory,"data"); public string BackupDirectory=>Path.Combine(FileSystem.Current.AppDataDirectory,"backups"); public string RecoveryDirectory=>Path.Combine(FileSystem.Current.AppDataDirectory,"recovery"); public string LogDirectory=>Path.Combine(FileSystem.Current.AppDataDirectory,"logs");
}
public interface ILocalStorageService { Task<IReadOnlyList<T>> GetAllAsync<T>(string fileName,CancellationToken ct=default); Task SaveAllAsync<T>(string fileName,IReadOnlyCollection<T> items,CancellationToken ct=default); Task<bool> ExistsAsync(string fileName,CancellationToken ct=default); Task<string> CreateSnapshotAsync(string reason,CancellationToken ct=default); }
public sealed class JsonLocalStorageService : ILocalStorageService
{
 readonly IFilePathProvider paths; static readonly ConcurrentDictionary<string,SemaphoreSlim> locks=new();
 static readonly JsonSerializerOptions json=new(JsonSerializerDefaults.Web){WriteIndented=false,Converters={new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)}};
 public JsonLocalStorageService(IFilePathProvider paths){this.paths=paths;Directory.CreateDirectory(paths.DataDirectory);Directory.CreateDirectory(paths.BackupDirectory);Directory.CreateDirectory(paths.RecoveryDirectory);Directory.CreateDirectory(paths.LogDirectory);}
 string PathFor(string name)=>Path.Combine(paths.DataDirectory,Path.GetFileName(name));
 public Task<bool> ExistsAsync(string n,CancellationToken ct=default)=>Task.FromResult(File.Exists(PathFor(n)));
 public async Task<IReadOnlyList<T>> GetAllAsync<T>(string name,CancellationToken ct=default)
 {
  var path=PathFor(name); if(!File.Exists(path)) return [];
  var gate=locks.GetOrAdd(path,_=>new(1,1)); await gate.WaitAsync(ct); try { var text=await File.ReadAllTextAsync(path,ct); if(string.IsNullOrWhiteSpace(text)) return []; return JsonSerializer.Deserialize<List<T>>(text,json)??[]; }
  catch(JsonException){var q=Path.Combine(paths.RecoveryDirectory,$"{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{Path.GetFileName(path)}.corrupt");File.Copy(path,q,true);return [];} finally {gate.Release();}
 }
 public async Task SaveAllAsync<T>(string name,IReadOnlyCollection<T> items,CancellationToken ct=default)
 {
  var path=PathFor(name);var gate=locks.GetOrAdd(path,_=>new(1,1));await gate.WaitAsync(ct);var tmp=path+".tmp";var prev=path+".previous";
  try { var text=JsonSerializer.Serialize(items,json);_ = JsonDocument.Parse(text);await File.WriteAllTextAsync(tmp,text,ct);if(File.Exists(path))File.Copy(path,prev,true);File.Move(tmp,path,true);_ = JsonDocument.Parse(await File.ReadAllTextAsync(path,ct)); }
  finally {if(File.Exists(tmp))File.Delete(tmp);gate.Release();}
 }
 public async Task<string> CreateSnapshotAsync(string reason,CancellationToken ct=default){var dir=Path.Combine(paths.BackupDirectory,"automatic");Directory.CreateDirectory(dir);var file=Path.Combine(dir,$"focuspath-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-{Sanitize(reason)}.zip");System.IO.Compression.ZipFile.CreateFromDirectory(paths.DataDirectory,file);var old=Directory.GetFiles(dir,"*.zip").OrderByDescending(File.GetCreationTimeUtc).Skip(5);foreach(var f in old)File.Delete(f);await Task.CompletedTask;return file;}
 static string Sanitize(string s)=>string.Concat(s.Where(char.IsLetterOrDigit)).ToLowerInvariant();
}
public interface ILocalLogService { Task WriteAsync(string category,string operation,Exception exception); }
public sealed class LocalLogService : ILocalLogService
{
 readonly IFilePathProvider paths; public LocalLogService(IFilePathProvider p)=>paths=p;
 public async Task WriteAsync(string category,string operation,Exception ex){Directory.CreateDirectory(paths.LogDirectory);var row=JsonSerializer.Serialize(new{timestamp=DateTimeOffset.UtcNow,category,operation,exceptionType=ex.GetType().Name,sanitizedMessage="The operation failed. Personal content was not logged.",platform=DeviceInfo.Platform.ToString()});await File.AppendAllTextAsync(Path.Combine(paths.LogDirectory,"local-errors.jsonl"),row+Environment.NewLine);}
}
