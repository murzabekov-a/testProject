using System.ComponentModel.DataAnnotations;

namespace backend.Data;

public class Submission
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Name of the form (optional)
    public string FormName { get; set; }

    // Store arbitrary form data as JSON string — schema-agnostic
    public string JsonData { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // navigation
    public List<AttachmentMeta> Attachments { get; set; } = new();
}

public class AttachmentMeta
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FileName { get; set; }

    public long Size { get; set; }

    public string ContentType { get; set; }

    // storage key (e.g. path or object key)
    public string StorageKey { get; set; }

    public Guid SubmissionId { get; set; }
}