using backend.Data;
using Microsoft.EntityFrameworkCore;


namespace backend.Services;

public class AttachmentStorage: IAttachmentStorage
{
    private readonly string _root;
    private readonly AppDbContext _db;

    public AttachmentStorage(IConfiguration cfg, AppDbContext db)
    {
        _root = cfg["AttachmentRoot"] ?? Path.Combine(AppContext.BaseDirectory, "attachments");
        Directory.CreateDirectory(_root);
        _db = db;
    }

    public async Task<string> SaveAsync(Stream stream, string fileName)
    {
        var key = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var path = Path.Combine(_root, key);
        using var fs = File.Create(path);
        await stream.CopyToAsync(fs);
        return key;
    }

    public Task<Stream> OpenReadAsync(string storageKey)
    {
        var path = Path.Combine(_root, storageKey);
        return Task.FromResult<Stream>(File.OpenRead(path));
    }

    public Task DeleteAsync(string storageKey)
    {
        var path = Path.Combine(_root, storageKey);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }

    public async Task<Submission> SaveSubmissionAsync(Submission sub)
    {
        _db.Submissions.Add(sub);
        await _db.SaveChangesAsync();
        return sub;
    }
    public async Task SaveAttachmentsAsync(List<IFormFile> files, Guid id)
    {
        foreach (var file in files)
        {
            using var stream = file.OpenReadStream();
            var key = await SaveAsync(stream, file.FileName);
            var meta = new AttachmentMeta
            {
                SubmissionId = id,
                FileName = file.FileName,
                ContentType = file.ContentType,
                Size = file.Length,
                StorageKey = key
            };
            _db.Attachments.Add(meta);
        }
        await _db.SaveChangesAsync();
    }
    public async Task<(List<Submission>, int)> GetAttachmentsAsync(string q, int page, int pageSize)
    {
        IQueryable<Submission> query = _db.Submissions.Include(s => s.Attachments).OrderByDescending(s => s.CreatedAt);
        if (!string.IsNullOrWhiteSpace(q))
        {
            // naive full-text: search in JsonData and FormName
            query = query.Where(s => s.JsonData.Contains(q) || (s.FormName ?? "").Contains(q));
        }
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Submission> GetSubmissionAsync(Guid id)=> await _db.Submissions.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<AttachmentMeta> GetAttachmentAsync(Guid id, Guid attId) => await _db.Attachments.FirstOrDefaultAsync(a => a.Id == attId && a.SubmissionId == id);

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            var s = await _db.Submissions.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return false;
            foreach (var att in s.Attachments)
            {
                await DeleteAsync(att.StorageKey);
            }
            _db.Attachments.RemoveRange(s.Attachments);
            _db.Submissions.Remove(s);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
        
    }
}
