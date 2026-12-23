using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class NoteServiceTests
{
    private readonly NoteService _notes = new(new InMemoryNoteRepository());

    public NoteServiceTests()
    {
        Store.Notes = new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Första" },
            new Note { Id = 2, CustomerId = 1, Text = "Andra" },
        };
    }

    [Fact]
    public void AddNote_after_delete_gives_every_note_a_unique_id()
    {
        _notes.DeleteNote(1);
        _notes.AddNote(new Note { CustomerId = 1, Text = "Tredje" });

        var ids = _notes.GetNotes().Select(n => n.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }
}