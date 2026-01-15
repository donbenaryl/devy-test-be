using Azure.Storage.Blobs;
using be.Data;
using be.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EngineersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BlobServiceClient _blobServiceClient;

    public EngineersController(AppDbContext context, BlobServiceClient blobServiceClient)
    {
        _context = context;
        _blobServiceClient = blobServiceClient;
    }

    [HttpPost("video")]
    [Authorize]
    public async Task<IActionResult> UploadVideo([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        var containerClient = _blobServiceClient.GetBlobContainerClient("engineer-videos");
        await containerClient.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.Blob);

        var blobClient = containerClient.GetBlobClient($"{Guid.NewGuid()}_{file.FileName}");
        
        using (var stream = file.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, true);
        }

        return Ok(new { url = blobClient.Uri.ToString() });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateEngineer([FromBody] Engineer engineer)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Engineers.Add(engineer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEngineer), new { id = engineer.Id }, engineer);
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Engineer>>> GetEngineers()
    {
        return await _context.Engineers
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Engineer>> GetEngineer(int id)
    {
        var engineer = await _context.Engineers.FindAsync(id);

        if (engineer == null)
        {
            return NotFound();
        }

        return engineer;
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateEngineer(int id, [FromBody] Engineer engineer)
    {
        if (id != engineer.Id)
        {
            return BadRequest("ID mismatch");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingEngineer = await _context.Engineers.FindAsync(id);
        if (existingEngineer == null)
        {
            return NotFound();
        }

        // Update fields
        existingEngineer.Email = engineer.Email;
        existingEngineer.Name = engineer.Name;
        existingEngineer.CountryCode = engineer.CountryCode;
        existingEngineer.MobileNumber = engineer.MobileNumber;
        existingEngineer.Location = engineer.Location;
        existingEngineer.WorkAvailability = engineer.WorkAvailability;
        existingEngineer.Role = engineer.Role;
        existingEngineer.VideoUrl = engineer.VideoUrl;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EngineerExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteEngineer(int id)
    {
        var engineer = await _context.Engineers.FindAsync(id);
        if (engineer == null)
        {
            return NotFound();
        }

        _context.Engineers.Remove(engineer);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EngineerExists(int id)
    {
        return _context.Engineers.Any(e => e.Id == id);
    }
}
