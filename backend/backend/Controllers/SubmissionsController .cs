using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionsController : ControllerBase
    {
        private readonly IAttachmentStorage _storage;
        public SubmissionsController(IAttachmentStorage storage)
        {
            _storage = storage;
        }

        // POST api/submissions
        // Accept either application/json (json body) OR multipart/form-data (fields + files)
        [HttpPost]
        public async Task<IActionResult> Create()
        {
            // Try to handle JSON body first
            if (Request.HasJsonContentType())
            {
                using var sr = new StreamReader(Request.Body);
                var json = await sr.ReadToEndAsync();
                var sub = new Submission { JsonData = json, FormName = null };
                sub = await _storage.SaveSubmissionAsync(sub);
                return CreatedAtAction(nameof(Get), new { id = sub.Id }, sub);
            }

            // Otherwise handle multipart/form-data
            if (!Request.HasFormContentType)
                return BadRequest("Unsupported content type");

            var form = await Request.ReadFormAsync();
            var formName = form["formName"].FirstOrDefault();
            // Build arbitrary JSON from all form fields (except files)
            var dict = form.Where(kvp => kvp.Value.Count > 0 && kvp.Key != "formName")
                           .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToString());
            var jsonData = System.Text.Json.JsonSerializer.Serialize(dict);
            var subWithFiles = new Submission { FormName = formName, JsonData = jsonData };
            subWithFiles = await _storage.SaveSubmissionAsync(subWithFiles);
            var files = (List<IFormFile>)form.Files;
            // handle files
            await _storage.SaveAttachmentsAsync(files, subWithFiles.Id);
            return CreatedAtAction(nameof(Get), new { id = subWithFiles.Id }, subWithFiles);
        }

        // GET api/submissions
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var items = await _storage.GetAttachmentsAsync(q,page,pageSize);
            return Ok(new { items.Item2, page, pageSize, items.Item1 });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var s = await _storage.GetSubmissionAsync(id);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpGet("{id:guid}/attachments/{attId:guid}")]
        public async Task<IActionResult> Download(Guid id, Guid attId)
        {
            var att = await _storage.GetAttachmentAsync(id, attId);
            if (att == null) return NotFound();
            var stream = await _storage.OpenReadAsync(att.StorageKey);
            return File(stream, att.ContentType ?? "application/octet-stream", att.FileName);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _storage.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
