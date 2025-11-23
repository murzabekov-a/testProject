using backend.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace backend.Services;

public interface IAttachmentStorage
{
    Task<string> SaveAsync(Stream stream, string fileName);
    Task<Stream> OpenReadAsync(string storageKey);
    Task DeleteAsync(string storageKey);

    Task<Submission> SaveSubmissionAsync(Submission submission);
    Task SaveAttachmentsAsync(List<IFormFile> files, Guid id);
    Task<(List<Submission>, int)> GetAttachmentsAsync(string q, int page, int pageSize);
    Task<Submission> GetSubmissionAsync(Guid id);
    Task<AttachmentMeta> GetAttachmentAsync(Guid id, Guid attId);
    Task<bool> DeleteAsync(Guid id);
}
