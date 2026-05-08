using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
[Route("[controller]")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
    {
        return await _context.Notes.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();
        return note;
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateNote([FromBody] CreateNoteDto dto)
    {
        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content
        };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, new { id = note.Id });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Note>> UpdateNote(int id, [FromBody] UpdateNoteDto dto)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();
        note.Title = dto.Title;
        note.Content = dto.Content;
        await _context.SaveChangesAsync();
        return note;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<object>> DeleteNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();
        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Note deleted" });
    }
}
